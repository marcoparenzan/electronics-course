# 2.6 Integrating in time

**Question.** We know the voltage now and the rule for its slope. How do we step forward in time, and can the steps be too large?

**You need:** [chapter 2.3](../03-rc-time-constant/lesson.m.md) (RC) and [chapter 2.5](../05-rlc-oscillation-and-damping/lesson.m.md) (RLC). **You get:** three integration methods, how accurate and how stable each one is, and why a circuit simulator uses the third.

## The circuit

The test circuit is the discharge of an RC: one state $v$, with $v' = -v/\tau$. The answer is known, $v_0 e^{-t/\tau}$, so every error can be measured.

| Symbol | Meaning |
|---|---|
| $h$ | time step |
| $v_n$ | approximation of $v(nh)$ |
| $\tau$ | time constant, 1 ms |

```ndsharp
Schematic("RC discharge",
    "capacitor 0,3 0,0 @left C",
    "wire 0,3 3,3",
    "resistor 3,3 3,0 R",
    "wire 3,0 0,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

For $v' = f(v)$, the exact step is $v_{n+1} = v_n + \int_{t_n}^{t_{n+1}} f\,dt$. The methods differ in how they estimate the integral.

### Forward Euler

Use the slope at the **start** of the step:

$$v_{n+1} = v_n + h\,f(v_n) = \left(1 - \frac{h}{\tau}\right) v_n \tag{1}$$

Simple: each new value comes directly from the old one. The method is **explicit**.

### Backward Euler

Use the slope at the **end**:

$$v_{n+1} = v_n + h\,f(v_{n+1}) \quad\Rightarrow\quad v_{n+1} = \frac{v_n}{1 + h/\tau} \tag{2}$$

The unknown appears on both sides: an equation must be solved at every step. The method is **implicit**.

### Trapezoidal

Average the two slopes:

$$v_{n+1} = v_n + \frac h2\,\big(f(v_n) + f(v_{n+1})\big) \quad\Rightarrow\quad v_{n+1} = \frac{1 - h/2\tau}{1 + h/2\tau}\,v_n \tag{3}$$

### Stability

Each method multiplies by a fixed factor $g$. The true solution multiplies by $e^{-h/\tau} < 1$, so we need $|g| < 1$.

- (1): $|1 - h/\tau| < 1$ only if $h < 2\tau$. Above that, the computed voltage **grows**, although the circuit discharges.
- (2) and (3): $|g| < 1$ for **every** $h > 0$.

### Accuracy

Expand in $x = h/\tau$. The exact factor is $1 - x + x^2/2 - x^3/6 + \dots$. Euler's factors match the first two terms: the error of one step is of order $h^2$, and after $T/h$ steps it is of order $h$. The trapezoidal factor $1 - x + x^2/2 - x^3/4$ matches three: global error of order $h^2$.

## Compute

A step of 0.5 ms, half of $\tau$.

```ndsharp
double tau = 1e-3, v0 = 5;

double GFe(double x) => 1 - x;                          // (1)
double GBe(double x) => 1 / (1 + x);                    // (2)
double GTr(double x) => (1 - x / 2) / (1 + x / 2);      // (3)

var h = 0.5e-3;
var n = Arange(11);
var t = n.Map(k => 1000 * k * h);                       // ms
var tt = Linspace(0, 5e-3, 300);

NewFigure();
Plot(tt.Map(x => 1000 * x), tt.Map(x => v0 * Exp(-x / tau)), Black, 2, label: "exact");
Plot(t, n.Map(k => v0 * Pow(GFe(h / tau), k)), Orange, style: "o-", label: "forward Euler");
Plot(t, n.Map(k => v0 * Pow(GBe(h / tau), k)), Blue, style: "s-", label: "backward Euler");
Plot(t, n.Map(k => v0 * Pow(GTr(h / tau), k)), "#339966", style: "x-", label: "trapezoidal");
Legend();
XLabel("time (ms)"); YLabel("voltage (V)"); Title("Three methods, step of half a time constant");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-005-1.png)

```ndsharp
foreach (var x in new[] { 0.5, 1.9, 2.1 })
    Console.WriteLine($"h = {x:F1} tau:  factors  forward {GFe(x),6:F3}   backward {GBe(x),6:F3}   trapezoidal {GTr(x),6:F3}");
```

