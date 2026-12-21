# 12.4 Latches and flip-flops

**Question.** How can gates remember, and why must data be stable around the clock edge?

**You need:** [chapter 10.8](../../10-operational-amplifiers/08-comparators-and-the-schmitt-trigger/lesson.m.md) and [chapter 12.1](../01-boolean-algebra-and-gates/lesson.m.md). **You get:** the SR latch, the D flip-flop, metastability and setup time.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\bar S, \bar R$ | set and reset, active low | |
| $\tau$ | gate time constant | 100 ps |
| $G$ | small-signal gain of an inverter | 5 |

```python
from circuits import schematic

schematic([
    'terminal 0,4.5 @left S',
    'wire 0,4.5 2.5,4.5',
    'nand 4,4',
    'terminal 0,0.5 @left R',
    'wire 0,0.5 2.5,0.5',
    'nand 4,1',
    'wire 5.5,4 7,4',
    'wire 5.5,1 7,1',
    'wire 6,4 6,3',
    'wire 6,3 2,2',
    'wire 2,2 2,1.5',
    'wire 2,1.5 2.5,1.5',
    'wire 6.5,1 6.5,2',
    'wire 6.5,2 2,3',
    'wire 2,3 2,3.5',
    'wire 2,3.5 2.5,3.5',
    'terminal 7,4 @right Q',
    'terminal 7,1 @right Q_n',
], 'SR latch: two NAND gates feeding each other (inputs active low)')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Two cross-coupled gates have **two stable states**: positive feedback, as in the Schmitt trigger.

$$Q = \overline{\bar S\, Q_n}, \qquad Q_n = \overline{\bar R\, Q} \tag{1}$$

A **D flip-flop** copies its input at the rising edge of the clock and holds it for the rest of the period. It is made of two latches in series on opposite clock levels.

If the data changes too close to the edge, the loop starts near its balance point. Model the two inverters by one variable $v$:

$$\tau\,\dot v = -v + \tanh(G v) \tag{2}$$

Near $v=0$ it grows as $e^{(G-1)t/\tau}$, so the time to decide from a start $v_0$ is about

$$t_r \approx \frac{\tau}{G-1}\ln\frac{V}{v_0} \tag{3}$$

which has no upper bound as $v_0 \to 0$: **metastability**.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.integrate import solve_ivp

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
# each gate takes one time step, as a real gate takes a delay
S = [1, 0, 1, 1, 1, 1, 1]
R = [1, 1, 1, 0, 1, 1, 1]
q, qn = 0, 1
Q, Qn = [], []
for k in range(len(S)):
    for step in range(4):
        qnew = int(not (S[k] and qn))
        qnnew = int(not (R[k] and q))
        q, qn = qnew, qnnew
    Q.append(q)
    Qn.append(qn)
table = np.array([S, R, Q, Qn])
print(table)
```

```text
[[1 0 1 1 1 1 1]
 [1 1 1 0 1 1 1]
 [0 1 1 0 0 0 0]
 [1 0 0 1 1 1 1]]
```

### A D flip-flop against its clock

```python
t = np.linspace(0, 6, 1200)
clk = (np.mod(t, 1) >= 0.5).astype(float)
d = (((t > 0.2) & (t < 1.8)) | ((t > 3.1) & (t < 3.3)) | (t > 4.2)).astype(float)
q = 0
out = np.zeros(len(t))
for k in range(1, len(t)):
    if clk[k] == 1 and clk[k - 1] == 0:
        q = d[k]
    out[k] = q
plt.figure(figsize=(6.2, 5.2))
plt.subplot(3, 1, 1); plt.plot(t, clk, color=GRAY); plt.ylabel('clock'); plt.title('The output changes only at rising edges')
plt.subplot(3, 1, 2); plt.plot(t, d, color=ORANGE, linewidth=2); plt.ylabel('D')
plt.subplot(3, 1, 3); plt.plot(t, out, color=BLUE, linewidth=2); plt.ylabel('Q'); plt.xlabel('clock periods')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

### Metastability

```python
G, tau = 5, 100e-12
v0 = 10.0**(-np.arange(1, 10))
tr = []
plt.figure()
for start in v0:
    sol = solve_ivp(lambda t, v: [(-v[0] + np.tanh(G*v[0]))/tau], (0, 8e-10), [start], rtol=1e-9, atol=1e-12)
    tt, v = sol.t, sol.y[0]
    plt.plot(1e12*tt, v, color=BLUE)
    tr.append(np.interp(0.5, v[v < 0.9], tt[v < 0.9]))
tr = np.array(tr)
plt.xlabel('time (ps)'); plt.ylabel('loop voltage'); plt.title('The closer to balance, the later the decision')
plt.show()
resolve = 1e12*tr
print('resolve = [' + ' '.join(f'{x:.4f}' for x in resolve) + ']')
perDecade = 1e12*np.diff(tr[-4:])
print('perDecade = [' + ' '.join(f'{x:.4f}' for x in perDecade) + ']')
predicted = 1e12*tau/(G - 1)*np.log(10)
print(f'predicted = {predicted:.4f}')
```

![Figure 3](lesson.py_images/cell-010-1.png)

```text
resolve = [74.1400 133.0304 190.6022 248.1478 305.7192 363.2755 420.8351 478.4310 535.9945]
perDecade = [57.5596 57.5958 57.5636]
predicted = 57.5646
```

## Check

The latch holds its state when both inputs are 1; the resolution time grows by the constant step predicted by (3).

```python
assert Q == [0, 1, 1, 0, 0, 0, 0], 'latch'
assert all(a == 1 - b for a, b in zip(Qn, Q)), 'complement'
assert out[t >= 1.6][0] == 1 and out[t >= 3.4][0] == 0, 'edges only'
assert np.max(np.abs(perDecade/predicted - 1)) < 0.02, '(3)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Feedback gives two states; the edge picks one. A change too near the edge leaves the loop near balance, and the decision can take arbitrarily long: hence setup and hold times.

## Limits

- **First reading**: the latch table starts with $Q=0$; a real latch powers up in an unknown state.
- The pulse on D between 3.1 and 3.3 is **lost**: it falls between two edges.

## Exercises

1. What happens with $\bar S = \bar R = 0$?
2. Time to resolve from $v_0 = 10^{-18}$?
3. How are asynchronous inputs protected?

### Solutions

```python
print('1.  both outputs are 1; releasing both together leaves the result undefined')
print(f'2.  about {1e12*(tr[-1] + 9*tau/(G-1)*np.log(10)):.0f} ps')
print('3.  two flip-flops in series give the first one a whole period to decide')
```

```text
1.  both outputs are 1; releasing both together leaves the result undefined
2.  about 1054 ps
3.  two flip-flops in series give the first one a whole period to decide
```

## Summary

- Memory is positive feedback.
- Setup and hold keep the loop away from balance.

**Next:** [chapter 12.5](../05-counters-and-state-machines/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
