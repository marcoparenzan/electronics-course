# 12.2 Gates from transistors

**Question.** What limits how fast a CMOS gate switches, and what does switching cost?

**You need:** [chapter 6.6](../../06-transistors/06-the-mosfet/lesson.m.md) and [chapter 12.1](../01-boolean-algebra-and-gates/lesson.m.md). **You get:** the CMOS inverter and NAND in the simulator: noise margins, delay, power.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{DD}$ | supply | 3.3 V |
| $k, V_t$ | both transistor types | 1 mA/V², 0.7 V |
| $C_L$ | load | 1 pF |

```ndsharp
Schematic("CMOS NAND: p-channel in parallel, n-channel in series",
    "wire 1,6 7,6",
    "text 0.5,6 V_{DD}",
    "pmos 2,5",
    "pmos 6,5 @mirror",
    "wire 2,4 6,4",
    "wire 4,4 4,3.5",
    "nmos 4,2.5",
    "nmos 4,0.5",
    "terminal 1,5 @left a",
    "terminal 7,5 @right b",
    "terminal 3,2.5 @left a",
    "terminal 3,0.5 @left b",
    "ground 4,-0.5",
    "wire 6,4 7.5,4",
    "terminal 7.5,4 @right y");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

An n-channel MOSFET conducts when its gate is high, a p-channel one when its gate is low. In CMOS one network pulls the output up and the complementary one pulls it down; at rest one of the two is off, and **no current flows**.

Switching charges and discharges the load. Each cycle takes $C_LV_{DD}$ of charge from the supply, so

$$P = C_L V_{DD}^2 f \tag{1}$$

A transistor in saturation delivers $I \approx \frac k2 (V_{DD}-V_t)^2$, so the delay to half swing is about

$$t_d \approx \frac{C_L V_{DD}/2}{I} \tag{2}$$

The **noise margins** are read where the transfer curve has slope $-1$: $NM_L = V_{IL} - V_{OL}$, $NM_H = V_{OH} - V_{IH}$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double VDD = 3.3, k = 1e-3, Vth = 0.7, CL = 1e-12;

string[] Inv(string source) => new[] { "V1 dd 0 3.3", source, "M1 o i 0 nmos k=1m vt=0.7 lambda=0.02", "M2 o i dd pmos k=1m vt=0.7 lambda=0.02" };

var vi = Linspace(0, VDD, 331);
var vo = vi.Map(v => CircuitDc(Inv($"V2 i 0 {v:G6}")).NodeVoltages["o"]);
var slope = Diff(vo).Map(Diff(vi), (p, q) => p/q);
var steep = Find(slope, x => x < -1);
double VIL = vi[steep[0]], VIH = vi[steep[^1] + 1];
var NML = VIL - vo[^1];
Console.WriteLine($"NML = {NML:F4}");
var NMH = vo[0] - VIH;
Console.WriteLine($"NMH = {NMH:F4}");
```

```text
NML = 1.4000
NMH = 1.4000
```

```ndsharp
NewFigure();
Plot(vi, vo, Blue, 2);
Plot(new[] { VIL, VIL }, new[] { 0, VDD }, Orange, style: "--"); Plot(new[] { VIH, VIH }, new[] { 0, VDD }, Orange, style: "--");
XLabel("input (V)"); YLabel("output (V)"); Title("Transfer curve of the inverter");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### Delay and energy

```ndsharp
var t = CircuitTran(Inv("V2 i 0 pulse(0,3.3,5n,10n,20n)").Concat(new[] { "C1 o 0 1p", "M9 0 0 0 nmos" }).ToArray(), 0.02e-9, 45e-9);
var o = t.NodeVoltages["o"];
var i = t.NodeVoltages["i"];
```

```ndsharp
var ns = t.Time.Map(x => 1e9*x);
NewFigure();
Plot(ns, i, "#8c8c8c", label: "input");
Plot(ns, o, Blue, 2, label: "output");
Legend(); XLabel("time (ns)"); YLabel("V"); Title("The output follows with a delay");
ShowFigure();
var k1 = Find(i.Length, m => t.Time[m] > 25e-9 && i[m] < VDD/2)[0];
var k2 = Find(o.Length, m => t.Time[m] > t.Time[k1] && o[m] > VDD/2)[0];
var tdRise = t.Time[k2] - t.Time[k1];
Console.WriteLine($"tdRise = {tdRise:0.0000e+00}");
var estimate = CL*VDD/2/(k/2*Pow(VDD - Vth, 2));
Console.WriteLine($"estimate = {estimate:0.0000e+00}");
var sel = Find(t.Time, x => x >= 20e-9 && x < 40e-9);
var iv = t.Currents["V1"];
var energy = -VDD*Trapz(iv.At(sel), t.Time.At(sel));
Console.WriteLine($"energy = {energy:0.0000e+00}");
var cv2 = CL*VDD*VDD;
Console.WriteLine($"cv2 = {cv2:0.0000e+00}");
```

![Figure 3](lesson.cs_images/cell-010-1.png)

```text
tdRise = 4.8000e-10
estimate = 4.8817e-10
energy = 1.0890e-11
cv2 = 1.0890e-11
```

### The NAND

```ndsharp
var y = new double[2][] { new double[2], new double[2] };
for (int a = 0; a < 2; a++)
    for (int b = 0; b < 2; b++)
    {
        var d = CircuitDc("V1 dd 0 3.3", $"V2 a 0 {VDD*a:G6}", $"V3 b 0 {VDD*b:G6}",
                          "M1 y a x nmos k=1m vt=0.7", "M2 x b 0 nmos k=1m vt=0.7", "M3 y a dd pmos k=1m vt=0.7", "M4 y b dd pmos k=1m vt=0.7");
        y[a][b] = d.NodeVoltages["y"];
    }
foreach (var row in y) Console.WriteLine(Show(row, "0.000e+00"));
```

```text
[3.300e+00 3.300e+00]
[3.300e+00 5.077e-09]
```

## Check

The truth table is that of NAND, the measured energy per cycle is $C_LV^2$, and the delay is of the order of (2).

```ndsharp
Check(y[0][0] > VDD/2 && y[0][1] > VDD/2 && y[1][0] > VDD/2 && !(y[1][1] > VDD/2), "NAND");
Check(Abs(energy/cv2 - 1) < 0.1, "(1)");
Check(tdRise/estimate > 0.6 && tdRise/estimate < 1.8, "(2)");
Check(NML > 0.8 && NMH > 0.8, "margins");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The current of the transistors against the capacitance to be charged; and every cycle costs $C_LV_{DD}^2$ whatever the speed.

## Limits

- **Square-law model**, no transistor capacitances except the load: real short-channel devices differ.
- Leakage, ignored here, matters in modern processes.

## Exercises

1. Power of $10^6$ such nodes switching at 100 MHz?
2. Same at $V_{DD}$ = 1.8 V?
3. Why is a NAND preferred to a NOR in CMOS?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e6*cv2*1e8:F2} W");
Console.WriteLine($"2.  {1e6*CL*1.8*1.8*1e8:F2} W");
Console.WriteLine("3.  its series transistors are the n-channel ones, which have the higher mobility");
```

```text
1.  1089.00 W
2.  324.00 W
3.  its series transistors are the n-channel ones, which have the higher mobility
```

## Summary

- No static current; $P = CV^2f$.
- Speed is current over capacitance.

**Next:** [chapter 12.3](../03-combinational-circuits/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
