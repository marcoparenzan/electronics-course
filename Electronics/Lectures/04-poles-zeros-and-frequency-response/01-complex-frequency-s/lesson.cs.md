# 4.1 Complex frequency s

**Question.** A tuned circuit is struck once and rings. How long does it ring, and how many oscillations do we see?

**You need:** [chapter 3.2](../../03-complex-numbers-and-alternating-current/02-eulers-formula-and-phasors/lesson.m.md) (Euler's formula) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md) (RLC). **You get:** one number, $s$, that describes growth, decay and oscillation together.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $s = \sigma + j\omega$ | complex frequency | 1/s |
| $\sigma$ | rate of growth (negative: decay) | 1/s |
| $\omega$ | angular frequency of the oscillation | rad/s |
| $L, C, R$ | a coil, a capacitor, losses | 1 mH, 1 µF, 2 Ω |

```ndsharp
Schematic("A charged capacitor left to itself",
    "capacitor 0,3 0,0 @left C",
    "resistor 0,3 3,3 R",
    "inductor 3,3 3,0 L",
    "wire 3,0 0,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### One exponential for everything

With $s = \sigma + j\omega$, Euler's formula gives

$$e^{st} = e^{\sigma t}\,(\cos\omega t + j\sin\omega t) \tag{1}$$

The real part of $A e^{st}$ is an oscillation at $\omega$ inside an envelope $e^{\sigma t}$. $\sigma < 0$ dies away, $\sigma > 0$ grows, $\omega = 0$ does not oscillate. So each point of the plane of $s$ is a kind of behaviour.

### The natural response

Nothing drives the loop. Kirchhoff: $L\,di/dt + R i + \frac1C\int i\,dt = 0$. Try $i = I e^{st}$: a derivative gives a factor $s$, an integral $1/s$:

$$\left(sL + R + \frac{1}{sC}\right) I = 0 \tag{2}$$

For a current other than zero the bracket must vanish:

$$LC\,s^2 + RC\,s + 1 = 0 \tag{3}$$

The roots are the **natural frequencies** of the circuit. With complex roots $\sigma \pm j\omega_d$ the voltage is

$$v(t) = V_0\,e^{\sigma t}\left(\cos\omega_d t - \frac{\sigma}{\omega_d}\sin\omega_d t\right), \qquad \sigma = -\frac{R}{2L} \tag{4}$$

### How long, how many

The envelope falls by $e$ every $1/\lvert\sigma\rvert$ seconds and is below 1% after about $4.6/\lvert\sigma\rvert$. In that time there are $4.6\,f_d/\lvert\sigma\rvert$ oscillations, close to $1.5\,Q$ with $Q = \omega_0 L/R$ (chapter 3.6).

## Compute

```ndsharp
double L = 1e-3, C = 1e-6, R = 2, V0 = 1;
var s = Roots(L * C, R * C, 1);                 // (3)
double sigma = s[0].Real, wd = Abs(s[0].Imaginary);
var t1 = Log(100) / Abs(sigma);                 // down to 1 per cent
var Q = Sqrt(L / C) / R;
Console.WriteLine("s = " + Show(s));
Console.WriteLine($"rings for {1000*t1:F2} ms, {t1*wd/(2*PI):F1} oscillations (1.5 Q = {1.5*Q:F1})");
```

```text
s = [-1000+31607j, -1000-31607j]
rings for 4.61 ms, 23.2 oscillations (1.5 Q = 23.7)
```

```ndsharp
var t = Linspace(0, 6e-3, 2001);
var v = t.Map(x => V0 * Exp(sigma * x) * (Cos(wd * x) - sigma / wd * Sin(wd * x)));     // (4)
var ms = t.Map(x => 1000 * x);
NewFigure();
Plot(ms, v, Blue);
Plot(ms, t.Map(x => V0 * Exp(sigma * x)), Orange);
Plot(ms, t.Map(x => -V0 * Exp(sigma * x)), Orange);
XLabel("time (ms)"); YLabel("capacitor voltage (V)"); Title("A decaying oscillation and its envelope");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

### A map of behaviours

```ndsharp
NewFigure(6.2, 6.2);
var u = Linspace(0, 1, 300);
double[] sigmas = { -4, 0, 2.5 }, omegas = { 0, 25 };
for (int row = 0; row < 2; row++)
    for (int col = 0; col < 3; col++)
    {
        Subplot(2, 3, row * 3 + col + 1);
        var y = u.Map(x => Complex.Exp(new Complex(sigmas[col], omegas[row]) * x).Real);
        Plot(u, y, Blue);
        Title($"s = {sigmas[col]:G6} + j{omegas[row]:G6}");
    }
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-008-1.png)

## Check

**First:** (4) against simulator of chapter 2.7, through the library. **Second:** the roots satisfy (3). **Third:** count the zero crossings of the computed curve.

```ndsharp
Check(s.Map(r => (L * C * r * r + R * C * r + 1).Magnitude).Max() < 1e-9, "roots");
var sim = CircuitTran(new[] { "C1 a 0 1u ic=1", "R1 a b 2", "L1 b 0 1m" }, 5e-7, 6e-3);
var va = sim.NodeVoltages["a"];
var model = sim.Time.Map(x => V0 * Exp(sigma * x) * (Cos(wd * x) - sigma / wd * Sin(wd * x)));
Check(Abs(va.Map(model, (a, b) => a - b)).Max() < 1e-3, "simulation");
var w = v.At(Find(t, x => x <= t1));
var crossings = Find(w.Length - 1, k => w[k] * w[k + 1] < 0).Length;
Check(Abs(crossings / 2.0 - t1 * wd / (2 * PI)) <= 1, "oscillations");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

4.6 ms, about 23 oscillations: $1.5\,Q$ with $Q = 16$.

## Limits

- **Real coils lose more at high frequency**, so $R$ is not constant.
- **A growing response** ($\sigma > 0$) needs a source of energy inside the circuit (chapter 9.4).
- Only linear circuits have exponential natural responses.

## Exercises

1. Where is $s$ for a constant voltage? For a pure 50 Hz sine?
2. A signal halves every 2 ms. What is $\sigma$?
3. Which $R$ makes our circuit stop oscillating?

### Solutions

```ndsharp
Console.WriteLine($"1.  s = 0;  s = +j{2*PI*50:F1} and -j{2*PI*50:F1}");
Console.WriteLine($"2.  {-Log(2)/2e-3:F1} per second");
Console.WriteLine($"3.  {2*Sqrt(L/C):F1} ohm");
```

```text
1.  s = 0;  s = +j314.2 and -j314.2
2.  -346.6 per second
3.  63.2 ohm
```

## Summary

- $e^{st}$ with $s = \sigma + j\omega$ covers decay, growth and oscillation.
- Natural frequencies are the roots of the circuit's polynomial.
- $\sigma$ says how fast it dies, $\omega$ how fast it swings.

**Next:** [chapter 4.2](../02-the-laplace-transform/lesson.m.md) uses $e^{st}$ to turn differential equations into algebra.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on transients; any introduction to signals and systems.
