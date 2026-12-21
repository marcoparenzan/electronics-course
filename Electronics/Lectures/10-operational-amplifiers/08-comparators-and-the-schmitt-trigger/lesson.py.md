# 10.8 Comparators and the Schmitt trigger

**Question.** A slow, noisy signal crosses a threshold. How do we get one clean edge instead of dozens?

**You need:** [chapter 10.1](../01-the-ideal-op-amp/lesson.m.md). **You get:** positive feedback and hysteresis.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\pm V_{sat}$ | output levels | ±12 V |
| $R_1, R_2$ | divider to the plus input | 1 kΩ, 11 kΩ |
| $\beta = R_1/(R_1+R_2)$ | | 1/12 |

```python
from circuits import schematic

schematic([
    'vsource 0,2.5 0,-1 @left v_{in}',
    'wire 0,2.5 2.5,2.5',
    'opamp 4,2',
    'wire 2.5,1.5 2,1.5',
    'wire 2,1.5 2,0.5',
    'resistor 2,0.5 2,-1 @left R_1',
    'resistor 2,0.5 5.5,0.5 R_2',
    'wire 5.5,0.5 5.5,2',
    'wire 5.5,2 6.5,2',
    'wire 0,-1 3,-1',
], 'Inverting Schmitt trigger: feedback to the PLUS input')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Without feedback an op-amp is a **comparator**: $v_o = \pm V_{sat}$ according to the sign of $v_+ - v_-$.

Feeding a fraction of the output to the plus input makes the threshold move when the output switches. For the inverting circuit:

$$v_{th} = \pm\beta V_{sat} \tag{1}$$

Rising input switches at $+\beta V_{sat}$, falling at $-\beta V_{sat}$: a **hysteresis** of $2\beta V_{sat}$. Noise smaller than that cannot switch back. Positive feedback also makes the edge fast: once started, it pushes itself on.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Vs, beta = 12, 1/12
t = np.linspace(0, 1, 20000)
np.random.seed(4)
u = 3*np.sin(2*np.pi*2*t) + 0.25*np.random.randn(len(t))

def compare(u, th, Vs):
    y = np.zeros(len(u))
    state = Vs
    for k in range(len(u)):
        if state > 0 and u[k] > th:
            state = -Vs
        elif state < 0 and u[k] < -th:
            state = Vs
        y[k] = state
    return y

plain, schmitt = compare(u, 0, Vs), compare(u, beta*Vs, Vs)

def edges(y):
    return int(np.sum(np.abs(np.diff(y)) > 0))

print(f'edges: plain comparator {edges(plain):d}, Schmitt trigger {edges(schmitt):d}, expected 4')
```

```text
edges: plain comparator 597, Schmitt trigger 4, expected 4
```

```python
plt.figure(figsize=(6.2, 7))
plt.subplot(3, 1, 1); plt.plot(t, u, color=GRAY); plt.ylabel('input (V)'); plt.title('A noisy signal')
plt.subplot(3, 1, 2); plt.plot(t, plain, color=ORANGE); plt.ylabel('plain')
plt.subplot(3, 1, 3); plt.plot(t, schmitt, color=BLUE, linewidth=2); plt.ylabel('Schmitt'); plt.xlabel('time (s)')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```python
plt.figure()
plt.plot(u, schmitt, '.', color=BLUE)
plt.xlabel('input (V)'); plt.ylabel('output (V)'); plt.title('The hysteresis loop')
plt.show()
```

![Figure 3](lesson.py_images/cell-008-1.png)

## Check

One edge per crossing, and switching only beyond the thresholds.

```python
assert edges(schmitt) == 4, 'edges'
assert edges(plain) > 20, 'chatter'
k = np.flatnonzero(np.diff(schmitt) < 0)
assert np.all(u[k + 1] > beta*Vs), '(1) rising'
k = np.flatnonzero(np.diff(schmitt) > 0)
assert np.all(u[k + 1] < -beta*Vs), '(1) falling'
print('all checks passed')
```

```text
all checks passed
```

### Answer

With hysteresis wider than the noise: the plain comparator chatters, the Schmitt trigger gives exactly one edge per crossing.

## Limits

- **Use a real comparator** for speed: op-amps recover slowly from saturation.
- **Hysteresis shifts the switching instant**: a trade against noise immunity.

## Exercises

1. Thresholds with $\beta = 0.5$?
2. Minimum hysteresis for noise of 0.25 V rms?
3. How to move the centre of the hysteresis?

### Solutions

```python
print(f'1.  +6 and -6 V\n2.  several standard deviations peak to peak: about {6*0.25:.1f} V or more\n3.  connect R1 to a reference voltage instead of ground')
```

```text
1.  +6 and -6 V
2.  several standard deviations peak to peak: about 1.5 V or more
3.  connect R1 to a reference voltage instead of ground
```

## Summary

- Positive feedback: two states and memory.
- Hysteresis $2\beta V_{sat}$.

**Next:** [chapter 10.9](../09-oscillators/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
