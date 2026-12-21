# 11.2 Butterworth, Chebyshev, Bessel

**Question.** Three filters of the same order: what does a sharper cut cost?

**You need:** [chapter 11.1](../01-filter-specifications/lesson.m.md). **You get:** the three families, their poles, delay and step response.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $n$ | order | 4 |
| ripple | Chebyshev passband | 1 dB |
| all | corner normalised to | 1 rad/s |

## Equations

**Butterworth**: as flat as possible at DC; poles on a circle.

**Chebyshev**: equal ripple in the passband; with $\epsilon^2 = 10^{A_p/10}-1$, $a = \mathrm{asinh}(1/\epsilon)/n$ and $\theta_k = (2k-1)\pi/2n$, the poles lie on an ellipse:

$$p_k = -\sinh a\,\sin\theta_k + j \cosh a\,\cos\theta_k \tag{1}$$

**Bessel**: as constant a delay as possible. For $n=4$ the denominator is

$$D(s) = s^4 + 10s^3 + 45s^2 + 105s + 105 \tag{2}$$

The **group delay** $\tau(\omega) = -d\angle H/d\omega$ tells how late each frequency arrives. Where it varies, the shape of a pulse is altered.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.optimize import brentq
from scipy.integrate import solve_ivp

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
n = 4
e2 = 10**0.1 - 1
k = np.arange(1, n + 1)
th = (2*k - 1)*np.pi/(2*n)
pB = np.exp(1j*np.pi*(2*k + n - 1)/(2*n))
a = np.arcsinh(1/np.sqrt(e2))/n
pC = -np.sinh(a)*np.sin(th) + 1j*np.cosh(a)*np.cos(th)
dbes = [1, 10, 45, 105, 105]
w3 = brentq(lambda w: abs(105/np.polyval(dbes, 1j*w)) - 1/np.sqrt(2), 1, 4)
print(f'w3 = {w3:.4f}')
pL = np.roots(dbes)/w3
dB, dC, dL = np.real(np.poly(pB)), np.real(np.poly(pC)), np.real(np.poly(pL))
```

```text
w3 = 2.1139
```

```python
plt.figure()
plt.plot(np.real(pB), np.imag(pB), 'o', color=BLUE, label='Butterworth')
plt.plot(np.real(pC), np.imag(pC), 'x', color=ORANGE, label='Chebyshev')
plt.plot(np.real(pL), np.imag(pL), 's', color=GRAY, label='Bessel')
plt.axis('equal'); plt.grid(True); plt.legend(); plt.title('Poles: circle, ellipse, and farther out')
plt.show()
```

![Figure 1](lesson.py_images/cell-006-1.png)

```python
w = np.logspace(-1, 1, 500)
HB = dB[-1]/np.polyval(dB, 1j*w)
HC = dC[-1]/np.polyval(dC, 1j*w)/np.sqrt(1 + e2)
HL = dL[-1]/np.polyval(dL, 1j*w)
curves = [(HB, BLUE, 'Butterworth'), (HC, ORANGE, 'Chebyshev'), (HL, GRAY, 'Bessel')]
plt.figure(figsize=(6.2, 5.6))
plt.subplot(2, 1, 1)
for H, c, name in curves:
    plt.semilogx(w, 20*np.log10(np.abs(H)), color=c, linewidth=2, label=name)
plt.ylim(-60, 5); plt.ylabel('gain (dB)'); plt.title('Gain and group delay'); plt.legend(loc='lower left')

def ph(H):
    return np.cumsum(np.append(np.angle(H[0]), np.angle(H[1:]/H[:-1])))

def gd(H):
    return -np.diff(ph(H))/np.diff(w)

wm = (w[:-1] + w[1:])/2
tB, tC, tL = gd(HB), gd(HC), gd(HL)
plt.subplot(2, 1, 2); plt.semilogx(wm, tB, color=BLUE, linewidth=2)
plt.semilogx(wm, tC, color=ORANGE, linewidth=2); plt.semilogx(wm, tL, color=GRAY, linewidth=2)
plt.ylabel('delay (s)'); plt.xlabel('frequency (rad/s)')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

### The step response

```python
# x' = companion form of the denominator; output = d0 x1
def step4(d):
    sol = solve_ivp(lambda t, x: [x[1], x[2], x[3], 1 - d[4]*x[0] - d[3]*x[1] - d[2]*x[2] - d[1]*x[3]],
                    (0, 20), [0, 0, 0, 0], rtol=1e-8, max_step=0.05)
    return sol.t, d[-1]*sol.y[0]

(t1, yB), (t2, yC), (t3, yL) = step4(dB), step4(dC), step4(dL)
plt.figure()
plt.plot(t1, yB, color=BLUE, linewidth=2, label='Butterworth')
plt.plot(t2, yC, color=ORANGE, linewidth=2, label='Chebyshev')
plt.plot(t3, yL, color=GRAY, linewidth=2, label='Bessel')
plt.legend(loc='lower right'); plt.xlabel('time (s)'); plt.ylabel('output'); plt.title('Step response')
plt.show()
overshoot = [100*(np.max(y) - 1) for y in (yB, yC, yL)]
print('overshoot = [' + ' '.join(f'{x:.4f}' for x in overshoot) + ']')
atten = [-20*np.log10(np.interp(5, w, np.abs(H))) for H in (HB, HC, HL)]
print('atten = [' + ' '.join(f'{x:.4f}' for x in atten) + ']')
```

![Figure 3](lesson.py_images/cell-009-1.png)

```text
overshoot = [10.8273 21.8564 0.8353]
atten = [55.9169 67.7576 41.9202]
```

## Check

Chebyshev cuts hardest and overshoots most; Bessel barely overshoots and cuts least.

```python
assert atten[1] > atten[0] and atten[0] > atten[2], 'selectivity'
assert overshoot[2] < 2 and overshoot[0] > 5 and overshoot[1] > overshoot[0], 'overshoot'
flat = tL[wm < 1]
assert (np.max(flat) - np.min(flat))/flat[0] < 0.05, 'constant delay'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A sharper cut costs ripple, uneven delay and ringing. Choose Chebyshev for rejection, Bessel for pulse shape, Butterworth in between.

## Limits

- **Same order, same parts count**: the difference is only in the values.
- Elliptic filters go further by adding zeros; not treated here.

## Exercises

1. Which pole sets the ringing of the Chebyshev filter?
2. DC gain of an even-order Chebyshev?
3. Which family for an oscilloscope front end?

### Solutions

```python
q = np.abs(pC)/(-2*np.real(pC))
print(f'1.  the pair with Q = {np.max(q):.2f}, closest to the imaginary axis')
print(f'2.  {1/np.sqrt(1 + e2):.3f}, that is -1 dB')
print('3.  Bessel: the pulse shape matters')
```

```text
1.  the pair with Q = 3.56, closest to the imaginary axis
2.  0.891, that is -1 dB
3.  Bessel: the pulse shape matters
```

## Summary

- Butterworth: flat. Chebyshev: steep. Bessel: constant delay.
- Sharpness in frequency is paid in time.

**Next:** [chapter 11.3](../03-sallen-key/lesson.m.md) builds them.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
