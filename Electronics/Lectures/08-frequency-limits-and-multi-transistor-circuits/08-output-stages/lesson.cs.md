# 8.8 Output stages

**Question.** How do we drive a loudspeaker of 8 Ω without wasting most of the power?

**You need:** [chapter 7.4](../../07-one-transistor-amplifiers/04-the-emitter-follower/lesson.m.md) and [chapter 7.7](../../07-one-transistor-amplifiers/07-distortion/lesson.m.md). **You get:** classes A, B and AB, crossover distortion and efficiency.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\pm V_S$ | supplies | ±12 V |
| $R_L$ | load | 8 Ω |
| $\hat V$ | output amplitude | |
| $V_{bias}$ | half of the spread between the bases | 0 or 0.68 V |

```ndsharp
Schematic("Complementary push-pull follower",
    "wire 2,4 5,4",
    "npn 3,3",
    "pnp 3,1",
    "wire 2,1 2,3",
    "wire 3,0 5,0",
    "resistor 5,2 5,0.5 R_L",
    "wire 3,2 5,2");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

**Class A**: one transistor always conducting, with a current source. It draws the same power with and without signal; efficiency at most 25%.

**Class B**: an npn pushes, a pnp pulls, each for half a period. The supply gives $I$ only when needed:

$$P_{out} = \frac{\hat V^2}{2R_L}, \qquad P_{supply} = \frac{2 V_S \hat V}{\pi R_L}, \qquad \eta = \frac{\pi \hat V}{4 V_S} \le 78.5\% \tag{1}$$

But neither conducts while $\lvert v\rvert < 0.6$ V: **crossover distortion**.

**Class AB**: the two bases are held apart by about two $v_{BE}$, so that a small current always flows.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string[] Stage(double Vb, double A) => new[] { "V1 p 0 12", "V2 n 0 -12", $"V3 s 0 sin(0,{A:G6},1k)", $"V4 b1 s {Vb:G6}", $"V5 s b2 {Vb:G6}",
                                               "Q1 p b1 o npn bf=100", "Q2 n b2 o pnp bf=100", "R1 o 0 8" };

var B = CircuitTran(Stage(0.001, 8), 2e-6, 2e-3);
var AB = CircuitTran(Stage(0.68, 8), 2e-6, 2e-3);
var msB = B.Time.Map(x => 1e3*x);
NewFigure();
Plot(msB, B.NodeVoltages["s"], "#999999", label: "input");
Plot(msB, B.NodeVoltages["o"], Orange, 2, label: "class B");
Plot(AB.Time.Map(x => 1e3*x), AB.NodeVoltages["o"], Blue, 2, label: "class AB");
Legend(); XLabel("time (ms)"); YLabel("V"); Title("The dead zone around zero");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

```ndsharp
(double thd, double eta, double Ps) Figures(TransientSolution t)
{
    var o = t.NodeVoltages["o"][500..1000];                 // one period, 500 samples
    var mean = o.Average();
    var X = Abs(Spectrum(o.Map(x => x - mean)));
    var thd = Norm(X[2..12]) / X[1];
    var i1 = t.Currents["Q1"][500..1000];
    var i2 = t.Currents["Q2"][500..1000];
    var Ps = i1.Map(i2, (a, b) => 12*a - 12*b).Average();
    var eta = o.Map(x => x*x/8).Average() / Ps;
    return (thd, eta, Ps);
}

var (thdB, etaB, _) = Figures(B);
var (thdAB, etaAB, _) = Figures(AB);
Console.WriteLine($"class B:  THD {100*thdB:F2}%, efficiency {100*etaB:F0}%\nclass AB: THD {100*thdAB:F2}%, efficiency {100*etaAB:F0}%");
```

```text
class B:  THD 5.90%, efficiency 47%
class AB: THD 0.72%, efficiency 52%
```

```ndsharp
var V = Linspace(0.1, 12, 100);
NewFigure();
Plot(V, V.Map(x => 100*PI*x/(4*12)), Blue, 2, label: "class B");
Plot(V, V.Map(x => 100*(x*x)/(2*144)*0.5), Orange, 2, label: "class A (biased for full swing)");
Legend("upper left"); XLabel("output amplitude (V)"); YLabel("efficiency (%)"); Title("Ideal efficiencies");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-008-1.png)

## Check

The efficiency against (1), using the measured output amplitude; AB distorts less than B.

```ndsharp
var Ah = (AB.NodeVoltages["o"].Max() - AB.NodeVoltages["o"].Min()) / 2;
Check(Abs(etaAB/(PI*Ah/(4*12)) - 1) < 0.1, "(1)");
Check(thdAB < thdB/2, "crossover");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A complementary pair biased slightly into conduction: little current at rest, up to about 78% efficiency, and small distortion that feedback reduces further.

## Limits

- **Thermal runaway**: the bias must follow the temperature of the output devices.
- **A follower needs a large base current** into 8 Ω: real stages use Darlingtons.
- **Class D** switches instead (part 15).

## Exercises

1. Power in the load at 8 V amplitude?
2. Heat in the two transistors then, class B ideal?
3. At what amplitude is that heat largest?

### Solutions

```ndsharp
Console.WriteLine($"1.  {64.0/16:F1} W");
Console.WriteLine($"2.  {2*12*8/(PI*8) - 64.0/16:F1} W");
Console.WriteLine($"3.  at 2 Vs/pi = {2*12/PI:F1} V");
```

```text
1.  4.0 W
2.  3.6 W
3.  at 2 Vs/pi = 7.6 V
```

## Summary

- A: simple, hot. B: efficient, distorts. AB: the compromise.

**End of part 8.** Part 9 puts feedback to work.

**Next:** part 9, feedback and stability.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
