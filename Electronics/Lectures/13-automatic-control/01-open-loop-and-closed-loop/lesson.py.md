# 13.1 Open loop and closed loop

**Question.** Why measure the result, if we can compute the input that produces it?

**You need:** [chapter 9.1](../../09-feedback-and-stability/01-negative-feedback/lesson.m.md). **You get:** a heater driven blind and driven by its error, under a disturbance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_{th}$ | heat capacity | 2000 J/K |
| $R_{th}$ | thermal resistance to the outside | 0.05 K/W |
| $T_a$ | outside temperature | 10 °C, then 0 °C |
| $T_r$ | wanted temperature | 20 °C |
| $K_p$ | controller gain | 400 W/K |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left r',
    'box 0,2 2,2 r-y',
    'box 2,2 4,2 Kp',
    'box 4,2 6,2 heater',
    'wire 6,2 8,2',
    'terminal 8,2 @right y',
    'wire 7,2 7,0.5',
    'wire 7,0.5 1,0.5',
    'wire 1,0.5 1,1.62',
], 'A feedback loop: act on the error')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The room is a first-order system:

$$C_{th}\dot T = P - \frac{T - T_a}{R_{th}} \tag{1}$$

**Open loop**: compute the power that gives $T_r$ in the nominal conditions, $P = (T_r - T_a)/R_{th}$. Any change of $T_a$ or $R_{th}$ goes entirely into $T$.

**Closed loop**: $P = K_p(T_r - T)$, plus the same nominal power. At steady state a change $\Delta T_a$ of the outside temperature gives only

$$\Delta T = \frac{\Delta T_a}{1 + K_pR_{th}} \tag{2}$$

and the time constant shrinks from $R_{th}C_{th}$ to $R_{th}C_{th}/(1+K_pR_{th})$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.integrate import solve_ivp

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
C, Rth, Tr, Kp = 2000, 0.05, 20, 400

def Ta(t):
    return 10 - 10*(t > 1000)

P0 = (Tr - 10)/Rth
print(f'P0 = {P0:g}')

def open_(t, T):
    return [(P0 - (T[0] - Ta(t))/Rth)/C]

def closed(t, T):
    return [(P0 + Kp*(Tr - T[0]) - (T[0] - Ta(t))/Rth)/C]

first = solve_ivp(open_, (0, 2000), [20], rtol=1e-8, max_step=2)
second = solve_ivp(closed, (0, 2000), [20], rtol=1e-8, max_step=2)
t1, T1 = first.t, first.y[0]
t2, T2 = second.t, second.y[0]
```

```text
P0 = 200
```

```python
plt.figure()
plt.plot(t1, T1, color=ORANGE, linewidth=2, label='open loop')
plt.plot(t2, T2, color=BLUE, linewidth=2, label='closed loop')
plt.legend(); plt.xlabel('time (s)'); plt.ylabel('temperature (C)'); plt.title('At 1000 s it gets colder outside')
plt.show()
drop = [20 - T1[-1], 20 - T2[-1]]
print(f'drop = [{drop[0]:.4f} {drop[1]:.4f}]')
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
drop = [9.9995 0.4762]
```

## Check

The drop of the closed loop is (2) times that of the open loop.

```python
assert abs(drop[0] - 10) < 0.01, 'open'
assert abs(drop[1] - 10/(1 + Kp*Rth)) < 0.01, '(2)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Because what we computed assumes conditions that change. Feedback divides the effect of the change by $1 + K_pR_{th}$.

## Limits

- **The error is not zero**: proportional control leaves a fraction (chapters 13.3 and 13.5).
- The heater cannot cool: real power is limited between 0 and a maximum.

## Exercises

1. $K_p$ for a drop below 0.1 K?
2. Time constant of the closed loop with our gain?
3. What feedback cannot correct?

### Solutions

```python
print(f'1.  {(10/0.1 - 1)/Rth:.0f} W/K')
print(f'2.  {Rth*C/(1 + Kp*Rth):.1f} s instead of {Rth*C:.0f} s')
print('3.  errors of the sensor: the loop follows what it measures')
```

```text
1.  1980 W/K
2.  4.8 s instead of 100 s
3.  errors of the sensor: the loop follows what it measures
```

## Summary

- Open loop trusts the model; closed loop trusts the measurement.
- Disturbances are divided by $1 + $ loop gain.

**Next:** [chapter 13.2](../02-modelling-a-dc-motor/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
