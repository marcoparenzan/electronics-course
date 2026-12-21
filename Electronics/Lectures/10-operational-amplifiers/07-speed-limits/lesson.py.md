# 10.7 Speed limits

**Question.** An op-amp with 1 MHz of bandwidth distorts a 50 kHz sine of 10 V. Why?

**You need:** [chapter 9.3](../../09-feedback-and-stability/03-feedback-bandwidth-and-distortion/lesson.m.md) and [chapter 10.4](../04-inside-the-op-amp/lesson.m.md). **You get:** gain-bandwidth product against slew rate, small signals against large.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $GBW$ | | 1 MHz |
| $SR$ | slew rate | 0.5 V/µs |
| $G$ | closed-loop gain | 2 |

## Equations

**Small signals**: a first-order system of bandwidth $GBW/G$:

$$\tau\,\dot v_o + v_o = G v_{in}, \qquad \tau = \frac{G}{2\pi\,GBW} \tag{1}$$

**Large signals**: the output cannot move faster than the slew rate,

$$\dot v_o = \mathrm{clip}\!\left(\frac{G v_{in} - v_o}{\tau},\; -SR,\; SR\right) \tag{2}$$

A sine of amplitude $V_p$ has a largest slope $2\pi f V_p$, so it passes undistorted only up to the **full-power bandwidth**

$$f_{FP} = \frac{SR}{2\pi V_p} \tag{3}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.integrate import solve_ivp

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
GBW, SR, G = 1e6, 0.5e6, 2
tau = G/(2*np.pi*GBW)

def rhs(t, v, u):
    return [max(-SR, min(SR, (G*u(t) - v[0])/tau))]

first = solve_ivp(lambda t, v: rhs(t, v, lambda t: 0.05), (0, 3e-6), [0], rtol=1e-7, max_step=1e-7)
second = solve_ivp(lambda t, v: rhs(t, v, lambda t: 5), (0, 30e-6), [0], rtol=1e-7, max_step=1e-7)
t1, s = first.t, first.y[0]
t2, l = second.t, second.y[0]
plt.figure(figsize=(6.2, 5.6))
plt.subplot(2, 1, 1); plt.plot(1e6*t1, 1e3*s, color=BLUE, linewidth=2); plt.ylabel('mV'); plt.title('Small step: exponential. Large step: a ramp')
plt.subplot(2, 1, 2); plt.plot(1e6*t2, l, color=ORANGE, linewidth=2); plt.ylabel('V'); plt.xlabel('time (us)')
plt.show()
```

![Figure 1](lesson.py_images/cell-005-1.png)

```python
Vp = 10
fFP = SR/(2*np.pi*Vp)
print(f'full-power bandwidth for 10 V: {fFP/1e3:.1f} kHz;  small-signal bandwidth: {GBW/G/1e3:.0f} kHz')
fr = [5e3, 50e3]
amp = []
plt.figure(figsize=(6.2, 5.6))
for k, f0 in enumerate(fr):
    sol = solve_ivp(lambda t, v: rhs(t, v, lambda t: 5*np.sin(2*np.pi*f0*t)), (0, 4/f0), [0], rtol=1e-7, max_step=0.002/f0)
    t, v = sol.t, sol.y[0]
    plt.subplot(2, 1, k + 1); plt.plot(1e6*t, v, color=BLUE, linewidth=2)
    plt.plot(1e6*t, 10*np.sin(2*np.pi*f0*t), ':', color=GRAY); plt.ylabel(f'{f0/1e3:g} kHz (V)')
    amp.append((np.max(v[t > 3/f0]) - np.min(v[t > 3/f0]))/2)
plt.xlabel('time (us)')
plt.show()
print(f'amp = [{amp[0]:.4f} {amp[1]:.4f}]')
```

![Figure 2](lesson.py_images/cell-006-1.png)

```text
full-power bandwidth for 10 V: 8.0 kHz;  small-signal bandwidth: 500 kHz
amp = [9.9995 2.5206]
```

## Check

The small step follows the exponential of (1); the large one the slope $SR$; the 50 kHz output is a triangle of amplitude $SR/4f$.

```python
assert np.max(np.abs(s - 0.1*(1 - np.exp(-t1/tau)))) < 1e-4, '(1)'
k = np.flatnonzero(l > 2)[0]
m = np.flatnonzero(l > 6)[0]
assert abs((l[m] - l[k])/(t2[m] - t2[k])/SR - 1) < 0.01, 'slew'
assert abs(amp[1]/(SR/(4*50e3)) - 1) < 0.03, 'triangle'
assert amp[0] > 9.9, '5 kHz passes'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Because 50 kHz at 10 V needs 3 V/µs and the amplifier has 0.5: bandwidth is a small-signal figure.

## Limits

- **The clip model is simple**: real slewing may differ for rising and falling edges.
- **Settling time** to 0.01% depends on the whole response.

## Exercises

1. SR needed for 10 V at 20 kHz?
2. Rise time of a small step, 10% to 90%?
3. Below what step height is the response purely exponential?

### Solutions

```python
print(f'1.  {2*np.pi*20e3*10/1e6:.2f} V/us')
print(f'2.  {1e6*2.2*tau:.2f} us')
print(f'3.  about SR tau = {SR*tau:.2f} V at the output')
```

```text
1.  1.26 V/us
2.  0.70 us
3.  about SR tau = 0.16 V at the output
```

## Summary

- Small signals: $GBW/G$. Large: $SR/2\pi V_p$.

**Next:** [chapter 10.8](../08-comparators-and-the-schmitt-trigger/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
