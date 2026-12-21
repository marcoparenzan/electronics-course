# 4.8 Second-order systems

**Question.** An RLC filter overshoots by 30% on a step. How high is its resonance peak, and where are its poles?

**You need:** [chapter 4.7](../07-bode-plots-putting-the-pieces-together/lesson.m.md) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md). **You get:** one number, $\zeta$, seen three ways: poles, step response, frequency response.

## The circuit

| Symbol | Meaning |
|---|---|
| $\omega_0$ | natural frequency |
| $\zeta$ | damping ratio, $1/(2Q)$ |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left V_{in}',
    'resistor 0,3 2,3 R',
    'inductor 2,3 4,3 L',
    'capacitor 4,3 4,0 C',
    'wire 4,0 0,0',
    'voltage 5.5,2.6 5.5,0.4 v_{out}',
], 'The standard second-order low-pass')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

$$H(s) = \frac{\omega_0^2}{s^2 + 2\zeta\omega_0 s + \omega_0^2} \tag{1}$$

### Poles

$$p = \omega_0\left(-\zeta \pm j\sqrt{1 - \zeta^2}\right) \tag{2}$$

They lie on a circle of radius $\omega_0$; $\cos\theta = \zeta$, with $\theta$ the angle from the negative real axis.

### Step

$$M_p = e^{-\pi\zeta/\sqrt{1-\zeta^2}} \tag{3}$$

(the overshoot, chapter 2.5), reached at $t_p = \pi/(\omega_0\sqrt{1-\zeta^2})$.

### Frequency

With $u = \omega/\omega_0$, $\lvert H\rvert^2 = 1/[(1-u^2)^2 + 4\zeta^2u^2]$. The bottom is smallest at $u^2 = 1 - 2\zeta^2$, which exists for $\zeta < 0.707$:

$$\lvert H\rvert_{peak} = \frac{1}{2\zeta\sqrt{1-\zeta^2}}, \qquad \omega_{peak} = \omega_0\sqrt{1 - 2\zeta^2} \tag{4}$$

At $\omega_0$ itself $\lvert H\rvert = 1/(2\zeta) = Q$. For $\zeta \ge 0.707$ there is no peak: $0.707$ is the **flattest** response.

## Compute

Invert (3) from $M_p = 0.3$.

```python
import numpy as np
import matplotlib.pyplot as plt

Mp = 0.3
zeta = -np.log(Mp) / np.sqrt(np.pi**2 + np.log(Mp)**2)
peak = 1 / (2 * zeta * np.sqrt(1 - zeta**2))
peak_dB = 20 * np.log10(peak)
w0 = 1
p = np.roots([1, 2 * zeta * w0, w0**2])
print(f'zeta = {zeta:.5g}, peak = {peak:.5g} = {peak_dB:.5g} dB')
print('poles =', p)
```

```text
zeta = 0.35786, peak = 1.4963 = 3.5003 dB
poles = [-0.35785713+0.93377635j -0.35785713-0.93377635j]
```

```python
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
zs = [0.1, 0.358, 0.707, 1.5]
colors = [ORANGE, BLUE, (0, 0, 0), (0.55, 0.55, 0.55)]
labels = ['z = 0.1', '0.36 (ours)', '0.71', '1.5']
t = np.linspace(0, 25, 1001)
u = np.logspace(-1, 1, 401)
plt.figure(figsize=(6.2, 7))
plt.subplot(2, 1, 1)
for z, color, label in zip(zs, colors, labels):
    if z < 1:
        wd = np.sqrt(1 - z**2)
        y = 1 - np.exp(-z * t) * (np.cos(wd * t) + z / wd * np.sin(wd * t))
    else:
        r1, r2 = np.roots([1, 2 * z, 1])
        y = 1 + (r2 * np.exp(r1 * t) - r1 * np.exp(r2 * t)) / (r1 - r2)
    plt.plot(t, y.real, color=color, linewidth=2, label=label)
plt.legend(loc='lower right'); plt.title('Step response, time in units of 1/w0')
plt.subplot(2, 1, 2)
for z, color in zip(zs, colors):
    plt.semilogx(u, 20 * np.log10(1 / np.abs(1 - u**2 + 2j * z * u)), color=color, linewidth=2)
plt.xlabel('frequency / w0'); plt.ylabel('gain (dB)'); plt.title('Frequency')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

## Check

**Three measurements of one $\zeta$:** the overshoot from a simulation, the peak from a sweep, the pole angle. They must give the same number.

```python
from circuits import circuit_tran, circuit_ac

R = 2 * zeta                                    # with L = 1 and C = 1, w0 = 1
sim = circuit_tran(['V1 a 0 step(0,1,0)', f'R1 a b {R:.12g}', 'L1 b c 1', 'C1 c 0 1'], 1e-3, 30)
over = np.max(sim.v['c']) - 1
ac = circuit_ac(['V1 a 0 1', f'R1 a b {R:.12g}', 'L1 b c 1', 'C1 c 0 1'], np.linspace(0.05, 0.3, 5001))
found = np.max(np.abs(ac.v['c']))
print(f'over = {over:.5g}, found = {found:.5g}')
assert abs(over - Mp) < 1e-4, 'overshoot'
assert abs(found - peak) < 1e-5, 'peak'
assert abs(-p[0].real / abs(p[0]) - zeta) < 1e-12, 'pole angle'
print('all checks passed')
```

```text
over = 0.3, found = 1.4963
all checks passed
```

### Answer

$\zeta = 0.358$, peak 1.50 (3.5 dB) and poles at $-0.358\,\omega_0 \pm 0.934\,j\,\omega_0$.

## Limits

- **Formulas (3) and (4) are for this standard form**, with no zeros. A zero changes the overshoot.
- **Higher-order systems** behave like this only when one pair dominates (chapter 4.5).
- **Saturation** clips real overshoots.

## Exercises

1. Overshoot for $\zeta = 0.5$?
2. Which $\zeta$ gives a peak of 2 (6 dB)?
3. Time of the first peak with $\omega_0 = 1000$ rad/s and $\zeta = 0.5$?

### Solutions

```python
from scipy.optimize import brentq

print(f'1.  {100*np.exp(-np.pi*0.5/np.sqrt(0.75)):.1f}%')
z2 = brentq(lambda z: 1 / (2 * z * np.sqrt(1 - z**2)) - 2, 0.05, 0.6)
print(f'2.  {z2:.3f}')
print(f'3.  {1000*np.pi/(1000*np.sqrt(0.75)):.2f} ms')
```

```text
1.  16.3%
2.  0.259
3.  3.63 ms
```

## Summary

- Poles on a circle of radius $\omega_0$ at $\cos\theta = \zeta$.
- Less damping: more overshoot, higher peak.
- $\zeta = 0.707$ is the flattest response.

**Next:** [chapter 4.9](../09-phase-delay-and-right-half-plane-zeros/lesson.m.md) looks at what magnitude does not show.

**Further reading** (not consulted while writing this lesson). Any introduction to control.
