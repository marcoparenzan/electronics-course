# 9.6 Gain margin and phase margin

**Question.** A loop is stable. How far is it from oscillating, and how will its step response look?

**You need:** [chapter 9.5](../05-the-nyquist-criterion/lesson.m.md) and [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** the two margins from a Bode plot and their link with overshoot.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\omega_c$ | crossover, $\lvert L\rvert = 1$ | |
| $\omega_{180}$ | phase $-180°$ | |
| PM, GM | margins | |

## Equations

$$\mathrm{PM} = 180° + \arg L(j\omega_c), \qquad \mathrm{GM} = \frac{1}{\lvert L(j\omega_{180})\rvert} \tag{1}$$

For the loop $L = \dfrac{\omega_0^2}{s(s + 2\zeta\omega_0)}$, the closed loop is the standard second-order system of chapter 4.8, and

$$\mathrm{PM} = \arctan\frac{2\zeta}{\sqrt{\sqrt{1+4\zeta^4} - 2\zeta^2}} \approx 100\,\zeta \ \text{degrees (for } \zeta < 0.6) \tag{2}$$

So a phase margin of 60° means little overshoot, 45° about 23%, 20° a ringing circuit.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
w = np.logspace(-2, 2, 4001)
L = 4 / (1 + 1j*w)**3
ph = np.cumsum(np.append(np.angle(L[0]), np.angle(L[1:]/L[:-1])))*180/np.pi      # unwrapped phase
kc = np.flatnonzero(np.abs(L) < 1)[0]
k180 = np.flatnonzero(ph < -180)[0]
PM = 180 + ph[kc]
GM = 1 / abs(L[k180])
print(f'K = 4: crossover {w[kc]:.2f}, PM {PM:.1f} degrees, GM {GM:.2f} ({20*np.log10(GM):.1f} dB)')
```

```text
K = 4: crossover 1.23, PM 27.1 degrees, GM 2.00 (6.0 dB)
```

```python
plt.figure(figsize=(6.2, 6))
plt.subplot(2, 1, 1); plt.semilogx(w, 20*np.log10(np.abs(L)), color=BLUE, linewidth=2)
plt.semilogx(w, 0*w, ':', color=GRAY); plt.plot(w[k180], -20*np.log10(GM), 'o', color=ORANGE); plt.ylabel('gain (dB)'); plt.title('Margins read from the Bode plot')
plt.subplot(2, 1, 2); plt.semilogx(w, ph, color=BLUE, linewidth=2)
plt.semilogx(w, -180 + 0*w, ':', color=GRAY); plt.plot(w[kc], ph[kc], 'o', color=ORANGE); plt.ylabel('phase (degrees)'); plt.xlabel('angular frequency')
plt.show()
```

![Figure 1](lesson.py_images/cell-006-1.png)

### Margin and overshoot

```python
z = np.arange(2, 37)*0.025
pm = np.arctan(2*z/np.sqrt(np.sqrt(1 + 4*z**4) - 2*z**2))*180/np.pi
overshoot = 100*np.exp(-np.pi*z/np.sqrt(1 - z**2))
plt.figure()
plt.plot(pm, overshoot, color=BLUE, linewidth=2)
plt.xlabel('phase margin (degrees)'); plt.ylabel('overshoot (%)'); plt.title('Second-order loop')
plt.show()
for target in [30, 45, 60]:
    print(f'PM {target:d}: overshoot about {np.interp(target, pm, overshoot):.0f}%')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
PM 30: overshoot about 42%
PM 45: overshoot about 23%
PM 60: overshoot about 9%
```

## Check

The gain margin of the three-pole loop is $8/K = 2$; formula (2) against a numerical crossover.

```python
assert abs(GM/2 - 1) < 0.01, 'GM'
zt = 0.3
H = 1 / (1j*w*(1j*w + 2*zt))
k = np.flatnonzero(np.abs(H) < 1)[0]
num = 180 + np.angle(H[k])*180/np.pi
assert abs(num - np.arctan(2*zt/np.sqrt(np.sqrt(1+4*zt**4) - 2*zt**2))*180/np.pi) < 0.3, '(2)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Its distance is read as a factor in gain (2 here) and as degrees of phase (27°); about 27° predicts a lively overshoot.

## Limits

- **Two margins can both look fine** while the curve passes near $-1$.
- (2) is exact only for the second-order loop.

## Exercises

1. $K$ that gives $\mathrm{GM} = 4$?
2. A delay $T_d$ takes how much phase at $\omega_c$?
3. Largest delay the loop above tolerates?

### Solutions

```python
print(f'1.  K = 2\n2.  omega_c Td radians\n3.  {PM*np.pi/180/w[kc]:.2f} time units')
```

```text
1.  K = 2
2.  omega_c Td radians
3.  0.38 time units
```

## Summary

- PM at crossover, GM at $-180°$.
- Aim for 45° to 60°.

**Next:** [chapter 9.7](../07-compensation/lesson.m.md): how to get the margin.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
