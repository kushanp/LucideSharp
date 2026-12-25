using System.Collections.Concurrent;
using Xunit;

namespace LucideSharp.WinForms.Tests;

public class RenderingTests
{
    [Fact]
    public void Rendering_more_icons_than_the_cache_holds_keeps_working()
    {
        // Well past the 2048-entry limit, so eviction runs thousands of times.
        for (var i = 0; i < 6000; i++)
        {
            using var bitmap = Lucide.GetBitmap(LucideKind.Minus, 8, Color.FromArgb(255, i & 255, i >> 8, 7));
            Assert.Equal(8, bitmap.Width);
        }
    }

    [Fact]
    public void Returned_bitmap_survives_clearing_the_cache()
    {
        using var bitmap = Lucide.GetBitmap(LucideKind.Minus, 96, Color.Red);

        Lucide.ClearCache();

        Assert.Equal(Color.Red.ToArgb(), bitmap.GetPixel(48, 48).ToArgb());
    }

    [Fact]
    public void Same_icon_can_be_rendered_from_many_threads()
    {
        var errors = new ConcurrentQueue<Exception>();
        var wrongPixels = 0;

        Parallel.For(0, 5000, i =>
        {
            try
            {
                using var bitmap = Lucide.GetBitmap(LucideKind.Minus, 96, Color.Blue);
                if (bitmap.GetPixel(48, 48).ToArgb() != Color.Blue.ToArgb())
                {
                    Interlocked.Increment(ref wrongPixels);
                }

                if (i % 500 == 0)
                {
                    Lucide.ClearCache();
                }
            }
            catch (Exception ex)
            {
                errors.Enqueue(ex);
            }
        });

        Assert.Empty(errors);
        Assert.Equal(0, wrongPixels);
    }

    [Theory]
    [InlineData(RenderEngine.SvgSkia)]
    [InlineData(RenderEngine.ClassicSvg)]
    public void Every_icon_renders(RenderEngine engine)
    {
        var blank = new List<LucideKind>();
        foreach (LucideKind kind in Enum.GetValues(typeof(LucideKind)))
        {
            using var bitmap = Lucide.GetBitmap(kind, 16, Color.Red, renderEngine: engine);
            if (!HasVisiblePixel(bitmap))
            {
                blank.Add(kind);
            }
        }

        Assert.Empty(blank);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Invalid_size_is_reported_clearly(int size)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => Lucide.GetBitmap(LucideKind.Heart, size));

        Assert.Equal("iconSize", error.ParamName);
    }

    [Theory]
    [InlineData(RenderEngine.SvgSkia, 255, 0, 0)]
    [InlineData(RenderEngine.SvgSkia, 0, 0, 255)]
    [InlineData(RenderEngine.ClassicSvg, 255, 0, 0)]
    [InlineData(RenderEngine.ClassicSvg, 0, 0, 255)]
    public void Semi_transparent_color_is_rendered_as_requested(RenderEngine engine, int r, int g, int b)
    {
        using var bitmap = Lucide.GetBitmap(LucideKind.Minus, 96, Color.FromArgb(128, r, g, b), renderEngine: engine);

        var pixel = bitmap.GetPixel(48, 48);

        Assert.InRange(pixel.A, 126, 130);
        Assert.InRange(pixel.R, Math.Max(0, r - 2), r);
        Assert.InRange(pixel.G, Math.Max(0, g - 2), g);
        Assert.InRange(pixel.B, Math.Max(0, b - 2), b);
    }

    private static bool HasVisiblePixel(Bitmap bitmap)
    {
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                if (bitmap.GetPixel(x, y).A > 0)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
