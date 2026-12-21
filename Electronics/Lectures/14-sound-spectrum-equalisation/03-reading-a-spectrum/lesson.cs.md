# 14.3 Reading a spectrum

**Question.** A pure tone shows a whole mountain in the spectrum. Why?

**You need:** [chapter 14.2](../02-from-fourier-to-the-fft/lesson.m.md). **You get:** leakage, windows, resolution and zero-padding.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 1000 Hz |
| $N$ | record length | 200 samples |
| tones | | 102.5 Hz and, later, 100 and 106 Hz |

## Equations

The DFT sees a record of length $T = N/f_s$, repeated for ever. Its lines are spaced $1/T$. A tone that does not complete a whole number of cycles **leaks** into all of them.

Multiplying by a **window** that goes smoothly to zero lowers the leakage, at the price of a wider peak:

$$w_{Hann}(n) = \tfrac12 - \tfrac12\cos\frac{2\pi n}{N-1} \tag{1}$$

Two tones are separated only if $\Delta f$ exceeds about $1/T$ (rectangular) or $2/T$ (Hann). **Zero-padding** draws the same transform at more points: it adds no information.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
int fs = 1000, N = 200;
var x = Arange(N).Map(n => Sin(2*PI*102.5*n/fs));
int M = 8192;
var f = Arange(M/2).Map(k => k*fs/M);

double[] Blackman(int count) => Arange(count).Map(i => 0.42 - 0.5*Cos(2*PI*i/(count - 1)) + 0.08*Cos(4*PI*i/(count - 1)));

double[] Spec(double[] v, double[] w, int size)
{
    var X = Abs(Spectrum(Concat(v.Map(w, (p, q) => p*q), Zeros(size - v.Length))));
    var top = X.Max();
    return X[..(size/2)].Map(a => 20*Log10(a/top + 1e-9));
}

double[] Sr = Spec(x, Ones(N), M), Sh = Spec(x, Hann(N), M), Sb = Spec(x, Blackman(N), M);
```

```ndsharp
NewFigure();
Plot(f, Sr, "#8c8c8c", label: "rectangular");
Plot(f, Sh, Blue, 2, label: "Hann");
Plot(f, Sb, Orange, 2, label: "Blackman");
XLim(50, 160); YLim(-100, 5); XLabel("frequency (Hz)"); YLabel("dB"); Title("One tone, three windows"); Legend();
ShowFigure();
var far = Find(f, v => v > 140);
var sidelobes = new[] { Sr.At(far).Max(), Sh.At(far).Max(), Sb.At(far).Max() };
Console.WriteLine($"sidelobes = {Show(sidelobes)}");
```

![Figure 1](lesson.cs_images/cell-006-1.png)

```text
sidelobes = [-28.6384 -62.2381 -70.5448]
```

### Two close tones

```ndsharp
NewFigure(6.2, 5.2);
var dip = new double[2];
var lengths = new[] { 100, 500 };
var between = Find(f, v => v > 101.5 && v < 104.5);
for (int m = 0; m < 2; m++)
{
    var L = lengths[m];
    var y = Arange(L).Map(n => Sin(2*PI*100*n/fs) + Sin(2*PI*106*n/fs));
    var S = Spec(y, Ones(L), M);
    Subplot(2, 1, m + 1); Plot(f, S, Blue); XLim(80, 130); YLim(-30, 2); YLabel($"{L} samples");
    dip[m] = S.At(between).Min();
}
XLabel("frequency (Hz)");
ShowFigure();
Console.WriteLine($"dip = {Show(dip)}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
dip = [-0.1482 -60.0207]
```

## Check

Windows lower the far leakage by tens of decibels; 100 samples cannot separate tones 6 Hz apart, 500 can.

```ndsharp
Console.WriteLine($"side {sidelobes[0]:F2} {sidelobes[1]:F2} {sidelobes[2]:F2} dip {dip[0]:F2} {dip[1]:F2}");
Check(sidelobes[0] > -35 && sidelobes[1] < -60 && sidelobes[2] < sidelobes[0] - 30, "windows");
Check(dip[0] > -3 && dip[1] < -10, "resolution");
Console.WriteLine("all checks passed");
```

```text
side -28.64 -62.24 -70.54 dip -0.15 -60.02
all checks passed
```

### Answer

Because the record is cut: the transform is that of the tone multiplied by a rectangle. A smoother cut gives a narrower base.

## Limits

- **Amplitude** read from a peak is low if the tone falls between lines; zero-padding or a flat-top window helps.

## Exercises

1. Line spacing of our 200 samples?
2. Record needed to separate 1 Hz with a Hann window?
3. Does zero-padding to 8192 improve resolution?

### Solutions

```ndsharp
Console.WriteLine($"1.  {fs/N} Hz");
Console.WriteLine($"2.  about {2} s");
Console.WriteLine("3.  no: it only draws the same curve more finely");
```

```text
1.  5 Hz
2.  about 2 s
3.  no: it only draws the same curve more finely
```

## Summary

- Resolution comes from duration; windows control leakage.

**Next:** [chapter 14.4](../04-the-spectrogram/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
