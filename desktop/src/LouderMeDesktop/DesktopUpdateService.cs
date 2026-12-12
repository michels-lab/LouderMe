using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;

namespace LouderMeDesktop;

internal sealed record DesktopUpdateManifest(
    int schema,
    string product,
    string platform,
    string channel,
    string versionName,
    string installerUrl,
    string installerSha256,
    string portableUrl,
    string portableSha256,
    string releaseUrl);

internal sealed record DesktopUpdateCheck(
    bool UpdateAvailable,
    Version CurrentVersion,
    Version LatestVersion,
    DesktopUpdateManifest? Manifest,
    string Message);

internal sealed class DesktopUpdateService
{
    private const string FeedUrl =
        "https://raw.githubusercontent.com/michels-lab/LouderME-Releases/main/louderme-desktop/latest.json";

    // LouderMe must never read another application's release feed.
    private const string OfficialDownloadPath =
        "/michels-lab/LouderME-Releases/releases/download/";
    private const string OfficialReleasePath =
        "/michels-lab/LouderME-Releases/releases/tag/";
    private const long MaxInstallerBytes = 256L * 1024 * 1024;

    private readonly HttpClient _http = new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(30),
    };
    private const int MaxManifestBytes = 64 * 1024;
    internal DesktopUpdateSession Session { get; } = new();

    public string CurrentVersionText
    {
        get
        {
            var productVersion = Application.ProductVersion;
            var clean = productVersion.Split('+')[0].Trim();
            return Version.TryParse(clean, out var parsed)
                ? $"{parsed.Major}.{parsed.Minor}.{parsed.Build}"
                : clean;
        }
    }

    public async Task<DesktopUpdateCheck> CheckAsync(CancellationToken cancellationToken = default)
    {
        StorePackageContext.RejectExternalInstaller();
        var current = ParseVersion(CurrentVersionText);

        var manifest = await FetchUpdateManifestAsync(cancellationToken);

        ValidateManifest(manifest);

        var latest = ParseVersion(manifest.versionName);
        var available = latest > current;

        return new DesktopUpdateCheck(
            available,
            current,
            latest,
            manifest,
            available
                ? $"LouderMe Desktop v{latest} is available."
                : $"LouderMe Desktop v{current} is current.");
    }

    private async Task<DesktopUpdateManifest> FetchUpdateManifestAsync(
        CancellationToken cancellationToken)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromSeconds(30));
        using var request = new HttpRequestMessage(HttpMethod.Get, FeedUrl);
        // Do not intentionally reuse cached feed consent after a publisher
        // withdrawal or replacement. CDN freshness cannot be guaranteed.
        request.Headers.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue
        { NoCache = true, NoStore = true, MaxAge = TimeSpan.Zero };
        using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength > MaxManifestBytes)
            throw new InvalidDataException("Update feed exceeds safe size.");
        await using var input = await response.Content.ReadAsStreamAsync(deadline.Token);
        using var bytes = new MemoryStream();
        var buffer = new byte[4096];
        while (true)
        {
            int count = await input.ReadAsync(buffer, deadline.Token);
            if (count == 0) break;
            if (bytes.Length + count > MaxManifestBytes)
                throw new InvalidDataException("Update feed exceeds safe size.");
            bytes.Write(buffer, 0, count);
        }
        return ParseManifest(bytes.ToArray());
    }

    // Both sides of download must still match the entire consented
    // release, not just its installer version or checksum. A withdrawn,
    // replaced or unreachable feed requires a new explicit check.
    internal async Task VerifySelectedManifestAsync(DesktopUpdateManifest selected,
        CancellationToken cancellationToken)
    {
        StorePackageContext.RejectExternalInstaller();
        ValidateManifest(selected);
        var latest = await FetchUpdateManifestAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        RequireSameManifest(selected, latest, ParseVersion(CurrentVersionText));
    }

    private static void RequireSameManifest(DesktopUpdateManifest selected,
        DesktopUpdateManifest latest, Version current)
    {
        ValidateManifest(selected);
        ValidateManifest(latest);
        if (ParseVersion(selected.versionName) <= current || selected != latest)
            throw new InvalidDataException("Stable release changed or is no longer newer. Check updates and confirm again.");
    }

    // Schema 1 is a closed, canonical wire contract. In particular duplicate
    // and case-variant properties must never silently override a checksum,
    // channel, version or asset identity. Parse the raw UTF-8 bytes directly.
    internal static DesktopUpdateManifest ParseManifest(ReadOnlyMemory<byte> utf8)
    {
        if (utf8.Length == 0 || utf8.Length > MaxManifestBytes)
            throw new InvalidDataException("Update feed exceeds safe bounds or is empty.");
        try
        {
            // Reject malformed UTF-8 even in strings that would otherwise
            // be ignored or replaced by a permissive decoder.
            _ = new System.Text.UTF8Encoding(false, true).GetCharCount(utf8.Span);
            using var doc = JsonDocument.Parse(utf8, new JsonDocumentOptions { MaxDepth = 4 });
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("Update feed must be a JSON object.");
            var expected = new HashSet<string>(StringComparer.Ordinal)
            {
                "schema", "product", "platform", "channel", "versionName",
                "installerUrl", "installerSha256", "portableUrl", "portableSha256", "releaseUrl"
            };
            foreach (var property in doc.RootElement.EnumerateObject())
            {
                if (!expected.Remove(property.Name))
                    throw new InvalidDataException("Update feed contains duplicate, unknown or noncanonical fields.");
                if (property.Name == "schema")
                {
                    if (property.Value.ValueKind != JsonValueKind.Number ||
                        !property.Value.TryGetInt32(out _))
                        throw new InvalidDataException("Update schema must be an integer.");
                }
                else if (property.Value.ValueKind != JsonValueKind.String)
                    throw new InvalidDataException("Update manifest fields must be strings.");
            }
            if (expected.Count != 0)
                throw new InvalidDataException("Update feed is incomplete.");
            var manifest = doc.RootElement.Deserialize<DesktopUpdateManifest>()
                ?? throw new InvalidDataException("Update feed is empty.");
            ValidateManifest(manifest);
            return manifest;
        }
        catch (Exception ex) when (ex is JsonException or System.Text.DecoderFallbackException)
        {
            throw new InvalidDataException("Update feed is not valid canonical UTF-8 JSON.", ex);
        }
    }


    private static bool IsOfficialUrl(string? candidate, string requiredPath)
    {
        return Uri.TryCreate(candidate, UriKind.Absolute, out var uri) &&
            uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) &&
            uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase) &&
            uri.IsDefaultPort && uri.UserInfo.Length == 0 &&
            uri.Query.Length == 0 && uri.Fragment.Length == 0 &&
            uri.AbsolutePath.StartsWith(requiredPath, StringComparison.Ordinal);
    }

    // Fail closed if the feed points at Michel's Life, a lookalike repository
    // or another app. A SHA-256 alone is not a publisher identity check.
    private static void ValidateManifest(DesktopUpdateManifest manifest)
    {
        if (manifest.schema != 1 ||
            !string.Equals(manifest.product, "LouderMe Desktop", StringComparison.Ordinal) ||
            !string.Equals(manifest.channel, "stable", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(manifest.platform, "windows-x64", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("LouderMe update feed product, schema or channel mismatch.");

        if (string.IsNullOrWhiteSpace(manifest.versionName))
            throw new InvalidDataException("LouderMe update feed has no version.");
        _ = ParseVersion(manifest.versionName);

        if (!IsOfficialUrl(manifest.installerUrl, OfficialDownloadPath) ||
            !IsOfficialUrl(manifest.portableUrl, OfficialDownloadPath) ||
            !IsOfficialUrl(manifest.releaseUrl, OfficialReleasePath) ||
            manifest.installerSha256 is null || manifest.installerSha256.Length != 64 ||
            !manifest.installerSha256.All(Uri.IsHexDigit) ||
            manifest.portableSha256 is null || manifest.portableSha256.Length != 64 ||
            !manifest.portableSha256.All(Uri.IsHexDigit))
            throw new InvalidDataException("LouderMe update feed contains an untrusted release URL or checksum.");
        var release = new Uri(manifest.releaseUrl);
        string tag = release.AbsolutePath[OfficialReleasePath.Length..];
        string version = System.Text.RegularExpressions.Regex.Escape(manifest.versionName);
        if (!System.Text.RegularExpressions.Regex.IsMatch(tag,
            @"\A(?:louderme-desktop-v" + version +
            @"|louderme-android-v[0-9]+\.[0-9]+\.[0-9]+-desktop-v" + version + @")\z") ||
            new Uri(manifest.installerUrl).AbsolutePath !=
                OfficialDownloadPath + tag + "/LouderMe-Setup-v" + manifest.versionName + ".exe" ||
            new Uri(manifest.portableUrl).AbsolutePath !=
                OfficialDownloadPath + tag + "/LouderMe-Portable-v" + manifest.versionName + ".exe")
            throw new InvalidDataException("Update assets and release tag must bind the same LouderMe version.");
    }

    internal static void RunContractSelfTests()
    {
        const string assetRoot = "https://github.com/michels-lab/LouderME-Releases/releases/download/louderme-android-v0.1.15-desktop-v0.1.21/";
        var good = new DesktopUpdateManifest(
            1, "LouderMe Desktop", "windows-x64", "stable", "0.1.21",
            assetRoot + "LouderMe-Setup-v0.1.21.exe", new string('a', 64),
            assetRoot + "LouderMe-Portable-v0.1.21.exe", new string('b', 64),
            "https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.15-desktop-v0.1.21");
        ValidateManifest(good);
        string json = JsonSerializer.Serialize(good);
        if (ParseManifest(System.Text.Encoding.UTF8.GetBytes(json)) != good)
            throw new InvalidOperationException("Canonical stable manifest failed round trip.");
        foreach (var badJson in new[]
        {
            json.Insert(1, "\"schema\":1,"),
            json.Insert(1, "\"installerSha256\":\"" + good.installerSha256 + "\","),
            json.Replace("\"installerSha256\"", "\"InstallerSha256\""),
            json.Insert(1, "\"InstallerSha256\":\"bad\","),
            json.Insert(1, "\"unrecognized\":1,"),
            json.Replace("\"schema\":1", "\"schema\":\"1\""),
            json.Replace("\"channel\":\"stable\"", "\"channel\":null"),
            json.Replace(",\"channel\":\"stable\"", ""),
            "[]", "{}",
            json + " {}"
        })
        {
            try
            {
                _ = ParseManifest(System.Text.Encoding.UTF8.GetBytes(badJson));
                throw new InvalidOperationException("Ambiguous/incomplete update feed accepted.");
            }
            catch (InvalidDataException) { }
        }
        byte[] invalidUtf8 = System.Text.Encoding.UTF8.GetBytes(json);
        invalidUtf8[Array.IndexOf(invalidUtf8, (byte)'L')] = 0xff;
        foreach (var invalid in new[] { invalidUtf8, new byte[MaxManifestBytes + 1], Array.Empty<byte>() })
        {
            try { _ = ParseManifest(invalid); throw new InvalidOperationException("Invalid feed bytes accepted."); }
            catch (InvalidDataException) { }
        }
        RequireSameManifest(good, good with { }, new Version(0, 1, 20));
        foreach (var replacement in new[] {
            good with { installerSha256 = new string('c', 64) },
            good with { portableSha256 = new string('d', 64) },
            good with {
                releaseUrl = good.releaseUrl.Replace("android-v0.1.15", "android-v0.1.16"),
                installerUrl = good.installerUrl.Replace("android-v0.1.15", "android-v0.1.16"),
                portableUrl = good.portableUrl.Replace("android-v0.1.15", "android-v0.1.16")
            },
            good with {
                versionName = "0.1.20",
                releaseUrl = good.releaseUrl.Replace("desktop-v0.1.21", "desktop-v0.1.20"),
                installerUrl = good.installerUrl.Replace("0.1.21", "0.1.20"),
                portableUrl = good.portableUrl.Replace("0.1.21", "0.1.20")
            }
        })
        {
            ValidateManifest(replacement); // valid but not consented
            try
            {
                RequireSameManifest(good, replacement, new Version(0, 1, 20));
                throw new InvalidOperationException("Changed stable manifest accepted.");
            }
            catch (InvalidDataException) { }
        }
        try
        {
            RequireSameManifest(good, good, new Version(0, 1, 21));
            throw new InvalidOperationException("Already installed version remained authorized.");
        }
        catch (InvalidDataException) { }
        DesktopUpdateSession.RunSelfTests(good);
        DesktopUpdatePanelController.RunSelfTests(good);
        Console.WriteLine("WINDOWS_UPDATE_MANIFEST_STRICT_CONTRACT_PASS");
        var badFeeds = new[]
        {
            good with { product = "Michel's Life" },
            good with { channel = "beta" },
            good with { platform = "android" },
            good with { installerUrl = "https://github.com/michels-lab/michel-s-life-releases/releases/download/v-test/LouderMe.exe" },
            good with { installerUrl = "http://github.com/michels-lab/LouderME-Releases/releases/download/v-test/LouderMe.exe" },
            good with { installerUrl = "https://evil.example/michels-lab/LouderME-Releases/releases/download/v-test/LouderMe.exe" },
            good with { releaseUrl = "https://github.com/michels-lab/michel-s-life-releases/releases/tag/v-test" },
            good with { installerSha256 = "wrong" },
            good with { versionName = "../other-app" },
            good with { installerUrl = good.portableUrl },
            good with { installerUrl = good.installerUrl + "?download=1" },
            good with { installerUrl = good.installerUrl.Replace("github.com", "github.com:8443") },
            good with { installerUrl = good.installerUrl.Replace("v0.1.21.exe", "v0.1.20.exe") },
            good with { releaseUrl = good.releaseUrl.Replace("android-v0.1.15", "android-v0.1.14") },
            good with { versionName = "v0.1.21" },
            good with { versionName = "00.1.21" }
        };
        foreach (var bad in badFeeds)
        {
            bool rejected = false;
            try { ValidateManifest(bad); }
            catch (InvalidDataException) { rejected = true; }
            if (!rejected) throw new InvalidOperationException("Cross-app or malformed update feed was accepted.");
        }
        var initial = new Uri(good.installerUrl);
        if (!IsTrustedAssetHop(initial, initial) ||
            !IsTrustedAssetHop(new Uri("https://release-assets.githubusercontent.com/fixture?token=fixture"), initial) ||
            IsTrustedAssetHop(new Uri("https://evil.example/fixture"), initial) ||
            IsTrustedAssetHop(new Uri("http://release-assets.githubusercontent.com/fixture"), initial) ||
            IsTrustedAssetHop(new Uri("https://release-assets.githubusercontent.com:8443/fixture"), initial) ||
            IsTrustedAssetHop(new Uri("https://github.com/another-repo"), initial))
            throw new InvalidOperationException("Installer redirect trust boundary failed.");
        RunAtomicInstallerDownloadTestsAsync().GetAwaiter().GetResult();
        string launchFixture = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "LouderMe-Setup-v0.1.21.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(launchFixture)!);
        try
        {
            byte[] data = [1, 2, 3, 4];
            File.WriteAllBytes(launchFixture, data);
            var manifest = good with { installerSha256 = Convert.ToHexStringLower(SHA256.HashData(data)) };
            using (var verified = OpenVerifiedInstallerForLaunchAsync(launchFixture, manifest, new Version(0, 1, 20), CancellationToken.None).GetAwaiter().GetResult())
            {
                try { File.WriteAllBytes(launchFixture, [9]); throw new InvalidOperationException("Verified installer was writable."); }
                catch (IOException) { }
            }
            foreach (var current in new[] { new Version(0, 1, 21), new Version(0, 1, 22) })
            {
                try { using var rejected = OpenVerifiedInstallerForLaunchAsync(launchFixture, manifest, current, CancellationToken.None).GetAwaiter().GetResult(); throw new InvalidOperationException("Non-newer installer accepted."); }
                catch (InvalidDataException) { }
            }
            using (var cancelled = new CancellationTokenSource())
            {
                cancelled.Cancel();
                try
                {
                    using var rejected = OpenVerifiedInstallerForLaunchAsync(launchFixture, manifest,
                        new Version(0, 1, 20), cancelled.Token).GetAwaiter().GetResult();
                    throw new InvalidOperationException("Cancelled preparation accepted.");
                }
                catch (OperationCanceledException) { }
            }
            // Both cancellation and disposal release the file; no stale
            // preparation may retain a lock or issue a second launch.
            int issued = 0;
            var held = OpenVerifiedInstallerForLaunchAsync(launchFixture, manifest,
                new Version(0, 1, 20), CancellationToken.None).GetAwaiter().GetResult();
            using (var prepared = new PreparedInstaller(held, () => issued++))
            {
                prepared.Launch();
                try { prepared.Launch(); throw new Exception("Prepared installer launched twice."); }
                catch (InvalidOperationException) { }
            }
            if (issued != 1) throw new InvalidOperationException("Prepared launch ownership failed.");
            File.WriteAllBytes(launchFixture, [9]);
            try { using var rejected = OpenVerifiedInstallerForLaunchAsync(launchFixture, manifest, new Version(0, 1, 20), CancellationToken.None).GetAwaiter().GetResult(); throw new InvalidOperationException("Tampered launch accepted."); }
            catch (InvalidDataException) { }
        }
        finally { Directory.Delete(Path.GetDirectoryName(launchFixture)!, true); }
        Console.WriteLine("PASS: official LouderMe feed, publisher URLs, SHA-256 and atomic installer download.");
    }

    // Hermetic file-backed regression checks: no network or real installer.
    private static async Task RunAtomicInstallerDownloadTestsAsync()
    {
        string dir = Path.Combine(Path.GetTempPath(), "LouderMe-Update-Test-" +
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            byte[] valid = System.Text.Encoding.UTF8.GetBytes(
                "LouderMe installer fixture: only a matching digest can publish");
            string sha = Convert.ToHexStringLower(SHA256.HashData(valid));
            string target = Path.Combine(dir, "LouderMe-Setup-v0.1.18.exe");

            static void Preserved(string dir, string path, byte[] data)
            {
                if (!File.ReadAllBytes(path).AsSpan().SequenceEqual(data) ||
                    Directory.EnumerateFiles(dir, "*.part").Any())
                    throw new InvalidOperationException(
                        "Failed transfer replaced a verified installer or left staging bytes.");
            }
            using (var good = new MemoryStream(valid, writable: false))
            {
                string result = await SaveVerifiedInstallerAsync(good, target, sha,
                    valid.LongLength, null, CancellationToken.None);
                if (result != target) throw new InvalidOperationException("Wrong update target.");
                Preserved(dir, target, valid);
            }
            using (var badHash = new MemoryStream(new byte[] { 1, 2, 3 }))
            {
                try
                {
                    await SaveVerifiedInstallerAsync(badHash, target, sha, 3,
                        null, CancellationToken.None);
                    throw new InvalidOperationException("Bad update SHA was accepted.");
                }
                catch (InvalidDataException) { }
                Preserved(dir, target, valid);
            }
            using (var truncated = new MemoryStream(valid, writable: false))
            {
                try
                {
                    await SaveVerifiedInstallerAsync(truncated, target, sha,
                        valid.LongLength + 1, null, CancellationToken.None);
                    throw new InvalidOperationException("Truncated download was accepted.");
                }
                catch (InvalidDataException) { }
                Preserved(dir, target, valid);
            }
            using (var oversize = new MemoryStream(valid, writable: false))
            {
                try
                {
                    await SaveVerifiedInstallerAsync(oversize, target, sha,
                        MaxInstallerBytes + 1, null, CancellationToken.None);
                    throw new InvalidOperationException("Oversize download was accepted.");
                }
                catch (InvalidDataException) { }
                Preserved(dir, target, valid);
            }
            using (var cancelled = new MemoryStream(valid, writable: false))
            using (var cancel = new CancellationTokenSource())
            {
                cancel.Cancel();
                try
                {
                    await SaveVerifiedInstallerAsync(cancelled, target, sha,
                        valid.LongLength, null, cancel.Token);
                    throw new InvalidOperationException("Cancelled update was accepted.");
                }
                catch (OperationCanceledException) { }
                Preserved(dir, target, valid);
            }
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    public async Task<string> DownloadInstallerAsync(
        DesktopUpdateManifest manifest,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default)
    {
        StorePackageContext.RejectExternalInstaller();
        ValidateManifest(manifest);
        if (ParseVersion(manifest.versionName) <= ParseVersion(CurrentVersionText))
            throw new InvalidDataException("Installer is not newer than this installation.");
        var updateDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Michel's Lab",
            "LouderMe",
            "Updates");
        Directory.CreateDirectory(updateDirectory);

        var target = Path.Combine(
            updateDirectory,
            $"LouderMe-Setup-v{manifest.versionName}.exe");

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromMinutes(5));
        using var response = await OpenOfficialAssetAsync(manifest.installerUrl, deadline.Token);
        if (response.StatusCode != System.Net.HttpStatusCode.OK)
            throw new InvalidDataException("Unexpected installer response status.");

        await using var input = await response.Content.ReadAsStreamAsync(deadline.Token);
        return await SaveVerifiedInstallerAsync(
            input, target, manifest.installerSha256,
            response.Content.Headers.ContentLength, progress, deadline.Token);
    }

    private static bool IsTrustedAssetHop(Uri candidate, Uri initial) =>
        candidate.IsAbsoluteUri && candidate.Scheme == Uri.UriSchemeHttps &&
        candidate.IsDefaultPort && candidate.UserInfo.Length == 0 &&
        candidate.Fragment.Length == 0 &&
        (candidate.AbsoluteUri == initial.AbsoluteUri ||
         candidate.Host is "release-assets.githubusercontent.com" or "objects.githubusercontent.com");

    private async Task<HttpResponseMessage> OpenOfficialAssetAsync(string assetUrl, CancellationToken token)
    {
        var initial = new Uri(assetUrl);
        var current = initial;
        for (int hop = 0; hop < 6; hop++)
        {
            if (!IsTrustedAssetHop(current, initial))
                throw new InvalidDataException("Installer redirect left the official GitHub asset hosts.");
            var response = await _http.GetAsync(current, HttpCompletionOption.ResponseHeadersRead, token);
            if ((int)response.StatusCode is not (301 or 302 or 303 or 307 or 308))
                return response;
            using (response)
            {
                var location = response.Headers.Location ??
                    throw new InvalidDataException("Installer redirect has no destination.");
                current = location.IsAbsoluteUri ? location : new Uri(current, location);
            }
        }
        throw new InvalidDataException("Installer redirect limit exceeded.");
    }

    // Never truncate a previous verified executable. Stage untrusted bytes
    // on the same volume under a non-executable .part name; only a complete,
    // SHA-matching candidate may atomically replace the final .exe.
    private static async Task<string> SaveVerifiedInstallerAsync(
        Stream input, string target, string expectedSha256,
        long? declaredBytes, IProgress<int>? progress,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        cancellationToken.ThrowIfCancellationRequested();
        if (declaredBytes.HasValue &&
            (declaredBytes.Value <= 0 || declaredBytes.Value > MaxInstallerBytes))
            throw new InvalidDataException("Installer Content-Length exceeds the safe bound.");

        string directory = Path.GetDirectoryName(target)
            ?? throw new ArgumentException("Installer target has no parent.", nameof(target));
        string stage = Path.Combine(directory, ".LouderMe-" +
            Guid.NewGuid().ToString("N") + ".part");
        try
        {
            long copied = 0;
            await using (var output = new FileStream(
                stage, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                bufferSize: 128 * 1024, useAsync: true))
            {
                var buffer = new byte[128 * 1024];
                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    int read = await input.ReadAsync(buffer, cancellationToken);
                    if (read == 0) break;
                    if (copied + read > MaxInstallerBytes ||
                        (declaredBytes.HasValue && copied + read > declaredBytes.Value))
                        throw new InvalidDataException("Installer exceeded declared or safe byte count.");
                    await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                    copied += read;
                    if (declaredBytes is > 0)
                        progress?.Report((int)Math.Clamp(
                            copied * 100 / declaredBytes.Value, 0, 99));
                }
                await output.FlushAsync(cancellationToken);
            }
            if (copied == 0 || (declaredBytes.HasValue && copied != declaredBytes.Value))
                throw new InvalidDataException("Installer download was empty or truncated.");
            string actual = await ComputeSha256Async(stage, cancellationToken);
            if (!actual.Equals(expectedSha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(
                    "Installer SHA-256 mismatch; prior verified installer preserved.");
            cancellationToken.ThrowIfCancellationRequested();
            File.Move(stage, target, overwrite: true);
            progress?.Report(100);
            return target;
        }
        finally
        {
            try { if (File.Exists(stage)) File.Delete(stage); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static async Task<FileStream> OpenVerifiedInstallerForLaunchAsync(string path,
        DesktopUpdateManifest manifest, Version current, CancellationToken token)
    {
        ValidateManifest(manifest);
        if (ParseVersion(manifest.versionName) <= current ||
            Path.GetFileName(path) != $"LouderMe-Setup-v{manifest.versionName}.exe")
            throw new InvalidDataException("Refused stale or incorrectly named installer.");
        token.ThrowIfCancellationRequested();
        // Hold a read-only, non-delete/non-write share from verification
        // through the final UI consent check and actual shell launch.
        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            bufferSize: 128 * 1024, options: FileOptions.Asynchronous | FileOptions.SequentialScan);
        try
        {
            if (stream.Length <= 0 || stream.Length > MaxInstallerBytes)
                throw new InvalidDataException("Installer size changed after download; launch refused.");
            var digest = await SHA256.HashDataAsync(stream, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            if (!Convert.ToHexStringLower(digest).Equals(manifest.installerSha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Installer changed after download; launch refused.");
            return stream;
        }
        catch { stream.Dispose(); throw; }
    }

    // The prepared operation owns its verified file until the UI either
    // authorizes the one-shot shell call or abandons the operation.
    internal sealed class PreparedInstaller : IDisposable
    {
        private readonly IDisposable? _hold;
        private readonly Action _launch;
        private bool _disposed;
        private bool _issued;
        internal PreparedInstaller(IDisposable? hold, Action launch)
        {
            _hold = hold;
            _launch = launch;
        }
        internal void Launch()
        {
            if (_disposed || _issued)
                throw new InvalidOperationException("Prepared installer is no longer launchable.");
            _issued = true;
            _launch();
        }
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _hold?.Dispose();
        }
    }

    internal Task<PreparedInstaller> PrepareInstallerAsync(string path,
        DesktopUpdateManifest manifest, CancellationToken token)
    {
        StorePackageContext.RejectExternalInstaller();
        var current = ParseVersion(CurrentVersionText);
        string fullPath = Path.GetFullPath(path);
        // Even opening a file or hashing a cached local executable can
        // block. No WinForms state or shell launch is accessed by the worker.
        return Task.Run(async () =>
        {
            var verified = await OpenVerifiedInstallerForLaunchAsync(fullPath, manifest, current, token)
                .ConfigureAwait(false);
            return new PreparedInstaller(verified, () =>
            {
                StorePackageContext.RejectExternalInstaller();
                using var process = Process.Start(new ProcessStartInfo
                {
                    FileName = fullPath,
                    UseShellExecute = true,
                }) ?? throw new InvalidOperationException("Windows could not launch the LouderMe installer.");
            });
        }, token);
    }

    public static void OpenReleasePage(DesktopUpdateManifest manifest)
    {
        ValidateManifest(manifest);
        Process.Start(new ProcessStartInfo
        {
            FileName = manifest.releaseUrl,
            UseShellExecute = true,
        });
    }

    private static Version ParseVersion(string value)
    {
        if (value is not null && System.Text.RegularExpressions.Regex.IsMatch(value, @"\A[0-9]+\.[0-9]+\.[0-9]+\z") &&
            Version.TryParse(value, out var version) && version.ToString(3) == value)
            return version;

        throw new InvalidDataException($"Invalid LouderMe version: {value}");
    }

    private static async Task<string> ComputeSha256Async(
        string path,
        CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken);
        return Convert.ToHexStringLower(hash);
    }
}
