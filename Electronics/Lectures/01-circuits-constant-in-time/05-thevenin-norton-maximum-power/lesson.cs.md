# 1.5 Thévenin, Norton and maximum power

**Question.** A 9 V battery reads 9.40 V on a voltmeter, and 8.00 V with a 47 Ω resistor across it. Without opening it: what will it give to 10 Ω? And what is the most power that anything can take from it?

**You need:** [chapter 1.3](../03-kirchhoffs-two-laws/lesson.m.md) (circuits as linear systems) and [chapter 1.4](../04-series-parallel-voltage-divider/lesson.m.md) (the loaded divider). **You get:** a way to replace any linear circuit with two numbers.

## The circuit

On the left, whatever is in the box. On the right, what we claim it is.

| Symbol | Meaning | Unit |
|---|---|---|
| $v,\ i$ | voltage at the two terminals, current out of them | V, A |
| $V_{th}$ | Thévenin voltage | V |
| $R_{th}$ | Thévenin resistance | Ω |
| $I_N$ | Norton current | A |
| $R_L$ | load | Ω |

```ndsharp
Schematic("A box with two terminals and its equivalent",
    "box 0,3 0,0 box",
    "current 0,3 2,3 i",
    "resistor 2,3 2,0 @left R_L",
    "wire 0,0 2,0",
    "voltage 2.8,2.7 2.8,0.3 v",
    "text 4.2,1.5 =",
    "vsource 6.2,3 6.2,0 @left V_{th}",
    "resistor 6.2,3 8.4,3 R_{th}",
    "current 8.4,3 10,3 i",
    "resistor 10,3 10,0 @left R_L",
    "wire 6.2,0 10,0",
    "voltage 10.8,2.7 10.8,0.3 v");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Why two numbers are enough

Take any circuit of resistors and sources, and bring out two terminals. Let the current $i$ leave them. Kirchhoff's laws and Ohm's law give a linear system for all the voltages and currents inside, as in chapter 1.3. The unknowns are a list $x$, and the known quantities are on the right:

$$M x = s + i\,t$$

Here $s$ contains the sources inside the box, and $t$ says in which equations the terminal current appears. If the system has one solution, it is

$$x = M^{-1}s + i\,M^{-1}t$$

So **every** quantity in the box is a constant plus another constant times $i$. The voltage at the terminals too:

$$v = V_{th} - R_{th}\,i \tag{1}$$

We gave names to the two constants. This is **Thévenin's theorem**: from outside, the box is one source with one resistor in series. Nothing we measure at the terminals can tell them apart.

### The three special points

- **Open circuit**, $i=0$: the voltmeter reads $v = V_{th}$.
- **Short circuit**, $v=0$: the current is $I_N = V_{th}/R_{th}$.
- **Sources off**, $s=0$: then $V_{th}=0$ and $v = -R_{th}\,i$. The box is a plain resistor $R_{th}$. A voltage source that is off is a wire; a current source that is off is an open gap.

Divide (1) by $R_{th}$ to get the same line seen from the other side, **Norton's theorem**: a current source with the resistor in parallel.

$$i = I_N - \frac{v}{R_{th}}, \qquad I_N = \frac{V_{th}}{R_{th}} \tag{2}$$

### Measuring the two numbers

Read the open voltage $V_{th}$, then the voltage $v_1$ with a known load $R_1$. The current is $v_1/R_1$, and (1) gives

$$R_{th} = \frac{V_{th} - v_1}{v_1/R_1} = R_1\left(\frac{V_{th}}{v_1} - 1\right) \tag{3}$$

### Maximum power

The power that leaves the terminals is $p = v\,i$. Put $i$ from (1):

$$p = \frac{v\,(V_{th} - v)}{R_{th}}$$

Complete the square:

$$p = \frac{1}{R_{th}}\left[\frac{V_{th}^2}{4} - \left(v - \frac{V_{th}}{2}\right)^2\right] \tag{4}$$

A square is never negative, so the best we can do is make it zero: $v = V_{th}/2$. The voltage is halved when the load equals the internal resistance:

$$R_L = R_{th}, \qquad p_{max} = \frac{V_{th}^2}{4R_{th}} \tag{5}$$

As a function of the load, with $v = V_{th} R_L/(R_{th}+R_L)$:

$$p = V_{th}^2\,\frac{R_L}{(R_{th}+R_L)^2} \tag{6}$$

The same current crosses $R_{th}$ and $R_L$. So the fraction of the energy that reaches the load is $\eta = R_L/(R_{th}+R_L)$: at maximum power, one half.

## Compute

```ndsharp
double Vth = 9.40, v1 = 8.00, R1 = 47;
var Rth = R1 * (Vth / v1 - 1);                      // (3)
var v10 = Vth * 10 / (Rth + 10);                    // volt on 10 ohm
var pmax = Vth*Vth / (4 * Rth);                     // (5), watt
Console.WriteLine($"Rth = {Rth:F4} ohm, v10 = {v10:F4} V, pmax = {pmax:F4} W");
```

```text
Rth = 8.2250 ohm, v10 = 5.1578 V, pmax = 2.6857 W
```

```ndsharp
var RL = Linspace(0.2, 60, 600);
var p = RL.Map(r => Vth*Vth * r / Pow(Rth + r, 2));         // (6)
var eta = RL.Map(r => r / (Rth + r));

