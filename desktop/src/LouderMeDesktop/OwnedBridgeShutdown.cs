namespace LouderMeDesktop;

// Device-free policy for the one owned child. A failed stop/kill never
// relinquishes ownership or authorizes a second concurrently live bridge.
internal static class OwnedBridgeShutdown
{
    internal enum Outcome { Graceful, Terminated, AlreadyExited }

    internal static async Task<Outcome> StopAsync(
        Func<bool> exited, Func<Task> requestStop,
        Func<TimeSpan, Task> waitForExit, Action kill)
    {
        if (exited()) return Outcome.AlreadyExited;
        try
        {
            await requestStop().WaitAsync(TimeSpan.FromSeconds(2));
            await waitForExit(TimeSpan.FromSeconds(8));
            if (exited()) return Outcome.Graceful;
        }
        catch (Exception ex) when (ex is TimeoutException or IOException or
            InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            // An exit racing a broken pipe is still a confirmed exit.
            if (exited()) return Outcome.AlreadyExited;
        }

        try
        {
            if (!exited()) kill();
            await waitForExit(TimeSpan.FromSeconds(5));
        }
        catch (Exception ex) when (ex is TimeoutException or IOException or
            InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            if (!exited())
                throw new IOException("Owned native bridge termination was not confirmed. Do not start another route.", ex);
        }
        if (!exited())
            throw new IOException("Owned native bridge termination was not confirmed. Do not start another route.");
        return Outcome.Terminated;
    }

    internal static void RunSelfTests()
    {
        bool ended = false;
        int kills = 0;
        Outcome Stop(Func<Task> stop, Func<TimeSpan,Task> wait, Action kill) =>
            StopAsync(() => ended, stop, wait, kill).GetAwaiter().GetResult();
        if (Stop(() => { ended = true; return Task.CompletedTask; },
            _ => Task.CompletedTask, () => kills++) != Outcome.Graceful || kills != 0)
            throw new InvalidOperationException("Graceful stop unexpectedly killed child.");
        if (Stop(() => throw new Exception("Unexpected request"), _ => Task.CompletedTask,
            () => kills++) != Outcome.AlreadyExited)
            throw new InvalidOperationException("Exited child was restarted or killed.");
        ended = false;
        int waits = 0;
        if (Stop(() => Task.CompletedTask, _ =>
            {
                if (++waits == 1) throw new TimeoutException();
                ended = true; return Task.CompletedTask;
            }, () => kills++) != Outcome.Terminated || kills != 1)
            throw new InvalidOperationException("Timed out child was not killed and reaped.");
        ended = false;
        try
        {
            Stop(() => throw new IOException("pipe lost"), _ => Task.CompletedTask,
                () => throw new System.ComponentModel.Win32Exception("kill denied"));
            throw new InvalidOperationException("Unconfirmed child termination treated as success.");
        }
        catch (IOException) { }
        try
        {
            Stop(() => Task.CompletedTask, _ => Task.CompletedTask, () => {});
            throw new InvalidOperationException("Wait returning without exit was accepted.");
        }
        catch (IOException) { }
        Console.WriteLine("PASS: owned bridge graceful exit, forced/reaped exit, denied kill and unconfirmed wait.");
    }
}
