namespace LouderMeDesktop;

// All access is on the UI thread. Keep ownership from BEFORE a modal
// dialog through its awaited operation, including revocation by Stop or Close.
internal sealed class NativeRouteIntentGate
{
    private Lease? _current;
    internal bool Busy => _current is not null;

    internal Lease? TryBegin()
    {
        if (Busy) return null;
        return _current = new Lease(this);
    }

    internal void Cancel()
    {
        if (_current is not null) _current.Revoke();
    }

    internal sealed class Lease(NativeRouteIntentGate gate) : IDisposable
    {
        private bool _revoked;
        internal bool IsCurrent => !_revoked && ReferenceEquals(gate._current, this);
        internal void Revoke() => _revoked = true;
        internal bool Confirm(Func<bool> eligible, Func<bool> ask)
        {
            if (!IsCurrent || !eligible()) return false;
            // The ask callback may enter a nested message pump. Neither
            // revoked ownership nor changed eligibility is valid consent.
            return ask() && IsCurrent && eligible() && IsCurrent;
        }
        public void Dispose()
        {
            _revoked = true;
            if (ReferenceEquals(gate._current, this)) gate._current = null;
        }
    }

    internal static string DescribeAccepted(long epoch, long acceptedEpoch,
        bool running, bool hasReceipt, int boost, string eq)
    {
        if (!running || epoch != acceptedEpoch)
            return "No current submitted native control receipt.";
        if (!hasReceipt)
            return "Native session configured at 100% / EQ bypassed. No submitted control receipt yet.";
        return $"Last submitted native PCM controls: Boost {boost}% · {eq}. Not acoustic verification.";
    }

    internal static void RunSelfTests()
    {
        var gate = new NativeRouteIntentGate();
        var startup = gate.TryBegin()!;
        int asked = 0;
        if (startup.Confirm(() => false, () => { asked++; return true; }) || asked != 0)
            throw new InvalidOperationException("Ineligible startup opened a prompt.");
        if (startup.Confirm(() => true, () =>
        {
            if (gate.TryBegin() is not null)
                throw new InvalidOperationException("Modal startup admitted a nested command.");
            gate.Cancel();
            return true;
        }) || startup.IsCurrent || !gate.Busy || gate.TryBegin() is not null)
            throw new InvalidOperationException("Stop during consent authorized startup or released it early.");
        startup.Dispose();
        var boost = gate.TryBegin()!;
        bool sameRoute = true;
        if (boost.Confirm(() => sameRoute, () => { sameRoute = false; return true; }) || !boost.IsCurrent)
            throw new InvalidOperationException("Stale route consent authorized a new gain.");
        if (boost.Confirm(() => true, () => false))
            throw new InvalidOperationException("Denied gain accepted.");
        if (!boost.Confirm(() => true, () => true))
            throw new InvalidOperationException("Current explicit gain consent rejected.");
        gate.Cancel(); // Stop while a submitted-control receipt is pending
        if (boost.IsCurrent || gate.TryBegin() is not null)
            throw new InvalidOperationException("Revoked async intent could publish or admit another command.");
        boost.Dispose();
        using var next = gate.TryBegin()!;
        startup.Dispose(); boost.Dispose();
        if (!next.IsCurrent || !gate.Busy)
            throw new InvalidOperationException("Old disposal released the new session's intent.");
        if (!DescribeAccepted(3, 2, true, true, 300, "EQ active").StartsWith("No current") ||
            !DescribeAccepted(3, 3, false, true, 300, "EQ active").StartsWith("No current") ||
            !DescribeAccepted(3, 3, true, false, 100, "EQ bypassed").Contains("No submitted control receipt") ||
            !DescribeAccepted(3, 3, true, true, 275, "EQ bypassed").Contains("Boost 275%"))
            throw new InvalidOperationException("Applied control summary reused a stale or staged state.");
        Console.WriteLine("PASS: native modal/async intent owner rejects reentrant controls, Stop/Close revocation, stale selection, denied consent and stale applied-control display.");
    }
}