NewFigure(6.2, 5.2);
Subplot(2, 1, 1);
Plot(RL, p, Blue, 2);
Plot(new[] { Rth }, new[] { pmax }, Black, style: "o", markerSize: 6);
Text(Rth + 3, pmax + 0.2, "load equal to the internal resistance");
XLim(0, 60); YLim(0, 3.2); YLabel("power to the load (W)"); Title("The same battery with different loads");
Subplot(2, 1, 2);
Plot(RL, eta.Map(e => 100 * e), Orange, 2);
XLim(0, 60); YLim(0, 100); YLabel("efficiency (%)"); XLabel("load resistance (ohm)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

The maximum is flat: a load twice too large or twice too small still gets 89% of it. The efficiency is not flat at all.

### A circuit that series and parallel cannot reduce

The bridge measures tiny changes of a resistor, for instance a strain gauge glued on a beam. Four resistors of 350 Ω; the beam bends and one becomes 351.4 Ω. The instrument sits between the two midpoints, so no two resistors are in series or in parallel.

```ndsharp
Schematic("The bridge",
    "vsource 0,4 0,0 @left V",
    "wire 0,4 2,4",
    "wire 2,4 6,4",
    "resistor 2,4 2,2 @left R_1",
    "resistor 2,2 2,0 @left R_2",
    "resistor 6,4 6,2 R_3",
    "resistor 6,2 6,0 R_4",
    "resistor 2,2 6,2 R_L",
    "wire 0,0 2,0",
    "wire 2,0 6,0");
```

![Figure 3](lesson.cs_images/cell-008-1.svg)

Remove the instrument. What is left is two dividers with no load, and the open voltage is their difference:

$$V_{th} = V\left(\frac{R_2}{R_1+R_2} - \frac{R_4}{R_3+R_4}\right) \tag{7}$$

Turn the supply off, that is, replace it with a wire. Now $R_1$ and $R_2$ join the same two nodes, and so do $R_3$ and $R_4$:

$$R_{th} = R_1 \parallel R_2 + R_3 \parallel R_4 \tag{8}$$

```ndsharp
double Par(double a, double b) => a * b / (a + b);

double V = 5;
double[] r = { 350, 351.4, 350, 350 };                          // R1 .. R4; R2 is the gauge

var Vb = V * (r[1] / (r[0] + r[1]) - r[3] / (r[2] + r[3]));     // (7)
var Rb = Par(r[0], r[1]) + Par(r[2], r[3]);                     // (8)
Console.WriteLine($"the bridge is a source of {1000*Vb:F3} mV with {Rb:F1} ohm in series");
```

```text
the bridge is a source of 4.990 mV with 350.3 ohm in series
```

## Check

**First check: the bridge by brute force.** Kirchhoff's laws give five equations for $i_1 \dots i_4$ and $i_L$: two nodes and three loops.

$$\begin{aligned}
i_1 - i_2 - i_L &= 0 \\
i_3 - i_4 + i_L &= 0 \\
R_1 i_1 + R_2 i_2 &= V \\
R_3 i_3 + R_4 i_4 &= V \\
R_1 i_1 + R_L i_L - R_3 i_3 &= 0
\end{aligned} \tag{9}$$

For every load the current must be $V_{th}/(R_{th}+R_L)$. We use random resistors, far from balance, to make the test hard.

**Second check:** no load in a long list takes more than (5).

```ndsharp
double Bridge(double V, double[] r, double RL)
{
    var M = Matrix([1, -1, 0, 0, -1],
                   [0, 0, 1, -1, 1],
                   [r[0], r[1], 0, 0, 0],
                   [0, 0, r[2], r[3], 0],
                   [r[0], 0, -r[2], 0, RL]);                    // (9)
    return Solve(M, new double[] { 0, 0, V, V, 0 })[4];
}

Seed(1);
double worst = 0;
for (int trial = 0; trial < 200; trial++)
{
    var q = Rand(4).Map(u => 10 + 990 * u);
    var vt = V * (q[1] / (q[0] + q[1]) - q[3] / (q[2] + q[3]));
    var rt = Par(q[0], q[1]) + Par(q[2], q[3]);
    foreach (var load in new double[] { 0, 10, 100, 1e3, 1e4 })
        worst = Max(worst, Abs(Bridge(V, q, load) - vt / (rt + load)) / (V / rt));
}
Console.WriteLine($"worst = {worst:0.000e+00}");
Check(worst < 1e-12, "Thevenin and Kirchhoff disagree");

var many = Linspace(0.01, 1000, 100000);
var power = many.Map(x => Vth*Vth * x / Pow(Rth + x, 2));
var k = ArgMax(power);
Check(power[k] <= pmax && power[k] > 0.99999 * pmax && Abs(many[k] - Rth) < 0.02, "maximum power");
Console.WriteLine("all checks passed");
```

```text
worst = 3.257e-16
all checks passed
```

### Answer

The battery is a 9.40 V source with about 8.2 Ω inside. It gives 5.16 V to a 10 Ω load, and never more than 2.7 W to anything.

## Limits

- **The box must be linear.** A battery is so only roughly, and only for a short time: a large current makes $R_{th}$ grow and $V_{th}$ fall. A diode is not linear at all. Near a fixed working point it can be treated as if it were (chapter 5.6).
- **The equivalence holds outside only.** The bridge consumes power with nothing connected. Its equivalent consumes none. Never compute internal heating from $R_{th}$.
- **Do not measure $I_N$ with a real short.** On a car battery it is hundreds of ampere. Use (3).
- **Maximum power is rarely what we want.** Nobody runs a power station at 50% efficiency: there the load is kept much larger than $R_{th}$. We match loads when the signal is weak and precious, as with an antenna. A solar panel also has a load that takes the most power, but it is not a linear box, and finding that load is a subject of its own (chapter 16.5).

## Exercises

1. Find $V_{th}$ and $R_{th}$ of the divider of chapter 1.4: 12 V, two resistors of 10 kΩ. Check that 1 kΩ gets 1 V.
2. Reduce the alternator and the battery of chapter 1.3 (14 V with 0.1 Ω, 12.6 V with 0.05 Ω) to one source. Use Norton: sources in parallel add their currents. What is the voltage with three lamps, 2 Ω in all?
3. A charger gives 5.10 V with no load and 4.95 V at 2 A. Find $R_{th}$. Is it worth speaking of its maximum power?

### Solutions

```ndsharp
// 1
double Vt = 12.0 * 10 / 20, Rt = Par(10e3, 10e3);
Console.WriteLine($"1.  {Vt:G6} V, {Rt:G6} ohm, so {Vt*1e3/(Rt + 1e3):F2} V on 1 kohm");

// 2: currents add, resistances go in parallel
double In = 14 / 0.1 + 12.6 / 0.05, Rt2 = Par(0.1, 0.05);
Console.WriteLine($"2.  {In*Rt2:F3} V with {Rt2:F4} ohm, so {In*Rt2*2/(Rt2 + 2):F3} V on the lamps");

// 3: equation (1)
var Rt3 = (5.10 - 4.95) / 2;
Console.WriteLine($"3.  {Rt3:F3} ohm; (5) gives {5.1*5.1/(4*Rt3):F0} W at {5.1/(2*Rt3):F0} A, but the charger switches off long before");
```

```text
1.  6 V, 5000 ohm, so 1.00 V on 1 kohm
2.  13.067 V with 0.0333 ohm, so 12.852 V on the lamps
3.  0.075 ohm; (5) gives 87 W at 34 A, but the charger switches off long before
```

## Summary

- From outside, every linear circuit with two terminals is $v = V_{th} - R_{th}\,i$: one voltage and one resistance, or one current and the same resistance.
- $V_{th}$ is the open voltage. $R_{th}$ is what remains with the sources off.
- A load takes the most power when $R_L = R_{th}$, and then half of the energy is lost inside.

**Next:** [chapter 1.6](../06-linearity-superposition-controlled-sources/lesson.m.md) uses linearity once more, and meets the component that makes amplifiers possible.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The measurements of the battery are made up for this lesson.
