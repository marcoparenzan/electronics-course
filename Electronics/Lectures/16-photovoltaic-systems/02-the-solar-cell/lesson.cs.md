# 16.2 The solar cell

**Question.** Why has a solar cell a best voltage?

**You need:** [chapter 5.2](../../05-diodes/02-the-diode-equation-and-the-load-line/lesson.m.md). **You get:** the single-diode equation, the I-V and P-V curves.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_{sc}$ | short-circuit current | 9.5 A |
| $V_{oc}$ | open-circuit voltage | 0.645 V |
| $n$ | ideality | 1.2 |
| $R_s, R_{sh}$ | series, shunt resistance | 4 mΩ, 5 Ω |

```ndsharp
Schematic("Equivalent circuit of a cell",
    "isource 0,0 0,2 I_{ph}",
    "wire 0,2 2,2",
    "diode 2,2 2,0 D",
    "wire 2,2 4,2",
    "resistor 4,2 4,0 R_{sh}",
    "resistor 4,2 6,2 R_s",
    "terminal 6,2 +",
    "wire 0,0 6,0",
    "terminal 6,0 -");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Light generates a current $I_{ph}$ in parallel with the junction of chapter 5.2:

$$I = I_{ph} - I_0\left(e^{(V+IR_s)/nV_T} - 1\right) - \frac{V+IR_s}{R_{sh}} \tag{1}$$

$I$ is on both sides, but with the diode voltage $V_d = V + IR_s$ as parameter both $I$ and $V$ are explicit. The power $P = VI$ is zero at short circuit and at open circuit, so there is a maximum between: the **maximum power point**. The **fill factor** measures how square the curve is:

$$FF = \frac{P_{mp}}{V_{oc}I_{sc}} \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// single-diode model written in the diode voltage vd, so that nothing has to be solved: ns cells, irradiance G (W/m2), cell temperature Tc (C)
(double[] V, double[] I) PvCurve(double G, double Tc, double ns)
{
    var Isc = 9.5 + 0.0047*(Tc - 25);
    var Voc = ns*(0.645 - 0.0021*(Tc - 25));
    double Rs = ns*0.004, Rsh = ns*5;
    var a = 1.2*ns*1.380649e-23*(Tc + 273.15)/1.602176634e-19;
    var I0 = (Isc - Voc/Rsh)/(Exp(Voc/a) - 1);
    var Iph = Isc*G/1000;
    var vd = Linspace(-1, Voc + 1, 4000);
    var i = vd.Map(x => Iph - I0*(Exp(x/a) - 1) - x/Rsh);
    return (vd.Map(i, (x, c) => x - c*Rs), i);
}
```

```ndsharp
var (v, i) = PvCurve(1000, 25, 1);
var use = Find(v.Length, m => v[m] >= 0 && i[m] >= 0);
v = v.At(use); i = i.At(use);
var p = v.Map(i, (a, b) => a*b);
var k = ArgMax(p);
var Pmp = p[k];
var Vmp = v[k];
var Imp = i[k];
var Voc = v.Max();
var Isc = Interp(0.001, v, i);
var FF = Pmp/(Voc*Isc);
foreach (var (name, value) in new[] { ("Vmp", Vmp), ("Imp", Imp), ("Pmp", Pmp), ("Voc", Voc), ("Isc", Isc), ("FF", FF) })
    Console.WriteLine($"{name} = {value:F4}");
```

```text
Vmp = 0.5223
Imp = 8.8375
Pmp = 4.6157
Voc = 0.6449
Isc = 9.4922
FF = 0.7540
```

```ndsharp
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(v, i, Blue, 2); Plot(new[] { Vmp }, new[] { Imp }, Orange, style: "o"); YLabel("A"); Title("Current and power of one cell");
Subplot(2, 1, 2); Plot(v, p, Orange, 2); Plot(new[] { Vmp }, new[] { Pmp }, Blue, style: "o"); YLabel("W"); XLabel("voltage (V)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

## Check

Every point satisfies (1), and at the maximum the incremental resistance equals minus the static one.

```ndsharp
var vt = 1.2*1.380649e-23*298.15/1.602176634e-19;
var I0 = (9.5 - 0.645/5)/(Exp(0.645/vt) - 1);
var res = i.Map(v, (ik, vk) => ik - (9.5 - I0*(Exp((vk + ik*0.004)/vt) - 1) - (vk + ik*0.004)/5));
Check(Abs(res).Max() < 1e-9, "(1)");
var slope = (i[k + 1] - i[k - 1])/(v[k + 1] - v[k - 1]);
Check(Abs(slope/(-Imp/Vmp) - 1) < 0.02, "dP/dV = 0");
Check(0.7 < FF && FF < 0.85, "fill factor");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Below it the current is almost constant and power grows with voltage; above it the diode takes the current away. The maximum is at the knee.

## Limits

- One diode with constant ideality; accurate work uses two.
- Uniform illumination and temperature.

## Exercises

1. Area of 243 cm²: efficiency at 1000 W/m²?
2. Slope of the curve at the maximum power point?
3. Why are cells connected in series?

### Solutions

```ndsharp
Console.WriteLine($"1.  {100*Pmp/(1000*0.0243):F1} %");
Console.WriteLine($"2.  dI/dV = -Imp/Vmp = {-Imp/Vmp:F1} A/V");
Console.WriteLine("3.  to reach a useful voltage");
```

```text
1.  19.0 %
2.  dI/dV = -Imp/Vmp = -16.9 A/V
3.  to reach a useful voltage
```

## Summary

- A solar cell is a diode with a current source driven by light.

**Next:** [chapter 16.3](../03-from-cell-to-module/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
