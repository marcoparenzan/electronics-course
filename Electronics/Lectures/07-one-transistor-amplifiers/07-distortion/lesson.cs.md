# 7.7 Distortion

**Question.** A sine goes into the amplifier. What else comes out, and how much?

**You need:** [chapter 5.6](../../05-diodes/06-small-signals/lesson.m.md), [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md) and [chapter 7.3](../03-emitter-degeneration/lesson.m.md). **You get:** harmonics, total harmonic distortion measured with the FFT, and what degeneration does to it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A$ | input amplitude | 1 to 10 mV |
| $H_k$ | amplitude of harmonic $k$ | |
| $R_e$ | unbypassed emitter resistance | 0 or 100 Ω |

```ndsharp
Schematic("The stage under test",
    "wire 0,4.5 3,4.5",
    "resistor 3,4.5 3,3 R_C",
    "npn 3,2",
    "wire 0,2 2,2",
    "resistor 3,1 3,-0.5 R_e");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

$$\mathrm{THD} = \frac{\sqrt{H_2^2 + H_3^2 + \dots}}{H_1} \tag{1}$$

For the exponential characteristic, $H_2/H_1 \approx A/(4V_t)$. Degeneration reduces the part of the signal across the junction by $1+g_mR_e$ **and** the curvature by the same feedback, so roughly

$$\frac{H_2}{H_1} \approx \frac{A}{4V_t\,(1+g_mR_e)^2} \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
(double[] h, double[] o) Measure(double re, double A)
{
    string[] net = { "V1 v 0 12", "R1 v b 47k", "R2 b 0 10k", "R3 v c 4.7k", $"R4 e m {re:G6}", $"R7 m 0 {1000 - re:G6}", "Q1 c b e npn bf=150" };
    var d = CircuitDc(net);
    var ac = net.Concat(new[] { $"C3 m 0 1000u ic={d.NodeVoltages["m"]:G9}", $"V2 s 0 sin(0,{A:G9},1k)", $"C1 s b 100u ic={-d.NodeVoltages["b"]:G9}" }).ToArray();
    var t = CircuitTran(ac, 1e-6, 3e-3);
    var o = t.NodeVoltages["c"][2001..3001];        // the third period, 1000 samples
    var mean = o.Average();
    var X = Abs(Spectrum(o.Map(x => x - mean)));
    return (X[1..6].Map(x => x / X[1]), o);
}

var (h0, o0) = Measure(0.001, 5e-3);
var (h1, o1) = Measure(100, 5e-3);
Console.WriteLine($"5 mV, no degeneration: H2 {100*h0[1]:F2}%, H3 {100*h0[2]:F3}%, THD {100*Norm(h0[1..]):F2}%");
Console.WriteLine($"5 mV, Re = 100 ohm:    H2 {100*h1[1]:F3}%, THD {100*Norm(h1[1..]):F3}%");
```

```text
5 mV, no degeneration: H2 4.83%, H3 0.135%, THD 4.83%
5 mV, Re = 100 ohm:    H2 0.122%, THD 0.122%
```

```ndsharp
var n = Arange(2, 6);
NewFigure();
Semilogy(n, h0[1..5].Map(x => 100 * x), Orange, 2, "o-", "Re = 0");
Semilogy(n, h1[1..5].Map(x => 100 * x), Blue, 2, "s-", "Re = 100 ohm");
XLabel("harmonic number"); Legend(); YLabel("per cent of the fundamental"); Title("Harmonics 2 to 5 at 5 mV");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```ndsharp
var amps = new double[] { 1, 2, 5, 10 }.Map(a => a * 1e-3);
var thd = amps.Map(a => 100 * Norm(Measure(0.001, a).h[1..]));
var mv = amps.Map(a => 1e3 * a);
NewFigure();
Plot(mv, thd, Blue, 2, "o-", "simulation");
Plot(mv, amps.Map(a => 100*a/(4*Vt)), Orange, style: "--", label: "A/(4 Vt)");
Legend("upper left"); XLabel("input amplitude (mV)"); YLabel("THD (%)"); Title("Distortion grows with the signal");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-008-1.png)

## Check

The rule $A/4V_t$ for small amplitude; degeneration must improve THD by much more than it reduces gain alone.

```ndsharp
Check(Abs(thd[0]/100/(amps[0]/(4*Vt)) - 1) < 0.1, "rule");
var bias = CircuitDc("V1 v 0 12", "R1 v b 47k", "R2 b 0 10k", "R3 v c 4.7k", "R4 e 0 1k", "Q1 c b e npn bf=150");
var F = 1 + bias.Parts["Q1"].Current/Vt*100;
var ratio = h0[1] / h1[1];
Console.WriteLine($"ratio = {ratio:F4}");
Check(ratio > 0.6*F*F && ratio < 1.6*F*F, "(2)");
Console.WriteLine("all checks passed");
```

```text
ratio = 39.5108
all checks passed
```

### Answer

Harmonics, mainly the second: about 5% of the signal at 5 mV without degeneration, and dozens of times less with 100 Ω in the emitter.

## Limits

- **THD says nothing about intermodulation**, which the ear notices more.
- **The numerical method adds its own error**: keep the time step small and use whole periods (chapter 3.10).

## Exercises

1. Predicted $H_2/H_1$ at 3 mV?
2. THD if $H_2 = 3$%, $H_3 = 4$%?
3. Why does a differential pair have almost no second harmonic? (chapter 8.7)

### Solutions

```ndsharp
Console.WriteLine($"1.  {100*3e-3/(4*Vt):F1}%");
Console.WriteLine($"2.  {Norm(new double[] { 3, 4 }):F0}%");
Console.WriteLine("3.  its characteristic is symmetric, so even terms cancel");
```

```text
1.  2.9%
2.  5%
3.  its characteristic is symmetric, so even terms cancel
```

## Summary

- Curvature makes harmonics.
- Measure with the FFT over whole periods.
- Feedback reduces them.

**Next:** [chapter 7.8](../08-noise/lesson.m.md): what comes out with no signal at all.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
