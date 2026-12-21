# 1.6 Linearity, superposition, controlled sources

**Question.** Two microphones give a few thousandths of a volt each. We want both voices from one loudspeaker of 8 Ω. Why can't we just connect the wires, and what must the box in the middle do?

**You need:** [chapter 1.4](../04-series-parallel-voltage-divider/lesson.m.md) (dividers) and [chapter 1.5](../05-thevenin-norton-maximum-power/lesson.m.md) (Thévenin). **You get:** a method to treat one source at a time, and the first model of an amplifier.

## The circuit

Each microphone is a Thévenin source. The amplifier is made of $R_i$, the diamond and $R_o$.

| Symbol | Meaning | Value |
|---|---|---|
| $V_1,\ V_2$ | voltages of the microphones | 10 mV, 5 mV |
| $R_1,\ R_2$ | their internal resistances | 10 kΩ each |
| $R_i$ | input resistance of the amplifier | 100 kΩ |
| $v_i$ | voltage at its input | unknown |
| $A$ | voltage gain | 200 |
| $R_o$ | output resistance | 1 Ω |
| $R_L$ | loudspeaker | 8 Ω |
| $v_o$ | voltage on the loudspeaker | unknown |

```ndsharp
Schematic("Two microphones, an amplifier, a loudspeaker",
    "vsource 0,3 0,0 @left V_1",
    "resistor 0,3 2.4,3 R_1",
    "wire 2.4,3 4.8,3",
    "resistor 2.4,3 2.4,1.5 @left R_2",
    "vsource 2.4,1.5 2.4,0 @left V_2",
    "resistor 4.8,3 4.8,0 @left R_i",
    "voltage 5.7,2.7 5.7,0.3 v_i",
    "vcontrolled 8,3 8,0 @left A v_i",
    "resistor 8,3 10.5,3 R_o",
    "resistor 10.5,3 10.5,0 @left R_L",
    "voltage 11.4,2.7 11.4,0.3 v_o",
    "wire 0,0 2.4,0",
    "wire 2.4,0 4.8,0",
    "wire 4.8,0 8,0",
    "wire 8,0 10.5,0",
    "ground 4.8,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### A source that obeys

The diamond is new. It is a voltage source, but its value is not fixed: it is $A$ times a voltage measured **somewhere else** in the circuit. This is a **controlled source**. There are four kinds, because the control and the output can each be a voltage or a current:

| Output | Control | Law | Constant |
|---|---|---|---|
| voltage | voltage | $v = A\,v_c$ | gain, a pure number |
| current | voltage | $i = g\,v_c$ | transconductance, A/V |
| current | current | $i = \beta\,i_c$ | gain, a pure number |
| voltage | current | $v = r\,i_c$ | transresistance, V/A |

No shop sells one. It is the model of what a transistor does, and a transistor circuit will be one of these with some resistors around (chapters 6.8 and 7.1).

### Superposition

All the laws so far are linear equations. A controlled source is one more: $v - A v_c = 0$. So the whole circuit is

$$M x = s \tag{1}$$

with the **independent** sources in $s$, and the resistors and the controlled sources in $M$. Let $x_1$ be the solution with only the first source on, and $x_2$ with only the second:

$$M x_1 = s_1, \quad M x_2 = s_2 \quad\Rightarrow\quad M(x_1 + x_2) = s_1 + s_2 \tag{2}$$

The response to all the sources together is the sum of the responses to each one alone. Also, a source twice as strong gives twice the response.

Two rules follow from where things sit in (1):

- To switch a source off, put a zero in $s$: a voltage source becomes a wire, a current source becomes a gap.
- A controlled source is **never** switched off. It lives in $M$, like a resistor.

### The input side

Take $V_1$ alone. $V_2$ is a wire, so $R_2$ goes from the input to ground, in parallel with $R_i$. We have a divider. The same with $V_2$ alone, and then we add:

$$v_i = V_1\,\frac{R_2 \parallel R_i}{R_1 + R_2 \parallel R_i} + V_2\,\frac{R_1 \parallel R_i}{R_2 + R_1 \parallel R_i} \tag{3}$$

### The output side

The controlled source, $R_o$ and $R_L$ form one more divider:

$$v_o = A\,v_i\,\frac{R_L}{R_o + R_L} \tag{4}$$

The output side does not act on the input side. The signal goes only forward.

## Compute

First the idea of the question: only wires. The loudspeaker sits directly where $R_i$ is.

```ndsharp
double Par(double a, double b) => a * b / (a + b);

