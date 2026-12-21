# 13.3 Step response and steady-state error

**Question.** Which numbers say whether a loop is good?

**You need:** [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** overshoot, peak and settling time from the poles; steady error from the system type.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\zeta$ | damping | 0.2 to 0.8 |
| $\omega_n$ | natural frequency | 10 rad/s |
| $K$ | loop gain | 10 |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left r',
    'box 0,2 2,2 r-y',
    'box 2,2 4,2 K',
    'box 4,2 6,2 G(s)',
    'wire 6,2 8,2',
    'terminal 8,2 @right y',
    'wire 7,2 7,0.5',
    'wire 7,0.5 1,0.5',
    'wire 1,0.5 1,1.62',
], 'Unity feedback')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

For $\dfrac{\omega_n^2}{s^2 + 2\zeta\omega_n s + \omega_n^2}$ with $\zeta < 1$:

$$M_p = e^{-\pi\zeta/\sqrt{1-\zeta^2}}, \quad t_p = \frac{\pi}{\omega_n\sqrt{1-\zeta^2}}, \quad t_s \approx \frac{4}{\zeta\omega_n}\ (2\%) \tag{1}$$

With unity feedback the error is $E = R/(1+L)$, and by the final value theorem

$$e_\infty = \lim_{s\to0} \frac{sR(s)}{1 + L(s)} \tag{2}$$

The **type** is the number of integrators in $L$. Type 0: step error $1/(1+K)$. Type 1: no step error, ramp error $1/K_v$ with $K_v = \lim sL(s)$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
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
wn = 10
zeta = np.array([0.2, 0.5, 0.8])
t = np.arange(3001)*0.001
col = [BLUE, ORANGE, GRAY]
Mp, tp, ts = np.zeros(3), np.zeros(3), np.zeros(3)
plt.figure()
for k, z in enumerate(zeta):
    y = tfstep(wn**2, [1, 2*z*wn, wn**2], t)
    plt.plot(t, y, color=col[k], linewidth=2, label=f'{z:g}')
    j = np.argmax(y)
    Mp[k] = y[j] - 1
    tp[k] = t[j]
    ts[k] = t[np.abs(y - 1) > 0.02][-1]
plt.legend(); plt.xlabel('time (s)'); plt.ylabel('output'); plt.title('Damping sets the overshoot')
plt.show()
measured = np.array([zeta, Mp, tp, ts])
print(measured)
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
[[0.2        0.5        0.8       ]
 [0.52661714 0.16303307 0.0151645 ]
 [0.321      0.363      0.524     ]
 [1.96       0.807      0.375     ]]
```

### Error: type 0 and type 1

```python
K = 10
t = np.arange(15001)*0.002
y0 = tfstep(K, [1, 1 + K], t)              # L = K/(s+1)
y1 = tfstep(K, [1, 1, K], t)               # L = K/(s(s+1))
ramp1 = tfstep(K, [1, 1, K, 0], t)         # ramp response of the type 1 loop
err = np.array([1 - y0[-1], 1 - y1[-1], t[-1] - ramp1[-1]])
print('err = [' + ' '.join(f'{e:.4f}' for e in err) + ']')
```

```text
err = [0.0909 0.0000 0.1000]
```

## Check

The measured values agree with (1) and (2).

```python
assert np.max(np.abs(Mp - np.exp(-np.pi*zeta/np.sqrt(1 - zeta**2)))) < 0.002, 'Mp'
assert np.max(np.abs(tp - np.pi/(wn*np.sqrt(1 - zeta**2)))) < 0.002, 'tp'
assert np.max(ts/(4/(zeta*wn))) < 1.2, 'ts'
assert np.max(np.abs(err - np.array([1/(1 + K), 0, 1/K]))) < 0.002, '(2)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Overshoot, settling time and steady error. The first two come from the dominant poles, the last from the gain and the integrators at zero frequency.

## Limits

- **Formulas (1) are for two poles and no zeros**; use them as estimates elsewhere.

## Exercises

1. $\zeta$ for 5% overshoot?
2. Gain for 1% step error, type 0?
3. Ramp error of a type 0 loop?

### Solutions

```python
print(f'1.  {-np.log(0.05)/np.sqrt(np.pi**2 + np.log(0.05)**2):.2f}')
print(f'2.  {99:d}')
print('3.  grows without bound')
```

```text
1.  0.69
2.  99
3.  grows without bound
```

## Summary

- Poles give speed and ringing.
- Integrators remove steady error.

**Next:** [chapter 13.4](../04-root-locus/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
