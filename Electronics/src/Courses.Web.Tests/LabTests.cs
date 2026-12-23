using Courses.Web.Labs;

namespace Courses.Web.Tests;

/// <summary>Every lab computes over the whole range of its sliders, and gives the numbers its lesson gives.</summary>
public class LabTests
{
    public static TheoryData<string> Labs => new(LabCatalog.All.Select(lab => lab.LessonId));

    private static string Readout(string lesson, string label, params double[] values)
    {
        var lab = LabCatalog.For(lesson)!;
        return lab.Compute(values.Length > 0 ? values : lab.Defaults).Readouts.Single(r => r.Label == label).Value;
    }

    [Theory]
    [MemberData(nameof(Labs))]
    public void ALabComputesAtTheEndsOfItsSliders(string lesson)
    {
        var lab = LabCatalog.For(lesson)!;
        var cases = new List<double[]> { lab.Defaults, lab.Parameters.Select(p => p.Min).ToArray(), lab.Parameters.Select(p => p.Max).ToArray() };
        for (var i = 0; i < lab.Parameters.Count; i++)
            foreach (var end in new[] { lab.Parameters[i].Min, lab.Parameters[i].Max })
            {
                var values = lab.Defaults;
                values[i] = end;
                cases.Add(values);
            }

        foreach (var values in cases)
        {
            var result = lab.Compute(values);
            Assert.NotEmpty(result.Readouts);
            Assert.DoesNotContain(result.Readouts, r => r.Value.Contains("NaN") || r.Value.Contains('∞'));
            Assert.All(result.Charts.SelectMany(c => c.Series), s =>
            {
                Assert.Equal(s.X.Length, s.Y.Length);
                Assert.NotEmpty(s.X);
                Assert.All(s.X.Concat(s.Y), v => Assert.True(double.IsFinite(v), $"{lab.Title}: {s.Label}"));
            });
        }
    }

    [Fact]
    public void TheLabsAgreeWithTheirFormulas()
    {
        Assert.Equal("10.79 s", Readout("2.3", "Threshold reached"));
        Assert.Equal("0.079", Readout("2.5", "Damping ratio"));
        Assert.Equal("8.9 V", Readout("2.5", "Peak"));
        Assert.Equal("2.00 (6.0 dB)", Readout("9.6", "Gain margin"));
        Assert.Equal("unstable", Readout("9.6", "Closed loop", 9, 1, 1));
        Assert.Equal("100 Hz", Readout("13.10", "Frequency seen"));
        // R = 100 kΩ, C = 10 µF: RC ln 3 = 1.0986 s; and 1 / (ln 2 × (10 k + 2 × 47 k) × 100 nF) = 138.7 Hz, duty (10 + 47) / (10 + 94).
        Assert.Equal("1098.61 ms", Readout("12.10", "Pulse width, RC ln 3"));
        Assert.Equal("138.7 Hz", Readout("12.11", "Frequency"));
        Assert.Equal("54.8 %", Readout("12.11", "Duty cycle"));
        Assert.Equal("50 %", Readout("12.11", "Duty cycle", 20, 20, 100, 1));
        // 0.8 × 400 V, within the error of 4096 samples per period.
        Assert.InRange(int.Parse(Readout("15.12", "Fundamental").Split(' ')[0]), 318, 322);
    }
}
