# 10.3 Integrator and differentiator

**Question.** Can an op-amp integrate and differentiate, and why does the differentiator misbehave?

**You need:** [chapter 10.1](../01-the-ideal-op-amp/lesson.m.md) and [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md). **You get:** both circuits, their real forms and their frequency responses.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R, C$ | | 10 kΩ, 100 nF |
| $R_p$ | across $C$ | 1 MΩ |
| $R_s$ | in series with the input $C$ | 1 kΩ |
| $GBW$ | op-amp | 1 MHz |

```ndsharp
Schematic("Integrator: the feedback element is a capacitor",
    "vsource 0,2.5 0,0 @left v_{in}",
    "resistor 0,2.5 1.8,2.5 R",
    "wire 1.8,2.5 2.5,2.5",
    "wire 1.8,2.5 1.8,4",
    "capacitor 1.8,4 5.5,4 C",
    "wire 5.5,4 5.5,2",
    "opamp 4,2",
    "wire 2.5,1.5 2.5,0",
    "wire 5.5,2 6.5,2",
    "wire 0,0 6.5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

With impedances, the inverting amplifier is $-Z_2/Z_1$:

$$H_{int} = -\frac{1}{sRC}, \qquad H_{diff} = -sRC \tag{1}$$

**Real integrator.** Any offset is integrated forever, so a large $R_p$ across $C$ limits the DC gain: $-\dfrac{R_p/R}{1+sR_pC}$; it integrates above $1/(2\pi R_pC)$.

**Real differentiator.** Its gain rises with frequency, amplifying noise; worse, with the op-amp's own pole the loop has nearly 180° of phase and the circuit rings. A small $R_s$ in series with $C$ stops the rise: $-\dfrac{sRC}{1 + sR_sC}$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double R = 1e4, C = 1e-7, A0 = 1e5, GBW = 1e6;

// one-pole op-amp: controlled current into R || C, then an ideal buffer
string[] Op(string plus, string minus) => new[] { $"G1 0 z {plus} {minus} 0.1", "R9 z 0 1meg", $"C9 z 0 {1/(2*PI*1e6*GBW/A0):G9}", "E9 o 0 z 0 1" };

var f = Logspace(0, 6, 600);
var i1 = CircuitAc(new[] { "V1 i 0 ac(1,0)", "R1 i m 10k", "C1 m o 100n", "R2 m o 1meg" }.Concat(Op("0", "m")).ToArray(), f);
var d1 = CircuitAc(new[] { "V1 i 0 ac(1,0)", "C1 i m 100n", "R2 m o 10k" }.Concat(Op("0", "m")).ToArray(), f);
var d2 = CircuitAc(new[] { "V1 i 0 ac(1,0)", "R1 i x 1k", "C1 x m 100n", "R2 m o 10k" }.Concat(Op("0", "m")).ToArray(), f);

double[] G(AcSolution a) => Db(a.NodeVoltages["o"]);
```

```ndsharp
NewFigure();
Semilogx(f, G(i1), Blue, 2, label: "integrator");
Semilogx(f, G(d1), Orange, 2, label: "differentiator");
Semilogx(f, G(d2), "#8c8c8c", 2, label: "with series R");
Legend("lower left"); XLabel("frequency (Hz)"); YLabel("gain (dB)"); Title("Ideal slopes, real limits");
ShowFigure();
var j = ArgMax(G(d1));
var pk = G(d1)[j];
Console.WriteLine($"plain differentiator: peak {pk:F0} dB at {f[j]/1e3:F1} kHz;  with series resistor: peak {G(d2).Max():F1} dB");
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```text
plain differentiator: peak 71 dB at 12.5 kHz;  with series resistor: peak 20.0 dB
```

### A square wave into the integrator

```ndsharp
var t = CircuitTran(new[] { "V1 i 0 pulse(-1,1,0,0.5m,1m)", "R1 i m 10k", "C1 m o 100n", "R2 m o 1meg" }.Concat(Op("0", "m")).ToArray(), 1e-6, 5e-3);
var o = t.NodeVoltages["o"];
NewFigure();
Plot(t.Time.Map(x => 1e3*x), o, Blue, 2);
XLabel("time (ms)"); YLabel("output (V)"); Title("A square in, a triangle out");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-009-1.png)

## Check

The integrator follows (1) in its band; the slope of the triangle equals $-v_{in}/RC$.

```ndsharp
var k = Find(f, x => x >= 1000)[0];
Check(Abs(Pow(10, G(i1)[k]/20)*2*PI*f[k]*R*C - 1) < 0.02, "integrator");
var a = Find(t.Time, x => x >= 4.1e-3)[0];
var b = Find(t.Time, x => x >= 4.4e-3)[0];
var slope = (o[b] - o[a]) / (t.Time[b] - t.Time[a]);
Console.WriteLine($"slope = {slope:0.0000e+00}");
Check(Abs(Abs(slope)*R*C - 1) < 0.05, "slope");
Check(G(d2).Max() < pk - 10, "taming");
Console.WriteLine("all checks passed");
```

```text
slope = -9.9742e+02
all checks passed
```

### Answer

Yes, within a band. The differentiator peaks sharply where its rising gain meets the op-amp's falling gain; one small resistor removes the peak.

## Limits

- **The integrator needs a DC path** or a reset switch.
- **Above GBW** neither circuit does its job.

## Exercises

1. Gain of our integrator at 1 kHz?
2. Lowest useful frequency with $R_p = 1$ MΩ?
3. Corner of the tamed differentiator?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1/(2*PI*1e3*R*C):F3}");
Console.WriteLine($"2.  well above {1/(2*PI*1e6*C):F1} Hz");
Console.WriteLine($"3.  {1/(2*PI*1e3*C):F0} Hz");
```

```text
1.  0.159
2.  well above 1.6 Hz
3.  1592 Hz
```

## Summary

- $-1/sRC$ and $-sRC$.
- $R_p$ for the integrator, $R_s$ for the differentiator.

**Next:** [chapter 10.4](../04-inside-the-op-amp/lesson.m.md) opens the box.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