```text
h = 0.5 tau:  factors  forward  0.500   backward  0.667   trapezoidal  0.600
h = 1.9 tau:  factors  forward -0.900   backward  0.345   trapezoidal  0.026
h = 2.1 tau:  factors  forward -1.100   backward  0.323   trapezoidal -0.024
```

At $h = 2.1\tau$ forward Euler has a factor below $-1$: the values alternate and grow. The others stay bounded, although they are not accurate. **Stable does not mean right.**

### How the error falls

```ndsharp
var hs = new[] { 0.1, 0.05, 0.025, 0.0125 }.Map(x => tau * x);
var T = 2e-3;
var methods = new Func<double, double>[] { GFe, GBe, GTr };
var err = methods.Map(g => hs.Map(step => Abs(v0 * Pow(g(step / tau), Round(T / step)) - v0 * Exp(-T / tau))));
var ratiosH = hs.Map(s => s / tau);
NewFigure();
Loglog(ratiosH, err[0], style: "o-", label: "forward");
Loglog(ratiosH, err[1], style: "s-", label: "backward");
Loglog(ratiosH, err[2], style: "x-", label: "trapezoidal");
Legend("lower right");
XLabel("step / time constant"); YLabel("error at 2 ms (V)"); Title("Error against step size");
ShowFigure();
var ratio = err.Map(e => Arange(e.Length - 1).Map(k => e[(int)k] / e[(int)k + 1]));
foreach (var row in ratio)
    Console.WriteLine(Show(row, "F8"));
```

![Figure 3](lesson.cs_images/cell-008-1.png)

```text
[2.01646977 2.00829173 2.00415715]
[1.98324193 1.99163817 1.99582545]
[4.00200208 4.00050013 4.00012501]
```

Halve the step and Euler's error halves; the trapezoidal error drops to a quarter. That is order 1 and order 2.

### An oscillator: where stability is subtle

For an LC circuit without resistance the energy $\tfrac12 C v^2 + \tfrac12 L i^2$ is constant forever. What do the methods do with it? With $C = L = 1$, the equations are $v' = i$, $i' = -v$.

```ndsharp
var A = Matrix([0, 1], [-1, 0]);
var hr = 0.1;

double[,] Combine(double[,] a, double b)                 // I + b a
{
    var m = Identity(a.GetLength(0));
    for (int r = 0; r < m.GetLength(0); r++)
        for (int c = 0; c < m.GetLength(1); c++)
            m[r, c] += b * a[r, c];
    return m;
}

var G = new[] { Combine(A, hr), Inverse(Combine(A, -hr)), Multiply(Inverse(Combine(A, -hr / 2)), Combine(A, hr / 2)) };     // matrices of (1), (2), (3)
var names = new[] { "forward", "backward", "trapezoidal" };
for (int m = 0; m < 3; m++)
{
    var y = new[] { 1.0, 0.0 };
    for (int k = 0; k < 628; k++)                                   // about ten periods
        y = Multiply(G[m], y);
    Console.WriteLine($"{names[m],-12} energy after ten periods: {y[0]*y[0] + y[1]*y[1]:F4} of the start");
}
```

```text
forward      energy after ten periods: 517.3956 of the start
backward     energy after ten periods: 0.0019 of the start
trapezoidal  energy after ten periods: 1.0000 of the start
```

Forward Euler invents energy, backward Euler destroys it, the trapezoidal rule keeps it exactly. This is why circuit simulators use the trapezoidal rule.

## Check

**First check:** the methods written as loops must give the powers of the factors. **Second:** `Ode`, a higher-order explicit method with adaptive steps, on a **stiff** problem: two time constants, 1 µs and 1 s. **Third:** our simulator with both methods.

