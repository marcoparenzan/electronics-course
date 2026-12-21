# 14.8 The equaliser

**Question.** How does an equaliser move one band without touching the others?

**You need:** [chapter 14.7](../07-digital-filters/lesson.m.md). **You get:** peaking sections, their sum on a Bode plot, applied to a sound.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 8000 Hz |
| bands | centres | 125, 500, 2000 Hz |
| gains | | +9, −12, +6 dB |
| $Q$ | | 1.4 |

## Equations

A **peaking section** has unit gain far from its centre and $A^2 = 10^{G/20}$ at the centre:

$$H(s) = \frac{s^2 + s\,A/Q + 1}{s^2 + s/(AQ) + 1}, \qquad A = 10^{G/40} \tag{1}$$

Cutting by $G$ is the exact inverse of boosting by $G$. With Tustin and prewarping, $\omega_0 = 2\pi f_0/f_s$ and $\alpha = \sin\omega_0/2Q$:

$$b = [1+\alpha A,\; -2\cos\omega_0,\; 1-\alpha A], \qquad a = [1+\alpha/A,\; -2\cos\omega_0,\; 1-\alpha/A] \tag{2}$$

Sections in cascade multiply: their responses **add in decibels**. A *graphic* equaliser fixes $f_0$ and $Q$; a *parametric* one lets you move them.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from IPython.display import Audio, display
from scipy.signal import lfilter

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
fs = 8000
f0 = np.array([125, 500, 2000])
G = np.array([9, -12, 6])
Q = 1.4

def peak(f0, G, Q, fs):
    A = 10**(G/40)
    w = 2*np.pi*f0/fs
    al = np.sin(w)/(2*Q)
    b = [1 + al*A, -2*np.cos(w), 1 - al*A]
    a = [1 + al/A, -2*np.cos(w), 1 - al/A]
    return b, a

f = np.logspace(np.log10(20), np.log10(3900), 500)
z = np.exp(1j*2*np.pi*f/fs)
total = np.ones(len(z))
```

```python
plt.figure()
plt.semilogx(f, 0*f, color=GRAY)
centre = np.zeros(3)
for k in range(3):
    b, a = peak(int(f0[k]), int(G[k]), Q, fs)
    H = np.polyval(b, z)/np.polyval(a, z)
    total = total*H
    plt.semilogx(f, 20*np.log10(np.abs(H)), '--', color=GRAY)
    zc = np.exp(1j*2*np.pi*f0[k]/fs)
    centre[k] = 20*np.log10(abs(np.polyval(b, zc)/np.polyval(a, zc)))
plt.semilogx(f, 20*np.log10(np.abs(total)), color=BLUE, linewidth=2)
plt.xlabel('frequency (Hz)'); plt.ylabel('dB'); plt.title('Three bands and their sum')
plt.show()
print('centre = [' + ' '.join(f'{c:.4f}' for c in centre) + ']')
```

![Figure 1](lesson.py_images/cell-006-1.png)

```text
centre = [9.0000 -12.0000 6.0000]
```

### Listen

A chord of the three centre frequencies, before and after.

```python
t = np.arange(fs)/fs
x = 0.15*(np.sin(2*np.pi*125*t) + np.sin(2*np.pi*500*t) + np.sin(2*np.pi*2000*t))
y = x
for k in range(3):
    b, a = peak(int(f0[k]), int(G[k]), Q, fs)
    y = lfilter(b, a, y)
display(Audio(x, rate=fs, normalize=False))
display(Audio(y, rate=fs, normalize=False))
X, Y = np.abs(np.fft.fft(x[1600:8000])), np.abs(np.fft.fft(y[1600:8000]))
bins = [int(round(0.8*v)) for v in f0]
changed = 20*np.log10(Y[bins]/X[bins])
print('changed = [' + ' '.join(f'{c:.4f}' for c in changed) + ']')
```

[Listen (WAV)](lesson.py_images/cell-008-1.wav)

[Listen (WAV)](lesson.py_images/cell-008-2.wav)

```text
changed = [8.4753 -11.5040 5.6742]
```

## Check

Each section gives its gain at its centre; the tones change by the value of the total curve.

```python
assert np.max(np.abs(centre - G)) < 1e-9, '(1), (2)'
b1, a1 = peak(500, 12, Q, fs)
b2, a2 = peak(500, -12, Q, fs)
assert np.max(np.abs(np.polyval(b1, z)/np.polyval(a1, z)*np.polyval(b2, z)/np.polyval(a2, z) - 1)) < 1e-9, 'inverse'
want = 20*np.log10(np.abs(np.interp(f0, f, np.real(total)) + 1j*np.interp(f0, f, np.imag(total))))
assert np.max(np.abs(changed - want)) < 0.1, 'applied'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Its poles and zeros sit close together: away from the centre they cancel, near it they do not.

## Limits

- **Neighbouring bands interact**: the total is not exactly the slider positions.
- Boosting can clip: leave headroom.

## Exercises

1. $A$ for +12 dB?
2. What does a larger $Q$ do?
3. Gain of the total far above the last band?

### Solutions

```python
print(f'1.  {10**(12/40):.3f}')
print('2.  narrower peak')
print('3.  0 dB')
```

```text
1.  1.995
2.  narrower peak
3.  0 dB
```

## Summary

- Peaking biquads in cascade.

**Next:** [chapter 14.9](../09-the-room/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
