# 3.8 Real components over frequency

**Question.** A 100 nF capacitor is put next to a chip to short noise to ground. At 100 MHz, does it still behave as a capacitor?

**You need:** [chapter 3.6](../06-resonance-and-q/lesson.m.md) (resonance) and [chapter 3.7](../07-decibels-and-logarithmic-scales/lesson.m.md). **You get:** the models of real capacitors and inductors, and their self-resonance.

## The circuit

| Symbol | Meaning | Typical |
|---|---|---|
| $C$ | the capacitance | 100 nF |
| $ESR$ | series resistance | 20 mΩ |
| $ESL$ | series inductance of leads and body | 1 nH |
| $L$ | the inductance of a coil | 10 µH |
| $C_p$ | capacitance between its turns | 5 pF |
| $R_w$ | resistance of the wire | 0.5 Ω |

These values are typical orders of size; a data sheet gives the real ones.

```python
from circuits import schematic

schematic([
    'capacitor 0,3 2,3 C',
    'resistor 2,3 4,3 ESR',
    'inductor 4,3 6,3 ESL',
], 'A real capacitor')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

```python
schematic([
    'resistor 0,3 2.5,3 R_w',
    'inductor 2.5,3 5,3 L',
    'wire 0,3 0,4.5',
    'capacitor 0,4.5 5,4.5 C_p',
    'wire 5,4.5 5,3',
], 'A real inductor')
```

![Figure 2](lesson.py_images/cell-003-1.svg)

## Equations

### The capacitor

$$Z_c = ESR + j\left(\omega\,ESL - \frac{1}{\omega C}\right) \tag{1}$$

A series resonance (chapter 3.6). Below $f_r = 1/(2\pi\sqrt{ESL\,C})$ it is a capacitor; at $f_r$ it is just $ESR$; above, an **inductor**.

### The inductor

$$Z_L = \frac{(R_w + j\omega L)\,/\,(j\omega C_p)}{R_w + j\omega L + 1/(j\omega C_p)} \tag{2}$$

A parallel resonance near $1/(2\pi\sqrt{LC_p})$: below it an inductor, above it a capacitor.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

C, ESR, ESL = 100e-9, 20e-3, 1e-9
L, Cp, Rw = 10e-6, 5e-12, 0.5
fr_c = 1 / (2 * np.pi * np.sqrt(ESL * C))       # Hz
fr_l = 1 / (2 * np.pi * np.sqrt(L * Cp))        # Hz
print(f'fr_c = {fr_c:.5g} Hz, fr_l = {fr_l:.5g} Hz')
```

```text
fr_c = 1.5915e+07 Hz, fr_l = 2.2508e+07 Hz
```

```python
f = np.logspace(3, 9, 601)
w = 2 * np.pi * f
Zc = ESR + 1j * (w * ESL - 1 / (w * C))                                 # (1)
Zideal = 1 / (1j * w * C)
Zp = 1 / (1j * w * Cp)
ZL = (Rw + 1j * w * L) * Zp / (Rw + 1j * w * L + Zp)                    # (2)

BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure(figsize=(6.2, 7.6))
plt.subplot(2, 1, 1)
plt.loglog(f, np.abs(Zc), color=BLUE, linewidth=2, label='real')
plt.loglog(f, np.abs(Zideal), 'k:', label='ideal')
plt.legend(); plt.ylabel('ohm'); plt.title('Capacitor of 100 nF')
plt.subplot(2, 1, 2)
plt.loglog(f, np.abs(ZL), color=ORANGE, linewidth=2, label='real')
plt.loglog(f, w * L, 'k:', label='ideal')
plt.legend(); plt.ylabel('ohm'); plt.xlabel('frequency (Hz)'); plt.title('Inductor of 10 uH')
plt.show()
```

![Figure 3](lesson.py_images/cell-007-1.png)

```python
z100 = ESR + 1j * (2 * np.pi * 100e6 * ESL - 1 / (2 * np.pi * 100e6 * C))
print(f'at 100 MHz: |Z| = {abs(z100):.3f} ohm, angle {np.angle(z100)*180/np.pi:.0f} degrees')
```

```text
at 100 MHz: |Z| = 0.613 ohm, angle 88 degrees
```

## Check

**First:** the minimum of $\lvert Z_c \rvert$ is at $f_r$ and equals $ESR$. **Second:** the circuit solver on the same models. **Third:** the sign of the angle changes across the resonance.

```python
from circuits import circuit_ac

k = int(np.argmin(np.abs(Zc)))
smallest = abs(Zc[k])
assert abs(f[k] / fr_c - 1) < 0.03 and abs(smallest - ESR) < 0.01 * ESR + 0.01, 'minimum'

r = circuit_ac(['I1 0 a 1', 'C1 a b 100n', 'R1 b c 20m', 'L1 c 0 1n'], f[::20])
assert np.max(np.abs(r.v['a'] - Zc[::20]) / np.abs(Zc[::20])) < 1e-6, 'library'
assert np.angle(Zc[0]) * 180 / np.pi < -85 and np.angle(Zc[-1]) * 180 / np.pi > 85, 'capacitor then inductor'
assert np.angle(ZL[0]) * 180 / np.pi > 0 and np.angle(ZL[-1]) * 180 / np.pi < -80, 'inductor then capacitor'
print('all checks passed')
```

```text
all checks passed
```

### Answer

No. Above 16 MHz this capacitor is an inductor; at 100 MHz its impedance is about 0.6 Ω, angle near +90°. For fast digital noise one uses small capacitors, close to the pins, often several values in parallel, and short traces.

## Limits

- **The values here are a model.** ESR depends on frequency, and the capacitance of many ceramics falls with voltage.
- **Capacitors in parallel can resonate with each other**, giving a peak between their two minima.
- **The board adds its own inductance**, often larger than the part's.

## Exercises

1. A capacitor of 10 µF with ESL 2 nH: self-resonance?
2. What ESL gives $f_r$ = 50 MHz with 100 nF?
3. How large is $\lvert Z_L\rvert$ at its resonance? Compare with $L/(R_w C_p)$. The peak is so narrow that the curve above, with its 100 points per decade, misses its top.

### Solutions

```python
print(f'1.  {1/(2*np.pi*np.sqrt(2e-9*10e-6))/1e6:.2f} MHz')
print(f'2.  {1e9/((2*np.pi*50e6)**2*100e-9):.3f} nH')
wr = 2 * np.pi * fr_l
zp = 1 / (1j * wr * Cp)
at_resonance = abs((Rw + 1j * wr * L) * zp / (Rw + 1j * wr * L + zp))   # (2) exactly at the peak
print(f'3.  {at_resonance/1e6:.2f} Mohm (approximation {L/(Rw*Cp)/1e6:.2f} Mohm)')
```

```text
1.  1.13 MHz
2.  0.101 nH
3.  4.00 Mohm (approximation 4.00 Mohm)
```

## Summary

- A capacitor is a capacitor only below its self-resonance.
- A coil is a coil only below its own.
- Design by the data sheet's impedance curve, not by the label.

**Next:** [chapter 3.9](../09-coupled-inductors-and-transformers/lesson.m.md) lets two coils share their flux.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 3, for the subject. The parasitic values are typical orders of size chosen for this lesson.
