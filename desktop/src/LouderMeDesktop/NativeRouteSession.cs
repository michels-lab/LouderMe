using System.Diagnostics;
using System.Globalization;
using System.Text;
using NAudio.CoreAudioApi;
using LouderMeAudioBridge;

namespace LouderMeDesktop;

// The user chooses BOTH endpoints. No installer, kernel operation, APO access,
// silent default-device assignment or automatic reconnect occurs in this class.
internal sealed record NativeRouteEndpoint(string Id, string Name, OwnedVirtualEndpoint.Identity Identity)
{
    internal bool IsVirtual => Identity.Type == OwnedVirtualEndpoint.Kind.OwnedLab &&
        OwnedVirtualEndpoint.IsPathHash(Identity.RootHash) && OwnedVirtualEndpoint.IsPathHash(Identity.PathHash);
    internal bool IsOutputCandidate => OwnedVirtualEndpoint.IsOutputCandidate(Identity) &&
        !Name.Contains("LouderMe Virtual", StringComparison.OrdinalIgnoreCase);
    internal bool SameEndpoint(NativeRouteEndpoint other) =>
        string.Equals(Id, other.Id, StringComparison.Ordinal) && Identity == other.Identity;
    public override string ToString() => Name;
}

internal sealed class NativeRouteSession : IAsyncDisposable
{
    private Process? _process;
    private readonly EqualizerApoEngine _legacyApo = new();
    private IDisposable? _legacyNeutralLease;
    private void ReleaseLegacyNeutralLease()
    {
        var lease = _legacyNeutralLease;
        _legacyNeutralLease = null;
        lease?.Dispose();
    }
    private Task? _stdoutDrain;
    private Task? _stderrDrain;
    private readonly SemaphoreSlim _stdinGate = new(1, 1);
    private readonly SemaphoreSlim _lifecycleGate = new(1, 1);
    private volatile bool _shutdownUnconfirmed;
    private bool _disposed;
    private uint _readyEqMask;
    private NativeRouteHeartbeat? _heartbeat;
    internal uint SupportedEqMask => IsRunning && !_shutdownUnconfirmed &&
        Volatile.Read(ref _heartbeat)?.IsLive == true
        ? Volatile.Read(ref _readyEqMask) : 0;
    internal bool CanControl => NativeRouteCapabilityWire.IsValidMask(SupportedEqMask) && _legacyNeutralLease is not null;
    internal bool ShutdownUnconfirmed => _shutdownUnconfirmed;
    internal OwnedBridgeShutdown.Outcome LastStopOutcome { get; private set; }
    internal int? LastExitCode { get; private set; }
    private TaskCompletionSource<NativeRouteTransportReceipt>? _childReceipt;
    internal NativeRouteTransportReceipt? LastTransportReceipt { get; private set; }
    internal bool CleanStopConfirmed => LastExitCode == 0 && LastTransportReceipt is not null &&
        LastStopOutcome != OwnedBridgeShutdown.Outcome.Terminated;
    private readonly SemaphoreSlim _commandGate = new(1, 1);
    private readonly object _receiptLock = new();
    private TaskCompletionSource<bool>? _pendingReceipt;
    private long _pendingReceiptId;
    private long _pendingReceiptEpoch;
    private long _nextReceiptId;
    private long _sessionEpoch;

    internal event Action<string, long>? StatusChanged;
    internal event Action<NativeRouteTelemetry, long>? TransportChanged;
    internal long SessionEpoch => Interlocked.Read(ref _sessionEpoch);

    internal bool IsRunning
    {
        get
        {
            try { return _process is { HasExited: false }; }
            catch (InvalidOperationException) { return _process is not null; }
        }
    }

    internal static IReadOnlyList<NativeRouteEndpoint> Discover()
    {
        using var enumerator = new MMDeviceEnumerator();
        var endpoints = new List<NativeRouteEndpoint>();
        using var snapshot = RenderEndpointSnapshot.ReadActive(enumerator);
        foreach (var device in snapshot.Items)
            endpoints.Add(new NativeRouteEndpoint(
                device.ID, device.FriendlyName, OwnedVirtualEndpoint.Inspect(device)));
        return endpoints.OrderByDescending(x => x.IsVirtual).ThenBy(x => x.Name).ToArray();
    }

