# 13.4 Root locus

**Question.** Where do the closed-loop poles go as the gain grows?

**You need:** [chapter 9.4](../../09-feedback-and-stability/04-loop-gain-when-feedback-oscillates/lesson.m.md). **You get:** the locus computed, and the rules that predict it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(s)$ | loop | $K/(s(s+2)(s+5))$ |
| $K$ | gain | 0 to 200 |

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
], 'The closed-loop poles solve 1 + K G(s) = 0')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The closed-loop poles are the roots of

$$s(s+2)(s+5) + K = 0 \tag{1}$$

Rules that predict the picture:

- it starts ($K=0$) at the open-loop poles;
- with 3 poles and no zeros, three branches leave along asymptotes at $60°, 180°, 300°$ from the centroid $\sigma = (0-2-5)/3$;
- two branches leave the real axis where $dK/ds = 0$: $3s^2 + 14s + 10 = 0$;
- they cross the imaginary axis where (1) has roots $\pm j\omega$: $K = 70$, $\omega = \sqrt{10}$.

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
K = np.linspace(0, 200, 4001)
P = np.array([np.roots([1, 7, 10, k]) for k in K]).T
sb = np.max(np.real(np.roots([3, 14, 10])))
print(f'sb = {sb:.4f}')
Kb = -np.polyval([1, 7, 10, 0], sb)
print(f'Kb = {Kb:.4f}')
```

```text
sb = -0.8804
Kb = 4.0607
```

```python
plt.figure()
plt.plot(np.real(P).ravel(), np.imag(P).ravel(), '.', color=BLUE)
plt.plot([0, -2, -5], [0, 0, 0], 'x', color=ORANGE); plt.plot([0, 0], [np.sqrt(10), -np.sqrt(10)], 'o', color=ORANGE)
plt.grid(True); plt.xlim(-9, 3); plt.ylim(-6, 6); plt.xlabel('real'); plt.ylabel('imaginary'); plt.title('Root locus')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

### What it looks like in time

```python
t = np.arange(1201)*0.01
gains = [Kb, 10, 40, 70]
col = [GRAY, BLUE, ORANGE, 'k']
names = ['breakaway', 'K = 10', 'K = 40', 'K = 70']
plt.figure()
for g, c, name in zip(gains, col, names):
    plt.plot(t, tfstep(g, [1, 7, 10, g], t), color=c, linewidth=1.5, label=name)
plt.legend(); plt.xlabel('time (s)'); plt.ylabel('output'); plt.title('From slow to oscillating')
plt.show()
```

![Figure 3](lesson.py_images/cell-010-1.png)

```python
worst = np.max(np.real(P), axis=0)
Kcrit = K[worst > 0][0]
print(f'Kcrit = {Kcrit:.4f}')
```

```text
Kcrit = 70.0500
```

## Check

The computed locus confirms the crossing and the breakaway.

```python
assert abs(Kcrit - 70) < 0.1, 'crossing'
assert abs(np.max(np.real(np.roots([1, 7, 10, 70])))) < 1e-9, 'roots at 70'
assert abs(np.sum(P[:, 99]) + 7) < 1e-9, 'sum of the poles is constant'
print('all checks passed')
```

```text
all checks passed
```

### Answer

They start at the open-loop poles, two of them meet at $-0.88$, turn complex and reach the imaginary axis at $K = 70$: beyond, the loop is unstable.

## Limits

- **The locus shows one parameter**; for two, plot families.
- Zeros of $L$ attract branches: the idea behind the PD and lead controllers.

## Exercises

1. Centroid of the asymptotes?
2. $K$ at the breakaway?
3. Sum of the three poles for any $K$?

### Solutions

```python
print(f'1.  {-7/3:.3f}')
print(f'2.  {Kb:.2f}')
print('3.  -7: when two go right, the third goes left')
```

```text
1.  -2.333
2.  4.06
3.  -7: when two go right, the third goes left
```

## Summary

- Closed-loop poles move with the gain.
- Too much gain: instability.

**Next:** [chapter 13.5](../05-the-pid-controller/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
