# 6.5 The JFET

**Question.** Can a voltage control a current while drawing no current at all?

**You need:** [chapter 5.1](../../05-diodes/01-semiconductors-and-the-pn-junction/lesson.m.md) and [chapter 6.2](../02-characteristic-curves/lesson.m.md). **You get:** pinch-off, the square law, self-bias and transconductance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_{DSS}$ | current with $v_{GS}=0$ | 10 mA |
| $V_P$ | pinch-off voltage (n channel: negative) | −3 V |
| $R_D, R_S$ | drain, source resistors | 1.8 kΩ, 470 Ω |

```ndsharp
Schematic("Self-biased JFET",
    "vsource 0,5 0,0 @left V_{DD}",
    "wire 0,5 5,5",
    "njf 5,2.5",
    "resistor 5,5 5,3.5 R_D",
    "resistor 5,1.5 5,0 R_S",
    "resistor 3,2.5 3,0 @left R_G",
    "wire 3,2.5 4,2.5",
    "wire 0,0 5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

A channel of n silicon between source and drain, with a p gate on its side. A negative $v_{GS}$ reverse-biases the junction, the depletion region (chapter 5.1) widens and the channel narrows. At $V_P$ it closes. No gate current flows except leakage.

Above pinch-off ($v_{DS} \ge v_{GS} - V_P$):

$$i_D = I_{DSS}\left(1 - \frac{v_{GS}}{V_P}\right)^2 \tag{1}$$

Below it the channel behaves like a voltage-controlled resistor.

### Self-bias

The gate is at 0 V through $R_G$, the source at $i_D R_S$, so $v_{GS} = -i_D R_S$. Put this in (1): a quadratic in $i_D$. Only the root with $v_{GS} > V_P$ is real.

### Transconductance

$$g_m = \frac{di_D}{dv_{GS}} = \frac{2 I_{DSS}}{-V_P}\left(1 - \frac{v_{GS}}{V_P}\right) = \frac{2}{\lvert V_P\rvert}\sqrt{I_{DSS}\,i_D} \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Idss = 10e-3, Vp = -3, Rs = 470, Rd = 1.8e3;
// i = Idss (1 + i Rs/Vp)^2
var x = Roots(Idss * Pow(Rs / Vp, 2), 2 * Idss * Rs / Vp - 1, Idss);
var drainCurrent = Real(x).Min();
var vgs = -drainCurrent * Rs;
var gm = 2 / Abs(Vp) * Sqrt(Idss * drainCurrent);
Console.WriteLine($"id = {1e3*drainCurrent:F3} mA, vgs = {vgs:F3} V, gm = {1e3*gm:F2} mA/V, drain at {15 - Rd*drainCurrent:F2} V");
```

```text
id = 2.929 mA, vgs = -1.376 V, gm = 3.61 mA/V, drain at 9.73 V
```

```ndsharp
var u = Linspace(-3, 0, 200);
NewFigure();
Plot(u, u.Map(s => 1e3 * Idss * Pow(1 - s / Vp, 2)), Blue, 2);
Plot(new double[] { 0, -3 }, new[] { 0, 1e3 * 3 / Rs }, Orange);
Plot(new[] { vgs }, new[] { 1e3 * drainCurrent }, Black, style: "o"); YLim(0, 10); XLabel("gate-source voltage (V)"); YLabel("drain current (mA)"); Title("Transfer curve and self-bias line");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

## Check

The solver on the whole circuit, and (2) by finite difference.

```ndsharp
var r = CircuitDc("V1 v 0 15", "R1 v d 1.8k", "R2 s 0 470", "R3 g 0 1meg", "J1 d g s njf idss=10m vp=-3");
Check(Abs(r.Parts["J1"].Current - drainCurrent) < 1e-7, "bias");
Check(Abs(r.NodeVoltages["d"] - (15 - Rd * drainCurrent)) < 1e-3, "drain");
var h = 1e-5;
var dg = Idss * (Pow(1 - (vgs + h) / Vp, 2) - Pow(1 - (vgs - h) / Vp, 2)) / (2 * h);
Check(Abs(dg - gm) < 1e-6 * gm, "gm");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes: the gate is a reverse-biased junction, so only picoamperes flow, and its voltage sets the drain current by a square law.

## Limits

- **$I_{DSS}$ and $V_P$ spread widely** between parts, more than $\beta$ matters in a BJT bias.
- **The gate conducts** if driven positive; our model ignores this.
- **Low noise** at high source impedance is its strength; transconductance is smaller than a BJT's at the same current.

## Exercises

1. Current at $v_{GS} = -1.5$ V?
2. $g_m$ at $v_{GS}=0$?
3. $g_m$ of a BJT at the same current as our bias, for comparison.

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e3*Idss*Pow(1 - 1.5/3, 2):F2} mA");
Console.WriteLine($"2.  {1e3*2*Idss/3:F2} mA/V");
Console.WriteLine($"3.  {1e3*drainCurrent/Vt:F0} mA/V against {1e3*gm:F2}");
```

```text
1.  2.50 mA
2.  6.67 mA/V
3.  113 mA/V against 3.61
```

## Summary

- The gate voltage narrows the channel.
- $i_D = I_{DSS}(1 - v_{GS}/V_P)^2$ above pinch-off.
- A source resistor biases it from a grounded gate.

**Next:** [chapter 6.6](../06-the-mosfet/lesson.m.md): the gate behind glass.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on field-effect transistors.
