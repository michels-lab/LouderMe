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
    internal readonly record struct Identity(Kind Type, string? RootHash);
    internal sealed record Node(string Id, string[]? HardwareIds, string? ServiceName);
    private static readonly PropertyKey InstanceId =
        new(new Guid("78c34fc8-104a-4aca-9ea4-524d52996e57"), 256);
    private static readonly Guid DevicePropertySet = new("a45c254e-df1c-4efd-8020-67d146a850e0");
    private const uint Success = 0, NoSuchDevnode = 0x0d;
    private const uint StringType = 0x12, StringListType = 0x2012;
    private const int MaxDepth = 24, MaxId = 1024, MaxProperty = 8192;
    private static readonly Identity Unknown = new(Kind.Unknown, null);

    internal static string HashRoot(string id) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(id.ToUpperInvariant())));

    internal static bool IsRootCandidate(string id) =>
        id.StartsWith(HardwareId + @"\", StringComparison.OrdinalIgnoreCase);

    internal static Identity Classify(IReadOnlyList<Node> ancestry, bool complete)
    {
        if (ancestry.Count == 0 || ancestry.Count > MaxDepth ||
            ancestry.Any(n => string.IsNullOrWhiteSpace(n.Id) || n.Id.Length >= MaxId ||
                n.Id.Any(char.IsControl)) ||
            ancestry.Select(n => n.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() != ancestry.Count)
            return Unknown;
        var matching = ancestry.Where(n => IsRootCandidate(n.Id)).ToArray();
        if (matching.Length > 1) return Unknown;
        if (matching.Length == 1)
        {
            var n = matching[0];
            string suffix = n.Id[(HardwareId.Length + 1)..];
            if (suffix.Length == 0 || suffix.Contains('\\') ||
                n.HardwareIds is null ||
                !n.HardwareIds.Contains(HardwareId, StringComparer.OrdinalIgnoreCase) ||
                !string.Equals(n.ServiceName, Service, StringComparison.OrdinalIgnoreCase))
                return Unknown;
            return new(Kind.OwnedLab, HashRoot(n.Id));
        }
        // Unknown/truncated trees are never interpreted as a physical output.
        return complete ? new(Kind.Other, null) : Unknown;
    }

    internal static Identity Inspect(MMDevice endpoint)
    {
        try
        {
            // IMMDevice ID is opaque: use the documented endpoint instance
            // property, never construct a PnP ID by concatenating strings.
            if (!endpoint.Properties.TryGetValue<string>(InstanceId, out var id) ||
                string.IsNullOrWhiteSpace(id) || id.Length >= MaxId ||
                CM_Locate_DevNodeW(out uint dev, id, 0) != Success)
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
                if (IsRootCandidate(nodeId))
                {
                    var ids = ReadProperty(dev, 3, StringListType);
                    var svc = ReadProperty(dev, 6, StringType);
                    nodes.Add(new(nodeId, ids, svc is { Length: 1 } ? svc[0] : null));
                    return Classify(nodes, complete: false);
                }
                nodes.Add(new(nodeId, null, null));
                uint result = CM_Get_Parent(out uint parent, dev, 0);
                if (result == NoSuchDevnode)
                    return Classify(nodes, complete: string.Equals(nodeId, @"HTREE\ROOT\0", StringComparison.OrdinalIgnoreCase));
                if (result != Success) return Unknown;
                dev = parent;
            }
            return Unknown;
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException or
            InvalidCastException or ArgumentException or DllNotFoundException or EntryPointNotFoundException)
        { return Unknown; }
    }

    private static string[]? ReadProperty(uint dev, uint pid, uint expectedType)
    {
        var key = new DevPropKey { Format = DevicePropertySet, Id = pid };
        var bytes = new byte[MaxProperty];
        uint size = (uint)bytes.Length;
        if (CM_Get_DevNode_PropertyW(dev, ref key, out uint type, bytes, ref size, 0) != Success ||
            type != expectedType || size == 0 || size > bytes.Length || size % 2 != 0)
            return null;
        string value = Encoding.Unicode.GetString(bytes, 0, checked((int)size));
        if (!value.EndsWith('\0') ||
            (expectedType == StringListType && !value.EndsWith("\0\0", StringComparison.Ordinal)))
            return null;
        return value.TrimEnd('\0').Split('\0', StringSplitOptions.None);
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

    internal static void RunSelfTests()
    {
        static void Check(bool ok)
        {
            if (!ok) throw new InvalidOperationException("Native PnP endpoint identity regression.");
        }
        var endpoint = new Node(@"SWD\MMDEVAPI\fixture", null, null);
        var root = new Node(HardwareId + @"\0000", [HardwareId], Service);
        var own = Classify([endpoint, root], false);
        Check(own.Type == Kind.OwnedLab && own.RootHash == HashRoot(root.Id));
        Check(Classify([endpoint, root with { Id = root.Id.ToUpperInvariant() }], false) == own);
        Check(Classify([endpoint, root with { HardwareIds = ["ROOT\\OTHER"] }], false) == Unknown);
        Check(Classify([endpoint, root with { ServiceName = "other" }], false) == Unknown);
        Check(Classify([endpoint, root with { HardwareIds = null }], false) == Unknown);
        Check(Classify([endpoint, root with { Id = HardwareId + @"\0000\extra" }], false) == Unknown);
        Check(Classify([endpoint, root, root], true) == Unknown);
        Check(Classify([endpoint, root, root with { Id = HardwareId + @"\0001" }], true) == Unknown);
        Check(Classify([endpoint], false) == Unknown);
        Check(Classify([endpoint, new(@"PCI\FOREIGN\0", null, null)], true).Type == Kind.Other);
        Check(Classify([endpoint, root with { Id = HardwareId + @"_OTHER\0000" }], true).Type == Kind.Other);
        Check(Classify([endpoint, root with { Id = HardwareId + @"\0001" }], false) != own);
        Console.WriteLine("PASS: PnP identity uses exact hardware ID, service, root-instance hash and rejects incomplete, foreign or changed ancestry; no devices.");
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DevPropKey { internal Guid Format; internal uint Id; }
    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern uint CM_Locate_DevNodeW(out uint devInst, string deviceId, uint flags);
    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern uint CM_Get_Device_IDW(uint devInst, StringBuilder id, int length, uint flags);
    [DllImport("cfgmgr32.dll", ExactSpelling = true)]
    private static extern uint CM_Get_Parent(out uint parent, uint devInst, uint flags);
    [DllImport("cfgmgr32.dll", ExactSpelling = true)]
    private static extern uint CM_Get_DevNode_PropertyW(uint devInst, ref DevPropKey key,
        out uint propertyType, [Out] byte[] buffer, ref uint size, uint flags);
}
