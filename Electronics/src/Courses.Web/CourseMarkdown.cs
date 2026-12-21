using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Courses.Web;

public sealed class CourseMarkdown(CourseCatalog catalog)
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UsePipeTables().UseAutoIdentifiers().UseMathematics().DisableHtml().Build();

    public string Render(string markdown, Lesson lesson, bool removeTitle = false, string? runFolder = null)
    {
        var document = Markdown.Parse(markdown, Pipeline);
        if (removeTitle && document.FirstOrDefault() is HeadingBlock { Level: 1 } heading)
            document.Remove(heading);

        foreach (var link in document.Descendants<LinkInline>())
        {
            var url = link.Url;
            if (string.IsNullOrEmpty(url) || url.StartsWith('#'))
                continue;
            if (Uri.TryCreate(url, UriKind.Absolute, out var absolute))
            {
                if (absolute.Scheme is not ("http" or "https" or "mailto"))
                    link.Url = null;
                continue;
            }
            if (url.StartsWith("//") || url.Contains('\\'))
            {
                link.Url = null;
                continue;
            }

            var parts = url.Split('#', 2);
            var relative = Uri.UnescapeDataString(parts[0]);
            var anchor = parts.Length == 2 ? "#" + parts[1] : "";
            var name = Path.GetFileName(relative);
            if (relative == lesson.ImagesName + "/" + name && CourseCatalog.MediaType(name) is { } media)
            {
                var generated = runFolder is null ? null : Path.Combine(runFolder, lesson.ImagesName, name);
                link.Url = generated is not null && File.Exists(generated)
                    ? $"data:{media};base64,{Convert.ToBase64String(File.ReadAllBytes(generated))}"
                    : lesson.MediaUrl(name);
                continue;
            }

            var destination = Path.GetFullPath(relative, lesson.Folder);
            var linkedLesson = catalog.All.FirstOrDefault(item =>
                string.Equals(item.Markdown, destination, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(item.Notebook, destination, StringComparison.OrdinalIgnoreCase));
            // The plan of the course and the README of a part have no page of their own: both are the syllabus.
            link.Url = linkedLesson is not null ? linkedLesson.Link(lesson.IsPython && linkedLesson.HasPython) + anchor
                : name is "PLAN.md" or "README.md" ? "/#syllabus" : null;
        }

        return Markdown.ToHtml(document, Pipeline);
    }
}
