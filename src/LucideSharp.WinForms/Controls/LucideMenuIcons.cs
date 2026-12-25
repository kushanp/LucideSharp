using System.ComponentModel;

namespace LucideSharp.WinForms;

/// <summary>
/// Adds Lucide icons to the ordinary menu items of a <see cref="MenuStrip"/> or
/// <see cref="ContextMenuStrip"/>, with one shared color and size.
/// Use <see cref="IconToolStripMenuItem"/> instead for items that carry their own icon settings.
/// </summary>
[ToolboxItem(true)]
[DesignerCategory("Code")]
[ProvideProperty("Kind", typeof(ToolStripMenuItem))]
[ProvideProperty("IconColor", typeof(ToolStripMenuItem))]
[Description("Adds Lucide icons to ordinary menu items")]
public class LucideMenuIcons : Component, IExtenderProvider
{
    private readonly Dictionary<ToolStripMenuItem, MenuItemIcon> _items = new();
    private Color _iconColor = Color.Black;
    private int _iconSize = 16;
    private float _strokeWidth = 2f;
    private RenderEngine _renderEngine = RenderEngine.SvgSkia;

    /// <summary>
    /// Initializes a new instance of the <see cref="LucideMenuIcons"/> class.
    /// </summary>
    public LucideMenuIcons()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LucideMenuIcons"/> class and adds it to a container,
    /// which then disposes it.
    /// </summary>
    public LucideMenuIcons(IContainer container)
    {
        if (container is null)
        {
            throw new ArgumentNullException(nameof(container));
        }

        container.Add(this);
    }

    /// <summary>Gets or sets the stroke color of all icons that have no color of their own.</summary>
    [Category("Lucide")]
    [Description("The stroke color of all icons that have no color of their own.")]
    public Color IconColor
    {
        get => _iconColor;
        set
        {
            _iconColor = value;
            UpdateIcons();
        }
    }

    /// <summary>Gets or sets the rendered size of all icons in pixels.</summary>
    [Category("Lucide")]
    [Description("The rendered size of all icons in pixels.")]
    [DefaultValue(16)]
    public int IconSize
    {
        get => _iconSize;
        set
        {
            _iconSize = Math.Max(1, value);
            UpdateIcons();
        }
    }

    /// <summary>Gets or sets the SVG stroke width of all icons.</summary>
    [Category("Lucide")]
    [Description("The SVG stroke width of all icons.")]
    [DefaultValue(2f)]
    public float StrokeWidth
    {
        get => _strokeWidth;
        set
        {
            _strokeWidth = value;
            UpdateIcons();
        }
    }

    /// <summary>Gets or sets the SVG rendering engine.</summary>
    [Category("Lucide")]
    [Description("The SVG rendering engine used to rasterize the icons.")]
    [DefaultValue(RenderEngine.SvgSkia)]
    public RenderEngine RenderEngine
    {
        get => _renderEngine;
        set
        {
            _renderEngine = value;
            UpdateIcons();
        }
    }

    /// <summary>Returns the icon of a menu item, or <see langword="null"/> if it has none.</summary>
    [Category("Lucide")]
    [Description("The Lucide icon to display. Leave empty for no icon.")]
    [DefaultValue(null)]
    public LucideKind? GetKind(ToolStripMenuItem item) =>
        _items.TryGetValue(item, out var icon) ? icon.Kind : null;

    /// <summary>
    /// Sets the icon of a menu item. <see langword="null"/> removes the icon and restores the item's own image.
    /// </summary>
    public void SetKind(ToolStripMenuItem item, LucideKind? kind)
    {
        var icon = GetOrAdd(item);
        icon.Kind = kind;
        Update(icon);
    }

    /// <summary>
    /// Returns the icon color of a menu item, or <see cref="Color.Empty"/> if it uses <see cref="IconColor"/>.
    /// </summary>
    [Category("Lucide")]
    [Description("The icon stroke color. Leave empty to use the shared color.")]
    [DefaultValue(typeof(Color), "")]
    public Color GetIconColor(ToolStripMenuItem item) =>
        _items.TryGetValue(item, out var icon) ? icon.Color : Color.Empty;

    /// <summary>
    /// Sets the icon color of a single menu item. <see cref="Color.Empty"/> uses <see cref="IconColor"/> again.
    /// </summary>
    public void SetIconColor(ToolStripMenuItem item, Color color)
    {
        var icon = GetOrAdd(item);
        icon.Color = color;
        Update(icon);
    }

    /// <inheritdoc />
    bool IExtenderProvider.CanExtend(object extendee) => extendee is ToolStripMenuItem and not IconToolStripMenuItem;

    /// <summary>Returns whether <see cref="IconColor"/> should be serialized.</summary>
    private bool ShouldSerializeIconColor() => _iconColor != Color.Black;

    /// <summary>Resets <see cref="IconColor"/> to its default value.</summary>
    private void ResetIconColor() => IconColor = Color.Black;

    /// <summary>Removes all icons and restores the images the menu items had before.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var icon in _items.Values)
            {
                icon.Item.Disposed -= OnItemDisposed;
                icon.Hide();
            }

            _items.Clear();
        }

        base.Dispose(disposing);
    }

    private MenuItemIcon GetOrAdd(ToolStripMenuItem item)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        if (item is IconToolStripMenuItem)
        {
            throw new ArgumentException($"Set the icon on the {nameof(IconToolStripMenuItem)} itself.", nameof(item));
        }

        if (!_items.TryGetValue(item, out var icon))
        {
            icon = new MenuItemIcon(item);
            _items.Add(item, icon);
            item.Disposed += OnItemDisposed;
        }

        return icon;
    }

    private void OnItemDisposed(object? sender, EventArgs e)
    {
        var item = (ToolStripMenuItem)sender!;
        if (_items.TryGetValue(item, out var icon))
        {
            _items.Remove(item);
            item.Disposed -= OnItemDisposed;
            icon.Hide();
        }
    }

    private void UpdateIcons()
    {
        foreach (var icon in _items.Values)
        {
            Update(icon);
        }
    }

    private void Update(MenuItemIcon icon)
    {
        if (icon.Kind is { } kind)
        {
            icon.Show(kind, icon.Color.IsEmpty ? _iconColor : icon.Color, _iconSize, _strokeWidth, _renderEngine, DesignMode);
        }
        else
        {
            icon.Hide();
        }
    }
}
