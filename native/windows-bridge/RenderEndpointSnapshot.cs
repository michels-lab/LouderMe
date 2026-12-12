using NAudio.CoreAudioApi;

namespace LouderMeAudioBridge;

// NAudio 3.1 MMDeviceCollection is disposable. EACH index access or
// enumeration materializes a different caller-owned MMDevice wrapper.
// Materialize once, release the collection immediately, then borrow the
// owned wrappers until every stream/consumer in the surrounding scope ends.
internal static class RenderEndpointSnapshot
{
    internal static OwnedItems<MMDevice> ReadActive(MMDeviceEnumerator enumerator) =>
        Capture(() => enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active),
            static collection => collection.Count, static (collection, index) => collection[index]);

    private static OwnedItems<T> Capture<TCollection, T>(Func<TCollection> open,
        Func<TCollection, int> count, Func<TCollection, int, T> at)
        where TCollection : IDisposable where T : IDisposable
    {
        var items = new List<T>();
        try
        {
            using var collection = open();
            int length = count(collection);
            if (length < 0 || length > 4096)
                throw new InvalidDataException("Unexpected Windows endpoint count.");
            for (int i = 0; i < length; i++)
                items.Add(at(collection, i));
            return new OwnedItems<T>(items);
        }
        catch (Exception acquisition)
        {
            try { ReleaseAll(items); }
            catch (Exception cleanup) { throw new AggregateException(acquisition, cleanup); }
            throw;
        }
    }

    internal sealed class OwnedItems<T>(List<T> items) : IDisposable where T : IDisposable
    {
        private List<T>? _items = items;
        internal IReadOnlyList<T> Items => (_items ??
            throw new ObjectDisposedException(nameof(OwnedItems<T>))).AsReadOnly();

        public void Dispose()
        {
            var owned = Interlocked.Exchange(ref _items, null);
            if (owned is not null) ReleaseAll(owned);
        }
    }

    private static void ReleaseAll<T>(List<T> items) where T : IDisposable
    {
        List<Exception>? failures = null;
        for (int i = items.Count - 1; i >= 0; i--)
        {
            try { items[i].Dispose(); }
            catch (Exception ex) { (failures ??= []).Add(ex); }
        }
        items.Clear();
        if (failures is not null) throw new AggregateException("Endpoint cleanup failed.", failures);
    }

    private sealed class Fixture(int id, Action<int> release) : IDisposable
    {
        internal int Id { get; } = id;
        private bool _disposed;
        public void Dispose()
        {
            if (_disposed) throw new InvalidOperationException("Endpoint released twice.");
            _disposed = true;
            release(Id);
        }
    }

    internal static void RunSelfTests()
    {
        var released = new List<int>();
        int created = 0;
        OwnedItems<Fixture> Open(int failAt = -1, int failDispose = -1, bool collectionFails = false) =>
            Capture(() => new Fixture(-1, id =>
            {
                released.Add(id);
                if (collectionFails) throw new IOException("Injected collection cleanup failure");
            }), _ => 5, (_, i) =>
            {
                if (i == failAt) throw new IOException("Injected endpoint materialization failure");
                created++;
                return new Fixture(i, id =>
                {
                    released.Add(id);
                    if (id == failDispose) throw new IOException("Injected endpoint cleanup failure");
                });
            });
        var snapshot = Open();
        if (created != 5 || !released.SequenceEqual([-1]) ||
            !ReferenceEquals(snapshot.Items[2], snapshot.Items.Single(x => x.Id == 2)) ||
            snapshot.Items.Take(1).Single().Id != 0 || created != 5)
            throw new InvalidOperationException("Collection was retained or re-enumeration created a new wrapper.");
        snapshot.Dispose();
        snapshot.Dispose();
        if (!released.SequenceEqual([-1, 4, 3, 2, 1, 0]))
            throw new InvalidOperationException("Unused endpoint or selected wrapper was leaked.");
        released.Clear(); created = 0;
        try { using var failed = Open(failAt: 3); throw new InvalidOperationException("Expected acquisition failure."); }
        catch (IOException) { }
        if (created != 3 || !released.SequenceEqual([-1, 2, 1, 0]))
            throw new InvalidOperationException("Partial enumeration leaked previously materialized endpoints.");
        released.Clear(); created = 0;
        try { using var failed = Open(collectionFails: true); throw new InvalidOperationException("Expected collection failure."); }
        catch (IOException) { }
        if (created != 5 || !released.SequenceEqual([-1, 4, 3, 2, 1, 0]))
            throw new InvalidOperationException("Failed collection disposal lost wrapper ownership.");
        released.Clear(); created = 0;
        var cleanup = Open(failDispose: 3);
        try { cleanup.Dispose(); throw new InvalidOperationException("Expected endpoint disposal failure."); }
        catch (AggregateException) { }
        cleanup.Dispose();
        if (!released.SequenceEqual([-1, 4, 3, 2, 1, 0]))
            throw new InvalidOperationException("One cleanup failure prevented other endpoint releases.");
        Console.WriteLine("PASS: owned render endpoint snapshot releases collection and all unique wrappers, including partial acquisition and cleanup failures; no device.");
    }
}
