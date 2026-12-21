using System.Globalization;

namespace Courses.Web.Labs;

/// <summary>A quantity the reader moves. With <see cref="Choices"/> the value is one of a short list instead of a range.</summary>
public sealed record LabParameter(string Label, string Unit, double Min, double Max, double Step, double Default,
    IReadOnlyList<(double Value, string Label)>? Choices = null);

public enum LabStyle { Line, Dashed, Dots, Crosses, Stems }

public sealed record LabSeries(string Label, double[] X, double[] Y, LabStyle Style = LabStyle.Line);

public sealed record LabChart(string Title, string XLabel, string YLabel, IReadOnlyList<LabSeries> Series)
{
    public bool LogX { get; init; }

    /// <summary>One unit of x as long as one unit of y, for maps of the complex plane.</summary>
    public bool Equal { get; init; }
}

public sealed record LabReadout(string Label, string Value);

/// <summary>A signal that can be listened to; samples between -1 and 1.</summary>
public sealed record LabSound(string Label, double[] Samples, int Rate);

public sealed record LabResult(IReadOnlyList<LabChart> Charts, IReadOnlyList<LabReadout> Readouts)
{
    public IReadOnlyList<LabSound> Sounds { get; init; } = [];
}

/// <summary>An experiment attached to a lesson. <see cref="Compute"/> gets the values in the order of <see cref="Parameters"/>.</summary>
public sealed record Lab(string LessonId, string Title, string Intro, string Try,
    IReadOnlyList<LabParameter> Parameters, Func<double[], LabResult> Compute)
{
    public double[] Defaults => Parameters.Select(p => p.Default).ToArray();

    public static string Format(double value, string format = "0.###") => value.ToString(format, CultureInfo.InvariantCulture);
}
