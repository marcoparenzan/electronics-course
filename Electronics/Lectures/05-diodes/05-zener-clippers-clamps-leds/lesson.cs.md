# 5.5 Zener, clippers, clamps, LEDs

**Question.** How do we hold a voltage still, cut it off, shift it, or make light with a diode?

**You need:** [chapter 5.4](../04-rectifiers/lesson.m.md). **You get:** four small circuits and the estimate behind each.

## The circuits

| Symbol | Meaning | Value |
|---|---|---|
| $V_Z$ | breakdown (Zener) voltage | 5.1 V |
| $R_S$ | series resistor of the regulator | 220 Ω |
| $R_L$ | load | 1 kΩ |
| $V_F$ | forward voltage of the LED | about 1.9 V |

```ndsharp
Schematic("Zener regulator",
    "vsource 0,3 0,0 @left V",
    "resistor 0,3 3,3 R_S",
    "zener 3,0 3,3 D_Z",
    "resistor 5,3 5,0 R_L",
    "wire 3,3 5,3",
    "wire 0,0 5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

```ndsharp
Schematic("An LED and its resistor",
    "vsource 0,3 0,0 @left V",
    "resistor 0,3 3,3 R",
    "led 3,3 3,0 D",
    "wire 3,0 0,0");
```

![Figure 2](lesson.cs_images/cell-003-1.svg)

## Equations

### Zener

In breakdown the voltage stays near $V_Z$ whatever the current. The resistor sets the total current and the load takes its share:

$$I_Z = \frac{V - V_Z}{R_S} - \frac{V_Z}{R_L} \tag{1}$$

Regulation is lost when $I_Z$ would be negative, that is below

$$V_{min} = V_Z\left(1 + \frac{R_S}{R_L}\right) \tag{2}$$

### LED

$$R = \frac{V - V_F}{I} \tag{3}$$

### Clipper

Two diodes back to back across the output conduct beyond about $\pm 0.6$ V: the output cannot exceed it.

### Clamp

A capacitor in series and a diode to ground: the capacitor charges once to the negative peak, and from then on the whole signal rides above $-V_D$:

$$v_{out} \approx v_{in} + \hat V - V_D \tag{4}$$

## Compute

### The regulator, over a range of supplies

```ndsharp
double VZ = 5.1, RS = 220, RL = 1e3;
var V = Linspace(3, 12, 91);
var vout = Zeros(V.Length);
var iz = Zeros(V.Length);
for (int k = 0; k < V.Length; k++)
{
    var s = CircuitDc($"V1 a 0 {V[k]:G6}", "R1 a z 220", "D1 0 z bv=5.1 ibv=5m", "R2 z 0 1k");
    vout[k] = s.NodeVoltages["z"];
    iz[k] = -s.Parts["D1"].Current;
}
NewFigure();
Plot(V, vout, Blue, 2, label: "output");
Plot(V, V.Map(v => v * RL / (RS + RL)), Orange, style: ":", label: "divider alone");
XLabel("supply (V)"); YLabel("output (V)"); Title("Zener regulator"); Legend("lower right");
ShowFigure();
var at8 = vout[Find(V, v => v >= 8)[0]];
Console.WriteLine($"from 8 V to 12 V the output moves by {1000*(vout[^1] - at8):F0} mV");
```

![Figure 3](lesson.cs_images/cell-006-1.png)

```text
from 8 V to 12 V the output moves by 30 mV
```

### LED, clipper, clamp

```ndsharp
var Vt = 8.617333262e-5 * 300;
var r = CircuitDc("V1 a 0 5", "R1 a d 330", "D1 d 0 is=1e-18 n=2");
double vf = r.NodeVoltages["d"], il = r.Parts["D1"].Current;
Console.WriteLine($"LED: {vf:F2} V, {1000*il:F1} mA with 330 ohm");

var clip = CircuitTran(new[] { "V1 a 0 sin(0,5,1k)", "R1 a o 1k", "D1 o 0", "D2 0 o" }, 2e-6, 2e-3);
var clamp = CircuitTran(new[] { "V1 a 0 sin(0,5,1k)", "C1 a o 1u", "D1 0 o", "R1 o 0 100k" }, 2e-6, 5e-3);
var vc = clip.NodeVoltages["o"];
var vk = clamp.NodeVoltages["o"];
```

```text
LED: 1.90 V, 9.4 mA with 330 ohm
```

```ndsharp
NewFigure(6.2, 6.2);
Subplot(2, 1, 1);
Plot(clip.Time.Map(t => 1000 * t), clip.Time.Map(t => 5 * Sin(2 * PI * 1000 * t)), Orange);
Plot(clip.Time.Map(t => 1000 * t), vc, Blue, 2); YLabel("clipper (V)"); Title("Clipper above, clamp below");
Subplot(2, 1, 2);
Plot(clamp.Time.Map(t => 1000 * t), clamp.Time.Map(t => 5 * Sin(2 * PI * 1000 * t)), Orange);
Plot(clamp.Time.Map(t => 1000 * t), vk, Blue, 2); YLabel("clamp (V)"); XLabel("time (ms)");
ShowFigure();
```

![Figure 4](lesson.cs_images/cell-009-1.png)

## Check

Each simulated result against its estimate.

```ndsharp
var k9 = Find(V, v => v >= 9)[0];
Check(Abs(iz[k9] - ((V[k9] - vout[k9]) / RS - vout[k9] / RL)) < 1e-9, "(1)");
Check(Abs(vout[^1] - VZ) < 0.1, "zener voltage");
Check(Abs(vout[0] - V[0] * RL / (RS + RL)) < 1e-3, "below (2) it is a divider");
Check(Abs(il - (5 - vf) / 330) < 1e-9, "(3)");
Check(Abs(il - 1e-18 * (Exp(vf / (2 * Vt)) - 1)) < 1e-7, "LED law");
Check(Abs(vc).Max() < 0.8, "clip");
var late = Find(clamp.Time, t => t > 3e-3);
double low = vk.At(late).Min(), high = vk.At(late).Max();
Check(-0.8 < low && low < -0.3 && Abs(high - low - 10) < 0.2, "clamp");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A Zener in breakdown holds 5.1 V; diodes back to back limit a signal to about ±0.65 V; a capacitor and one diode move a signal upwards; an LED needs only a resistor chosen from (3).

## Limits

- **A Zener regulator wastes current** also with no load; see chapter 5.7.
- **The Zener voltage depends on temperature and current.**
- **LEDs of different colours** have different $V_F$; never connect one straight to a supply.

## Exercises

1. Lowest supply for regulation with our values?
2. Resistor for 5 mA in the LED from 12 V?
3. Power in the Zener at 12 V with no load?

### Solutions

```ndsharp
Console.WriteLine($"1.  {VZ*(1 + RS/RL):F2} V");
Console.WriteLine($"2.  about {(12 - vf)/5e-3:F0} ohm");
Console.WriteLine($"3.  {1000*VZ*(12 - VZ)/RS:F0} mW");
```

```text
1.  6.22 V
2.  about 2020 ohm
3.  160 mW
```

## Summary

- Breakdown gives a reference voltage.
- Forward conduction limits and clamps.
- An LED is set by its series resistor.

**Next:** [chapter 5.6](../06-small-signals/lesson.m.md) treats a diode as a resistor, for small changes.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on diode circuits.
