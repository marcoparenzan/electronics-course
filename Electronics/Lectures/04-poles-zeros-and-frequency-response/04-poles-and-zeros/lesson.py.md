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

```python
from circuits import schematic

schematic([
    'acsource 0,4 0,0 @left V_{in}',
    'resistor 0,4 3,4 R',
    'resistor 3,4 3,2.6 @left r',
    'inductor 3,2.6 3,1.3 @left L',
    'capacitor 3,1.3 3,0 @left C',
    'wire 3,4 5,4',
    'wire 0,0 3,0',
    'voltage 5,3.6 5,0.4 v_{out}',
], 'A notch filter')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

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

```python
import numpy as np
import matplotlib.pyplot as plt

R, r, L = 1e3, 20, 1
C = 1 / (L * (2 * np.pi * 50)**2)
num = [L * C, r * C, 1]
den = [L * C, (R + r) * C, 1]
z = np.roots(num)
p = np.roots(den)
print(f'C = {C:.5g} F')
print('zeros =', z)
print('poles =', p)
```

```text
C = 1.0132e-05 F
zeros = [-10.+314.00007008j -10.-314.00007008j]
poles = [-911.75111199+0.j -108.24888801+0.j]
```

### The surface over the plane, seen from above

Colours are $\lvert H\rvert$ in dB over the plane $s = \sigma + j\omega$; crosses are poles, dots are zeros.

```python
BLUE = (0.165, 0.471, 0.839)
sg = np.linspace(-1200, 200, 281)
wg = np.linspace(-600, 600, 241)
S, W = np.meshgrid(sg, wg)
s = S + 1j * W
G = 20 * np.log10(np.abs(np.polyval(num, s) / np.polyval(den, s)))
plt.figure(figsize=(6.2, 5.2))
plt.contourf(sg, wg, np.maximum(-40, np.minimum(30, G)), np.arange(-40, 31, 5))
plt.colorbar()
plt.plot(p.real, p.imag, 'kx', markersize=10)
plt.plot(z.real, z.imag, 'ko', markersize=8)
plt.plot([0, 0], [-600, 600], 'k', linewidth=1.5)
plt.xlabel('real part of s'); plt.ylabel('imaginary part of s'); plt.title('|H(s)| in dB; the line is the frequency axis')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

### The cut along the axis

```python
def H_at(f):
    s = 1j * 2 * np.pi * f
    return np.polyval(num, s) / np.polyval(den, s)

f = np.linspace(1, 150, 1491)
H = H_at(f)
plt.figure()
plt.plot(f, 20 * np.log10(np.abs(H)), color=BLUE, linewidth=2)
plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)'); plt.title('The frequency response is one slice of the surface')
plt.show()
print(f'at 50 Hz: {20*np.log10(abs(H_at(50))):.1f} dB;  at 10 Hz: {20*np.log10(abs(H_at(10))):.2f} dB')
```

![Figure 3](lesson.py_images/cell-009-1.png)

```text
at 50 Hz: -34.2 dB;  at 10 Hz: -1.64 dB
```

## Check

**First:** formula (2) by distances equals the polynomial ratio. **Second:** (3) against the circuit solver. **Third:** all poles have negative real part, and at 50 Hz the gain is $r/(R+r)$.

```python
from circuits import circuit_ac

for w in 2 * np.pi * np.array([5, 30, 50, 120]):
    geo = np.prod(np.abs(1j * w - z)) / np.prod(np.abs(1j * w - p))
    assert abs(geo - abs(np.polyval(num, 1j * w) / np.polyval(den, 1j * w))) < 1e-9, '(2)'
lib = circuit_ac(['V1 in 0 1', 'R1 in out 1k', 'R2 out a 20', 'L1 a b 1', f'C1 b 0 {C:.12g}'], f)
assert np.max(np.abs(lib.v['out'] - H)) < 1e-10, 'library'
assert np.all(p.real < 0), 'stable'
assert abs(abs(H_at(50)) - r / (R + r)) < 1e-9, 'depth'
print('all checks passed')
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

```python
print('1.  one zero at 0, one pole at -100')
print(f'2.  depth {20*np.log10(10/1010):.1f} dB instead of {20*np.log10(20/1020):.1f} dB')
print(f'3.  near 10 rad/s, about {10/(2*np.pi):.2f} Hz')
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
