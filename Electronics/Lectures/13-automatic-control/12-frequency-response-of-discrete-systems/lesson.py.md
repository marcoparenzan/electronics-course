# 13.12 Frequency response of discrete systems

**Question.** How much phase margin does sampling take away?

**You need:** [chapter 9.5](../../09-feedback-and-stability/05-the-nyquist-criterion/lesson.m.md) and [chapter 13.11](../11-discretisation/lesson.m.md). **You get:** Bode and Nyquist on the unit circle, and the delay of the hold.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(s)$ | continuous loop | $K/s$, $K = 10$ |
| $T$ | sampling period | 10 to 250 ms |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left r',
    'box 0,2 2,2 r-y',
    'box 2,2 4,2 hold',
    'box 4,2 6,2 K/s',
    'wire 6,2 8,2',
    'terminal 8,2 @right y',
    'wire 7,2 7,0.5',
    'wire 7,0.5 1,0.5',
    'wire 1,0.5 1,1.62',
], 'Digital loop: sampler and hold before an integrator')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The response of a discrete system is its transfer function on the unit circle, $z = e^{j\omega T}$, periodic with period $2\pi/T$. An integrator with a zero-order hold is $L(z) = KT/(z-1)$, and

$$L(e^{j\omega T}) = \frac{KT}{2\sin(\omega T/2)}\; e^{-j(\pi/2 + \omega T/2)} \tag{1}$$

Compared with $K/(j\omega)$, the phase has an extra $-\omega T/2$: **the hold behaves as a delay of half a period**. The closed-loop pole is $z = 1 - KT$, stable for

$$KT < 2 \tag{2}$$

On the Nyquist plane (1) is a vertical line at $-KT/2$, so (2) says that the line passes to the right of $-1$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
K = 10
Ts = np.array([0.01, 0.05, 0.15, 0.25])
wc = np.array([2/T*np.arcsin(min(K*T/2, 1)) for T in Ts])
PM = 90 - wc*Ts/2*180/np.pi
pole = 1 - K*Ts
table = np.array([Ts, wc, PM, pole])
print(table)
```

```text
[[ 1.00000000e-02  5.00000000e-02  1.50000000e-01  2.50000000e-01]
 [ 1.00041714e+01  1.01072102e+01  1.13074944e+01  1.25663706e+01]
 [ 8.71340160e+01  7.55224878e+01  4.14096221e+01  0.00000000e+00]
 [ 9.00000000e-01  5.00000000e-01 -5.00000000e-01 -1.50000000e+00]]
```

```python
w = np.logspace(0, np.log10(300), 500)
col = [BLUE, ORANGE]
plt.figure(figsize=(6.2, 5.6))
plt.subplot(2, 1, 1); plt.semilogx(w, 20*np.log10(np.abs(K/(1j*w))), color=GRAY, linewidth=2, label='continuous')
for m, name in zip(range(2), ['T = 50 ms', 'T = 150 ms']):
    T = Ts[m + 1]
    v = w[w < np.pi/T]
    plt.semilogx(v, 20*np.log10(np.abs(K*T/(np.exp(1j*v*T) - 1))), color=col[m], linewidth=2, label=name)
plt.ylabel('gain (dB)'); plt.title('Bode, up to half the sampling frequency'); plt.legend(loc='lower left')
plt.subplot(2, 1, 2); plt.semilogx(w, -90*np.ones(len(w)), color=GRAY, linewidth=2)
for m in range(2):
    T = Ts[m + 1]
    v = w[w < np.pi/T]
    plt.semilogx(v, -90 - v*T/2*180/np.pi, color=col[m], linewidth=2)
plt.ylabel('phase (deg)'); plt.xlabel('rad/s')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

### Nyquist and time

```python
th = np.linspace(0.15, 2*np.pi - 0.15, 600)
names = ['50 ms', '150 ms', '250 ms']
plt.figure()
for m, name in zip(range(1, 4), names):
    H = K*Ts[m]/(np.exp(1j*th) - 1)
    plt.plot(np.real(H), np.imag(H), linewidth=2, label=name)
plt.plot(-1, 0, 'x', color='k'); plt.xlim(-2, 0.5); plt.ylim(-3, 3); plt.xlabel('real'); plt.ylabel('imaginary'); plt.legend(); plt.title('Nyquist: the point -1')
plt.show()
plt.figure()
for m, name in zip(range(1, 4), names):
    y, seq = 0.0, []
    for k in range(15):
        seq.append(y)
        y = y + K*Ts[m]*(1 - y)
    plt.plot(np.arange(15)*Ts[m], seq, 'o-', label=name)
plt.legend(); plt.xlabel('time (s)'); plt.ylabel('output'); plt.ylim(-2, 4)
plt.show()
last = seq[14]
print(f'last = {last:.4f}')
```

![Figure 3](lesson.py_images/cell-009-1.png)

![Figure 4](lesson.py_images/cell-009-2.png)

```text
last = -290.9293
```

## Check

The formula matches the direct evaluation, and the loop with $KT = 2.5$ diverges.

```python
v, T = 3.7, 0.05
assert abs(K*T/(np.exp(1j*v*T) - 1) - K*T/(2*np.sin(v*T/2))*np.exp(-1j*(np.pi/2 + v*T/2))) < 1e-12, '(1)'
assert np.all(PM[:3] > 0) and abs(pole[3]) > 1 and abs(last) > 10, '(2)'
assert abs(PM[0] - 87.13) < 0.1, 'margin'
print('all checks passed')
```

```text
all checks passed
```

### Answer

About $\omega_cT/2$ radians. With crossover at a twentieth of the sampling frequency it is 9°; near half of it nothing is left.

## Limits

- **Computation delay** adds a further $-\omega\tau$, often a whole period.
- Rule of thumb: sample at least 10 to 20 times the bandwidth.

## Exercises

1. Phase lost at $\omega_c = 100$ rad/s with $T$ = 1 ms?
2. Largest $T$ for stability with $K = 10$?
3. $T$ for a deadbeat response?

### Solutions

```python
print(f'1.  {100*1e-3/2*180/np.pi:.1f} degrees')
print(f'2.  {2/K:.2f} s')
print(f'3.  {1/K:.2f} s: the pole is at z = 0')
```

```text
1.  2.9 degrees
2.  0.20 s
3.  0.10 s: the pole is at z = 0
```

## Summary

- Unit circle instead of imaginary axis.
- The hold costs phase.

**Next:** [chapter 13.13](../13-digital-control/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
