# 14.9 The room

**Question.** Can we measure what a room does to a sound, and undo it?

**You need:** [chapter 14.2](../02-from-fourier-to-the-fft/lesson.m.md) and [chapter 14.8](../08-the-equaliser/lesson.m.md). **You get:** impulse response from a sweep, reverberation time, convolution and the limits of correction.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 8000 Hz |
| $RT_{60}$ | reverberation time of the model room | 0.4 s |
| sweep | exponential, 50 to 3800 Hz | 1 s |

## Equations

A linear room is described by its **impulse response** $h$: the output is $y = x * h$, and in frequency $Y = XH$. Playing a sweep $x$ that covers the band and recording $y$,

$$h = \mathcal F^{-1}\!\left\{\frac{Y X^*}{|X|^2 + \epsilon}\right\} \tag{1}$$

The **reverberation time** $RT_{60}$ is the time for the level to fall 60 dB; a decaying tail $e^{-t/\tau}$ in pressure has $RT_{60} = 3\ln(10)\,\tau$. It is read on Schroeder's backward integral $E(t) = \int_t^\infty h^2$.

The model room here is invented: a direct sound, two echoes and a random tail.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var fs = 8000;
var RT = 0.4;
var tau = RT/(3*Log(10));
Seed(3);
var t = Arange(fs/2).Map(k => k/fs);
var h = Randn(t.Length).Map(t, (r, v) => 0.08*r*Exp(-v/tau));
for (int m = 0; m < 40; m++) h[m] = 0;
h[0] = 1;
h[96] = h[96] + 0.6;
h[240] = h[240] - 0.4;
var T = 1;
var ts = Arange(T*fs).Map(k => k/fs);
double f1 = 50, f2 = 3800;
var k12 = Log(f2/f1);
var x = ts.Map(v => Sin(2*PI*f1*T/k12*(Exp(v*k12/T) - 1)));
var y = Convolve(x, h);
```

```ndsharp
var N = 1 << 14;
var X = Spectrum(Concat(x, Zeros(N - x.Length)));
var Y = Spectrum(Concat(y, Zeros(N - y.Length)));
var he = Real(InverseSpectrum(Y.Map(X, (p, q) => p*Complex.Conjugate(q)/(q.Magnitude*q.Magnitude + 1e-3))));
he = he[..h.Length];
var ms = t.Map(v => 1e3*v);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(ms, h, "#8c8c8c"); YLabel("true"); Title("Impulse response, true and measured");
Subplot(2, 1, 2); Plot(ms, he, Blue); YLabel("from the sweep"); XLabel("time (ms)");
ShowFigure();
var match = h.Map(he, (p, q) => p*q).Sum()/Sqrt(h.Sum(v => v*v)*he.Sum(v => v*v));
Console.WriteLine($"match = {match:F4}");
```

![Figure 1](lesson.cs_images/cell-006-1.png)

```text
match = 1.0000
```

### Reverberation time

```ndsharp
var tail = h[399..];
var E = CumSum(tail.Reverse().Select(v => v*v).ToArray()).Reverse().ToArray();
var L = E.Map(v => 10*Log10(v/E[0]));
var tl = Arange(L.Length).Map(k => k/fs);
var i5 = Find(L, v => v < -5)[0];
var i25 = Find(L, v => v < -25)[0];
var RT60 = 60*(tl[i25] - tl[i5])/(L[i5] - L[i25]);
Console.WriteLine($"RT60 = {RT60:F4}");
NewFigure();
Plot(tl, L, Blue, 2); XLabel("time (s)"); YLabel("dB"); Title("Energy decay"); YLim(-50, 0);
ShowFigure();
```

```text
RT60 = 0.3980
```

![Figure 2](lesson.cs_images/cell-008-1.png)

### Listen

Three short notes, dry and then in the room.

```ndsharp
var n = Arange(fs/8).Map(k => k/fs);
var gap = Zeros(fs/4);
double[] Note(double freq) => n.Map(v => Sin(2*PI*freq*v)*Exp(-v/0.02));
var dry = Concat(Note(440), gap, Note(554), gap, Note(659), gap);
var wet = Convolve(dry, h);
Sound(dry, fs);
Sound(wet, fs);
```

[Listen (WAV)](lesson.cs_images/cell-010-1.wav)

[Listen (WAV)](lesson.cs_images/cell-010-2.wav)

### Trying to undo it

```ndsharp
var H = Abs(Spectrum(Concat(h, Zeros(N - h.Length))));
var range_dB = 20*Log10(H.Max()/H.Min());
Console.WriteLine($"range_dB = {range_dB:F4}");
```

```text
range_dB = 44.0703
```

## Check

The sweep recovers the response; the reverberation time is the one built into the model.

```ndsharp
Check(match > 0.95, "(1)");
Check(Abs(RT60/RT - 1) < 0.2, "RT60");
Check(range_dB > 20, "deep holes");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Measure: yes, within the band of the sweep. Undo: only in part. The response has deep notches, and inverting them would need enormous gain that is right at one spot in the room only.

## Limits

- **Correction is local**: moving the head changes the response.
- Equalise broad features below a few hundred hertz; treat the rest with absorbers.

## Exercises

1. $\tau$ for $RT_{60} = 0.4$ s?
2. Delay of an echo from a wall 2 m farther?
3. Why a sweep and not a click?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e3*tau:F1} ms");
Console.WriteLine($"2.  {1e3*2/343:F1} ms");
Console.WriteLine("3.  the sweep puts much more energy into the room: better signal to noise");
```

```text
1.  57.9 ms
2.  5.8 ms
3.  the sweep puts much more energy into the room: better signal to noise
```

## Summary

- $y = x * h$; measure $h$, understand before correcting.

**Next:** part 15, power electronics.

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
