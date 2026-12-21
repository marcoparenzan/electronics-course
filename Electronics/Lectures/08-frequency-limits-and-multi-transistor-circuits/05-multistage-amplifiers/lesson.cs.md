# 8.5 Multistage amplifiers

**Question.** Two stages of gain 20 do not give 400, and two of bandwidth 1 MHz do not give 1 MHz. Why?

**You need:** [chapter 7.3](../../07-one-transistor-amplifiers/03-emitter-degeneration/lesson.m.md) and [chapter 8.4](../04-open-circuit-time-constants/lesson.m.md). **You get:** loading between stages and the shrinking of bandwidth.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A, R_{in}, R_{out}$ | one stage, unloaded | from the solver |
| $n$ | identical stages | 1 to 5 |

```ndsharp
Schematic("Two stages in cascade",
    "vcontrolled 0,3 0,0 @left A_1 v_1",
    "resistor 0,3 3,3 R_{out1}",
    "resistor 3,3 3,0 R_{in2}",
    "vcontrolled 6,3 6,0 @left A_2 v_2",
    "resistor 6,3 9,3 R_{out2}",
    "wire 0,0 6,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

With resistances between them the gain is not the product of the unloaded gains:

$$A_{12} = A_1\,A_2\,\frac{R_{in2}}{R_{in2}+R_{out1}} \tag{1}$$

For $n$ equal poles at $f_1$ separated by buffers, $\lvert H\rvert = (1 + (f/f_1)^2)^{-n/2}$, and the $-3$ dB frequency is

$$f_n = f_1\sqrt{2^{1/n} - 1} \tag{2}$$

0.64 $f_1$ for two stages, 0.51 for three.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string[] one = { "V1 v 0 12", "R1 v b 47k", "R2 b 0 10k", "R3 v c 4.7k", "R4 e m 220", "R5 m 0 780", "C3 m 0 1000u", "Q1 c b e npn bf=150",
                 "V2 s 0 ac(1,0)", "C1 s b 100u" };
var a = CircuitAc(one, 1e3);
var A = a.NodeVoltages["c"][0].Real;
var Rin = 1 / a.Currents["V2"][0].Magnitude;
var Rout = 4.7e3;
var two = one.Concat(new[] { "C2 c b2 100u", "R11 v b2 47k", "R12 b2 0 10k", "R13 v c2 4.7k", "R14 e2 m2 220", "R15 m2 0 780", "C13 m2 0 1000u", "Q2 c2 b2 e2 npn bf=150" }).ToArray();
var d = CircuitAc(two, 1e3);
var A12 = d.NodeVoltages["c2"][0].Real;
Console.WriteLine($"one stage {A:F1};  product {A*A:F0};  real two stages {A12:F0};  formula (1) {A*A*Rin/(Rin + Rout):F0}");
```

```text
one stage -19.5;  product 382;  real two stages 225;  formula (1) 225
```

```ndsharp
var f1 = 1e6;
var f = Logspace(4, 7, 500);
var fn = new List<double>();
NewFigure();
for (int n = 1; n <= 5; n++)
{
    Semilogx(f, f.Map(x => -10*n*Log10(1 + Pow(x/f1, 2))), Blue);
    fn.Add(f[Find(f, x => Pow(1 + Pow(x/f1, 2), -n/2.0) < 1/Sqrt(2))[0]]);
}
Semilogx(new[] { 1e4, 1e7 }, new double[] { -3, -3 }, Orange, style: "--");
YLim(-20, 1);
XLabel("frequency (Hz)"); YLabel("gain (dB, relative)"); Title("1 to 5 equal stages");
ShowFigure();
Console.WriteLine(string.Concat(fn.Select(x => $"{x/1e3:F0} kHz ")));
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```text
1005 kHz 645 kHz 517 kHz 438 kHz 387 kHz 
```

## Check

Formula (1) with measured $R_{in}$; formula (2) against the curves.

```ndsharp
Check(Abs(A12/(A*A*Rin/(Rin + Rout)) - 1) < 0.01, "(1)");
for (int n = 1; n <= 5; n++)
    Check(Abs(fn[n - 1]/(f1*Sqrt(Pow(2, 1.0/n) - 1)) - 1) < 0.02, "(2)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The second stage loads the first, and each extra pole takes away more at every frequency, so the combined corner moves down.

## Limits

- **Unequal poles** shrink less: the lowest dominates.
- **More stages mean more phase shift**, a problem for feedback (chapter 9.5).

## Exercises

1. Gain of the pair with a follower between them (no loading)?
2. $f_1$ needed so that three stages reach 1 MHz?
3. Is it better to get a gain of 100 with one stage or two?

### Solutions

```ndsharp
Console.WriteLine($"1.  {A*A:F0}");
Console.WriteLine($"2.  {1/Sqrt(Pow(2, 1.0/3) - 1):F2} MHz");
Console.WriteLine("3.  two: each needs a gain of 10, and with a fixed gain-bandwidth product each is 10 times wider");
```

```text
1.  382
2.  1.96 MHz
3.  two: each needs a gain of 10, and with a fixed gain-bandwidth product each is 10 times wider
```

## Summary

- Include loading: $R_{in}$ of the next stage is the load.
- $n$ equal stages: $f_1\sqrt{2^{1/n}-1}$.

**Next:** [chapter 8.6](../06-current-mirrors-and-active-loads/lesson.m.md) replaces resistors with transistors.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
