# 3.2 Euler's formula and phasors

**Question.** Two voltages of the same frequency, $3\cos(\omega t)$ and $4\cos(\omega t + 90°)$, are added. What is the result?

**You need:** [chapter 3.1](../01-complex-numbers-as-rotations/lesson.m.md) and the derivative of [chapter 2.1](../../02-circuits-with-memory/01-the-capacitor/lesson.m.md). **You get:** Euler's formula and the phasor, which replaces a sine wave by one complex number.

## The circuit

Two sources in series. All frequencies are equal.

| Symbol | Meaning |
|---|---|
| $\omega = 2\pi f$ | angular frequency, rad/s |
| $V$ | amplitude |
| $\varphi$ | phase |
| $\tilde V = V e^{j\varphi}$ | phasor: amplitude and phase in one number |

```ndsharp
Schematic("Two sources in series",
    "acsource 0,2 0,0 @left v_1",
    "acsource 0,4 0,2 @left v_2",
    "resistor 3,4 3,0 R",
    "wire 0,4 3,4",
    "wire 3,0 0,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Euler's formula

Consider $z(\theta) = \cos\theta + j\sin\theta$, a point on the unit circle. Its derivative is

$$\frac{dz}{d\theta} = -\sin\theta + j\cos\theta = j\,(\cos\theta + j\sin\theta) = j z \tag{1}$$

The exponential is the function whose derivative is itself times a constant: $e^{j\theta}$ satisfies (1) and both are 1 at $\theta = 0$. So they are the same:

$$e^{j\theta} = \cos\theta + j\sin\theta \tag{2}$$

The velocity $jz$ is at a right angle to the position: that is uniform motion on a circle. At $\theta = \pi$ we get $e^{j\pi} = -1$.

### A cosine as a shadow

Take $\theta = \omega t$: a point turning with constant speed. Its real part is $\cos\omega t$. For any amplitude and phase:

$$v(t) = V\cos(\omega t + \varphi) = \mathrm{Re}\left\{ V e^{j\varphi}\, e^{j\omega t} \right\} = \mathrm{Re}\{\tilde V e^{j\omega t}\} \tag{3}$$

The factor $\tilde V = Ve^{j\varphi}$ is the **phasor**. The factor $e^{j\omega t}$ is common to all signals of that frequency, so we leave it out.

### Adding

Real parts add, so

$$v_1 + v_2 = \mathrm{Re}\{(\tilde V_1 + \tilde V_2)e^{j\omega t}\} \tag{4}$$

Adding sine waves of one frequency is adding arrows.

### The derivative

$$\frac{d}{dt}\,\mathrm{Re}\{\tilde V e^{j\omega t}\} = \mathrm{Re}\{j\omega\tilde V e^{j\omega t}\} \tag{5}$$

**Differentiating is multiplying by $j\omega$.** This is why the next chapters have no differential equations left.

## Compute

```ndsharp
var j = Complex.ImaginaryOne;
var V1 = 3 * Complex.Exp(j * 0);
var V2 = 4 * Complex.Exp(j * PI / 2);
var V = V1 + V2;
Console.WriteLine($"V = {V.Real:F4} {V.Imaginary:+0.0000;-0.0000}j");
Console.WriteLine($"amplitude {V.Magnitude:F3} V, phase {V.Phase*180/PI:F2} degrees");
```

```text
V = 3.0000 +4.0000j
amplitude 5.000 V, phase 53.13 degrees
```

```ndsharp
double f = 50;
var w = 2 * PI * f;
var t = Linspace(0, 40e-3, 801);
var v1 = t.Map(x => 3 * Cos(w * x));
var v2 = t.Map(x => 4 * Cos(w * x + PI / 2));
var ms = t.Map(x => 1000 * x);

NewFigure(6.2, 6.2);
Subplot(2, 1, 1);
var phasors = new[] { V1, V2, V };
string[] colors = { Blue, Orange, Black };
for (int k = 0; k < 3; k++)
    Plot(new[] { 0, phasors[k].Real }, new[] { 0, phasors[k].Imaginary }, colors[k], 2, "o-");
Plot(new[] { V1.Real, V.Real }, new[] { V1.Imaginary, V.Imaginary }, Black, style: ":");
AxisEqual(); XLim(-1, 8); YLim(-0.5, 5); Title("Phasors: arrows that add");
Subplot(2, 1, 2);
Plot(ms, v1, Blue, label: "v1");
Plot(ms, v2, Orange, label: "v2");
Plot(ms, v1.Map(v2, (a, b) => a + b), Black, 2, label: "sum");
Legend(); XLabel("time (ms)"); YLabel("voltage (V)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

## Check

**First:** Euler's formula from its series: $e^{j\theta} = \sum (j\theta)^n / n!$. **Second:** the sum of the waves against the phasor sum at every instant. **Third:** rule (5) against a numerical derivative.

```ndsharp
double theta = 1.2;
Complex s = 0, term = 1;
for (int n = 0; n < 31; n++)
{
    s = s + term;
    term = term * j * theta / (n + 1);
}
Check((s - (Cos(theta) + j * Sin(theta))).Magnitude < 1e-14, "Euler");
Check(t.Map(v1.Map(v2, (a, b) => a + b), (x, sum) => Abs(sum - V.Magnitude * Cos(w * x + V.Phase))).Max() < 1e-12, "phasor sum");
var h = 1e-7;

double Signal(double x) => (V * Complex.Exp(j * w * x)).Real;

Check(t.Map(x => Abs((Signal(x + h) - Signal(x - h)) / (2 * h) - (j * w * V * Complex.Exp(j * w * x)).Real)).Max() < 1e-3, "derivative");
Check(Abs(V.Magnitude - 5) < 1e-12 && Abs(V.Phase - Atan2(4, 3)) < 1e-12, "modulus and angle");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

$5\cos(\omega t + 53.13°)$ volts: the 3-4-5 triangle.

## Limits

- **One frequency only.** Waves of different frequencies do not combine into one phasor (chapter 3.10).
- **Steady state only.** The first moments after switching on are not described (chapter 2.5 shows them).
- **Linear circuits only.** A diode makes new frequencies (chapter 5.4).

## Exercises

1. Write $10\cos(\omega t - 30°)$ as a phasor in rectangular form.
2. Add $5\cos\omega t$ and $5\cos(\omega t + 180°)$.
3. What is the phasor of the derivative of $2\cos(1000t)$?

### Solutions

```ndsharp
var q = 10 * Complex.Exp(-j * PI / 6);
Console.WriteLine($"1.  {q.Real:F3} {q.Imaginary:+0.000;-0.000}j");
Console.WriteLine($"2.  amplitude {(5 + 5 * Complex.Exp(j * PI)).Magnitude:0.0e+00}: they cancel");
var d = j * 1000 * 2;
Console.WriteLine($"3.  {d.Real:G6}{d.Imaginary:+0.######;-0.######}j, that is 2000 V/s leading by 90 degrees");
```

```text
1.  8.660 -5.000j
2.  amplitude 6.1e-16: they cancel
3.  0+2000j, that is 2000 V/s leading by 90 degrees
```

## Summary

- $e^{j\theta} = \cos\theta + j\sin\theta$.
- A sine wave of known frequency is one complex number, its phasor.
- Sums become sums of arrows, derivatives become a factor $j\omega$.

**Next:** [chapter 3.3](../03-impedance/lesson.m.md) puts capacitors and inductors under one law.

**Further reading** (not consulted while writing this lesson). Standard mathematics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the use in circuits.
