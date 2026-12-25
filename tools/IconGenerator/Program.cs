using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LucideSharp.IconGenerator;

var options = GeneratorOptions.Parse(args);
var outputRoot = options.ResolvedOutputDirectory;
var enumPath = Path.Combine(outputRoot, "LucideKind.cs");
var dataPath = Path.Combine(outputRoot, "Data", "LucideIconData.cs");

Console.WriteLine("LucideSharp Icon Generator");
Console.WriteLine($"Repository : {options.Repository}");
Console.WriteLine($"Branch     : {options.Branch}");
Console.WriteLine($"Output     : {outputRoot}");
Console.WriteLine();

using var http = new HttpClient();
http.DefaultRequestHeaders.UserAgent.ParseAdd("LucideSharp-IconGenerator/1.0");
http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
http.Timeout = TimeSpan.FromMinutes(10);

Console.WriteLine("Fetching icon list from GitHub...");
var iconFiles = await GetIconFilesAsync(http, options.Repository, options.Branch);
Console.WriteLine($"Found {iconFiles.Count} SVG icons.");

Directory.CreateDirectory(Path.GetDirectoryName(dataPath)!);

var existing = LoadExistingIcons(enumPath, dataPath);

var downloaded = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
var downloadParallelism = Math.Clamp(Environment.ProcessorCount, 4, 16);
await Parallel.ForEachAsync(
    iconFiles,
    new ParallelOptions { MaxDegreeOfParallelism = downloadParallelism },
    async (file, cancellationToken) =>
    {
        downloaded[file] = await DownloadSvgAsync(http, options.Repository, options.Branch, file, cancellationToken);
    });

var icons = IconCatalog.Merge(existing, downloaded);
var retired = existing.Where(icon => !downloaded.ContainsKey(icon.FileName)).ToList();
Console.WriteLine($"{icons.Count - existing.Count} new, {retired.Count} no longer in the repository (kept).");
foreach (var icon in retired)
{
    Console.WriteLine($"  kept: {icon.FileName}");
}

Console.WriteLine("Writing generated source files...");
await File.WriteAllTextAsync(enumPath, IconCatalog.BuildEnumSource(icons), Encoding.UTF8);
await File.WriteAllTextAsync(dataPath, IconCatalog.BuildDataSource(icons), Encoding.UTF8);

Console.WriteLine();
Console.WriteLine($"Generated {icons.Count} icons.");
Console.WriteLine($"  {enumPath}");
Console.WriteLine($"  {dataPath}");
Console.WriteLine("Done.");

static async Task<IReadOnlyList<string>> GetIconFilesAsync(HttpClient http, string repository, string branch)
{
    var treeUrl = $"https://api.github.com/repos/{repository}/git/trees/{branch}?recursive=1";
    using var response = await http.GetAsync(treeUrl);
    response.EnsureSuccessStatusCode();

    await using var stream = await response.Content.ReadAsStreamAsync();
    using var document = await JsonDocument.ParseAsync(stream);
    if (document.RootElement.TryGetProperty("truncated", out var truncated) && truncated.GetBoolean())
    {
        throw new InvalidOperationException("GitHub returned an incomplete file list, so new icons could be missed.");
    }

    var tree = document.RootElement.GetProperty("tree");

    var icons = new List<string>();
    foreach (var node in tree.EnumerateArray())
    {
        if (node.GetProperty("type").GetString() != "blob")
        {
            continue;
        }

        var path = node.GetProperty("path").GetString();
        if (path is null ||
            !path.StartsWith($"{GeneratorDefaults.IconsFolder}/", StringComparison.Ordinal) ||
            !path.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
        {
            continue;
        }

        icons.Add(Path.GetFileNameWithoutExtension(path));
    }

    return icons;
}

static async Task<string> DownloadSvgAsync(
    HttpClient http,
    string repository,
    string branch,
    string iconName,
    CancellationToken cancellationToken)
{
    var url = $"https://raw.githubusercontent.com/{repository}/{branch}/{GeneratorDefaults.IconsFolder}/{iconName}.svg";
    return await http.GetStringAsync(url, cancellationToken);
}

static IReadOnlyList<GeneratedIcon> LoadExistingIcons(string enumPath, string dataPath)
{
    if (!File.Exists(enumPath) && !File.Exists(dataPath))
    {
        Console.WriteLine("No existing icons in the output folder: numbering starts from 0.");
        return [];
    }

    return IconCatalog.Parse(File.ReadAllText(enumPath), File.ReadAllText(dataPath));
}

internal static class GeneratorDefaults
{
    public const string DefaultRepo = "lucide-icons/lucide";
    public const string DefaultBranch = "main";
    public const string IconsFolder = "icons";
}

internal sealed record GeneratorOptions(
    string Repository,
    string Branch,
    string? OutputDirectory = null)
{
    public string ResolvedOutputDirectory => OutputDirectory ?? Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..", "..", "..",
        "src", "LucideSharp.WinForms"));

    public static GeneratorOptions Parse(string[] args)
    {
        var repository = GeneratorDefaults.DefaultRepo;
        var branch = GeneratorDefaults.DefaultBranch;
        string? outputDirectory = null;

        for (var index = 0; index < args.Length; index++)
        {
            switch (args[index])
            {
                case "--repo" when index + 1 < args.Length:
                    repository = args[++index];
                    break;
                case "--branch" when index + 1 < args.Length:
                    branch = args[++index];
                    break;
                case "--output" when index + 1 < args.Length:
                    outputDirectory = args[++index];
                    break;
                case "--help":
                case "-h":
                    PrintHelp();
                    Environment.Exit(0);
                    break;
            }
        }

        return new GeneratorOptions(
            string.IsNullOrWhiteSpace(repository) ? GeneratorDefaults.DefaultRepo : repository,
            string.IsNullOrWhiteSpace(branch) ? GeneratorDefaults.DefaultBranch : branch,
            outputDirectory);
    }

    private static void PrintHelp()
    {
        Console.WriteLine("LucideSharp Icon Generator");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet run --project tools/IconGenerator");
        Console.WriteLine("  dotnet run --project tools/IconGenerator -- --output <path>");
        Console.WriteLine("  dotnet run --project tools/IconGenerator -- --repo lucide-icons/lucide --branch main");
    }
}