double Mix(double V1, double V2, double R1, double R2, double Ri)                       // (3)
    => V1 * Par(R2, Ri) / (R1 + Par(R2, Ri)) + V2 * Par(R1, Ri) / (R2 + Par(R1, Ri));

double V1 = 10e-3, V2 = 5e-3, R1 = 10e3, R2 = 10e3, RL = 8;
var vw = Mix(V1, V2, R1, R2, RL);
var pw = vw*vw / RL;
Console.WriteLine($"with wires:          {1e6*vw:F1} microvolt, {pw:0.0e+00} W");

double Ri = 100e3, A = 200, Ro = 1;
var vi = Mix(V1, V2, R1, R2, Ri);
var vo = A * vi * RL / (Ro + RL);               // (4)
var po = vo*vo / RL;
Console.WriteLine($"with the amplifier:  {vo:F2} V, {po:F2} W, that is {po/pw:0e+00} times more power");
```

```text
with wires:          12.0 microvolt, 1.8e-11 W
with the amplifier:  1.27 V, 0.20 W, that is 1e+10 times more power
```

The amplifier solves **three** problems, and the gain is only one of them:

- its high $R_i$ does not load the microphones: they keep 95% of the half that the mix leaves them;
- $A$ makes the voltage larger;
- its low $R_o$ does not lose that voltage when the loudspeaker is connected.

### Two voices at once

A voice is a voltage that changes in time. The circuit has no memory, so at every instant (3) and (4) hold with the values of that instant. Take two pure tones, of 440 and 660 vibrations per second.

```ndsharp
var t = Linspace(0, 0.01, 1001);                // 10 ms
var s1 = t.Map(x => 10e-3 * Sin(2 * PI * 440 * x));
var s2 = t.Map(x => 5e-3 * Sin(2 * PI * 660 * x));

double Amplify(double a, double b) => A * Mix(a, b, R1, R2, Ri) * RL / (Ro + RL);

var alone1 = s1.Map(a => Amplify(a, 0));
var alone2 = s2.Map(b => Amplify(0, b));
var both = s1.Map(s2, (a, b) => Amplify(a, b));
var ms = t.Map(x => 1000 * x);

