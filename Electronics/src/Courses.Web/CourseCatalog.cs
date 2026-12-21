namespace Courses.Web;

/// <summary>
/// A language the lessons are written in. The key is the second part of the file name (lesson.{key}.ipynb) and, except for
/// MatSharp, the <c>lang</c> query parameter; the kernel is the JupyterSharp one that runs it.
/// </summary>
public sealed record CourseLanguage(string Key, string Label, string Kernel)
{
    public static CourseLanguage MatSharp { get; } = new("m", "MatSharp", "matsharp");
    public static CourseLanguage PySharp { get; } = new("py", "PySharp", "pysharp");
    public static CourseLanguage CSharp { get; } = new("cs", "C#", "ndsharp");

    public static IReadOnlyList<CourseLanguage> All { get; } = [MatSharp, PySharp, CSharp];

    /// <summary>The language of a <c>lang</c> query parameter; MatSharp when it is missing or unknown.</summary>
    public static CourseLanguage From(string? key) => All.FirstOrDefault(language => language.Key == key) ?? MatSharp;
}

public sealed record Lesson(string Id, string Title, string Folder)
{
    public CourseLanguage Language { get; init; } = CourseLanguage.MatSharp;

    /// <summary>File name without extension, such as "lesson.m" or "lesson.cs".</summary>
    public string Stem => "lesson." + Language.Key;

    public string Url => $"/lessons/{Id}";
    public string Notebook => Path.Combine(Folder, Stem + ".ipynb");
    public string Markdown => Path.Combine(Folder, Stem + ".md");
    public string ImagesName => Stem + "_images";
    public string Images => Path.Combine(Folder, ImagesName);
    public string MediaUrl(string name) => $"/media/{Id}/{(Language == CourseLanguage.MatSharp ? "" : Language.Key + "/")}{Uri.EscapeDataString(name)}";
    public bool Has(CourseLanguage language) => File.Exists(Path.Combine(Folder, $"lesson.{language.Key}.ipynb"));

    /// <summary>The same lesson in the chosen language; MatSharp when it has no version in that language.</summary>
    public Lesson In(CourseLanguage language) => this with { Language = Has(language) ? language : CourseLanguage.MatSharp };

    /// <summary>Address of this lesson that keeps the language and, if given, the view.</summary>
    public string Link(CourseLanguage language, string? view = null)
    {
        var query = string.Join('&', new[]
        {
            view is null ? null : "view=" + view,
            language == CourseLanguage.MatSharp ? null : "lang=" + language.Key
        }.Where(part => part is not null));
        return query.Length == 0 ? Url : $"{Url}?{query}";
    }
}

public sealed record CoursePart(string Number, string Title, IReadOnlyList<Lesson> Lessons);

public sealed class CourseCatalog
{
    private readonly Dictionary<string, Lesson> lessons;

    public CourseCatalog(IWebHostEnvironment host, IConfiguration config)
    {
        var root = Path.GetFullPath(config["Course:ContentRoot"] ?? "../../Lectures", host.ContentRootPath);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException($"Course content folder does not exist: {root}");

        Parts = NumberedDirectories(root)
            .Select(part => new CoursePart(Number(part).ToString("00"), PartTitle(part),
                NumberedDirectories(part)
                    .Where(folder => File.Exists(Path.Combine(folder, "lesson.m.ipynb")))
                    .Select(folder =>
                    {
                        var id = $"{Number(part)}.{Number(folder)}";
                        var export = Path.Combine(folder, "lesson.m.md");
                        var heading = File.Exists(export) ? File.ReadLines(export).FirstOrDefault() : null;
                        var title = heading?.TrimStart('#', ' ') ?? Humanize(folder);
                        if (title.StartsWith(id + " ", StringComparison.Ordinal))
                            title = title[(id.Length + 1)..];
                        return new Lesson(id, title, folder);
                    }).ToArray()))
            .Where(part => part.Lessons.Count > 0)
            .ToArray();

        All = Parts.SelectMany(part => part.Lessons).ToArray();
        if (All.Count == 0)
            throw new InvalidOperationException($"Found no course notebooks under {root}. Set Course:ContentRoot to the folder containing the numbered parts.");
        lessons = All.ToDictionary(lesson => lesson.Id);
    }

    public IReadOnlyList<CoursePart> Parts { get; }
    public IReadOnlyList<Lesson> All { get; }
    public Lesson? Find(string? id) => id is null ? null : lessons.GetValueOrDefault(id);

    // The heading of the part's README ("# Part 14. Sound, spectrum and equalisation"), else the folder name.
    private static string PartTitle(string folder)
    {
        var readme = Path.Combine(folder, "README.md");
        var heading = File.Exists(readme) ? File.ReadLines(readme).FirstOrDefault()?.TrimStart('#', ' ') : null;
        if (string.IsNullOrWhiteSpace(heading))
            return Humanize(folder);
        var dot = heading.IndexOf(". ", StringComparison.Ordinal);
        return heading.StartsWith("Part ", StringComparison.Ordinal) && dot > 0 ? heading[(dot + 2)..] : heading;
    }

    public static string? MediaType(string name) => Path.GetExtension(name).ToLowerInvariant() switch
    {
        ".png" => "image/png",
        ".svg" => "image/svg+xml",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".wav" => "audio/wav",
        _ => null
    };

    private static IEnumerable<string> NumberedDirectories(string folder) =>
        Directory.EnumerateDirectories(folder)
            .Where(path => Number(path) > 0)
            .OrderBy(Number);

    private static int Number(string path) =>
        int.TryParse(Path.GetFileName(path).Split('-')[0], out var number) ? number : 0;

    private static string Humanize(string path) =>
        Path.GetFileName(path).Split('-', 2)[1].Replace('-', ' ').ReplaceFirstWithUppercase();
}

file static class CourseTitle
{
    public static string ReplaceFirstWithUppercase(this string text) =>
        text.Length > 0 ? char.ToUpperInvariant(text[0]) + text[1..] : text;
}
