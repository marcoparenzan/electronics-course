# 14.1 Sound as a signal

**Question.** Why do a flute and a violin playing the same note sound different?

**You need:** [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md). **You get:** pressure, level, pitch and timbre; tones built from harmonics, plotted and played.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | sampling frequency | 8000 Hz |
| $f_0$ | fundamental | 220 Hz |
| $p_{ref}$ | reference pressure | 20 µPa |

## Equations

Sound is a small oscillation of air pressure. Its **level** is logarithmic:

$$L = 20\log_{10}\frac{p_{rms}}{20\,\mu\text{Pa}}\ \text{dB SPL} \tag{1}$$

**Pitch** follows the fundamental frequency, on a logarithmic scale too: an octave is a factor 2, a semitone $2^{1/12}$. **Timbre** is mostly the recipe of harmonics:

$$x(t) = \sum_{k} a_k \sin(2\pi k f_0 t + \varphi_k) \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from IPython.display import Audio, display

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
fs, f0 = 8000, 220
t = np.arange(fs)/fs
pure = np.sin(2*np.pi*f0*t)
odd, full_ = 0, 0
for k in range(1, 12):
    if k % 2 == 1:
        odd = odd + np.sin(2*np.pi*k*f0*t)/k
    full_ = full_ + (-1)**(k + 1)*np.sin(2*np.pi*k*f0*t)/k
odd = odd/np.max(np.abs(odd))
full_ = full_/np.max(np.abs(full_))
```

```python
plt.figure(figsize=(6.2, 5.6))
n = slice(0, 100)
plt.subplot(3, 1, 1); plt.plot(1e3*t[n], pure[n], color=BLUE, linewidth=2); plt.title('Same pitch, three timbres'); plt.ylabel('pure')
plt.subplot(3, 1, 2); plt.plot(1e3*t[n], odd[n], color=ORANGE, linewidth=2); plt.ylabel('odd')
plt.subplot(3, 1, 3); plt.plot(1e3*t[n], full_[n], color=GRAY, linewidth=2); plt.ylabel('all'); plt.xlabel('time (ms)')
plt.show()
```

![Figure 1](lesson.py_images/cell-006-1.png)

### Listen

One second each: the pure tone, the odd harmonics, all harmonics.

```python
display(Audio(0.5*pure, rate=fs, normalize=False))
display(Audio(0.5*odd, rate=fs, normalize=False))
display(Audio(0.5*full_, rate=fs, normalize=False))
```

[Listen (WAV)](lesson.py_images/cell-008-1.wav)

[Listen (WAV)](lesson.py_images/cell-008-2.wav)

[Listen (WAV)](lesson.py_images/cell-008-3.wav)

```python
A = np.abs(np.fft.fft(odd))*2/fs
harmonics = A[f0*np.arange(1, 7)]
print('harmonics = [' + ' '.join(f'{h:.4f}' for h in harmonics) + ']')

def L(prms):
    return 20*np.log10(prms/20e-6)

levels = [L(20e-6), L(0.02), L(1)]
print('levels = [' + ' '.join(f'{x:.4f}' for x in levels) + ']')
```

```text
harmonics = [1.0782 0.0000 0.3594 0.0000 0.2156 0.0000]
levels = [0.0000 60.0000 93.9794]
```

## Check

The spectrum of the second tone holds only odd harmonics, falling as $1/k$.

```python
assert np.max(harmonics[[1, 3, 5]]) < 1e-9, 'no even harmonics'
assert abs(harmonics[2]/harmonics[0] - 1/3) < 1e-9 and abs(harmonics[4]/harmonics[0] - 1/5) < 1e-9, '1/k'
assert abs(levels[2] - 93.98) < 0.01, '(1)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Because their harmonics differ in strength (and in how they start and stop, which this steady tone does not show).

## Limits

- **Loudness is not level**: the ear is less sensitive at low and very high frequencies.
- Phases change the waveform but are hardly audible here.

## Exercises

1. Level of 2 Pa rms?
2. Frequency one octave and a fifth above 220 Hz (equal temperament)?
3. Why stop at the 11th harmonic here?

### Solutions

```python
print(f'1.  {L(2):.0f} dB')
print(f'2.  {220*2**(19/12):.1f} Hz')
print(f'3.  harmonics must stay below fs/2: {11*f0:d} Hz is inside')
```

```text
1.  100 dB
2.  659.3 Hz
3.  harmonics must stay below fs/2: 2420 Hz is inside
```

## Summary

- dB SPL, octaves, harmonics.

**Next:** [chapter 14.2](../02-from-fourier-to-the-fft/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
