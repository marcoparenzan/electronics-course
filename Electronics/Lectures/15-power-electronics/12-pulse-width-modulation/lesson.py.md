# 15.12 Pulse width modulation

**Question.** How can two voltage levels make a sine wave?

**You need:** [chapter 14.2](../../14-sound-spectrum-equalisation/02-from-fourier-to-the-fft/lesson.m.md) and [chapter 15.11](../11-half-bridge-and-h-bridge/lesson.m.md). **You get:** sinusoidal PWM and its spectrum.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{dc}$ | | 400 V |
| $f_1$ | wanted frequency | 50 Hz |
| $f_c$ | carrier | 2 kHz, then 5 kHz |
| $m$ | modulation index | 0.8 |

## Equations

Compare a slow sine $m\sin 2\pi f_1t$ with a fast triangle between $-1$ and $1$. When the sine is above, the output is $+V_{dc}$, otherwise $-V_{dc}$ (**bipolar** PWM). The local average follows the sine, so the fundamental has amplitude

$$\hat v_1 = m V_{dc}, \qquad m \le 1 \tag{1}$$

The rest of the spectrum sits around the carrier and its multiples, far from $f_1$: easy to filter.

In **unipolar** PWM the two legs compare with $+$ and $-$ the sine; the output takes the values $+V_{dc}, 0, -V_{dc}$ and the first group of harmonics moves to $2f_c$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Vdc, f1, m, N = 400, 50, 0.8, 2**16
t = np.arange(N)/N*0.02

def tri(fc):
    return 4*np.abs(np.mod(t*fc, 1) - 0.5) - 1

ref = m*np.sin(2*np.pi*f1*t)

def bip(fc):
    return Vdc*(2*(ref > tri(fc)).astype(float) - 1)

def uni(fc):
    return Vdc*((ref > tri(fc)).astype(float) - (-ref > tri(fc)).astype(float))

def spec(v):
    return np.abs(np.fft.fft(v))*2/len(v)
```

```python
v = bip(2000)
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(1e3*t, tri(2000), color=GRAY); plt.plot(1e3*t, ref, color=BLUE, linewidth=2); plt.ylabel('reference'); plt.title('Carrier, reference and output')
plt.subplot(2, 1, 2); plt.plot(1e3*t, v, color=ORANGE); plt.ylabel('V'); plt.xlabel('time (ms)')
plt.show()
```

![Figure 1](lesson.py_images/cell-006-1.png)

### Spectra

```python
h = np.arange(251)                                   # harmonic numbers of 50 Hz
Sb, Su = spec(bip(2000)), spec(uni(2000))
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.stem(h*f1, Sb[h]); plt.ylabel('bipolar (V)'); plt.title('Amplitude of each harmonic')
plt.subplot(2, 1, 2); plt.stem(h*f1, Su[h]); plt.ylabel('unipolar (V)'); plt.xlabel('frequency (Hz)')
plt.show()
fundamental = [Sb[1], Su[1]]
print(f'fundamental = [{fundamental[0]:.4f} {fundamental[1]:.4f}]')
low = [np.max(Sb[2:20]), np.max(Su[2:20])]
print(f'low = [{low[0]:.4f} {low[1]:.4f}]')
kb = np.argmax(Sb[19:60]) + 1
ku = np.argmax(Su[19:120]) + 1
firstGroup = [(kb + 18)*f1, (ku + 18)*f1]
print(f'firstGroup = [{firstGroup[0]} {firstGroup[1]}]')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
fundamental = [320.0245 320.0245]
low = [0.1208 0.0794]
firstGroup = [2000 4050]
```

## Check

The fundamental is $mV_{dc}$, the low harmonics are almost absent, and unipolar PWM moves the first group to twice the carrier.

```python
assert max(abs(fundamental[0] - m*Vdc), abs(fundamental[1] - m*Vdc)) < 2, '(1)'
assert max(low) < 0.02*Vdc, 'clean at low frequency'
assert firstGroup[0] == 2000 and abs(firstGroup[1] - 4000) <= 150, 'first group'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The sine is in the average. Switching puts the error at high frequency, where a small filter removes it.

## Limits

- **Overmodulation** ($m > 1$) raises the fundamental but brings back low harmonics.
- Dead time (chapter 15.11) adds distortion not shown here.

## Exercises

1. Peak fundamental with $m = 0.5$?
2. Largest rms of the fundamental from 400 V dc?
3. Why choose $f_c$ a multiple of $f_1$?

### Solutions

```python
print(f'1.  {0.5*Vdc:g} V')
print(f'2.  {Vdc/np.sqrt(2):.0f} V')
print('3.  otherwise subharmonics appear')
```

```text
1.  200 V
2.  283 V
3.  otherwise subharmonics appear
```

## Summary

- PWM: the information is in the pulse widths.

**Next:** [chapter 15.13](../13-the-single-phase-inverter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
