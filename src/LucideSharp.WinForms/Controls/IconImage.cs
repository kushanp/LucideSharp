namespace LucideSharp.WinForms;

/// <summary>
/// The icon settings shared by the button-like controls. Renders the icon again whenever a setting
/// changes, assigns it to the control, and disposes the image it replaces.
/// </summary>
internal sealed class IconImage : IDisposable
{
    private readonly Func<Image?> _getControlImage;
    private readonly Action<Image?> _setControlImage;

    private LucideKind _kind;
    private Color _color;
    private int _size;
    private float _strokeWidth = 2f;
    private float _rotation;
    private FlipMode _flip = FlipMode.None;
    private RenderEngine _renderEngine = RenderEngine.SvgSkia;
    private Image? _ownedImage;

    public IconImage(
        Func<Image?> getControlImage,
        Action<Image?> setControlImage,
        LucideKind kind = LucideKind.Heart,
        Color? color = null,
        int size = 16)
    {
        _kind = kind;
        _color = color ?? Color.Black;
        _size = size;
        _getControlImage = getControlImage;
        _setControlImage = setControlImage;
        Update();
    }

    /// <summary>Whether the control still shows this icon rather than an image assigned by the application.</summary>
    public bool IsShown => _ownedImage is not null && ReferenceEquals(_getControlImage(), _ownedImage);

    public LucideKind Kind
    {
        get => _kind;
        set => Set(ref _kind, value);
    }

    public Color Color
    {
        get => _color;
        set => Set(ref _color, value);
    }

    public int Size
    {
        get => _size;
        set => Set(ref _size, Math.Max(1, value));
    }

    public float StrokeWidth
    {
        get => _strokeWidth;
        set => Set(ref _strokeWidth, value);
    }

    public float Rotation
    {
        get => _rotation;
        set => Set(ref _rotation, value % 360f);
    }

    public FlipMode Flip
    {
        get => _flip;
        set => Set(ref _flip, value);
    }

    public RenderEngine RenderEngine
    {
        get => _renderEngine;
        set => Set(ref _renderEngine, value);
    }

    public void Dispose()
    {
        if (_ownedImage is null)
        {
            return;
        }

        if (IsShown)
        {
            _setControlImage(null);
        }

        _ownedImage.Dispose();
        _ownedImage = null;
    }

    private void Set<T>(ref T field, T value)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        Update();
    }

    private void Update()
    {
        var previous = _ownedImage;
        _ownedImage = Lucide.GetImage(_kind, _size, _color, _strokeWidth, _rotation, _flip, _renderEngine);
        _setControlImage(_ownedImage);
        previous?.Dispose();
    }
}
