# 16.6 Batteries

**Question.** How much of what goes into a battery comes out?

**You need:** [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) and [chapter 15.3](../../15-power-electronics/03-the-buck-converter/lesson.m.md). **You get:** an equivalent circuit, the state of charge and the converter that goes both ways.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| pack | 16 LiFePO4 cells | 51.2 V, 100 Ah |
| $R_0$ | instant resistance | 20 mΩ |
| $R_1, C_1$ | slow part | 15 mΩ, 2000 F |
| $I$ | current, positive in discharge | ±50 A |
| $V_{bus}$ | DC bus | 400 V |

```ndsharp
Schematic("Battery model",
    "vsource 0,2 0,0 @left E(SoC)",
    "resistor 0,2 2,2 R_0",
    "resistor 2,2 4,2 R_1",
    "wire 2,2 2,3.2",
    "capacitor 2,3.2 4,3.2 C_1",
    "wire 4,3.2 4,2",
    "terminal 5,2 +",
    "wire 4,2 5,2",
    "wire 0,0 5,0",
    "terminal 5,0 -");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

$$SoC(t) = SoC_0 - \frac1{Q}\int i\,dt \tag{1}$$

$$v = E(SoC) - R_0i - v_1, \qquad C_1\dot v_1 = i - \frac{v_1}{R_1} \tag{2}$$

The open-circuit voltage $E$ of this chemistry is very flat in the middle: voltage is a poor gauge of charge, so (1) is counted instead. A half bridge between battery and bus works as a buck to charge and as a boost to discharge, with $D = v/V_{bus}$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double[] soc_t = [0, 0.05, 0.1, 0.2, 0.4, 0.6, 0.8, 0.9, 0.95, 1];
var ocv_t = new[] { 2.80, 3.05, 3.18, 3.23, 3.28, 3.30, 3.33, 3.35, 3.38, 3.45 }.Map(v => 16*v);
double Q = 100*3600, R0 = 0.02, R1 = 0.015, C1 = 2000, dt = 1;
```

```ndsharp
var i = Concat(Full(3600, 50), Zeros(900), Full(3600, -50), Zeros(900));     // discharge, rest, charge, rest
var N = i.Length;
double[] soc = Zeros(N), v = Zeros(N);
double s = 0.8, v1 = 0, a = Exp(-dt/(R1*C1));
for (int k = 0; k < N; k++)
{
    v[k] = Interp(s, soc_t, ocv_t) - R0*i[k] - v1;
    soc[k] = s;
    v1 = a*v1 + R1*(1 - a)*i[k];
    s = s - i[k]*dt/Q;
}
var t = Arange(N).Map(k => k*dt/3600);
```

```ndsharp
NewFigure(6.2, 5.2);
Subplot(3, 1, 1); Plot(t, i, "#8c8c8c", 2); YLabel("A"); Title("Half the capacity out and back in");
Subplot(3, 1, 2); Plot(t, v, Blue, 2); YLabel("V");
Subplot(3, 1, 3); Plot(t, soc.Map(x => 100*x), Orange, 2); YLabel("SoC (%)"); XLabel("time (h)");
ShowFigure();
var Eout = Find(i, x => x > 0).Sum(k => v[k]*i[k])*dt/3.6e6;
var Ein = -Find(i, x => x < 0).Sum(k => v[k]*i[k])*dt/3.6e6;
var roundTrip = Eout/Ein;
var lost = i.Sum(x => R0*x*x)*dt/3.6e6;
var duty = new[] { v.Min()/400, v.Max()/400 };
Console.WriteLine($"Eout = {Eout:F4}");
Console.WriteLine($"Ein = {Ein:F4}");
Console.WriteLine($"roundTrip = {roundTrip:F4}");
Console.WriteLine($"lost = {lost:F4}");
Console.WriteLine($"duty = {Show(duty)}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
Eout = 2.5492
Ein = 2.7236
roundTrip = 0.9360
lost = 0.1000
duty = [0.1258 0.1376]
```

## Check

The state of charge returns to its start, the step at current onset is $R_0I$, and the energy difference is the heat in the resistances.

```ndsharp
Check(Abs(s - 0.8) < 1e-9, "(1)");
Check(Abs((Interp(0.8, soc_t, ocv_t) - v[0]) - R0*50) < 1e-9, "(2)");
var heat = 2*3600*50*50*(R0 + R1)/3.6e6;
Check(Abs((Ein - Eout) - heat)/heat < 0.05, "losses");
Check(0.9 < roundTrip && roundTrip < 1, "efficiency");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

About 95% at this current, before the losses of the converter. Half the current would halve the loss fraction.

## Limits

- Ageing, temperature and hysteresis of the voltage are ignored.
- A real pack needs a management system that watches every cell.

## Exercises

1. Energy stored in the pack?
2. Time to charge from 20% to 80% at 50 A?
3. Why count charge instead of reading voltage?

### Solutions

```ndsharp
Console.WriteLine($"1.  {51.2*100/1000:F2} kWh");
Console.WriteLine($"2.  {0.6*100/50:F1} h");
Console.WriteLine("3.  the curve is flat: a few mV are many percent");
```

```text
1.  5.12 kWh
2.  1.2 h
3.  the curve is flat: a few mV are many percent
```

## Summary

- A battery is a source that depends on charge, with resistance and memory.

**Next:** [chapter 16.7](../07-synchronising-with-the-grid/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
