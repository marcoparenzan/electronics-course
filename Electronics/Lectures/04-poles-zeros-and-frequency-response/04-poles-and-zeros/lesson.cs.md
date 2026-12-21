# 4.4 Poles and zeros

**Question.** A sensor signal is ruined by 50 Hz from the mains. How do we remove exactly that frequency and keep the rest?

**You need:** [chapter 4.3](../03-the-transfer-function/lesson.m.md). **You get:** poles and zeros, the picture of $\lvert H(s)\rvert$ over the plane, and the frequency response as a cut through it.

## The circuit

A notch: a series $LC$ branch from the output to ground shorts its resonance frequency.

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | series resistor | 1 kΩ |
| $L, C$ | series branch | 1 H, 10.13 µF |
| $r$ | resistance of the coil | 20 Ω |

```ndsharp
Schematic("A notch filter",
    "acsource 0,4 0,0 @left V_{in}",
    "resistor 0,4 3,4 R",
    "resistor 3,4 3,2.6 @left r",
    "inductor 3,2.6 3,1.3 @left L",
    "capacitor 3,1.3 3,0 @left C",
    "wire 3,4 5,4",
    "wire 0,0 3,0",
    "voltage 5,3.6 5,0.4 v_{out}");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Factored form

A polynomial is the product of its roots:

$$H(s) = K\,\frac{(s - z_1)\cdots(s - z_m)}{(s - p_1)\cdots(s - p_n)} \tag{1}$$

The $z_i$ are the **zeros**, where $H = 0$. The $p_i$ are the **poles**, where $H$ is infinite: the natural frequencies of the circuit (chapter 4.1). Apart from $K$, the list of poles and zeros **is** the circuit seen from outside.

### The geometry

At $s = j\omega$, each factor $(j\omega - p)$ is an arrow from the pole to the point on the axis. So

$$\lvert H(j\omega)\rvert = \lvert K\rvert\,\frac{\prod \text{distances to the zeros}}{\prod \text{distances to the poles}} \tag{2}$$

Near a zero on the axis the gain drops to nothing; near a pole close to the axis it peaks. The angle of $H$ is the sum of the zeros' angles minus the poles'.

### Our notch

The branch has impedance $r + sL + 1/(sC)$, and the divider gives

$$H(s) = \frac{LC s^2 + rCs + 1}{LC s^2 + (R + r) C s + 1} \tag{3}$$

The zeros are near $\pm j/\sqrt{LC}$ and lie close to the axis. The poles share the same magnitude but have a much larger real part.

### Stability

A pole with positive real part means a natural response that grows. A circuit of passive parts has all poles in the left half plane.

## Compute

```ndsharp
var j = Complex.ImaginaryOne;
double R = 1e3, r = 20, L = 1;
var C = 1 / (L * Pow(2 * PI * 50, 2));
double[] num = { L * C, r * C, 1 };
double[] den = { L * C, (R + r) * C, 1 };
var z = Roots(num);
var p = Roots(den);
Console.WriteLine($"C = {C:G5} F");
Console.WriteLine("zeros = " + Show(z));
Console.WriteLine("poles = " + Show(p));
```

```text
C = 1.0132E-05 F
zeros = [-10+314j, -10-314j]
poles = [-911.751+0j, -108.249+0j]
```

### The surface over the plane, seen from above

Colours are $\lvert H\rvert$ in dB over the plane $s = \sigma + j\omega$; crosses are poles, dots are zeros.

```ndsharp
var sg = Linspace(-1200, 200, 281);
var wg = Linspace(-600, 600, 241);
var G = wg.Map(y => sg.Map(x => Max(-40, Min(30, Db(PolyVal(num, new Complex(x, y)) / PolyVal(den, new Complex(x, y)))))));
NewFigure(6.2, 5.2);
Contour(sg, wg, G, Arange(-40, 31, 5), filled: true);
Colorbar();
Plot(Real(p), Imag(p), Black, style: "x", markerSize: 10);
Plot(Real(z), Imag(z), Black, style: "o", markerSize: 8);
Plot(new double[] { 0, 0 }, new double[] { -600, 600 }, Black);
XLabel("real part of s"); YLabel("imaginary part of s"); Title("|H(s)| in dB; the line is the frequency axis");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### The cut along the axis

```ndsharp
Complex HAt(double x) => PolyVal(num, j * 2 * PI * x) / PolyVal(den, j * 2 * PI * x);

var f = Linspace(1, 150, 1491);
var H = f.Map(x => HAt(x));
NewFigure();
Plot(f, Db(H), Blue, 2);
XLabel("frequency (Hz)"); YLabel("gain (dB)"); Title("The frequency response is one slice of the surface");
ShowFigure();
Console.WriteLine($"at 50 Hz: {Db(HAt(50)):F1} dB;  at 10 Hz: {Db(HAt(10)):F2} dB");
```

![Figure 3](lesson.cs_images/cell-009-1.png)

```text
at 50 Hz: -34.2 dB;  at 10 Hz: -1.64 dB
```

## Check

**First:** formula (2) by distances equals the polynomial ratio. **Second:** (3) against the circuit solver. **Third:** all poles have negative real part, and at 50 Hz the gain is $r/(R+r)$.

```ndsharp
foreach (var x in new double[] { 5, 30, 50, 120 })
{
    var w = 2 * PI * x;
    var geo = z.Aggregate(1.0, (a, root) => a * (j * w - root).Magnitude) / p.Aggregate(1.0, (a, root) => a * (j * w - root).Magnitude);
    Check(Abs(geo - (PolyVal(num, j * w) / PolyVal(den, j * w)).Magnitude) < 1e-9, "(2)");
}
var lib = CircuitAc(new[] { "V1 in 0 1", "R1 in out 1k", "R2 out a 20", "L1 a b 1", $"C1 b 0 {C:G12}" }, f);
Check(lib.NodeVoltages["out"].Map(H, (a, b) => (a - b).Magnitude).Max() < 1e-10, "library");
Check(p.All(root => root.Real < 0), "stable");
Check(Abs(HAt(50).Magnitude - r / (R + r)) < 1e-9, "depth");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Place zeros on the frequency axis at 50 Hz. Our passive notch reaches −34 dB there, limited by the resistance of the coil, and is wide: it also weakens neighbouring frequencies.

## Limits

- **The coil of 1 H is big and poor**; active filters (chapter 11.3) do this better.
- **A narrow notch must be tuned**: the mains frequency moves slightly, and so do L and C.
- **The zeros are not exactly on the axis** because of $r$.

## Exercises

1. Poles and zeros of $H = s/(s+100)$?
2. What happens to the depth if $r$ halves?
3. A circuit has poles at $-1 \pm 10j$. Where is its frequency response largest, approximately?

### Solutions

```ndsharp
Console.WriteLine("1.  one zero at 0, one pole at -100");
Console.WriteLine($"2.  depth {20*Log10(10.0/1010):F1} dB instead of {20*Log10(20.0/1020):F1} dB");
Console.WriteLine($"3.  near 10 rad/s, about {10/(2*PI):F2} Hz");
```

```text
1.  one zero at 0, one pole at -100
2.  depth -40.1 dB instead of -34.2 dB
3.  near 10 rad/s, about 1.59 Hz
```

## Summary

- Zeros make $H = 0$, poles make it infinite.
- $\lvert H(j\omega)\rvert$ is a ratio of distances.
- Poles of a passive circuit lie in the left half plane.

**Next:** [chapter 4.5](../05-from-poles-to-time-response/lesson.m.md) reads the time response from the poles.

**Further reading** (not consulted while writing this lesson). Any introduction to signals and systems or to filter design.
