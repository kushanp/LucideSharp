using System.CodeDom;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Resources;
using Microsoft.CSharp;
using Xunit;

namespace LucideSharp.WinForms.Tests;

public class LucideMenuIconsTests
{
    [Fact]
    public void Shows_icon_in_menu_and_context_menu() => ControlTests.RunSta(() =>
    {
        using var icons = new LucideMenuIcons { IconColor = Color.Red, IconSize = 32 };
        foreach (var menu in new ToolStrip[] { new MenuStrip(), new ContextMenuStrip() })
        {
            using (menu)
            {
                var item = new ToolStripMenuItem("Item");
                menu.Items.Add(item);

                icons.SetKind(item, LucideKind.Minus);

                Assert.Equal(LucideKind.Minus, icons.GetKind(item));
                Assert.Equal(Color.Red.ToArgb(), IconPixel(item, 32));
                Assert.True(item.GetPreferredSize(Size.Empty).Height >= 32);
            }
        }
    });

    [Fact]
    public void Shared_settings_update_all_icons_except_own_colors() => ControlTests.RunSta(() =>
    {
        using var icons = new LucideMenuIcons();
        using var shared = new ToolStripMenuItem();
        using var own = new ToolStripMenuItem();
        icons.SetKind(shared, LucideKind.Minus);
        icons.SetIconColor(own, Color.Green);
        icons.SetKind(own, LucideKind.Minus);

        icons.IconColor = Color.Blue;
        icons.IconSize = 24;

        Assert.Equal(Color.Blue.ToArgb(), IconPixel(shared, 24));
        Assert.Equal(Color.Green.ToArgb(), IconPixel(own, 24));

        icons.SetIconColor(own, Color.Empty);
        Assert.Equal(Color.Blue.ToArgb(), IconPixel(own, 24));
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Removing_the_icon_restores_the_previous_image(bool byDisposing) => ControlTests.RunSta(() =>
    {
        using var image = new Bitmap(10, 10);
        using var item = new ToolStripMenuItem { Image = image };
        using var icons = new LucideMenuIcons();
        icons.SetKind(item, LucideKind.Star);
        icons.SetKind(item, LucideKind.Minus);
        Assert.NotSame(image, item.Image);

        if (byDisposing)
        {
            icons.Dispose();
        }
        else
        {
            icons.SetKind(item, null);
        }

        Assert.Null(icons.GetKind(item));
        Assert.Same(image, item.Image);
        Assert.Equal(10, image.Width);
        Assert.Equal(ToolStripItemImageScaling.SizeToFit, item.ImageScaling);
    });

    [Fact]
    public void Removing_the_icon_keeps_an_image_assigned_later() => ControlTests.RunSta(() =>
    {
        using var image = new Bitmap(10, 10);
        using var item = new ToolStripMenuItem();
        using var icons = new LucideMenuIcons();
        icons.SetKind(item, LucideKind.Star);
        item.Image = image;

        icons.SetKind(item, null);

        Assert.Same(image, item.Image);
    });

    [Fact]
    public void Disposed_item_is_forgotten() => ControlTests.RunSta(() =>
    {
        using var icons = new LucideMenuIcons();
        var item = new ToolStripMenuItem();
        icons.SetKind(item, LucideKind.Star);
        var iconImage = item.Image!;

        item.Dispose();

        Assert.Null(icons.GetKind(item));
        Assert.Throws<ArgumentException>(() => iconImage.Width);
        icons.IconColor = Color.Red;
    });

    [Fact]
    public void Items_with_their_own_icon_are_not_extended() => ControlTests.RunSta(() =>
    {
        using var icons = new LucideMenuIcons();
        using var item = new IconToolStripMenuItem();

        Assert.False(((IExtenderProvider)icons).CanExtend(item));
        Assert.Throws<ArgumentException>(() => icons.SetKind(item, LucideKind.Star));
    });

    [Fact]
    public void Designer_saves_the_settings_but_not_the_generated_image() => ControlTests.RunSta(() =>
    {
        using var surface = new DesignSurface(typeof(Form));
        var host = (IDesignerHost)surface.GetService(typeof(IDesignerHost))!;
        var resources = new ResourceRecorder();
        host.AddService(typeof(IResourceService), resources);
        var icons = (LucideMenuIcons)host.CreateComponent(typeof(LucideMenuIcons), "menuIcons");
        var item = (ToolStripMenuItem)host.CreateComponent(typeof(ToolStripMenuItem), "cutItem");
        var plain = (ToolStripMenuItem)host.CreateComponent(typeof(ToolStripMenuItem), "plainItem");

        // Set the values the way the Properties window does.
        icons.IconSize = 24;
        SetProperty(item, "Kind", LucideKind.Scissors);
        SetProperty(item, "IconColor", Color.Firebrick);
        Assert.Equal(24, item.Image!.Width);

        var code = GenerateDesignerCode(host);

        Assert.Contains("menuIcons.SetKind(this.cutItem, LucideSharp.WinForms.LucideKind.Scissors)", code);
        Assert.Contains("menuIcons.SetIconColor(this.cutItem, System.Drawing.Color.Firebrick)", code);
        Assert.Contains("menuIcons.IconSize = 24", code);
        Assert.DoesNotContain("SetKind(this.plainItem", code);
        Assert.DoesNotContain("SetIconColor(this.plainItem", code);
        Assert.DoesNotContain(".Image", code);

        // Only the position in the component tray goes to the .resx file, as for any component.
        Assert.Equal(new[] { "menuIcons.TrayLocation" }, resources.Names);

        // An image chosen in the designer belongs to the item and is still saved.
        using var ownImage = new Bitmap(10, 10);
        SetProperty(item, "Image", ownImage);
        var imageProperty = TypeDescriptor.GetProperties(item)["Image"]!;
        Assert.True(imageProperty.ShouldSerializeValue(item));
        Assert.Same(ownImage, imageProperty.GetValue(item));
        Assert.Equal(24, item.Image!.Width);

        SetProperty(item, "Kind", null);
        Assert.Same(ownImage, item.Image);
    });

    private static void SetProperty(object component, string name, object? value)
    {
        // The name of an extender property is qualified when it clashes; match on the plain name.
        var property = TypeDescriptor.GetProperties(component).Cast<PropertyDescriptor>().Single(p => p.Name == name);
        property.SetValue(component, value);
    }

    private static string GenerateDesignerCode(IDesignerHost host)
    {
        var manager = new DesignerSerializationManager(host);
        using (manager.CreateSession())
        {
            var root = host.RootComponent;
            var serializer = (TypeCodeDomSerializer)((IDesignerSerializationManager)manager)
                .GetSerializer(root.GetType(), typeof(TypeCodeDomSerializer))!;
            CodeTypeDeclaration type = serializer.Serialize(manager, root, host.Container.Components);
            using var provider = new CSharpCodeProvider();
            using var writer = new StringWriter();
            provider.GenerateCodeFromType(type, writer, new CodeGeneratorOptions());
            var errors = string.Join(Environment.NewLine, manager.Errors.Cast<object>());
            return writer + errors;
        }
    }

    /// <summary>Stands in for the form's .resx file and records what the designer saves to it.</summary>
    private sealed class ResourceRecorder : IResourceService, IResourceWriter
    {
        public List<string> Names { get; } = new();

        public IResourceReader? GetResourceReader(CultureInfo info) => null;

        public IResourceWriter GetResourceWriter(CultureInfo info) => this;

        public void AddResource(string name, string? value) => Names.Add(name);

        public void AddResource(string name, object? value) => Names.Add(name);

        public void AddResource(string name, byte[]? value) => Names.Add(name);

        public void Generate()
        {
        }

        public void Close()
        {
        }

        public void Dispose()
        {
        }
    }

    private static int IconPixel(ToolStripItem item, int size)
    {
        var image = (Bitmap)item.Image!;
        Assert.Equal(new Size(size, size), image.Size);
        return image.GetPixel(size / 2, size / 2).ToArgb();
    }
}
