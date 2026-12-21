# 14.7 Digital filters

**Question.** What is the difference between a filter that remembers its outputs and one that does not?

**You need:** [chapter 13.11](../../13-automatic-control/11-discretisation/lesson.m.md) and [chapter 14.3](../03-reading-a-spectrum/lesson.m.md). **You get:** a FIR filter by the window method, a second-order IIR section from the s plane.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 8000 Hz |
| $f_c$ | cut-off | 1000 Hz |
| FIR | taps | 63 |
| IIR | Butterworth, order 2 | |

## Equations

**FIR**: the output is a weighted sum of past inputs, $y_n = \sum h_k x_{n-k}$. Always stable; symmetric weights give a **linear phase**, a pure delay. The ideal low-pass cut to $M+1$ points and windowed:

$$h_n = \frac{\sin\omega_c(n - M/2)}{\pi (n - M/2)}\, w_n, \qquad \omega_c = 2\pi f_c/f_s \tag{1}$$

**IIR**: past outputs are fed back, $a_0y_n = \sum b_kx_{n-k} - \sum a_ky_{n-k}$. Apply Tustin to $1/(s^2 + \sqrt2 s + 1)$ after **prewarping** the corner, $K = \tan(\omega_c/2)$:

$$b = \frac{K^2}{D}[1,\,2,\,1], \quad a = \left[1,\; \frac{2(K^2-1)}{D},\; \frac{1-\sqrt2K+K^2}{D}\right], \quad D = 1 + \sqrt2K + K^2 \tag{2}$$

The frequency response of either is $B/A$ evaluated on the unit circle.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from IPython.display import Audio, display
from scipy.signal import lfilter
from scipy.signal.windows import hamming

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
fs, fc = 8000, 1000
wc = 2*np.pi*fc/fs
M = 62
n = np.arange(M + 1) - M/2 + 1e-12
h = (np.sin(wc*n)/(np.pi*n))*hamming(M + 1)
K = np.tan(wc/2)
D = 1 + np.sqrt(2)*K + K**2
b = K**2/D*np.array([1, 2, 1])
a = np.array([1, 2*(K**2 - 1)/D, (1 - np.sqrt(2)*K + K**2)/D])
poles = np.abs(np.roots(a))
print(f'poles = [{poles[0]:.4f} {poles[1]:.4f}]')
```

```text
poles = [0.5774 0.5774]
```

```python
f = np.linspace(1, 3999, 800)
z = np.exp(1j*2*np.pi*f/fs)
Hf = np.polyval(h, z)/z**M
Hi = np.polyval(b, z)/np.polyval(a, z)
plt.figure(figsize=(6.2, 5.6))
plt.subplot(2, 1, 1); plt.plot(f, 20*np.log10(np.abs(Hf)), color=BLUE, linewidth=2, label='FIR'); plt.plot(f, 20*np.log10(np.abs(Hi) + 1e-9), color=ORANGE, linewidth=2, label='IIR')
plt.ylim(-80, 5); plt.ylabel('dB'); plt.title('63 multiplications against 5'); plt.legend(loc='lower left')

def ph(H):
    return np.cumsum(np.append(np.angle(H[0]), np.angle(H[1:]/H[:-1])))

pf, pr = ph(Hf), ph(Hi)
p = f < 900
plt.subplot(2, 1, 2); plt.plot(f[p], pf[p], color=BLUE, linewidth=2); plt.plot(f[p], pr[p], color=ORANGE, linewidth=2); plt.ylabel('phase (rad)'); plt.xlabel('frequency (Hz)')
plt.show()
atCut = 20*np.log10([abs(np.interp(fc, f, np.real(H)) + 1j*np.interp(fc, f, np.imag(H))) for H in (Hf, Hi)])
print(f'atCut = [{atCut[0]:.4f} {atCut[1]:.4f}]')
```

![Figure 1](lesson.py_images/cell-006-1.png)

```text
atCut = [-6.0424 -3.0104]
```

### Listen

White noise, then the same noise through each filter.

```python
np.random.seed(2)
x = 0.2*np.random.randn(fs)
display(Audio(x, rate=fs, normalize=False))
display(Audio(lfilter(h, 1, x), rate=fs, normalize=False))
display(Audio(lfilter(b, a, x), rate=fs, normalize=False))
```

[Listen (WAV)](lesson.py_images/cell-008-1.wav)

[Listen (WAV)](lesson.py_images/cell-008-2.wav)

[Listen (WAV)](lesson.py_images/cell-008-3.wav)

## Check

The IIR has exactly $-3$ dB at the cut-off and stable poles; the FIR has linear phase and attenuates more.

```python
zc = np.exp(1j*wc)
assert abs(20*np.log10(abs(np.polyval(b, zc)/np.polyval(a, zc))) + 3.0103) < 0.001, '(2)'
assert np.all(poles < 1), 'stable'
assert np.max(np.abs(np.diff(np.diff(pf[p])))) < 1e-9, 'linear phase'
assert np.max(20*np.log10(np.abs(Hf[f > 1300]))) < -45 and abs(atCut[0] + 6) < 0.5, '(1)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Feedback: an IIR gets a sharp response from few numbers, but bends the phase and can be unstable; a FIR pays in length for exactness of phase.

## Limits

- **Finite word length** matters for IIR filters of high order: cascade second-order sections.

## Exercises

1. Delay of the FIR in milliseconds?
2. Multiplications per second of each?
3. Why prewarp?

### Solutions

```python
print(f'1.  {1e3*M/2/fs:.2f} ms')
print(f'2.  {63*fs:d} and {5*fs:d}')
print('3.  Tustin compresses the frequency axis: prewarping puts the corner where wanted')
```

```text
1.  3.88 ms
2.  504000 and 40000
3.  Tustin compresses the frequency axis: prewarping puts the corner where wanted
```

## Summary

- FIR: stable, linear phase, long. IIR: short, recursive.

**Next:** [chapter 14.8](../08-the-equaliser/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
