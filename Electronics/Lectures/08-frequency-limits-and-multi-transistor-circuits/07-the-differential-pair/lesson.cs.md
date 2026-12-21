# 8.7 The differential pair

**Question.** How do we amplify the difference of two voltages and ignore what they have in common?

**You need:** [chapter 8.6](../06-current-mirrors-and-active-loads/lesson.m.md) and [chapter 7.7](../../07-one-transistor-amplifiers/07-distortion/lesson.m.md). **You get:** the long-tailed pair, its hyperbolic tangent, and common-mode rejection.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_T$ | tail current | 2 mA |
| $R_C$ | collectors | 4.7 kΩ |
| $v_d, v_{cm}$ | difference, common part | |

```ndsharp
Schematic("Differential pair",
    "wire 0,5 6,5",
    "resistor 2,5 2,3.5 @left R_C",
    "resistor 4,5 4,3.5 R_C",
    "npn 2,2.5",
    "npn 4,2.5 @mirror",
    "wire 2,1.5 4,1.5",
    "isource 3,1.5 3,0 I_T",
    "wire 0,0 6,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The tail current is shared. From the two exponentials with a common emitter:

$$i_1 = \frac{\alpha I_T}{1 + e^{-v_d/V_t}}, \qquad i_1 - i_2 = \alpha I_T \tanh\frac{v_d}{2V_t} \tag{1}$$

At the origin the slope is $g_m = I_C/V_t$ with $I_C = I_T/2$, so the differential output between collectors has gain

$$A_d = -g_m R_C \tag{2}$$

A common signal moves both bases together; with a tail resistance $R_T$ instead of an ideal source,

$$A_{cm} \approx -\frac{R_C}{2R_T + 1/g_m}, \qquad \mathrm{CMRR} = \frac{\lvert A_d\rvert}{2\lvert A_{cm}\rvert} \tag{3}$$

(for one output). The curve is **odd**, so there is no second harmonic.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string[] Pair(string a, string b, string[] tail) => new[] { "V1 v 0 10", "R1 v c1 4.7k", "R2 v c2 4.7k", $"V2 b1 0 {a}", $"V3 b2 0 {b}",
                                                           "Q1 c1 b1 e npn bf=150", "Q2 c2 b2 e npn bf=150" }.Concat(tail).ToArray();

var vd = Linspace(-0.2, 0.2, 81);
var i1 = Zeros(vd.Length);
var i2 = Zeros(vd.Length);
for (int j = 0; j < vd.Length; j++)
{
    var v = vd[j];
    var s = CircuitDc(Pair($"{v/2:G9}", $"{-v/2:G9}", new[] { "I1 e 0 2m" }));
    i1[j] = s.Parts["Q1"].Current;
    i2[j] = s.Parts["Q2"].Current;
}
var al = 150.0/151;
var mv = vd.Map(x => 1e3*x);
NewFigure();
Plot(mv, i1.Map(x => 1e3*x), Blue, 2, label: "i_1");
Plot(mv, i2.Map(x => 1e3*x), Orange, 2, label: "i_2");
Legend(); XLabel("difference of the inputs (mV)"); YLabel("collector current (mA)"); Title("The current steers from one side to the other");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

### Difference and common mode, with a resistor in the tail

```ndsharp
string[] tail = { "V9 m 0 -5", "R9 e m 2.2k" };
var d = CircuitDc(Pair("0", "0", tail));
var gm = d.Parts["Q1"].Current / Vt;
var dbias = Pair("0", "0", tail);
var ad = CircuitAc(dbias[..3].Concat(new[] { "V2 b1 x1 ac(0.5,0)", "V4 x1 0 0", "V3 b2 x2 ac(0.5,180)", "V5 x2 0 0" }).Concat(dbias[5..]).ToArray(), 1e3);
var ac = CircuitAc(dbias[..3].Concat(new[] { "V2 b1 x1 ac(1,0)", "V4 x1 0 0", "V3 b2 x2 ac(1,0)", "V5 x2 0 0" }).Concat(dbias[5..]).ToArray(), 1e3);
var Ad = (ad.NodeVoltages["c1"][0] - ad.NodeVoltages["c2"][0]).Real;
var Acm = ac.NodeVoltages["c1"][0].Real;
Console.WriteLine($"differential gain {Ad:F1} (formula {-gm*4.7e3:F1})");
Console.WriteLine($"common-mode gain {Acm:F3};  CMRR {Abs(Ad/(2*Acm)):F0}, {20*Log10(Abs(Ad/(2*Acm))):F0} dB");
```

```text
differential gain -178.4 (formula -178.4)
common-mode gain -1.055;  CMRR 85, 39 dB
```

## Check

The tanh law (1), and the gains (2) and (3).

```ndsharp
Check(Enumerable.Range(0, vd.Length).Max(j => Abs((i1[j] - i2[j]) - al*2e-3*Tanh(vd[j]/(2*Vt)))) < 1e-7, "(1)");
Check(Abs(Ad/(-gm*4.7e3) - 1) < 0.02, "(2)");
Check(Abs(Acm/(-al*4.7e3/(2*2.2e3 + 1/gm)) - 1) < 0.02, "(3)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The pair steers a fixed current according to the difference; a common change cannot alter a current that is fixed. With a current source in the tail, the rejection becomes very large.

## Limits

- **Mismatch** between the two halves turns common signals into differences and gives an offset.
- **Linear only for some tens of millivolts**; degeneration widens the range.

## Exercises

1. $v_d$ that gives 90% of the current to one side?
2. CMRR if $R_T$ is ten times larger (same current)?
3. $g_m$ of the pair seen from the difference, output as $i_1 - i_2$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e3*Vt*Log(9):F0} mV");
Console.WriteLine("2.  about ten times more, +20 dB");
Console.WriteLine($"3.  {1e3*al*2e-3/(2*Vt):F1} mA/V");
```

```text
1.  57 mV
2.  about ten times more, +20 dB
3.  38.4 mA/V
```

## Summary

- $\tanh$ characteristic, no even harmonics.
- The tail sets the rejection.

**Next:** [chapter 8.8](../08-output-stages/lesson.m.md): delivering power.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
