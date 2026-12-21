# 3.5 Power in AC

**Question.** A small motor draws 4 A from 230 V but converts only 600 W. Where does the rest of the current go, and what capacitor removes it?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) (impedance) and [chapter 3.2](../02-eulers-formula-and-phasors/lesson.m.md). **You get:** effective values, real and reactive power, power factor correction.

## The circuit

The motor is modelled as a resistance and an inductance in series.

| Symbol | Meaning | Unit |
|---|---|---|
| $V_{rms}, I_{rms}$ | effective values | V, A |
| $P$ | real power, the work done | W |
| $Q$ | reactive power, the energy that goes back and forth | var |
| $S = V_{rms} I_{rms}$ | apparent power | VA |
| $\cos\varphi = P/S$ | power factor | |

```ndsharp
Schematic("A motor and its correction capacitor",
    "acsource 0,3 0,0 @left V",
    "current 0,3 3,3 I",
    "resistor 3,3 3,1.5 @left R",
    "inductor 3,1.5 3,0 @left L",
    "capacitor 5,3 5,0 C",
    "wire 3,3 5,3",
    "wire 5,0 0,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Effective value

The average power in a resistor with $v = V\cos\omega t$ is $\frac{V^2}{R}\,\overline{\cos^2} = \frac{V^2}{2R}$. Define $V_{rms}$ as the DC voltage that gives the same heat:

$$V_{rms} = \sqrt{\overline{v^2}} = \frac{V}{\sqrt 2} \tag{1}$$

230 V of the mains is this value; the peak is 325 V.

### Real and reactive power

With voltage $\cos\omega t$ and current $\cos(\omega t - \varphi)$, the product is

$$p(t) = V_{rms}I_{rms}\,\big[\cos\varphi\,(1 + \cos 2\omega t) + \sin\varphi\,\sin 2\omega t\big] \tag{2}$$

The first term has average $P = S\cos\varphi$: energy that goes one way. The second averages to zero: energy that goes back and forth, amplitude $Q = S\sin\varphi$. So

$$S^2 = P^2 + Q^2 \tag{3}$$

With phasors of effective values, the **complex power** is $\tilde S = \tilde V \tilde I^* = P + jQ$.

### Correction

A capacitor in parallel takes a current that leads by 90 degrees, opposite to the motor's lagging part. Its reactive power is $Q_C = V_{rms}^2\,\omega C$. To cancel a part $Q_0 - Q_1$ of it:

$$C = \frac{Q_0 - Q_1}{\omega V_{rms}^2} \tag{4}$$

## Compute

$S = 230 \times 4 = 920$ VA, $P = 600$ W.

```ndsharp
var j = Complex.ImaginaryOne;
double V = 230, I = 4, P = 600, f = 50;
var w = 2 * PI * f;
var S = V * I;
var Q = Sqrt(S*S - P*P);                        // (3)
var pf = P / S;
var C = Q / (w * V*V);                          // (4), farad
Console.WriteLine($"S = {S:G6} VA, Q = {Q:G5} var, pf = {pf:G5}, C = {C:G5} F");
```

```text
S = 920 VA, Q = 697.42 var, pf = 0.65217, C = 4.1965E-05 F
```

```ndsharp
var Z = V / I * Complex.Exp(j * Acos(pf));      // the motor's impedance
double R = Z.Real, L = Z.Imaginary / w;
var Im = V / Z;                                 // effective-value phasors
var Ic = V * j * w * C;
var It = Im + Ic;
Console.WriteLine($"motor {Im.Magnitude:F2} A, capacitor {Ic.Magnitude:F2} A, line {It.Magnitude:F2} A, " +
                  $"power factor {(V*Complex.Conjugate(It)).Real/(V*It.Magnitude):F3}");
```

```text
motor 4.00 A, capacitor 3.03 A, line 2.61 A, power factor 1.000
```

```ndsharp
NewFigure();
var phasors = new[] { Im, Ic, It };
string[] colors = { Blue, Orange, Black };
string[] labels = { "motor current", "capacitor current", "line current" };
for (int k = 0; k < 3; k++)
    Plot(new[] { 0, phasors[k].Real }, new[] { 0, phasors[k].Imaginary }, colors[k], 2, "o-", labels[k]);
Plot(new[] { Im.Real, It.Real }, new[] { Im.Imaginary, It.Imaginary }, Black, style: ":");
Legend("upper right");
AxisEqual(); XLim(-1, 6); YLim(-4, 4);
XLabel("in phase with the voltage (A)"); YLabel("at 90 degrees (A)");
Title("Phasors of current");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

## Check

**First:** (1) by integrating a sine over a period. **Second:** the power (2) averaged numerically must be $P$. **Third:** the circuit at 50 Hz through the library.

```ndsharp
var t = Linspace(0, 1 / f, 20001);
var v = t.Map(x => Sqrt(2) * V * Cos(w * x));
Check(Abs(Sqrt(Trapz(v.Map(a => a * a), t) * f) - V) < 1e-6, "rms");
var i = t.Map(x => Sqrt(2) * Im.Magnitude * Cos(w * x + Im.Phase));
Check(Abs(Trapz(v.Map(i, (a, b) => a * b), t) * f - P) < 1e-6, "real power");

var res = CircuitAc(new[] { $"V1 a 0 {Sqrt(2)*V:G12}", $"R1 a b {R:G12}", $"L1 b 0 {L:G12}", $"C1 a 0 {C:G12}" }, f);
var line = -res.Currents["V1"][0] / Sqrt(2);
Check((line - It).Magnitude < 1e-9, "library");
Check(Abs(It.Magnitude - P / V) < 1e-9, "the line carries only the real part");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The other part is reactive current, 697 var, moving back and forth between motor and supply. A capacitor of 42 µF takes it over, and the line current falls from 4 A to 2.6 A: less heat in the wires, same work.

## Limits

- **Full correction is risky**: with a capacitor in parallel and no load, voltages can rise, and utilities ask for a factor near 0.95, not 1.
- **A motor's $R$ and $L$ change with load**: the fixed capacitor is right at one load.
- **Distorted currents** of electronic supplies are not fixed by a capacitor (chapter 16.9).
- **Motor capacitors must be rated for AC mains.**

## Exercises

1. A heater of 2000 W at 230 V has which effective current and power factor?
2. $P = 3$ kW and $\cos\varphi = 0.6$. Find $S$ and $Q$.
3. Which capacitor brings that load from 0.6 to 0.95?

### Solutions

```ndsharp
Console.WriteLine($"1.  {2000.0/230:F2} A, 1");
var S2 = 3000 / 0.6;
var Q2 = Sqrt(S2*S2 - 3000.0*3000);
Console.WriteLine($"2.  S = {S2:F0} VA, Q = {Q2:F0} var");
var Qn = 3000 * Tan(Acos(0.95));
Console.WriteLine($"3.  {1e6*(Q2 - Qn)/(2*PI*50*230*230):F0} uF");
```

```text
1.  8.70 A, 1
2.  S = 5000 VA, Q = 4000 var
3.  181 uF
```

## Summary

- $V_{rms} = V/\sqrt2$ for a sine.
- $P = V_{rms} I_{rms}\cos\varphi$, $Q = V_{rms} I_{rms}\sin\varphi$, $\tilde S = \tilde V\tilde I^*$.
- A parallel capacitor removes lagging reactive current.

**Next:** [chapter 3.6](../06-resonance-and-q/lesson.m.md) lets the coil and capacitor cancel each other exactly.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The motor values are made up for this lesson.
