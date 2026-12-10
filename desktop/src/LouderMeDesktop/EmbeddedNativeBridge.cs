namespace LouderMeDesktop;

// A process boundary, not a separate product: the same signed/validated
// executable can run a bounded read-only child of its own UI. The standalone
// bridge remains the explicit signed disposable-VM test harness. Never
// allow an embedded invocation to open a live capture/render route until the
// independent native driver and physical acceptance gate have been completed.
internal static class EmbeddedNativeBridge
{
    internal const string ChildFlag = "--native-bridge-child";
    private static readonly HashSet<string> ContractFlags = new(StringComparer.Ordinal)
    {
        "--check-native", "--check-pipeline", "--check-loopback",
        "--check-virtual-formats", "--check-route-tone", "--check-timing",
        "--check-direct-dsp", "--check-direct-gain", "--check-direct-eq",
        "--check-route-preflight", "--check-recovery", "--check-controls",
        "--check-formats", "--check-scratch"
    };

    internal static bool IsPermitted(string[] args) =>
        args.Length == 1 && (args[0] == "--diagnose-route" || ContractFlags.Contains(args[0])) ||
        args.Length == 5 && args[0] == "--diagnose-route" &&
            args[1] == "--source-id" && args[3] == "--output-id" &&
            ValidId(args[2]) && ValidId(args[4]);

    private static bool ValidId(string id) =>
        !string.IsNullOrWhiteSpace(id) && id.Length <= 1024 &&
        !id.StartsWith("--", StringComparison.Ordinal) && !id.Any(char.IsControl);

    internal static bool TryGetOwnExecutable(string? processPath, out string? executable)
    {
        executable = null;
        if (string.IsNullOrWhiteSpace(processPath) || !Path.IsPathFullyQualified(processPath) ||
            !Path.GetExtension(processPath).Equals(".exe", StringComparison.OrdinalIgnoreCase) ||
            Path.GetFileNameWithoutExtension(processPath).Equals("dotnet", StringComparison.OrdinalIgnoreCase) ||
            !File.Exists(processPath))
            return false;
        executable = processPath;
        return true;
    }

    internal static int Run(string[] args)
    {
        if (!IsPermitted(args)) return 2;
        // The desktop entry point is STA for WinForms. Keep Core Audio's
        // worker apartment consistent with the standalone MTA bridge.
        try { return Task.Run(() => LouderMeAudioBridge.Program.Run(args)).GetAwaiter().GetResult(); }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Embedded native bridge failed: " + ex.GetType().Name);
            return 1;
        }
    }

    internal static void RunHostPolicyTests()
    {
        foreach (var flag in ContractFlags)
            if (!IsPermitted([flag])) throw new InvalidOperationException("Native contract flag rejected.");
        if (!IsPermitted(["--diagnose-route"]) ||
            !IsPermitted(["--diagnose-route","--source-id","virtual","--output-id","physical"]))
            throw new InvalidOperationException("Embedded diagnostic rejected.");
        foreach (string[] bad in new string[][] {
            [], ["--confirm-experimental"], ["--probe-direct-dsp"], ["--probe-app-route"],
            ["--source-id","virtual","--output-id","physical","--boost","300","--confirm-experimental"],
            ["--diagnose-route","--source-id","virtual","--output-id","--confirm-experimental"],
            ["--diagnose-route","--source-id","virtual","--output-id","physical","--confirm-experimental"],
            ["--check-native","--interactive-controls"], ["--check-native","--diagnose-route"],
            ["--setup-apo","sid"], ["--native-lab"], ["--diagnose-route","--source-id","","--output-id","physical"],
            ["--diagnose-route","--source-id","virtual\n","--output-id","physical"]
        })
            if (IsPermitted(bad)) throw new InvalidOperationException("Active or malformed native child accepted.");
        // A renamed Portable is still the current executable, not a search
        // for a named sidecar. Environment.ProcessPath is the only production
        // caller; a dotnet host and relative/missing paths are never accepted.
        if (TryGetOwnExecutable(null, out _) || TryGetOwnExecutable("LouderMe.exe", out _) ||
            TryGetOwnExecutable(Environment.ProcessPath is null ? null :
                Path.Combine(Path.GetDirectoryName(Environment.ProcessPath)!, "dotnet.exe"), out _))
            throw new InvalidOperationException("Untrusted executable path accepted.");
    }
}
