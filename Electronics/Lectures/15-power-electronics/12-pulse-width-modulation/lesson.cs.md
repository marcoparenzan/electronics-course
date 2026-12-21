# 15.12 Pulse width modulation

**Question.** How can two voltage levels make a sine wave?

**You need:** [chapter 14.2](../../14-sound-spectrum-equalisation/02-from-fourier-to-the-fft/lesson.m.md) and [chapter 15.11](../11-half-bridge-and-h-bridge/lesson.m.md). **You get:** sinusoidal PWM and its spectrum.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{dc}$ | | 400 V |
| $f_1$ | wanted frequency | 50 Hz |
| $f_c$ | carrier | 2 kHz, then 5 kHz |
| $m$ | modulation index | 0.8 |

## Equations

Compare a slow sine $m\sin 2\pi f_1t$ with a fast triangle between $-1$ and $1$. When the sine is above, the output is $+V_{dc}$, otherwise $-V_{dc}$ (**bipolar** PWM). The local average follows the sine, so the fundamental has amplitude

$$\hat v_1 = m V_{dc}, \qquad m \le 1 \tag{1}$$

The rest of the spectrum sits around the carrier and its multiples, far from $f_1$: easy to filter.

In **unipolar** PWM the two legs compare with $+$ and $-$ the sine; the output takes the values $+V_{dc}, 0, -V_{dc}$ and the first group of harmonics moves to $2f_c$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Vdc = 400, f1 = 50, m = 0.8;
var N = 1 << 16;
var t = Arange(N).Map(k => k/N*0.02);

double[] Tri(double fc) => t.Map(v => 4*Abs((v*fc) % 1 - 0.5) - 1);

var refv = t.Map(v => m*Sin(2*PI*f1*v));

double[] Bip(double fc) => refv.Map(Tri(fc), (r, c) => Vdc*(2*(r > c ? 1.0 : 0.0) - 1));

double[] Uni(double fc) => refv.Map(Tri(fc), (r, c) => Vdc*((r > c ? 1.0 : 0.0) - (-r > c ? 1.0 : 0.0)));

double[] Spec(double[] x) => Abs(Spectrum(x)).Map(a => a*2/x.Length);
```

```ndsharp
var v = Bip(2000);
var ms = t.Map(x => 1e3*x);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(ms, Tri(2000), "#8c8c8c"); Plot(ms, refv, Blue, 2); YLabel("reference"); Title("Carrier, reference and output");
Subplot(2, 1, 2); Plot(ms, v, Orange); YLabel("V"); XLabel("time (ms)");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

### Spectra

```ndsharp
var h = Arange(251);                                   // harmonic numbers of 50 Hz
var hz = h.Map(k => k*f1);
double[] Sb = Spec(Bip(2000)), Su = Spec(Uni(2000));
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Stem(hz, Sb[..251]); YLabel("bipolar (V)"); Title("Amplitude of each harmonic");
Subplot(2, 1, 2); Stem(hz, Su[..251]); YLabel("unipolar (V)"); XLabel("frequency (Hz)");
ShowFigure();
var fundamental = new[] { Sb[1], Su[1] };
Console.WriteLine($"fundamental = {Show(fundamental)}");
var low = new[] { Sb[2..20].Max(), Su[2..20].Max() };
Console.WriteLine($"low = {Show(low)}");
var kb = ArgMax(Sb[19..60]) + 1;
var ku = ArgMax(Su[19..120]) + 1;
var firstGroup = new[] { (kb + 18)*(int)f1, (ku + 18)*(int)f1 };
Console.WriteLine($"firstGroup = {Show(firstGroup)}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
fundamental = [320.0245 320.0245]
low = [0.1208 0.0794]
firstGroup = [2000 4050]
```

## Check

The fundamental is $mV_{dc}$, the low harmonics are almost absent, and unipolar PWM moves the first group to twice the carrier.

```ndsharp
Check(Max(Abs(fundamental[0] - m*Vdc), Abs(fundamental[1] - m*Vdc)) < 2, "(1)");
Check(low.Max() < 0.02*Vdc, "clean at low frequency");
Check(firstGroup[0] == 2000 && Abs(firstGroup[1] - 4000) <= 150, "first group");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The sine is in the average. Switching puts the error at high frequency, where a small filter removes it.

## Limits

- **Overmodulation** ($m > 1$) raises the fundamental but brings back low harmonics.
- Dead time (chapter 15.11) adds distortion not shown here.

## Exercises

1. Peak fundamental with $m = 0.5$?
2. Largest rms of the fundamental from 400 V dc?
3. Why choose $f_c$ a multiple of $f_1$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {0.5*Vdc:G6} V");
Console.WriteLine($"2.  {Vdc/Sqrt(2):F0} V");
Console.WriteLine("3.  otherwise subharmonics appear");
```

```text
1.  200 V
2.  283 V
3.  otherwise subharmonics appear
```

## Summary

- PWM: the information is in the pulse widths.

**Next:** [chapter 15.13](../13-the-single-phase-inverter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
