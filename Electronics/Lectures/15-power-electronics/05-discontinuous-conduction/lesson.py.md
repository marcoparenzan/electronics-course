# 15.5 Discontinuous conduction

**Question.** Why does the output of a buck rise when the load is light?

**You need:** [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** the boundary between the two modes and the ratio beyond it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 24 V |
| $D$ | | 0.4 |
| $L, f$ | | 20 µH, 100 kHz |
| $R$ | load | 2 to 200 Ω |

## Equations

The diode cannot carry negative current. If the ripple exceeds twice the average, the current **stops at zero** for part of the period. With

$$K = \frac{2L}{RT} \tag{1}$$

the buck is in continuous conduction when $K > 1 - D$, and then $M = V_o/V_{in} = D$. Below that, balancing volt-seconds and charge with a triangular current gives

$$M = \frac{2}{1 + \sqrt{1 + 4K/D^2}} \tag{2}$$

which depends on the load and tends to 1 for no load.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.linalg import expm

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Vin, D, L, T = 24, 0.4, 20e-6, 10e-6

def buck(R, Vin, D, L, C, T, periods):
    n = 100
    h = T/n
    on = expm(np.array([[0, -1/L, Vin/L], [1/C, -1/(R*C), 0], [0, 0, 0]])*h)
    off = expm(np.array([[0, -1/L, 0], [1/C, -1/(R*C), 0], [0, 0, 0]])*h)
    x = np.array([0, D*Vin, 1.0])
    t = np.arange(1, periods*n + 1)*h
    i = np.zeros(periods*n)
    v = np.zeros(periods*n)
    closed = int(round(D*n))
    decay = np.exp(-h/(R*C))
    for k in range(periods*n):
        if k % n < closed:
            x = on @ x
        elif x[0] == 0:
            x[1] = x[1]*decay          # diode off: the capacitor alone feeds the load
        else:
            x = off @ x
            if x[0] < 0:
                x[0] = 0
        i[k] = x[0]
        v[k] = x[1]
    return t, i, v
```

```python
R = np.array([2, 5, 10, 20, 50, 100, 200])
C = 20e-6
M = np.zeros(len(R))
for m in range(len(R)):
    C = min(20e-6, 5e-4/R[m])
    periods = 100 + int(round(12*R[m]*C/T))
    t, i, v = buck(R[m], Vin, D, L, C, T, periods)
    M[m] = np.mean(v[-100:])/Vin
K = 2*L/(R*T)
model = D*np.ones(len(R))
for m in range(len(R)):
    if K[m] < 1 - D:
        model[m] = 2/(1 + np.sqrt(1 + 4*K[m]/D**2))
table = np.array([R, K, M, model])
print(table)
```

```text
[[2.00000000e+00 5.00000000e+00 1.00000000e+01 2.00000000e+01
  5.00000000e+01 1.00000000e+02 2.00000000e+02]
 [2.00000000e+00 8.00000000e-01 4.00000000e-01 2.00000000e-01
  8.00000000e-02 4.00000000e-02 2.00000000e-02]
 [3.99999999e-01 3.99999756e-01 4.64239851e-01 5.80820643e-01
  7.33667905e-01 8.30589649e-01 9.01796967e-01]
 [4.00000000e-01 4.00000000e-01 4.63324958e-01 5.79795897e-01
  7.32050808e-01 8.28427125e-01 8.98979486e-01]]
```

```python
plt.figure()
plt.semilogx(R, M, 'o', color=ORANGE, label='simulated'); plt.semilogx(R, model, color=BLUE, linewidth=2, label='formula')
plt.xlabel('load resistance (ohm)'); plt.ylabel('Vo / Vin'); plt.title('The ratio rises in discontinuous mode'); plt.legend(loc='upper left')
plt.show()
boundary = 2*L/((1 - D)*T)
print(f'boundary = {boundary:.4f}')
t, i, _ = buck(50, Vin, D, L, C, T, 500)
plt.figure()
plt.plot(1e6*(t[-300:] - t[-300]), i[-300:], color=BLUE, linewidth=2); plt.xlabel('time (us)'); plt.ylabel('inductor current (A)'); plt.title('50 ohm: the current rests at zero')
plt.show()
```

![Figure 1](lesson.py_images/cell-007-1.png)

![Figure 2](lesson.py_images/cell-007-2.png)

```text
boundary = 6.6667
```

## Check

The simulation agrees with $D$ above the boundary and with (2) below it.

```python
assert np.max(np.abs(M - model)/model) < 0.02, '(2)'
assert np.min(i[-300:]) == 0, 'the current stops'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Because the current cannot go negative, the diode disconnects the inductor: the output is no longer the average of a two-level wave.

## Limits

- **The control law changes** between the modes; a loop must cope with both.
- A synchronous rectifier can let the current reverse and stay continuous.

## Exercises

1. Boundary load with $L = 100$ µH?
2. $M$ at no load?
3. Why is the ripple independent of the load in continuous mode?

### Solutions

```python
print(f'1.  {2*100e-6/((1-D)*T):.0f} ohm')
print('2.  1')
print('3.  it is set by voltages, L and the on-time only')
```

```text
1.  33 ohm
2.  1
3.  it is set by voltages, L and the on-time only
```

## Summary

- $K = 2L/RT$ against $1-D$.

**Next:** [chapter 15.6](../06-ripple-and-component-sizing/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
