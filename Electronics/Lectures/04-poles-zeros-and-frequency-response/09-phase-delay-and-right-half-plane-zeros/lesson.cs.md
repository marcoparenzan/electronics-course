# 4.9 Phase, delay and right-half-plane zeros

**Question.** Two systems have exactly the same gain at every frequency. One of them, asked to go up, first goes **down**. How is that possible?

**You need:** [chapter 4.6](../06-bode-plots-one-pole-one-zero/lesson.m.md) and [chapter 4.5](../05-from-poles-to-time-response/lesson.m.md). **You get:** minimum phase, group delay, the all-pass, and the meaning of a zero in the right half plane.

## The circuit

A bridge with a resistor and a capacitor, taken between its two midpoints, is an all-pass.

| Symbol | Meaning |
|---|---|
| $z$ | zero frequency |
| $p$ | pole frequency |
| $\tau_g = -d\varphi/d\omega$ | group delay |

```ndsharp
Schematic("The first-order all-pass bridge",
    "acsource 0,3 0,0 @left V_{in}",
    "wire 0,3 6,3",
    "resistor 3,3 3,1.5 @left R",
    "capacitor 3,1.5 3,0 @left C",
    "resistor 6,3 6,1.5 R_1",
    "resistor 6,1.5 6,0 R_1",
    "wire 0,0 6,0",
    "voltage 3.6,1.5 5.4,1.5 v");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Mirror zeros

$$H_1(s) = \frac{1 + s/z}{(1+s/p)^2}, \qquad H_2(s) = \frac{1 - s/z}{(1+s/p)^2} \tag{1}$$

On the frequency axis $\lvert 1 - j\omega/z\rvert = \lvert 1 + j\omega/z\rvert$: **same magnitude**. The phases are opposite: $\pm\arctan(\omega/z)$. A zero with positive real part gives less phase than it could, so it is called **non-minimum phase**.

### In time

$H_2 = H_1 - \dfrac{2s/z}{(1+s/p)^2}$: the step response of $H_2$ is that of $H_1$ minus twice the slope of the response of $1/(1+s/p)^2$, divided by $z$. At the start the slope is positive and the output is pulled **down** before it goes up.

### The all-pass

With the output between the midpoints,

$$H(s) = \frac{1}{1 + sRC} - \frac12 = \frac12\,\frac{1 - sRC}{1 + sRC} \tag{2}$$

Gain 1/2 everywhere; phase from 0 to −180°.

### Delay

A sine of frequency $\omega$ is delayed by $-\varphi/\omega$; a narrow group of frequencies by $\tau_g = -d\varphi/d\omega$. For (2), $\tau_g = 2RC/(1 + \omega^2R^2C^2)$.

## Compute

```ndsharp
double p = 1000, z = 1000;
var t = Linspace(0, 8e-3, 801);
var y0 = t.Map(x => 1 - Exp(-p * x) * (1 + p * x));             // step of 1/(1+s/p)^2
var slope = t.Map(x => p*p * x * Exp(-p * x));                  // its derivative
var y1 = y0.Map(slope, (a, b) => a + b / z);                    // H1
var y2 = y0.Map(slope, (a, b) => a - b / z);                    // H2
var ms = t.Map(x => 1000 * x);

NewFigure();
Plot(ms, y1, Blue, 2, label: "zero on the left");
Plot(ms, y2, Orange, 2, label: "zero on the right");
Plot(new double[] { 0, 8 }, new double[] { 0, 0 }, Black, style: ":");
Legend("lower right");
XLabel("time (ms)"); YLabel("step response"); Title("Same gain at all frequencies, different behaviour");
ShowFigure();
Console.WriteLine($"lowest value of the right-half-plane one: {y2.Min():F3}");
```

![Figure 2](lesson.cs_images/cell-005-1.png)

```text
lowest value of the right-half-plane one: -0.213
```

```ndsharp
var j = Complex.ImaginaryOne;
double R = 1e3, C = 1e-6;
var w = Logspace(1, 5, 301);
var H = w.Map(x => 0.5 * (1 - j * x * R * C) / (1 + j * x * R * C));                    // (2)
var tg = w.Map(x => 2 * R * C / (1 + Pow(x * R * C, 2)));

