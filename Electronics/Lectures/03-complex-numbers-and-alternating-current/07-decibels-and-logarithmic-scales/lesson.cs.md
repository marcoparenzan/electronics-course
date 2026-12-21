# 3.7 Decibels and logarithmic scales

**Question.** A signal goes through a cable that loses 6 dB, an amplifier of 20 dB, and another cable of 3 dB. What happens to its voltage?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) (transfer of a divider) and logarithms. **You get:** the decibel, decades, and how to read a frequency response on log scales.

## The idea

| Symbol | Meaning |
|---|---|
| $G_{dB}$ | gain in decibels |
| decade | a factor of 10 in frequency |
| octave | a factor of 2 in frequency |

```ndsharp
Schematic("A chain of stages",
    "acsource 0,3 0,0 @left V_{in}",
    "box 0,3 2.5,3 cable",
    "box 2.5,3 5,3 amp",
    "box 5,3 7.5,3 cable",
    "resistor 7.5,3 7.5,0 R_L",
    "wire 7.5,0 0,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### The definition

A decibel compares **powers**:

$$G_{dB} = 10\log_{10}\frac{P_2}{P_1} \tag{1}$$

On the same resistance $P = V^2/R$, so for voltages

$$G_{dB} = 20\log_{10}\frac{V_2}{V_1} \tag{2}$$

The point of a logarithm: **gains in a chain add**, since $\log(ab) = \log a + \log b$.

### Values worth remembering

$$\times 2 \text{ voltage} \approx 6\,\text{dB}, \quad \times 10 \approx 20\,\text{dB}, \quad \times\tfrac{1}{\sqrt2} \approx -3\,\text{dB (half power)}$$

### Decades

A response like $1/\sqrt{1 + (\omega RC)^2}$ behaves, far above $1/RC$, like $1/(\omega RC)$: each decade divides by 10, that is **−20 dB per decade**, the same as −6 dB per octave. On a logarithmic frequency axis and a dB scale, a power law is a straight line.

## Compute

```ndsharp
int[] gains = { -6, 20, -3 };               // dB
var total = gains.Sum();
Console.WriteLine($"total = {total} dB");
Console.WriteLine($"voltage ratio {Pow(10, total/20.0):F3}, power ratio {Pow(10, total/10.0):F1}");
```

```text
total = 11 dB
voltage ratio 3.548, power ratio 12.6
```

```ndsharp
foreach (var ratio in new[] { 1, 1.4142, 2, 3.1623, 10, 100 })
    Console.WriteLine($"voltage x {ratio,-7:G6} = {20*Log10(ratio),6:F2} dB");
```

```text
voltage x 1       =   0.00 dB
voltage x 1.4142  =   3.01 dB
voltage x 2       =   6.02 dB
voltage x 3.1623  =  10.00 dB
voltage x 10      =  20.00 dB
voltage x 100     =  40.00 dB
```

### A low-pass on two kinds of axes

```ndsharp
var j = Complex.ImaginaryOne;
double R = 1e3, C = 159.15e-9;              // corner near 1 kHz
var f = Logspace(1, 5, 401);
var H = f.Map(x => 1 / (1 + j * 2 * PI * x * R * C));

NewFigure(6.2, 6.2);
Subplot(2, 1, 1);
var low = Find(f, x => x <= 5000);
Plot(f.At(low), Abs(H).At(low), Blue, 2);
YLabel("|H|"); XLabel("frequency (Hz), linear"); Title("The same filter, two ways of drawing");
Subplot(2, 1, 2);
Semilogx(f, Db(H), Blue, 2, label: "exact");
var fc = 1 / (2 * PI * R * C);
Semilogx(new[] { 10, fc, 1e5 }, new[] { 0, 0, -20 * Log10(1e5 / fc) }, Orange, label: "two straight lines");
Semilogx(new[] { fc }, new[] { -3.01 }, Black, style: "o", markerSize: 6, label: "the corner");
Legend("lower left");
YLabel("gain (dB)"); XLabel("frequency (Hz), logarithmic"); YLim(-45, 5);
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

Two straight lines describe it, wrong by at most 3 dB at the corner. This is the idea of the Bode plot (chapter 4.6).

## Check

**First:** a chain: the product of the ratios equals the sum in dB. **Second:** the slope of the exact curve at high frequency. **Third:** the error at the corner.

```ndsharp
var r = new[] { Pow(10, -6 / 20.0), Pow(10, 20 / 20.0), Pow(10, -3 / 20.0) };
Check(Abs(20 * Log10(r[0] * r[1] * r[2]) - total) < 1e-12, "chain");

double GainDb(double x) => Db(1 / (1 + j * 2 * PI * x * R * C));

var slope = GainDb(100e3) - GainDb(10e3);
Console.WriteLine($"slope = {slope:F4} dB per decade");
Check(Abs(slope + 20) < 0.05, "slope");
Check(Abs(GainDb(fc) + 3.0103) < 1e-4, "corner");
Console.WriteLine("all checks passed");
```

```text
slope = -19.9572 dB per decade
all checks passed
```

### Answer

+11 dB: the voltage is multiplied by 3.55, the power by 12.6.

## Limits

- **Decibels are ratios.** To name an absolute level add a reference: dBm is relative to 1 mW, dBV to 1 V, dB SPL to the quietest sound we hear.
- **Formula (2) assumes equal impedances.** With different ones, voltage dB and power dB are not the same.
- **Zero has no logarithm**: a perfect null is $-\infty$ dB.

## Exercises

1. An amplifier gives 40 dB of voltage gain. Out of 10 mV?
2. 2 W in dBm?
3. How many dB from 100 Hz to 1600 Hz on a −20 dB/decade line?

### Solutions

```ndsharp
Console.WriteLine($"1.  {10e-3*Pow(10, 40/20.0):G6} V");
Console.WriteLine($"2.  {10*Log10(2/1e-3):F2} dBm");
Console.WriteLine($"3.  {-20*Log10(1600/100.0):F2} dB");
```

```text
1.  1 V
2.  33.01 dBm
3.  -24.08 dB
```

## Summary

- dB $= 10\log$ of power ratio, $20\log$ of voltage ratio.
- Gains in series add.
- On log axes a power law is a straight line; a first-order low-pass falls 20 dB per decade.

**Next:** [chapter 3.8](../08-real-components-over-frequency/lesson.m.md) shows that real parts are not the ideal ones.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject.
