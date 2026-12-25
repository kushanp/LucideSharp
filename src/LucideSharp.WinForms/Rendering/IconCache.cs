namespace LucideSharp.WinForms.Rendering;

/// <summary>
/// Bounded first-in, first-out cache of rendered icons.
/// Cached bitmaps never leave this class: GDI+ bitmaps cannot be used from two threads at once,
/// and an evicted bitmap is disposed, so callers only ever receive their own copy.
/// </summary>
internal static class IconCache
{
    private const int MaxCacheEntries = 2048;

    private static readonly object SyncRoot = new();
    private static readonly Dictionary<IconRenderOptions, Bitmap> Cache = new();
    private static readonly Queue<IconRenderOptions> InsertionOrder = new();

    /// <summary>
    /// Returns a copy of the cached bitmap, rendering it first if needed. The caller owns the result.
    /// </summary>
    public static Bitmap GetCopy(IconRenderOptions options, Func<IconRenderOptions, Bitmap> factory)
    {
        lock (SyncRoot)
        {
            if (Cache.TryGetValue(options, out var cached))
            {
                return (Bitmap)cached.Clone();
            }
        }

        // Render outside the lock so that a slow render does not block cache hits.
        var rendered = factory(options);

        lock (SyncRoot)
        {
            if (Cache.TryGetValue(options, out var existing))
            {
                // Another thread rendered the same icon first.
                rendered.Dispose();
                return (Bitmap)existing.Clone();
            }

            while (Cache.Count >= MaxCacheEntries)
            {
                var oldest = InsertionOrder.Dequeue();
                Cache[oldest].Dispose();
                Cache.Remove(oldest);
            }

            Cache.Add(options, rendered);
            InsertionOrder.Enqueue(options);
            return (Bitmap)rendered.Clone();
        }
    }

    public static void Clear()
    {
        lock (SyncRoot)
        {
            foreach (var bitmap in Cache.Values)
            {
                bitmap.Dispose();
            }

            Cache.Clear();
            InsertionOrder.Clear();
        }
    }
}
