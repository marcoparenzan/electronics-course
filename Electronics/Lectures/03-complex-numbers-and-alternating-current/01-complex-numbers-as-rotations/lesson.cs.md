# 3.1 Complex numbers as rotations

**Question.** A robot arm points 4 cm to the right. We turn it by 30 degrees and stretch it by 1.5. Is there a single multiplication that does both?

**You need:** school algebra, trigonometry, and vectors in the plane. **You get:** complex numbers as arrows that rotate and stretch: the tool of the whole of part 3.

## The picture

| Symbol | Meaning |
|---|---|
| $j$ | the imaginary unit, $j^2 = -1$ (engineers write $j$ because $i$ is a current) |
| $z = a + jb$ | a complex number: the point $(a, b)$ |
| $\lvert z \rvert$ | modulus: length of the arrow |
| $\arg z$ | argument: its angle from the real axis |
| $z^*$ | conjugate: $a - jb$, the mirror image |

## Equations

### Sum and product

A complex number is a pair of real numbers with a sum and a product:

$$(a + jb) + (c + jd) = (a+c) + j(b+d) \tag{1}$$
$$(a + jb)(c + jd) = (ac - bd) + j(ad + bc) \tag{2}$$

The sum adds arrows head to tail. The product is (2): ordinary algebra with $j^2 = -1$.

### Multiplying by $j$

$j(a + jb) = -b + ja$. The point $(a, b)$ goes to $(-b, a)$: a turn of 90 degrees. Twice gives 180 degrees, that is $-1$. So $j^2 = -1$ is not a mystery: **two quarter turns make a half turn**.

### Polar form

With $r = \lvert z\rvert = \sqrt{a^2 + b^2}$ and $\theta = \arg z$:

$$z = r(\cos\theta + j\sin\theta) \tag{3}$$

Multiply two of them and use the addition formulas of trigonometry:

$$z_1 z_2 = r_1 r_2\,\big[\cos(\theta_1+\theta_2) + j\sin(\theta_1+\theta_2)\big] \tag{4}$$

**Lengths multiply, angles add.** A multiplication by a complex number is a rotation together with a stretch.

### Division and conjugate

$z z^* = r^2$, so to divide we multiply above and below by the conjugate of the bottom:

$$\frac{a + jb}{c + jd} = \frac{(a+jb)(c-jd)}{c^2 + d^2} \tag{5}$$

In polar form: lengths divide, angles subtract.

## Compute

The arm is $z = 4$, the operation is $w = 1.5(\cos 30° + j \sin 30°)$.

```ndsharp
var j = Complex.ImaginaryOne;
double z = 4;
var w = 1.5 * (Cos(Radians(30)) + j * Sin(Radians(30)));
var p = w * z;
Console.WriteLine($"p = {p.Real:F4} {p.Imaginary:+0.0000;-0.0000}j");
Console.WriteLine($"length {p.Magnitude:F3}, angle {p.Phase*180/PI:F1} degrees");
```

```text
p = 5.1962 +3.0000j
length 6.000, angle 30.0 degrees
```

```ndsharp
void Arm(Complex tip, string color)
    => Plot(new[] { 0, tip.Real }, new[] { 0, tip.Imaginary }, color, 2, "o-");

NewFigure();
for (int k = 0; k < 12; k++)
    Arm(z * (Cos(Radians(30 * k)) + j * Sin(Radians(30 * k))), "#bfbfbf");
Arm(z, Blue);
Arm(p, Orange);
AxisEqual(); XLim(-7, 7); YLim(-5, 5);
XLabel("real part"); YLabel("imaginary part"); Title("Rotating and stretching an arm");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-005-1.png)

Grey: the arm turned in steps of 30 degrees. Blue: the start. Orange: the product.

### Powers and roots

Raising to the power $n$ turns $n$ times: $z^n$ has modulus $r^n$ and angle $n\theta$. So there are $n$ different $n$-th roots of 1, equally spaced on the circle.

```ndsharp
var n = 5;
var angles = Arange(n).Map(k => 2 * PI * k / n);
var rootsOfOne = angles.Map(a => Cos(a) + j * Sin(a));
Console.WriteLine($"largest error of z^5 = 1: {rootsOfOne.Map(r => (Complex.Pow(r, n) - 1).Magnitude).Max():0.0e+00}");
```

```text
largest error of z^5 = 1: 7.4e-16
```

## Check

**First:** (4) against the built-in product on random numbers. **Second:** (5) against the built-in division. **Third:** the modulus of a product is the product of moduli.

```ndsharp
Seed(3);
for (int k = 0; k < 200; k++)
{
    var a = 10 * (Rand() - 0.5) + 10 * j * (Rand() - 0.5);
    var b = 10 * (Rand() - 0.5) + 10 * j * (Rand() - 0.5);
    var polar = a.Magnitude * b.Magnitude * (Cos(a.Phase + b.Phase) + j * Sin(a.Phase + b.Phase));
    Check((polar - a * b).Magnitude < 1e-12, "(4)");
    Check((a * Complex.Conjugate(b) / (b.Real * b.Real + b.Imaginary * b.Imaginary) - a / b).Magnitude < 1e-12 * (a / b).Magnitude, "(5)");
    Check(Abs((a * b).Magnitude - a.Magnitude * b.Magnitude) < 1e-12, "moduli multiply");
}
Check(Abs(p.Magnitude - 6) < 1e-12 && Abs(p.Phase * 180 / PI - 30) < 1e-9, "the arm");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes: multiply $4$ by $1.5(\cos 30° + j\sin 30°)$. The result, $5.20 + 3j$, is an arm of length 6 at 30 degrees.

## Limits

- **Rotations in space need more**: matrices or quaternions, since turns about different axes do not commute.
- **Angles are only defined up to 360 degrees.** `angle` gives values from $-180°$ to $180°$, with a jump there.

## Exercises

1. Compute $(3 + 4j)(1 - j)$ and its modulus.
2. Write $1/j$ without $j$ at the bottom.
3. What multiplication turns an arm by $-90°$ and halves it?

### Solutions

```ndsharp
var q = (3 + 4 * j) * (1 - j);
Console.WriteLine($"q = {q.Real:G6}{q.Imaginary:+0.######;-0.######}j");
Console.WriteLine($"1.  modulus {q.Magnitude:F4}");
var r = 1 / j;
Console.WriteLine($"2.  1/j = {r.Real:G6}{r.Imaginary:+0.######;-0.######}j");
r = -0.5 * j * 4;
Console.WriteLine($"3.  multiply by -0.5j:  arm 4 becomes {r.Real:G6}{r.Imaginary:+0.######;-0.######}j");
```

```text
q = 7+1j
1.  modulus 7.0711
2.  1/j = 0-1j
3.  multiply by -0.5j:  arm 4 becomes 0-2j
```

## Summary

- $j$ is a quarter turn.
- A product multiplies lengths and adds angles.
- Division uses the conjugate.

**Next:** [chapter 3.2](../02-eulers-formula-and-phasors/lesson.m.md) connects rotations to the exponential, and so to the sine wave.

**Further reading** (not consulted while writing this lesson). Standard mathematics. The robot arm is made up for this lesson.
