using System.Net;
using System.Text.RegularExpressions;
using Courses.Web;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Courses.Web.Tests;

/// <summary>Opens the whole course through the application: every lesson page, its notebook view, its figures and links.</summary>
public class CourseTests(WebApplicationFactory<Program> app) : IClassFixture<WebApplicationFactory<Program>>
{
    private CourseCatalog Catalog => app.Services.GetRequiredService<CourseCatalog>();

    [Fact]
    public void TheCatalogHasEveryPartAndLesson()
    {
        Assert.Equal(31, Catalog.Parts.Count);
        Assert.Equal(273, Catalog.All.Count);
        Assert.Equal("Sensors, measurement and tolerances", Catalog.Parts[17].Title);
        Assert.Equal("Lines, coupling and decoupling", Catalog.Parts[18].Title);
        Assert.Equal("Machines and magnetics", Catalog.Parts[19].Title);
        Assert.Equal("Radio frequency and phase-locked loops", Catalog.Parts[20].Title);
        Assert.Equal("Components and wiring", Catalog.Parts[21].Title);
        Assert.Equal("Thyristors and protection", Catalog.Parts[22].Title);
        Assert.Equal("Light", Catalog.Parts[23].Title);
        Assert.Equal("Sensors in practice", Catalog.Parts[24].Title);
        Assert.Equal("Hands-on", Catalog.Parts[25].Title);
        Assert.Equal("Digital in practice", Catalog.Parts[26].Title);
        Assert.Equal("Microcontrollers", Catalog.Parts[27].Title);
        Assert.Equal("Programmable logic", Catalog.Parts[28].Title);
        Assert.Equal("Motors and audio", Catalog.Parts[29].Title);
        Assert.Equal("Modular electronics", Catalog.Parts[30].Title);
        Assert.Equal("Sound, spectrum and equalisation", Catalog.Parts[13].Title);
        Assert.All(Catalog.All, lesson => Assert.True(File.Exists(lesson.Markdown), $"{lesson.Id} has no lesson.m.md"));
        Assert.All(Catalog.All, lesson => Assert.All(CourseLanguage.All, language =>
        {
            Assert.True(lesson.Has(language), $"{lesson.Id} has no lesson.{language.Key}.ipynb");
            Assert.True(File.Exists(lesson.In(language).Markdown), $"{lesson.Id} has no lesson.{language.Key}.md");
        }));
    }

    [Fact]
    public void AnExecutedNotebookGivesItsTextPicturesAndSounds()
    {
        const string json = """
            {"cells":[{"cell_type":"code","source":["1"],"metadata":{"vscode":{"languageId":"ndsharp"}},"outputs":[
              {"output_type":"display_data","data":{"text/plain":"x = 1"}},
              {"output_type":"display_data","data":{"image/png":"AAAA"}},
              {"output_type":"display_data","data":{"text/html":"<svg xmlns='http://www.w3.org/2000/svg'></svg>"}},
              {"output_type":"display_data","data":{"text/html":"<audio controls src=\"data:audio/wav;base64,UklGRg==\"></audio>"}},
              {"output_type":"display_data","data":{"text/html":"<script>alert(1)</script>"}}]}]}
            """;

        var cell = Assert.Single(NotebookCells.Read(json, embeddedMedia: true));

        Assert.Equal(["x = 1"], cell.Output);
        Assert.Equal("ndsharp", cell.Language);
        Assert.Equal([false, false, true], cell.Media.Select(media => media.IsAudio));
        Assert.All(cell.Media, media => Assert.StartsWith("data:", media.Url));
        Assert.Empty(Assert.Single(NotebookCells.Read(json)).Media);
    }

    [Fact]
    public async Task EveryLabHasItsPage()
    {
        var client = app.CreateClient();
        var list = await client.GetStringAsync("/labs");
        foreach (var lab in Courses.Web.Labs.LabCatalog.All)
        {
            var url = Catalog.Find(lab.LessonId)!.Link(CourseLanguage.MatSharp, "lab");
            Assert.Contains($"href=\"{url}\"", list);
            var html = await client.GetStringAsync(url);
            Assert.Contains("lab-controls", html);
            Assert.Contains("lab-chart", html);
        }
    }

    [Fact]
    public async Task EveryLessonOpensWithItsFiguresAndLinks()
    {
        var client = app.CreateClient();
        var problems = new List<string>();
        var media = new HashSet<string>();
        var links = new HashSet<string>();

        foreach (var lesson in Catalog.All)
            foreach (var url in CourseLanguage.All.SelectMany(language => new[] { lesson.Link(language), lesson.Link(language, "notebook") }))
            {
                var response = await client.GetAsync(url);
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    problems.Add($"{url}: {(int)response.StatusCode}");
                    continue;
                }
                var html = await response.Content.ReadAsStringAsync();
                if (url.Contains("lang=") && html.Contains($"src=\"/media/{lesson.Id}/cell-"))
                    problems.Add($"{url}: shows a MatSharp figure in another language");
                if (html.Contains("href=\"\""))
                    problems.Add($"{url}: a link leads nowhere");
                foreach (Match match in Regex.Matches(html, "(?:src|href)=\"(/media/[^\"]+)\""))
                    media.Add(match.Groups[1].Value);
                foreach (Match match in Regex.Matches(html, "href=\"(/lessons/[^\"#]+)"))
                    links.Add(WebUtility.HtmlDecode(match.Groups[1].Value));
            }

        foreach (var url in media.Concat(links.Where(link => !link.Contains('?'))))
        {
            using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            if (response.StatusCode != HttpStatusCode.OK)
                problems.Add($"{url}: {(int)response.StatusCode}");
        }

        Assert.True(media.Count(url => !url.Contains("/py/") && !url.Contains("/cs/")) > 300, $"only {media.Count} figures found");
        Assert.True(media.Count(url => url.Contains("/py/")) > 300, "too few PySharp figures");
        Assert.True(media.Count(url => url.Contains("/cs/")) > 300, "too few C# figures");
        Assert.Empty(problems);
    }
}
