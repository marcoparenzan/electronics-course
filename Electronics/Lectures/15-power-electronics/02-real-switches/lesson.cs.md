# 15.2 Real switches: MOSFET, IGBT, diode

**Question.** How fast should a converter switch, and with which transistor?

**You need:** [chapter 6.6](../../06-transistors/06-the-mosfet/lesson.m.md) and [chapter 15.1](../01-why-switch/lesson.m.md). **You get:** conduction and switching losses, the MOSFET against the IGBT, a choice of frequency.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | blocked voltage | 400 V |
| MOSFET | $R_{on}$, transition times | 100 mΩ, 20 ns |
| IGBT | $V_{CE}$, transition times | 1.6 V, 100 ns |
| $D$ | duty cycle | 0.5 |

## Equations

**Conduction**: a MOSFET is a resistance, an IGBT or a diode mostly a voltage drop:

$$P_{MOS} = D\,R_{on}I^2, \qquad P_{IGBT} = D\,V_{CE}I \tag{1}$$

**Switching**: during a transition of duration $t_r$ with an inductive load the device sees voltage and current together:

$$P_{sw} = \tfrac12 V I (t_r + t_f) f \tag{2}$$

Raising $f$ shrinks the inductor, as $1/f$, but raises (2). A simple size-and-loss cost has a minimum.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double V = 400, D = 0.5, Ron = 0.1, tM = 20e-9, Vce = 1.6, tI = 100e-9;
var I = Linspace(0.5, 30, 200);
var f = 20e3;
var Pm = I.Map(i => D*Ron*i*i + 0.5*V*i*2*tM*f);
var Pi = I.Map(i => D*Vce*i + 0.5*V*i*2*tI*f);
NewFigure();
Plot(I, Pm, Blue, 2, label: "MOSFET"); Plot(I, Pi, Orange, 2, label: "IGBT");
Legend("upper left"); XLabel("current (A)"); YLabel("loss (W)"); Title("At 20 kHz");
ShowFigure();
var Icross = FindRoot(i => D*Ron*i*i + V*i*tM*f - D*Vce*i - V*i*tI*f, 1, 100);
Console.WriteLine($"Icross = {Icross:F4}");
```

![Figure 1](lesson.cs_images/cell-005-1.png)

```text
Icross = 28.8000
```

### One transition, resolved in time

```ndsharp
var tr = 20e-9;
var t = Linspace(0, tr, 401);
double I0 = 10;
var v = t.Map(x => V*(1 - x/tr));
var i0 = Full(t.Length, I0);
// inductive load: current stays while the voltage falls, after it has risen
var ta = Linspace(0, tr, 401);
var ia = ta.Map(x => I0*x/tr);
var va = Full(ta.Length, V);
var Eon = Trapz(va.Map(ia, (p, q) => p*q), ta) + Trapz(v.Map(i0, (p, q) => p*q), t);
Console.WriteLine($"Eon = {Eon:0.0000e+00}");
```

```text
Eon = 8.0000e-05
```

### Choosing the frequency

```ndsharp
var fs = Logspace(3, 6, 300);
var loss = fs.Map(x => D*Ron*I0*I0 + V*I0*tM*x);
var size = fs.Map(x => 2e5/x);                // cost of the inductor, falling with frequency, in the same arbitrary units
var total = loss.Map(size, (p, q) => p + q);
var best = fs[ArgMin(total)];
Console.WriteLine($"best = {best:0.0000e+00}");
var formula = Sqrt(2e5/(V*I0*tM));
Console.WriteLine($"formula = {formula:0.0000e+00}");
NewFigure();
Loglog(fs, loss, Orange, 2, label: "losses"); Loglog(fs, size, "#8c8c8c", 2, label: "inductor"); Loglog(fs, total, Blue, 2, label: "sum");
Legend(); XLabel("frequency (Hz)"); Title("A compromise");
ShowFigure();
```

```text
best = 4.9619e+04
formula = 5.0000e+04
```

![Figure 2](lesson.cs_images/cell-009-1.png)

## Check

The switching energy of the resolved transition is $VI(t_{rise})$, as in (2); the optimum is where the two costs are equal.

```ndsharp
Check(Abs(Eon - V*I0*tr)/(V*I0*tr) < 1e-6, "(2)");
Check(Abs(best/formula - 1) < 0.03, "optimum");
Check(D*Ron*5*5 + V*5*tM*f < D*Vce*5 + V*5*tI*f, "MOSFET better at low current");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Below the crossover current the MOSFET loses less, above it the IGBT; the frequency is a compromise between filter size and switching loss.

## Limits

- **Device figures are invented but typical**; datasheets give them at specific temperature and gate drive.
- Diode reverse recovery and gate charge add to the losses.
- The inductor cost law is an illustration.

## Exercises

1. MOSFET loss at 10 A, 100 kHz?
2. Effect of doubling $R_{on}$ with temperature?
3. Why are IGBTs used in traction inverters?

### Solutions

```ndsharp
Console.WriteLine($"1.  {D*Ron*100 + V*10*tM*100e3:F0} W");
Console.WriteLine($"2.  conduction loss doubles: {D*2*Ron*100:F0} W at 10 A");
Console.WriteLine("3.  high voltage, high current, moderate frequency");
```

```text
1.  13 W
2.  conduction loss doubles: 10 W at 10 A
3.  high voltage, high current, moderate frequency
```

## Summary

- Conduction grows with current, switching with frequency.

**Next:** [chapter 15.3](../03-the-buck-converter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
