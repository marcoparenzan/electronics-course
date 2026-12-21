# 13.11 Discretisation

**Question.** How does a differential equation become a difference equation, and can the method make a stable system unstable?

**You need:** [chapter 13.10](../10-sampling/lesson.m.md). **You get:** forward and backward Euler, Tustin, zero-order hold, in the z plane.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $H(s)$ | $\omega_n^2/(s^2+2\zeta\omega_ns+\omega_n^2)$ | $\omega_n = 10$, $\zeta = 0.1$ |
| $T$ | step | 50 ms |

## Equations

$z = e^{sT}$ is the exact relation between a continuous pole $s$ and the pole $z$ of its samples. The other methods approximate it:

$$\text{forward: } z = 1 + sT, \quad \text{backward: } z = \frac{1}{1-sT}, \quad \text{Tustin: } z = \frac{1+sT/2}{1-sT/2} \tag{1}$$

A discrete system is stable when **all poles are inside the unit circle**. Backward and Tustin map the whole left half plane inside it; forward Euler does not: a pole $p$ needs $|1+pT| < 1$.

**Zero-order hold**: exact for an input constant over each step,

$$x_{k+1} = e^{AT}x_k + \left(\int_0^T e^{A\tau}d\tau\right)B\,u_k \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.linalg import expm
from scipy.signal import lfilter

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
wn, z, T = 10, 0.1, 0.05
W, D = wn**2*T**2, 2*z*wn*T
s = np.roots([1, 2*z*wn, wn**2])
print('s = [' + ' '.join(f'{p.real:.4f}{p.imag:+.4f}j' for p in s) + ']')
af, bf = [1, D - 2, 1 - D + W], [0, 0, W]
ab, bb = [1 + D + W, -2 - D, 1], [W, 0, 0]
at_, bt = [4 + 2*D + W, -8 + 2*W, 4 - 2*D + W], [W, 2*W, W]
M = expm(np.array([[0, 1, 0], [-wn**2, -2*z*wn, wn**2], [0, 0, 0]])*T)
Ad, Bd = M[:2, :2], M[:2, 2]
radius = [np.max(np.abs(np.roots(af))), np.max(np.abs(np.roots(ab))), np.max(np.abs(np.roots(at_))), np.max(np.abs(np.linalg.eigvals(Ad)))]
print('radius = [' + ' '.join(f'{x:.4f}' for x in radius) + ']')
```

```text
s = [-1.0000+9.9499j -1.0000-9.9499j]
radius = [1.0724 0.8607 0.9540 0.9512]
```

```python
th = np.linspace(0, 2*np.pi, 200)
plt.figure()
plt.plot(np.cos(th), np.sin(th), color=GRAY, label='unit circle'); plt.axis('equal'); plt.grid(True)
for p, mark, c, name in zip([np.roots(af), np.roots(ab), np.roots(at_), np.linalg.eigvals(Ad)],
                            ['x', 's', '+', 'o'], [ORANGE, GRAY, 'k', BLUE], ['forward', 'backward', 'Tustin', 'ZOH']):
    plt.plot(np.real(p), np.imag(p), mark, color=c, label=name)
plt.legend(); plt.title('The same two poles, four ways')
plt.show()
```

![Figure 1](lesson.py_images/cell-006-1.png)

### Step responses

```python
N = 61
k = np.arange(N)
u = np.ones(N)
yt = lfilter(bt, at_, u)
yb = lfilter(bb, ab, u)
x = np.zeros(2)
yz = np.zeros(N)
for m in range(N):
    yz[m] = x[0]
    x = Ad @ x + Bd
tt = k*T
exact = 1 - np.exp(-z*wn*tt)*(np.cos(wn*np.sqrt(1-z**2)*tt) + z/np.sqrt(1-z**2)*np.sin(wn*np.sqrt(1-z**2)*tt))
plt.figure()
plt.plot(tt, exact, color=GRAY, linewidth=4, label='exact'); plt.plot(tt, yz, 'o', color=BLUE, label='ZOH')
plt.plot(tt, yt, color='k', label='Tustin'); plt.plot(tt, yb, color=ORANGE, linewidth=2, label='backward')
plt.legend(loc='lower right'); plt.xlabel('time (s)'); plt.ylabel('output')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

## Check

Forward Euler is unstable at this step; the zero-order hold gives the exact samples.

```python
assert radius[0] > 1 and all(r < 1 for r in radius[1:]), 'stability'
assert np.max(np.abs(yz - exact)) < 1e-9, '(2)'
assert np.max(np.abs(np.sort(np.imag(np.linalg.eigvals(Ad))) - np.sort(np.imag(np.exp(s*T))))) < 1e-9, 'z = exp(sT)'
assert np.max(np.abs(yt - exact)) < np.max(np.abs(yb - exact)), 'Tustin better than backward'
print('all checks passed')
```

```text
all checks passed
```

### Answer

By replacing the derivative; and yes: forward Euler turns this damped system into a growing one. Backward Euler over-damps, Tustin stays close, zero-order hold is exact for held inputs.

## Limits

- **Tustin warps frequency**: $\omega_d = \frac2T\tan(\omega T/2)$; prewarp if one frequency matters.
- A step of a tenth of the fastest time constant makes all methods similar.

## Exercises

1. Largest forward-Euler step for this system?
2. Where does Tustin send $s = j\infty$?
3. Forward Euler for a pole at $-100$?

### Solutions

```python
print(f'1.  {1e3*2*z/wn:.0f} ms')
print('2.  to z = -1')
print(f'3.  T below {1e3*2/100:.0f} ms')
```

```text
1.  20 ms
2.  to z = -1
3.  T below 20 ms
```

## Summary

- $z = e^{sT}$; methods are approximations of it.
- Check the radius of the poles.

**Next:** [chapter 13.12](../12-frequency-response-of-discrete-systems/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
