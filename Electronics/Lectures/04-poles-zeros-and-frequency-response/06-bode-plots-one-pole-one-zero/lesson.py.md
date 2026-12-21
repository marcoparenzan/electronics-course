# 4.6 Bode plots: one pole, one zero

**Question.** Can we draw the frequency response of a first-order circuit with a ruler, and how wrong is it?

**You need:** [chapter 4.4](../04-poles-and-zeros/lesson.m.md) and [chapter 3.7](../../03-complex-numbers-and-alternating-current/07-decibels-and-logarithmic-scales/lesson.m.md). **You get:** the asymptotes of one pole and one zero, for magnitude and phase.

## The circuit

| Symbol | Meaning |
|---|---|
| $\omega_p$ | pole frequency (corner) |
| $\omega_z$ | zero frequency |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left V_{in}',
    'resistor 0,3 3,3 R',
    'capacitor 3,3 3,0 C',
    'wire 3,0 0,0',
], 'One pole: the RC low-pass')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### The pole

$$H(j\omega) = \frac{1}{1 + j\omega/\omega_p} \tag{1}$$

Far below the corner the term $j\omega/\omega_p$ is negligible: $\lvert H\rvert \approx 1$, 0 dB. Far above, the 1 is negligible: $\lvert H\rvert \approx \omega_p/\omega$, −20 dB per decade. The two lines meet at $\omega_p$. There the true value is $1/\sqrt2$, **3 dB below**.

The phase is $-\arctan(\omega/\omega_p)$: 0 far below, −90° far above, −45° at the corner. A good straight-line approximation goes from 0 at $\omega_p/10$ to −90° at $10\omega_p$.

### The zero

$$H(j\omega) = 1 + j\omega/\omega_z \tag{2}$$

The mirror image: up 20 dB per decade, phase toward +90°. So in decibels, **a zero is the negative of a pole**.

### A pole at the origin

$1/(j\omega)$ is a straight line of −20 dB per decade through 0 dB at $\omega = 1$, with phase −90° everywhere.

## Compute

Take $\omega_p = 1000$ rad/s and, separately, a zero at the same place.

```python
import numpy as np
import matplotlib.pyplot as plt

wp = 1000
w = np.logspace(1, 5, 401)
H = 1 / (1 + 1j * w / wp)
mag = 20 * np.log10(np.abs(H))
asym = -20 * np.maximum(0, np.log10(w / wp))
ph = np.angle(H) * 180 / np.pi
ph_line = -45 * np.maximum(0, np.minimum(2, np.log10(w / wp) + 1))
```

```python
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure(figsize=(6.2, 6.4))
plt.subplot(2, 1, 1)
plt.semilogx(w, mag, color=BLUE, linewidth=2, label='pole, exact')
plt.semilogx(w, asym, color=ORANGE, label='pole, straight lines')
plt.semilogx(w, -mag, 'k', linewidth=1, label='zero, exact')
plt.legend(loc='upper left')
plt.ylabel('gain (dB)'); plt.title('Magnitude')
plt.subplot(2, 1, 2)
plt.semilogx(w, ph, color=BLUE, linewidth=2)
plt.semilogx(w, ph_line, color=ORANGE)
plt.ylabel('phase (degrees)'); plt.xlabel('angular frequency (rad/s)'); plt.title('Phase')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

```python
print(f'largest error in magnitude: {np.max(np.abs(mag - asym)):.2f} dB')
print(f'largest error in phase: {np.max(np.abs(ph - ph_line)):.2f} degrees')
```

```text
largest error in magnitude: 3.01 dB
largest error in phase: 5.71 degrees
```

## Check

**First:** the worst magnitude error is $10\log_{10}2$ at the corner. **Second:** the slope two decades above. **Third:** the zero is the negative of the pole, computed.

```python
assert abs(np.max(np.abs(mag - asym)) - 10 * np.log10(2)) < 1e-6, 'corner error'

def g(w):
    return 20 * np.log10(abs(1 / (1 + 1j * w / wp)))

assert abs((g(1e6) - g(1e5)) + 20) < 1e-3, 'slope'
assert np.max(np.abs(20 * np.log10(np.abs(1 + 1j * w / wp)) + mag)) < 1e-12, 'zero'
assert np.max(np.abs(ph - ph_line)) < 6, 'phase'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes. Two straight lines for the magnitude are wrong by at most 3 dB, three for the phase by at most 6 degrees, both exactly where one can remember it.

## Limits

- **Only real poles and zeros**; complex pairs can peak far above the lines (chapter 4.8).
- **Zeros in the right half plane** have the same magnitude and the opposite phase (chapter 4.9).
- The lines are for thinking, not for final design.

## Exercises

1. Corner frequency in hertz of 1 kΩ and 100 nF?
2. Gain of one pole one decade above the corner?
3. Phase of a zero at its own frequency?

### Solutions

```python
print(f'1.  {1/(2*np.pi*1e3*100e-9):.0f} Hz')
print(f'2.  {20*np.log10(abs(1/(1+10j))):.2f} dB (the line says -20)')
print(f'3.  +{np.angle(1+1j)*180/np.pi:.0f} degrees')
```

```text
1.  1592 Hz
2.  -20.04 dB (the line says -20)
3.  +45 degrees
```

## Summary

- One pole: flat, then −20 dB per decade; phase 0 to −90°.
- One zero: the mirror image.
- Error at the corner: 3 dB.

**Next:** [chapter 4.7](../07-bode-plots-putting-the-pieces-together/lesson.m.md) adds several of these.

**Further reading** (not consulted while writing this lesson). Any introduction to control or to filter design.
