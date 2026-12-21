# 15.7 Simulating switched circuits

**Question.** How can a simulation be exact when the circuit changes at unknown instants?

**You need:** [chapter 2.7](../../02-circuits-with-memory/07-companion-models/lesson.m.md) and [chapter 15.5](../05-discontinuous-conduction/lesson.m.md). **You get:** one linear circuit per switch state, exact solutions joined at exact instants.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| circuit | buck with diode | 24 V, D = 0.4 |
| $L, C, R$ | | 20 µH, 5 µF, 100 Ω |
| $f$ | | 100 kHz |

## Equations

With ideal switches the circuit is **linear between events**: $\dot x = A_qx + b_q$ in configuration $q$. Its solution is exact,

$$x(t_0 + h) = e^{A_qh}x(t_0) + \int_0^h e^{A_q\tau}b_q\,d\tau \tag{1}$$

Events are of two kinds: **commanded** ones (the clock turns the switch on and off), known in advance, and **state** ones (the diode current reaches zero), to be found: solve $i_L(t_0 + h) = 0$ for $h$.

The alternative, small fixed steps, misses the event by up to one step.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.linalg import expm
from scipy.optimize import brentq

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Vin, D, L, C, R, T = 24, 0.4, 20e-6, 5e-6, 100, 10e-6
# the three configurations, each as an augmented matrix
Mon = np.array([[0, -1/L, Vin/L], [1/C, -1/(R*C), 0], [0, 0, 0]])
Moff = np.array([[0, -1/L, 0], [1/C, -1/(R*C), 0], [0, 0, 0]])
Midle = np.array([[0, 0, 0], [0, -1/(R*C), 0], [0, 0, 0]])

def adv(x, M, h):
    return expm(M*h) @ x
```

```python
def period(x, Mon, Moff, Midle, D, T):
    x = expm(Mon*(D*T)) @ x                      # switch closed
    rest = (1 - D)*T
    xe = expm(Moff*rest) @ x
    if xe[0] >= 0:
        return xe, rest
    h0 = brentq(lambda h: (expm(Moff*h) @ x)[0], 0, rest)     # the diode stops conducting
    x = expm(Moff*h0) @ x
    x[0] = 0
    return expm(Midle*(rest - h0)) @ x, h0

x = np.array([0, D*Vin, 1.0])
for k in range(1200):
    x, h0 = period(x, Mon, Moff, Midle, D, T)
exact = x[1]
print(f'exact = {exact:.4f}')
conductionTime = h0
print(f'conductionTime = {conductionTime:.4e}')
```

```text
exact = 19.8563
conductionTime = 8.2015e-07
```

### Fixed steps for comparison

```python
Aon = expm(Mon*(D*T))
steps = [10, 30, 100, 300, 1000]
err = []
for n in steps:
    h = (1 - D)*T/n
    Ms = expm(Moff*h)
    Mi = expm(Midle*h)
    # one period from the exact steady state, clamping the current at each step
    y = Aon @ x
    for j in range(n):
        if y[0] == 0:
            y = Mi @ y
        else:
            y = Ms @ y
            if y[0] < 0:
                y[0] = 0
    err.append(abs(y[1] - x[1]))
xx, _ = period(x, Mon, Moff, Midle, D, T)
err = np.abs(np.array(err))
for n, e in zip(steps, err):
    print(f'{n:5d} steps   error {e:.2e} V')
```

```text
   10 steps   error 1.43e-02 V
   30 steps   error 3.21e-03 V
  100 steps   error 3.91e-05 V
  300 steps   error 3.91e-05 V
 1000 steps   error 3.40e-07 V
```

```python
plt.figure()
plt.loglog(steps, err + 1e-16, 'o-', color=ORANGE, linewidth=2); plt.xlabel('steps in the off interval'); plt.ylabel('error in one period (V)'); plt.title('Fixed steps converge; events are exact at once')
plt.show()
```

![Figure 1](lesson.py_images/cell-009-1.png)

### The waveform

```python
y = np.array([x[0], x[1], 1.0])
n = 100
t = np.zeros(3*n + 1)
i = np.zeros(3*n + 1)
i[0] = y[0]
for k in range(3*n):
    j = k % n
    h = T/n
    if j < D*n:
        y = adv(y, Mon, h)
    elif (j - D*n + 1)*h < h0:
        y = adv(y, Moff, h)
    else:
        y[0] = 0
        y = adv(y, Midle, h)
    t[k + 1] = (k + 1)*h
    i[k + 1] = y[0]
plt.figure()
plt.plot(1e6*t, i, color=BLUE, linewidth=2); plt.xlabel('time (us)'); plt.ylabel('inductor current (A)'); plt.title('Three periods: charge, discharge, idle')
plt.show()
```

![Figure 2](lesson.py_images/cell-011-1.png)

## Check

The steady state agrees with the formula of chapter 15.5 and the fixed-step error shrinks towards the exact result.

```python
K = 2*L/(R*T)
assert abs(exact/(2*Vin/(1 + np.sqrt(1 + 4*K/D**2))) - 1) < 0.01, 'formula'
assert h0 > 0 and h0 < (1 - D)*T, 'event found'
assert err[-1] < err[0]/10, 'convergence'
print('all checks passed')
```

```text
all checks passed
```

### Answer

By solving each configuration exactly and finding the switching instants by root finding: the only approximation left is rounding.

## Limits

- **Zero crossings must be bracketed**: two events in one interval need care.
- Real devices are not ideal: chapter 15.2 adds their losses afterwards.

## Exercises

1. How many matrix exponentials per period here?
2. Why can they be precomputed?
3. When is small-step integration preferable?

### Solutions

```python
print('1.  two or three, plus those of the root search')
print('2.  for fixed intervals the matrix does not change')
print('3.  with nonlinear devices, where (1) does not hold')
```

```text
1.  two or three, plus those of the root search
2.  for fixed intervals the matrix does not change
3.  with nonlinear devices, where (1) does not hold
```

## Summary

- Linear between events: exact solution, root-found events.

**Next:** [chapter 15.8](../08-the-averaged-model/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
