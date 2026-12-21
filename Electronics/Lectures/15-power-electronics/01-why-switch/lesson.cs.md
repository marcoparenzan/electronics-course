# 15.1 Why switch

**Question.** How can 24 V become 12 V without losing half the power as heat?

**You need:** [chapter 5.7](../../05-diodes/07-workshop-a-linear-power-supply/lesson.m.md). **You get:** the efficiency of a linear regulator against that of an ideal switch.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | input | 24 V |
| $V_o$ | wanted output | 12 V |
| $I$ | load current | 2 A |
| $R_{on}$ | switch resistance | 50 mΩ |

```ndsharp
Schematic("A switch, a filter that keeps the average, a load",
    "vsource 0,2 0,0 @left V_{in}",
    "switch 0,2 2,2 S",
    "box 2,2 4,2 filter",
    "wire 4,2 6,2",
    "resistor 6,2 6,0 R",
    "wire 0,0 6,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

A **linear regulator** drops the difference across a transistor that carries the whole current:

$$P_{loss} = (V_{in} - V_o)I, \qquad \eta = \frac{V_o}{V_{in}} \tag{1}$$

A **switch** is either open (no current) or closed (no voltage): ideally it loses nothing. Closed for a fraction $D$ of each period, its average output is

$$\bar v = D\,V_{in} \tag{2}$$

With an on-resistance the only loss left is $D R_{on}I^2$. A filter passes the average to the load.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Vin = 24, Vo = 12, I = 2, Ron = 0.05;
var linearLoss = (Vin - Vo)*I;
Console.WriteLine($"linearLoss = {linearLoss:G6}");
var linearEff = Vo/Vin;
Console.WriteLine($"linearEff = {linearEff:G6}");
var D = (Vo + Ron*I)/Vin;
Console.WriteLine($"D = {D:F4}");
var switchLoss = D*Ron*I*I;
Console.WriteLine($"switchLoss = {switchLoss:F4}");
var switchEff = Vo*I/(Vo*I + switchLoss);
Console.WriteLine($"switchEff = {switchEff:F4}");
```

```text
linearLoss = 24
linearEff = 0.5
D = 0.5042
switchLoss = 0.1008
switchEff = 0.9958
```

```ndsharp
var T = 10e-6;
var t = Linspace(0, 3*T, 3000);
var v = t.Map(x => Vin*((x % T) < D*T ? 1 : 0));
var us = t.Map(x => 1e6*x);
NewFigure();
Plot(us, v, Orange, 2, label: "switch node"); Plot(us, Full(t.Length, v.Average()), Blue, 2, "--", "average");
YLim(-2, 26); XLabel("time (us)"); YLabel("V"); Title("The switch node and its average"); Legend();
ShowFigure();
var Vout = Arange(Vo, Vin - 1);
NewFigure();
Plot(Vout, Vout.Map(x => 100*x/Vin), Orange, 2, label: "linear");
Plot(Vout, Vout.Map(x => 100*x/(x + (x + Ron*I)/Vin*Ron*I)), Blue, 2, label: "switching");
XLabel("output voltage (V)"); YLabel("efficiency (%)"); Legend("lower right");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

![Figure 3](lesson.cs_images/cell-007-2.png)

## Check

The average of the switched wave is $DV_{in}$, and the switching solution loses a small fraction of the linear one.

```ndsharp
Check(Abs(v.Average() - D*Vin) < 0.05, "(2)");
Check(switchLoss < linearLoss/100, "losses");
Check(linearEff == 0.5 && switchEff > 0.99, "efficiency");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

By switching: the transistor is never at high voltage and high current at once. The price is a filter and the noise of switching.

## Limits

- **Ideal switching** here: real transitions cost energy (chapter 15.2).
- A linear regulator remains the quiet choice for small drops.

## Exercises

1. Heat sink power for a linear 24 V to 5 V at 1 A?
2. Duty cycle for 5 V?
3. Why not a resistive divider?

### Solutions

```ndsharp
Console.WriteLine($"1.  {(24 - 5)*1} W");
Console.WriteLine($"2.  {5.0/24:F3}");
Console.WriteLine("3.  it loses even more, and the output moves with the load");
```

```text
1.  19 W
2.  0.208
3.  it loses even more, and the output moves with the load
```

## Summary

- Switch plus filter: voltage conversion without inherent loss.

**Next:** [chapter 15.2](../02-real-switches/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