NewFigure(6.2, 5.2);
Subplot(2, 1, 1);
Plot(ms, alone1, Blue, 2, label: "first microphone alone");
Plot(ms, alone2, Orange, 2, label: "second microphone alone");
Legend();
YLim(-1.5, 2.4); YLabel("one at a time (V)"); Title("Voltage on the loudspeaker");
Subplot(2, 1, 2);
Plot(ms, both, Black, 2);
YLim(-1.5, 1.5); YLabel("together (V)"); XLabel("time (ms)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

The lower curve is the sum of the two above it. The ear hears two notes, and not a new one, because the circuit is linear.

### Power does not superpose

Power goes with the square of the voltage, and $(a+b)^2 = a^2 + b^2 + 2ab$. The last term has no owner.

```ndsharp
var p1 = Pow(Amplify(V1, 0), 2) / RL;
var p2 = Pow(Amplify(0, V2), 2) / RL;
Console.WriteLine($"first alone {p1:F3} W, second alone {p2:F3} W, sum {p1 + p2:F3} W, but together {po:F3} W");
```

```text
first alone 0.090 W, second alone 0.022 W, sum 0.112 W, but together 0.202 W
```

## Check

**First check: the whole circuit in one matrix.** The unknowns are the currents $i_1, i_2$ out of the microphones, $v_i$, and the output current $i_o$:

$$\begin{bmatrix} R_1 & 0 & 1 & 0 \\ 0 & R_2 & 1 & 0 \\ 1 & 1 & -1/R_i & 0 \\ 0 & 0 & -A & R_o + R_L \end{bmatrix}
\begin{bmatrix} i_1 \\ i_2 \\ v_i \\ i_o \end{bmatrix} =
\begin{bmatrix} V_1 \\ V_2 \\ 0 \\ 0 \end{bmatrix} \tag{5}$$

As promised, $A$ is in the matrix and the two microphones are on the right.

**Second check: where does the energy come from?** The microphones give $V_1 i_1 + V_2 i_2$. The four resistors and the loudspeaker absorb far more. The difference must come from the controlled source, which gives $A v_i\, i_o$.

```ndsharp
var M = Matrix([R1, 0, 1, 0],
               [0, R2, 1, 0],
               [1, 1, -1 / Ri, 0],
               [0, 0, -A, Ro + RL]);                            // (5)
var x = Solve(M, new double[] { V1, V2, 0, 0 });
var x1 = Solve(M, new double[] { V1, 0, 0, 0 });
var x2 = Solve(M, new double[] { 0, V2, 0, 0 });
Check(Norm(x.Map(x1.Map(x2, (a, b) => a + b), (a, b) => a - b)) < 1e-12 * Norm(x), "superposition fails");
Check(Abs(RL * x[3] - vo) < 1e-12 && Abs(x[2] - vi) < 1e-15, "formulas and matrix disagree");
Check(Abs(both.Map(alone1.Map(alone2, (a, b) => a + b), (a, b) => a - b)).Max() < 1e-14, "sum of the two signals");

var microphones = V1 * x[0] + V2 * x[1];
var controlled = A * x[2] * x[3];
var absorbed = R1 * x[0]*x[0] + R2 * x[1]*x[1] + x[2]*x[2] / Ri + (Ro + RL) * x[3]*x[3];
Console.WriteLine($"microphones give {microphones:0.0e+00} W, the controlled source gives {controlled:F3} W");
Check(Abs(microphones + controlled - absorbed) < 1e-12, "energy is not conserved");
Console.WriteLine("all checks passed");
```

```text
microphones give 1.8e-09 W, the controlled source gives 0.227 W
all checks passed
```

### Answer

With wires, the loudspeaker shorts the microphones and receives some hundred-billionths of a watt. The box in the middle must take almost no current, multiply the voltage, and push a large current out. The energy does not come from the voices: the controlled source gives it, and in a real amplifier that energy comes from the power supply. **An amplifier does not enlarge a signal; it lets a small signal control a large flow of energy.**

## Limits

A real output cannot go beyond its supply. Suppose the limits are ±5 V, and let two louder voices, 40 mV each, arrive at the same instant.

```ndsharp
double RealAmplifier(double a, double b) => Max(-5, Min(5, Amplify(a, b)));

var one = RealAmplifier(40e-3, 0);
var other = RealAmplifier(0, 40e-3);
Console.WriteLine($"one alone {one:F2} V, the other alone {other:F2} V, sum {one + other:F2} V, " +
                  $"together {RealAmplifier(40e-3, 40e-3):F2} V");
```

```text
one alone 3.39 V, the other alone 3.39 V, sum 6.77 V, together 5.00 V
```

Superposition is gone. Each voice alone is clean, but together they are cut, and the ear hears notes that nobody sang. That is distortion (chapter 7.7).

- **The gain is never exactly 200.** It changes from part to part and with temperature. Part 9 is about curing that.
- **Real amplifiers are slower than their model.** At high frequency $A$ falls (chapter 8.2).
- **Something always leaks backwards** from output to input. Our model has no such path.

## Exercises

1. A current source of 1 mA and a 5 V source with 2 kΩ in series feed the same 3 kΩ resistor. Find its voltage by superposition.
2. An amplifier has $R_i$ = 10 kΩ, $A$ = 100, $R_o$ = 100 Ω. The source has 10 kΩ, the load 100 Ω. What is the gain from source to load?
3. A controlled current source $i = g\,v$ is controlled by the voltage $v$ at **its own** two terminals, with the current flowing from $+$ to $-$. What component does it look like? Compute it for $g$ = 40 mA/V.

### Solutions

```ndsharp
// 1: with the voltage source off, 2k and 3k are in parallel; with the current source off, a divider
double a = 1e-3 * Par(2e3, 3e3), b = 5 * 3 / 5.0;
Console.WriteLine($"1.  {a:F1} V + {b:F1} V = {a + b:F1} V");

// 2: divider, gain, divider
Console.WriteLine($"2.  {10.0/(10+10) * 100 * 100/(100+100):F0}, a quarter of what the label says");

// 3: v/i = 1/g, whatever v is
Console.WriteLine($"3.  a resistor of {1/40e-3:F0} ohm");
```

```text
1.  1.2 V + 3.0 V = 4.2 V
2.  25, a quarter of what the label says
3.  a resistor of 25 ohm
```

## Summary

- Linear circuit: the response to many sources is the sum of the responses to each one. Powers do not add up that way.
- A controlled source stays on always. Its constant belongs to the matrix, not to the right side.
- First model of an amplifier: input resistance, gain, output resistance. All three decide what the load gets.

**Next:** [chapter 1.7](../07-nodal-analysis/lesson.m.md) stops drawing loops, and lets the computer write the equations.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for superposition. The values of microphones and amplifier are round numbers chosen for this lesson.
