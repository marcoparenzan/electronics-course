# 15.13 The single-phase inverter

**Question.** How large must the output filter be for 3% distortion?

**You need:** [chapter 15.12](../12-pulse-width-modulation/lesson.m.md) and [chapter 11.1](../../11-active-filters/01-filter-specifications/lesson.m.md). **You get:** bridge, PWM and LC filter: the waveform and its distortion.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{dc}$ | | 400 V |
| output | | 230 V rms, 50 Hz |
| $f_c$ | carrier, unipolar | 10 kHz |
| $R$ | load | 26.5 Ω (2 kW) |
| $L, C$ | filter | to be chosen |

```ndsharp
Schematic("Inverter and LC filter",
    "box 0,2 2.5,2 bridge",
    "inductor 2.5,2 4.5,2 L",
    "capacitor 4.5,2 4.5,0 C",
    "wire 4.5,2 6.5,2",
    "resistor 6.5,2 6.5,0 R",
    "wire 0,0 6.5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The bridge produces the PWM wave of chapter 15.12; the filter

$$H(s) = \frac{1}{1 + sL/R + s^2LC} \tag{1}$$

passes 50 Hz and attenuates the carrier group by about $(f_0/2f_c)^2$, with $f_0 = 1/2\pi\sqrt{LC}$. The **total harmonic distortion** is

$$THD = \frac{\sqrt{\sum_{h\ge2} V_h^2}}{V_1} \tag{2}$$

Since the circuit is linear, each harmonic can be filtered separately: multiply the spectrum by (1).

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Vdc = 400, f1 = 50, fc = 10e3, R = 26.5;
var N = 1 << 17;
var t = Arange(N).Map(k => k/N*0.02);
var m = 230*Sqrt(2)/Vdc;
Console.WriteLine($"m = {m:F4}");
var tri = t.Map(x => 4*Abs((x*fc) % 1 - 0.5) - 1);
var refv = t.Map(x => m*Sin(2*PI*f1*x));
var v = refv.Map(tri, (r, c) => Vdc*((r > c ? 1.0 : 0.0) - (-r > c ? 1.0 : 0.0)));
var X = Spectrum(v);
var h = Concat(Arange(N/2), Arange(-N/2, 0));
var w = h.Map(k => 2*PI*f1*k);
```

```text
m = 0.8132
```

```ndsharp
(double[] Out, double Thd) Filtered(double L, double C)
{
    var Y = X.Map(w, (x, wk) => { var s = Complex.ImaginaryOne*wk; return x/(1 + s*L/R + s*s*L*C); });
    var output = Real(InverseSpectrum(Y));
    var A = Abs(Y[1..1001]);
    var thd = Sqrt(A[1..].Sum(a => a*a))/A[0];
    return (output, thd);
}

double[] L = [0.2e-3, 0.5e-3, 1e-3, 2e-3];
var C = 10e-6;
var thd = L.Map(l => Filtered(l, C).Thd);
var f0 = L.Map(l => 1/(2*PI*Sqrt(l*C)));
for (int k = 0; k < L.Length; k++)
    Console.WriteLine($"L = {1e3*L[k],4:F1} mH   f0 = {f0[k],6:F0} Hz   THD = {100*thd[k]:F4}%");
```

```text
L =  0.2 mH   f0 =   3559 Hz   THD = 1.9789%
L =  0.5 mH   f0 =   2251 Hz   THD = 0.7911%
L =  1.0 mH   f0 =   1592 Hz   THD = 0.4079%
L =  2.0 mH   f0 =   1125 Hz   THD = 0.2263%
```

```ndsharp
var (output, d) = Filtered(1e-3, C);
var ms = t.Map(x => 1e3*x);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(ms, v, "#8c8c8c"); YLabel("bridge (V)"); Title("Before and after a 1 mH, 10 uF filter");
Subplot(2, 1, 2); Plot(ms, output, Blue, 2); YLabel("load (V)"); XLabel("time (ms)");
ShowFigure();
var rms = Rms(output);
Console.WriteLine($"rms_ = {rms:F4}");
var needed = Find(thd, x => x < 0.03)[0];
var chosen_mH = 1e3*L[needed];
Console.WriteLine($"chosen_mH = {chosen_mH:G6}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
rms_ = 230.1615
chosen_mH = 0.2
```

### Distortion against filter size

```ndsharp
var Ls = Logspace(Log10(1e-4), Log10(3e-3), 25);
var th = Ls.Map(l => Filtered(l, C).Thd);
var mH = Ls.Map(l => 1e3*l);
NewFigure();
Loglog(mH, th.Map(x => 100*x), Orange, 2); Loglog(mH, Full(25, 3), "#8c8c8c", style: "--"); XLabel("L (mH)"); YLabel("THD (%)"); Title("C = 10 uF");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-010-1.png)

## Check

The output has the wanted rms value, and distortion falls as the filter grows.

```ndsharp
Check(Abs(rms/230 - 1) < 0.02, "230 V");
Check(Diff(thd).All(x => x < 0), "monotonic");
Check(thd[3] < 0.03, "design");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Read from the table: the smallest value of the list below 3%. Filter size trades against distortion, cost and the voltage dropped at 50 Hz.

## Limits

- **Open loop**: with a nonlinear load the distortion rises; a voltage loop is needed.
- The LC resonance rings at no load.

## Exercises

1. Resonance with 1 mH and 10 µF?
2. Capacitor current at 50 Hz?
3. Why unipolar PWM?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1/(2*PI*Sqrt(1e-3*10e-6)):F0} Hz");
Console.WriteLine($"2.  {230*2*PI*50*10e-6:F2} A rms");
Console.WriteLine("3.  first harmonics at twice the carrier, smaller filter");
```

```text
1.  1592 Hz
2.  0.72 A rms
3.  first harmonics at twice the carrier, smaller filter
```

## Summary

- PWM plus LC: a sine from a DC source.

**Next:** [chapter 15.14](../14-three-phase-systems/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