    // Preserve an explicitly chosen endpoint only if the exact ID still exists
    // once. Never replace an unplugged Bluetooth/USB/HDMI speaker with some
    // other endpoint just because it became the only available device.
    internal static int PreferredIndex(
        IReadOnlyList<NativeRouteEndpoint> options, NativeRouteEndpoint? previous)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (previous is not null)
        {
            var selectedIndex = -1;
            for (int i = 0; i < options.Count; ++i)
            {
                if (!string.Equals(options[i].Id, previous.Id, StringComparison.Ordinal))
                    continue;
                if (selectedIndex != -1 || !options[i].SameEndpoint(previous)) return -1;
                selectedIndex = i;
            }
            return selectedIndex; // absent previous device -> explicit reselection
        }
        return -1; // The LAB requires explicit selection even if only one device exists.
    }

    internal static void ValidatePair(
        IReadOnlyCollection<NativeRouteEndpoint> endpoints, string sourceId, string outputId)
    {
        if (string.IsNullOrWhiteSpace(sourceId) || string.IsNullOrWhiteSpace(outputId) ||
            string.Equals(sourceId, outputId, StringComparison.Ordinal))
            throw new ArgumentException("Choose different virtual and physical outputs.");

        var sources = endpoints.Where(x => x.Id == sourceId).Take(2).ToArray();
        var sinks = endpoints.Where(x => x.Id == outputId).Take(2).ToArray();
        if (sources.Length != 1 || !sources[0].IsVirtual ||
            sinks.Length != 1 || !sinks[0].IsOutputCandidate)
            throw new InvalidOperationException(
                "Select exactly one installed LouderMe Virtual source and a different physical output.");
    }

    internal static (NativeRouteEndpoint Source, NativeRouteEndpoint Output) RequireSamePair(
        IReadOnlyCollection<NativeRouteEndpoint> selected, IReadOnlyCollection<NativeRouteEndpoint> live,
        string sourceId, string outputId)
    {
        ValidatePair(selected, sourceId, outputId);
        ValidatePair(live, sourceId, outputId);
        var source = selected.Single(x => x.Id == sourceId);
        var output = selected.Single(x => x.Id == outputId);
        if (!source.SameEndpoint(live.Single(x => x.Id == sourceId)) ||
            !output.SameEndpoint(live.Single(x => x.Id == outputId)))
            throw new IOException("The selected audio-device identity changed. Refresh and select again.");
        return (source, output);
    }

    internal static void RunContractSelfTests()
    {
        var owned = new OwnedVirtualEndpoint.Identity(OwnedVirtualEndpoint.Kind.OwnedLab,
            new string('a', 64), new string('b', 64));
        var physical = new OwnedVirtualEndpoint.Identity(OwnedVirtualEndpoint.Kind.Other,
            null, new string('c', 64));
        NativeRouteEndpoint[] endpoints =
        [
            new("virtual-id", "Renamed virtual source", owned),
            new("physical-id", "Speakers", physical),
            new("other-id", "USB Headset", physical with { PathHash = new string('d', 64) })
        ];
        ValidatePair(endpoints, "virtual-id", "physical-id");
        if (PreferredIndex(endpoints, null) != -1 ||
            PreferredIndex([endpoints[1]], null) != -1 ||
            PreferredIndex([], null) != -1 ||
            PreferredIndex(endpoints, endpoints[1]) != 1 ||
            PreferredIndex([endpoints[0], endpoints[1]], endpoints[2]) != -1 ||
            PreferredIndex([endpoints[1]], endpoints[2]) != -1 ||
            PreferredIndex([endpoints[1], endpoints[1]], endpoints[1]) != -1 ||
            PreferredIndex([endpoints[1] with { Identity = endpoints[2].Identity }], endpoints[1]) != -1 ||
            PreferredIndex([endpoints[1] with { Name = "Renamed speakers" }], endpoints[1]) != 0)
            throw new InvalidOperationException(
                "Native endpoint refresh silently changed or ambiguously selected a device.");

        foreach (var (src, sink) in new[]
        {
            ("physical-id", "virtual-id"), ("virtual-id", "virtual-id"),
            ("unknown-id", "physical-id"), ("virtual-id", "unknown-id"),
            ("", "physical-id"), ("physical-id", "other-id")
        })
        {
            try
            {
                ValidatePair(endpoints, src, sink);
                throw new InvalidOperationException("Invalid native audio route was accepted.");
            }
            catch (ArgumentException) { }
            catch (InvalidOperationException ex) when
                (ex.Message.StartsWith("Select exactly one", StringComparison.Ordinal)) { }
        }
        try
        {
            ValidatePair([endpoints[0], endpoints[0], endpoints[1]],
                "virtual-id", "physical-id");
            throw new InvalidOperationException("Duplicate virtual endpoint accepted.");
        }
        catch (InvalidOperationException ex) when
            (ex.Message.StartsWith("Select exactly one", StringComparison.Ordinal)) { }
        var renamed = endpoints[0] with { Name = "New display label" };
        RequireSamePair(endpoints, [renamed, endpoints[1]], "virtual-id", "physical-id");
        foreach (var replacement in new[] {
            endpoints[1] with { Identity = endpoints[2].Identity },
            endpoints[1] with { Identity = new(OwnedVirtualEndpoint.Kind.Unknown, null) },
            endpoints[1] with { Identity = owned },
            endpoints[1] with { Name = "LouderMe Virtual imitation" }
        })
        {
            bool rejected = false;
            try { RequireSamePair(endpoints, [endpoints[0], replacement], "virtual-id", "physical-id"); }
            catch (Exception ex) when (ex is IOException or InvalidOperationException) { rejected = true; }
            if (!rejected) throw new InvalidOperationException("Stale or unsafe consented output accepted.");
        }
        Console.WriteLine("PASS: GUI route selection uses PnP ancestry, retains renamed devices and rejects replacement/unknown outputs.");
        if (BuildBoostCommand(100) != "boost 100" ||
            BuildBoostCommand(300) != "boost 300" ||
            BuildEqCommand([0, 0, 0, 0, 0, 0, 0]) != "eq 0,0,0,0,0,0,0")
            throw new InvalidOperationException("Native DSP command serialization changed.");
        foreach (var invalid in new[] { 0, 99, 301, 1000 })
        {
            try { BuildBoostCommand(invalid); }
            catch (ArgumentOutOfRangeException) { continue; }
            throw new InvalidOperationException("Out-of-range live native boost accepted.");
        }
        bool invalidEqRejected = false;
        try { BuildEqCommand([0, float.NaN, 0, 0, 0, 0, 0]); }
        catch (ArgumentException) { invalidEqRejected = true; }
        if (!invalidEqRejected) throw new InvalidOperationException("Invalid native EQ command accepted.");
        OwnedBridgeShutdown.RunSelfTests();
        NativeRouteTransportReceipt.RunSelfTests();
        RunPipeLifecycleSelfTests();
        NativeRouteEvidenceSession.RunSelfTests();
        NativeRouteHeartbeat.RunSelfTests();
        NativeRouteLabForm.RunStartupCancellationSelfTests();
    }

    private static string BuildBoostCommand(int percent)
    {
        if (percent is < 100 or > 300)
            throw new ArgumentOutOfRangeException(nameof(percent));
        return "boost " + percent.ToString(CultureInfo.InvariantCulture);
    }

    private static string BuildEqCommand(IReadOnlyList<float> bands)
    {
        if (bands.Count != 7 || bands.Any(x => !float.IsFinite(x) || x is < -10 or > 10))
            throw new ArgumentException("Seven finite EQ bands between -10 and +10 dB required.");
        return "eq " + string.Join(",", bands.Select(x =>
            x.ToString("0.###", CultureInfo.InvariantCulture)));
    }

    internal async Task<NativeRouteStatus> InspectPairAsync(
        IReadOnlyCollection<NativeRouteEndpoint> snapshot,
        string sourceId, string outputId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        RequireSamePair(snapshot, Discover(), sourceId, outputId);
        var result = await NativeRouteReadiness.RunAsync(sourceId, outputId, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        RequireSamePair(snapshot, Discover(), sourceId, outputId);
        return result;
    }

    internal async Task StartAsync(
        IReadOnlyCollection<NativeRouteEndpoint> snapshot,
        string sourceId, string outputId,
        CancellationToken cancellationToken = default)
    {
        await _lifecycleGate.WaitAsync(cancellationToken);
        try
        {
            if (_disposed) throw new ObjectDisposedException(nameof(NativeRouteSession));
            if (IsRunning) throw new InvalidOperationException("Native audio route is already running or termination is unconfirmed.");
            if (_process is not null) await StopOwnedAsync(); // only reap a confirmed exited child
            // Existing managed APO must be neutral BEFORE native activation.
            // Hold the exact read lease until owned child exit is confirmed.
            _legacyNeutralLease = _legacyApo.AcquireNativeNeutralRouteLease();
            // Always begin at unity. Higher boost requires an explicit later action.
            var inspection = await InspectPairAsync(snapshot, sourceId, outputId, cancellationToken);
            if (!inspection.StaticLabPreflightReady)
                throw new InvalidOperationException(inspection.Message);
            cancellationToken.ThrowIfCancellationRequested();

            var consented = RequireSamePair(snapshot, Discover(), sourceId, outputId);
            var child = NewChild();
            child.StartInfo.RedirectStandardInput = true;
            foreach (var arg in new[] {
                "--source-id", sourceId, "--output-id", outputId, "--boost", "100",
                "--expected-source-path", consented.Source.Identity.PathHash!,
                "--expected-output-path", consented.Output.Identity.PathHash!,
                "--interactive-controls", "--confirm-experimental"
            }) child.StartInfo.ArgumentList.Add(arg);
            var started = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            // Every child starts with a fresh epoch; queued UI dispatches from a
            // previous session must not appear as this session's live counters.
            Volatile.Write(ref _readyEqMask, 0);
            long epoch = Interlocked.Increment(ref _sessionEpoch);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                _legacyApo.RequireNativeNeutralRoute();
                if (!child.Start()) throw new InvalidOperationException("Own DSP bridge could not launch.");
                _process = child; // retain ownership immediately after launch
                _shutdownUnconfirmed = false;
                LastExitCode = null;
                // The final receipt holder is per child, never shared across
                // delayed stdout callbacks from a prior process.
                var childReceipt = new TaskCompletionSource<NativeRouteTransportReceipt>(
                    TaskCreationOptions.RunContinuationsAsynchronously);
                _childReceipt = childReceipt;
                LastTransportReceipt = null;
                child.StandardInput.AutoFlush = true;
                var evidence = new NativeRouteEvidenceSession();
                var heartbeat = new NativeRouteHeartbeat();
                Volatile.Write(ref _heartbeat, heartbeat);
                _stdoutDrain = DrainAsync(child.StandardOutput, line =>
                {
                    if (!ReferenceEquals(_process, child)) return;
                    // The stdout reader is the single owner of this protocol
                    // epoch. Invalid recognized messages fault its drain and
                    // the existing pipe watcher stops only this exact child.
                    var message = evidence.Observe(line);
                    bool live = SessionEpoch == epoch && !_shutdownUnconfirmed;
                    if (message.Kind == NativeRouteEvidenceSession.Kind.Ready && live)
                    {
                        heartbeat.Ready();
                        started.TrySetResult(true);
                    }
                    else if (message.Kind == NativeRouteEvidenceSession.Kind.Terminal)
                    {
                        // Final accounting is accepted even after Stop
                        // invalidates the live UI epoch, but only after
                        // the whole ordered evidence contract validates.
                        heartbeat.Terminal();
                        childReceipt.TrySetResult(message.Terminal!);
                    }
                    else if (message.Kind == NativeRouteEvidenceSession.Kind.Control && live && heartbeat.IsLive)
                        AcceptReceipt(child, epoch, message.Control);
                    else if (message.Kind == NativeRouteEvidenceSession.Kind.Telemetry && live)
                    {
                        // Only validated telemetry renews liveness. Arbitrary
                        // diagnostics, queued controls and an open pipe do not.
                        if (!heartbeat.Telemetry())
                            throw new InvalidDataException("Native bridge telemetry resumed after its deadline.");
                        TransportChanged?.Invoke(message.Telemetry!, epoch);
                    }
                }, started);
                _stderrDrain = DrainAsync(child.StandardError, _ => { }, null);
                await started.Task.WaitAsync(TimeSpan.FromSeconds(12), cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                if (child.HasExited || !heartbeat.IsLive || _stdoutDrain.IsCompleted || _stderrDrain.IsCompleted)
                    throw new InvalidOperationException("Native bridge exited or lost its owned output pipes before a stable session.");
                _legacyApo.RequireNativeNeutralRoute();
                // Publish capabilities only after the owned process passed
                // readiness, pipe and neutral-route checks. Lifecycle owner
                // serializes this write with stop/replacement, not stdout.
                cancellationToken.ThrowIfCancellationRequested();
                Volatile.Write(ref _readyEqMask, evidence.SupportedEqMask);
                StatusChanged?.Invoke(
                    "WASAPI streams started at 100%. Real external-app audio and acoustic gain are not yet verified.", epoch);
                _ = ObserveExitAsync(child, epoch);
                _ = ObservePipeClosureAsync(child, epoch, _stdoutDrain);
                _ = ObservePipeClosureAsync(child, epoch, _stderrDrain);
                _ = WatchLiveRouteAsync(child, epoch, heartbeat);
            }
            catch
            {
                if (ReferenceEquals(_process, child)) await StopOwnedAsync();
                else child.Dispose();
                throw;
            }
        }
        finally
        {
            try { if (_process is null) ReleaseLegacyNeutralLease(); }
            finally { _lifecycleGate.Release(); }
        }
    }

    private async Task ObserveExitAsync(Process child, long epoch)
    {
        try
        {
            await child.WaitForExitAsync().ConfigureAwait(false);
            await _lifecycleGate.WaitAsync().ConfigureAwait(false);
            try
            {
                if (ReferenceEquals(_process, child) && SessionEpoch == epoch)
                {
                    // Reap on confirmed natural exit. Do not require another
                    // Stop click to collect the final owned transport receipt.
                    int exitCode = child.ExitCode;
                    await StopOwnedAsync();
                    StatusChanged?.Invoke(exitCode == 76
                        ? "Windows route changed. Bridge exited; confirm the route again before restarting."
                        : "Native bridge exited (code " + exitCode + "). No automatic reassignment or restart.", SessionEpoch);
                }
            }
            finally { _lifecycleGate.Release(); }
        }
        catch (InvalidOperationException) { }
    }

    // Unexpected EOF, read failure or malformed framing while the child
    // is alive invalidates the owned route. A stale watcher cannot stop a
    // replacement session; an ordinary child exit is reaped separately.
    internal static bool ShouldStopForPipeEnd(long epoch, long currentEpoch,
        bool sameChild, bool stillRunning, bool stopping) =>
        epoch == currentEpoch && sameChild && stillRunning && !stopping;

    private async Task ObservePipeClosureAsync(Process child, long epoch, Task pipe)
    {
        try { await pipe.ConfigureAwait(false); }
        catch (Exception) { /* A failed pipe is handled like unexpected EOF. */ }
        await _lifecycleGate.WaitAsync().ConfigureAwait(false);
        try
        {
            if (!ShouldStopForPipeEnd(epoch, SessionEpoch,
                ReferenceEquals(_process, child), IsRunning, _shutdownUnconfirmed))
                return;
            try
            {
                await StopOwnedAsync();
                StatusChanged?.Invoke(
                    "Native route stopped: an owned bridge output channel closed or became invalid.", SessionEpoch);
            }
            catch
            {
                StatusChanged?.Invoke(
                    "Native bridge output channel lost; exit NOT confirmed. Retry Stop.", SessionEpoch);
            }
        }
        finally { _lifecycleGate.Release(); }
    }

    // Handles prevent writes to existing neutral files. If APO was absent at
    // start, a new installation/config can appear later; stop the exact child
    // rather than silently stacking two audio processors or rewriting APO.
    private async Task WatchLiveRouteAsync(Process child, long epoch, NativeRouteHeartbeat heartbeat)
    {
        while (ReferenceEquals(_process, child) && SessionEpoch == epoch && IsRunning)
        {
            // Do not make liveness depend on WinForms pumping messages.
            await Task.Delay(250).ConfigureAwait(false);
            await _lifecycleGate.WaitAsync().ConfigureAwait(false);
            try
            {
                if (!ReferenceEquals(_process, child) || SessionEpoch != epoch || !IsRunning)
                    return;
                string? reason = heartbeat.IsLive ? null : heartbeat.StopReason;
                if (reason is null)
                {
                    try { _legacyApo.RequireNativeNeutralRoute(); }
                    catch (LegacyApoRouteConflictException)
                    {
                        reason = "Managed Global Boost/EQ is no longer confirmed neutral. APO was not changed.";
                    }
                }
                if (reason is null) continue;
                try
                {
                    await StopOwnedAsync().ConfigureAwait(false);
                    StatusChanged?.Invoke("Native route stopped: " + reason, SessionEpoch);
                }
                catch
                {
                    StatusChanged?.Invoke(reason + " Native exit NOT confirmed. Retry Stop.", SessionEpoch);
                }
                return;
            }
            finally { _lifecycleGate.Release(); }
        }
    }

    private void AcceptReceipt(Process child, long epoch, NativeControlReceipt receipt)
    {
        lock (_receiptLock)
        {
            if (_pendingReceipt is null ||
                _pendingReceiptEpoch != epoch ||
                !NativeRouteControlProtocol.IsCompletionForPending(
                    receipt, _pendingReceiptId, epoch, SessionEpoch,
                    ReferenceEquals(_process, child)))
                return;
            // QUEUED means stdin was parsed, not actual render-reader submission.
            var pending = _pendingReceipt;
            _pendingReceipt = null;
            if (receipt.Kind == NativeControlReceiptKind.Submitted)
                pending.TrySetResult(true);
            else
                pending.TrySetException(new IOException(
                    "Native bridge rejected the tagged DSP command."));
        }
    }

    private void FailPendingReceipt(Exception reason)
    {
        lock (_receiptLock)
        {
            var pending = _pendingReceipt;
            _pendingReceipt = null;
            pending?.TrySetException(reason);
        }
    }

    private const int MaximumPipeLineChars = 8192;

    // ReadLineAsync has no maximum. Bound protocol framing before allocating
    // an arbitrary string, and never publish a truncated final receipt.
    internal static async Task ReadBoundedLinesAsync(TextReader reader, Action<string> onLine)
    {
        var buffer = new char[1024];
        var line = new StringBuilder();
        while (true)
        {
            int count = await reader.ReadAsync(buffer.AsMemory()).ConfigureAwait(false);
            if (count == 0)
            {
                if (line.Length != 0)
                    throw new InvalidDataException("Native bridge closed with a truncated protocol line.");
                return;
            }
            for (int i = 0; i < count; i++)
            {
                char ch = buffer[i];
                if (ch == '\n')
                {
                    if (line.Length > 0 && line[line.Length - 1] == '\r') line.Length--;
                    onLine(line.ToString());
                    line.Clear();
                }
                else
                {
                    if (line.Length == MaximumPipeLineChars)
                        throw new InvalidDataException("Native bridge output exceeded its protocol line limit.");
                    line.Append(ch);
                }
            }
        }
    }

    private static async Task DrainAsync(
        TextReader reader, Action<string> onLine,
        TaskCompletionSource<bool>? started)
    {
        try
        {
            await ReadBoundedLinesAsync(reader, onLine).ConfigureAwait(false);
            started?.TrySetException(new IOException(
                "Native bridge closed before WASAPI streams started."));
        }
        catch (Exception ex)
        {
            started?.TrySetException(new IOException("Native bridge output closed.", ex));
            throw; // preserve failure for owned route and final receipt
        }
    }

    // Actual exit is authoritative for ownership. A failed/blocked reader
    // invalidates evidence but must never prevent reaping that exited child.
    internal static async Task<bool> FinishDrainAsync(Task? pipe, TimeSpan timeout)
    {
        if (pipe is null) return false;
        try { await pipe.WaitAsync(timeout); return true; }
        catch (Exception) { return false; }
    }

    private static void RunPipeLifecycleSelfTests()
    {
        var lines = new List<string>();
        ReadBoundedLinesAsync(new StringReader("ready\r\n\n" +
            new string('a', 2048) + "\nfinal\n"), lines.Add).GetAwaiter().GetResult();
        if (lines.Count != 4 || lines[0] != "ready" || lines[1] != "" ||
            lines[2].Length != 2048 || lines[3] != "final")
            throw new InvalidOperationException("Native bridge split/CRLF protocol lines were corrupted.");
        lines.Clear();
        ReadBoundedLinesAsync(new StringReader(new string('b', MaximumPipeLineChars) + "\n"),
            lines.Add).GetAwaiter().GetResult();
        if (lines.Count != 1 || lines[0].Length != MaximumPipeLineChars)
            throw new InvalidOperationException("Exact bounded native line rejected.");
        foreach (string malformed in new[] {
            new string('a', MaximumPipeLineChars + 1) + "\n",
            "NATIVE_CONTROL_SUBMITTED id=17", "NATIVE_PCM_TRANSPORT_RECEIPT queued=1"
        })
        {
            lines.Clear();
            try
            {
                ReadBoundedLinesAsync(new StringReader(malformed), lines.Add).GetAwaiter().GetResult();
                throw new InvalidOperationException("Oversized or truncated protocol line was accepted.");
            }
            catch (InvalidDataException) { }
            if (lines.Count != 0)
                throw new InvalidOperationException("Incomplete native output was published.");
        }
        var ready = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        Task failed = DrainAsync(new StringReader("ready\n"),
            _ => throw new InvalidOperationException("synthetic observer failure"), ready);
        var limit = TimeSpan.FromSeconds(1);
        if (FinishDrainAsync(failed, limit).GetAwaiter().GetResult() ||
            FinishDrainAsync(ready.Task, limit).GetAwaiter().GetResult() ||
            !FinishDrainAsync(Task.CompletedTask, limit).GetAwaiter().GetResult() ||
            FinishDrainAsync(null, limit).GetAwaiter().GetResult())
            throw new InvalidOperationException("Faulted native pipe falsely certified clean completion.");
        var retained = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        if (FinishDrainAsync(retained.Task, TimeSpan.FromMilliseconds(10)).GetAwaiter().GetResult())
            throw new InvalidOperationException("Unclosed pipe was certified.");
        retained.SetResult(true);
        if (!ShouldStopForPipeEnd(5, 5, true, true, false) ||
            ShouldStopForPipeEnd(4, 5, true, true, false) ||
            ShouldStopForPipeEnd(5, 5, false, true, false) ||
            ShouldStopForPipeEnd(5, 5, true, false, false) ||
            ShouldStopForPipeEnd(5, 5, true, true, true))
            throw new InvalidOperationException("Pipe failure could escape or stop a different native session.");
        Console.WriteLine("PASS: bounded native pipe framing, truncated receipt rejection, live pipe loss ownership and fault-tolerant final drain.");
    }

    internal Task SetBoostAsync(int percent) =>
        WriteCommandAsync(BuildBoostCommand(percent));

    internal Task SetEqualizerAsync(bool enabled, IReadOnlyList<float> bands)
    {
        if (enabled && !NativeRouteCapabilityWire.Supports(SupportedEqMask, bands))
            throw new ArgumentException("Requested EQ includes an unavailable or invalid band.", nameof(bands));
        return WriteCommandAsync(enabled ? BuildEqCommand(bands) : "eq off");
    }

    // One native mailbox snapshot resets both DSP functions to unity/bypass.
    internal Task ResetDspAsync() => WriteCommandAsync("reset");

    private async Task WriteCommandAsync(string command)
    {
        // Serialize whole round trips, but never hold the stdin lock while
        // waiting for callback confirmation: Stop must remain possible.
        // Bind intent at invocation, before either asynchronous gate. A queued
        // command from a stopped session must never change a replacement route.
        long requestedEpoch = SessionEpoch;
        Process? requestedOwner = _process;
        await _commandGate.WaitAsync();
        TaskCompletionSource<bool>? receiptSource = null;
        Process? commandOwner = null;
        long commandEpoch = 0;
        try
        {
            await _stdinGate.WaitAsync();
            try
            {
                var child = _process;
                if (child is null || !NativeRouteControlProtocol.IsCurrentCommandSession(
                    requestedEpoch, SessionEpoch, ReferenceEquals(child, requestedOwner),
                    !child.HasExited && CanControl && !_disposed))
                    throw new InvalidOperationException("Native route changed before the queued control could be sent. Reconfirm the control in the current session.");
                long id = Interlocked.Increment(ref _nextReceiptId);
                long epoch = SessionEpoch;
                commandOwner = child;
                commandEpoch = epoch;
                _legacyApo.RequireNativeNeutralRoute();
                receiptSource = new TaskCompletionSource<bool>(
                    TaskCreationOptions.RunContinuationsAsynchronously);
                lock (_receiptLock)
                {
                    _pendingReceipt = receiptSource;
                    _pendingReceiptId = id;
                    _pendingReceiptEpoch = epoch;
                }
                await child.StandardInput.WriteLineAsync(
                    NativeRouteControlProtocol.Tag(id, command)).WaitAsync(TimeSpan.FromSeconds(2));
                await child.StandardInput.FlushAsync().WaitAsync(TimeSpan.FromSeconds(2));
            }
            finally { _stdinGate.Release(); }

            // No WASAPI capture callback during silence? Then the change is
            // NOT confirmed. Stop rather than showing an incorrect Boost/EQ.
            await receiptSource.Task.WaitAsync(TimeSpan.FromSeconds(5));
            if (!NativeRouteControlProtocol.IsCurrentCommandSession(
                commandEpoch, SessionEpoch, ReferenceEquals(_process, commandOwner),
                CanControl && !_disposed))
                throw new IOException("Native route changed before the control completed.");
        }
        catch (Exception ex) when (ex is TimeoutException or IOException or
                                   InvalidOperationException or ObjectDisposedException or
                                   System.ComponentModel.Win32Exception)
        {
            try
            {
                await _lifecycleGate.WaitAsync();
                try
                {
                    // An old timed-out command cannot stop a replacement
                    // session. Retain ownership only of its exact child.
                    if (commandOwner is not null && ReferenceEquals(_process, commandOwner) &&
                        (SessionEpoch == commandEpoch || _shutdownUnconfirmed))
                        await StopOwnedAsync();
                }
                finally { _lifecycleGate.Release(); }
            }
            catch (Exception stopError)
            {
                throw new IOException("Native DSP receipt missing and bridge termination unconfirmed.",
                    new AggregateException(ex, stopError));
            }
            throw new IOException(
                "Native DSP did not confirm submitted PCM for this session.",
                ex);
        }
        finally
        {
            lock (_receiptLock)
            {
                if (ReferenceEquals(_pendingReceipt, receiptSource))
                    _pendingReceipt = null;
            }
            _commandGate.Release();
        }
    }

    internal async Task StopAsync()
    {
        await _lifecycleGate.WaitAsync();
        try { await StopOwnedAsync(); }
        finally { _lifecycleGate.Release(); }
    }

    // Called only with lifecycle gate held. Keep _process until actual exit.
    // Unknown state disables every DSP command and prevents another bridge.
    private async Task StopOwnedAsync()
    {
        await _stdinGate.WaitAsync();
        try
        {
            var child = _process;
            if (child is null) { ReleaseLegacyNeutralLease(); return; }
            _shutdownUnconfirmed = true;
            Volatile.Write(ref _heartbeat, null);
            Volatile.Write(ref _readyEqMask, 0);
            Interlocked.Increment(ref _sessionEpoch);
            FailPendingReceipt(new IOException("Native route stopped before submitted PCM confirmation."));
            try
            {
                LastStopOutcome = await OwnedBridgeShutdown.StopAsync(
                    () => child.HasExited,
                    async () =>
                    {
                        await child.StandardInput.WriteLineAsync("stop");
                        await child.StandardInput.FlushAsync();
                        child.StandardInput.Close(); // EOF independently closes bridge
                    },
                    timeout => child.WaitForExitAsync().WaitAsync(timeout),
                    () => child.Kill(entireProcessTree: true));
                LastExitCode = child.ExitCode;
                // Confirm both owned output pipes finished normally before
                // accepting final PCM evidence, but always reap actual exit.
                bool[] drained = await Task.WhenAll(
                    FinishDrainAsync(_stdoutDrain, TimeSpan.FromSeconds(2)),
                    FinishDrainAsync(_stderrDrain, TimeSpan.FromSeconds(2)));
                LastTransportReceipt = drained.All(x => x) &&
                    _childReceipt?.Task.IsCompletedSuccessfully == true
                    ? _childReceipt.Task.Result : null;
            }
            catch
            {
                StatusChanged?.Invoke("Native process exit NOT confirmed. Retry Stop; no second route is allowed.", SessionEpoch);
                throw;
            }

            _process = null;
            _childReceipt = null;
            _stdoutDrain = null;
            _stderrDrain = null;
            _shutdownUnconfirmed = false;
            ReleaseLegacyNeutralLease();
            child.Dispose();
            StatusChanged?.Invoke(CleanStopConfirmed
                ? "Native bridge exited with confirmed PCM accounting. No default-device reassignment."
                : "Owned bridge process exited; graceful stream teardown not established.", SessionEpoch);
        }
        finally { _stdinGate.Release(); }
    }

    private static Process NewChild() => new()
    {
        StartInfo = new ProcessStartInfo
        {
            FileName = NativeRouteReadiness.BridgePath,
            WorkingDirectory = Path.GetDirectoryName(NativeRouteReadiness.BridgePath)
                ?? AppContext.BaseDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        }
    };

    public async ValueTask DisposeAsync()
    {
        await _lifecycleGate.WaitAsync();
        try
        {
            await StopOwnedAsync();
            _disposed = true;
            // Pending receipt continuations may still release the managed
            // semaphores. Do not dispose them out from under those tasks.
        }
        finally { _lifecycleGate.Release(); }
    }
}
