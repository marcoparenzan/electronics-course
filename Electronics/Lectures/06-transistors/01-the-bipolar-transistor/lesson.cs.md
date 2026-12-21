# 6.1 The bipolar transistor

**Question.** Two junctions back to back should block in both directions. Why does a small current into the middle layer make a large one flow?

**You need:** [chapter 5.2](../../05-diodes/02-the-diode-equation-and-the-load-line/lesson.m.md). **You get:** the mechanism, the Ebers-Moll equations and the meaning of $\beta$.

## The device

| Symbol | Meaning | Value |
|---|---|---|
| $v_{BE}, v_{BC}$ | the two junction voltages | |
| $I_S$ | saturation current | $10^{-14}$ A |
| $\beta_F, \beta_R$ | current gain, forward and reverse | 100, 1 |
| $i_C, i_B, i_E$ | collector, base, emitter currents | |

```ndsharp
Schematic("An npn transistor with its two sources",
    "vsource 0,3.5 0,0 @left V_{CC}",
    "wire 0,3.5 5,3.5",
    "resistor 5,3.5 5,2 R_C",
    "npn 5,1",
    "wire 3,1 4,1",
    "vsource 3,1 3,0 @left V_{BE}",
    "wire 0,0 5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### The mechanism

The base is **very thin**. The forward-biased base-emitter junction injects electrons into it. Before they can recombine, most reach the collector junction, whose field sweeps them away. So the collector current is set by $v_{BE}$ and hardly by the collector voltage; the base only has to supply the few that recombine.

### Ebers-Moll, transport form

With $f = I_S(e^{v_{BE}/V_t}-1)$ and $r = I_S(e^{v_{BC}/V_t}-1)$:

$$i_C = f - r - \frac{r}{\beta_R}, \qquad i_B = \frac{f}{\beta_F} + \frac{r}{\beta_R}, \qquad i_E = -(i_C + i_B) \tag{1}$$

### The active region

With the collector junction reversed, $r \approx 0$:

$$i_C \approx I_S e^{v_{BE}/V_t}, \qquad i_B = \frac{i_C}{\beta_F} \tag{2}$$

The exponential is the diode's; the gain $\beta = i_C/i_B$ depends on manufacture and temperature and is **poorly controlled**: 100 to 400 for the same part number.

The symmetric emitter and collector are not equivalent: doping makes $\beta_R$ tiny.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Is = 1e-14, bf = 100, br = 1;

double F(double v) => Is * (Exp(v / Vt) - 1);

double Ic(double vbe, double vbc) => F(vbe) - F(vbc) - F(vbc) / br;

double Ib(double vbe, double vbc) => F(vbe) / bf + F(vbc) / br;

foreach (var vbe in new[] { 0.55, 0.60, 0.65, 0.70 })
    Console.WriteLine($"vbe = {vbe:F2} V:  ic = {1e3*Ic(vbe, -4),9:F4} mA,  ib = {1e6*Ib(vbe, -4),8:F3} uA");
```

```text
vbe = 0.55 V:  ic =    0.0174 mA,  ib =    0.174 uA
vbe = 0.60 V:  ic =    0.1201 mA,  ib =    1.201 uA
vbe = 0.65 V:  ic =    0.8308 mA,  ib =    8.308 uA
vbe = 0.70 V:  ic =    5.7475 mA,  ib =   57.475 uA
```

```ndsharp
var v = Linspace(0.45, 0.75, 200);
NewFigure();
Semilogy(v, v.Map(x => Ic(x, -4)), Blue, 2, label: "collector");
Semilogy(v, v.Map(x => Ib(x, -4)), Orange, 2, label: "base");
Legend("upper left"); XLabel("base-emitter voltage (V)"); YLabel("A"); Title("Two parallel exponentials, a factor beta apart");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

## Check

**First:** the circuit solver at a fixed bias against (1). **Second:** the three currents add to zero. **Third:** 60 mV per decade.

```ndsharp
var r = CircuitDc("V1 b 0 0.65", "V2 c 0 5", "Q1 c b 0 npn bf=100 br=1");
Check(Abs(r.Parts["Q1"].Current - Ic(0.65, 0.65 - 5)) < 1e-9, "collector");
Check(Abs(-r.Parts["V1"].Current - Ib(0.65, 0.65 - 5)) < 1e-9, "base");
Check(Abs(Ic(0.65 + Vt * Log(10), -4) / Ic(0.65, -4) - 10) < 1e-6, "decade");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Because the two junctions share a thin base: what one injects, the other collects. The base current is only the small loss on the way.

## Limits

- **$\beta$ falls at very small and very large currents**; (1) keeps it constant.
- **Junction capacitances and transit time** are missing (chapter 8.2).
- **Breakdown** of the collector junction is not modelled.

## Exercises

1. $i_B$ for $i_C = 2$ mA and $\beta = 250$?
2. How much must $v_{BE}$ rise to double $i_C$?
3. Collector current if collector and emitter are swapped, $v_{BC} = 0.65$ V, $v_{BE} = -4$ V?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e6*2e-3/250:F0} uA");
Console.WriteLine($"2.  {1e3*Vt*Log(2):F1} mV");
Console.WriteLine($"3.  {1e3*Ic(-4, 0.65):F4} mA");
```

```text
1.  8 uA
2.  17.9 mV
3.  -1.6617 mA
```

## Summary

- Thin base: injected carriers reach the collector.
- Active region: $i_C = I_S e^{v_{BE}/V_t}$, $i_B = i_C/\beta$.
- $\beta$ is large and unreliable.

**Next:** [chapter 6.2](../02-characteristic-curves/lesson.m.md) draws the whole behaviour.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on bipolar transistors.
