# 7.8 Noise

**Question.** How small a signal can the stage of chapter 7.2 distinguish from its own noise?

**You need:** [chapter 7.2](../02-common-emitter/lesson.m.md) and [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md). **You get:** thermal and shot noise, noise densities, how they add, and signal-to-noise ratio.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_s$ | source | 600 Ω |
| $r_b$ | base resistance | 100 Ω |
| $I_C, \beta$ | | 1.36 mA, 150 |
| $B$ | bandwidth | 20 kHz |

## Equations

A resistor at temperature $T$ has a noise voltage, a conducting junction a noise current, each with a flat density (per hertz):

$$e_n^2 = 4kTR \;\;[\mathrm{V^2/Hz}], \qquad i_n^2 = 2qI \;\;[\mathrm{A^2/Hz}] \tag{1}$$

Independent sources add in **power**. Referred to the input of the common emitter:

$$e_{in}^2 = 4kT(R_s + r_b) + 2qI_C\left(\frac{1}{g_m}\right)^2 + 2qI_B (R_s + r_b)^2 \tag{2}$$

The rms value over bandwidth $B$ is $\sqrt{e^2 B}$. Through a low-pass $RC$ the total noise of a resistor is $\sqrt{kT/C}$, whatever the resistance. The **noise figure** compares (2) with the source alone.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.signal import lfilter

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
k, q, T = 1.380649e-23, 1.602176634e-19, 300
Rs, rb, IC, B = 600, 100, 1.36e-3, 20e3
gm = IC / Vt
parts = [4*k*T*Rs, 4*k*T*rb, 2*q*IC/gm**2, 2*q*IC/150*(Rs + rb)**2]
names = ['source resistance', 'base resistance', 'collector shot', 'base shot']
for name, p in zip(names, parts):
    print(f'{name:<18} {1e9*np.sqrt(p):.2f} nV/rtHz')
total = np.sqrt(sum(parts))
NF = 10*np.log10(sum(parts)/parts[0])
print(f'total {1e9*total:.2f} nV/rtHz, {1e6*total*np.sqrt(B):.2f} uV rms in 20 kHz, noise figure {NF:.1f} dB')
```

```text
source resistance  3.15 nV/rtHz
base resistance    1.29 nV/rtHz
collector shot     0.40 nV/rtHz
base shot          1.19 nV/rtHz
total 3.63 nV/rtHz, 0.51 uV rms in 20 kHz, noise figure 1.2 dB
```

```python
I = np.logspace(-6, -1.5, 200)
g = I / Vt
e = np.sqrt(4*k*T*(Rs + rb) + 2*q*I/g**2 + 2*q*I/150*(Rs + rb)**2)
plt.figure()
plt.loglog(1e3*I, 1e9*e, color=BLUE, linewidth=2)
plt.xlabel('collector current (mA)'); plt.ylabel('input noise (nV per root hertz)'); plt.title('There is a best current')
plt.show()
j = np.argmin(e)
print(f'least noise at {1e3*I[j]:.2f} mA')
```

![Figure 1](lesson.py_images/cell-006-1.png)

```text
least noise at 0.44 mA
```

### Noise you can see: a resistor and a capacitor

Sample white noise of density (1), filter it through 10 kΩ and 1 nF with the companion model of chapter 2.7, and compare with $\sqrt{kT/C}$.

```python
R, C = 10e3, 1e-9
h = R*C/50
N = 400000
np.random.seed(2)
sigma = np.sqrt(4*k*T*R/(2*h))                 # density times the bandwidth 1/(2h)
x = sigma * np.random.randn(N)
a = R*C/(R*C + h)
y = lfilter([1 - a], [1, -a], x)               # backward Euler for the RC
print(f'simulated {1e6*np.std(y):.3f} uV, sqrt(kT/C) = {1e6*np.sqrt(k*T/C):.3f} uV')
plt.figure()
plt.plot(1e6*h*np.arange(1000), 1e6*y[:1000], color=BLUE)
plt.xlabel('time (us)'); plt.ylabel('uV'); plt.title('Thermal noise on a capacitor')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
simulated 2.029 uV, sqrt(kT/C) = 2.035 uV
```

## Check

The simulation against $\sqrt{kT/C}$; the optimum current against its formula $I = V_t\sqrt{\beta}/(R_s+r_b)$.

```python
assert abs(np.std(y)/np.sqrt(k*T/C) - 1) < 0.05, 'kT/C'
assert abs(I[j]/(Vt*np.sqrt(150)/(Rs + rb)) - 1) < 0.05, 'optimum'
print('all checks passed')
```

```text
all checks passed
```

### Answer

About half a microvolt rms in the audio band: signals of a few microvolts are at the limit. The source itself is the largest contribution.

## Limits

- **Flicker (1/f) noise** dominates at low frequencies and is not included.
- **The base resistance** is a parameter of the device to choose.
- Interference picked up from outside is often larger than any of this.

## Exercises

1. Noise density of 50 Ω?
2. Two independent noises of 3 and 4 nV/√Hz together?
3. SNR for a 1 mV rms signal here?

### Solutions

```python
print(f'1.  {1e9*np.sqrt(4*k*T*50):.2f} nV/rtHz')
print(f'2.  {np.linalg.norm([3, 4]):g} nV/rtHz')
print(f'3.  {20*np.log10(1e-3/(total*np.sqrt(B))):.0f} dB')
```

```text
1.  0.91 nV/rtHz
2.  5 nV/rtHz
3.  66 dB
```

## Summary

- $4kTR$ and $2qI$; powers add.
- There is a best bias current for a given source.

**End of part 7.** Part 8 asks how fast.

**Next:** part 8, frequency limits.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
