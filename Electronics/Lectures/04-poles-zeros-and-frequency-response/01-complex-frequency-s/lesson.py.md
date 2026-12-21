# 4.1 Complex frequency s

**Question.** A tuned circuit is struck once and rings. How long does it ring, and how many oscillations do we see?

**You need:** [chapter 3.2](../../03-complex-numbers-and-alternating-current/02-eulers-formula-and-phasors/lesson.m.md) (Euler's formula) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md) (RLC). **You get:** one number, $s$, that describes growth, decay and oscillation together.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $s = \sigma + j\omega$ | complex frequency | 1/s |
| $\sigma$ | rate of growth (negative: decay) | 1/s |
| $\omega$ | angular frequency of the oscillation | rad/s |
| $L, C, R$ | a coil, a capacitor, losses | 1 mH, 1 µF, 2 Ω |

```python
from circuits import schematic

schematic([
    'capacitor 0,3 0,0 @left C',
    'resistor 0,3 3,3 R',
    'inductor 3,3 3,0 L',
    'wire 3,0 0,0',
], 'A charged capacitor left to itself')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### One exponential for everything

With $s = \sigma + j\omega$, Euler's formula gives

$$e^{st} = e^{\sigma t}\,(\cos\omega t + j\sin\omega t) \tag{1}$$

The real part of $A e^{st}$ is an oscillation at $\omega$ inside an envelope $e^{\sigma t}$. $\sigma < 0$ dies away, $\sigma > 0$ grows, $\omega = 0$ does not oscillate. So each point of the plane of $s$ is a kind of behaviour.

### The natural response

Nothing drives the loop. Kirchhoff: $L\,di/dt + R i + \frac1C\int i\,dt = 0$. Try $i = I e^{st}$: a derivative gives a factor $s$, an integral $1/s$:

$$\left(sL + R + \frac{1}{sC}\right) I = 0 \tag{2}$$

For a current other than zero the bracket must vanish:

$$LC\,s^2 + RC\,s + 1 = 0 \tag{3}$$

The roots are the **natural frequencies** of the circuit. With complex roots $\sigma \pm j\omega_d$ the voltage is

$$v(t) = V_0\,e^{\sigma t}\left(\cos\omega_d t - \frac{\sigma}{\omega_d}\sin\omega_d t\right), \qquad \sigma = -\frac{R}{2L} \tag{4}$$

### How long, how many

The envelope falls by $e$ every $1/\lvert\sigma\rvert$ seconds and is below 1% after about $4.6/\lvert\sigma\rvert$. In that time there are $4.6\,f_d/\lvert\sigma\rvert$ oscillations, close to $1.5\,Q$ with $Q = \omega_0 L/R$ (chapter 3.6).

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

L, C, R, V0 = 1e-3, 1e-6, 2, 1
s = np.roots([L * C, R * C, 1])                 # (3)
sigma, wd = s[0].real, abs(s[0].imag)
t1 = np.log(100) / abs(sigma)                   # down to 1 per cent
Q = np.sqrt(L / C) / R
print('s =', s)
print(f'rings for {1000*t1:.2f} ms, {t1*wd/(2*np.pi):.1f} oscillations (1.5 Q = {1.5*Q:.1f})')
```

```text
s = [-1000.+31606.96125856j -1000.-31606.96125856j]
rings for 4.61 ms, 23.2 oscillations (1.5 Q = 23.7)
```

```python
t = np.linspace(0, 6e-3, 2001)
v = V0 * np.exp(sigma * t) * (np.cos(wd * t) - sigma / wd * np.sin(wd * t))     # (4)
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
plt.plot(1000 * t, v, color=BLUE, linewidth=1.5)
plt.plot(1000 * t, V0 * np.exp(sigma * t), color=ORANGE)
plt.plot(1000 * t, -V0 * np.exp(sigma * t), color=ORANGE)
plt.xlabel('time (ms)'); plt.ylabel('capacitor voltage (V)'); plt.title('A decaying oscillation and its envelope')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

### A map of behaviours

```python
plt.figure(figsize=(6.2, 6.2))
u = np.linspace(0, 1, 300)
sigmas, omegas = [-4, 0, 2.5], [0, 25]
for row in range(2):
    for col in range(3):
        plt.subplot(2, 3, row * 3 + col + 1)
        y = np.exp((sigmas[col] + 1j * omegas[row]) * u).real
        plt.plot(u, y, color=BLUE, linewidth=1.5)
        plt.title(f's = {sigmas[col]:g} + j{omegas[row]:g}')
plt.show()
```

![Figure 3](lesson.py_images/cell-008-1.png)

## Check

**First:** (4) against simulator of chapter 2.7, through the library. **Second:** the roots satisfy (3). **Third:** count the zero crossings of the computed curve.

```python
from circuits import circuit_tran

assert np.max(np.abs(L * C * s**2 + R * C * s + 1)) < 1e-9, 'roots'
sim = circuit_tran(['C1 a 0 1u ic=1', 'R1 a b 2', 'L1 b 0 1m'], 5e-7, 6e-3)
va = sim.v['a']
model = V0 * np.exp(sigma * sim.t) * (np.cos(wd * sim.t) - sigma / wd * np.sin(wd * sim.t))
assert np.max(np.abs(va - model)) < 1e-3, 'simulation'
w = v[t <= t1]
crossings = np.sum(w[:-1] * w[1:] < 0)
assert abs(crossings / 2 - t1 * wd / (2 * np.pi)) <= 1, 'oscillations'
print('all checks passed')
```

```text
all checks passed
```

### Answer

4.6 ms, about 23 oscillations: $1.5\,Q$ with $Q = 16$.

## Limits

- **Real coils lose more at high frequency**, so $R$ is not constant.
- **A growing response** ($\sigma > 0$) needs a source of energy inside the circuit (chapter 9.4).
- Only linear circuits have exponential natural responses.

## Exercises

1. Where is $s$ for a constant voltage? For a pure 50 Hz sine?
2. A signal halves every 2 ms. What is $\sigma$?
3. Which $R$ makes our circuit stop oscillating?

### Solutions

```python
print(f'1.  s = 0;  s = +j{2*np.pi*50:.1f} and -j{2*np.pi*50:.1f}')
print(f'2.  {-np.log(2)/2e-3:.1f} per second')
print(f'3.  {2*np.sqrt(L/C):.1f} ohm')
```

```text
1.  s = 0;  s = +j314.2 and -j314.2
2.  -346.6 per second
3.  63.2 ohm
```

## Summary

- $e^{st}$ with $s = \sigma + j\omega$ covers decay, growth and oscillation.
- Natural frequencies are the roots of the circuit's polynomial.
- $\sigma$ says how fast it dies, $\omega$ how fast it swings.

**Next:** [chapter 4.2](../02-the-laplace-transform/lesson.m.md) uses $e^{st}$ to turn differential equations into algebra.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on transients; any introduction to signals and systems.
