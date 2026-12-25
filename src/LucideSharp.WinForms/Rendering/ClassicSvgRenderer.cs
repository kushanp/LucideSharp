extern alias ClassicSvg;

namespace LucideSharp.WinForms.Rendering;

internal sealed class ClassicSvgRenderer : IIconRenderer
{
    public static ClassicSvgRenderer Instance { get; } = new();

    public RenderEngine Engine => RenderEngine.ClassicSvg;

    public Bitmap Render(string svgContent, int size)
    {
        var document = ClassicSvg::Svg.SvgDocument.FromSvg<ClassicSvg::Svg.SvgDocument>(svgContent);
        document.Width = size;
        document.Height = size;
        return document.Draw(size, size);
    }
}
