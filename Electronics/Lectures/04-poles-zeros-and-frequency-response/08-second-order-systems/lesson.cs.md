# 4.8 Second-order systems

**Question.** An RLC filter overshoots by 30% on a step. How high is its resonance peak, and where are its poles?

**You need:** [chapter 4.7](../07-bode-plots-putting-the-pieces-together/lesson.m.md) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md). **You get:** one number, $\zeta$, seen three ways: poles, step response, frequency response.

## The circuit

| Symbol | Meaning |
|---|---|
| $\omega_0$ | natural frequency |
| $\zeta$ | damping ratio, $1/(2Q)$ |

```ndsharp
Schematic("The standard second-order low-pass",
    "acsource 0,3 0,0 @left V_{in}",
    "resistor 0,3 2,3 R",
    "inductor 2,3 4,3 L",
    "capacitor 4,3 4,0 C",
    "wire 4,0 0,0",
    "voltage 5.5,2.6 5.5,0.4 v_{out}");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

$$H(s) = \frac{\omega_0^2}{s^2 + 2\zeta\omega_0 s + \omega_0^2} \tag{1}$$

### Poles

$$p = \omega_0\left(-\zeta \pm j\sqrt{1 - \zeta^2}\right) \tag{2}$$

They lie on a circle of radius $\omega_0$; $\cos\theta = \zeta$, with $\theta$ the angle from the negative real axis.

### Step

$$M_p = e^{-\pi\zeta/\sqrt{1-\zeta^2}} \tag{3}$$

(the overshoot, chapter 2.5), reached at $t_p = \pi/(\omega_0\sqrt{1-\zeta^2})$.

### Frequency

With $u = \omega/\omega_0$, $\lvert H\rvert^2 = 1/[(1-u^2)^2 + 4\zeta^2u^2]$. The bottom is smallest at $u^2 = 1 - 2\zeta^2$, which exists for $\zeta < 0.707$:

$$\lvert H\rvert_{peak} = \frac{1}{2\zeta\sqrt{1-\zeta^2}}, \qquad \omega_{peak} = \omega_0\sqrt{1 - 2\zeta^2} \tag{4}$$

At $\omega_0$ itself $\lvert H\rvert = 1/(2\zeta) = Q$. For $\zeta \ge 0.707$ there is no peak: $0.707$ is the **flattest** response.

## Compute

Invert (3) from $M_p = 0.3$.

```ndsharp
var Mp = 0.3;
var zeta = -Log(Mp) / Sqrt(PI*PI + Log(Mp) * Log(Mp));
var peak = 1 / (2 * zeta * Sqrt(1 - zeta*zeta));
var peakDb = 20 * Log10(peak);
double w0 = 1;
var p = Roots(1, 2 * zeta * w0, w0*w0);
Console.WriteLine($"zeta = {zeta:G5}, peak = {peak:G5} = {peakDb:G5} dB");
Console.WriteLine("poles = " + Show(p));
```

```text
zeta = 0.35786, peak = 1.4963 = 3.5003 dB
poles = [-0.357857+0.933776j, -0.357857-0.933776j]
```

```ndsharp
var j = Complex.ImaginaryOne;
double[] zs = { 0.1, 0.358, 0.707, 1.5 };
string[] colors = { Orange, Blue, Black, "#8c8c8c" };
string[] labels = { "z = 0.1", "0.36 (ours)", "0.71", "1.5" };
var t = Linspace(0, 25, 1001);
var u = Logspace(-1, 1, 401);
NewFigure(6.2, 7);
Subplot(2, 1, 1);
for (int k = 0; k < 4; k++)
{
    var z = zs[k];
    double[] y;
    if (z < 1)
    {
        var wd = Sqrt(1 - z*z);
        y = t.Map(x => 1 - Exp(-z * x) * (Cos(wd * x) + z / wd * Sin(wd * x)));
    }
    else
    {
        var r = Roots(1, 2 * z, 1);
        y = t.Map(x => (1 + (r[1] * Complex.Exp(r[0] * x) - r[0] * Complex.Exp(r[1] * x)) / (r[0] - r[1])).Real);
    }
    Plot(t, y, colors[k], 2, label: labels[k]);
}
Legend("lower right"); Title("Step response, time in units of 1/w0");
Subplot(2, 1, 2);
for (int k = 0; k < 4; k++)
    Semilogx(u, u.Map(x => 20 * Log10(1 / (1 - x*x + 2 * j * zs[k] * x).Magnitude)), colors[k], 2);
XLabel("frequency / w0"); YLabel("gain (dB)"); Title("Frequency");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

## Check

**Three measurements of one $\zeta$:** the overshoot from a simulation, the peak from a sweep, the pole angle. They must give the same number.

```ndsharp
var R = 2 * zeta;                               // with L = 1 and C = 1, w0 = 1
var sim = CircuitTran(new[] { "V1 a 0 step(0,1,0)", $"R1 a b {R:G12}", "L1 b c 1", "C1 c 0 1" }, 1e-3, 30);
var over = sim.NodeVoltages["c"].Max() - 1;
var ac = CircuitAc(new[] { "V1 a 0 1", $"R1 a b {R:G12}", "L1 b c 1", "C1 c 0 1" }, Linspace(0.05, 0.3, 5001));
var found = Abs(ac.NodeVoltages["c"]).Max();
Console.WriteLine($"over = {over:G5}, found = {found:G5}");
Check(Abs(over - Mp) < 1e-4, "overshoot");
Check(Abs(found - peak) < 1e-5, "peak");
Check(Abs(-p[0].Real / p[0].Magnitude - zeta) < 1e-12, "pole angle");
Console.WriteLine("all checks passed");
```

```text
over = 0.3, found = 1.4963
all checks passed
```

### Answer

$\zeta = 0.358$, peak 1.50 (3.5 dB) and poles at $-0.358\,\omega_0 \pm 0.934\,j\,\omega_0$.

## Limits

- **Formulas (3) and (4) are for this standard form**, with no zeros. A zero changes the overshoot.
- **Higher-order systems** behave like this only when one pair dominates (chapter 4.5).
- **Saturation** clips real overshoots.

## Exercises

1. Overshoot for $\zeta = 0.5$?
2. Which $\zeta$ gives a peak of 2 (6 dB)?
3. Time of the first peak with $\omega_0 = 1000$ rad/s and $\zeta = 0.5$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {100*Exp(-PI*0.5/Sqrt(0.75)):F1}%");
var z2 = FindRoot(z => 1 / (2 * z * Sqrt(1 - z*z)) - 2, 0.05, 0.6);
Console.WriteLine($"2.  {z2:F3}");
Console.WriteLine($"3.  {1000*PI/(1000*Sqrt(0.75)):F2} ms");
```

```text
1.  16.3%
2.  0.259
3.  3.63 ms
```

## Summary

- Poles on a circle of radius $\omega_0$ at $\cos\theta = \zeta$.
- Less damping: more overshoot, higher peak.
- $\zeta = 0.707$ is the flattest response.

**Next:** [chapter 4.9](../09-phase-delay-and-right-half-plane-zeros/lesson.m.md) looks at what magnitude does not show.

**Further reading** (not consulted while writing this lesson). Any introduction to control.
