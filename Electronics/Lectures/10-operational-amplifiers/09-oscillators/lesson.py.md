# 10.9 Oscillators

**Question.** An amplifier with no input delivers a sine, or a square wave. How is the frequency set?

**You need:** [chapter 9.4](../../09-feedback-and-stability/04-loop-gain-when-feedback-oscillates/lesson.m.md) and [chapter 10.8](../08-comparators-and-the-schmitt-trigger/lesson.m.md). **You get:** the Wien bridge oscillator and the relaxation oscillator.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R, C$ | Wien network | 10 kΩ, 16 nF |
| $K$ | amplifier gain | about 3 |
| $\beta$ | relaxation: hysteresis fraction | 0.5 |

```python
from circuits import schematic

schematic([
    'capacitor 0,3 2,3 C',
    'resistor 2,3 4,3 R',
    'resistor 4,3 4,0 @left R',
    'capacitor 5.5,3 5.5,0 C',
    'wire 4,3 5.5,3',
    'wire 4,0 5.5,0',
], 'The Wien network, between the output (left) and the plus input (right)')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

**Wien bridge.** The network passes to the input a fraction $H(s) = \dfrac{sRC}{(sRC)^2 + 3sRC + 1}$ of the output. Closing the loop with gain $K$:

$$(sRC)^2 + (3 - K)\,sRC + 1 = 0 \tag{1}$$

At $K = 3$ the poles are exactly on the axis: a sine at $f_0 = 1/2\pi RC$. Below 3 it dies, above 3 it grows. So the gain is made to **fall with amplitude**: it starts above 3 and settles where it is 3 on average. With $K(v) = 3.2 - 0.2v^2$ and $v = a\sin\omega t$, the gain of the fundamental is $3.2 - 0.15a^2$, so the amplitude is $a = 2/\sqrt3$.

**Relaxation oscillator.** A Schmitt trigger whose input is its own output through an $RC$. The capacitor travels between $\pm\beta V_{sat}$:

$$T = 2RC\,\ln\frac{1+\beta}{1-\beta} \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.integrate import solve_ivp

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
R, C = 1e4, 16e-9
tau = R*C
f0 = 1/(2*np.pi*tau)
print(f'f0 = {f0:.1f} Hz')

# states: v1 = voltage on the series capacitor, v2 = on the parallel one (the plus input)
def K(v):
    return 3.2 - 0.2*v**2                          # gain falls with amplitude

def wien(t, x):
    v1, v2 = x[0], x[1]
    vo = K(v2)*v2
    i = (vo - v1 - v2)/1e4                         # through the series branch
    return [i/16e-9, (i - v2/1e4)/16e-9]

sol = solve_ivp(wien, (0, 25e-3), [0, 1e-3], rtol=1e-8, max_step=1e-5)
t, x = sol.t, sol.y
vo = K(x[1])*x[1]
plt.figure()
plt.plot(1e3*t, vo, color=BLUE)
plt.xlabel('time (ms)'); plt.ylabel('output (V)'); plt.title('The oscillation builds up and settles')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

```text
f0 = 994.7 Hz
```

```python
late = np.flatnonzero(t > 20e-3)
up = late[:-1][(vo[late[:-1]] < 0) & (vo[late[1:]] >= 0)]
measured = 1/np.mean(np.diff(t[up]))
print(f'measured = {measured:.4f}')
X = vo[late]
peak = np.max(X)
print(f'peak = {peak:.4f}')
```

```text
measured = 992.5558
peak = 3.3876
```

### The relaxation oscillator

```python
beta, Vs, dt, N = 0.5, 12, tau/2000, 30000
v, y = np.zeros(N), np.zeros(N)
state, vc = Vs, 0.0
step = 1 - np.exp(-dt/tau)
for k in range(N):
    vc = vc + (state - vc)*step
    if state > 0 and vc > beta*state:
        state = -Vs
    elif state < 0 and vc < beta*state:
        state = Vs
    v[k] = vc
    y[k] = state
tt = np.arange(1, N + 1)*dt
plt.figure()
plt.plot(1e3*tt, y, color=ORANGE, linewidth=1.5, label='output')
plt.plot(1e3*tt, v, color=BLUE, linewidth=2, label='capacitor')
plt.xlabel('time (ms)'); plt.ylabel('V'); plt.legend(); plt.title('Square wave and exponential ramps')
plt.show()
flips = np.flatnonzero(np.diff(y) > 0)
T = np.mean(np.diff(tt[flips]))
print(f'T = {T:.4e}')
```

![Figure 3](lesson.py_images/cell-009-1.png)

```text
T = 3.5168e-04
```

## Check

Frequency of the Wien oscillator against $f_0$; period of the relaxation oscillator against (2); amplitude where the average gain is 3.

```python
assert abs(measured/f0 - 1) < 0.01, 'Wien frequency'
assert abs(np.max(x[1][late])/(2/np.sqrt(3)) - 1) < 0.05, 'amplitude'
assert abs(T/(2*tau*np.log((1+beta)/(1-beta))) - 1) < 0.01, '(2)'
assert np.max(np.abs(np.roots([tau**2, 0, 1]))*tau) - 1 < 1e-9, '(1)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

By the network: $1/2\pi RC$ for the sine, $RC$ and the thresholds for the square wave.

## Limits

- **Amplitude control** distorts a little: a slow control (lamp, FET) is cleaner.
- **RC oscillators drift**; crystals are used for accuracy.

## Exercises

1. $RC$ product for 1 kHz?
2. What happens with $K = 2.9$?
3. Relaxation period with $\beta = 0.5$ in units of $RC$?

### Solutions

```python
print(f'1.  {1e6/(2*np.pi*1e3):.0f} us')
print('2.  the poles move left: the oscillation dies')
print(f'3.  {2*np.log(3):.3f} RC')
```

```text
1.  159 us
2.  the poles move left: the oscillation dies
3.  2.197 RC
```

## Summary

- Sine: poles on the axis, gain controlled.
- Square: a capacitor between two thresholds.

**End of part 10.** Part 11 is active filters.

**Next:** part 11, active filters.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
