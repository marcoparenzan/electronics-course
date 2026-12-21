# 15.10 Isolated converters

**Question.** How does a charger give 5 V from the mains with no electrical connection to it?

**You need:** [chapter 3.9](../../03-complex-numbers-and-alternating-current/09-coupled-inductors-and-transformers/lesson.m.md) and [chapter 15.4](../04-boost-and-buck-boost/lesson.m.md). **You get:** the flyback, which stores energy in the transformer, and the forward, which passes it through.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | rectified mains | 320 V |
| $n$ | turns ratio secondary/primary | 1/20 |
| $L_m$ | magnetising inductance | 1 mH |
| $C, R$ | output | 470 µF, 0.5 Ω |
| $f$ | | 100 kHz |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left V_{in}',
    'wire 0,3 2,3',
    'inductor 2,3 2,1.5 L_m',
    'switch 2,1.5 2,0 S',
    'wire 0,0 2,0',
    'inductor 4,1.5 4,3 n',
    'diode 4,3 6,3 D',
    'capacitor 6,3 6,1.5 C',
    'resistor 8,3 8,1.5 R',
    'wire 6,3 8,3',
    'wire 4,1.5 8,1.5',
], 'Flyback: the two windings do not conduct at the same time')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

**Flyback**: a buck-boost whose inductor has two windings. Switch closed, the primary charges; switch open, the energy leaves through the secondary. Volt-second balance on $L_m$:

$$\frac{V_o}{V_{in}} = n\,\frac{D}{1-D} \tag{1}$$

**Forward**: the transformer transfers energy while the switch is closed, and an $LC$ filter follows: a buck behind a transformer,

$$\frac{V_o}{V_{in}} = nD \tag{2}$$

In a flyback the transformer is the energy store, sized by $\tfrac12L_mI^2$; in a forward it only transforms.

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
Vin, n, Lm, C, R, T = 320, 1/20, 1e-3, 470e-6, 0.5, 10e-6
Vo = 5
D = Vo/(Vo + n*Vin)
print(f'D = {D:.4f}')
# states: magnetising current (primary side) and output voltage
Aon = np.array([[0, 0], [0, -1/(R*C)]])
Aoff = np.array([[0, -1/(n*Lm)], [1/(n*C), -1/(R*C)]])
drive, none = np.array([Vin/Lm, 0]), np.array([0, 0])
M = expm(augmented(Aoff, none)*((1 - D)*T)) @ expm(augmented(Aon, drive)*(D*T))
x0 = np.linalg.solve(np.eye(2) - M[:2, :2], M[:2, 2])
t, x = switched(Aon, drive, Aoff, none, D, T, 3, 200, x0)
```

```text
D = 0.2381
```

```python
ip = x[0]
isec = x[0]/n
on = (np.mod(t, T) < D*T).astype(float)
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(1e6*t, ip*on, color=BLUE, linewidth=2); plt.ylabel('primary (A)'); plt.title('The current jumps from one winding to the other')
plt.subplot(2, 1, 2); plt.plot(1e6*t, isec*(1 - on), color=ORANGE, linewidth=2); plt.ylabel('secondary (A)'); plt.xlabel('time (us)')
plt.show()
output = np.trapz(x[1], t)/t[-1]
print(f'output = {output:.4f}')
power = Vo**2/R
print(f'power = {power:g}')
storedPerPeriod = 0.5*Lm*(np.max(ip)**2 - np.min(ip)**2)/T
print(f'storedPerPeriod = {storedPerPeriod:.4f}')
switchVoltage = Vin + Vo/n
print(f'switchVoltage = {switchVoltage:g}')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
output = 4.9951
power = 50
storedPerPeriod = 49.9018
switchVoltage = 420
```

### Forward

```python
Dfw = Vo/(n*Vin)
print(f'Dfw = {Dfw:.4f}')
ripple = Vo*(1 - Dfw)*T/100e-6
print(f'ripple = {ripple:.4f}')
```

```text
Dfw = 0.3125
ripple = 0.3438
```

## Check

The simulated output is (1), and the power passing through the core's stored energy is the output power.

```python
assert abs(output - 5) < 0.03, '(1)'
assert abs(storedPerPeriod/power - 1) < 0.02, 'energy'
assert np.min(ip) > 0, 'continuous'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The two windings share only the magnetic field: energy crosses it, current does not. The flyback stores it each cycle, the forward transfers it directly.

## Limits

- **Leakage inductance** is neglected: in practice it needs a snubber.
- Real chargers add an isolated feedback path and protections. **Mains circuits are lethal**: these lessons stay in simulation.

## Exercises

1. $D$ for 12 V out, same transformer?
2. Voltage the switch must withstand at 5 V out?
3. Why does the forward need a reset winding?

### Solutions

```python
print(f'1.  {12/(12 + n*Vin):.3f}')
print(f'2.  {switchVoltage:g} V plus spikes')
print('3.  the magnetising current must return to zero, or the core saturates')
```

```text
1.  0.429
2.  420 V plus spikes
3.  the magnetising current must return to zero, or the core saturates
```

## Summary

- Flyback: $nD/(1-D)$. Forward: $nD$.

**Next:** [chapter 15.11](../11-half-bridge-and-h-bridge/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
