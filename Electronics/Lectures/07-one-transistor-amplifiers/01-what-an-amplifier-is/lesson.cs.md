# 7.1 What an amplifier is

**Question.** An amplifier with a gain of 100 is placed between a microphone of 10 kΩ and a load of 8 Ω. Why does almost nothing come out?

**You need:** [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md) and [chapter 1.6](../../01-circuits-constant-in-time/06-linearity-superposition-controlled-sources/lesson.m.md). **You get:** gain, input and output resistance, and the four kinds of amplifier.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A$ | unloaded voltage gain | 100 |
| $R_{in}, R_{out}$ | the amplifier's resistances | 10 kΩ, 1 kΩ |
| $R_s, R_L$ | source and load | 10 kΩ, 8 Ω |

```ndsharp
Schematic("A voltage amplifier seen from outside",
    "vsource 0,3 0,0 @left v_s",
    "resistor 0,3 3,3 R_s",
    "resistor 3,3 3,0 R_{in}",
    "vcontrolled 6,3 6,0 @left A v_i",
    "resistor 6,3 9,3 R_{out}",
    "resistor 9,3 9,0 R_L",
    "wire 0,0 9,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Three numbers describe an amplifier from outside: what it presents to the source, what it computes, and what it presents to the load. Two dividers appear:

$$\frac{v_o}{v_s} = \frac{R_{in}}{R_{in}+R_s}\; A\; \frac{R_L}{R_L + R_{out}} \tag{1}$$

| Kind | Input | Output | Ideal $R_{in}$ | Ideal $R_{out}$ |
|---|---|---|---|---|
| voltage | V | V | ∞ | 0 |
| current | I | I | 0 | ∞ |
| transconductance | V | I | ∞ | ∞ |
| transresistance | I | V | 0 | 0 |

A **buffer** has $A \approx 1$, large $R_{in}$ and small $R_{out}$: no voltage gain, but power gain.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double A = 100, Ri = 10e3, Ro = 1e3, Rs = 10e3;

double Gain(double RL) => Ri / (Ri + Rs) * A * RL / (RL + Ro);

Console.WriteLine($"into 8 ohm: {Gain(8):F3};  into 10 kohm: {Gain(10e3):F1}");
```

```text
into 8 ohm: 0.397;  into 10 kohm: 45.5
```

```ndsharp
var RL = Logspace(0, 6, 300);
NewFigure();
Semilogx(RL, RL.Map(x => Gain(x)), Blue, 2);
XLabel("load resistance (ohm)"); YLabel("overall gain"); Title("The gain you get depends on the load");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### With a buffer after it

A follower with a large input resistance and 0.1 Ω of output resistance.

```ndsharp
var withBuffer = Gain(1e6) * 8 / (8 + 0.1);
var powerGain = (withBuffer*withBuffer / 8) / (1 / (Rs + Ri));
Console.WriteLine($"with_buffer = {withBuffer:F4}");
Console.WriteLine($"power_gain = {powerGain:0.0000e+00}");
```

```text
with_buffer = 49.3334
power_gain = 6.0845e+06
```

## Check

Formula (1) against the circuit solver, with the controlled source `E`.

```ndsharp
var r = CircuitDc("V1 s 0 1", "R1 s i 10k", "R2 i 0 10k", "E1 x 0 i 0 100", "R3 x o 1k", "R4 o 0 8");
Check(Abs(r.NodeVoltages["o"] - Gain(8)) < 1e-12, "(1)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The two dividers: half the signal is lost at the input and 992 parts in 1000 at the output, leaving a gain of 0.4. A buffer restores it.

## Limits

- **Resistances become impedances** at high frequency.
- **The model is linear**: real amplifiers clip and distort (chapters 7.2, 7.7).

## Exercises

1. Gain with $R_L = R_{out}$ and a voltage source of zero resistance?
2. Which load takes the most power?
3. $R_{in}$ needed to lose under 1% of a 10 kΩ source?

### Solutions

```ndsharp
Console.WriteLine($"1.  {A/2:G6}");
Console.WriteLine($"2.  RL = Rout = {Ro:G6} ohm (maximum power transfer)");
Console.WriteLine($"3.  {99*Rs/1e3:F0} kohm");
```

```text
1.  50
2.  RL = Rout = 1000 ohm (maximum power transfer)
3.  990 kohm
```

## Summary

- Gain alone says little: $R_{in}$ and $R_{out}$ decide what is left.
- Buffers trade voltage gain for drive.

**Next:** [chapter 7.2](../02-common-emitter/lesson.m.md) builds a real one.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
