# 14.4 The spectrogram

**Question.** How can we see both when and at what frequency?

**You need:** [chapter 14.3](../03-reading-a-spectrum/lesson.m.md). **You get:** the short-time transform and its time-frequency trade.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 4000 Hz |
| signal | a rising tone, then a click | 2 s |
| windows | | 32 and 512 samples |

## Equations

Cut the signal into overlapping windowed frames and transform each:

$$X(m, k) = \sum_{n=0}^{L-1} x(n + mH)\, w(n)\, e^{-j2\pi kn/L} \tag{1}$$

A frame of length $L$ lasts $L/f_s$ and resolves $f_s/L$: the product is fixed,

$$\Delta t\,\Delta f \approx 1 \tag{2}$$

A **linear chirp** $x = \sin\big(2\pi (f_1t + \tfrac{\beta}{2} t^2)\big)$ has instantaneous frequency $f_1 + \beta t$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var fs = 4000;
var t = Arange(2*fs).Map(k => k/fs);
var x = t.Map(v => Sin(2*PI*(200*v + 0.5*600*v*v)));
for (int k = fs - 1; k < fs + 5; k++) x[k] = 6;
var peak = Abs(x).Max();
Sound(x.Map(v => 0.3*v/peak), fs, normalize: false);
```

[Listen (WAV)](lesson.cs_images/cell-005-1.wav)

```ndsharp
(double[][] S, double[] Tm, double[] Fr) Stft(double[] v, int L, int H, int rate)
{
    var w = Hann(L);
    var M = (v.Length - L)/H + 1;
    var S = Enumerable.Range(0, L/2 + 1).Select(_ => new double[M]).ToArray();   // one row per frequency
    for (int m = 0; m < M; m++)
    {
        var X = Spectrum(v[(m*H)..(m*H + L)].Map(w, (p, q) => p*q));
        for (int i = 0; i <= L/2; i++) S[i][m] = 20*Log10(X[i].Magnitude + 1e-6);
    }
    return (S, Arange(M).Map(m => (m*H + L/2.0)/rate), Arange(L/2 + 1).Map(i => i*rate/L));
}

NewFigure(6.2, 6.4);
var lengths = new[] { 32, 512 };
for (int m = 0; m < 2; m++)
{
    var L = lengths[m];
    var (S, tm, fr) = Stft(x, L, L/4, fs);
    double dt = tm[1] - tm[0], df = fr[1] - fr[0];
    Subplot(2, 1, m + 1);
    Image(S.Map(row => row.Map(v => Max(v, -20))), tm[0] - dt/2, tm[^1] + dt/2, fr[0] - df/2, fr[^1] + df/2);
    YLabel("Hz"); Title($"window of {L} samples");
}
XLabel("time (s)");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

## Check

The ridge follows $f_1 + \beta t$; the short window locates the click in time, the long one the frequency.

```ndsharp
var (S5, tm5, fr5) = Stft(x, 512, 128, fs);
var col = Find(tm5, v => v > 0.5)[0];
var line = ArgMax(S5.Map(row => row[col]));
Check(Abs(fr5[line] - (200 + 600*tm5[col])) < 2.0*fs/512, "chirp");
var (S2, tm2, _) = Stft(x, 32, 8, fs);
var level = Arange(tm2.Length).Map(m => S2.Average(row => row[(int)m]));
var top = level.Max();
var broad = tm2.At(Find(level, v => v > top - 6));
Check(broad.Max() - broad.Min() < 0.02 && Abs(broad.Average() - 1) < 0.02, "click located");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

With a short-time transform, choosing the window according to what matters: short for events, long for pitch.

## Limits

- **No window wins**: that is (2).
- Other representations (wavelets) vary the window with frequency.

## Exercises

1. $\Delta f$ with 512 samples at 4000 Hz?
2. Duration of that frame?
3. Frequency of the chirp at 1.5 s?

### Solutions

```ndsharp
Console.WriteLine($"1.  {fs/512.0:F1} Hz");
Console.WriteLine($"2.  {1e3*512/fs:F0} ms");
Console.WriteLine($"3.  {200 + 600*1.5:F0} Hz");
```

```text
1.  7.8 Hz
2.  128 ms
3.  1100 Hz
```

## Summary

- Frames, windows, FFT, picture.

**Next:** [chapter 14.5](../05-microphones-loudspeakers-crossovers/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
