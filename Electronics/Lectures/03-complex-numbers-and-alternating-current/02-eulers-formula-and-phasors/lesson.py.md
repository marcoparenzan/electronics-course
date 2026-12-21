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

```python
from circuits import schematic

schematic([
    'acsource 0,2 0,0 @left v_1',
    'acsource 0,4 0,2 @left v_2',
    'resistor 3,4 3,0 R',
    'wire 0,4 3,4',
    'wire 3,0 0,0',
], 'Two sources in series')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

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

```python
import numpy as np
import matplotlib.pyplot as plt

V1 = 3 * np.exp(1j * 0)
V2 = 4 * np.exp(1j * np.pi / 2)
V = V1 + V2
print(f'V = {V.real:.4f} {V.imag:+.4f}j')
print(f'amplitude {abs(V):.3f} V, phase {np.angle(V)*180/np.pi:.2f} degrees')
```

```text
V = 3.0000 +4.0000j
amplitude 5.000 V, phase 53.13 degrees
```

```python
f = 50
w = 2 * np.pi * f
t = np.linspace(0, 40e-3, 801)
v1 = 3 * np.cos(w * t)
v2 = 4 * np.cos(w * t + np.pi / 2)

BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure(figsize=(6.2, 6.2))
plt.subplot(2, 1, 1)
for z, color in zip([V1, V2, V], [BLUE, ORANGE, (0, 0, 0)]):
    plt.plot([0, z.real], [0, z.imag], 'o-', color=color, linewidth=2)
plt.plot([V1.real, V.real], [V1.imag, V.imag], 'k:')
plt.axis('equal'); plt.xlim(-1, 8); plt.ylim(-0.5, 5); plt.title('Phasors: arrows that add')
plt.subplot(2, 1, 2)
plt.plot(1000 * t, v1, color=BLUE, linewidth=1.5, label='v1')
plt.plot(1000 * t, v2, color=ORANGE, linewidth=1.5, label='v2')
plt.plot(1000 * t, v1 + v2, 'k', linewidth=2, label='sum')
plt.legend(); plt.xlabel('time (ms)'); plt.ylabel('voltage (V)')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

## Check

**First:** Euler's formula from its series: $e^{j\theta} = \sum (j\theta)^n / n!$. **Second:** the sum of the waves against the phasor sum at every instant. **Third:** rule (5) against a numerical derivative.

```python
theta, s, term = 1.2, 0, 1
for n in range(31):
    s = s + term
    term = term * 1j * theta / (n + 1)
assert abs(s - (np.cos(theta) + 1j * np.sin(theta))) < 1e-14, 'Euler'
assert np.max(np.abs(v1 + v2 - abs(V) * np.cos(w * t + np.angle(V)))) < 1e-12, 'phasor sum'
h = 1e-7

def x(t):
    return (V * np.exp(1j * w * t)).real

num = (x(t + h) - x(t - h)) / (2 * h)
assert np.max(np.abs(num - (1j * w * V * np.exp(1j * w * t)).real)) < 1e-3, 'derivative'
assert abs(abs(V) - 5) < 1e-12 and abs(np.angle(V) - np.arctan2(4, 3)) < 1e-12
print('all checks passed')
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

```python
q = 10 * np.exp(-1j * np.pi / 6)
print(f'1.  {q.real:.3f} {q.imag:+.3f}j')
print(f'2.  amplitude {abs(5 + 5*np.exp(1j*np.pi)):.1e}: they cancel')
d = 1j * 1000 * 2
print(f'3.  {d.real:g}{d.imag:+g}j, that is 2000 V/s leading by 90 degrees')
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
