# 15.16 Heat

**Question.** Which heat sink keeps the junction below 125 degrees?

**You need:** [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) and [chapter 15.2](../02-real-switches/lesson.m.md). **You get:** the thermal circuit, steady state and pulses.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $P$ | loss | 25 W |
| $R_{jc}, R_{cs}$ | junction-case, case-sink | 0.8, 0.3 K/W |
| $C_j, C_s$ | heat capacities | 0.05, 150 J/K |
| $T_a$ | ambient | 40 °C |

```ndsharp
Schematic("Heat flow as a current, temperature as a voltage",
    "isource 0,0 0,2 P",
    "wire 0,2 2,2",
    "capacitor 2,2 2,0 C_j",
    "resistor 2,2 4,2 R_{jc}",
    "resistor 4,2 6,2 R_{cs}",
    "capacitor 6,2 6,0 C_s",
    "wire 6,2 8.5,2",
    "resistor 8.5,2 8.5,0 R_{sa}",
    "wire 0,0 8.5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Heat flows from hot to cold like current from high to low potential:

| thermal | electrical |
|---|---|
| power $P$ (W) | current |
| temperature (K) | voltage |
| $R_{th}$ (K/W), $C_{th}$ (J/K) | resistance, capacitance |

In steady state the resistances add:

$$T_j = T_a + P(R_{jc} + R_{cs} + R_{sa}) \quad\Rightarrow\quad R_{sa} \le \frac{T_{max} - T_a}{P} - R_{jc} - R_{cs} \tag{1}$$

For short pulses the capacitances absorb the energy and the junction rises much less than the steady value.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double P = 25, Rjc = 0.8, Rcs = 0.3, Cj = 0.05, Cs = 150, Ta = 40;
var RsaMax = (125 - Ta)/P - Rjc - Rcs;
Console.WriteLine($"RsaMax = {RsaMax:F4}");
var Rsa = 2.0;
var Tj = Ta + P*(Rjc + Rcs + Rsa);
Console.WriteLine($"Tj = {Tj:F4}");
```

```text
RsaMax = 2.3000
Tj = 117.5000
```

```ndsharp
string[] net = [$"I1 0 j {P:G6}", $"C1 j 0 {Cj:G6}", $"R1 j c {Rjc:G6}", $"R2 c s {Rcs:G6}", $"C2 s 0 {Cs:G6}", $"R3 s 0 {Rsa:G6}"];
var r = CircuitTran(net, 0.02, 1800);
var jn = r.NodeVoltages["j"].Map(v => Ta + v);
var sk = r.NodeVoltages["s"].Map(v => Ta + v);
NewFigure();
Semilogx(r.Time[1..], jn[1..], Orange, 2, label: "junction"); Semilogx(r.Time[1..], sk[1..], Blue, 2, label: "sink");
XLabel("time (s)"); YLabel("temperature (C)"); Title("Switching on: the junction in milliseconds, the sink in minutes"); Legend("upper left");
ShowFigure();
var final = jn[^1];
Console.WriteLine($"final = {final:F4}");
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```text
final = 117.3758
```

### A pulse of power

```ndsharp
var pulse = CircuitTran(new[] { "I1 0 j pulse(0,200,0.01,0.01,0.2)", "C1 j 0 0.05", "R1 j c 0.8", "R2 c s 0.3", "C2 s 0 150", "R3 s 0 2" }, 1e-4, 0.1);
var jp = pulse.NodeVoltages["j"];
NewFigure();
Plot(pulse.Time.Map(v => 1e3*v), jp, Orange, 2); XLabel("time (ms)"); YLabel("junction rise (K)"); Title("200 W for 10 ms");
ShowFigure();
var peak = jp.Max();
Console.WriteLine($"peak = {peak:F4}");
var steadyWouldBe = 200*(0.8 + 0.3 + 2);
Console.WriteLine($"steadyWouldBe = {steadyWouldBe:G6}");
```

![Figure 3](lesson.cs_images/cell-009-1.png)

```text
peak = 36.5412
steadyWouldBe = 620
```

## Check

The simulation reaches the temperature of (1), and a short pulse stays far below its steady value.

```ndsharp
Check(Abs(final - Tj) < 0.5, "(1)");
Check(Tj < 125 && Rsa < RsaMax, "design");
Check(peak < steadyWouldBe/4, "pulse");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

One with $R_{sa}$ below 2.3 K/W: with 2 K/W the junction settles near 118 °C.

## Limits

- **Real parts** give a transient impedance curve instead of one capacitance.
- Ambient inside an enclosure is higher than in the room.

## Exercises

1. Without any heat sink ($R_{ja} = 62$ K/W)?
2. Power allowed with $R_{sa} = 2$ K/W at 25 °C ambient?
3. Time constant of the sink?

### Solutions

```ndsharp
Console.WriteLine($"1.  {Ta + P*62:F0} C: destroyed");
Console.WriteLine($"2.  {(125 - 25)/(Rjc + Rcs + Rsa):F0} W");
Console.WriteLine($"3.  about {Rsa*Cs:F0} s");
```

```text
1.  1590 C: destroyed
2.  32 W
3.  about 300 s
```

## Summary

- Thermal Ohm's law; capacitances for pulses.

**Next:** part 16, photovoltaic systems.

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
