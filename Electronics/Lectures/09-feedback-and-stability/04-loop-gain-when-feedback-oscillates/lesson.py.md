# 9.4 Loop gain: when feedback oscillates

**Question.** The more loop gain, the better. Why not take as much as possible?

**You need:** [chapter 4.4](../../04-poles-zeros-and-frequency-response/04-poles-and-zeros/lesson.m.md) and [chapter 9.3](../03-feedback-bandwidth-and-distortion/lesson.m.md). **You get:** closed-loop poles moving with the gain, and the limit of stability.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(s)$ | loop gain | $K/(1+s\tau)^3$ |
| $\tau$ | each stage | 1 (time unit) |

## Equations

The closed loop $H = A/(1+L)$ has its poles where $1 + L(s) = 0$. For three equal stages:

$$(1 + s\tau)^3 + K = 0 \tag{1}$$

whose roots are $s\tau = -1 + \sqrt[3]{K}\,e^{\pm j\pi/3}$ and $-1 - \sqrt[3]{K}$. The complex pair reaches the imaginary axis when

$$\sqrt[3]{K}\cos 60^\circ = 1 \;\Rightarrow\; K = 8, \qquad \omega_{osc} = \frac{\sqrt3}{\tau} \tag{2}$$

At that gain the phase of $L$ is $-180°$ and its magnitude 1: the fed-back signal arrives in step and as large as it left.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.integrate import solve_ivp

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
K = np.linspace(0, 20, 201)
P = np.array([np.roots([1, 3, 3, 1 + k]) for k in K]).ravel()
plt.figure()
plt.plot(np.real(P), np.imag(P), '.', color=BLUE)
plt.plot([0, 0], [-2.6, 2.6], 'k'); plt.plot(-1, 0, 'x', color=ORANGE, markersize=12)
plt.xlim(-4, 1); plt.xlabel('real part'); plt.ylabel('imaginary part'); plt.title('Closed-loop poles as K goes from 0 to 20')
plt.show()
```

![Figure 1](lesson.py_images/cell-005-1.png)

### In time

The step response for three values of $K$: three first-order stages with feedback, by `solve_ivp`.

```python
plt.figure(figsize=(6.2, 7))
Ks = [2, 6, 10]
last, tt = [], []
for k, K3 in enumerate(Ks):
    sol = solve_ivp(lambda t, x: [K3*(1 - x[2]) - x[0], x[0] - x[1], x[1] - x[2]], (0, 30), [0, 0, 0], rtol=1e-8)
    plt.subplot(3, 1, k + 1); plt.plot(sol.t, sol.y[2], color=BLUE, linewidth=2); plt.ylabel(f'K = {K3:d}')
    if k == 0:
        plt.title('Step response')
    last.append(sol.y[2])
    tt.append(sol.t)
plt.xlabel('time / tau')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

## Check

The roots against (2); growth or decay as predicted; the period of the oscillation at the limit.

```python
assert abs(np.max(np.real(np.roots([1, 3, 3, 9])))) < 1e-6, '(2)'
assert abs(np.max(np.abs(np.imag(np.roots([1, 3, 3, 9])))) - np.sqrt(3)) < 1e-6, 'frequency'

def amp(k, a, b):
    return np.max(np.abs(last[k][(tt[k] > a) & (tt[k] < b)] - Ks[k]/(1 + Ks[k])))

assert amp(0, 20, 30) < amp(0, 0, 10) and amp(2, 20, 30) > amp(2, 0, 10), 'decay and growth'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Because the poles of the closed loop move with the gain: with three lags, above a loop gain of 8 the circuit oscillates and grows.

## Limits

- **Real oscillations stop growing** when the amplifier saturates.
- **Delays** add phase without limit and lower the safe gain further.

## Exercises

1. Can two poles become unstable?
2. Maximum $K$ for four equal poles?
3. Steady-state error of the step with $K = 6$?

### Solutions

```python
print('1.  no: their phase only approaches 180 degrees')
print(f'2.  {1/np.cos(np.pi/4)**4:.0f}')
print(f'3.  1/7 = {1/7:.3f} of the final value')
```

```text
1.  no: their phase only approaches 180 degrees
2.  4
3.  1/7 = 0.143 of the final value
```

## Summary

- Closed-loop poles: $1 + L(s) = 0$.
- Phase $-180°$ with $\lvert L\rvert \ge 1$: instability.

**Next:** [chapter 9.5](../05-the-nyquist-criterion/lesson.m.md): deciding it from a drawing.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
