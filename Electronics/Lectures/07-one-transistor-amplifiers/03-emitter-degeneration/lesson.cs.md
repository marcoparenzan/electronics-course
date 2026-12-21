# 7.3 Emitter degeneration

**Question.** The gain of chapter 7.2 depends on the current and the temperature. Can we have a gain set by two resistors?

**You need:** [chapter 7.2](../02-common-emitter/lesson.m.md). **You get:** feedback in its simplest form, before its name (part 9).

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_e$ | unbypassed part of the emitter resistor | 220 Ω |
| $R_C$ | collector | 4.7 kΩ |

```ndsharp
Schematic("The signal path with an emitter resistor",
    "wire 0,4.5 3,4.5",
    "resistor 3,4.5 3,3 R_C",
    "npn 3,2",
    "wire 0,2 2,2",
    "resistor 3,1 3,-0.5 R_e");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The signal voltage now divides between $v_{BE}$ and $R_e$: more current, more emitter voltage, less $v_{BE}$. Solving $v_i = v_{be} + g_m v_{be} R_e$:

$$A_v \approx -\frac{g_m R_C}{1 + g_m R_e} \;\xrightarrow{g_m R_e \gg 1}\; -\frac{R_C}{R_e} \tag{1}$$

and the input resistance at the base grows to

$$r_{ib} = r_\pi + (\beta+1)R_e \tag{2}$$

The same factor $1 + g_mR_e$ divides the gain, the sensitivity to $g_m$ and, roughly, the distortion.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string[] Stage(double re, double q) => new[] { "V1 v 0 12", "R1 v b 47k", "R2 b 0 10k", "R3 v c 4.7k", $"R4 e m {re:G6}", $"R7 m 0 {1000 - re:G6}",
                                               "C3 m 0 10000u", "V2 s 0 ac(1,0)", "C1 s b 100u", $"Q1 c b e npn bf={q}" };

double[] res = { 0.001, 47, 100, 220, 470 };
var G = res.Map(re => -CircuitAc(Stage(re, 150), 1e3).NodeVoltages["c"][0].Real);
var bias = CircuitDc(Stage(220, 150));
var gm = bias.Parts["Q1"].Current / Vt;
for (int k = 0; k < res.Length; k++)
    Console.WriteLine($"Re = {res[k],5:F0} ohm: solver {G[k],6:F1},  formula (1) {gm*4.7e3/(1 + gm*res[k]),6:F1}");
```

```text
Re =     0 ohm: solver  247.0,  formula (1)  247.0
Re =    47 ohm: solver   70.8,  formula (1)   71.2
Re =   100 ohm: solver   39.3,  formula (1)   39.5
Re =   220 ohm: solver   19.5,  formula (1)   19.7
Re =   470 ohm: solver    9.5,  formula (1)    9.6
```

### Over the spread of transistors

```ndsharp
var betas = Arange(100, 401, 50);
var bare = betas.Map(q => -CircuitAc(Stage(0.001, q), 1e3).NodeVoltages["c"][0].Real);
var deg = betas.Map(q => -CircuitAc(Stage(220, q), 1e3).NodeVoltages["c"][0].Real);
NewFigure();
Plot(betas, bare.Map(x => x / bare[1]), Orange, 2, label: "bypassed");
Plot(betas, deg.Map(x => x / deg[1]), Blue, 2, label: "Re = 220 ohm");
Legend("lower right"); XLabel("beta"); YLabel("gain relative to beta = 150"); Title("Degeneration steadies the gain");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

## Check

Formula (1) against the solver for every $R_e$; less spread with degeneration.

```ndsharp
for (int k = 0; k < res.Length; k++)
    Check(Abs(G[k] / (gm*4.7e3/(1 + gm*res[k])) - 1) < 0.03, "(1)");
Check(deg.Max()/deg.Min() < bare.Max()/bare.Min(), "steadier");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes, approximately $R_C/R_e$: about 20 with 220 Ω, against about 250 without, and much steadier.

## Limits

- **Less gain**: two stages may be needed.
- **Less swing**, since part of the supply stands across the emitter.

## Exercises

1. Gain from (1) with $R_e = 1$ kΩ and large $g_m$?
2. $r_{ib}$ with $R_e = 220$ Ω, $\beta = 150$?
3. The improvement factor $1 + g_m R_e$ here?

### Solutions

```ndsharp
Console.WriteLine($"1.  about {4.7:F1}");
Console.WriteLine($"2.  {(150/gm + 151*220)/1e3:F1} kohm");
Console.WriteLine($"3.  {1 + gm*220:F1}");
```

```text
1.  about 4.7
2.  36.1 kohm
3.  12.6
```

## Summary

- $A_v pprox -R_C/R_e$.
- Input resistance rises, gain spread falls.

**Next:** [chapter 7.4](../04-the-emitter-follower/lesson.m.md) takes the output from the emitter.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
