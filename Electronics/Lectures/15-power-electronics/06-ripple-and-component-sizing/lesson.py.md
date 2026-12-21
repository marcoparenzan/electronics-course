# 15.6 Ripple and component sizing

**Question.** Which inductor and capacitor give 1% output ripple?

**You need:** [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** the design equations and the effect of the capacitor's series resistance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}, V_o, I_o$ | | 24 V, 12 V, 2 A |
| $f$ | | 100 kHz |
| $\Delta i_L$ | wanted | 30% of $I_o$ |
| $\Delta v$ | wanted | at most 120 mV |
| ESR | series resistance of $C$ | 50 mΩ |

## Equations

The current ripple fixes $L$:

$$L = \frac{(V_{in}-V_o)D}{f\,\Delta i_L} \tag{1}$$

The capacitor absorbs the alternating part of the current. Its charge ripple is the area of a triangle, and its series resistance adds a voltage in phase with the current:

$$\Delta v_C = \frac{\Delta i_L}{8fC}, \qquad \Delta v_{ESR} = \Delta i_L\,ESR \tag{2}$$

The total is at most their sum. With electrolytic capacitors the second often dominates: choose by ESR, not by capacitance.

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
Vin, Vo, Io, f = 24, 12, 2, 1e5
T = 1/f
D = Vo/Vin
esr = 0.05
di = 0.3*Io
L = (Vin - Vo)*D/(f*di)
print(f'L = {L:.4e}')
budget = 0.12
Cmin = di/(8*f*(budget - di*esr))
print(f'Cmin = {Cmin:.4e}')
```

```text
L = 1.0000e-04
Cmin = 8.3333e-06
```

```python
C = 47e-6
R = Vo/Io

def ripple(esr, L, C, R, Vin, D, T):
    # output voltage = vC + ESR times the capacitor current
    k = R/(R + esr)
    A = np.array([[-k*esr/L, -k/L], [k/C, -k/(R*C)]])
    b = np.array([Vin/L, 0])
    zero = np.array([0, 0])
    M = expm(augmented(A, zero)*((1 - D)*T)) @ expm(augmented(A, b)*(D*T))
    x0 = np.linalg.solve(np.eye(2) - M[:2, :2], M[:2, 2])
    t, x = switched(A, b, A, zero, D, T, 1, 400, x0)
    v = k*(x[1] + esr*x[0])
    return np.max(v) - np.min(v), t, v

ideal, t, v0 = ripple(0, L, C, R, Vin, D, T)
real_, t, v1 = ripple(esr, L, C, R, Vin, D, T)
ripples_mV = [1e3*x for x in (ideal, di/(8*f*C), real_, di*esr)]
print('ripples_mV = [' + ' '.join(f'{x:.4f}' for x in ripples_mV) + ']')
```

```text
ripples_mV = [15.9658 15.9574 29.9111 30.0000]
```

```python
plt.figure()
plt.plot(1e6*t, 1e3*(v0 - np.mean(v0)), color=BLUE, linewidth=2, label='ideal capacitor'); plt.plot(1e6*t, 1e3*(v1 - np.mean(v1)), color=ORANGE, linewidth=2, label='with ESR')
plt.xlabel('time (us)'); plt.ylabel('ripple (mV)'); plt.title('One period'); plt.legend()
plt.show()
```

![Figure 1](lesson.py_images/cell-008-1.png)

## Check

The simulation confirms (2) and the total stays inside the budget.

```python
assert abs(ideal/(di/(8*f*C)) - 1) < 0.02, '(2)'
assert real_ <= di/(8*f*C) + di*esr and real_ >= di*esr*0.95, 'ESR'
assert C > Cmin and real_ < budget, 'design'
print('all checks passed')
```

```text
all checks passed
```

### Answer

100 µH for 0.6 A of current ripple and 47 µF with 50 mΩ: about 30 mV, well inside the budget.

## Limits

- **The inductor must not saturate** at $I_o + \Delta i/2$.
- Capacitance of ceramic parts drops with DC bias.

## Exercises

1. Peak inductor current?
2. $L$ at 500 kHz?
3. ESR allowed for 30 mV from ESR alone?

### Solutions

```python
print(f'1.  {Io + di/2:.1f} A')
print(f'2.  {1e6*L/5:.0f} uH')
print(f'3.  {1e3*0.03/di:.0f} mohm')
```

```text
1.  2.3 A
2.  20 uH
3.  50 mohm
```

## Summary

- $L$ from current ripple, $C$ and ESR from voltage ripple.

**Next:** [chapter 15.7](../07-simulating-switched-circuits/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
