using System.ComponentModel;

namespace LucideSharp.WinForms;

/// <summary>
/// A Windows Forms tool strip menu item that displays a Lucide SVG icon.
/// Inspired by FontAwesome.Sharp's <c>IconMenuItem</c>.
/// Suitable as a drop-down item for <see cref="IconDropDownButton"/> and
/// <see cref="IconToolStripSplitButton"/>.
/// </summary>
[ToolboxItem(true)]
[DesignTimeVisible(true)]
[DefaultProperty(nameof(Kind))]
[Description("A Windows Forms tool strip menu item supporting Lucide icons")]
public class IconToolStripMenuItem : ToolStripMenuItem
{
    private readonly IconImage _icon;

    /// <summary>
    /// Initializes a new instance of the <see cref="IconToolStripMenuItem"/> class.
    /// </summary>
    public IconToolStripMenuItem()
    {
        ImageScaling = ToolStripItemImageScaling.None;
        _icon = new IconImage(() => base.Image, image => base.Image = image);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IconToolStripMenuItem"/> class
    /// with the specified text and icon.
    /// </summary>
    public IconToolStripMenuItem(string? text, LucideKind kind)
        : this()
    {
        Text = text;
        Kind = kind;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IconToolStripMenuItem"/> class
    /// with the specified text, icon, and click handler.
    /// </summary>
    public IconToolStripMenuItem(string? text, LucideKind kind, EventHandler? onClick)
        : this(text, kind)
    {
        if (onClick is not null)
        {
            Click += onClick;
        }
    }

    /// <summary>Gets or sets the Lucide icon to display.</summary>
    [Category("Lucide")]
    [Description("The Lucide icon kind to display.")]
    [DefaultValue(LucideKind.Heart)]
    public LucideKind Kind
    {
        get => _icon.Kind;
        set => _icon.Kind = value;
    }

    /// <summary>Gets or sets the icon stroke color.</summary>
    [Category("Lucide")]
    [Description("The icon stroke color.")]
    public Color IconColor
    {
        get => _icon.Color;
        set => _icon.Color = value;
    }

    /// <summary>Gets or sets the rendered icon size in pixels.</summary>
    [Category("Lucide")]
    [Description("The rendered icon size in pixels.")]
    [DefaultValue(16)]
    public int IconSize
    {
        get => _icon.Size;
        set => _icon.Size = value;
    }

    /// <summary>Gets or sets the SVG stroke width.</summary>
    [Category("Lucide")]
    [Description("The SVG stroke width.")]
    [DefaultValue(2f)]
    public float StrokeWidth
    {
        get => _icon.StrokeWidth;
        set => _icon.StrokeWidth = value;
    }

    /// <summary>Gets or sets the icon rotation in degrees.</summary>
    [Category("Lucide")]
    [Description("The icon rotation in degrees.")]
    [DefaultValue(0f)]
    public float Rotation
    {
        get => _icon.Rotation;
        set => _icon.Rotation = value;
    }

    /// <summary>Gets or sets the flip mode.</summary>
    [Category("Lucide")]
    [Description("Flips the icon horizontally, vertically, or both.")]
    [DefaultValue(FlipMode.None)]
    public FlipMode Flip
    {
        get => _icon.Flip;
        set => _icon.Flip = value;
    }

    /// <summary>Gets or sets the SVG rendering engine.</summary>
    [Category("Lucide")]
    [Description("The SVG rendering engine used to rasterize the icon.")]
    [DefaultValue(RenderEngine.SvgSkia)]
    public RenderEngine RenderEngine
    {
        get => _icon.RenderEngine;
        set => _icon.RenderEngine = value;
    }

    /// <summary>
    /// Gets or sets whether the icon is scaled to the tool strip's <see cref="ToolStrip.ImageScalingSize"/>.
    /// Defaults to <see cref="ToolStripItemImageScaling.None"/> so that <see cref="IconSize"/> is respected.
    /// </summary>
    [Category("Appearance")]
    [Description("Whether the icon is scaled to fit the tool strip instead of using IconSize.")]
    [DefaultValue(ToolStripItemImageScaling.None)]
    public new ToolStripItemImageScaling ImageScaling
    {
        get => base.ImageScaling;
        set => base.ImageScaling = value;
    }

    /// <summary>
    /// Gets or sets the image displayed on the menu item.
    /// Hidden from the designer — use <see cref="Kind"/> and related properties instead.
    /// </summary>
    [ReadOnly(true)]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new Image? Image
    {
        get => base.Image;
        set => base.Image = value;
    }

    /// <summary>Prevents designer serialization of <see cref="Image"/>.</summary>
    public bool ShouldSerializeImage() => false;

    /// <summary>Returns whether <see cref="IconColor"/> should be serialized.</summary>
    private bool ShouldSerializeIconColor() => IconColor != Color.Black;

    /// <summary>Resets <see cref="IconColor"/> to its default value.</summary>
    private void ResetIconColor() => IconColor = Color.Black;

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _icon.Dispose();
        }

        base.Dispose(disposing);
    }
}
