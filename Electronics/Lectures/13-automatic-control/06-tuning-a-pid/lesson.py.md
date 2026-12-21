# 13.6 Tuning a PID

**Question.** How do we find the gains, and what happens when the actuator saturates?

**You need:** [chapter 13.5](../05-the-pid-controller/lesson.m.md). **You get:** Ziegler-Nichols, its limits, windup and anti-windup.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s+1)^3$ |
| $K_u, T_u$ | ultimate gain and period | computed |
| $u_{max}$ | actuator limit | ±1.5 |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left r',
    'box 0,2 2,2 r-y',
    'box 2,2 4,2 PID+sat',
    'box 4,2 6,2 G(s)',
    'wire 6,2 8,2',
    'terminal 8,2 @right y',
    'wire 7,2 7,0.5',
    'wire 7,0.5 1,0.5',
    'wire 1,0.5 1,1.62',
], 'PID with a limited actuator')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

**Ziegler-Nichols, closed-loop method.** Raise a pure proportional gain until the loop oscillates steadily: that gain is $K_u$, the period $T_u$. Then

$$K_p = 0.6K_u, \quad T_i = T_u/2, \quad T_d = T_u/8, \qquad K_i = K_p/T_i,\ K_d = K_pT_d \tag{1}$$

For $1/(s+1)^3$ the denominator $(s+1)^3 + K$ has roots on the axis when $K_u = 8$, $\omega_u = \sqrt3$.

**Windup.** While $u$ is clipped the integral keeps growing and must later be paid back with a large overshoot. **Clamping**: stop integrating when the output is saturated and the error would push further.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Ku, Tu = 8, 2*np.pi/np.sqrt(3)
print(f'Tu = {Tu:.4f}')
poles_at_Ku = np.roots([1, 3, 3, 1 + Ku])
print('poles_at_Ku = [' + ' '.join(f'{p.real:.4f}{p.imag:+.4f}j' for p in poles_at_Ku) + ']')
Kp = 0.6*Ku
Ki = Kp/(Tu/2)
Kd = Kp*Tu/8
print(f'Kp = {Kp:.2f}  Ki = {Ki:.2f}  Kd = {Kd:.2f}')
```

```text
Tu = 3.6276
poles_at_Ku = [-3.0000+0.0000j 0.0000+1.7321j 0.0000-1.7321j]
Kp = 4.80  Ki = 2.65  Kd = 2.18
```

```python
# three lags in series; derivative on the measurement
def simulate(Kp, Ki, Kd, umax, clamp, r):
    dt = 0.002
    t = np.arange(15001)*dt
    x1, x2, x3 = 0.0, 0.0, 0.0
    I, N, f = 0.0, 20, 0.0
    y, u = np.zeros(len(t)), np.zeros(len(t))
    for k in range(len(t)):
        y[k] = x3
        D = N*(Kd*x3 - f)
        f = f + dt*D
        e = r - x3
        v = Kp*e + I - D
        uk = max(-umax, min(umax, v))
        u[k] = uk
        if not (clamp and uk != v and e*v > 0):
            I = I + Ki*e*dt
        x1, x2, x3 = x1 + dt*(uk - x1), x2 + dt*(x1 - x2), x3 + dt*(x2 - x3)
    return t, y, u

t, y1, _ = simulate(Kp, Ki, Kd, 1e9, False, 1)
t, y2, u2 = simulate(Kp, Ki, Kd, 1.5, False, 1)
t, y3, u3 = simulate(Kp, Ki, Kd, 1.5, True, 1)
```

```python
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(t, y1, color=GRAY, label='no limit'); plt.plot(t, y2, color=ORANGE, linewidth=2, label='windup'); plt.plot(t, y3, color=BLUE, linewidth=2, label='clamping')
plt.ylabel('output'); plt.title('Windup and anti-windup'); plt.legend()
plt.subplot(2, 1, 2); plt.plot(t, u2, color=ORANGE, linewidth=2); plt.plot(t, u3, color=BLUE, linewidth=2); plt.ylabel('actuator'); plt.xlabel('time (s)')
plt.show()
overshoot = [100*(np.max(y) - 1) for y in (y1, y2, y3)]
print('overshoot = [' + ' '.join(f'{x:.4f}' for x in overshoot) + ']')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
overshoot = [52.4351 43.7519 1.6567]
```

## Check

At $K_u$ two poles are at $\pm j\sqrt3$; Ziegler-Nichols gives a large overshoot; clamping reduces the one caused by saturation.

```python
assert np.min(np.abs(poles_at_Ku - 1j*np.sqrt(3))) < 1e-9, 'Ku'
assert overshoot[0] > 25, 'ZN is aggressive'
assert overshoot[2] < overshoot[1] - 5, 'anti-windup'
assert abs(y3[-1] - 1) < 0.01, 'no error'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Ziegler-Nichols gives a starting point, not a final tuning: expect a large overshoot and reduce. With a limited actuator add anti-windup, always.

## Limits

- **Making a real plant oscillate** may be unacceptable; relay methods or a model are alternatives.
- The simulation uses Euler steps small compared with the plant.

## Exercises

1. ZN proportional-only gain?
2. Integral time here?
3. Why derivative on the measurement?

### Solutions

```python
print(f'1.  {0.5*Ku:.1f}')
print(f'2.  {Tu/2:.2f} s')
print('3.  a step of the reference would otherwise give an impulse at the actuator')
```

```text
1.  4.0
2.  1.81 s
3.  a step of the reference would otherwise give an impulse at the actuator
```

## Summary

- $K_u$, $T_u$, table (1), then refine.
- Saturation and integrators do not mix without care.

**Next:** [chapter 13.7](../07-lead-and-lag-design/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
