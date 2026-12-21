# 15.4 Boost and buck-boost

**Question.** Can a converter give any output voltage, however high?

**You need:** [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** the two other basic converters and what losses do at high duty cycle.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 12 V |
| $L, C, R$ | | 100 µH, 220 µF, 20 Ω |
| $r_L$ | inductor resistance | 0.2 Ω |
| $f$ | | 100 kHz |

```python
from circuits import schematic

schematic([
    'vsource 0,2 0,0 @left V_{in}',
    'inductor 0,2 2,2 L',
    'switch 2,2 2,0 S',
    'diode 2,2 4,2 D',
    'capacitor 4,2 4,0 C',
    'wire 4,2 6,2',
    'resistor 6,2 6,0 R',
    'wire 0,0 6,0',
], 'Boost converter')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The same two balances give, for the ideal **boost** and **buck-boost** (inverting):

$$\frac{V_o}{V_{in}} = \frac{1}{1-D}, \qquad \frac{V_o}{V_{in}} = -\frac{D}{1-D} \tag{1}$$

In the boost the inductor carries the input current, $I_L = I_o/(1-D)$. With its resistance $r_L$ the volt-second balance becomes

$$\frac{V_o}{V_{in}} = \frac{1}{1-D}\;\frac{1}{1 + \dfrac{r_L}{(1-D)^2R}} \tag{2}$$

which has a **maximum** and falls to zero as $D \to 1$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.linalg import expm

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
# exact solution of a circuit that alternates between x' = A1 x + b1 (fraction D of the period) and x' = A2 x + b2
def augmented(A, b):
    n = len(b)
    Z = np.zeros((n + 1, n + 1))
    Z[:n, :n] = A
    Z[:n, n] = b
    return Z

def switched(A1, b1, A2, b2, D, T, periods, steps, x0):
    n = len(x0)
    n1 = max(1, int(round(D*steps)))
    n2 = max(1, steps - n1)

    def step(A, b, h):
        M = expm(augmented(A, b)*h)
        return M[:n, :n], M[:n, n], h

    one, two = step(A1, b1, D*T/n1), step(A2, b2, (1 - D)*T/n2)
    x = np.zeros((n, periods*(n1 + n2) + 1))
    t = np.zeros(periods*(n1 + n2) + 1)
    x[:, 0] = x0
    now = np.array(x0, dtype=float)
    k = 0
    for p in range(periods):
        for j in range(n1 + n2):
            Md, v, h = one if j < n1 else two
            now = Md @ now + v
            x[:, k + 1] = now
            t[k + 1] = t[k] + h
            k += 1
    return t, x
```

```python
Vin, L, C, R, rL, T = 12, 100e-6, 220e-6, 20, 0.2, 10e-6
Aon = np.array([[-rL/L, 0], [0, -1/(R*C)]])
Aoff = np.array([[-rL/L, -1/L], [1/C, -1/(R*C)]])
b = np.array([Vin/L, 0])

def settle(A1, b1, A2, b2, D, T):
    # periodic steady state directly: x = Phi x + psi
    M1 = expm(augmented(A1, b1)*(D*T))
    M2 = expm(augmented(A2, b2)*((1 - D)*T))
    M = M2 @ M1
    x0 = np.linalg.solve(np.eye(2) - M[:2, :2], M[:2, 2])
    t, x = switched(A1, b1, A2, b2, D, T, 1, 200, x0)
    return np.trapz(x[1], t)/T

D = np.concatenate([np.arange(1, 9)*0.1, [0.85, 0.9, 0.93, 0.95]])
Vo = np.array([settle(Aon, b, Aoff, b, d_, T) for d_ in D])
```

```python
d = np.linspace(0, 0.97, 300)
with_rL = 1/(1 - d)/(1 + rL/((1 - d)**2*R))
plt.figure()
plt.plot(d, 1/(1 - d), '--', color=GRAY, label='ideal'); plt.plot(d, with_rL, color=BLUE, linewidth=2, label='with r_L')
plt.plot(D, Vo/Vin, 'o', color=ORANGE, label='simulated'); plt.ylim(0, 8); plt.xlabel('duty cycle'); plt.ylabel('Vo / Vin'); plt.legend(loc='upper left')
plt.show()
model = 1/(1 - D)/(1 + rL/((1 - D)**2*R))
k = np.argmax(with_rL)
best = [d[k], with_rL[k]]
print(f'best = [{best[0]:.4f} {best[1]:.4f}]')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
best = [0.8986 4.9995]
```

### Buck-boost

```python
# switch closed: L across the source; open: L feeds the output with inverted polarity
Bon = np.array([[0, 0], [0, -1/(R*C)]])
Boff = np.array([[0, 1/L], [-1/C, -1/(R*C)]])
inverted = settle(Bon, np.array([Vin/L, 0]), Boff, np.array([0, 0]), 0.6, T)
print(f'inverted = {inverted:.4f}')
```

```text
inverted = -17.9993
```

## Check

The simulated ratios follow (2); the maximum is near $D = 1 - \sqrt{r_L/R}$; the buck-boost gives $-DV_{in}/(1-D)$.

```python
assert np.max(np.abs(Vo/Vin - model)/model) < 0.01, '(2)'
assert abs(best[0] - (1 - np.sqrt(rL/R))) < 0.01, 'maximum'
assert abs(inverted + 0.6/0.4*Vin)/18 < 0.01, '(1)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

No: with any resistance the gain has a maximum, here about 5, and beyond it more duty cycle gives less voltage.

## Limits

- **Never design near the maximum**: efficiency is $1/(1 + r_L/((1-D)^2R))$, 50% there.
- A control loop must limit the duty cycle, or it runs away past the peak.

## Exercises

1. Ideal $D$ for 48 V from 12 V?
2. Efficiency at that point with our $r_L$?
3. $D$ of a buck-boost for $-12$ V from 12 V?

### Solutions

```python
print(f'1.  {1 - 12/48:.2f}')
print(f'2.  {100/(1 + rL/(0.25**2*R)):.0f}%')
print('3.  0.5')
```

```text
1.  0.75
2.  86%
3.  0.5
```

## Summary

- Boost: $1/(1-D)$; buck-boost: $-D/(1-D)$; losses set the limit.

**Next:** [chapter 15.5](../05-discontinuous-conduction/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
