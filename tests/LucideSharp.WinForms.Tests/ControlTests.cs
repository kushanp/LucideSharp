using System.ComponentModel;
using System.Runtime.ExceptionServices;
using Xunit;

namespace LucideSharp.WinForms.Tests;

public class ControlTests
{
    public static TheoryData<Type> ToolStripItemTypes => new()
    {
        typeof(IconToolStripButton),
        typeof(IconDropDownButton),
        typeof(IconToolStripSplitButton),
        typeof(IconToolStripMenuItem),
    };

    [Theory]
    [MemberData(nameof(ToolStripItemTypes))]
    public void Tool_strip_item_grows_with_icon_size(Type itemType) => RunSta(() =>
    {
        using var toolStrip = new ToolStrip();
        var item = (ToolStripItem)Activator.CreateInstance(itemType)!;
        item.DisplayStyle = ToolStripItemDisplayStyle.Image;
        toolStrip.Items.Add(item);

        TypeDescriptor.GetProperties(item)["IconSize"]!.SetValue(item, 48);

        var size = item.GetPreferredSize(Size.Empty);
        Assert.True(size.Width >= 48 && size.Height >= 48, $"Preferred size was {size}.");
    });

    [Theory]
    [MemberData(nameof(ToolStripItemTypes))]
    public void Designer_saves_image_scaling_only_when_changed(Type itemType) => RunSta(() =>
    {
        using var item = (ToolStripItem)Activator.CreateInstance(itemType)!;
        var property = TypeDescriptor.GetProperties(item)["ImageScaling"]!;

        Assert.False(property.ShouldSerializeValue(item));

        property.SetValue(item, ToolStripItemImageScaling.SizeToFit);

        Assert.Equal(ToolStripItemImageScaling.SizeToFit, item.ImageScaling);
        Assert.True(property.ShouldSerializeValue(item));
    });

    [Fact]
    public void Icon_follows_inherited_fore_color() => RunSta(() =>
    {
        using var parent = new Panel { ForeColor = Color.Red };
        var icon = new LucideIcon { Kind = LucideKind.Minus, IconSize = 96, Size = new Size(96, 96) };

        parent.Controls.Add(icon);
        Assert.Equal(Color.Red.ToArgb(), CenterPixel(icon));

        parent.ForeColor = Color.Blue;
        Assert.Equal(Color.Blue.ToArgb(), CenterPixel(icon));

        icon.ForeColor = Color.Green;
        Assert.Equal(Color.Green.ToArgb(), CenterPixel(icon));
    });

    [Fact]
    public void Explicit_fore_color_is_kept_even_if_it_matches_the_inherited_one() => RunSta(() =>
    {
        using var parent = new Panel { ForeColor = Color.Red };
        var icon = new LucideIcon();
        icon.ForeColor = icon.ForeColor;

        var expected = icon.ForeColor;
        parent.Controls.Add(icon);

        Assert.Equal(expected, icon.ForeColor);
    });

    [Fact]
    public void Spinning_starts_from_the_rotation_and_does_not_change_it() => RunSta(() =>
    {
        // A horizontal line rotated by 90 degrees is vertical.
        using var icon = new LucideIcon
        {
            Kind = LucideKind.Minus, IconSize = 96, Size = new Size(96, 96), ForeColor = Color.Red, Rotation = 90f, Spin = true
        };
        Assert.Equal(Color.Red.ToArgb(), Pixel(icon, 48, 25));

        // Let the animation run until the line has turned away.
        var timeout = System.Diagnostics.Stopwatch.StartNew();
        while (Pixel(icon, 48, 25) == Color.Red.ToArgb() && timeout.Elapsed < TimeSpan.FromSeconds(5))
        {
            Application.DoEvents();
            Thread.Sleep(5);
        }

        Assert.NotEqual(Color.Red.ToArgb(), Pixel(icon, 48, 25));
        Assert.Equal(90f, icon.Rotation);

        icon.Rotation = 0f;
        icon.Spin = false;

        Assert.Equal(0f, icon.Rotation);
        Assert.Equal(Color.Red.ToArgb(), Pixel(icon, 25, 48));
    });

    private static int CenterPixel(Control control) => Pixel(control, control.Width / 2, control.Height / 2);

    private static int Pixel(Control control, int x, int y)
    {
        using var bitmap = new Bitmap(control.Width, control.Height);
        control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, control.Size));
        return bitmap.GetPixel(x, y).ToArgb();
    }

    /// <summary>Windows Forms controls need a single-threaded apartment; xUnit threads are not.</summary>
    internal static void RunSta(Action action)
    {
        ExceptionDispatchInfo? error = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                error = ExceptionDispatchInfo.Capture(ex);
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        error?.Throw();
    }
}
