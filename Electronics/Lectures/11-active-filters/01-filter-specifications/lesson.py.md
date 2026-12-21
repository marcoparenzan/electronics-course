# 11.1 Filter specifications

**Question.** Pass 1 kHz within 1 dB, attenuate 5 kHz by at least 40 dB. What order is needed?

**You need:** [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md) and [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** from four numbers to an order, poles and second-order sections.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_p, A_p$ | passband edge, allowed loss | 1 kHz, 1 dB |
| $f_s, A_s$ | stopband edge, required attenuation | 5 kHz, 40 dB |

## Equations

A low-pass specification is a mask: the gain must stay above $-A_p$ up to $f_p$ and below $-A_s$ from $f_s$.

A **Butterworth** filter of order $n$ and corner $\omega_c$ has

$$|H(j\omega)|^2 = \frac{1}{1 + (\omega/\omega_c)^{2n}} \tag{1}$$

Imposing the two corners of the mask and eliminating $\omega_c$:

$$n \ge \frac{\log\dfrac{10^{A_s/10}-1}{10^{A_p/10}-1}}{2\log(f_s/f_p)} \tag{2}$$

A **Chebyshev** filter accepts ripple in the passband and needs only

$$n \ge \frac{\mathrm{acosh}\sqrt{\dfrac{10^{A_s/10}-1}{10^{A_p/10}-1}}}{\mathrm{acosh}(f_s/f_p)} \tag{3}$$

The poles of (1) lie equally spaced on a circle of radius $\omega_c$, in the left half plane:

$$p_k = \omega_c\, e^{j\pi(2k+n-1)/2n}, \qquad k = 1 \dots n \tag{4}$$

Each conjugate pair is a **second-order section** with natural frequency $\omega_0 = |p|$ and $Q = |p|/(-2\,\mathrm{Re}\,p)$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
wp, ws, Ap, As = 2*np.pi*1e3, 2*np.pi*5e3, 1, 40
ratio = (10**(As/10) - 1) / (10**(Ap/10) - 1)
nB = np.log10(ratio) / (2*np.log10(ws/wp))
print(f'nB = {nB:.4f}')
nC = np.arccosh(np.sqrt(ratio)) / np.arccosh(ws/wp)
print(f'nC = {nC:.4f}')
print(f'Butterworth needs order {int(np.ceil(nB)):d}, Chebyshev order {int(np.ceil(nC)):d}')
```

```text
nB = 3.2811
nC = 2.6059
Butterworth needs order 4, Chebyshev order 3
```

```python
wp, ws, Ap, As = 2*np.pi*1e3, 2*np.pi*5e3, 1, 40
e2 = 10**(Ap/10) - 1
n = 4
wc = wp * e2**(-1/(2*n))
p = wc * np.exp(1j*np.pi*(2*np.arange(1, n + 1) + n - 1)/(2*n))
w0 = np.abs(p[:2])/(2*np.pi)
print(f'w0 = [{w0[0]:.4f} {w0[1]:.4f}]')
Q = np.abs(p[:2]) / (-2*np.real(p[:2]))
print(f'Q = [{Q[0]:.4f} {Q[1]:.4f}]')
```

```text
w0 = [1184.0040 1184.0040]
Q = [1.3066 0.5412]
```

```python
f = np.logspace(2, 4.3, 400)
s = 1j*2*np.pi*f
H = np.ones(len(s))
for k in range(2):
    w = abs(p[k])
    q = w / (-2*p[k].real)
    H = H * (w**2 / (s**2 + s*w/q + w**2))
plt.figure()
plt.semilogx(f, 20*np.log10(np.abs(H)), color=BLUE, linewidth=2)
plt.semilogx([100, 1000, 1000], [-Ap, -Ap, -60], '--', color=ORANGE)
plt.semilogx([5000, 5000, 20000], [0, -As, -As], '--', color=ORANGE)
plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)'); plt.title('The response stays inside the mask')
plt.show()
```

![Figure 1](lesson.py_images/cell-007-1.png)

## Check

The product of the two sections equals (1), and meets both corners of the mask.

```python
assert np.max(np.abs(np.abs(H) - 1/np.sqrt(1 + (2*np.pi*f/wc)**(2*n)))) < 1e-9, '(1)'

def g(w):
    return -10*np.log10(1 + (w/wc)**(2*n))

atEdges = [g(wp), g(ws)]
print(f'atEdges = [{atEdges[0]:.4f} {atEdges[1]:.4f}]')
assert abs(g(wp) + Ap) < 1e-9 and g(ws) <= -As, 'mask'
print('all checks passed')
```

```text
atEdges = [-1.0000 -50.0494]
all checks passed
```

### Answer

Order 4 with a Butterworth response, order 3 if 1 dB of passband ripple is acceptable.

## Limits

- **The mask says nothing about phase** or step response: chapter 11.2.
- Component tolerances eat the margin: keep some (chapter 11.5).

## Exercises

1. Butterworth order for $A_s = 60$ dB?
2. And if $f_s = 2$ kHz at 40 dB?
3. Why is an odd order built with one first-order section?

### Solutions

```python
def r(As, k):
    return np.log10((10**(As/10) - 1)/(10**(Ap/10) - 1))/(2*np.log10(k))

print(f'1.  n = {int(np.ceil(r(60, 5))):d}')
print(f'2.  n = {int(np.ceil(r(40, 2))):d}')
print('3.  poles come in conjugate pairs, so one of them is left alone, on the real axis')
```

```text
1.  n = 5
2.  n = 8
3.  poles come in conjugate pairs, so one of them is left alone, on the real axis
```

## Summary

- The mask gives the order, the order gives the poles.
- Build as a chain of second-order sections.

**Next:** [chapter 11.2](../02-butterworth-chebyshev-bessel/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
