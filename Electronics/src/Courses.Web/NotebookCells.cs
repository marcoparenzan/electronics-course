using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Courses.Web;

/// <summary>A picture or a sound under a cell.</summary>
public sealed record CellMedia(string Url, bool IsAudio);

public sealed record NotebookCell(int Index, bool IsMarkdown, string Source, string Language,
    IReadOnlyList<string> Output, IReadOnlyList<CellMedia> Media);

/// <summary>
/// The cells of an .ipynb file. Text outputs are always read from the file. Pictures and sounds are read from it only for a
/// notebook that has just been run; a saved lesson serves them from its images folder.
/// </summary>
public static partial class NotebookCells
{
    public static NotebookCell[] Read(string json, bool embeddedMedia = false)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("cells").EnumerateArray().Select((cell, index) =>
        {
            var outputs = cell.TryGetProperty("outputs", out var list) ? list.EnumerateArray().ToArray() : [];
            return new NotebookCell(index, Text(cell, "cell_type") == "markdown", Text(cell, "source"), Language(cell),
                outputs.Select(OutputText).Where(text => text.Length > 0).ToArray(),
                embeddedMedia ? outputs.Select(Embedded).OfType<CellMedia>().ToArray() : []);
        }).ToArray();
    }

    // The editor language of a cell (vscode.languageId): matsharp, ndsharp (C#), pysharp.
    private static string Language(JsonElement cell) =>
        cell.TryGetProperty("metadata", out var metadata) && metadata.TryGetProperty("vscode", out var vscode) &&
        vscode.TryGetProperty("languageId", out var id) && id.GetString() is { Length: > 0 } language ? language : "matsharp";

    private static string OutputText(JsonElement output)
    {
        if (output.TryGetProperty("data", out var data))
            return data.TryGetProperty("image/png", out _) || data.TryGetProperty("text/html", out _) ? "" : Text(data, "text/plain");
        if (Text(output, "output_type") == "error")
            return Text(output, "ename") + ": " + Text(output, "evalue");
        return Text(output, "text");
    }

    // Nothing from the notebook is put into the page as HTML: a drawing becomes an image, a sound an audio element.
    private static CellMedia? Embedded(JsonElement output)
    {
        if (!output.TryGetProperty("data", out var data))
            return null;
        if (Text(data, "image/png") is { Length: > 0 } png)
            return new("data:image/png;base64," + png.ReplaceLineEndings(""), IsAudio: false);
        var html = Text(data, "text/html");
        if (html.StartsWith("<svg", StringComparison.Ordinal))
            return new("data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(html)), IsAudio: false);
        var sound = Sound().Match(html);
        return sound.Success ? new(sound.Groups[1].Value, IsAudio: true) : null;
    }

    [GeneratedRegex(@"^<audio[^>]*\ssrc=""(data:audio/wav;base64,[A-Za-z0-9+/=]+)""")]
    private static partial Regex Sound();

    private static string Text(JsonElement element, string property)
    {
        if (!element.TryGetProperty(property, out var value))
            return "";
        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString() ?? "",
            JsonValueKind.Array => string.Concat(value.EnumerateArray().Select(item => item.GetString())),
            _ => ""
        };
    }
}
