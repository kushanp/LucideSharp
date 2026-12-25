using LucideSharp.WinForms.Rendering;

namespace LucideSharp.WinForms;

/// <summary>
/// Static helper methods for rendering Lucide icons.
/// </summary>
public static class Lucide
{
    /// <summary>
    /// Renders a Lucide icon to a bitmap, using the internal cache. The caller owns the returned bitmap.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="iconSize"/> is less than 1.</exception>
    public static Bitmap GetBitmap(
        LucideKind kind,
        int iconSize = 24,
        Color? foreColor = null,
        float strokeWidth = 2f,
        float rotation = 0f,
        FlipMode flip = FlipMode.None,
        RenderEngine renderEngine = RenderEngine.SvgSkia)
    {
        if (iconSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(iconSize), iconSize, "The icon size must be at least 1 pixel.");
        }

        var options = new IconRenderOptions(kind, iconSize, foreColor, strokeWidth, rotation, flip, renderEngine);
        return LucideRenderer.Render(options);
    }

    /// <summary>
    /// Renders a Lucide icon to an <see cref="Image"/>. The caller owns the returned image.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="iconSize"/> is less than 1.</exception>
    public static Image GetImage(
        LucideKind kind,
        int iconSize = 24,
        Color? foreColor = null,
        float strokeWidth = 2f,
        float rotation = 0f,
        FlipMode flip = FlipMode.None,
        RenderEngine renderEngine = RenderEngine.SvgSkia) =>
        GetBitmap(kind, iconSize, foreColor, strokeWidth, rotation, flip, renderEngine);

    /// <summary>
    /// Creates a configured <see cref="LucideIcon"/> control instance.
    /// </summary>
    public static LucideIcon GetIcon(
        LucideKind kind,
        int iconSize = 24,
        Color? foreColor = null,
        float strokeWidth = 2f,
        float rotation = 0f,
        FlipMode flip = FlipMode.None,
        RenderEngine renderEngine = RenderEngine.SvgSkia,
        bool spin = false)
    {
        return new LucideIcon
        {
            Kind = kind,
            IconSize = iconSize,
            ForeColor = foreColor ?? Color.Black,
            StrokeWidth = strokeWidth,
            Rotation = rotation,
            Flip = flip,
            RenderEngine = renderEngine,
            Spin = spin
        };
    }

    /// <summary>
    /// Clears the internal bitmap cache.
    /// </summary>
    public static void ClearCache() => IconCache.Clear();
}