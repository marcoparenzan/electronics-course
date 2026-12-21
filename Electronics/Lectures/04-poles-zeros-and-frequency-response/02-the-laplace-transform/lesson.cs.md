# 4.2 The Laplace transform

**Question.** A capacitor already at 2 V is switched to a 5 V supply through 1 kΩ. Can we find $v(t)$ without solving a differential equation?

**You need:** [chapter 4.1](../01-complex-frequency-s/lesson.m.md) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md). **You get:** the Laplace transform, its few rules, and initial conditions that enter by themselves.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply after $t = 0$ | 5 V |
| $v_0$ | voltage on the capacitor at $t=0$ | 2 V |
| $R, C$ | | 1 kΩ, 1 µF |
| $X(s)$ | transform of $x(t)$ | |

```ndsharp
Schematic("An RC with a charge already there",
    "vsource 0,3 0,0 @left V",
    "resistor 0,3 3,3 R",
    "capacitor 3,3 3,0 C",
    "wire 3,0 0,0",
    "voltage 4.5,2.6 4.5,0.4 v");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### The definition

$$X(s) = \int_0^\infty x(t)\,e^{-st}\,dt \tag{1}$$

It asks how much of the behaviour $e^{st}$ is in $x$. It exists when $\mathrm{Re}\,s$ is large enough to make the integrand die.

### Four transforms

$$1 \to \frac1s, \qquad e^{-at} \to \frac{1}{s+a}, \qquad t \to \frac1{s^2}, \qquad \sin\omega t \to \frac{\omega}{s^2+\omega^2} \tag{2}$$

The second: $\int_0^\infty e^{-(s+a)t}dt = 1/(s+a)$.

### The rule that does the work

Integrate (1) by parts, applied to $dx/dt$:

$$\mathcal L\left\{\frac{dx}{dt}\right\} = s\,X(s) - x(0) \tag{3}$$

A derivative becomes a multiplication by $s$, and the **initial value** appears on its own. The transform is also linear.

### Our circuit

Transform $RC\,v' + v = V$ (a step, so $V/s$):

$$RC\,(sV_C - v_0) + V_C = \frac{V}{s} \quad\Rightarrow\quad V_C(s) = \frac{V/s + RC\,v_0}{1 + sRC} \tag{4}$$

Split into known pieces with $a = 1/RC$:

$$V_C(s) = \frac{V}{s} - \frac{V - v_0}{s + a} \quad\Rightarrow\quad v(t) = V - (V - v_0)\,e^{-at} \tag{5}$$

The same as chapter 2.3, by algebra.

### The capacitor in the $s$ world

(3) applied to $i = C\,dv/dt$ gives $I = sC\,V_C - C v_0$: an impedance $1/(sC)$ **in series with a source** $v_0/s$. The companion model of chapter 2.7 is the discrete cousin of this.

## Compute

The transforms (2) by brute force: integrate (1) numerically for a few values of $s$.

```ndsharp
var j = Complex.ImaginaryOne;

Complex Laplace(Func<double, double> x, Complex s, double T)
{
    var t = Linspace(0, T, 200001);
    var values = t.Map(u => x(u) * Complex.Exp(-s * u));
    Complex sum = 0;
    for (int i = 1; i < t.Length; i++) sum += (values[i] + values[i - 1]) / 2 * (t[i] - t[i - 1]);
    return sum;
}

var pairs = new (Func<double, double> f, Func<Complex, Complex> F)[] {
    (t => 1, s => 1 / s),
    (t => Exp(-3 * t), s => 1 / (s + 3)),
    (t => t, s => 1 / (s * s)),
    (t => Sin(4 * t), s => 4 / (s * s + 16)) };
for (int k = 0; k < pairs.Length; k++)
{
    var s0 = 2 + j;
    Console.WriteLine($"pair {k + 1}: error {(Laplace(pairs[k].f, s0, 25) - pairs[k].F(s0)).Magnitude:0.0e+00}");
}
```

```text
pair 1: error 2.9e-09
pair 2: error 6.6e-09
pair 3: error 1.3e-09
pair 4: error 5.2e-09
```

```ndsharp
double V = 5, v0 = 2, R = 1e3, C = 1e-6;
var a = 1 / (R * C);
var t = Linspace(0, 6e-3, 601);
var v = t.Map(x => V - (V - v0) * Exp(-a * x));                     // (5)
NewFigure();
Plot(t.Map(x => 1000 * x), v, Blue, 2);
YLim(0, 5.5); XLabel("time (ms)"); YLabel("v (V)"); Title("From 2 V toward 5 V");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

## Check

**First:** the four pairs against their integrals. **Second:** (5) against the simulator with `ic=2`. **Third:** (4) evaluated at some $s$ equals the integral of (5).

```ndsharp
foreach (var (f, F) in pairs)
    Check((Laplace(f, 2 + j, 25) - F(2 + j)).Magnitude < 1e-6, "pair");
var sim = CircuitTran(new[] { "V1 a 0 step(0,5,0)", "R1 a b 1k", "C1 b 0 1u ic=2" }, 1e-6, 6e-3);
var vout = sim.NodeVoltages["b"];
Check(Abs(vout.Map(sim.Time, (y, x) => y - (V - (V - v0) * Exp(-a * x)))).Max() < 1e-4, "simulation");
var s = 800 + 300 * j;
var formula = (V / s + R * C * v0) / (1 + s * R * C);
var numeric = Laplace(x => V - (V - v0) * Exp(-a * x), s, 40e-3);
Check((numeric - formula).Magnitude < 1e-6 * formula.Magnitude, "(4)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes: $v(t) = 5 - 3e^{-t/1\,\text{ms}}$, from two lines of algebra on (4).

## Limits

- **Initial conditions at $0^-$ or $0^+$** must be chosen with care when the source contains impulses.
- **Only linear, constant circuits**: a switch changes the equations, so each interval is solved separately.
- **Not every signal has a transform**, for instance $e^{t^2}$.

## Exercises

1. Transform of $3e^{-2t} + 4$?
2. Invert $10/(s+5)$.
3. Invert $1/(s(s+1))$ by splitting it in two.

### Solutions

```ndsharp
Console.WriteLine("1.  3/(s+2) + 4/s");
Console.WriteLine("2.  10 exp(-5t)");
var s3 = 0.7;
Console.WriteLine($"3.  1/s - 1/(s+1), so 1 - exp(-t);  check at s = 0.7: {1/(s3*(s3+1)):F6} = {1/s3 - 1/(s3+1):F6}");
```

```text
1.  3/(s+2) + 4/s
2.  10 exp(-5t)
3.  1/s - 1/(s+1), so 1 - exp(-t);  check at s = 0.7: 0.840336 = 0.840336
```

## Summary

- $X(s) = \int_0^\infty x e^{-st}dt$.
- A derivative becomes $sX - x(0)$.
- Algebra, then split into known pieces.

**Next:** [chapter 4.3](../03-the-transfer-function/lesson.m.md) keeps only what belongs to the circuit: the transfer function.

**Further reading** (not consulted while writing this lesson). Any introduction to signals and systems; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, for the circuits.
