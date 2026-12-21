# 5.2 The diode equation and the load line

**Question.** A diode and a 1 kΩ resistor hang on 5 V. What current flows?

**You need:** [chapter 5.1](../01-semiconductors-and-the-pn-junction/lesson.m.md) and [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md). **You get:** the exponential law, the load line, and three ways to solve one circuit.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V, R$ | supply and resistor | 5 V, 1 kΩ |
| $I_S$ | saturation current | $10^{-14}$ A |
| $n$ | ideality factor | 1 |
| $V_t$ | thermal voltage | 25.85 mV |

```ndsharp
Schematic("Source, resistor, diode",
    "vsource 0,3 0,0 @left V",
    "resistor 0,3 3,3 R",
    "diode 3,3 3,0 D",
    "wire 3,0 0,0",
    "voltage 4.5,2.6 4.5,0.4 v");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### The diode

$$i = I_S\left(e^{v/(nV_t)} - 1\right) \tag{1}$$

Reverse: $i \approx -I_S$, practically nothing. Forward: every increase of $v$ by

$$\Delta v = nV_t \ln 10 \approx 60\ \text{mV (for } n = 1) \tag{2}$$

multiplies the current by ten.

### The resistor's side

$$i = \frac{V - v}{R} \tag{3}$$

This is a straight line in the $(v, i)$ plane, the **load line**: all that the rest of the circuit allows. The operating point is where it crosses (1). Because of Thevenin (chapter 1.5) any linear circuit reduces to such a line.

### Three solutions

1. **Constant drop**: $v = 0.7$ V, so $i = (V - 0.7)/R$.
2. **Iteration**: from (1), $v = nV_t \ln(i/I_S + 1)$; from (3), $i = (V-v)/R$. Alternate.
3. **Root finding**: solve $f(v) = I_S(e^{v/nV_t}-1) - (V-v)/R = 0$.

## Compute

```ndsharp
double V = 5, R = 1e3, Is = 1e-14;
var Vt = 8.617333262e-5 * 300;

double Diode(double v) => Is * (Exp(v / Vt) - 1);

var i1 = (V - 0.7) / R;                         // constant drop
Console.WriteLine($"i1 = {i1:G5} A");

var v = 0.7;
for (int k = 1; k < 6; k++)
{
    var i = (V - v) / R;
    v = Vt * Log(i / Is + 1);
    Console.WriteLine($"iteration {k}: v = {v:F6} V");
}

var vq = FindRoot(u => Diode(u) - (V - u) / R, 0, 1);
var iq = (V - vq) / R;
Console.WriteLine($"operating point: {vq:F4} V, {1000*iq:F4} mA");
```

```text
i1 = 0.0043 A
iteration 1: v = 0.692499 V
iteration 2: v = 0.692544 V
iteration 3: v = 0.692544 V
iteration 4: v = 0.692544 V
iteration 5: v = 0.692544 V
operating point: 0.6925 V, 4.3075 mA
```

```ndsharp
var u = Linspace(0, 0.76, 500);
NewFigure();
Plot(u, u.Map(s => 1000 * Diode(s)), Blue, 2, label: "diode");
Plot(new[] { 0, 0.76 }, new[] { 1000 * V / R, 1000 * (V - 0.76) / R }, Orange, 2, label: "load line");
Plot(new[] { vq }, new[] { 1000 * iq }, Black, style: "o");
YLim(0, 8); XLabel("diode voltage (V)"); YLabel("current (mA)"); Title("The load line meets the diode");
Legend("upper left");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

```ndsharp
var u2 = Linspace(0.4, 0.75, 200);
NewFigure();
Semilogy(u2, u2.Map(s => Diode(s)), Blue, 2);
XLabel("diode voltage (V)"); YLabel("current (A)"); Title("On a logarithmic axis the exponential is a straight line");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-007-1.png)

## Check

The circuit solver, which knows the diode, must find the same point.

```ndsharp
var r = CircuitDc("V1 a 0 5", "R1 a d 1k", "D1 d 0");
Console.WriteLine($"solver: {r.NodeVoltages["d"]:F4} V");
Check(Abs(r.NodeVoltages["d"] - vq) < 1e-6, "solver");
Check(Abs(v - vq) < 1e-6, "iteration");
Check(Abs(Diode(vq + Vt * Log(10)) / Diode(vq) - 10) < 1e-6, "(2)");
Console.WriteLine("all checks passed");
```

```text
solver: 0.6925 V
all checks passed
```

### Answer

4.31 mA, with 0.69 V on the diode. The crude guess of 0.7 V is within a quarter of a percent.

## Limits

- **$I_S$ grows fast with temperature**: at constant current the voltage falls about 2 mV per kelvin.
- **At large currents** the resistance of the silicon adds to the voltage.
- **The constant-drop model fails** at small supply voltages.

## Exercises

1. Current with $V = 1$ V, by root finding, against the constant-drop guess.
2. How much does $v$ change if the current doubles?
3. Two such diodes in series on 5 V and 1 kΩ: current?

### Solutions

```ndsharp
var v1 = FindRoot(s => Diode(s) - (1 - s) / R, 0, 1);
Console.WriteLine($"1.  {1000*(1 - v1)/R:F3} mA against {0.3:F3} mA");
Console.WriteLine($"2.  {1000*Vt*Log(2):F1} mV");
var v2 = FindRoot(s => Diode(s) - (V - 2 * s) / R, 0, 1);
Console.WriteLine($"3.  {1000*(V - 2*v2)/R:F3} mA");
```

```text
1.  0.371 mA against 0.300 mA
2.  17.9 mV
3.  3.624 mA
```

## Summary

- $i = I_S(e^{v/nV_t}-1)$: 60 mV per decade.
- The load line is the rest of the circuit.
- Alternating between the two equations converges here.

**Next:** [chapter 5.3](../03-newtons-method/lesson.m.md) solves any circuit with diodes.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on diodes.
