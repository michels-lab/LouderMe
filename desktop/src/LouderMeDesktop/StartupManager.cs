using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using System.Text;

namespace LouderMeDesktop;

internal enum StartupRegistrationState { Absent, Current, Other, Unavailable, Packaged }

internal readonly record struct StartupRegistration(StartupRegistrationState State, string? Command = null);

internal static class StartupManager
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "LouderMe";
    private const int Success = 0, FileNotFound = 2;
    private const uint RegSz = 1;
    private const int MaxRegistryBytes = 65536;
    private static readonly UnicodeEncoding StrictUtf16 = new(false, false, true);

    // Read value type and exact bytes in the SAME registry operation. The
    // managed GetValue API can return its default for unsupported types and
    // GetValueKind is a separate observation. Never confuse either with
    // actual absence, and do not allocate an unbounded registry payload.
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int RegQueryValueExW(SafeRegistryHandle key, string name,
        IntPtr reserved, out uint type, [Out] byte[] data, ref uint size);

    internal static string CommandFor(string path) => $"\"{path}\" --startup";

    internal static StartupRegistration Classify(bool packaged, string? executable, object? value, bool stringKind)
    {
        if (packaged) return new(StartupRegistrationState.Packaged);
        if (string.IsNullOrWhiteSpace(executable)) return new(StartupRegistrationState.Unavailable);
        if (!stringKind) return new(StartupRegistrationState.Unavailable);
        if (value is null) return new(StartupRegistrationState.Absent);
        if (value is not string command) return new(StartupRegistrationState.Unavailable);
        return new(string.Equals(command, CommandFor(executable), StringComparison.OrdinalIgnoreCase)
            ? StartupRegistrationState.Current : StartupRegistrationState.Other, command);
    }

    internal static StartupRegistration DecodeObservation(string? executable, int status,
        uint type, ReadOnlySpan<byte> bytes, uint size)
    {
        if (string.IsNullOrWhiteSpace(executable)) return new(StartupRegistrationState.Unavailable);
        if (status == FileNotFound) return new(StartupRegistrationState.Absent);
        if (status != Success || type != RegSz || size < 2 || size > MaxRegistryBytes ||
            size > bytes.Length || size % 2 != 0)
            return new(StartupRegistrationState.Unavailable);
        // REG_SZ is not guaranteed to include a terminator in a malformed
        // registry entry. Fail closed rather than normalizing ambiguous bytes.
        var observed = bytes[..(int)size];
        if (observed[^1] != 0 || observed[^2] != 0)
            return new(StartupRegistrationState.Unavailable);
        try
        {
            string command = StrictUtf16.GetString(observed[..^2]);
            if (command.Contains('\0')) return new(StartupRegistrationState.Unavailable);
            return Classify(false, executable, command, true);
        }
        catch (DecoderFallbackException) { return new(StartupRegistrationState.Unavailable); }
    }

    public static StartupRegistration ReadRegistration()
    {
        if (StorePackageContext.IsPackaged) return new(StartupRegistrationState.Packaged);
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: false);
            if (key is null)
                return Classify(false, Environment.ProcessPath, null, true);
            var bytes = new byte[MaxRegistryBytes];
            uint size = (uint)bytes.Length;
            int status = RegQueryValueExW(key.Handle, ValueName, IntPtr.Zero,
                out uint type, bytes, ref size);
            return DecodeObservation(Environment.ProcessPath, status, type, bytes, size);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
            System.Security.SecurityException or InvalidOperationException or ArgumentException)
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

        // Real native query results distinguish missing from unsupported or
        // unreadable types, even when the API provides no decoded value.
        byte[] currentBytes = Encoding.Unicode.GetBytes(CommandFor(exe) + "\0");
        Check(DecodeObservation(exe, 0, 1, currentBytes, (uint)currentBytes.Length).State ==
            StartupRegistrationState.Current, "atomic REG_SZ observation");
        Check(DecodeObservation(exe, 2, 0, [], 0).State ==
            StartupRegistrationState.Absent, "native ERROR_FILE_NOT_FOUND");
        foreach (var (status, type, data, size) in new (int, uint, byte[], uint)[] {
            (0, 0, [], 0), (0, 2, currentBytes, (uint)currentBytes.Length),
            (0, 3, currentBytes, (uint)currentBytes.Length),
            (0, 1, [], 0), (0, 1, currentBytes, 3),
            (0, 1, currentBytes, (uint)currentBytes.Length + 2),
            (0, 1, [65, 0], 2), (0, 1, [0, 216, 0, 0], 4),
            (0, 1, [65, 0, 0, 0, 66, 0, 0, 0], 8),
            (5, 1, [], 0), (234, 1, [], 65538), (1018, 1, [], 0)
        })
            Check(DecodeObservation(exe, status, type, data, size).State ==
                StartupRegistrationState.Unavailable, "unreadable/present native registry value");
        Check(Classify(false, exe, null, false).State == StartupRegistrationState.Unavailable,
            "unsupported present value returned no managed object");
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