```ndsharp
var hh = 0.5e-3;
double[] v = { v0, v0, v0 };
for (int k = 0; k < 10; k++)
{
    v[0] = v[0] + hh * (-v[0] / tau);                               // (1)
    v[1] = v[1] / (1 + hh / tau);                                   // (2)
    v[2] = (v[2] + hh / 2 * (-v[2] / tau)) / (1 + hh / (2 * tau));  // (3)
}
var factors = methods.Map(g => g(hh / tau));
Check(Abs(v.Map(factors, (a, g) => a - v0 * Pow(g, 10))).Max() < 1e-12, "loops and factors");
Check(Abs(ratio[0][^1] - 2) < 0.1 && Abs(ratio[1][^1] - 2) < 0.1 && Abs(ratio[2][^1] - 4) < 0.1, "orders");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

A stiff problem is one with very different time constants. The fast one dies at once, but an explicit method must still use steps smaller than it, for the whole duration.

```ndsharp
double fast = 1e-6, slow = 1;
var solution = Ode((time, y) => new[] { -y[0] / fast, -y[1] / slow }, 0, 0.01, new[] { 1.0, 1 });
Console.WriteLine($"the ODE solver needed {solution.T.Length} points for 10 ms");
var sim = CircuitTran(new[] { "R1 a 0 1k", "C1 a 0 1n ic=1", "R2 b 0 1meg", "C2 b 0 1u ic=1" }, 1e-3, 1);
var slowNode = sim.NodeVoltages["b"];
Console.WriteLine($"trapezoidal: {sim.Time.Length} points for 1 s, error at the end {Abs(slowNode[^1] - Exp(-1)):0.0e+00} V");
Console.WriteLine("fast_node = " + Show(sim.NodeVoltages["a"].Take(5), "G8"));

var eu = CircuitTran(new[] { "R1 a 0 1k", "C1 a 0 1n ic=1" }, 1e-3, 5e-3, true);
Console.WriteLine("euler_node = " + Show(eu.NodeVoltages["a"], "G8"));
```

```text
the ODE solver needed 3033 points for 10 ms
trapezoidal: 1001 points for 1 s, error at the end 3.1e-08 V
fast_node = [0.9999995 -0.99600749 0.99203141 -0.9880712 0.98412681]
euler_node = [0.9999995 0.000999001 9.98003E-07 9.9700599E-10 9.9600998E-13 9.9501497E-16]
```

The simulator takes steps a thousand times longer than the fast time constant and gets the slow part right. But look at the fast node: with the trapezoidal rule it does not die, it **alternates**, because the factor in (3) is close to $-1$. It is bounded but wrong. Backward Euler, with a factor close to 0, gives the honest answer. Simulators often use backward Euler for the first step after a jump.

### Answer

Each value follows from the previous one by (1), (2) or (3). Forward Euler has a maximum step, $2\tau$; the implicit methods have none, but accuracy still sets one: for 1% error use steps of about a tenth of the fastest time that matters.

## Limits

- **Stability for one test equation is not the whole story** for nonlinear circuits.
- **A fixed step wastes time** when the circuit is calm. Real simulators and `Ode` adapt it from an estimate of the error.
- **Jumps need care**: a step that straddles a switching instant loses accuracy (chapter 15.7).

## Exercises

1. What is the largest step for which forward Euler on $\tau$ = 3 ms stays stable?
2. Compute $v$ after 4 steps of backward Euler with $h = \tau$, starting from 8 V.
3. With forward Euler and $h = \tau$, what happens? Why is that not acceptable although it is stable?

### Solutions

```ndsharp
Console.WriteLine($"1.  {2*3:G6} ms");
Console.WriteLine($"2.  {8/Pow(2, 4):G6} V");
Console.WriteLine($"3.  factor {GFe(1):G6}: the voltage reaches zero in one step, the true one is {100*Exp(-1):F0}%");
```

```text
1.  6 ms
2.  0.5 V
3.  factor 0: the voltage reaches zero in one step, the true one is 37%
```

## Summary

- Forward Euler: explicit, first order, stable only for $h < 2\tau$.
- Backward Euler: implicit, first order, always stable, damps.
- Trapezoidal: implicit, second order, always stable, keeps energy, can ring on jumps.

**Next:** [chapter 2.7](../07-companion-models/lesson.m.md) turns a capacitor into a resistor and a source, and the simulator of part 1 learns time.

**Further reading** (not consulted while writing this lesson). The three methods are standard numerical analysis; their use in circuit simulation follows the SPICE family of programs. The code is written for this lesson.
