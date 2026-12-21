# 2.3 RC: the time constant

**Question.** A timer charges 100 µF through 100 kΩ from 5 V, and acts when the capacitor reaches 3.3 V. After how long?

**You need:** [chapter 2.1](../01-the-capacitor/lesson.m.md) (the capacitor) and [chapter 1.3](../../01-circuits-constant-in-time/03-kirchhoffs-two-laws/lesson.m.md) (Kirchhoff). **You get:** our first differential equation, solved, and the number that says how fast a circuit is.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply, switched on at $t=0$ | 5 V |
| $R$ | resistor | 100 kΩ |
| $C$ | capacitor, empty at the start | 100 µF |
| $v$ | voltage on the capacitor | unknown |
| $\tau$ | time constant | $RC$ |

```ndsharp
Schematic("Charging a capacitor",
    "vsource 0,3 0,0 @left V",
    "switch 0,3 2,3",
    "resistor 2,3 4.5,3 R",
    "capacitor 4.5,3 4.5,0 C",
    "wire 4.5,0 0,0",
    "voltage 6,2.6 6,0.4 v");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### The equation

After the switch closes, the same current crosses $R$ and $C$. Kirchhoff's voltage law says $V = R i + v$, and the capacitor says $i = C\,dv/dt$:

$$RC\,\frac{dv}{dt} + v = V \tag{1}$$

The unknown is a whole function $v(t)$, and the equation links it to its own derivative: a **differential equation**.

### The solution

Set $u = v - V$, the distance from the final value. Then (1) is

$$\frac{du}{dt} = -\frac{u}{\tau}, \qquad \tau = RC \tag{2}$$

A quantity that shrinks in proportion to itself. The function whose derivative is itself is the exponential $e^x$, so $e^{-t/\tau}$ has the derivative $-e^{-t/\tau}/\tau$ and satisfies (2). With the start value $u(0) = v_0 - V$:

$$v(t) = V + (v_0 - V)\,e^{-t/\tau} \tag{3}$$

Read it as: **final value, plus the initial distance, fading**. This form solves every circuit with one capacitor.

### The time constant

$\tau = RC$ has the unit of time: $\Omega \cdot F = \frac{V}{A}\cdot\frac{C}{V} = s$. After one $\tau$ the distance has fallen to $1/e \approx 37\%$; after $3\tau$ to 5%; after $5\tau$ to below 1%.

The slope at the start, $(V - v_0)/\tau$, would reach the final value in exactly one $\tau$ if it stayed constant.

### Time to reach a level

Solve (3) for $t$:

$$t = \tau \ln\frac{V - v_0}{V - v} \tag{4}$$

### Discharge

With $V = 0$ and $v_0$ on the capacitor, (3) is $v = v_0\,e^{-t/\tau}$.

## Compute

```ndsharp
double V = 5, R = 100e3, C = 100e-6;
var tau = R * C;                            // second
var t33 = tau * Log(V / (V - 3.3));         // (4) with v0 = 0
Console.WriteLine($"tau = {tau:G6} s, t33 = {t33:G5} s");
```

```text
tau = 10 s, t33 = 10.788 s
```

```ndsharp
var t = Linspace(0, 50, 501);
var charge = t.Map(x => V * (1 - Exp(-x / tau)));       // (3), from 0
var discharge = t.Map(x => V * Exp(-x / tau));

NewFigure();
Plot(t, charge, Blue, 2, label: "charge");
Plot(t, discharge, Orange, 2, label: "discharge");
Plot(new[] { 0, tau }, new[] { 0, V }, Black, style: ":", label: "initial slope");
Plot(new[] { t33 }, new[] { 3.3 }, Black, style: "o", markerSize: 6);
Text(t33 + 1, 3.1, "the timer acts");
for (int k = 1; k < 5; k++)
    Plot(new[] { k * tau, k * tau }, new[] { 0, V }, "#cccccc");
Legend("center right");
XLabel("time (s); grey lines every time constant"); YLabel("voltage (V)");
Title("RC with a time constant of 10 s");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

