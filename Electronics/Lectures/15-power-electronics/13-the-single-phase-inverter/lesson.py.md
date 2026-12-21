# 15.13 The single-phase inverter

**Question.** How large must the output filter be for 3% distortion?

**You need:** [chapter 15.12](../12-pulse-width-modulation/lesson.m.md) and [chapter 11.1](../../11-active-filters/01-filter-specifications/lesson.m.md). **You get:** bridge, PWM and LC filter: the waveform and its distortion.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{dc}$ | | 400 V |
| output | | 230 V rms, 50 Hz |
| $f_c$ | carrier, unipolar | 10 kHz |
| $R$ | load | 26.5 Ω (2 kW) |
| $L, C$ | filter | to be chosen |

```python
from circuits import schematic

schematic([
    'box 0,2 2.5,2 bridge',
    'inductor 2.5,2 4.5,2 L',
    'capacitor 4.5,2 4.5,0 C',
    'wire 4.5,2 6.5,2',
    'resistor 6.5,2 6.5,0 R',
    'wire 0,0 6.5,0',
], 'Inverter and LC filter')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The bridge produces the PWM wave of chapter 15.12; the filter

$$H(s) = \frac{1}{1 + sL/R + s^2LC} \tag{1}$$

passes 50 Hz and attenuates the carrier group by about $(f_0/2f_c)^2$, with $f_0 = 1/2\pi\sqrt{LC}$. The **total harmonic distortion** is

$$THD = \frac{\sqrt{\sum_{h\ge2} V_h^2}}{V_1} \tag{2}$$

Since the circuit is linear, each harmonic can be filtered separately: multiply the spectrum by (1).

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Vdc, f1, fc, R, N = 400, 50, 10e3, 26.5, 2**17
t = np.arange(N)/N*0.02
m = 230*np.sqrt(2)/Vdc
print(f'm = {m:.4f}')
tri = 4*np.abs(np.mod(t*fc, 1) - 0.5) - 1
ref = m*np.sin(2*np.pi*f1*t)
v = Vdc*((ref > tri).astype(float) - (-ref > tri).astype(float))
X = np.fft.fft(v)
h = np.concatenate([np.arange(N//2), np.arange(-N//2, 0)])
w = 2*np.pi*f1*h
```

```text
m = 0.8132
```

```python
def filtered(X, w, L, C, R):
    s = 1j*w
    Y = X/(1 + s*L/R + s**2*L*C)
    out = np.real(np.fft.ifft(Y))
    A = np.abs(Y[1:1001])
    thd = np.sqrt(np.sum(A[1:]**2))/A[0]
    return out, thd

L = np.array([0.2e-3, 0.5e-3, 1e-3, 2e-3])
C = 10e-6
thd = np.array([filtered(X, w, l, C, R)[1] for l in L])
f0 = 1/(2*np.pi*np.sqrt(L*C))
for l, f_, d_ in zip(L, f0, thd):
    print(f'L = {1e3*l:4.1f} mH   f0 = {f_:6.0f} Hz   THD = {100*d_:.4f}%')
```

```text
L =  0.2 mH   f0 =   3559 Hz   THD = 1.9789%
L =  0.5 mH   f0 =   2251 Hz   THD = 0.7911%
L =  1.0 mH   f0 =   1592 Hz   THD = 0.4079%
L =  2.0 mH   f0 =   1125 Hz   THD = 0.2263%
```

```python
out, d = filtered(X, w, 1e-3, C, R)
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(1e3*t, v, color=GRAY); plt.ylabel('bridge (V)'); plt.title('Before and after a 1 mH, 10 uF filter')
plt.subplot(2, 1, 2); plt.plot(1e3*t, out, color=BLUE, linewidth=2); plt.ylabel('load (V)'); plt.xlabel('time (ms)')
plt.show()
rms_ = np.sqrt(np.mean(out**2))
print(f'rms_ = {rms_:.4f}')
needed = np.flatnonzero(thd < 0.03)[0]
chosen_mH = 1e3*L[needed]
print(f'chosen_mH = {chosen_mH:g}')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
rms_ = 230.1615
chosen_mH = 0.2
```

### Distortion against filter size

```python
Ls = np.logspace(np.log10(1e-4), np.log10(3e-3), 25)
th = np.array([filtered(X, w, l, C, R)[1] for l in Ls])
plt.figure()
plt.loglog(1e3*Ls, 100*th, color=ORANGE, linewidth=2); plt.loglog(1e3*Ls, 3*np.ones(25), '--', color=GRAY); plt.xlabel('L (mH)'); plt.ylabel('THD (%)'); plt.title('C = 10 uF')
plt.show()
```

![Figure 3](lesson.py_images/cell-010-1.png)

## Check

The output has the wanted rms value, and distortion falls as the filter grows.

```python
assert abs(rms_/230 - 1) < 0.02, '230 V'
assert np.all(np.diff(thd) < 0), 'monotonic'
assert thd[3] < 0.03, 'design'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Read from the table: the smallest value of the list below 3%. Filter size trades against distortion, cost and the voltage dropped at 50 Hz.

## Limits

- **Open loop**: with a nonlinear load the distortion rises; a voltage loop is needed.
- The LC resonance rings at no load.

## Exercises

1. Resonance with 1 mH and 10 µF?
2. Capacitor current at 50 Hz?
3. Why unipolar PWM?

### Solutions

```python
print(f'1.  {1/(2*np.pi*np.sqrt(1e-3*10e-6)):.0f} Hz')
print(f'2.  {230*2*np.pi*50*10e-6:.2f} A rms')
print('3.  first harmonics at twice the carrier, smaller filter')
```

```text
1.  1592 Hz
2.  0.72 A rms
3.  first harmonics at twice the carrier, smaller filter
```

## Summary

- PWM plus LC: a sine from a DC source.

**Next:** [chapter 15.14](../14-three-phase-systems/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
