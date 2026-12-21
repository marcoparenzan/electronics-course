# 13.7 Lead and lag design on Bode

**Question.** How do we get 50 degrees of phase margin without giving up gain at low frequency?

**You need:** [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md). **You get:** a lead compensator and a lag compensator for the same loop.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s(s+1))$ |
| $K$ | gain required by the ramp error | 10 |
| $PM$ | wanted phase margin | at least 45° |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left r',
    'box 0,2 2,2 r-y',
    'box 2,2 4,2 K C(s)',
    'box 4,2 6,2 G(s)',
    'wire 6,2 8,2',
    'terminal 8,2 @right y',
    'wire 7,2 7,0.5',
    'wire 7,0.5 1,0.5',
    'wire 1,0.5 1,1.62',
], 'Compensator in series with the plant')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

With $C = 1$ the loop $K/(s(s+1))$ crosses 0 dB near 3 rad/s with little phase margin.

**Lead**: add phase at crossover.

$$C(s) = \frac{1 + s/z}{1 + s/p}, \quad \alpha = \frac pz = \frac{1+\sin\phi_m}{1-\sin\phi_m}, \quad \omega_m = \sqrt{zp} \tag{1}$$

Choose $\phi_m$ = missing margin plus a few degrees; place $\omega_m$ where $|KG| = 1/\sqrt\alpha$: that becomes the new crossover.

**Lag**: instead, lower the gain so that the loop crosses where the plant still has enough phase:

$$C(s) = \frac{1 + s/z}{1 + \beta s/z}, \qquad \beta = |KG(j\omega_c)|, \quad z = \omega_c/10 \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.linalg import expm
from scipy.optimize import brentq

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
K = 10

def G(s):
    return K/(s*(s + 1))

def wco(L):
    return brentq(lambda w: abs(L(1j*w)) - 1, 0.01, 100)

def pm(L):
    return 180 + np.angle(L(1j*wco(L)))*180/np.pi

before = [wco(G), pm(G)]
print(f'before = [{before[0]:.4f} {before[1]:.4f}]')
```

```text
before = [3.0842 17.9642]
```

```python
# lead
phi = (50 - pm(G) + 8)*np.pi/180
alpha = (1 + np.sin(phi))/(1 - np.sin(phi))
print(f'alpha = {alpha:.4f}')
wm = brentq(lambda w: abs(G(1j*w)) - 1/np.sqrt(alpha), 0.1, 100)
z, p = wm/np.sqrt(alpha), wm*np.sqrt(alpha)

def Llead(s):
    return G(s)*(1 + s/z)/(1 + s/p)

lead = [wco(Llead), pm(Llead)]
print(f'lead = [{lead[0]:.4f} {lead[1]:.4f}]')
# lag: crossover where the plant phase is -125 degrees
wl = np.tan(35*np.pi/180)
beta = abs(G(1j*wl))
zl = wl/10

def Llag(s):
    return G(s)*(1 + s/zl)/(1 + beta*s/zl)

lag = [wco(Llag), pm(Llag)]
print(f'lag = [{lag[0]:.4f} {lag[1]:.4f}]')
```

```text
alpha = 4.6064
lead = [4.5791 52.3547]
lag = [0.7028 49.6989]
```

```python
w = np.logspace(-3, 2, 600)
s = 1j*w

def ph(h):
    return np.cumsum(np.append(np.angle(h[0]), np.angle(h[1:]/h[:-1])))*180/np.pi

curves = [(G(s), GRAY, 'plain'), (Llead(s), BLUE, 'lead'), (Llag(s), ORANGE, 'lag')]
plt.figure(figsize=(6.2, 5.6))
plt.subplot(2, 1, 1)
for h, c, name in curves:
    plt.semilogx(w, 20*np.log10(np.abs(h)), color=c, linewidth=2, label=name)
plt.ylabel('gain (dB)'); plt.title('Loop gain'); plt.legend(loc='lower left')
plt.subplot(2, 1, 2)
for h, c, name in curves:
    plt.semilogx(w, ph(h), color=c, linewidth=2)
plt.ylabel('phase (deg)'); plt.xlabel('rad/s')
plt.show()
```

![Figure 2](lesson.py_images/cell-009-1.png)

### Step responses

```python
t = np.arange(2401)*0.005
y0 = tfstep(K, [1, 1, K], t)
n1 = K*np.array([1/z, 1])
d1 = np.convolve([1, 1, 0], [1/p, 1])
y1 = tfstep(n1, padd(d1, n1), t)
n2 = K*np.array([1/zl, 1])
d2 = np.convolve([1, 1, 0], [beta/zl, 1])
y2 = tfstep(n2, padd(d2, n2), t)
plt.figure()
plt.plot(t, y0, color=GRAY, label='plain')
plt.plot(t, y1, color=BLUE, linewidth=2, label='lead')
plt.plot(t, y2, color=ORANGE, linewidth=2, label='lag')
plt.legend(); plt.xlabel('time (s)'); plt.ylabel('output')
plt.show()
overshoot = [100*(np.max(y) - 1) for y in (y0, y1, y2)]
print('overshoot = [' + ' '.join(f'{x:.4f}' for x in overshoot) + ']')
```

![Figure 3](lesson.py_images/cell-011-1.png)

```text
overshoot = [60.4675 19.8049 22.3282]
```

## Check

Both designs exceed 45° with the same low-frequency gain; the lead is faster, the lag slower.

```python
assert before[1] < 25, 'too little margin'
assert lead[1] > 45 and lag[1] > 45, 'designs'
assert lead[0] > before[0] and lag[0] < before[0], 'speed'
assert overshoot[1] < overshoot[0] - 20 and overshoot[2] < overshoot[0] - 20, 'calmer'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Either add phase at the crossover (lead: faster, more high-frequency gain) or move the crossover down (lag: slower, quieter).

## Limits

- **Lead amplifies noise** by up to $\alpha$.
- The lag leaves a slow tail, from its pole-zero pair.

## Exercises

1. $\alpha$ for 45° of lead?
2. Largest lead from one section?
3. Which controller is a PI similar to?

### Solutions

```python
print(f'1.  {(1 + np.sin(np.pi/4))/(1 - np.sin(np.pi/4)):.2f}')
print('2.  below 90 degrees')
print('3.  to a lag with its pole at zero')
```

```text
1.  5.83
2.  below 90 degrees
3.  to a lag with its pole at zero
```

## Summary

- Lead raises phase, lag lowers gain.

**Next:** [chapter 13.8](../08-a-controller-made-of-op-amps/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
