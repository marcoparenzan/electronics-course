# 6.7 MOSFET switch and the CMOS inverter

**Question.** Why does a chip with billions of transistors consume almost nothing when idle, and more the faster it runs?

**You need:** [chapter 6.6](../06-the-mosfet/lesson.m.md). **You get:** the CMOS inverter, its transfer curve and the switching power $CV^2f$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{DD}$ | supply | 5 V |
| $k, V_T$ | both transistors | 2 mA/V², 1 V |
| $C_L$ | load: the next gates | 1 nF |
| $f$ | switching frequency | 100 kHz |

```ndsharp
Schematic("CMOS inverter",
    "vsource 0,4 0,0 @left V_{DD}",
    "wire 0,4 5,4",
    "pmos 5,3",
    "nmos 5,1",
    "wire 4,1 4,3",
    "wire 3,2 4,2",
    "wire 5,2 6,2",
    "capacitor 6,2 6,0 C_L",
    "wire 0,0 6,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The p transistor pulls up when the input is low, the n transistor pulls down when it is high. In either steady state one of them is off: **no current flows from supply to ground**.

The threshold of the inverter, where input equals output, is $V_{DD}/2$ for matched transistors.

### Energy of one cycle

Charging $C_L$ takes charge $C V$ from the supply, energy $CV^2$; half stays in the capacitor and half is lost in the transistor. Discharging loses the stored half.

$$P = C_L V_{DD}^2 f \tag{1}$$

independent of the transistor resistance.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var vin = Linspace(0, 5, 201);
var vout = Zeros(vin.Length);
var i = Zeros(vin.Length);
for (int j = 0; j < vin.Length; j++)
{
    var s = CircuitDc("V1 v 0 5", $"V2 i 0 {vin[j]:G12}", "M1 o i v pmos k=2m vt=1 lambda=0.02", "M2 o i 0 nmos k=2m vt=1 lambda=0.02");
    vout[j] = s.NodeVoltages["o"];
    i[j] = s.Parts["M2"].Current;
}
NewFigure(6.2, 6);
Subplot(2, 1, 1);
Plot(vin, vout, Blue, 2); YLabel("output (V)"); Title("Transfer curve and supply current");
Subplot(2, 1, 2);
Plot(vin, i.Map(x => 1e3 * x), Orange, 2); YLabel("current (mA)"); XLabel("input (V)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

### In time

```ndsharp
double f = 100e3, CL = 1e-9;
var r = CircuitTran(new[] { "V1 v 0 5", "V2 i 0 pulse(0,5,0,5u,10u)", "M1 o i v pmos k=2m vt=1", "M2 o i 0 nmos k=2m vt=1", "C1 o 0 1n" }, 5e-9, 30e-6);
var o = r.NodeVoltages["o"];
var period = Find(r.Time, t => t > 10e-6 && t <= 20e-6);
var supply = r.Currents["V1"].Map(x => -x);
var P = 5 * supply.At(period).Average();
Console.WriteLine($"power from the supply {1e3*P:F3} mW;  C V^2 f = {1e3*CL*25*f:F3} mW");
NewFigure();
Plot(r.Time.Map(t => 1e6 * t), o, Blue, 2); XLabel("time (us)"); YLabel("output (V)"); Title("Driving 1 nF");
ShowFigure();
```

```text
power from the supply 2.500 mW;  C V^2 f = 2.500 mW
```

![Figure 3](lesson.cs_images/cell-008-1.png)

## Check

Symmetry of the curve, no static current, and (1).

```ndsharp
Check(Abs(vout[100] - 2.5) < 0.01, "midpoint");
Check(Abs(i[0]) < 1e-9 && Abs(i[^1]) < 1e-9, "static current");
Check(Enumerable.Range(0, vout.Length).Max(j => Abs(vout[j] + vout[vout.Length - 1 - j] - 5)) < 1e-3, "symmetry");
Check(Abs(P / (CL * 25 * f) - 1) < 0.03, "(1)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

At rest one transistor of each pair is off. Every change of state costs $CV^2$, so power grows with frequency, capacitance and the square of the supply: this is why logic voltages have fallen.

## Limits

- **Leakage** makes modern chips consume power even at rest.
- **Shoot-through** during the edge adds power with slow inputs.
- **Gate charge** of power MOSFETs must be supplied by the driver (chapter 15.4).

## Exercises

1. Power at 3.3 V instead of 5 V, all else equal?
2. Peak current in the middle of the curve from the square law?
3. $10^6$ gates of 2 fF at 1 V and 1 GHz, each switching one cycle in ten?

### Solutions

```ndsharp
Console.WriteLine($"1.  {Pow(3.3/5, 2):F2} of the power");
Console.WriteLine($"2.  {1e3*2e-3/2*Pow(2.5 - 1, 2)*(1 + 0.02*2.5):F2} mA");
Console.WriteLine($"3.  {1e6*2e-15*1*1e9*0.1:F1} W");
```

```text
1.  0.44 of the power
2.  2.36 mA
3.  0.2 W
```

## Summary

- Complementary pair: no static path.
- Dynamic power $CV^2f$.

**Next:** [chapter 6.8](../08-small-signal-models/lesson.m.md) linearises all three transistors.

**Further reading** (not consulted while writing this lesson). Any text on digital integrated circuits.
