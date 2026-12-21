# 7.2 Common emitter

**Question.** How much does the four-resistor stage of chapter 6.4 amplify, and how large a signal can it deliver?

**You need:** [chapter 6.4](../../06-transistors/04-biasing/lesson.m.md) and [chapter 6.8](../../06-transistors/08-small-signal-models/lesson.m.md). **You get:** gain, input and output resistance and output swing of the basic voltage amplifier.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{CC}$ | supply | 12 V |
| $R_1, R_2, R_C, R_E$ | bias | 47 k, 10 k, 4.7 k, 1 kΩ |
| $R_s, R_L$ | source, load | 600 Ω, 47 kΩ |
| $\beta$ | | 150 |

```ndsharp
Schematic("Common-emitter stage with bypassed emitter resistor",
    "vsource 0,5 0,0 @left V_{CC}",
    "wire 0,5 6,5",
    "resistor 4,5 4,2.5 @left R_1",
    "resistor 4,2.5 4,0 @left R_2",
    "capacitor 2,2.5 4,2.5 C_1",
    "acsource 2,2.5 2,0 @left v_s",
    "wire 4,2.5 5,2.5",
    "npn 6,2.5",
    "resistor 6,5 6,3.5 R_C",
    "resistor 6,1.5 6,0 @left R_E",
    "wire 6,1.5 7.5,1.5",
    "capacitor 7.5,1.5 7.5,0 C_E",
    "capacitor 6,3.5 8.5,3.5 C_2",
    "resistor 8.5,3.5 8.5,0 R_L",
    "wire 0,0 8.5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The capacitors are open for the bias and short for the signal. $C_E$ grounds the emitter for the signal while $R_E$ still stabilises the bias.

$$A_v = -g_m\,(R_C \parallel R_L), \qquad R_{in} = R_1\parallel R_2 \parallel r_\pi, \qquad R_{out} = R_C \tag{1}$$

Minus: the output falls when the input rises. From the source, multiply by $R_{in}/(R_{in}+R_s)$.

The collector can move up until the transistor cuts off, about $I_C (R_C\parallel R_L)$ above the operating point, and down until it saturates, about $V_{CE} - 0.2$ V.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string[] Ce(params string[] extra) => new[] { "V1 v 0 12", "R1 v b 47k", "R2 b 0 10k", "R3 v c 4.7k", "Q1 c b e npn bf=150" }.Concat(extra).ToArray();

var bias = CircuitDc(Ce("R4 e 0 1k"));
var ic = bias.Parts["Q1"].Current;
double vc = bias.NodeVoltages["c"], ve = bias.NodeVoltages["e"], vb = bias.NodeVoltages["b"];
var gm = ic / Vt;
var rpi = 150 / gm;
var Rin = 1 / (1/47e3 + 1/10e3 + 1/rpi);
var Av = -gm / (1/4.7e3 + 1/47e3);
Console.WriteLine($"IC = {1e3*ic:F2} mA, VCE = {vc - ve:F2} V, gm = {1e3*gm:F1} mA/V");
Console.WriteLine($"Av = {Av:F0}, from the source {Av*Rin/(Rin + 600):F0}, Rin = {Rin/1e3:F2} kohm");
Console.WriteLine($"swing: up {ic/(1/4.7e3 + 1/47e3):F1} V, down {vc - ve - 0.2:F1} V");
```

```text
IC = 1.36 mA, VCE = 4.25 V, gm = 52.6 mA/V
Av = -225, from the source -175, Rin = 2.12 kohm
swing: up 5.8 V, down 4.0 V
```

### A real signal, in time

The capacitors start at their bias voltages. 5 mV at 1 kHz.

```ndsharp
var net = Ce("R4 e 0 1k", $"C3 e 0 1000u ic={ve:G9}", "V2 s 0 sin(0,5m,1k)", "R5 s x 600",
             $"C1 x b 100u ic={-vb:G9}", $"C2 c o 100u ic={vc:G9}", "R6 o 0 47k");
var t = CircuitTran(net, 2e-6, 3e-3);
var o = t.NodeVoltages["o"];
var s = t.NodeVoltages["s"];
var ms = t.Time.Map(x => 1e3 * x);
NewFigure(6.2, 5.6);
Subplot(2, 1, 1); Plot(ms, s.Map(x => 1e3 * x), Orange, 2); YLabel("input (mV)"); Title("Inverted and much larger");
Subplot(2, 1, 2); Plot(ms, o, Blue, 2); YLabel("output (V)"); XLabel("time (ms)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

## Check

Small-signal analysis of the whole circuit against (1); the simulated amplitude against the gain.

```ndsharp
var ac = CircuitAc(Ce("R4 e 0 1k", "C3 e 0 10000u", "V2 s 0 ac(1,0)", "R5 s x 600", "C1 x b 100u", "C2 c o 100u", "R6 o 0 47k"), 1e3);
var G = ac.NodeVoltages["o"][0].Real;
Console.WriteLine($"solver gain {G:F1}");
Check(Abs(G / (Av*Rin/(Rin + 600)) - 1) < 0.02, "(1)");
var late = Find(t.Time, x => x > 2e-3);
Check(Abs((o.At(late).Max() - o.At(late).Min()) / 10e-3 / Abs(G) - 1) < 0.05, "time domain");
Console.WriteLine("all checks passed");
```

```text
solver gain -175.0
all checks passed
```

### Answer

A gain of about 175 from the source and a swing of a few volts, for only a few tens of millivolts at the input.

## Limits

- **The gain follows $I_C$ and temperature**, and the wave is already a little unsymmetrical (chapter 7.7).
- **Early effect** puts $r_o$ in parallel with $R_C$.
- **At high and low frequencies** the gain falls (part 8).

## Exercises

1. $A_v$ without load?
2. Largest input amplitude before the output clips?
3. $R_{in}$ if $\beta$ were 400?

### Solutions

```ndsharp
Console.WriteLine($"1.  {-gm*4.7e3:F0}");
Console.WriteLine($"2.  about {1e3*Min(ic/(1/4.7e3 + 1/47e3), vc - ve - 0.2)/Abs(G):F0} mV (and very distorted)");
Console.WriteLine($"3.  {1/(1/47e3 + 1/10e3 + gm/400)/1e3:F2} kohm");
```

```text
1.  -247
2.  about 23 mV (and very distorted)
3.  3.96 kohm
```

## Summary

- Gain $-g_m(R_C\parallel R_L)$, set by the bias current.
- Input resistance is modest.

**Next:** [chapter 7.3](../03-emitter-degeneration/lesson.m.md) trades gain for predictability.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
