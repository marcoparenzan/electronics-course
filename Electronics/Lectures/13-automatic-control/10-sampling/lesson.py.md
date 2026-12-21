# 13.10 Sampling

**Question.** A 900 Hz tone sampled 1000 times a second: what do we see?

**You need:** [chapter 11.2](../../11-active-filters/02-butterworth-chebyshev-bessel/lesson.m.md). **You get:** aliasing, the sampling theorem, reconstruction and the anti-alias filter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | sampling frequency | 1000 Hz |
| $f_1, f_2$ | two tones | 100 Hz, 900 Hz |
| filter | Butterworth, order 4 | 200 Hz |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left x(t)',
    'box 0,2 2.5,2 low-pass',
    'switch 2.5,2 4.5,2 T',
    'box 4.5,2 6.5,2 ADC',
    'terminal 7.5,2 @right x_n',
    'wire 6.5,2 7.5,2',
], 'Filter, then sample, then convert')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Sampling every $T = 1/f_s$ keeps only $x_n = x(nT)$. A sinusoid of frequency $f$ and one of frequency $f - kf_s$ give **the same samples**. The frequency seen is

$$f_a = \left| f - f_s\,\mathrm{round}(f/f_s) \right| \tag{1}$$

**Sampling theorem**: a signal with nothing above $f_s/2$ can be rebuilt exactly,

$$x(t) = \sum_n x_n\, \mathrm{sinc}\!\left(\frac{t - nT}{T}\right) \tag{2}$$

What lies above $f_s/2$ must be removed **before** sampling: no computation can separate it afterwards.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
fs = 1000
n = np.arange(1000)
x1, x2 = np.cos(2*np.pi*100*n/fs), np.cos(2*np.pi*900*n/fs)
same = np.max(np.abs(x1 - x2))
print(f'same = {same:.4e}')
tc = np.arange(2001)*1e-5
plt.figure()
plt.plot(1e3*tc, np.cos(2*np.pi*900*tc), color=GRAY); plt.plot(1e3*tc, np.cos(2*np.pi*100*tc), color=BLUE, linewidth=2)
plt.plot(1e3*n[:21]/fs, x2[:21], 'o', color=ORANGE); plt.xlabel('time (ms)'); plt.ylabel('V'); plt.title('Two signals, the same samples')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

```text
same = 1.0905e-12
```

```python
X = np.abs(np.fft.fft(x2))*2/len(n)
k = np.argmax(X[:500])
seen = k*fs/len(n)
print(f'seen = {seen:g}')
predicted = abs(900 - fs*np.round(900/fs))
print(f'predicted = {predicted:g}')
```

```text
seen = 100
predicted = 100
```

### Rebuilding, and filtering first

```python
# sinc reconstruction of a 100 Hz tone from its samples
t = 0.4 + np.arange(201)*1e-4
m = np.arange(1000)
y = np.zeros(len(t))
for k in range(len(t)):
    u = fs*t[k] - m + 1e-12
    y[k] = np.sum(x1*np.sin(np.pi*u)/(np.pi*u))
rebuildError = np.max(np.abs(y - np.cos(2*np.pi*100*t)))
print(f'rebuildError = {rebuildError:.4e}')
gain = 1/np.sqrt(1 + (np.array([100, 900])/200)**8)
attenuation_dB = -20*np.log10(gain)
print(f'attenuation_dB = [{attenuation_dB[0]:.4f} {attenuation_dB[1]:.4f}]')
```

```text
rebuildError = 6.6257e-04
attenuation_dB = [0.0169 52.2570]
```

## Check

The 900 Hz tone appears at the frequency of (1), and the in-band tone is rebuilt by (2).

```python
assert same < 1e-9 and seen == predicted, '(1)'
assert rebuildError < 0.01, '(2)'
assert attenuation_dB[0] < 0.02 and attenuation_dB[1] > 50, 'anti-alias'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A 100 Hz tone, indistinguishable from a real one. The filter in front of the converter is the only remedy.

## Limits

- **A finite record** makes (2) approximate, more so near its ends.
- Sampling much faster than needed makes the analogue filter easier.

## Exercises

1. Alias of 1700 Hz at 1000 Hz sampling?
2. Lowest $f_s$ for audio to 20 kHz?
3. Why does a filmed wheel seem to turn backwards?

### Solutions

```python
print(f'1.  {abs(1700 - 1000*round(1.7)):d} Hz')
print('2.  above 40 kHz')
print('3.  its rotation is above half the frame rate: it aliases to a negative frequency')
```

```text
1.  300 Hz
2.  above 40 kHz
3.  its rotation is above half the frame rate: it aliases to a negative frequency
```

## Summary

- Aliasing is irreversible.
- Filter below $f_s/2$, then sample.

**Next:** [chapter 13.11](../11-discretisation/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
