# 3.10 Fourier: every periodic signal is a sum of sines

**Question.** A square wave of 1 kHz goes through a RC low-pass with corner at 2 kHz. What comes out?

**You need:** [chapter 3.4](../04-ac-analysis/lesson.m.md), [chapter 3.2](../02-eulers-formula-and-phasors/lesson.m.md) and [chapter 2.7](../../02-circuits-with-memory/07-companion-models/lesson.m.md). **You get:** the Fourier series, the line spectrum, and a second way to solve a circuit driven by any periodic source.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $T$ | period | 1 ms |
| $f_1 = 1/T$ | fundamental frequency | 1 kHz |
| $b_n$ | amplitude of the $n$-th harmonic | |
| $R, C$ | the filter | 1 kΩ, 80 nF |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left square',
    'resistor 0,3 3,3 R',
    'capacitor 3,3 3,0 C',
    'wire 3,0 0,0',
    'voltage 4.5,2.6 4.5,0.4 v_{out}',
], 'A square wave into a low-pass')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### The series

A periodic signal of period $T$ with angular frequency $\omega_1 = 2\pi/T$ can be written as

$$x(t) = a_0 + \sum_{n=1}^{\infty} \big[a_n\cos n\omega_1 t + b_n \sin n\omega_1 t\big] \tag{1}$$

### Finding the coefficients

Over a whole period, sines and cosines of different $n$ are **orthogonal**: the average of their product is zero. Multiply (1) by $\sin m\omega_1 t$ and average; only one term survives:

$$a_n = \frac{2}{T}\int_0^T x\cos n\omega_1 t\,dt, \qquad b_n = \frac2T\int_0^T x\sin n\omega_1 t\,dt \tag{2}$$

### The square wave

Value $+1$ for half a period, $-1$ for the other. The integrals give $a_n = 0$ and

$$b_n = \frac{4}{\pi n}\ \text{ for odd } n, \qquad 0 \text{ for even } n \tag{3}$$

### Through the circuit

Linearity (chapter 1.6): filter each harmonic separately, with $H(j n\omega_1) = 1/(1 + j n\omega_1 RC)$, then add them.

$$y(t) = \sum_n b_n\,\lvert H_n\rvert\,\sin(n\omega_1 t + \arg H_n) \tag{4}$$

## Compute

### Building a square wave

```python
import numpy as np
import matplotlib.pyplot as plt

T = 1e-3
w1 = 2 * np.pi / T
t = np.linspace(0, 2 * T, 2001)

def square_sum(t, w1, N):
    y = np.zeros(len(t))
    for n in range(1, N + 1, 2):
        y = y + 4 / (np.pi * n) * np.sin(n * w1 * t)            # (3)
    return y

BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
square = np.sign(np.sin(w1 * t))
plt.figure(figsize=(6.2, 6.2))
plt.subplot(2, 1, 1)
plt.plot(1000 * t, square, 'k:', label='square')
plt.plot(1000 * t, square_sum(t, w1, 1), color=ORANGE, linewidth=1.5, label='up to n=1')
plt.plot(1000 * t, square_sum(t, w1, 5), color=BLUE, linewidth=1.5, label='n=5')
plt.plot(1000 * t, square_sum(t, w1, 49), 'k', linewidth=1, label='n=49')
plt.legend(); plt.ylim(-1.5, 1.9); plt.title('Adding odd harmonics')
plt.subplot(2, 1, 2)
n = np.arange(1, 16)
b = np.mod(n, 2) * 4 / (np.pi * n)
plt.stem(n, b)
plt.xlabel('harmonic number'); plt.ylabel('amplitude'); plt.title('Line spectrum')
plt.show()
```

![Figure 2](lesson.py_images/cell-005-1.png)

The bumps next to the jumps do not disappear with more terms: they get narrower. This is Gibbs' phenomenon, about 9% of the jump.

### Through the filter

```python
R, C, N = 1e3, 80e-9, 199
y = np.zeros(len(t))
for n in range(1, N + 1, 2):
    H = 1 / (1 + 1j * n * w1 * R * C)
    y = y + 4 / (np.pi * n) * abs(H) * np.sin(n * w1 * t + np.angle(H))         # (4)
```

## Check

**First:** the coefficients (2) computed numerically against (3). **Second:** the filtered signal against simulator v2, which knows nothing of Fourier. The simulation is taken after the transient has died. **Third:** Parseval: the mean square of the wave equals the sum of $b_n^2/2$.

```python
from circuits import circuit_tran

tk = np.linspace(0, T, 200001)
for n in range(1, 6):
    bn = 2 / T * np.trapz(np.sign(np.sin(w1 * tk)) * np.sin(n * w1 * tk), tk)
    assert abs(bn - (n % 2) * 4 / (np.pi * n)) < 1e-4, 'coefficients'

sim = circuit_tran(['V1 a 0 pulse(-1,1,0,0.5m,1m)', 'R1 a b 1k', 'C1 b 0 80n'], 1e-6, 10e-3)
out = sim.v['b']
last = sim.t >= 8e-3
expect = np.interp(np.mod(sim.t[last], T), t, y)
middle = np.abs(np.mod(sim.t[last], T / 2) - T / 4) < 0.15e-3
err = np.max(np.abs(out[last][middle] - expect[middle]))
print(f'err = {err:.5g}')
assert err < 0.02, 'simulation'

n = np.arange(1, 100002, 2)
assert abs(np.sum((4 / (np.pi * n))**2 / 2) - 1) < 1e-5, 'Parseval'
print('all checks passed')
```

```text
err = 0.0035878
all checks passed
```

```python
plt.figure()
plt.plot(1000 * t, np.sign(np.sin(w1 * t)), 'k:', label='input')
plt.plot(1000 * t, y, color=BLUE, linewidth=2, label='Fourier, steady state')
start = sim.t <= 2e-3
plt.plot(1000 * sim.t[start], sim.v['b'][start], color=ORANGE, label='simulation from rest')
plt.legend()
plt.xlabel('time (ms)'); plt.ylabel('voltage (V)'); plt.title('The same output, two ways')
plt.show()
```

![Figure 3](lesson.py_images/cell-010-1.png)

The two curves differ only at the start: the simulation begins with an empty capacitor, the series describes the steady state.

### Answer

A rounded square wave: each edge becomes an exponential with time constant 80 µs, short against the half period of 500 µs. The third harmonic is reduced to 55% and shifted, the higher ones more.

## Limits

- **Only periodic signals.** Others need the Fourier transform (chapter 4.2 and 14.2).
- **Only linear circuits** allow the harmonics to be treated one by one.
- **Real edges are not instantaneous**, so real high harmonics are smaller.
- **Truncating the series leaves Gibbs' bumps.**

## Exercises

1. The average of a signal that is 5 V for 30% of the period and 0 V otherwise?
2. What fraction of the power of the square wave is in the fundamental?
3. What is $\lvert H\rvert$ at the fifth harmonic in our filter?

### Solutions

```python
print(f'1.  {0.3*5:.2f} V')
print(f'2.  {100*(4/np.pi)**2/2:.1f}%')
print(f'3.  {abs(1/(1 + 1j*5*2*np.pi*1000*1e3*80e-9)):.3f}')
```

```text
1.  1.50 V
2.  81.1%
3.  0.370
```

## Summary

- A periodic signal is a sum of sines at multiples of $f_1$.
- Coefficients come from averages of products.
- In a linear circuit each harmonic goes its own way.

**End of part 3.** Part 4 asks the same circuit about every complex frequency, and finds its poles and zeros.

**Further reading** (not consulted while writing this lesson). Standard Fourier analysis; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2.
