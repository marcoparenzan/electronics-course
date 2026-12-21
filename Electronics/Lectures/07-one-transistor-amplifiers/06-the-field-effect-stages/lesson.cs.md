# 7.6 The field-effect stages

**Question.** How do common source, follower and common gate compare with their bipolar cousins?

**You need:** [chapter 6.8](../../06-transistors/08-small-signal-models/lesson.m.md) and [chapter 7.4](../04-the-emitter-follower/lesson.m.md). **You get:** the three FET stages with the same numbers side by side.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $k, V_T$ | MOSFET | 20 mA/V², 2 V |
| $I_D$ | current | about 1.25 mA |
| $R_D, R_S$ | | 2.2 kΩ, 1 kΩ |

```ndsharp
Schematic("One circuit, three stages",
    "wire 0,4.5 3,4.5",
    "resistor 3,4.5 3,3 R_D",
    "nmos 3,2",
    "wire 0,2 2,2",
    "resistor 3,1 3,-0.5 R_S");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

| Stage | Gain | $R_{in}$ | $R_{out}$ |
|---|---|---|---|
| common source | $-g_m R_D$ | $R_G$ (very large) | $R_D$ |
| source follower | $\dfrac{g_m R_S}{1+g_m R_S}$ | $R_G$ | $R_S \parallel 1/g_m$ |
| common gate | $+g_m R_D$ | $1/g_m$ | $R_D$ |

with $g_m = \sqrt{2kI_D}$. A MOSFET's $g_m$ grows with the **square root** of the current, a BJT's in proportion to it: at equal current the BJT gives several times more gain. The FET's advantage is its open input.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string[] Net(params string[] extra) => new[] { "V1 v 0 12", "V2 g 0 3.6", "R1 v d 2.2k", "R2 s 0 1k", "M1 d g s nmos k=20m vt=2" }.Concat(extra).ToArray();

// common source and common gate with the source bypassed or driven
var bias = CircuitDc(Net());
var ID = bias.Parts["M1"].Current;
var gm = Sqrt(2 * 20e-3 * ID);
Console.WriteLine($"ID = {1e3*ID:F3} mA, gm = {1e3*gm:F2} mA/V, BJT at this current: {1e3*ID/Vt:F0} mA/V");
```

```text
ID = 1.247 mA, gm = 7.06 mA/V, BJT at this current: 48 mA/V
```

```ndsharp
string[] driven = { "V1 v 0 12", "V2 g0 0 3.6", "V3 g g0 ac(1,0)", "R1 v d 2.2k", "R2 s 0 1k", "M1 d g s nmos k=20m vt=2" };
var cs = CircuitAc(driven.Append("C1 s 0 1").ToArray(), 1e3);
var cd = CircuitAc(driven, 1e3);
var cg = CircuitAc(Net("V4 x 0 ac(1,0)", "C1 x s 1"), 1e3);
double[] A = { cs.NodeVoltages["d"][0].Real, cd.NodeVoltages["s"][0].Real, cg.NodeVoltages["d"][0].Real };
double[] F = { -gm*2.2e3, gm*1e3/(1 + gm*1e3), gm*2.2e3 };
string[] names = { "common source", "follower", "common gate" };
for (int k = 0; k < 3; k++)
    Console.WriteLine($"{names[k],-14} solver {A[k],7:F2}   formula {F[k],7:F2}");
var RinCg = 1 / cg.Currents["V4"][0].Magnitude;
var RinS = RinCg;
Console.WriteLine($"Rin_cg = {RinCg:F4}");
```

```text
common source  solver  -15.54   formula  -15.54
follower       solver    0.88   formula    0.88
common gate    solver   15.54   formula   15.54
Rin_cg = 124.0347
```

```ndsharp
var I = Linspace(0.1e-3, 10e-3, 200);
var mA = I.Map(x => 1e3 * x);
NewFigure();
Plot(mA, I.Map(x => 1e3 * Sqrt(2*20e-3*x)), Blue, 2, label: "MOSFET");
Plot(mA, I.Map(x => 1e3 * x / Vt), Orange, 2, label: "BJT");
YLim(0, 100);
Legend("upper left"); XLabel("current (mA)"); YLabel("gm (mA/V)"); Title("Transconductance for the same current");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

## Check

The solver against the table.

```ndsharp
Check(Abs(A.Map(F, (a, f) => a / f - 1)).Max() < 0.01, "table");
Check(Abs(RinS - 1/(1/1e3 + gm)) < 2, "common gate input, with RS in parallel");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The same shapes with smaller $g_m$: less voltage gain, a follower further from 1, but an input that draws no current.

## Limits

- **Gate capacitance** makes the input far from open at high frequency (chapter 8.2).
- **$V_T$ spreads widely**; bias with feedback (chapter 6.4).
- JFET stages obey the same table with their own $g_m$.

## Exercises

1. $g_m$ at four times the current?
2. Follower gain with $R_S = 10$ kΩ?
3. Gain of a JFET common source with $g_m = 3.6$ mA/V and the same $R_D$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {2e3*gm:F1} mA/V, twice");
Console.WriteLine($"2.  {gm*1e4/(1 + gm*1e4):F3}");
Console.WriteLine($"3.  {-3.6e-3*2.2e3:F1}");
```

```text
1.  14.1 mA/V, twice
2.  0.986
3.  -7.9
```

## Summary

- Common source inverts, follower buffers, common gate takes current.
- $g_m \propto \sqrt{I_D}$.

**Next:** [chapter 7.7](../07-distortion/lesson.m.md) measures what these linear formulas leave out.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
