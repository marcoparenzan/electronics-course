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

```python
import numpy as np
import matplotlib.pyplot as plt

z = 4
w = 1.5 * (np.cos(np.radians(30)) + 1j * np.sin(np.radians(30)))
p = w * z
print(f'p = {p:.4f}' if isinstance(p, float) else f'p = {p.real:.4f} {p.imag:+.4f}j')
print(f'length {abs(p):.3f}, angle {np.angle(p)*180/np.pi:.1f} degrees')
```

```text
p = 5.1962 +3.0000j
length 6.000, angle 30.0 degrees
```

```python
def arm(z, color):
    plt.plot([0, z.real], [0, z.imag], 'o-', color=color, linewidth=2)

BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
for k in range(12):
    arm(z * (np.cos(np.radians(30 * k)) + 1j * np.sin(np.radians(30 * k))), (0.75, 0.75, 0.75))
arm(complex(z), BLUE)
arm(p, ORANGE)
plt.axis('equal'); plt.xlim(-7, 7); plt.ylim(-5, 5)
plt.xlabel('real part'); plt.ylabel('imaginary part'); plt.title('Rotating and stretching an arm')
plt.show()
```

![Figure 1](lesson.py_images/cell-005-1.png)

Grey: the arm turned in steps of 30 degrees. Blue: the start. Orange: the product.

### Powers and roots

Raising to the power $n$ turns $n$ times: $z^n$ has modulus $r^n$ and angle $n\theta$. So there are $n$ different $n$-th roots of 1, equally spaced on the circle.

```python
n = 5
angles = 2 * np.pi * np.arange(n) / n
roots_of_one = np.cos(angles) + 1j * np.sin(angles)
print(f'largest error of z^5 = 1: {np.max(np.abs(roots_of_one**n - 1)):.1e}')
```

```text
largest error of z^5 = 1: 1.0e-15
```

## Check

**First:** (4) against the built-in product on random numbers. **Second:** (5) against the built-in division. **Third:** the modulus of a product is the product of moduli.

```python
np.random.seed(3)
for k in range(200):
    a = 10 * (float(np.random.rand()) - 0.5) + 10j * (float(np.random.rand()) - 0.5)
    b = 10 * (float(np.random.rand()) - 0.5) + 10j * (float(np.random.rand()) - 0.5)
    polar = abs(a) * abs(b) * (np.cos(np.angle(a) + np.angle(b)) + 1j * np.sin(np.angle(a) + np.angle(b)))
    assert abs(polar - a * b) < 1e-12, '(4)'
    assert abs(a * b.conjugate() / (b.real**2 + b.imag**2) - a / b) < 1e-12 * abs(a / b), '(5)'
    assert abs(abs(a * b) - abs(a) * abs(b)) < 1e-12
assert abs(abs(p) - 6) < 1e-12 and abs(np.angle(p) * 180 / np.pi - 30) < 1e-9
print('all checks passed')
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

```python
q = (3 + 4j) * (1 - 1j)
print(f'q = {q.real:g}{q.imag:+g}j')
print(f'1.  modulus {abs(q):.4f}')
r = 1 / 1j
print(f'2.  1/j = {r.real:g}{r.imag:+g}j')
r = -0.5j * 4
print(f'3.  multiply by -0.5j:  arm 4 becomes {r.real:g}{r.imag:+g}j')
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
