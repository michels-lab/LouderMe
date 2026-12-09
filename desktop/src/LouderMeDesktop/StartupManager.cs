using Microsoft.Win32;

namespace LouderMeDesktop;

internal enum StartupRegistrationState { Absent, Current, Other, Unavailable, Packaged }

internal readonly record struct StartupRegistration(StartupRegistrationState State, string? Command = null);

internal static class StartupManager
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "LouderMe";

    internal static string CommandFor(string path) => $"\"{path}\" --startup";

    internal static StartupRegistration Classify(bool packaged, string? executable, object? value, bool stringKind)
    {
        if (packaged) return new(StartupRegistrationState.Packaged);
        if (string.IsNullOrWhiteSpace(executable)) return new(StartupRegistrationState.Unavailable);
        if (value is null) return new(StartupRegistrationState.Absent);
        if (!stringKind || value is not string command) return new(StartupRegistrationState.Unavailable);
        return new(string.Equals(command, CommandFor(executable), StringComparison.OrdinalIgnoreCase)
            ? StartupRegistrationState.Current : StartupRegistrationState.Other, command);
    }

    public static StartupRegistration ReadRegistration()
    {
        if (StorePackageContext.IsPackaged) return new(StartupRegistrationState.Packaged);
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: false);
            var value = key?.GetValue(ValueName, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
            var stringKind = value is null || key!.GetValueKind(ValueName) == RegistryValueKind.String;
            return Classify(false, Environment.ProcessPath, value, stringKind);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return new(StartupRegistrationState.Unavailable);
        }
    }

    // Compare the exact snapshot the owner saw before writing. This is an
    // optimistic check, not a cross-process registry transaction. Readback is
    // mandatory; never undo a concurrent external edit on failure.
    internal static void ApplyChange(StartupRegistration expected, bool enabled, bool replaceOther,
        string executable, Func<StartupRegistration> read, Action<string> write, Action remove)
    {
        if (read() != expected)
            throw new InvalidOperationException("Startup registration changed. Review the current state and retry.");
        if (expected.State is StartupRegistrationState.Unavailable or StartupRegistrationState.Packaged ||
            (expected.State == StartupRegistrationState.Other && (!enabled || !replaceOther)))
            throw new InvalidOperationException("This startup registration cannot be changed without explicit consent.");
        if (enabled && expected.State != StartupRegistrationState.Current) write(CommandFor(executable));
        if (!enabled && expected.State == StartupRegistrationState.Current) remove();
        if (read().State != (enabled ? StartupRegistrationState.Current : StartupRegistrationState.Absent))
            throw new IOException("Windows startup registration could not be verified. Review the current state.");
    }

    public static void SetEnabled(StartupRegistration expected, bool enabled, bool replaceOther)
    {
        if (StorePackageContext.IsPackaged)
            throw new NotSupportedException("Windows Store installs require Store-managed startup tasks.");
        var exe = Environment.ProcessPath
            ?? throw new InvalidOperationException("Current LouderMe executable path is unavailable.");
        ApplyChange(expected, enabled, replaceOther, exe, ReadRegistration, command =>
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKey, writable: true)
                ?? throw new InvalidOperationException("Windows startup registry key is unavailable.");
            key.SetValue(ValueName, command, RegistryValueKind.String);
        }, () =>
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            key?.DeleteValue(ValueName, throwOnMissingValue: false);
        });
    }

    internal static bool IsStartupInvocation(string[] args) =>
        args.Length == 1 && args[0].Equals("--startup", StringComparison.OrdinalIgnoreCase);

    internal static bool CanLaunchAtStartup(StartupRegistration registration) =>
        registration.State == StartupRegistrationState.Current;

    internal static void RunContractSelfTests()
    {
        const string exe = @"C:\Program Files\LouderMe\LouderMe.exe";
        const string portable = @"D:\Portable Audio\LouderMe-Portable.exe";
        object? raw = null;
        bool stringKind = true;
        bool denyWrite = false, ignoreWrite = false, ignoreRemove = false;
        int writes = 0, removes = 0;
        StartupRegistration Read() => Classify(false, exe, raw, stringKind);
        void Write(string command)
        {
            writes++;
            if (denyWrite) throw new UnauthorizedAccessException("synthetic denied write");
            if (!ignoreWrite) raw = command;
        }
        void Remove()
        {
            removes++;
            if (!ignoreRemove) raw = null;
        }
        void Change(StartupRegistration expected, bool on, bool replace = false) =>
            ApplyChange(expected, on, replace, exe, Read, Write, Remove);
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException("Startup contract failed: " + name);
        }
        void Reject(Action action, string name)
        {
            try { action(); }
            catch (Exception ex) when (ex is IOException or InvalidOperationException or UnauthorizedAccessException)
            { return; }
            throw new InvalidOperationException("Startup negative fixture accepted: " + name);
        }

        Check(Read().State == StartupRegistrationState.Absent, "absent");
        Check(!CanLaunchAtStartup(Read()), "absent cannot launch at sign-in");
        Check(Classify(true, exe, null, true).State == StartupRegistrationState.Packaged, "MSIX");
        Check(Classify(false, null, null, true).State == StartupRegistrationState.Unavailable, "missing exe");
        raw = 42; stringKind = false;
        Check(Read().State == StartupRegistrationState.Unavailable, "wrong type");
        Reject(() => Change(Read(), true), "unsupported value");
        Check(writes == 0 && removes == 0, "unsupported untouched");
        stringKind = true;
        raw = ""; Check(Read().State == StartupRegistrationState.Other, "empty entry not absent");
        raw = CommandFor(portable);
        var other = Read();
        Check(other.State == StartupRegistrationState.Other, "other copy not enabled");
        Check(!CanLaunchAtStartup(other), "other copy cannot launch");
        Reject(() => Change(other, true), "no transfer consent");
        Reject(() => Change(other, false, true), "cannot remove other copy");
        Check(writes == 0 && removes == 0 && object.Equals(raw, CommandFor(portable)), "other preserved");
        raw = "\"unexpected.exe\" --different";
        Reject(() => Change(other, true, true), "snapshot changed after consent");
        Check(writes == 0, "no stale write");
        raw = CommandFor(portable);
        Change(other, true, true);
        Check(Read().State == StartupRegistrationState.Current && writes == 1, "explicit transfer");
        Check(CanLaunchAtStartup(Read()), "current registration may launch");
        Change(Read(), true);
        Check(writes == 1, "idempotent enable");
        raw = CommandFor(exe).ToUpperInvariant();
        Check(Read().State == StartupRegistrationState.Current, "Windows path case");
        raw = CommandFor(exe) + " --native-lab";
        Check(Read().State == StartupRegistrationState.Other, "unexpected extra args");
        raw = CommandFor(exe);
        ignoreRemove = true;
        Reject(() => Change(Read(), false), "delete readback failure");
        Check(Read().State == StartupRegistrationState.Current, "failed disable remains registered");
        ignoreRemove = false;
        Change(Read(), false);
        Check(Read().State == StartupRegistrationState.Absent, "disable");
        denyWrite = true;
        Reject(() => Change(Read(), true), "permission denied");
        Check(Read().State == StartupRegistrationState.Absent, "failed enable remains absent");
        denyWrite = false; ignoreWrite = true;
        Reject(() => Change(Read(), true), "write readback failure");
        Check(Read().State == StartupRegistrationState.Absent, "unverified enable remains absent");
        ignoreWrite = false;
        Reject(() => ApplyChange(Read(), true, false, exe, Read,
            _ => raw = CommandFor(portable), Remove), "external edit during mutation");
        Check(Read().State == StartupRegistrationState.Other && object.Equals(raw, CommandFor(portable)),
            "failed readback must preserve external registration");
        raw = null; Change(Read(), true);
        Check(Read().State == StartupRegistrationState.Current, "retry enable");
        Check(IsStartupInvocation(new[] { "--STARTUP" }) &&
            !IsStartupInvocation(Array.Empty<string>()) &&
            !IsStartupInvocation(new[] { "--startup", "--native-lab" }), "exact startup invocation");
        Console.WriteLine("WINDOWS_STARTUP_REGISTRATION_CONTRACT_PASS");
    }
}
