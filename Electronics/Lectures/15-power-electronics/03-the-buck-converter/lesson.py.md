# 15.3 The buck converter

**Question.** What is the output of the buck converter, and why?

**You need:** [chapter 2.2](../../02-circuits-with-memory/02-the-inductor/lesson.m.md) and [chapter 15.1](../01-why-switch/lesson.m.md). **You get:** volt-second and charge balance, confirmed by an exact switched simulation.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 24 V |
| $D$ | duty cycle | 0.5 |
| $L, C, R$ | | 100 µH, 100 µF, 6 Ω |
| $f$ | | 100 kHz |

```python
from circuits import schematic

schematic([
    'vsource 0,2 0,0 @left V_{in}',
    'switch 0,2 2,2 S',
    'diode 2,0 2,2 D',
    'inductor 2,2 4,2 L',
    'capacitor 4,2 4,0 C',
    'wire 4,2 6,2',
    'resistor 6,2 6,0 R',
    'wire 0,0 6,0',
], 'Buck converter')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

In periodic steady state the current of the inductor and the voltage of the capacitor return to where they started. Therefore the **average voltage across $L$ is zero** and the **average current into $C$ is zero**:

$$D(V_{in} - V_o) + (1-D)(-V_o) = 0 \;\Rightarrow\; V_o = DV_{in}, \qquad I_L = \frac{V_o}{R} \tag{1}$$

The state $x = [i_L, v_C]^T$ obeys $\dot x = Ax + b$, the same $A$ in both states, $b = [V_{in}/L, 0]$ with the switch closed and zero with the diode conducting.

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
def switched(A1, b1, A2, b2, D, T, periods, steps, x0):
    n = len(x0)
    n1 = max(1, int(round(D*steps)))
    n2 = max(1, steps - n1)

    def step(A, b, h):
        Z = np.zeros((n + 1, n + 1))
        Z[:n, :n] = A
        Z[:n, n] = b
        M = expm(Z*h)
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
Vin, D, L, C, R, T = 24, 0.5, 100e-6, 100e-6, 6, 10e-6
A = np.array([[0, -1/L], [1/C, -1/(R*C)]])
b = np.array([Vin/L, 0])
t, x = switched(A, b, A, np.array([0, 0]), D, T, 1500, 40, [0, 0])
```

```python
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(1e3*t, x[1], color=BLUE, linewidth=2); plt.ylabel('output (V)'); plt.title('Start-up and steady state')
k = slice(len(t) - 121, len(t))
plt.subplot(2, 1, 2); plt.plot(1e6*(t[k] - t[k][0]), x[0][k], color=ORANGE, linewidth=2); plt.ylabel('inductor current (A)'); plt.xlabel('time (us), last three periods')
plt.show()
last = slice(len(t) - 41, len(t))
Vo = np.trapz(x[1][last], t[last])/T
print(f'Vo = {Vo:.4f}')
IL = np.trapz(x[0][last], t[last])/T
print(f'IL = {IL:.4f}')
ripple = np.max(x[0][last]) - np.min(x[0][last])
print(f'ripple = {ripple:.4f}')
predicted = (Vin - D*Vin)*D*T/L
print(f'predicted = {predicted:.4f}')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
Vo = 12.0000
IL = 2.0000
ripple = 0.6001
predicted = 0.6000
```

## Check

The averages are those of (1) and the current ripple is the slope times the on-time.

```python
assert abs(Vo - D*Vin) < 1e-3 and abs(IL - D*Vin/R) < 1e-3, '(1)'
assert abs(ripple/predicted - 1) < 0.01, 'ripple'
print('all checks passed')
```

```text
all checks passed
```

### Answer

$V_o = DV_{in}$: the inductor cannot hold a DC voltage, so the output must equal the average of the switch node.

## Limits

- **Continuous conduction** assumed: the current never reaches zero (chapter 15.5).
- Ideal switch and diode.

## Exercises

1. $D$ for 5 V from 24 V?
2. Ripple with 47 µH?
3. Why does the start-up overshoot?

### Solutions

```python
print(f'1.  {5/24:.3f}')
print(f'2.  {predicted*100/47:.2f} A')
print(f'3.  L and C form a lightly damped resonance, Q = {R*np.sqrt(C/L):.1f}')
```

```text
1.  0.208
2.  1.28 A
3.  L and C form a lightly damped resonance, Q = 6.0
```

## Summary

- Balance of volt-seconds and of charge.

**Next:** [chapter 15.4](../04-boost-and-buck-boost/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
