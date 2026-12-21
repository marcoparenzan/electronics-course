# 13.10 Sampling

**Question.** A 900 Hz tone sampled 1000 times a second: what do we see?

**You need:** [chapter 11.2](../../11-active-filters/02-butterworth-chebyshev-bessel/lesson.m.md). **You get:** aliasing, the sampling theorem, reconstruction and the anti-alias filter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | sampling frequency | 1000 Hz |
| $f_1, f_2$ | two tones | 100 Hz, 900 Hz |
| filter | Butterworth, order 4 | 200 Hz |

```ndsharp
Schematic("Filter, then sample, then convert",
    "terminal 0,2 @left x(t)",
    "box 0,2 2.5,2 low-pass",
    "switch 2.5,2 4.5,2 T",
    "box 4.5,2 6.5,2 ADC",
    "terminal 7.5,2 @right x_n",
    "wire 6.5,2 7.5,2");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Sampling every $T = 1/f_s$ keeps only $x_n = x(nT)$. A sinusoid of frequency $f$ and one of frequency $f - kf_s$ give **the same samples**. The frequency seen is

$$f_a = \left| f - f_s\,\mathrm{round}(f/f_s) \right| \tag{1}$$

**Sampling theorem**: a signal with nothing above $f_s/2$ can be rebuilt exactly,

$$x(t) = \sum_n x_n\, \mathrm{sinc}\!\left(\frac{t - nT}{T}\right) \tag{2}$$

What lies above $f_s/2$ must be removed **before** sampling: no computation can separate it afterwards.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var fs = 1000.0;
var n = Arange(1000);
var x1 = n.Map(k => Cos(2*PI*100*k/fs));
var x2 = n.Map(k => Cos(2*PI*900*k/fs));
var same = x1.Map(x2, (p, q) => Abs(p - q)).Max();
Console.WriteLine($"same = {same:0.0000e+00}");
var tc = Arange(2001).Map(k => k*1e-5);
var ms = tc.Map(v => 1e3*v);
NewFigure();
Plot(ms, tc.Map(v => Cos(2*PI*900*v)), "#8c8c8c"); Plot(ms, tc.Map(v => Cos(2*PI*100*v)), Blue, 2);
Plot(n[..21].Map(k => 1e3*k/fs), x2[..21], Orange, style: "o"); XLabel("time (ms)"); YLabel("V"); Title("Two signals, the same samples");
ShowFigure();
```

```text
same = 1.0905e-12
```

![Figure 2](lesson.cs_images/cell-006-1.png)

```ndsharp
var X = Abs(Spectrum(x2)).Map(v => v*2/n.Length);
var peak = ArgMax(X[..500]);
var seen = peak*fs/n.Length;
Console.WriteLine($"seen = {seen:G6}");
var predicted = Abs(900 - fs*Math.Round(900/fs));
Console.WriteLine($"predicted = {predicted:G6}");
```

```text
seen = 100
predicted = 100
```

### Rebuilding, and filtering first

```ndsharp
// sinc reconstruction of a 100 Hz tone from its samples
var t = Arange(201).Map(k => 0.4 + k*1e-4);
var y = t.Map(tk => n.Sum(m => { var u = fs*tk - m + 1e-12; return x1[(int)m]*Sin(PI*u)/(PI*u); }));
var rebuildError = y.Map(t, (v, tk) => Abs(v - Cos(2*PI*100*tk))).Max();
Console.WriteLine($"rebuildError = {rebuildError:0.0000e+00}");
var gain = new double[] { 100, 900 }.Map(v => 1/Sqrt(1 + Pow(v/200, 8)));
var attenuation_dB = gain.Map(g => -20*Log10(g));
Console.WriteLine($"attenuation_dB = {Show(attenuation_dB)}");
```

```text
rebuildError = 6.6257e-04
attenuation_dB = [0.0169 52.2570]
```

## Check

The 900 Hz tone appears at the frequency of (1), and the in-band tone is rebuilt by (2).

```ndsharp
Check(same < 1e-9 && seen == predicted, "(1)");
Check(rebuildError < 0.01, "(2)");
Check(attenuation_dB[0] < 0.02 && attenuation_dB[1] > 50, "anti-alias");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A 100 Hz tone, indistinguishable from a real one. The filter in front of the converter is the only remedy.

## Limits

- **A finite record** makes (2) approximate, more so near its ends.
- Sampling much faster than needed makes the analogue filter easier.

## Exercises

1. Alias of 1700 Hz at 1000 Hz sampling?
2. Lowest $f_s$ for audio to 20 kHz?
3. Why does a filmed wheel seem to turn backwards?

### Solutions

```ndsharp
Console.WriteLine($"1.  {Abs(1700 - 1000*(int)Math.Round(1.7))} Hz");
Console.WriteLine("2.  above 40 kHz");
Console.WriteLine("3.  its rotation is above half the frame rate: it aliases to a negative frequency");
```

```text
1.  300 Hz
2.  above 40 kHz
3.  its rotation is above half the frame rate: it aliases to a negative frequency
```

## Summary

- Aliasing is irreversible.
- Filter below $f_s/2$, then sample.

**Next:** [chapter 13.11](../11-discretisation/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
