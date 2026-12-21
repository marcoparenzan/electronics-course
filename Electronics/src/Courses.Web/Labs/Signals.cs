using System.Numerics;

namespace Courses.Web.Labs;

/// <summary>The few numerical tools the labs share.</summary>
internal static class Signals
{
    public static double[] Linear(double from, double to, int count) =>
        Enumerable.Range(0, count).Select(k => from + (to - from) * k / (count - 1)).ToArray();

    public static double[] Logarithmic(double from, double to, int count) =>
        Linear(Math.Log10(from), Math.Log10(to), count).Select(e => Math.Pow(10, e)).ToArray();

    public static double Decibel(Complex value) => 20 * Math.Log10(Math.Max(value.Magnitude, 1e-12));

    /// <summary>Unit step response of w0² / (s² + 2 z w0 s + w0²).</summary>
    public static double SecondOrderStep(double t, double w0, double z)
    {
        if (Math.Abs(z - 1) < 1e-6)
            return 1 - Math.Exp(-w0 * t) * (1 + w0 * t);
        if (z < 1)
        {
            var wd = w0 * Math.Sqrt(1 - z * z);
            return 1 - Math.Exp(-z * w0 * t) * (Math.Cos(wd * t) + z / Math.Sqrt(1 - z * z) * Math.Sin(wd * t));
        }
        var s1 = -w0 * (z - Math.Sqrt(z * z - 1));
        var s2 = -w0 * (z + Math.Sqrt(z * z - 1));
        return 1 + (s2 * Math.Exp(s1 * t) - s1 * Math.Exp(s2 * t)) / (s1 - s2);
    }

    /// <summary>Fourth order Runge-Kutta for x' = f(x), returning the state at each of count instants.</summary>
    public static double[][] Integrate(Func<double[], double[]> f, double[] start, double step, int count)
    {
        var states = new double[count][];
        var x = start;
        for (var k = 0; k < count; k++)
        {
            states[k] = x;
            var k1 = f(x);
            var k2 = f(Add(x, k1, step / 2));
            var k3 = f(Add(x, k2, step / 2));
            var k4 = f(Add(x, k3, step));
            x = x.Select((v, i) => v + step / 6 * (k1[i] + 2 * k2[i] + 2 * k3[i] + k4[i])).ToArray();
        }
        return states;

        static double[] Add(double[] a, double[] b, double h) => a.Select((v, i) => v + h * b[i]).ToArray();
    }

    /// <summary>Amplitude of the harmonic number h in a signal that holds exactly one period.</summary>
    public static double Harmonic(double[] period, int h)
    {
        double re = 0, im = 0;
        for (var k = 0; k < period.Length; k++)
        {
            var angle = 2 * Math.PI * h * k / period.Length;
            re += period[k] * Math.Cos(angle);
            im += period[k] * Math.Sin(angle);
        }
        return 2 * Math.Sqrt(re * re + im * im) / period.Length;
    }

    /// <summary>A mono 16 bit WAV file. The first and last 10 ms fade, so that it does not click.</summary>
    public static byte[] Wav(double[] samples, int rate)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        var bytes = samples.Length * 2;
        writer.Write("RIFF"u8); writer.Write(36 + bytes); writer.Write("WAVEfmt "u8);
        writer.Write(16); writer.Write((short)1); writer.Write((short)1); writer.Write(rate);
        writer.Write(rate * 2); writer.Write((short)2); writer.Write((short)16);
        writer.Write("data"u8); writer.Write(bytes);
        var fade = rate / 100;
        for (var k = 0; k < samples.Length; k++)
        {
            var gain = Math.Min(1.0, Math.Min(k, samples.Length - 1 - k) / (double)fade);
            writer.Write((short)Math.Round(Math.Clamp(samples[k] * gain, -1, 1) * short.MaxValue));
        }
        writer.Flush();
        return stream.ToArray();
    }
}
