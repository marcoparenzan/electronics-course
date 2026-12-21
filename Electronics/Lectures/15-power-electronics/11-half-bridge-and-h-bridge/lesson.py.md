# 15.11 Half bridge and H bridge

**Question.** How do four switches drive a motor forwards and backwards, and what is dead time for?

**You need:** [chapter 13.2](../../13-automatic-control/02-modelling-a-dc-motor/lesson.m.md) and [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** bipolar PWM on a DC motor, and the voltage error caused by dead time.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply | 24 V |
| motor | $R, L, K, J, b$ | 1 Ω, 2 mH, 0.05, 2·10⁻⁴, 10⁻⁴ |
| $f$ | PWM frequency | 20 kHz |
| $t_d$ | dead time | 1 µs |

```python
from circuits import schematic

schematic([
    'wire 1,6 7,6',
    'text 0.5,6 +V',
    'nmos 2,4.5',
    'nmos 6,4.5 @mirror',
    'nmos 2,1.5',
    'nmos 6,1.5 @mirror',
    'wire 2,5.5 2,6',
    'wire 6,5.5 6,6',
    'wire 2,3.5 2,2.5',
    'wire 6,3.5 6,2.5',
    'box 2,3 6,3 motor',
    'wire 2,0.5 2,0',
    'wire 6,0.5 6,0',
    'wire 2,0 6,0',
    'ground 4,0',
], 'H bridge')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Each leg is a **half bridge**: its output is $+V$ or 0, never floating on purpose. With diagonal pairs driven alternately (**bipolar PWM**) the motor sees $\pm V$, with average

$$\bar v = (2D - 1)V \tag{1}$$

Both switches of a leg closed would short the supply, so there is a **dead time** $t_d$ with both off. The current then flows in the diodes, which fixes the voltage according to its sign. The average error is

$$\Delta v = -\,\frac{2t_d}{T}\,V\,\mathrm{sign}(i) \tag{2}$$

A distortion that matters near the zero crossings of a sinusoidal current.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.integrate import solve_ivp

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
V, R, L, K, J, b, T, td = 24, 1, 2e-3, 0.05, 2e-4, 1e-4, 50e-6, 1e-6

# averaged over the PWM period, with and without dead time
def run(Dfun, dead):
    def f(t, x):
        applied = (2*Dfun(t) - 1)*V - dead*2*td/T*V*np.tanh(x[0]/0.05)
        return [(applied - R*x[0] - K*x[1])/L, (K*x[0] - b*x[1])/J]

    sol = solve_ivp(f, (0, 1.2), [0, 0], rtol=1e-6, max_step=2e-3)
    return sol.t, sol.y

def D(t):
    return 0.75 - 0.5*(t > 0.6)

t, x = run(D, 0)
t2, x2 = run(D, 1)
```

```python
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(t, x[1], color=BLUE, linewidth=2, label='no dead time'); plt.plot(t2, x2[1], color=ORANGE, linewidth=2, label='with dead time'); plt.ylabel('speed (rad/s)'); plt.title('Forward, then reverse at 0.6 s'); plt.legend()
plt.subplot(2, 1, 2); plt.plot(t, x[0], color=GRAY, linewidth=2); plt.ylabel('current (A)'); plt.xlabel('time (s)')
plt.show()
speeds = [x[1][t > 0.55][0], x[1][-1]]
print(f'speeds = [{speeds[0]:.4f} {speeds[1]:.4f}]')
predicted = 0.5*V*K/(R*b + K**2)
print(f'predicted = {predicted:.4f}')
errorVolts = 2*td/T*V
print(f'errorVolts = {errorVolts:.4f}')
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
speeds = [230.6159 -230.6110]
predicted = 230.7692
errorVolts = 0.9600
```

### Current ripple at 20 kHz

```python
def ripple(d):
    return 2*V*d*(1 - d)*T/L

d = np.linspace(0, 1, 101)
plt.figure()
plt.plot(d, ripple(d), color=BLUE, linewidth=2); plt.xlabel('duty cycle'); plt.ylabel('peak-to-peak current (A)'); plt.title('Ripple is largest at zero average voltage')
plt.show()
worst = np.max(ripple(d))
print(f'worst = {worst:.4f}')
```

![Figure 3](lesson.py_images/cell-009-1.png)

```text
worst = 0.3000
```

## Check

The speeds are those of (1), symmetric in the two directions, and dead time reduces them.

```python
assert abs(speeds[0]/predicted - 1) < 0.01 and abs(speeds[1]/(-predicted) - 1) < 0.01, '(1)'
assert abs(x2[1][-1]) < abs(x[1][-1]), '(2)'
assert np.min(x[0]) < -5, 'braking current'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The duty cycle chooses the average voltage, positive or negative; dead time prevents a short circuit at the price of a small voltage error.

## Limits

- **Reversing at full speed** drives a large current and returns energy to the supply, which must be able to take it.
- Unipolar PWM halves the ripple at the same switching frequency.

## Exercises

1. $D$ for zero average voltage?
2. Stall current at $D = 0.75$?
3. Dead-time error at 100 kHz?

### Solutions

```python
print('1.  0.5')
print(f'2.  {0.5*V/R:g} A')
print(f'3.  {2*td*100e3*V:.1f} V')
```

```text
1.  0.5
2.  12 A
3.  4.8 V
```

## Summary

- H bridge: $(2D-1)V$; dead time costs $2t_dV/T$.

**Next:** [chapter 15.12](../12-pulse-width-modulation/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