NewFigure(6.2, 6);
Subplot(2, 1, 1);
Semilogx(w, Degrees(Angle(H)), Blue, 2);
YLabel("phase (degrees)"); Title("All-pass: gain 1/2 everywhere");
Subplot(2, 1, 2);
Semilogx(w, tg.Map(x => 1000 * x), Orange, 2);
YLabel("group delay (ms)"); XLabel("angular frequency (rad/s)");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-006-1.png)

## Check

**First:** equal magnitudes of $H_1$ and $H_2$. **Second:** the bridge through the circuit solver against (2). **Third:** the group delay formula against the numerical derivative of the phase. **Fourth:** the step of $H_2$ against a simulation by `Ode`.

```ndsharp
var s = w.Map(x => j * x);
Check(s.Map(x => Abs(((1 + x / z) / Complex.Pow(1 + x / p, 2)).Magnitude - ((1 - x / z) / Complex.Pow(1 + x / p, 2)).Magnitude)).Max() < 1e-12, "magnitudes");
var lib = CircuitAc(new[] { "V1 a 0 1", "R1 a b 1k", "C1 b 0 1u", "R2 a c 10k", "R3 c 0 10k" }, w.Map(x => x / (2 * PI)));
Check(Enumerable.Range(0, w.Length).Max(k => (lib.NodeVoltages["b"][k] - lib.NodeVoltages["c"][k] - H[k]).Magnitude) < 1e-12, "bridge");
var phi = Angle(H);
var numeric = Diff(phi).Map(Diff(w), (a, b) => -a / b);
Check(Enumerable.Range(0, numeric.Length).Max(k => Abs(numeric[k] - (tg[k] + tg[k + 1]) / 2)) < 0.01 * tg.Max(), "delay");
var solution = Ode((time, x) => new[] { x[1], p*p * (1 - x[0]) - 2 * p * x[1] }, 0, 8e-3, new[] { 0.0, 0 }, rtol: 1e-9, atol: 1e-9);
var tn = solution.T;
var model = tn.Map(x => 1 - Exp(-p * x) * (1 + p * x) - p*p * x * Exp(-p * x) / z);
Check(Enumerable.Range(0, tn.Length).Max(k => Abs(solution.Y[0][k] - solution.Y[1][k] / z - model[k])) < 1e-5, "step");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The two differ only in phase. The one with the zero on the right first goes to −0.21 before it climbs to 1. In a feedback loop such a system is hard to control: correcting an error first makes it worse. The boost converter has exactly this (chapter 15.8).

## Limits

- **Real delays** (transport, computation) are not ratios of polynomials; an all-pass only approximates them.
- **Group delay is not the delay of a sharp edge**, only of narrow groups of frequencies.

## Exercises

1. Phase of (2) at $\omega = 1/RC$?
2. Low-frequency delay of the bridge with 1 kΩ and 1 µF?
3. Is $H = (s+5)/(s+10)$ minimum phase?

### Solutions

```ndsharp
Console.WriteLine($"1.  {(0.5*new Complex(1, -1)/new Complex(1, 1)).Phase*180/PI:F0} degrees");
Console.WriteLine($"2.  {2*1e3*1e-6*1000:F1} ms");
Console.WriteLine("3.  yes: zero at -5 and pole at -10 are both on the left");
```

```text
1.  -90 degrees
2.  2.0 ms
3.  yes: zero at -5 and pole at -10 are both on the left
```

## Summary

- The magnitude does not determine the phase, unless the system is minimum phase.
- A right-half-plane zero gives an initial response in the wrong direction.
- Group delay is the slope of the phase.

**Next:** [chapter 4.10](../10-poles-of-a-circuit-from-its-matrix/lesson.m.md) gets the poles straight from the circuit matrix.

**Further reading** (not consulted while writing this lesson). Any introduction to control or to signals and systems.
