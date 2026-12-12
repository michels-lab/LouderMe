using System.Text;

namespace LouderMeDesktop;

internal static class Program
{
    private static string DiagnosticsDirectory => DeveloperMode.DataDirectory;

    internal static string StartupCrashLogPath =>
        Path.Combine(DiagnosticsDirectory, "startup-crash.log");

    [STAThread]
    private static int Main(string[] args)
    {
        // No mutex, settings, UI or device changes in the isolated child host.
        // Do not expose the experimental live bridge from the normal product.
        if (args.Length > 0 && args[0] == EmbeddedNativeBridge.ChildFlag)
            return EmbeddedNativeBridge.Run(args[1..]);
        if (args.Contains(EmbeddedNativeBridge.ChildFlag, StringComparer.OrdinalIgnoreCase))
            return 2;
        var nativeLab = args.Any(arg => arg.Equals("--native-lab", StringComparison.OrdinalIgnoreCase));
        // The only supported standalone lab invocation is an explicit flag.
        // Never turn the normal GitHub EXE into an automatically running route.
        if (nativeLab && (args.Length != 1 || !string.Equals(args[0], "--native-lab",
                StringComparison.OrdinalIgnoreCase)))
            return 2;
        // Retired launch flags must fail before opening UI, touching settings or audio.
        if (args.Any(arg => arg.Equals("--developer", StringComparison.OrdinalIgnoreCase)
            || arg.Equals("--check-developer-contract", StringComparison.OrdinalIgnoreCase)
            || arg.Equals("--developer-smoke-test", StringComparison.OrdinalIgnoreCase)))
            return 2;
        DeveloperMode.Configure(false);
        var layoutSmokeTest = args.Any(arg =>
            arg.Equals("--layout-smoke-test", StringComparison.OrdinalIgnoreCase));
        var visualArgument = Array.FindIndex(args, arg =>
            arg.Equals("--visual-evidence", StringComparison.OrdinalIgnoreCase));
        var visualEvidence = visualArgument >= 0;
        var updaterContractTest = args.Any(arg =>
            arg.Equals("--check-update-contract", StringComparison.OrdinalIgnoreCase));
        var apoContractTest = args.Any(arg =>
            arg.Equals("--check-apo-contract", StringComparison.OrdinalIgnoreCase));
        var settingsContractTest = args.Any(arg =>
            arg.Equals("--check-settings-contract", StringComparison.OrdinalIgnoreCase));
        var storeContractTest = args.Any(arg =>
            arg.Equals("--check-store-contract", StringComparison.OrdinalIgnoreCase));
        var nativeDirectContractTest = args.Length == 1 &&
            args[0].Equals("--check-native-direct-contract", StringComparison.OrdinalIgnoreCase);
        // Explicit one-time UAC setup, intentionally performed before the
        // normal single-instance mutex and without starting the audio UI.
        if (args.Length > 0 && args[0].Equals("--setup-apo", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                if (args.Length != 2)
                    throw new ArgumentException("A Windows account SID is required.");
                new EqualizerApoEngine().SetupForUser(args[1]);
                return 0;
            }
            catch (Exception ex)
            {
                WriteStartupCrash(ex);
                MessageBox.Show(ex.Message, "LouderMe audio setup",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }
        var smokeTest = layoutSmokeTest || visualEvidence || updaterContractTest || apoContractTest || settingsContractTest || storeContractTest || nativeDirectContractTest || args.Any(arg =>
            arg.Equals("--smoke-test", StringComparison.OrdinalIgnoreCase));

        try
        {
            if (nativeDirectContractTest)
            {
                NativeDirectAudio.RunSelfTests();
                return 0;
            }
            if (updaterContractTest)
            {
                ApplicationConfiguration.Initialize();
                DesktopUpdateService.RunContractSelfTests();
                return 0;
            }
            if (apoContractTest)
            {
                EqualizerApoEngine.RunContractSelfTests();
                ApoConnectionOperation.RunSelfTests();
                ApoListeningProbe.RunSelfTests();
                ApoListeningOutputFence.RunSelfTests();
                OutputRouteEvidencePolicy.RunSelfTests();
                PlaybackRouteEpoch.RunSelfTests();
                PlaybackVolumeIntent.RunSelfTests();
                PlaybackOutputSelectionPolicy.RunSelfTests();
                OutputDeviceVisualPolicy.RunSelfTests();
                EqualizerCommitPolicy.RunSelfTests();
                BoostCommitPolicy.RunSelfTests();
                return 0;
            }
            if (settingsContractTest)
            {
                DesktopSettingsStore.RunContractSelfTests();
                StartupManager.RunContractSelfTests();
                DesktopSettingsStore.VerifyInstalledLegacyFixture();
                return 0;
            }
            if (storeContractTest)
            {
                StorePackageContext.RunContractSelfTests();
                NativeRouteReadiness.RunContractSelfTests();
                NativeRouteSession.RunContractSelfTests();
                NativeRouteTelemetry.RunContractSelfTests();
                NativeRouteControlProtocol.RunContractSelfTests();
                return 0;
            }

            // Ignore stale sign-in commands rather than launching the wrong copy.
            var startupInvocation = StartupManager.IsStartupInvocation(args);
            if (startupInvocation && !StartupManager.CanLaunchAtStartup(StartupManager.ReadRegistration()))
                return 0;

            using var mutex = new Mutex(true, nativeLab
                ? @"Local\MichelsLab.LouderMeDesktop.NativeLab"
                : @"Local\MichelsLab.LouderMeDesktop", out var firstInstance);
            if (!firstInstance)
            {
                if (!smokeTest && !startupInvocation)
                {
                    MessageBox.Show(
                        "LouderMe is already running.",
                        "LouderMe",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                return 0;
            }

            ApplicationConfiguration.Initialize();
            if (nativeLab)
            {
                // This GUI works from an extracted unsigned QA ZIP, without
                // installing MSIX, writing APO or requiring Store identity.
                // A virtual Windows endpoint still must exist separately.
                using var lab = new NativeRouteLabForm();
                Application.Run(lab);
                return 0;
            }

            using var splash = new SplashForm();
            splash.Show();
            Application.DoEvents();

            using var main = new MainForm();

            var start = Environment.TickCount64;
            while (Environment.TickCount64 - start < 520)
            {
                Application.DoEvents();
                Thread.Sleep(16);
            }

            if (visualEvidence)
            {
                if (visualArgument + 1 >= args.Length || string.IsNullOrWhiteSpace(args[visualArgument + 1]))
                    throw new ArgumentException("--visual-evidence requires a destination directory.");
                var splashDestination = Path.GetFullPath(args[visualArgument + 1]);
                Directory.CreateDirectory(splashDestination);
                splash.CaptureMeasuredEvidence(splashDestination);
            }
            splash.Close();
            if (visualEvidence)
            {
                if (visualArgument + 1 >= args.Length ||
                    string.IsNullOrWhiteSpace(args[visualArgument + 1]))
                    throw new ArgumentException("--visual-evidence requires a destination directory.");

                var visualResult = 0;
                var destination = Path.GetFullPath(args[visualArgument + 1]);
                main.Shown += (_, _) => main.BeginInvoke((Action)(() =>
                {
                    try
                    {
                        main.CaptureVisualEvidence(destination);
                    }
                    catch (Exception ex)
                    {
                        WriteStartupCrash(ex);
                        visualResult = 1;
                    }
                    finally { main.Close(); }
                }));
                Application.Run(main);
                return visualResult;
            }
            if (layoutSmokeTest)
            {
                var layoutResult = 0;
                main.Shown += (_, _) => main.BeginInvoke((Action)(() =>
                {
                    try
                    {
                        main.AssertCompactLayout();
                    }
                    catch (Exception ex)
                    {
                        WriteStartupCrash(ex);
                        layoutResult = 1;
                    }
                    finally { main.Close(); }
                }));
                Application.Run(main);
                return layoutResult;
            }
            Application.Run(main);
            return 0;
        }
        catch (Exception ex)
        {
            WriteStartupCrash(ex);

            // Test-only diagnostics are surfaced to the build log. A red
            // contract must identify the failing assertion, not just exit 1.
            if (updaterContractTest) Console.Error.WriteLine(ex.ToString());
            if (!smokeTest)
            {
                MessageBox.Show(
                    "LouderMe could not start. A diagnostic log was saved to:\n\n" +
                    StartupCrashLogPath + "\n\n" +
                    ex.GetType().Name + ": " + ex.Message,
                    "LouderMe startup error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return 1;
        }
    }

    private static void WriteStartupCrash(Exception exception)
    {
        if (DeveloperMode.Enabled)
            DeveloperRuntimeEvidence.TryRecord("APP_STARTUP_EXCEPTION");
        try
        {
            Directory.CreateDirectory(DiagnosticsDirectory);
            var report = new StringBuilder()
                .AppendLine($"UTC: {DateTimeOffset.UtcNow:O}")
                .AppendLine($"Version: {Application.ProductVersion}")
                .AppendLine($"OS: {Environment.OSVersion}")
                .AppendLine($"64-bit process: {Environment.Is64BitProcess}")
                .AppendLine($"Base directory: {AppContext.BaseDirectory}")
                .AppendLine()
                .AppendLine(exception.ToString())
                .ToString();
            File.WriteAllText(StartupCrashLogPath, report);
        }
        catch
        {
            // Startup diagnostics must never hide the original exception.
        }
    }
}
