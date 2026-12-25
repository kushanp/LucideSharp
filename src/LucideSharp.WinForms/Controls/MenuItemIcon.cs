using System.ComponentModel;

namespace LucideSharp.WinForms;

/// <summary>
/// The icon that <see cref="LucideMenuIcons"/> shows on one menu item, and the item's own image settings
/// while the icon replaces them.
/// </summary>
internal sealed class MenuItemIcon
{
    private IconImage? _image;
    private DesignTimeProvider? _designTimeProvider;

    public MenuItemIcon(ToolStripMenuItem item) => Item = item;

    public ToolStripMenuItem Item { get; }

    public LucideKind? Kind { get; set; }

    /// <summary>The item's own icon color, or <see cref="Color.Empty"/> to use the shared one.</summary>
    public Color Color { get; set; }

    private Image? OwnImage { get; set; }

    private ToolStripItemImageScaling OwnImageScaling { get; set; }

    public void Show(LucideKind kind, Color color, int size, float strokeWidth, RenderEngine renderEngine, bool designMode)
    {
        if (_image is null)
        {
            OwnImage = Item.Image;
            OwnImageScaling = Item.ImageScaling;
            Item.ImageScaling = ToolStripItemImageScaling.None;
            _image = new IconImage(() => Item.Image, image => Item.Image = image, kind, color, size);

            if (designMode)
            {
                _designTimeProvider = new DesignTimeProvider(this);
                TypeDescriptor.AddProvider(_designTimeProvider, Item);
            }
        }

        _image.Kind = kind;
        _image.Color = color;
        _image.Size = size;
        _image.StrokeWidth = strokeWidth;
        _image.RenderEngine = renderEngine;
    }

    public void Hide()
    {
        if (_image is null)
        {
            return;
        }

        if (_designTimeProvider is not null)
        {
            TypeDescriptor.RemoveProvider(_designTimeProvider, Item);
            _designTimeProvider = null;
        }

        // An image that the application assigned in the meantime stays.
        var showsIcon = _image.IsShown;
        _image.Dispose();
        _image = null;
        if (showsIcon)
        {
            Item.Image = OwnImage;
            Item.ImageScaling = OwnImageScaling;
        }

        OwnImage = null;
    }

    /// <summary>
    /// Makes the designer see the item's own Image and ImageScaling instead of the generated ones.
    /// Otherwise it would save every icon as a bitmap in the form's .resx file.
    /// </summary>
    private sealed class DesignTimeProvider : TypeDescriptionProvider
    {
        private readonly MenuItemIcon _icon;

        public DesignTimeProvider(MenuItemIcon icon)
            : base(TypeDescriptor.GetProvider(icon.Item)) => _icon = icon;

        public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object? instance) =>
            new Descriptor(base.GetTypeDescriptor(objectType, instance)!, _icon);
    }

    private sealed class Descriptor : CustomTypeDescriptor
    {
        private readonly MenuItemIcon _icon;

        public Descriptor(ICustomTypeDescriptor parent, MenuItemIcon icon)
            : base(parent) => _icon = icon;

        public override PropertyDescriptorCollection GetProperties() => Replace(base.GetProperties());

        public override PropertyDescriptorCollection GetProperties(Attribute[]? attributes) =>
            Replace(base.GetProperties(attributes));

        private PropertyDescriptorCollection Replace(PropertyDescriptorCollection properties)
        {
            var result = new PropertyDescriptor[properties.Count];
            for (var index = 0; index < result.Length; index++)
            {
                var property = properties[index];
                result[index] = property.Name switch
                {
                    nameof(ToolStripItem.Image) => new OwnValueProperty(
                        property, null, () => _icon.OwnImage, value => _icon.OwnImage = (Image?)value),
                    nameof(ToolStripItem.ImageScaling) => new OwnValueProperty(
                        property,
                        ToolStripItemImageScaling.SizeToFit,
                        () => _icon.OwnImageScaling,
                        value => _icon.OwnImageScaling = (ToolStripItemImageScaling)value!),
                    _ => property,
                };
            }

            return new PropertyDescriptorCollection(result);
        }
    }

    private sealed class OwnValueProperty : PropertyDescriptor
    {
        private readonly PropertyDescriptor _property;
        private readonly object? _defaultValue;
        private readonly Func<object?> _get;
        private readonly Action<object?> _set;

        public OwnValueProperty(PropertyDescriptor property, object? defaultValue, Func<object?> get, Action<object?> set)
            : base(property)
        {
            _property = property;
            _defaultValue = defaultValue;
            _get = get;
            _set = set;
        }

        public override Type ComponentType => _property.ComponentType;

        public override bool IsReadOnly => _property.IsReadOnly;

        public override Type PropertyType => _property.PropertyType;

        public override object? GetValue(object? component) => _get();

        public override void SetValue(object? component, object? value)
        {
            _set(value);
            OnValueChanged(component, EventArgs.Empty);
        }

        public override bool CanResetValue(object component) => ShouldSerializeValue(component);

        public override void ResetValue(object component) => SetValue(component, _defaultValue);

        public override bool ShouldSerializeValue(object component) => !Equals(_get(), _defaultValue);
    }
}
