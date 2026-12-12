using System.Diagnostics;
using System.Text.Json;
using System.Text;

namespace LouderMeDesktop;

/// <summary>
/// Read-only diagnostic bridge for the own Windows virtual endpoint.
/// This MUST NOT install a driver, start playback, write APO configuration,
/// select the OS default device or claim a working native audio route.
/// </summary>
internal sealed record NativeRouteStatus(
    string Code, bool StaticLabPreflightReady, string Message);

internal static class NativeRouteReadiness
{
    internal static string BridgePath =>
        Path.Combine(AppContext.BaseDirectory, "native", "LouderMeAudioBridge.exe");

    private const int MaxDiagnosticChars = 8192;

    internal static Task<NativeRouteStatus> CheckAsync(CancellationToken token = default) =>
        RunAsync(null, null, token);

    // One bounded read-only process contract for Home and the selected lab pair.
    internal static async Task<NativeRouteStatus> RunAsync(
        string? sourceId, string? outputId, CancellationToken token = default)
    {
        bool selected = sourceId is not null && outputId is not null;
        if ((sourceId is null) != (outputId is null) ||
            (selected && (string.IsNullOrWhiteSpace(sourceId) || string.IsNullOrWhiteSpace(outputId))))
            throw new ArgumentException("Both exact endpoint IDs are required.");
        token.ThrowIfCancellationRequested();
        var startInfo = CreateDiagnosticStartInfo();
        if (startInfo is null)
            return new("NATIVE_BRIDGE_NOT_PACKAGED", false,
                "Native global route diagnostics are unavailable. Existing Global Boost is unchanged.");

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        using var process = new Process { StartInfo = startInfo };
        process.StartInfo.ArgumentList.Add("--diagnose-route");
        if (selected)
        {
            process.StartInfo.ArgumentList.Add("--source-id");
            process.StartInfo.ArgumentList.Add(sourceId!);
            process.StartInfo.ArgumentList.Add("--output-id");
            process.StartInfo.ArgumentList.Add(outputId!);
        }
        bool started = false;
        Task? drain = null;
        try
        {
            token.ThrowIfCancellationRequested();
            if (!process.Start()) throw new IOException("Diagnostic did not start.");
            started = true;
            var output = ReadBoundedAsync(process.StandardOutput, timeout.Token);
            var error = ReadBoundedAsync(process.StandardError, timeout.Token);
            drain = Task.WhenAll(output, error, process.WaitForExitAsync(timeout.Token));
            await drain.WaitAsync(timeout.Token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            return ValidateResult(await output.ConfigureAwait(false),
                await error.ConfigureAwait(false), process.ExitCode, selected);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            return new("NATIVE_DIAGNOSTIC_TIMEOUT", false,
                "The native audio check timed out; no route was approved.");
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException or
                                   System.ComponentModel.Win32Exception or JsonException)
        {
            return new("NATIVE_DIAGNOSTIC_FAILED", false,
                "The native audio check could not be completed safely.");
        }
        finally
        {
            // Even caller cancellation must reap the exact owned child.
            // Failure propagates rather than allowing a selected route to start.
            try
            {
                if (started)
                    await ConfirmExitAsync(() => process.HasExited,
                        () => process.Kill(entireProcessTree: true),
                        () => process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(3)))
                        .ConfigureAwait(false);
            }
            finally
            {
                timeout.Cancel();
                if (drain is not null)
                {
                    try { await drain.WaitAsync(TimeSpan.FromSeconds(2)).ConfigureAwait(false); }
                    catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException or
                        TimeoutException or OperationCanceledException) { }
                }
            }
        }
    }

    // Installed and portable regular product use their OWN executable and
    // embedded bridge. The existing Store preflight/standalone VM kit retains
    // its separate read-only host. No search in PATH or arbitrary DLL lookup.
    private static ProcessStartInfo? CreateDiagnosticStartInfo()
    {
        if (!StorePackageContext.IsPackaged &&
            EmbeddedNativeBridge.TryGetOwnExecutable(Environment.ProcessPath, out var own))
        {
            var embedded = NewDiagnosticStartInfo(own!);
            embedded.ArgumentList.Add(EmbeddedNativeBridge.ChildFlag);
            return embedded;
        }
        return File.Exists(BridgePath) ? NewDiagnosticStartInfo(BridgePath) : null;
    }

    private static ProcessStartInfo NewDiagnosticStartInfo(string file) => new()
    {
        FileName = file, UseShellExecute = false, CreateNoWindow = true,
        RedirectStandardOutput = true, RedirectStandardError = true,
        WorkingDirectory = Path.GetDirectoryName(file) ?? AppContext.BaseDirectory
    };

    internal static async Task<string> ReadBoundedAsync(TextReader reader, CancellationToken token)
    {
        var buffer = new char[1024];
        var text = new StringBuilder();
        while (true)
        {
            token.ThrowIfCancellationRequested();
            int count = await reader.ReadAsync(buffer.AsMemory(), token).ConfigureAwait(false);
            if (count == 0) return text.ToString();
            if (text.Length > MaxDiagnosticChars - count)
                throw new InvalidDataException("Native diagnostic exceeded its output limit.");
            text.Append(buffer, 0, count);
        }
    }

    internal static async Task ConfirmExitAsync(Func<bool> exited, Action kill, Func<Task> wait)
    {
        if (exited()) return;
        try
        {
            kill();
            await wait().ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or
            System.ComponentModel.Win32Exception or TimeoutException)
        {
            if (!exited()) throw new IOException("Native diagnostic exit unconfirmed; no route approved.", ex);
        }
        if (!exited()) throw new IOException("Native diagnostic exit unconfirmed; no route approved.");
    }

    internal static NativeRouteStatus ValidateResult(string json, string stderr, int exitCode, bool selected)
    {
        if (!string.IsNullOrWhiteSpace(stderr) || stderr.Length > MaxDiagnosticChars)
            throw new InvalidDataException("Unexpected native diagnostic stderr.");
        var result = ParseDiagnostic(json, selected);
        if (exitCode != (result.StaticLabPreflightReady ? 0 : 3))
            throw new InvalidDataException("Native diagnostic exit code contradicts its metadata.");
        return result;
    }

    internal static NativeRouteStatus ParseDiagnostic(string json) =>
        ParseDiagnostic(json, explicitlySelected: false);

    internal static NativeRouteStatus ParseSelectedDiagnostic(string json) =>
        ParseDiagnostic(json, explicitlySelected: true);

    private static NativeRouteStatus ParseDiagnostic(string json, bool explicitlySelected)
    {
        if (string.IsNullOrWhiteSpace(json) || json.Length > MaxDiagnosticChars)
            throw new JsonException("Missing or oversized diagnostic output.");
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
            throw new JsonException("Invalid native diagnostic object.");
        // TryGetProperty alone accepts last-wins duplicates; reject aliases
        // and unknown fields instead of trusting a contradictory envelope.
        string[] allowed = ["code", "ready_for_controlled_lab_only", "explanation",
            "real_audio_verified", "driver_signing_verified",
            "windows_system_audio_routing_verified", "acoustic_output_verified"];
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var property in root.EnumerateObject())
            if (!allowed.Contains(property.Name, StringComparer.Ordinal) || !seen.Add(property.Name))
                throw new JsonException("Duplicate, aliased or unknown native diagnostic field.");
        if (seen.Count != allowed.Length ||
            !root.TryGetProperty("explanation", out var explanation) ||
            explanation.ValueKind != JsonValueKind.String ||
            explanation.GetString() is not { Length: > 0 and <= 4096 } ||
            !root.TryGetProperty("code", out var codeProperty) ||
            codeProperty.ValueKind != JsonValueKind.String ||
            !root.TryGetProperty("ready_for_controlled_lab_only", out var readyProperty) ||
            (readyProperty.ValueKind != JsonValueKind.True &&
             readyProperty.ValueKind != JsonValueKind.False))
            throw new JsonException("Invalid native route diagnostic schema.");

        var code = codeProperty.GetString() ?? string.Empty;
        if (code is not ("STATIC_PREFLIGHT_READY" or "INVALID_ENDPOINT_SNAPSHOT" or
            "VIRTUAL_ENDPOINT_NOT_FOUND" or "SELECTION_REQUIRED" or "SAME_ENDPOINT" or
            "ENDPOINT_SELECTION_MISSING_OR_AMBIGUOUS" or "ENDPOINT_INACTIVE" or
            "SOURCE_NOT_VIRTUAL" or "SINK_NOT_PHYSICAL" or "MIX_FORMAT_UNAVAILABLE" or
            "UNSUPPORTED_MIX_FORMAT" or "INCOMPATIBLE_ROUTE_FORMATS"))
            throw new JsonException("Unknown native route diagnostic code.");

        // Fail closed: the bridge's metadata preflight is not a driver or
        // hardware proof. A future bridge cannot silently promote READY to
        // audio verified merely by adding a JSON flag.
        foreach (var claim in new[] {
            "real_audio_verified", "driver_signing_verified",
            "windows_system_audio_routing_verified", "acoustic_output_verified"
        })
        {
            if (!root.TryGetProperty(claim, out var field) ||
                field.ValueKind != JsonValueKind.False)
                throw new JsonException("Unverified native audio evidence claim.");
        }

        var ready = readyProperty.GetBoolean();
        if (ready && code != "STATIC_PREFLIGHT_READY")
            throw new JsonException("Native readiness/code contradiction.");
        if (!ready && code == "STATIC_PREFLIGHT_READY")
            throw new JsonException("Native readiness/code contradiction.");

        // Ordinary automatic GUI diagnostics always lack endpoints; a selected
        // preflight may acknowledge metadata-only readiness but NEVER playback.
        if (ready && !explicitlySelected)
            throw new JsonException("Read-only GUI probe unexpectedly selected an audio route.");
        if (ready)
            return new NativeRouteStatus(code, true,
                "Virtual and physical endpoint metadata are compatible for a controlled lab session; audio, driver signing and physical gain remain UNVERIFIED.");

        return new NativeRouteStatus(code, false, code switch
        {
            "VIRTUAL_ENDPOINT_NOT_FOUND" =>
                "LouderMe's own Windows virtual endpoint is not installed. The native global route is not active.",
            "SELECTION_REQUIRED" =>
                "A LouderMe virtual endpoint was detected. The native global route is NOT active; source/output selection and hardware verification are still required.",
            "INVALID_ENDPOINT_SNAPSHOT" =>
                "Windows returned incomplete device metadata. Refresh the device list and select the route again.",
            "SAME_ENDPOINT" =>
                "The virtual source and physical output must be different endpoints. No audio processing was started.",
            "ENDPOINT_SELECTION_MISSING_OR_AMBIGUOUS" or "ENDPOINT_INACTIVE" =>
                "A selected endpoint is missing, inactive or ambiguous. Refresh and reselect both devices; no alternate output was chosen.",
            "SOURCE_NOT_VIRTUAL" =>
                "The selected source is not LouderMe's own virtual render endpoint. No audio processing was started.",
            "SINK_NOT_PHYSICAL" =>
                "The output must be a distinct device with verified non-LouderMe ancestry. No audio processing was started.",
            "MIX_FORMAT_UNAVAILABLE" =>
                "Windows did not expose a mixer format for a selected device. Check Windows Sound settings and refresh.",
            "UNSUPPORTED_MIX_FORMAT" =>
                "The selected mixer format is unsupported. The bridge accepts PCM16/24/32 or float32 at 8–192 kHz with supported channel layouts.",
            "INCOMPATIBLE_ROUTE_FORMATS" =>
                "These two mixer formats cannot be safely mapped by the native converter. Check their Windows sample rates and speaker layouts.",
            _ => throw new JsonException("Unknown native route diagnostic code.")
        });
    }

    internal static void RunContractSelfTests()
    {
        EmbeddedNativeBridge.RunHostPolicyTests();
        const string claims =
            ",\"explanation\":\"Synthetic metadata only\",\"real_audio_verified\":false,\"driver_signing_verified\":false" +
            ",\"windows_system_audio_routing_verified\":false,\"acoustic_output_verified\":false";
        var missing = ParseDiagnostic(
            "{\"code\":\"VIRTUAL_ENDPOINT_NOT_FOUND\",\"ready_for_controlled_lab_only\":false" + claims + "}");
        if (missing.StaticLabPreflightReady || missing.Code != "VIRTUAL_ENDPOINT_NOT_FOUND")
            throw new InvalidOperationException("Absent virtual endpoint was called ready.");

        var selected = ParseSelectedDiagnostic(
            "{\"code\":\"STATIC_PREFLIGHT_READY\",\"ready_for_controlled_lab_only\":true" + claims + "}");
        if (!selected.StaticLabPreflightReady || selected.Message.Contains("audio verified", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Explicit selected metadata contract regressed.");
        if (ParseSelectedDiagnostic(
            "{\"code\":\"VIRTUAL_ENDPOINT_NOT_FOUND\",\"ready_for_controlled_lab_only\":false" + claims + "}")
            .StaticLabPreflightReady)
            throw new InvalidOperationException("Missing selected endpoint was called ready.");
        try
        {
            ParseSelectedDiagnostic(
                "{\"code\":\"STATIC_PREFLIGHT_READY\",\"ready_for_controlled_lab_only\":true" +
                claims.Replace("\"real_audio_verified\":false", "\"real_audio_verified\":true") + "}");
            throw new InvalidOperationException("Forged live audio proof passed selected route parser.");
        }
        catch (JsonException) { /* expected fail closed */ }

        var unselected = ParseDiagnostic(
            "{\"code\":\"SELECTION_REQUIRED\",\"ready_for_controlled_lab_only\":false" + claims + "}");
        if (unselected.StaticLabPreflightReady || !unselected.Message.Contains("NOT active", StringComparison.Ordinal))
            throw new InvalidOperationException("Unselected source was called active.");

        foreach (var (code, text) in new[] {
            ("INCOMPATIBLE_ROUTE_FORMATS", "cannot be safely mapped"),
            ("UNSUPPORTED_MIX_FORMAT", "unsupported"),
            ("ENDPOINT_INACTIVE", "inactive"),
            ("MIX_FORMAT_UNAVAILABLE", "did not expose"),
            ("SINK_NOT_PHYSICAL", "distinct device")
        })
        {
            var failure = ParseSelectedDiagnostic("{\"code\":\"" + code +
                "\",\"ready_for_controlled_lab_only\":false" + claims + "}");
            if (failure.StaticLabPreflightReady || !failure.Message.Contains(text, StringComparison.Ordinal))
                throw new InvalidOperationException("Selected route failure lacks actionable guidance.");
        }

        const string readyPrefix = "{\"code\":\"STATIC_PREFLIGHT_READY\",\"ready_for_controlled_lab_only\":true";
        const string missingPrefix = "{\"code\":\"VIRTUAL_ENDPOINT_NOT_FOUND\",\"ready_for_controlled_lab_only\":false";
        string readyJson = readyPrefix + claims + "}";
        string missingJson = missingPrefix + claims + "}";
        if (!ValidateResult(readyJson, "", 0, true).StaticLabPreflightReady ||
            ValidateResult(missingJson, "", 3, false).StaticLabPreflightReady)
            throw new InvalidOperationException("Exact diagnostic exit/metadata contract failed.");
        foreach (var (json, stderr, exitCode, selectedMode) in new[]
        {
            (readyJson, "", 3, true), (missingJson, "", 0, false),
            (missingJson, "", 1, false), (readyJson, "unexpected", 0, true),
            (readyPrefix + ",\"real_audio_verified\":true" + claims + "}", "", 0, true),
            (readyPrefix + ",\"CODE\":\"STATIC_PREFLIGHT_READY\"" + claims + "}", "", 0, true),
            (readyPrefix + ",\"extra\":false" + claims + "}", "", 0, true),
            (readyJson.Replace("\"explanation\":\"Synthetic metadata only\"", "\"explanation\":false"), "", 0, true),
            (missingJson.Replace("VIRTUAL_ENDPOINT_NOT_FOUND", "UNRECOGNIZED_CODE"), "", 3, false),
            (readyJson + new string(' ', MaxDiagnosticChars), "", 0, true)
        })
        {
            try
            {
                ValidateResult(json, stderr, exitCode, selectedMode);
                throw new Exception("Unsafe diagnostic envelope accepted.");
            }
            catch (Exception ex) when (ex is JsonException or InvalidDataException) { }
        }
        using (var exact = new StringReader(new string('a', MaxDiagnosticChars)))
            if (ReadBoundedAsync(exact, CancellationToken.None).GetAwaiter().GetResult().Length != MaxDiagnosticChars)
                throw new InvalidOperationException("Bounded read rejected exact limit.");
        try
        {
            using var oversized = new StringReader(new string('a', MaxDiagnosticChars + 1));
            ReadBoundedAsync(oversized, CancellationToken.None).GetAwaiter().GetResult();
            throw new Exception("Oversized read accepted.");
        }
        catch (InvalidDataException) { }
        using (var canceled = new CancellationTokenSource())
        {
            canceled.Cancel();
            try
            {
                using var reader = new StringReader("not read");
                ReadBoundedAsync(reader, canceled.Token).GetAwaiter().GetResult();
                throw new Exception("Canceled diagnostic read accepted.");
            }
            catch (OperationCanceledException) { }
        }
        bool ended = false;
        int kills = 0;
        ConfirmExitAsync(() => ended, () => kills++,
            () => { ended = true; return Task.CompletedTask; }).GetAwaiter().GetResult();
        ConfirmExitAsync(() => ended, () => kills++, () => Task.CompletedTask).GetAwaiter().GetResult();
        if (!ended || kills != 1) throw new InvalidOperationException("Owned diagnostic cleanup failed.");
        ended = false;
        try
        {
            ConfirmExitAsync(() => ended, () => kills++, () => Task.CompletedTask).GetAwaiter().GetResult();
            throw new Exception("Unconfirmed process exit accepted.");
        }
        catch (IOException) { }
        try
        {
            ConfirmExitAsync(() => ended, () => throw new System.ComponentModel.Win32Exception(),
                () => Task.CompletedTask).GetAwaiter().GetResult();
            throw new Exception("Denied process termination accepted.");
        }
        catch (IOException) { }
        // Real Windows child teardown with no device, audio or network access.
        // cmd waits for the still-open redirected stdin; never enumerate or
        // terminate a foreign process. The fixture shares the production reap.
        if (OperatingSystem.IsWindows())
        {
            using var child = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = Path.Combine(Environment.SystemDirectory, "cmd.exe"),
                    UseShellExecute = false, CreateNoWindow = true,
                    RedirectStandardInput = true, RedirectStandardOutput = true,
                    RedirectStandardError = true
                }
            };
            foreach (var arg in new[] { "/d", "/q", "/c", "set /p LM_FIXTURE=" })
                child.StartInfo.ArgumentList.Add(arg);
            if (!child.Start()) throw new InvalidOperationException("Diagnostic cleanup fixture did not start.");
            try
            {
                if (child.HasExited) throw new InvalidOperationException("Diagnostic cleanup fixture exited before cancellation.");
            }
            finally
            {
                ConfirmExitAsync(() => child.HasExited, () => child.Kill(entireProcessTree: true),
                    () => child.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(3))).GetAwaiter().GetResult();
            }
            if (!child.HasExited) throw new InvalidOperationException("Real diagnostic child was not reaped.");
        }
        Console.WriteLine("PASS: bounded native diagnostic, exact JSON/exit, cancellation and owned termination policy (no audio device).");

        foreach (var forged in new[] {
            "{\"code\":\"STATIC_PREFLIGHT_READY\",\"ready_for_controlled_lab_only\":true" + claims + "}",
            "{\"code\":\"STATIC_PREFLIGHT_READY\",\"ready_for_controlled_lab_only\":false" + claims + "}",
            "{\"code\":\"VIRTUAL_ENDPOINT_NOT_FOUND\",\"ready_for_controlled_lab_only\":false" +
                claims.Replace("\"driver_signing_verified\":false", "\"driver_signing_verified\":true") + "}",
            "{\"code\":\"VIRTUAL_ENDPOINT_NOT_FOUND\",\"ready_for_controlled_lab_only\":false}",
            "{\"code\":\"bad\\nraw-id\",\"ready_for_controlled_lab_only\":false" + claims + "}"
        })
        {
            try
            {
                ParseDiagnostic(forged);
                throw new InvalidOperationException("Unsafe native readiness proof accepted.");
            }
            catch (JsonException) { /* expected fail-closed */ }
        }
    }
}
