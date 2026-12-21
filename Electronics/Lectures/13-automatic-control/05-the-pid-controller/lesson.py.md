# 13.5 The PID controller

**Question.** What does each of the three terms of a PID do?

**You need:** [chapter 13.3](../03-step-response-and-steady-state-error/lesson.m.md). **You get:** P, PI, PD and PID on the same plant.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s+1)^3$ |
| $K_p, K_i, K_d$ | gains | 3, 1.5, 2 |
| $N$ | derivative filter | 20 rad/s |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left r',
    'box 0,2 2,2 r-y',
    'box 2,2 4,2 PID',
    'box 4,2 6,2 G(s)',
    'wire 6,2 8,2',
    'terminal 8,2 @right y',
    'wire 7,2 7,0.5',
    'wire 7,0.5 1,0.5',
    'wire 1,0.5 1,1.62',
], 'PID in a unity loop')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

$$u = K_pe + K_i\int e\,dt + K_d\frac{de}{dt} \quad\Longleftrightarrow\quad C(s) = K_p + \frac{K_i}{s} + \frac{K_ds}{1 + s/N} \tag{1}$$

- **P**: acts on the present error; alone it leaves $e_\infty = 1/(1+K_p)$.
- **I**: acts on the past; the error must go to zero, at the price of phase.
- **D**: acts on the trend; adds phase lead and damping, amplifies noise, hence the filter.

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

# sum of two polynomials of different length
def padd(p, q):
    m = max(len(p), len(q))
    return np.concatenate([np.zeros(m - len(p)), p]) + np.concatenate([np.zeros(m - len(q)), q])
```

```python
G_num, G_den, N = [1], [1, 3, 3, 1], 20

def closed(Kp, Ki, Kd, N, Gn, Gd):
    if Ki == 0:
        cn, cd = [Kp/N + Kd, Kp], [1/N, 1]
    else:
        cn, cd = [Kp/N + Kd, Kp + Ki/N, Ki], [1/N, 1, 0]
    num = np.convolve(cn, Gn)
    den = padd(np.convolve(cd, Gd), num)
    return num, den
```

```python
gains = [(3, 0, 0), (3, 1.5, 0), (3, 0, 2), (3, 1.5, 2)]
t = np.arange(4001)*0.01
col = [GRAY, ORANGE, 'k', BLUE]
over, err = [], []
plt.figure()
for (Kp, Ki, Kd), c, name in zip(gains, col, ['P', 'PI', 'PD', 'PID']):
    n, d = closed(Kp, Ki, Kd, N, G_num, G_den)
    y = tfstep(n, d, t)
    plt.plot(t, y, color=c, linewidth=2, label=name)
    over.append(np.max(y) - y[-1])
    err.append(1 - y[-1])
plt.legend(); plt.xlabel('time (s)'); plt.ylabel('output'); plt.title('Same plant, four controllers')
plt.show()
print('overshoot = [' + ' '.join(f'{x:.4f}' for x in over) + ']')
print('steadyError = [' + ' '.join(f'{x:.4f}' for x in err) + ']')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
overshoot = [0.3233 0.6430 0.1540 0.1726]
steadyError = [0.2500 -0.0030 0.2500 -0.0000]
```

## Check

P and PD leave the error $1/(1+K_p)$; PI and PID remove it; D lowers the overshoot.

```python
assert max(abs(err[0] - 1/4), abs(err[2] - 1/4)) < 1e-3, 'P error'
assert max(abs(err[1]), abs(err[3])) < 0.01, 'I removes it'
assert over[2] < over[0] and over[3] < over[1], 'D damps'
print('all checks passed')
```

```text
all checks passed
```

### Answer

P sets the strength of the reaction, I removes the residual error, D damps. Together they give a fast, exact and calm response.

## Limits

- **Ideal derivative is not realisable** and would amplify noise without bound.
- Gains here were chosen by hand; chapter 13.6 gives a method.

## Exercises

1. Proportional error with $K_p = 9$?
2. Largest $K_p$ for P control of this plant?
3. High-frequency gain of our D term?

### Solutions

```python
print(f'1.  {100/(1 + 9):.0f}%')
print('2.  8 (see chapter 13.6)')
print(f'3.  Kd N = {2*N:d}')
```

```text
1.  10%
2.  8 (see chapter 13.6)
3.  Kd N = 40
```

## Summary

- P: present, I: past, D: trend.

**Next:** [chapter 13.6](../06-tuning-a-pid/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
