using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using NAudio.CoreAudioApi;

namespace LouderMeAudioBridge;

// Read-only PnP ancestry, not a display-name heuristic or signature
// attestation. The VM runner separately verifies the signed kit.
internal static class OwnedVirtualEndpoint
{
    internal const string HardwareId = @"Root\LouderMe_VirtualRender_Lab";
    internal const string Service = "louderme_virtualrender_lab";
    internal enum Kind { Unknown, Other, OwnedLab }
    internal readonly record struct Identity(Kind Type, string? RootHash, string? PathHash = null);
    internal sealed record Node(string Id, string[]? HardwareIds, string? ServiceName);
    private static readonly PropertyKey InstanceId =
        new(new Guid("78c34fc8-104a-4aca-9ea4-524d52996e57"), 256);
    private static readonly Guid DevicePropertySet = new("a45c254e-df1c-4efd-8020-67d146a850e0");
    private const uint Success = 0, NoSuchValue = 0x25;
    private const uint StringType = 0x12, StringListType = 0x2012;
    private const int MaxDepth = 24, MaxId = 1024, MaxProperty = 8192;
    private static readonly Identity Unknown = new(Kind.Unknown, null);

    internal static string HashRoot(string id) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(id.ToUpperInvariant())));

    // DevCon generates a class-based root instance ID (e.g. ROOT\MEDIA)
    // and writes the hardware ID separately. They are NOT the same ID.
    private static bool IsRootInstance(string id) =>
        id.StartsWith(@"ROOT\", StringComparison.OrdinalIgnoreCase) &&
        id.Split('\\').Length == 3 && id.Split('\\').All(p => p.Length > 0);
    private static bool HasHardware(Node n) =>
        n.HardwareIds?.Contains(HardwareId, StringComparer.OrdinalIgnoreCase) == true;
    private static bool HasService(Node n) =>
        string.Equals(n.ServiceName, Service, StringComparison.OrdinalIgnoreCase);

    internal static Identity Classify(IReadOnlyList<Node> ancestry, bool complete)
    {
        if (!complete || ancestry.Count == 0 || ancestry.Count > MaxDepth ||
            ancestry.Any(n => string.IsNullOrWhiteSpace(n.Id) || n.Id.Length >= MaxId ||
                n.Id.Any(char.IsControl)) ||
            ancestry.Select(n => n.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() != ancestry.Count)
            return Unknown;
        var matching = ancestry.Where(n => HasHardware(n) || HasService(n)).ToArray();
        if (matching.Length > 1) return Unknown;
        // The same device-instance IDs can survive a driver/service change.
        // Bind the observed hardware and service properties too, independent
        // of their case or ordering. Length framing avoids delimiter aliases.
        var pathHash = HashAncestry(ancestry);
        if (matching.Length == 1)
        {
            var n = matching[0];
            if (!IsRootInstance(n.Id) || !HasHardware(n) || !HasService(n))
                return Unknown;
            return new(Kind.OwnedLab, HashRoot(n.Id), pathHash);
        }
        return new(Kind.Other, null, pathHash);
    }

    private static string HashAncestry(IReadOnlyList<Node> ancestry)
    {
        var canonical = new StringBuilder();
        void Field(string? value)
        {
            if (value is null) { canonical.Append("-1:"); return; }
            string normalized = value.ToUpperInvariant();
            canonical.Append(normalized.Length.ToString(System.Globalization.CultureInfo.InvariantCulture))
                .Append(':').Append(normalized);
        }
        foreach (var node in ancestry)
        {
            Field(node.Id);
            Field(node.ServiceName);
            if (node.HardwareIds is null) { Field(null); continue; }
            var ids = node.HardwareIds.Select(x => x.ToUpperInvariant())
                .Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal).ToArray();
            Field(ids.Length.ToString(System.Globalization.CultureInfo.InvariantCulture));
            foreach (var hardware in ids) Field(hardware);
        }
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonical.ToString())));
    }

    internal static Identity Inspect(MMDevice endpoint)
    {
        try
        {
            // IMMDevice ID is opaque: use the documented endpoint instance
            // property, never construct a PnP ID by concatenating strings.
            if (!endpoint.Properties.TryGetValue<string>(InstanceId, out var id) ||
                string.IsNullOrWhiteSpace(id) || id.Length >= MaxId ||
                CM_Locate_DevNodeW(out uint dev, id, 0) != Success ||
                CM_Locate_DevNodeW(out uint treeRoot, null, 0) != Success)
                return Unknown;
            var nodes = new List<Node>();
            var handles = new HashSet<uint>();
            for (int depth = 0; depth < MaxDepth; depth++)
            {
                if (!handles.Add(dev)) return Unknown;
                var name = new StringBuilder(MaxId);
                if (CM_Get_Device_IDW(dev, name, MaxId, 0) != Success) return Unknown;
                string nodeId = name.ToString();
                if (depth == 0 && !string.Equals(nodeId, id, StringComparison.OrdinalIgnoreCase))
                    return Unknown;
                if (dev == treeRoot)
                {
                    nodes.Add(new(nodeId, null, null));
                    return Classify(nodes, complete: true);
                }
                var ids = ReadProperty(dev, 3, StringListType, out bool idsObserved);
                var svc = ReadProperty(dev, 6, StringType, out bool serviceObserved);
                if (!idsObserved || !serviceObserved || (svc is not null && svc.Length != 1))
                    return Unknown;
                nodes.Add(new(nodeId, ids, svc?[0]));
                if (CM_Get_Parent(out uint parent, dev, 0) != Success)
                    return Unknown;
                dev = parent;
            }
            return Unknown;
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException or
            InvalidCastException or ArgumentException or DllNotFoundException or EntryPointNotFoundException)
        { return Unknown; }
    }

    private static string[]? ReadProperty(uint dev, uint pid, uint expectedType, out bool observed)
    {
        observed = false;
        var key = new DevPropKey { Format = DevicePropertySet, Id = pid };
        var bytes = new byte[MaxProperty];
        uint size = (uint)bytes.Length;
        uint result = CM_Get_DevNode_PropertyW(dev, ref key, out uint type, bytes, ref size, 0);
        if (result == NoSuchValue) { observed = true; return null; }
        if (result != Success || type != expectedType || size == 0 || size > bytes.Length || size % 2 != 0)
            return null;
        string value = Encoding.Unicode.GetString(bytes, 0, checked((int)size));
        if (!value.EndsWith('\0') ||
            (expectedType == StringListType && !value.EndsWith("\0\0", StringComparison.Ordinal)))
            return null;
        var values = value.TrimEnd('\0').Split('\0', StringSplitOptions.None);
        if (values.Any(v => string.IsNullOrWhiteSpace(v) || v.Any(char.IsControl))) return null;
        observed = true;
        return values;
    }

    internal static Identity RequireSource(MMDevice device)
    {
        var id = Inspect(device);
        if (id.Type != Kind.OwnedLab || id.RootHash is null)
            throw new InvalidOperationException("Approved LouderMe LAB PnP identity not established.");
        return id;
    }

    internal static void RequireSameSource(MMDevice device, Identity expected)
    {
        if (RequireSource(device) != expected)
            throw new IOException("Selected virtual PnP identity changed.");
    }

    // Other means proven non-owned PnP ancestry, NOT proof of a physical
    // transducer or the absence of an unrelated third-party virtual device.
    internal static bool IsOutputCandidate(Identity identity) =>
        identity.Type == Kind.Other && identity.RootHash is null && IsPathHash(identity.PathHash);

    internal static bool IsPathHash(string? hash) =>
        hash is { Length: 64 } && hash.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');

    internal static Identity RequireOutput(MMDevice endpoint)
    {
        var identity = Inspect(endpoint);
        if (!IsOutputCandidate(identity))
            throw new IOException("Selected output PnP ancestry is unavailable or belongs to the LouderMe virtual driver.");
        return identity;
    }

    internal static void RequireSameOutput(MMDevice endpoint, Identity expected)
    {
        if (RequireOutput(endpoint) != expected)
            throw new IOException("Selected output PnP ancestry changed.");
    }

    // Bind the GUI's explicit consent to the exact PnP paths in the child.
    // No change to the standalone noninteractive synthetic/proof commands.
    internal static void RequireInteractiveConsent(string[] args, Identity source, Identity output)
    {
        const string sourceFlag = "--expected-source-path";
        const string outputFlag = "--expected-output-path";
        bool interactive = args.Contains("--interactive-controls");
        if (!interactive && !args.Contains(sourceFlag) && !args.Contains(outputFlag)) return;
        static string Read(string[] a, string flag)
        {
            int index = Array.IndexOf(a, flag);
            if (index < 0 || index + 1 >= a.Length || a.Count(x => x == flag) != 1 ||
                !IsPathHash(a[index + 1]))
                throw new ArgumentException("Expected one exact consented PnP path hash.");
            return a[index + 1];
        }
        if (!interactive || source.Type != Kind.OwnedLab || !IsPathHash(source.RootHash) ||
            !IsOutputCandidate(output) || Read(args, sourceFlag) != source.PathHash ||
            Read(args, outputFlag) != output.PathHash)
            throw new IOException("The consented native route identity is missing or changed.");
    }

    internal static void RunSelfTests()
    {
        static void Check(bool ok)
        {
            if (!ok) throw new InvalidOperationException("Native PnP endpoint identity regression.");
        }
        var endpoint = new Node(@"SWD\MMDEVAPI\fixture", null, null);
        var root = new Node(@"ROOT\MEDIA\0000", [HardwareId], Service);
        var own = Classify([endpoint, root], true);
        Check(own.Type == Kind.OwnedLab && own.RootHash == HashRoot(root.Id));
        Check(Classify([endpoint, root with { Id = root.Id.ToLowerInvariant() }], true) == own);
        Check(Classify([endpoint, root with { Id = HardwareId + @"\0000" }], true).Type == Kind.OwnedLab);
        Check(Classify([endpoint, root with { HardwareIds = ["ROOT\\OTHER"] }], true) == Unknown);
        Check(Classify([endpoint, root with { ServiceName = "other" }], true) == Unknown);
        Check(Classify([endpoint, root with { HardwareIds = null }], true) == Unknown);
        Check(Classify([endpoint, root with { Id = @"ROOT\MEDIA\0000\extra" }], true) == Unknown);
        Check(Classify([endpoint, root with { Id = @"USB\FOREIGN\0000" }], true) == Unknown);
        Check(Classify([endpoint, root, root], true) == Unknown);
        Check(Classify([endpoint, root, root with { Id = @"ROOT\MEDIA\0001" }], true) == Unknown);
        Check(Classify([endpoint, root], false) == Unknown);
        Check(Classify([endpoint], false) == Unknown);
        Check(Classify([endpoint, new(@"PCI\FOREIGN\0", null, null)], true).Type == Kind.Other);
        Check(Classify([endpoint, root with { Id = @"ROOT\MEDIA\0001" }], true) != own);
        Check(Classify([endpoint, root with { HardwareIds = null, ServiceName = null }], true).Type == Kind.Other);
        Check(Classify([endpoint, new(@"PCI\A\0", null, null)], true) !=
            Classify([endpoint, new(@"PCI\B\0", null, null)], true));
        var foreign = new Node(@"PCI\FOREIGN\0", ["PCI_A", "PCI_B"], "audio-service");
        var other = Classify([endpoint, foreign], true);
        Check(Classify([endpoint, foreign with { HardwareIds = ["pci_b", "pci_a"], ServiceName = "AUDIO-SERVICE" }], true) == other);
        Check(Classify([endpoint, foreign with { HardwareIds = ["PCI_C"] }], true) != other);
        Check(Classify([endpoint, foreign with { ServiceName = "replacement-service" }], true) != other);
        Check(IsOutputCandidate(other) && !IsOutputCandidate(Unknown) && !IsOutputCandidate(own));
        Check(!IsOutputCandidate(new(Kind.Other, null)) &&
            !IsOutputCandidate(new(Kind.Other, null, new string('Z', 64))));
        string[] consent = ["--interactive-controls", "--expected-source-path", own.PathHash!,
            "--expected-output-path", other.PathHash!];
        RequireInteractiveConsent(consent, own, other);
        RequireInteractiveConsent(["--probe-app-route"], own, other);
        foreach (var invalid in new string[][] {
            ["--interactive-controls"], consent[..^1], [..consent, "--expected-output-path", other.PathHash!],
            consent[1..], ["--interactive-controls", "--expected-source-path", other.PathHash!,
                "--expected-output-path", own.PathHash!]
        })
        {
            bool rejected = false;
            try { RequireInteractiveConsent(invalid, own, other); }
            catch (Exception ex) when (ex is IOException or ArgumentException) { rejected = true; }
            Check(rejected);
        }
        bool changedRejected = false;
        try { RequireInteractiveConsent(consent, own, other with { PathHash = new string('b', 64) }); }
        catch (IOException) { changedRejected = true; }
        Check(changedRejected);
        Console.WriteLine("PASS: PnP identity uses exact hardware ID, service, root-instance hash and rejects incomplete, foreign or changed ancestry; no devices.");
        Console.WriteLine("PASS: native interactive consent is bound to both exact PnP paths; missing, duplicate, swapped and changed hashes rejected; no devices.");
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DevPropKey { internal Guid Format; internal uint Id; }
    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern uint CM_Locate_DevNodeW(out uint devInst, string? deviceId, uint flags);
    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern uint CM_Get_Device_IDW(uint devInst, StringBuilder id, int length, uint flags);
    [DllImport("cfgmgr32.dll", ExactSpelling = true)]
    private static extern uint CM_Get_Parent(out uint parent, uint devInst, uint flags);
    [DllImport("cfgmgr32.dll", ExactSpelling = true)]
    private static extern uint CM_Get_DevNode_PropertyW(uint devInst, ref DevPropKey key,
        out uint propertyType, [Out] byte[] buffer, ref uint size, uint flags);
}
