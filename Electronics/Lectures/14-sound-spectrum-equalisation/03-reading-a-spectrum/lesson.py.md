# 14.3 Reading a spectrum

**Question.** A pure tone shows a whole mountain in the spectrum. Why?

**You need:** [chapter 14.2](../02-from-fourier-to-the-fft/lesson.m.md). **You get:** leakage, windows, resolution and zero-padding.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 1000 Hz |
| $N$ | record length | 200 samples |
| tones | | 102.5 Hz and, later, 100 and 106 Hz |

## Equations

The DFT sees a record of length $T = N/f_s$, repeated for ever. Its lines are spaced $1/T$. A tone that does not complete a whole number of cycles **leaks** into all of them.

Multiplying by a **window** that goes smoothly to zero lowers the leakage, at the price of a wider peak:

$$w_{Hann}(n) = \tfrac12 - \tfrac12\cos\frac{2\pi n}{N-1} \tag{1}$$

Two tones are separated only if $\Delta f$ exceeds about $1/T$ (rectangular) or $2/T$ (Hann). **Zero-padding** draws the same transform at more points: it adds no information.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.signal.windows import hann, blackman

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
fs, N = 1000, 200
n = np.arange(N)
x = np.sin(2*np.pi*102.5*n/fs)
M = 8192
f = np.arange(M//2)*fs/M

def spec(x, w, M):
    X = np.abs(np.fft.fft(np.concatenate([x*w, np.zeros(M - len(x))])))
    return 20*np.log10(X[:M//2]/np.max(X) + 1e-9)

Sr, Sh, Sb = spec(x, np.ones(N), M), spec(x, hann(N), M), spec(x, blackman(N), M)
```

```python
plt.figure()
plt.plot(f, Sr, color=GRAY, label='rectangular')
plt.plot(f, Sh, color=BLUE, linewidth=2, label='Hann')
plt.plot(f, Sb, color=ORANGE, linewidth=2, label='Blackman')
plt.xlim(50, 160); plt.ylim(-100, 5); plt.xlabel('frequency (Hz)'); plt.ylabel('dB'); plt.title('One tone, three windows'); plt.legend()
plt.show()
far = f > 140
sidelobes = [np.max(Sr[far]), np.max(Sh[far]), np.max(Sb[far])]
print('sidelobes = [' + ' '.join(f'{s:.4f}' for s in sidelobes) + ']')
```

![Figure 1](lesson.py_images/cell-006-1.png)

```text
sidelobes = [-28.6384 -62.2381 -70.5448]
```

### Two close tones

```python
plt.figure(figsize=(6.2, 5.2))
dip = []
for m, L in enumerate([100, 500]):
    n = np.arange(L)
    y = np.sin(2*np.pi*100*n/fs) + np.sin(2*np.pi*106*n/fs)
    S = spec(y, np.ones(L), M)
    plt.subplot(2, 1, m + 1); plt.plot(f, S, color=BLUE, linewidth=1.5); plt.xlim(80, 130); plt.ylim(-30, 2); plt.ylabel(f'{L:d} samples')
    dip.append(np.min(S[(f > 101.5) & (f < 104.5)]))
plt.xlabel('frequency (Hz)')
plt.show()
print(f'dip = [{dip[0]:.4f} {dip[1]:.4f}]')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
dip = [-0.1482 -60.0207]
```

## Check

Windows lower the far leakage by tens of decibels; 100 samples cannot separate tones 6 Hz apart, 500 can.

```python
print(f'side {sidelobes[0]:.2f} {sidelobes[1]:.2f} {sidelobes[2]:.2f} dip {dip[0]:.2f} {dip[1]:.2f}')
assert sidelobes[0] > -35 and sidelobes[1] < -60 and sidelobes[2] < sidelobes[0] - 30, 'windows'
assert dip[0] > -3 and dip[1] < -10, 'resolution'
print('all checks passed')
```

```text
side -28.64 -62.24 -70.54 dip -0.15 -60.02
all checks passed
```

### Answer

Because the record is cut: the transform is that of the tone multiplied by a rectangle. A smoother cut gives a narrower base.

## Limits

- **Amplitude** read from a peak is low if the tone falls between lines; zero-padding or a flat-top window helps.

## Exercises

1. Line spacing of our 200 samples?
2. Record needed to separate 1 Hz with a Hann window?
3. Does zero-padding to 8192 improve resolution?

### Solutions

```python
print(f'1.  {fs/N:.0f} Hz')
print(f'2.  about {2:d} s')
print('3.  no: it only draws the same curve more finely')
```

```text
1.  5 Hz
2.  about 2 s
3.  no: it only draws the same curve more finely
```

## Summary

- Resolution comes from duration; windows control leakage.

**Next:** [chapter 14.4](../04-the-spectrogram/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