```ndsharp
foreach (var k in new[] { 1, 3, 5 })
    Console.WriteLine($"after {k} tau the capacitor has {100*(1 - Exp(-k)):F1}% of the step");
```

```text
after 1 tau the capacitor has 63.2% of the step
after 3 tau the capacitor has 95.0% of the step
after 5 tau the capacitor has 99.3% of the step
```

## Check

**First check:** solve (1) numerically with `Ode`, which knows nothing about exponentials. **Second:** the circuit simulator of MathemaSharp, which works on the parts, not on our equation. **Third: energy.** The source gives $V q = C V^2$; half stays in the capacitor, so the resistor takes the other half, **whatever its value**.

```ndsharp
var solution = Ode((time, y) => new[] { (V - y[0]) / tau }, 0, 50, new[] { 0.0 }, rtol: 1e-9, atol: 1e-12);
var tn = solution.T;
var vn = solution.Y[0];
Check(Abs(vn.Map(tn, (a, x) => a - V * (1 - Exp(-x / tau)))).Max() < 1e-6, "the ODE solver and the formula disagree");

var sim = CircuitTran(new[] { "V1 in 0 step(0,5,0)", "R1 in out 100k", "C1 out 0 100u" }, 0.01, 50);
var vout = sim.NodeVoltages["out"];
Check(Abs(vout.Map(sim.Time, (a, x) => a - V * (1 - Exp(-x / tau)))).Max() < 1e-5, "simulator and formula disagree");

foreach (var r in new[] { 1, 1e3, 1e6 })
{
    var tk = Linspace(0, 20 * r * C, 20001);
    var i = tk.Map(x => V / r * Exp(-x / (r * C)));
    var heat = Trapz(i.Map(a => r * a * a), tk);
    Console.WriteLine($"R = {r,7:G6} ohm: heat {1000*heat:F4} mJ, C V^2/2 = {1000*C*V*V/2:F4} mJ");
    Check(Abs(heat - C * V*V / 2) < 1e-4 * C * V*V, "energy");
}
```

```text
R =       1 ohm: heat 1.2500 mJ, C V^2/2 = 1.2500 mJ
R =    1000 ohm: heat 1.2500 mJ, C V^2/2 = 1.2500 mJ
R =   1E+06 ohm: heat 1.2500 mJ, C V^2/2 = 1.2500 mJ
```

This is the answer to the puzzle of chapter 2.1: charging a capacitor from a voltage step always wastes half the energy.

### Answer

10.8 s. But look at the slope there: it is small, so a little error in the threshold moves the time a lot.

## Limits

- **Tolerances multiply.** 5% on $R$ and 20% on an electrolytic $C$ give 25% on the time.
- **Leakage competes with $R$.** A leaky capacitor with 100 kΩ may never reach the threshold.
- **The threshold input draws current** and shifts the result (chapter 1.4).
- For accurate times one counts the cycles of a crystal instead (chapter 12.5).

## Exercises

1. A 10 µF capacitor at 12 V discharges through 1 kΩ. When is it below 1 V?
2. Which resistor gives 3.3 V after 1 s, with 100 µF and 5 V?
3. A capacitor at 2 V is connected through 1 kΩ to 10 V, with $C = 1$ µF. Write $v(t)$ and find $v$ after 1 ms.

### Solutions

```ndsharp
Console.WriteLine($"1.  {1000*1e3*10e-6*Log(12):F1} ms");
Console.WriteLine($"2.  {1/(100e-6*Log(5/1.7))/1000:F2} kohm");
Console.WriteLine($"3.  v = 10 - 8 exp(-t/1ms), after 1 ms {10 - 8*Exp(-1):F2} V");
```

```text
1.  24.8 ms
2.  9.27 kohm
3.  v = 10 - 8 exp(-t/1ms), after 1 ms 7.06 V
```

## Summary

- $RC\,dv/dt + v = V$, solved by $v = V + (v_0 - V)e^{-t/RC}$.
- One time constant: 63% of the way. Five: done.
- The time to a level is a logarithm.

**Next:** [chapter 2.4](../04-rl-and-the-voltage-kick/lesson.m.md) does the same with a coil, and protects the switch.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The timer is made up for this lesson.
