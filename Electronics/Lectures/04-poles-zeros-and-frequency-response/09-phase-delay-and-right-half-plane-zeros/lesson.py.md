# 4.9 Phase, delay and right-half-plane zeros

**Question.** Two systems have exactly the same gain at every frequency. One of them, asked to go up, first goes **down**. How is that possible?

**You need:** [chapter 4.6](../06-bode-plots-one-pole-one-zero/lesson.m.md) and [chapter 4.5](../05-from-poles-to-time-response/lesson.m.md). **You get:** minimum phase, group delay, the all-pass, and the meaning of a zero in the right half plane.

## The circuit

A bridge with a resistor and a capacitor, taken between its two midpoints, is an all-pass.

| Symbol | Meaning |
|---|---|
| $z$ | zero frequency |
| $p$ | pole frequency |
| $\tau_g = -d\varphi/d\omega$ | group delay |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left V_{in}',
    'wire 0,3 6,3',
    'resistor 3,3 3,1.5 @left R',
    'capacitor 3,1.5 3,0 @left C',
    'resistor 6,3 6,1.5 R_1',
    'resistor 6,1.5 6,0 R_1',
    'wire 0,0 6,0',
    'voltage 3.6,1.5 5.4,1.5 v',
], 'The first-order all-pass bridge')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### Mirror zeros

$$H_1(s) = \frac{1 + s/z}{(1+s/p)^2}, \qquad H_2(s) = \frac{1 - s/z}{(1+s/p)^2} \tag{1}$$

On the frequency axis $\lvert 1 - j\omega/z\rvert = \lvert 1 + j\omega/z\rvert$: **same magnitude**. The phases are opposite: $\pm\arctan(\omega/z)$. A zero with positive real part gives less phase than it could, so it is called **non-minimum phase**.

### In time

$H_2 = H_1 - \dfrac{2s/z}{(1+s/p)^2}$: the step response of $H_2$ is that of $H_1$ minus twice the slope of the response of $1/(1+s/p)^2$, divided by $z$. At the start the slope is positive and the output is pulled **down** before it goes up.

### The all-pass

With the output between the midpoints,

$$H(s) = \frac{1}{1 + sRC} - \frac12 = \frac12\,\frac{1 - sRC}{1 + sRC} \tag{2}$$

Gain 1/2 everywhere; phase from 0 to −180°.

### Delay

A sine of frequency $\omega$ is delayed by $-\varphi/\omega$; a narrow group of frequencies by $\tau_g = -d\varphi/d\omega$. For (2), $\tau_g = 2RC/(1 + \omega^2R^2C^2)$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

p, z = 1000, 1000
t = np.linspace(0, 8e-3, 801)
y0 = 1 - np.exp(-p * t) * (1 + p * t)           # step of 1/(1+s/p)^2
slope = p**2 * t * np.exp(-p * t)               # its derivative
y1 = y0 + slope / z                             # H1
y2 = y0 - slope / z                             # H2

BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
plt.plot(1000 * t, y1, color=BLUE, linewidth=2, label='zero on the left')
plt.plot(1000 * t, y2, color=ORANGE, linewidth=2, label='zero on the right')
plt.plot([0, 8], [0, 0], 'k:')
plt.legend(loc='lower right')
plt.xlabel('time (ms)'); plt.ylabel('step response'); plt.title('Same gain at all frequencies, different behaviour')
plt.show()
print(f'lowest value of the right-half-plane one: {np.min(y2):.3f}')
```

![Figure 2](lesson.py_images/cell-005-1.png)

```text
lowest value of the right-half-plane one: -0.213
```

```python
R, C = 1e3, 1e-6
w = np.logspace(1, 5, 301)
H = 0.5 * (1 - 1j * w * R * C) / (1 + 1j * w * R * C)                   # (2)
tg = 2 * R * C / (1 + (w * R * C)**2)

plt.figure(figsize=(6.2, 6))
plt.subplot(2, 1, 1)
plt.semilogx(w, np.angle(H) * 180 / np.pi, color=BLUE, linewidth=2)
plt.ylabel('phase (degrees)'); plt.title('All-pass: gain 1/2 everywhere')
plt.subplot(2, 1, 2)
plt.semilogx(w, 1000 * tg, color=ORANGE, linewidth=2)
plt.ylabel('group delay (ms)'); plt.xlabel('angular frequency (rad/s)')
plt.show()
```

![Figure 3](lesson.py_images/cell-006-1.png)

## Check

**First:** equal magnitudes of $H_1$ and $H_2$. **Second:** the bridge through the circuit solver against (2). **Third:** the group delay formula against the numerical derivative of the phase. **Fourth:** the step of $H_2$ against a simulation by `solve_ivp`.

```python
from circuits import circuit_ac
from scipy.integrate import solve_ivp

s = 1j * w
assert np.max(np.abs(np.abs((1 + s / z) / (1 + s / p)**2) - np.abs((1 - s / z) / (1 + s / p)**2))) < 1e-12, 'magnitudes'
lib = circuit_ac(['V1 a 0 1', 'R1 a b 1k', 'C1 b 0 1u', 'R2 a c 10k', 'R3 c 0 10k'], w / (2 * np.pi))
assert np.max(np.abs(lib.v['b'] - lib.v['c'] - H)) < 1e-12, 'bridge'
phi = np.angle(H)
num = -np.diff(phi) / np.diff(w)
mid = (tg[:-1] + tg[1:]) / 2
assert np.max(np.abs(num - mid)) < 0.01 * np.max(tg), 'delay'
solution = solve_ivp(lambda t, x: [x[1], p**2 * (1 - x[0]) - 2 * p * x[1]], (0, 8e-3), [0, 0], rtol=1e-9, atol=1e-9)
tn, x = solution.t, solution.y
model = 1 - np.exp(-p * tn) * (1 + p * tn) - p**2 * tn * np.exp(-p * tn) / z
assert np.max(np.abs(x[0] - x[1] / z - model)) < 1e-5, 'step'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The two differ only in phase. The one with the zero on the right first goes to −0.21 before it climbs to 1. In a feedback loop such a system is hard to control: correcting an error first makes it worse. The boost converter has exactly this (chapter 15.8).

## Limits

- **Real delays** (transport, computation) are not ratios of polynomials; an all-pass only approximates them.
- **Group delay is not the delay of a sharp edge**, only of narrow groups of frequencies.

## Exercises

1. Phase of (2) at $\omega = 1/RC$?
2. Low-frequency delay of the bridge with 1 kΩ and 1 µF?
3. Is $H = (s+5)/(s+10)$ minimum phase?

### Solutions

```python
print(f'1.  {np.angle(0.5*(1 - 1j)/(1 + 1j))*180/np.pi:.0f} degrees')
print(f'2.  {2*1e3*1e-6*1000:.1f} ms')
print('3.  yes: zero at -5 and pole at -10 are both on the left')
```

```text
1.  -90 degrees
2.  2.0 ms
3.  yes: zero at -5 and pole at -10 are both on the left
```

## Summary

- The magnitude does not determine the phase, unless the system is minimum phase.
- A right-half-plane zero gives an initial response in the wrong direction.
- Group delay is the slope of the phase.

**Next:** [chapter 4.10](../10-poles-of-a-circuit-from-its-matrix/lesson.m.md) gets the poles straight from the circuit matrix.

**Further reading** (not consulted while writing this lesson). Any introduction to control or to signals and systems.
