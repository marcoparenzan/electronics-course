# 11.3 Sallen-Key

**Question.** Which resistors and capacitors build the fourth-order Butterworth of chapter 11.1?

**You need:** [chapter 11.1](../01-filter-specifications/lesson.m.md) and [chapter 10.1](../../10-operational-amplifiers/01-the-ideal-op-amp/lesson.m.md). **You get:** the unity-gain Sallen-Key section, its design equations and the effect of standard values.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | both resistors | 10 kΩ |
| $C_1$ | feedback capacitor | from $Q$ |
| $C_2$ | capacitor to ground | from $Q$ |

```ndsharp
Schematic("Sallen-Key low-pass, unity gain",
    "vsource 0,2.5 0,0 @left v_{in}",
    "resistor 0,2.5 1.8,2.5 R_1",
    "resistor 1.8,2.5 3.6,2.5 R_2",
    "wire 3.6,2.5 4,2.5",
    "capacitor 3.8,2.5 3.8,0 C_2",
    "opamp 5.5,3",
    "wire 4,3.5 4,4.1",
    "wire 4,4.1 7,4.1",
    "wire 7,4.1 7,3",
    "wire 1.8,2.5 1.8,5",
    "capacitor 1.8,5 7.6,5 C_1",
    "wire 7.6,5 7.6,3",
    "wire 7,3 8.5,3",
    "wire 0,0 8.5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Writing Kirchhoff's current law at the two internal nodes, with $v_- = v_+ = v_o$:

$$H(s) = \frac{1}{1 + sC_2(R_1+R_2) + s^2 R_1R_2C_1C_2} \tag{1}$$

With $R_1 = R_2 = R$, comparison with the standard second-order form gives

$$\omega_0 = \frac{1}{R\sqrt{C_1C_2}}, \qquad Q = \frac12\sqrt{\frac{C_1}{C_2}} \tag{2}$$

and therefore the design equations

$$C_1 = \frac{2Q}{\omega_0 R}, \qquad C_2 = \frac{1}{2Q\,\omega_0 R} \tag{3}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double wp = 2*PI*1e3, ws = 2*PI*5e3, Ap = 1, As = 40;
var e2 = Pow(10, Ap/10) - 1;
var n = 4;
var wc = wp * Pow(e2, -1.0/(2*n));
var all = Arange(1, n + 1).Map(k => wc * Complex.Exp(Complex.ImaginaryOne*PI*(2*k + n - 1)/(2*n)));
Complex[] p = { all[1], all[0] };   // low Q first
var R = 1e4;
var Q = p.Map(z => z.Magnitude / (-2*z.Real));
var C1 = Q.Map(q => 2*q/(wc*R));
var C2 = Q.Map(q => 1/(2*q*wc*R));
Console.WriteLine($"corner {wc/(2*PI):F0} Hz");
for (int k = 0; k < 2; k++)
    Console.WriteLine($"section {k + 1}: Q = {Q[k]:F3}, C1 = {1e9*C1[k]:F2} nF, C2 = {1e9*C2[k]:F2} nF");
```

```text
corner 1184 Hz
section 1: Q = 0.541, C1 = 14.55 nF, C2 = 12.42 nF
section 2: Q = 1.307, C1 = 35.13 nF, C2 = 5.14 nF
```

```ndsharp
// two sections in cascade, op-amps as followers of very large gain
string[] Filt(double[] c1, double[] c2) => new[] { "V1 i 0 ac(1,0)", "R1 i a 10k", "R2 a b 10k", $"C1 a m {c1[0]:G9}", $"C2 b 0 {c2[0]:G9}", "E1 m 0 b m 1e6",
                                                   "R3 m c 10k", "R4 c d 10k", $"C3 c o {c1[1]:G9}", $"C4 d 0 {c2[1]:G9}", "E2 o 0 d o 1e6" };

var f = Logspace(2, 4.3, 400);
var x = CircuitAc(Filt(C1, C2), f);
double[] s1 = { 15e-9, 36e-9 }, s2 = { 12e-9, 5.1e-9 };
var y = CircuitAc(Filt(s1, s2), f);
var Hx = x.NodeVoltages["o"];
var Hy = y.NodeVoltages["o"];
```

```ndsharp
var difference = Db(Hy.Map(Hx, (a, b) => a/b));
NewFigure(6.2, 5.6);
Subplot(2, 1, 1); Semilogx(f, Db(Hx), Blue, 2, label: "exact");
Semilogx(f, Db(Hy), Orange, style: "--", label: "standard"); YLabel("gain (dB)"); Title("Exact and standard capacitor values"); Legend("lower left");
Subplot(2, 1, 2); Semilogx(f, difference, Orange, 2); YLabel("difference (dB)"); XLabel("frequency (Hz)");
ShowFigure();
var worst = Abs(difference.At(Find(f, v => v <= 1000))).Max();
Console.WriteLine($"worst = {worst:F4}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
worst = 0.4042
```

## Check

The simulated circuit has the Butterworth magnitude of equation (1) of chapter 11.1.

```ndsharp
Check(Hx.Map(f, (h, v) => Abs(h.Magnitude - 1/Sqrt(1 + Pow(2*PI*v/wc, 2*n)))).Max() < 1e-4, "Butterworth");
Check(worst < 0.6, "standard values");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Two sections with equal 10 kΩ resistors: 14.5 nF and 12.4 nF, then 35.1 nF and 5.14 nF. Rounding to the nearest standard values (15, 12, 36 and 5.1 nF) moves the passband by a fraction of a dB.

## Limits

- **Put the low-Q section first**, so that the high-Q one does not clip.
- A real op-amp's output resistance lets signal leak through $C_1$ at high frequency (chapter 11.5).

## Exercises

1. Capacitor ratio needed for $Q = 5$?
2. Same filter at 10 kHz: what changes?
3. Same filter with 100 kΩ resistors?

### Solutions

```ndsharp
Console.WriteLine($"1.  C1/C2 = {4*5*5}");
Console.WriteLine($"2.  the capacitors, divided by {1e4/(wc/(2*PI)):F1}");
Console.WriteLine("3.  capacitors ten times smaller, but ten times more resistor noise voltage power");
```

```text
1.  C1/C2 = 100
2.  the capacitors, divided by 8.4
3.  capacitors ten times smaller, but ten times more resistor noise voltage power
```

## Summary

- $C_1/C_2 = 4Q^2$, $\omega_0 = 1/R\sqrt{C_1C_2}$.

**Next:** [chapter 11.4](../04-multiple-feedback-and-state-variable/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
