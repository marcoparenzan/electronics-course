# 13.2 Modelling a plant: the DC motor

**Question.** How fast does a motor answer a step of voltage?

**You need:** [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md). **You get:** the two coupled equations, the transfer function and an equivalent circuit.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R, L$ | armature | 1 Ω, 2 mH |
| $K$ | torque and back-EMF constant | 0.05 |
| $J$ | inertia | 2·10⁻⁴ kg m² |
| $b$ | friction | 1·10⁻⁵ Nms |

```python
from circuits import schematic

schematic([
    'vsource 0,2 0,0 @left v',
    'resistor 0,2 2,2 R',
    'inductor 2,2 4,2 L',
    'vcontrolled 4,2 4,0 Kω',
    'wire 0,0 4,0',
    'isource 6,0 6,2 Ki',
    'capacitor 8,2 8,0 J',
    'resistor 10,2 10,0 1/b',
    'wire 6,2 10,2',
    'wire 6,0 10,0',
], 'Electrical side (left) and mechanical side (right), as a circuit')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

$$L\frac{di}{dt} = v - Ri - K\omega, \qquad J\frac{d\omega}{dt} = Ki - b\,\omega - T_L \tag{1}$$

Transforming with $T_L = 0$ and eliminating the current:

$$\frac{\Omega(s)}{V(s)} = \frac{K}{(Ls+R)(Js+b) + K^2} \tag{2}$$

Usually the electrical pole is much faster than the mechanical one, and $\tau_m \approx RJ/(K^2 + Rb)$.

**Analogy**: angular speed plays the part of a voltage, torque of a current, inertia of a capacitance, friction of a conductance.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_tran
from scipy.linalg import expm

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
# exact response of b(s)/a(s) to a unit step on the time grid t
def tfstep(b, a, t):
    a = np.array(a, dtype=float)
    b = np.atleast_1d(np.array(b, dtype=float))/a[0]
    a = a/a[0]
    n = len(a) - 1
    b = np.concatenate([np.zeros(n + 1 - len(b)), b])
    M = np.zeros((n + 1, n + 1))             # state matrix, with the input as a last column
    for i in range(n - 1):
        M[i, i + 1] = 1
    for j in range(n):
        M[n - 1, j] = -a[n - j]
    M[n - 1, n] = 1
    C = (b[1:] - b[0]*a[1:])[::-1]
    Md = expm(M*(t[1] - t[0]))
    Ad, Bd = Md[:n, :n], Md[:n, n]
    x = np.zeros(n)
    y = np.zeros(len(t))
    for k in range(len(t)):
        y[k] = C @ x + b[0]
        x = Ad @ x + Bd
    return y
```

```python
R, L, K, J, b = 1, 2e-3, 0.05, 2e-4, 1e-5
num = K
den = [L*J, R*J + L*b, R*b + K**2]
poles = np.roots(den)
print('poles = [' + ' '.join(f'{p:.4f}' for p in np.real(poles)) + ']')
taum = R*J/(K**2 + R*b)
print(f'taum = {taum:.4f}')
t = np.arange(1001)*5e-4
w = 12*tfstep(num, den, t)
```

```text
poles = [-487.1695 -12.8805]
taum = 0.0797
```

```python
# the same as a circuit: omega is the voltage of node w
c = circuit_tran(['V1 in 0 12', 'R1 in x 1', 'L1 x e 2m', 'E1 e 0 w 0 0.05',
                  'G1 0 w in x 0.05', 'C1 w 0 200u', 'R2 w 0 100k'], 5e-4, 0.5)
wc = c.v['w']
plt.figure()
plt.plot(t, w, color=BLUE, linewidth=2, label='transfer function')
plt.plot(c.t, wc, '--', color=ORANGE, label='circuit')
plt.legend(); plt.xlabel('time (s)'); plt.ylabel('speed (rad/s)'); plt.title('A 12 V step')
plt.show()
final = w[-1]
print(f'final = {final:.4f}')
t63 = t[w > 0.632*w[-1]][0]
print(f't63 = {t63:.4f}')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
final = 238.6520
t63 = 0.0795
```

## Check

The circuit and the transfer function give the same curve; the speed reaches 63% after about the mechanical time constant.

```python
assert np.max(np.abs(wc - w)) < 0.01*final, 'analogy'
assert abs(final - 12*K/(R*b + K**2)) < 1, 'DC gain'
assert abs(t63/taum - 1) < 0.1, 'time constant'
print('all checks passed')
```

```text
all checks passed
```

### Answer

In about 80 ms: the mechanical time constant $RJ/K^2$. The electrical one, $L/R$ = 2 ms, is hardly visible.

## Limits

- **Linear model**: no static friction, no saturation of the iron.
- The back-EMF is what limits the speed, not the friction.

## Exercises

1. Stall current at 12 V?
2. No-load speed in revolutions per minute?
3. What does doubling $J$ change?

### Solutions

```python
print(f'1.  {12/R:.0f} A')
print(f'2.  {final*60/(2*np.pi):.0f} rpm')
print('3.  the time constant doubles, the final speed does not change')
```

```text
1.  12 A
2.  2279 rpm
3.  the time constant doubles, the final speed does not change
```

## Summary

- Two energy stores, two poles.
- Every physical plant can be written as an equivalent circuit.

**Next:** [chapter 13.3](../03-step-response-and-steady-state-error/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
