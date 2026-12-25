using LucideSharp.IconGenerator;
using Xunit;

namespace LucideSharp.WinForms.Tests;

public class IconCatalogTests
{
    [Fact]
    public void Shipped_sources_can_be_read_back()
    {
        var icons = LoadShippedIcons();

        Assert.Equal(Enum.GetValues(typeof(LucideKind)).Length, icons.Count);
        for (var value = 0; value < icons.Count; value++)
        {
            Assert.Equal(((LucideKind)value).ToString(), icons[value].EnumName);
            Assert.EndsWith("</svg>", icons[value].SvgContent.TrimEnd());
        }
    }

    [Fact]
    public void Updating_keeps_existing_values()
    {
        var existing = LoadShippedIcons();
        var downloaded = existing.ToDictionary(icon => icon.FileName, icon => icon.SvgContent);
        downloaded.Remove("heart");
        downloaded["star"] = "<svg>new star</svg>";
        downloaded["zz-new"] = "<svg>z</svg>";
        downloaded["a-1-new"] = "<svg a=\"\\\">a</svg>";

        var merged = IconCatalog.Merge(existing, downloaded);

        // Existing icons keep their place, even when removed upstream or redrawn.
        Assert.Equal(existing.Select(icon => icon.EnumName), merged.Take(existing.Count).Select(icon => icon.EnumName));
        Assert.Equal(existing[(int)LucideKind.Heart], merged[(int)LucideKind.Heart]);
        Assert.Equal("<svg>new star</svg>", merged[(int)LucideKind.Star].SvgContent);

        // New icons are added at the end, in name order.
        Assert.Equal(new[] { "A_1New", "ZzNew" }, merged.Skip(existing.Count).Select(icon => icon.EnumName));

        // Writing and reading again gives the same icons.
        var roundTrip = IconCatalog.Parse(IconCatalog.BuildEnumSource(merged), IconCatalog.BuildDataSource(merged));
        Assert.Equal(merged, roundTrip);
    }

    [Fact]
    public void Clashing_name_does_not_rename_the_existing_icon()
    {
        var existing = new[] { new GeneratedIcon("foo-bar", "FooBar", "<svg/>") };
        var downloaded = new Dictionary<string, string> { ["foo-Bar"] = "<svg/>", ["foo-bar"] = "<svg/>" };

        var merged = IconCatalog.Merge(existing, downloaded);

        Assert.Equal(new[] { "FooBar", "FooBar_2" }, merged.Select(icon => icon.EnumName));
    }

    private static IReadOnlyList<GeneratedIcon> LoadShippedIcons()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "Generated");
        return IconCatalog.Parse(
            File.ReadAllText(Path.Combine(folder, "LucideKind.cs")),
            File.ReadAllText(Path.Combine(folder, "LucideIconData.cs")));
    }
}
