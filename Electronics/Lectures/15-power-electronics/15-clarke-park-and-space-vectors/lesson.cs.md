# 15.15 Clarke, Park and space vectors

**Question.** Can three sinusoids be controlled as two constants?

**You need:** [chapter 15.14](../14-three-phase-systems/lesson.m.md) and [chapter 3.1](../../03-complex-numbers-and-alternating-current/01-complex-numbers-as-rotations/lesson.m.md). **You get:** the two transforms and the eight states of the inverter as vectors.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I$ | current amplitude | 10 A |
| $\varphi$ | lag | 30° |
| $V_{dc}$ | | 650 V |

## Equations

Three quantities summing to zero have only two degrees of freedom. **Clarke** projects them on two orthogonal axes, here keeping amplitudes:

$$\begin{bmatrix}\alpha\\\beta\end{bmatrix} = \frac23\begin{bmatrix}1 & -\tfrac12 & -\tfrac12\\ 0 & \tfrac{\sqrt3}{2} & -\tfrac{\sqrt3}{2}\end{bmatrix}\begin{bmatrix}a\\b\\c\end{bmatrix} \tag{1}$$

As a complex number, $\alpha + j\beta$ is a **space vector** that rotates at $\omega$. **Park** looks at it from axes rotating with it:

$$d + jq = (\alpha + j\beta)\,e^{-j\theta} \tag{2}$$

A balanced sinusoidal set becomes two constants, which a PI controller can hold without steady error. The inverter's $2^3$ states are six vectors of length $\frac23V_{dc}$ and two null ones.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double I = 10, phi = PI/6;
var N = 1000;
var t = Arange(N).Map(k => k/N*0.02);
var th = t.Map(x => 2*PI*50*x);
var abc = new[] { 0.0, -2*PI/3, 2*PI/3 }.Map(shift => th.Map(a => I*Cos(a + shift - phi)));
var T = Matrix([2.0/3, -1.0/3, -1.0/3], [0, 2.0/3*Sqrt(3)/2, -2.0/3*Sqrt(3)/2]);
var s = Enumerable.Range(0, N).Select(q =>
{
    var ab = Multiply(T, new[] { abc[0][q], abc[1][q], abc[2][q] });
    return new Complex(ab[0], ab[1]);
}).ToArray();
var dq = s.Map(th, (z, a) => z*Complex.Exp(-Complex.ImaginaryOne*a));
```

```ndsharp
var ms = t.Map(x => 1e3*x);
NewFigure(6.2, 5.6);
Subplot(2, 1, 1); Plot(ms, abc[0], Blue); Plot(ms, abc[1], Orange); Plot(ms, abc[2], "#8c8c8c"); YLabel("a b c"); Title("Three sinusoids, two constants");
Subplot(2, 1, 2); Plot(ms, Real(dq), Blue, 2); Plot(ms, Imag(dq), Orange, 2); YLabel("d q"); YLim(-12, 12); XLabel("time (ms)");
ShowFigure();
var values = new[] { Real(dq).Average(), Imag(dq).Average() };
Console.WriteLine($"values = {Show(values)}");
```

![Figure 1](lesson.cs_images/cell-006-1.png)

```text
values = [8.6603 -5.0000]
```

### The eight states

```ndsharp
var Vdc = 650.0;
var j = Complex.ImaginaryOne;
var a = Complex.Exp(2*PI*j/3);
var vec = Enumerable.Range(0, 8).Select(k => 2.0/3*Vdc*((k/4) + a*((k/2) % 2) + a*a*(k % 2))).ToArray();
NewFigure();
Plot(Real(vec), Imag(vec), Blue, style: "o");
var corners = Arange(7).Map(k => Vdc*2/3*Complex.Exp(j*PI/3*k));
Plot(Real(corners), Imag(corners), "#8c8c8c");
var circle = Linspace(0, 2*PI, 200).Map(v => Vdc/Sqrt(3)*Complex.Exp(j*v));
Plot(Real(circle), Imag(circle), Orange, 2);
AxisEqual(); Grid(); XLabel("alpha (V)"); YLabel("beta (V)"); Title("Hexagon of the inverter and the largest circle inside it");
ShowFigure();
var radius = Vdc/Sqrt(3);
Console.WriteLine($"radius = {radius:F4}");
var lengths = Abs(vec);
Console.WriteLine($"lengths = {Show(lengths)}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
radius = 375.2777
lengths = [0.0000 433.3333 433.3333 433.3333 433.3333 433.3333 433.3333 0.0000]
```

## Check

The $dq$ components are constant and equal to $I\cos\varphi$ and $-I\sin\varphi$.

```ndsharp
Check(dq.Max(z => Complex.Abs(z - I*Complex.Exp(-j*phi))) < 1e-9, "(2)");
Check(lengths.Count(x => x < 1e-9) == 2 && lengths[1..7].Max(x => Abs(x - 2*Vdc/3)) < 1e-9, "states");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes, with a rotation that follows the grid or the rotor. Control is then the control of two DC quantities.

## Limits

- **The angle must be known**: a sensor, or a phase-locked loop (chapter 16.7).
- Space-vector modulation gives the same voltage limit as third-harmonic injection, $V_{dc}/\sqrt3$.

## Exercises

1. $d, q$ for current in phase with voltage?
2. Active power in $dq$ with this scaling?
3. Speed of the space vector at 50 Hz?

### Solutions

```ndsharp
Console.WriteLine($"1.  d = {I:G6}, q = 0");
Console.WriteLine("2.  P = 3/2 (vd id + vq iq)");
Console.WriteLine("3.  50 turns per second");
```

```text
1.  d = 10, q = 0
2.  P = 3/2 (vd id + vq iq)
3.  50 turns per second
```

## Summary

- Clarke: two axes. Park: rotating axes.

**Next:** [chapter 15.16](../16-heat/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
