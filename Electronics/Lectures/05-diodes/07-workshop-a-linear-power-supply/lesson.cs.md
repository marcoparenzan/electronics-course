# 5.7 Workshop: a linear power supply

**Question.** From a 12 V transformer we want a steady 9 V at 100 mA. What must each part stand, and where does the power go?

**You need:** [chapter 5.4](../04-rectifiers/lesson.m.md) and [chapter 5.5](../05-zener-clippers-clamps-leds/lesson.m.md). **You get:** a complete supply, its ripple and its power budget.

## The circuit

Transformer (a sine of 17 V amplitude with 1 Ω), bridge, capacitor, Zener reference, and a transistor that follows the reference. The transistor is the subject of part 6; here we only need two facts: its emitter sits about 0.7 V below its base (a little more at large current), and the base takes about one hundredth of the load current.

| Symbol | Meaning | Value |
|---|---|---|
| $C$ | reservoir | 2200 µF |
| $R_Z$ | feeds the Zener | 470 Ω |
| $V_Z$ | Zener voltage | 9.8 V |
| $R_L$ | load | 91 Ω |

```ndsharp
Schematic("Regulator: reference and follower",
    "vsource 0,4 0,-0.5 @left v_{raw}",
    "wire 0,4 6,4",
    "resistor 3,4 3,2 @left R_Z",
    "zener 3,-0.5 3,2 D_Z",
    "wire 3,2 5,2",
    "npn 6,2",
    "wire 6,3 6,4",
    "wire 6,1 8,1",
    "resistor 8,1 8,-0.5 R_L",
    "wire 0,-0.5 8,-0.5");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Design, stage by stage

The raw voltage has peaks near $\hat V - 2V_D$ and a ripple

$$\Delta V \approx \frac{I}{2fC} \tag{1}$$

The output is

$$V_{out} \approx V_Z - V_{BE} \tag{2}$$

and it holds only while the raw voltage stays above $V_{out}$ by a margin, at its **lowest** point.

### Power

$$P_{out} = V_{out} I_L, \qquad P_T \approx (\overline V_{raw} - V_{out})\,I_L, \qquad \eta = \frac{P_{out}}{P_{in}} \tag{3}$$

A linear regulator burns the voltage it does not deliver.

## Compute

The whole circuit in time, 0.2 s.

```ndsharp
string[] net = { "V1 s b sin(0,17,50)", "R9 s a 1", "D1 a p", "D2 b p", "D3 0 a", "D4 0 b", "C1 p 0 2200u",
                 "R1 p z 470", "D5 0 z bv=9.8 ibv=10m", "Q1 p z o npn bf=100", "R2 o 0 91" };
var r = CircuitTran(net, 5e-5, 0.2);
var raw = r.NodeVoltages["p"];
var vz = r.NodeVoltages["z"];
var vo = r.NodeVoltages["o"];
var late = Find(r.Time, t => t > 0.18);             // one period, steady state
Console.WriteLine($"raw {raw.At(late).Min():F2} to {raw.At(late).Max():F2} V;  zener {vz.At(late).Average():F2} V;  " +
                  $"output {vo.At(late).Average():F3} V with {1000*(vo.At(late).Max() - vo.At(late).Min()):F1} mV of ripple");
```

```text
raw 14.34 to 14.73 V;  zener 9.80 V;  output 9.024 V with 2.3 mV of ripple
```

```ndsharp
var ms = r.Time.Map(t => 1000 * t);
NewFigure();
Plot(ms, raw, Orange, label: "raw");
Plot(ms, vz, "#8c8c8c", label: "reference");
Plot(ms, vo, Blue, 2, label: "output");
Legend("lower right"); XLabel("time (ms)"); YLabel("V"); Title("Three stages of the supply");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

### The power budget

For each two-terminal part the power is the mean of $v\,i$. For the transistor it is $v_{CE} i_C + v_{BE} i_B$.

```ndsharp
var iz = r.Currents["D5"];                          // anode to cathode: negative in breakdown
var ic = r.Currents["Q1"];
var ib = r.Currents["R1"].Map(iz, (a, b) => a + b); // what the resistor gives minus what the zener takes

double[] PowerOf(string name) => r.Voltages[name].Map(r.Currents[name], (a, b) => a * b);

string[] names = { "R2", "R1", "D5", "D1", "D2", "D3", "D4", "R9", "C1" };
var P = names.Map(name => PowerOf(name).At(late).Average());
var wt = Arange(raw.Length).Map(k => (raw[(int)k] - vo[(int)k]) * ic[(int)k] + (vz[(int)k] - vo[(int)k]) * ib[(int)k]);
var Ptr = wt.At(late).Average();
var Pin = -PowerOf("V1").At(late).Average();
Console.WriteLine($"load             {P[0]:F3} W\ntransistor       {Ptr:F3} W\nzener resistor   {P[1]:F3} W\nzener            {P[2]:F3} W");
Console.WriteLine($"bridge           {P[3..7].Sum():F3} W\nwinding          {P[7]:F3} W");
var total = P.Sum() + Ptr;
Console.WriteLine($"sum              {total:F3} W;  source {Pin:F3} W;  efficiency {100*P[0]/Pin:F0}%");
```

```text
load             0.895 W
transistor       0.542 W
zener resistor   0.048 W
zener            0.089 W
bridge           0.177 W
winding          0.067 W
sum              1.814 W;  source 1.814 W;  efficiency 49%
```

## Check

**Energy:** the source gives what the parts take (the capacitor gives back what it receives in a period). **Ripple:** against (1). **Output:** against (2).

```ndsharp
Check(Abs(total / Pin - 1) < 0.02, "energy");
var load = vo.At(late).Average() / 91;
var estimate = load / (2 * 50 * 2200e-6);
Check(raw.At(late).Max() - raw.At(late).Min() < 1.2 * estimate, "ripple");
var vbe = vz.At(late).Average() - vo.At(late).Average();
Check(0.6 < vbe && vbe < 0.85, "(2)");
Check(raw.At(late).Min() - vo.At(late).Average() > 2, "headroom");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

About 9 V with millivolts of ripple from a raw voltage that moves by about half a volt. The transistor burns several hundred milliwatts and needs a package that can shed them; the diodes carry pulses of many times the load current; the capacitor must be rated above 17 V: take 25 V.

## Limits

- **No current limit**: a short circuit destroys the transistor.
- **The output drops a little with load**, because of $V_{BE}$ and the Zener slope. Feedback fixes it (chapter 9.2).
- **Mains tolerance**: at −10% the headroom shrinks; check the lowest case.
- **Mains wiring** is dangerous: use a certified adapter or transformer.

## Exercises

1. Raw voltage headroom at the lowest point?
2. Transistor power if the load draws 200 mA, roughly?
3. Why not take the output directly from the Zener?

### Solutions

```ndsharp
Console.WriteLine($"1.  {raw.At(late).Min() - vo.At(late).Average():F1} V");
Console.WriteLine($"2.  about {2*Ptr:F1} W");
Console.WriteLine("3.  the Zener would have to stand the whole load current when the load is removed, and R_Z would need to carry it");
```

```text
1.  5.3 V
2.  about 1.1 W
3.  the Zener would have to stand the whole load current when the load is removed, and R_Z would need to carry it
```

## Summary

- Transformer, bridge, capacitor, reference, follower.
- Design for the lowest raw voltage and the hottest part.
- A linear supply is quiet and inefficient; part 15 does the opposite trade.

**End of part 5.** Part 6 is about transistors.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on power supplies.
