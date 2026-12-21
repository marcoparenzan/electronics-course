# 9.5 The Nyquist criterion

**Question.** Can we tell whether the closed loop is stable from the frequency response of the loop alone, without finding any pole?

**You need:** [chapter 9.4](../04-loop-gain-when-feedback-oscillates/lesson.m.md) and [chapter 3.1](../../03-complex-numbers-and-alternating-current/01-complex-numbers-as-rotations/lesson.m.md). **You get:** the Nyquist plot and counting encirclements of $-1$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(j\omega)$ | loop gain | $K/(1+j\omega)^3$ |
| $N$ | encirclements of $-1$ | |
| $Z, P$ | closed-loop and open-loop poles on the right | |

## Equations

Draw $L(j\omega)$ in the complex plane for $\omega$ from $-\infty$ to $\infty$. Count how many times the curve turns **clockwise** around the point $-1$: that is $N$. Then

$$Z = N + P \tag{1}$$

For a loop that is stable by itself ($P = 0$): **stable if and only if the curve does not encircle $-1$**.

Why: $1 + L(s) = \prod(s - z_k)/\prod(s - p_k)$. As $s$ goes around the whole right half plane, every factor whose root is inside turns once; the net turns of $1+L$ around 0, that is of $L$ around $-1$, count zeros minus poles inside.

The count can be computed: add the small changes of angle of $1 + L$ along the path.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
w = np.tan(np.linspace(-np.pi/2 + 1e-4, np.pi/2 - 1e-4, 4001))      # the whole axis

def L(K):
    return K / (1 + 1j*w)**3

def turns(L):
    F = 1 + np.append(L, L[0])
    return -int(np.round(np.sum(np.angle(F[1:]/F[:-1]))/(2*np.pi)))     # clockwise turns
```

```python
plt.figure()
Ks = [4, 8, 16]
col = [BLUE, GRAY, ORANGE]
for K, c in zip(Ks, col):
    z = L(K)
    plt.plot(np.real(z), np.imag(z), color=c, linewidth=2, label=f'K = {K}')
plt.plot(-1, 0, 'kx', markersize=12); plt.axis('equal')
plt.legend(); plt.xlabel('real part'); plt.ylabel('imaginary part'); plt.title('At K = 8 the curve goes through -1')
plt.show()
```

![Figure 1](lesson.py_images/cell-006-1.png)

```python
for K in [2, 4, 16, 40]:
    N = turns(L(K))
    Z = int(np.sum(np.real(np.roots([1, 3, 3, 1 + K])) > 0))
    print(f'K = {K:2d}:  encirclements {N:d},  poles on the right {Z:d}')
```

```text
K =  2:  encirclements 0,  poles on the right 0
K =  4:  encirclements 0,  poles on the right 0
K = 16:  encirclements 2,  poles on the right 2
K = 40:  encirclements 2,  poles on the right 2
```

## Check

(1) for many gains, and the crossing of the negative real axis at $-K/8$.

```python
for K in [0.5, 2, 6, 7.9, 8.1, 12, 30, 100]:
    assert turns(L(K)) == np.sum(np.real(np.roots([1, 3, 3, 1 + K])) > 0), '(1)'
z = 8 / (1 + 1j*np.sqrt(3))**3
assert abs(z + 1) < 1e-12, 'crossing'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes: the loop is stable as long as the curve of $L(j\omega)$ leaves $-1$ outside. Here it passes through $-1$ at $K = 8$ and above that circles it twice.

## Limits

- **It needs $P$**: an unstable open loop must be encircled the right number of times.
- **Poles on the axis** (integrators) need a small detour in the path.
- It is its great strength that a **measured** response is enough, delays included.

## Exercises

1. Where does $L(0)$ lie?
2. Where does the curve cross the negative real axis for $K = 4$?
3. With a delay $e^{-s}$ and one pole, is the loop with $K = 0.5$ stable?

### Solutions

```python
print(f'1.  at K on the positive real axis\n2.  at {-4/8:.2f}')
print('3.  yes: |L| <= 0.5, the curve can never reach -1')
```

```text
1.  at K on the positive real axis
2.  at -0.50
3.  yes: |L| <= 0.5, the curve can never reach -1
```

## Summary

- $Z = N + P$.
- Stability margin is the distance from $-1$.

**Next:** [chapter 9.6](../06-gain-margin-and-phase-margin/lesson.m.md) measures that distance.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
