# 16.7 Synchronising with the grid

**Question.** How does an inverter know the angle of the grid?

**You need:** [chapter 15.15](../../15-power-electronics/15-clarke-park-and-space-vectors/lesson.m.md) and [chapter 13.5](../../13-automatic-control/05-the-pid-controller/lesson.m.md). **You get:** the phase-locked loop, designed as a control loop.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | phase amplitude | 325 V |
| $f$ | grid frequency | 50 Hz |
| $f_n, \zeta$ | wanted loop | 20 Hz, 0.707 |

```python
from circuits import schematic

schematic([
    'terminal 0,0 v_{abc}',
    'wire 0,0 1,0',
    'box 1,0 2.6,0 Park',
    'wire 2.6,0 3.6,0',
    'box 3.6,0 5,0 PI',
    'wire 5,0 6,0',
    'box 6,0 7.6,0 1/s',
    'wire 7.6,0 8.6,0',
    'terminal 8.6,0 θ',
    'wire 8,0 8,-1.4',
    'wire 8,-1.4 1.8,-1.4',
    'wire 1.8,-1.4 1.8,-0.2',
], 'Phase-locked loop in the rotating frame')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Apply Park (chapter 15.15) with the **estimated** angle $\hat\theta$ to the grid voltage. The second component is

$$v_q = V\sin(\theta - \hat\theta) \approx V(\theta - \hat\theta) \tag{1}$$

a measure of the angle error. A PI controller turns it into a frequency and an integrator into the angle:

$$\hat\omega = \omega_0 + k_pv_q + k_i\int v_q\,dt, \qquad \dot{\hat\theta} = \hat\omega$$

The linear loop is second order:

$$\frac{\hat\Theta}{\Theta} = \frac{k_pVs + k_iV}{s^2 + k_pVs + k_iV} \;\Rightarrow\; k_i = \frac{\omega_n^2}{V}, \quad k_p = \frac{2\zeta\omega_n}{V} \tag{2}$$

## Compute

```python
import cmath
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
V, wn, zeta = 325, 2*np.pi*20, 1/np.sqrt(2)
kp = 2*zeta*wn/V
ki = wn**2/V
dt, N = 5e-5, 12000
t = np.arange(N)*dt
print(f'kp = {kp:.4f}')
print(f'ki = {ki:.4f}')
```

```text
kp = 0.5468
ki = 48.5888
```

```python
# 30 degree phase jump at 0.1 s, frequency step to 50.5 Hz at 0.3 s
f = 50*np.ones(N)
f[t >= 0.3] = 50.5
theta = np.cumsum(2*np.pi*f*dt) + (t >= 0.1)*np.pi/6
th, z = 0, 0
err, fe = np.zeros(N), np.zeros(N)
for k in range(N):
    s = V*cmath.exp(1j*float(theta[k]))             # space vector of the grid
    vq = (s*cmath.exp(-1j*th)).imag
    z = z + ki*vq*dt
    w = 2*np.pi*50 + kp*vq + z
    err[k] = cmath.phase(cmath.exp(1j*(float(theta[k]) - th)))
    fe[k] = w/(2*np.pi)
    th = th + w*dt
```

```python
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(t, err*180/np.pi, color=ORANGE, linewidth=2); plt.ylabel('angle error (deg)'); plt.title('Phase jump, then frequency step')
plt.subplot(2, 1, 2); plt.plot(t, f, '--', color=GRAY, label='grid'); plt.plot(t, fe, color=BLUE, linewidth=2, label='estimate'); plt.ylabel('Hz'); plt.xlabel('time (s)'); plt.legend()
plt.show()
errorBeforeJump = abs(err[1998])
settle = t[np.flatnonzero((np.abs(err) > np.pi/180) & (t < 0.3))[-1]] - 0.1
print(f'errorBeforeJump = {errorBeforeJump:.4g}')
print(f'settle = {settle:.4f}')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
errorBeforeJump = 2.906e-06
settle = 0.0367
```

### The poles

```python
poles = np.roots([1, kp*V, ki*V])
print('poles =', poles)
checkWn = abs(poles[0])/(2*np.pi)
print(f'checkWn = {checkWn:.4f}')
```

```text
poles = [-88.85765876+88.85765876j -88.85765876-88.85765876j]
checkWn = 20.0000
```

## Check

The error returns to zero after both disturbances (the loop has two integrators) and the frequency estimate follows.

```python
assert abs(err[5998]) < 1e-3 and abs(err[-1]) < 1e-3, 'locks'
assert abs(fe[-1] - 50.5) < 1e-3, 'frequency'
assert np.max(np.abs(np.abs(poles) - wn)) < 1e-6 and np.all(np.real(poles) < 0), '(2)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

With a feedback loop that rotates its own reference until the quadrature voltage is zero.

## Limits

- **Unbalance and harmonics** of the grid appear in $v_q$; a lower bandwidth or a filter is then needed.
- The estimated frequency jumps during a phase jump: protection functions must allow for it.

## Exercises

1. Why a PI and not just a gain?
2. Effect of halving $f_n$?
3. What is $v_d$ when locked?

### Solutions

```python
print('1.  a gain alone leaves a constant angle error for a frequency offset')
print('2.  twice as slow, half the noise bandwidth')
print(f'3.  the amplitude, {V} V')
```

```text
1.  a gain alone leaves a constant angle error for a frequency offset
2.  twice as slow, half the noise bandwidth
3.  the amplitude, 325 V
```

## Summary

- PLL: a second-order loop whose error is $v_q$.

**Next:** [chapter 16.8](../08-the-grid-connected-inverter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
