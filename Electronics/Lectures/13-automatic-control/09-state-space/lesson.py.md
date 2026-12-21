# 13.9 State space

**Question.** Can we put the poles of an unstable system wherever we like?

**You need:** [chapter 4.10](../../04-poles-zeros-and-frequency-response/10-poles-of-a-circuit-from-its-matrix/lesson.m.md). **You get:** poles as eigenvalues, controllability, state feedback on an inverted pendulum.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $a = g/l$ | gravity over length | 9.81 s⁻² |
| $b$ | friction | 0.5 s⁻¹ |
| poles | wanted | $-4 \pm 4j$ |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left r',
    'box 0,2 2,2 r-Kx',
    'box 2,2 4,2 plant',
    'terminal 5,2 @right x',
    'wire 4,2 5,2',
    'wire 4.5,2 4.5,0.5',
    'box 4.5,0.5 2.5,0.5 K',
    'wire 2.5,0.5 1,0.5',
    'wire 1,0.5 1,1.62',
], 'State feedback: the whole state is fed back')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

$$\dot x = Ax + Bu, \qquad x = \begin{bmatrix}\theta\\ \dot\theta\end{bmatrix}, \quad A = \begin{bmatrix}0 & 1\\ a & -b\end{bmatrix}, \quad B = \begin{bmatrix}0\\1\end{bmatrix} \tag{1}$$

The poles are the eigenvalues of $A$. With $u = -Kx$ they become the eigenvalues of $A - BK$. If the **controllability matrix** $[B\ \ AB]$ has full rank they can be placed anywhere, for instance with Ackermann's formula

$$K = \begin{bmatrix}0 & 1\end{bmatrix} [B\ \ AB]^{-1} \phi(A) \tag{2}$$

where $\phi$ is the wanted characteristic polynomial.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.integrate import solve_ivp

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
a, b = 9.81, 0.5
A = np.array([[0, 1], [a, -b]])
B = np.array([0, 1])
openPoles = np.linalg.eigvals(A)
print('openPoles = [' + ' '.join(f'{p:.4f}' for p in np.real(openPoles)) + ']')
Co = np.column_stack([B, A @ B])
r = np.linalg.matrix_rank(Co)
print(f'r = {r}')
phi = np.real(np.poly([-4 + 4j, -4 - 4j]))
print('phi = [' + ' '.join(f'{p:.4f}' for p in phi) + ']')
K = np.array([0, 1]) @ np.linalg.inv(Co) @ (phi[0]*(A @ A) + phi[1]*A + phi[2]*np.eye(2))
print(f'K = [{K[0]:.4f} {K[1]:.4f}]')
closedPoles = np.linalg.eigvals(A - np.outer(B, K))
print('closedPoles = [' + ' '.join(f'{p.real:.4f}{p.imag:+.4f}j' for p in closedPoles) + ']')
```

```text
openPoles = [2.8921 -3.3921]
r = 2
phi = [1.0000 8.0000 32.0000]
K = [41.8100 7.5000]
closedPoles = [-4.0000+4.0000j -4.0000-4.0000j]
```

### On the nonlinear pendulum

```python
def f(t, x):
    return [x[1], a*np.sin(x[0]) - b*x[1] - (K[0]*x[0] + K[1]*x[1])]

def free(t, x):
    return [x[1], a*np.sin(x[0]) - b*x[1]]

first = solve_ivp(f, (0, 3), [0.8, 0], rtol=1e-8, max_step=0.01)
second = solve_ivp(free, (0, 3), [0.01, 0], rtol=1e-8, max_step=0.01)
t1, x1 = first.t, first.y
t2, x2 = second.t, second.y
plt.figure()
plt.plot(t1, x1[0], color=BLUE, linewidth=2, label='with feedback')
plt.plot(t2, x2[0], color=ORANGE, linewidth=2, label='without')
plt.legend(loc='upper left'); plt.xlabel('time (s)'); plt.ylabel('angle from upright (rad)'); plt.title('Holding the pendulum up')
plt.show()
torque = np.max(np.abs(K[0]*x1[0] + K[1]*x1[1]))
print(f'torque = {torque:.4f}')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
torque = 33.4480
```

## Check

The eigenvalues of $A - BK$ are the wanted ones, and the nonlinear pendulum is held upright.

```python
assert np.max(np.real(openPoles)) > 0, 'unstable'
assert r == 2, 'controllable'
assert np.max(np.abs(np.sort(np.imag(closedPoles)) - np.array([-4, 4]))) < 1e-9 and np.max(np.abs(np.real(closedPoles) + 4)) < 1e-9, 'placed'
assert abs(x1[0, -1]) < 1e-3 and np.max(np.abs(x2[0])) > 1, 'holds'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, if the system is controllable. The price is actuator effort: faster poles need larger gains.

## Limits

- **All states must be measured**, or estimated by an observer (not treated here).
- Designed on the linear model, it works only near the upright position.

## Exercises

1. Gains by hand?
2. Effect of doubling the pole speed on $k_1$?
3. When is a system not controllable?

### Solutions

```python
print(f'1.  k2 = 8 - b = {8 - b:.1f}, k1 = 32 + a = {32 + a:.2f}')
print(f'2.  k1 = {128 + a:.2f}')
print('3.  when some mode is not reached by the input')
```

```text
1.  k2 = 8 - b = 7.5, k1 = 32 + a = 41.81
2.  k1 = 137.81
3.  when some mode is not reached by the input
```

## Summary

- Poles are eigenvalues; feedback moves them.

**Next:** [chapter 13.10](../10-sampling/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
