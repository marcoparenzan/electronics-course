# 7.4 The emitter follower

**Question.** What use is an amplifier with a gain of one?

**You need:** [chapter 7.1](../01-what-an-amplifier-is/lesson.m.md) and [chapter 7.3](../03-emitter-degeneration/lesson.m.md). **You get:** a buffer: high input resistance, low output resistance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_E$ | emitter resistor | 2.2 kΩ |
| $R_s$ | source | 10 kΩ |
| $\beta$ | | 150 |

```ndsharp
Schematic("Common collector: in at the base, out at the emitter",
    "wire 0,4 3,4",
    "resistor 0,2 2,2 R_s",
    "npn 3,2",
    "wire 3,3 3,4",
    "resistor 3,1 3,-0.5 R_E");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The emitter follows the base one $v_{BE}$ below. With $g_m R_E \gg 1$:

$$A_v = \frac{g_m R_E}{1 + g_m R_E} \approx 1 \tag{1}$$

Seen from the source, the emitter resistance is multiplied by $\beta+1$; seen from the output, the source resistance is **divided** by it:

$$R_{ib} = r_\pi + (\beta+1)R_E, \qquad R_{out} = R_E \parallel \frac{r_\pi + R_s'}{\beta+1} \tag{2}$$

where $R_s'$ is the source in parallel with the bias resistors.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string[] Stage(params string[] extra) => new[] { "V1 v 0 12", "R1 v b 100k", "R2 b 0 100k", "R3 e 0 2.2k", "Q1 v b e npn bf=150" }.Concat(extra).ToArray();

var bias = CircuitDc(Stage());
var ie = bias.NodeVoltages["e"] / 2.2e3;
var gm = ie * 150/151 / Vt;
var rpi = 150 / gm;
var Rsp = 1 / (1/10e3 + 1/100e3 + 1/100e3);
var Ri = 1 / (2/100e3 + 1/(rpi + 151*2.2e3));
var Ro = 1 / (1/2.2e3 + 151/(rpi + Rsp));
Console.WriteLine($"IE = {1e3*ie:F2} mA;  Rin = {Ri/1e3:F1} kohm;  Rout = {Ro:F0} ohm");
```

```text
IE = 2.10 mA;  Rin = 43.5 kohm;  Rout = 65 ohm
```

### Measured with test sources

Gain from a source with no resistance, input current for $R_{in}$, and 1 A of test current into the output for $R_{out}$.

```ndsharp
var a = CircuitAc(Stage("V2 s 0 ac(1,0)", "C1 s b 100u"), 1e3);
var Av = a.NodeVoltages["e"][0].Real;
var Rin = 1 / a.Currents["V2"][0].Magnitude;
var o = CircuitAc(Stage("V2 s 0 0", "R5 s x 10k", "C1 x b 100u", "I1 0 e ac(1,0)"), 1e3);
var Rout = o.NodeVoltages["e"][0].Magnitude;
Console.WriteLine($"gain {Av:F4},  Rin {Rin/1e3:F1} kohm,  Rout {Rout:F1} ohm");
```

```text
gain 0.9944,  Rin 43.5 kohm,  Rout 65.5 ohm
```

```ndsharp
var RL = Logspace(1, 5, 200);
NewFigure();
Semilogx(RL, RL.Map(x => Av*x/(x + Rout)), Blue, 2, label: "through the follower");
Semilogx(RL, RL.Map(x => x/(x + 10e3)), Orange, 2, label: "source alone");
Legend("upper left"); XLabel("load (ohm)"); YLabel("fraction of the signal"); Title("What a buffer buys");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-009-1.png)

## Check

Measured values against (1) and (2).

```ndsharp
Check(Abs(Av - gm*2.2e3/(1 + gm*2.2e3)) < 2e-3, "(1)");
Check(Abs(Rin/Ri - 1) < 0.03, "Rin");
Check(Abs(Rout/Ro - 1) < 0.03, "Rout");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

It draws little from the source and gives much to the load: here a 10 kΩ source drives a load as if it were about 65 Ω.

## Limits

- **It cannot pull down hard**: only $R_E$ discharges a capacitive load (chapter 8.8).
- **Offset of 0.65 V** between input and output.
- With capacitive loads a follower can oscillate.

## Exercises

1. $R_{out}$ from a source of 0 Ω?
2. Signal left at a 100 Ω load, with and without follower?
3. Why do the bias resistors limit $R_{in}$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1/(1/2.2e3 + 151/rpi):F1} ohm");
Console.WriteLine($"2.  {Av*100/(100 + Rout):F2} against {100.0/10100:F3}");
Console.WriteLine($"3.  they are in parallel with the large resistance of the base: {50:F0} kohm at most");
```

```text
1.  12.2 ohm
2.  0.60 against 0.010
3.  they are in parallel with the large resistance of the base: 50 kohm at most
```

## Summary

- Gain 1, current gain about $\beta$.
- $R_{out}$ is the source resistance divided by $\beta+1$, plus $1/g_m$.

**Next:** [chapter 7.5](../05-common-base-and-cascode/lesson.m.md) grounds the base instead.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
