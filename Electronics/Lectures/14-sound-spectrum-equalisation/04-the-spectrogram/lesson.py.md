# 14.4 The spectrogram

**Question.** How can we see both when and at what frequency?

**You need:** [chapter 14.3](../03-reading-a-spectrum/lesson.m.md). **You get:** the short-time transform and its time-frequency trade.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 4000 Hz |
| signal | a rising tone, then a click | 2 s |
| windows | | 32 and 512 samples |

## Equations

Cut the signal into overlapping windowed frames and transform each:

$$X(m, k) = \sum_{n=0}^{L-1} x(n + mH)\, w(n)\, e^{-j2\pi kn/L} \tag{1}$$

A frame of length $L$ lasts $L/f_s$ and resolves $f_s/L$: the product is fixed,

$$\Delta t\,\Delta f \approx 1 \tag{2}$$

A **linear chirp** $x = \sin\big(2\pi (f_1t + \tfrac{\beta}{2} t^2)\big)$ has instantaneous frequency $f_1 + \beta t$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from IPython.display import Audio, display
from scipy.signal.windows import hann

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
fs = 4000
t = np.arange(2*fs)/fs
x = np.sin(2*np.pi*(200*t + 0.5*600*t**2))
x[fs - 1:fs + 5] = 6
display(Audio(0.3*x/np.max(np.abs(x)), rate=fs, normalize=False))
```

[Listen (WAV)](lesson.py_images/cell-005-1.wav)

```python
def stft(x, L, H, fs):
    w = hann(L)
    M = (len(x) - L)//H + 1
    S = np.zeros((L//2 + 1, M))
    for m in range(M):
        X = np.fft.fft(x[m*H:m*H + L]*w)
        S[:, m] = 20*np.log10(np.abs(X[:L//2 + 1]) + 1e-6)
    tm = (np.arange(M)*H + L/2)/fs
    fr = np.arange(L//2 + 1)*fs/L
    return S, tm, fr

plt.figure(figsize=(6.2, 6.4))
for m, L in enumerate([32, 512]):
    S, tm, fr = stft(x, L, L//4, fs)
    dt, df = tm[1] - tm[0], fr[1] - fr[0]
    plt.subplot(2, 1, m + 1)
    plt.imshow(np.maximum(S, -20), extent=[tm[0] - dt/2, tm[-1] + dt/2, fr[0] - df/2, fr[-1] + df/2], origin='lower', aspect='auto', interpolation='nearest')
    plt.ylabel('Hz'); plt.title(f'window of {L:d} samples')
plt.xlabel('time (s)')
plt.show()
```

![Figure 1](lesson.py_images/cell-006-1.png)

## Check

The ridge follows $f_1 + \beta t$; the short window locates the click in time, the long one the frequency.

```python
S, tm, fr = stft(x, 512, 128, fs)
k = np.flatnonzero(tm > 0.5)[0]
i = np.argmax(S[:, k])
assert abs(fr[i] - (200 + 600*tm[k])) < 2*fs/512, 'chirp'
S2, tm2, _ = stft(x, 32, 8, fs)
level = np.mean(S2, axis=0)
broad = tm2[level > np.max(level) - 6]
assert np.max(broad) - np.min(broad) < 0.02 and abs(np.mean(broad) - 1) < 0.02, 'click located'
print('all checks passed')
```

```text
all checks passed
```

### Answer

With a short-time transform, choosing the window according to what matters: short for events, long for pitch.

## Limits

- **No window wins**: that is (2).
- Other representations (wavelets) vary the window with frequency.

## Exercises

1. $\Delta f$ with 512 samples at 4000 Hz?
2. Duration of that frame?
3. Frequency of the chirp at 1.5 s?

### Solutions

```python
print(f'1.  {fs/512:.1f} Hz')
print(f'2.  {1e3*512/fs:.0f} ms')
print(f'3.  {200 + 600*1.5:.0f} Hz')
```

```text
1.  7.8 Hz
2.  128 ms
3.  1100 Hz
```

## Summary

- Frames, windows, FFT, picture.

**Next:** [chapter 14.5](../05-microphones-loudspeakers-crossovers/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
