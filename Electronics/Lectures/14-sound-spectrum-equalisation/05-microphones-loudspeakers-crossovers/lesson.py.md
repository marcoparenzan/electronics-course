# 14.5 Microphones, loudspeakers, crossovers

**Question.** An 8 ohm loudspeaker measures 30 ohms at 50 Hz. Why?

**You need:** [chapter 13.2](../../13-automatic-control/02-modelling-a-dc-motor/lesson.m.md) and [chapter 11.2](../../11-active-filters/02-butterworth-chebyshev-bessel/lesson.m.md). **You get:** the loudspeaker as a circuit, its impedance curve, and a two-way crossover.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_e, L_e$ | voice coil | 6 Ω, 0.5 mH |
| $Bl$ | force factor | 5 Tm |
| $M, C_m, R_m$ | mass, compliance, losses | 10 g, 1 mm/N, 1 Ns/m |
| $f_c$ | crossover | 2500 Hz |

```python
from circuits import schematic

schematic([
    'vsource 0,2 0,0 @left v',
    'resistor 0,2 2,2 R_e',
    'inductor 2,2 4,2 L_e',
    'wire 4,2 8,2',
    'capacitor 4,2 4,0 M',
    'inductor 6,2 6,0 C_m',
    'resistor 8,2 8,0 R_m',
    'wire 0,0 8,0',
], 'The moving part seen from the terminals (values scaled by Bl)')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

A moving coil is a motor (chapter 13.2): the force is $Bl\,i$, the back-EMF $Bl\,v$. The mechanics appear at the terminals as a **parallel resonant circuit**:

$$Z(s) = R_e + sL_e + \frac{(Bl)^2}{sM + R_m + \dfrac{1}{sC_m}} \tag{1}$$

with $C = M/(Bl)^2$, $L = C_m (Bl)^2$, $R = (Bl)^2/R_m$. The resonance is at $f_s = 1/(2\pi\sqrt{MC_m})$. A **dynamic microphone** is the same machine used backwards.

A **crossover** sends low frequencies to the woofer and high ones to the tweeter. The Linkwitz-Riley pair of order 2 is two cascaded first-order filters; with one polarity reversed the two add to a flat magnitude:

$$H_L = \frac{1}{(1+s/\omega_c)^2}, \quad H_H = \frac{(s/\omega_c)^2}{(1+s/\omega_c)^2}, \quad |H_L - H_H| = 1 \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Re, Le, Bl, M, Cm, Rm = 6, 0.5e-3, 5, 0.01, 1e-3, 1
C, L, R = M/Bl**2, Cm*Bl**2, Bl**2/Rm
f = np.logspace(1, np.log10(20000), 600)
s = 1j*2*np.pi*f
Z = Re + s*Le + Bl**2/(s*M + Rm + 1/(s*Cm))
c = circuit_ac(['I1 0 a ac(1,0)', 'R1 a b 6', 'L1 b c 0.5m', f'C2 c 0 {C:.9g}', f'L2 c 0 {L:.9g}', f'R2 c 0 {R:.9g}'], f)
Zc = c.v['a']
```

```python
plt.figure()
plt.loglog(f, np.abs(Z), color=BLUE, linewidth=2); plt.xlabel('frequency (Hz)'); plt.ylabel('impedance (ohm)'); plt.title('Impedance of the loudspeaker')
plt.show()
low = f < 200
i = np.argmax(np.abs(Z[low]))
resonance = [f[low][i], np.abs(Z[low])[i]]
print(f'resonance = [{resonance[0]:.4f} {resonance[1]:.4f}]')
predicted = 1/(2*np.pi*np.sqrt(M*Cm))
print(f'predicted = {predicted:.4f}')
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
resonance = [50.1054 30.9921]
predicted = 50.3292
```

### The crossover

```python
wc = 2*np.pi*2500
HL = 1/(1 + s/wc)**2
HH = (s/wc)**2/(1 + s/wc)**2
plt.figure()
plt.semilogx(f, 20*np.log10(np.abs(HL)), color=BLUE, linewidth=2, label='woofer')
plt.semilogx(f, 20*np.log10(np.abs(HH)), color=ORANGE, linewidth=2, label='tweeter')
plt.semilogx(f, 20*np.log10(np.abs(HL - HH)), 'k', label='difference')
plt.semilogx(f, 20*np.log10(np.abs(HL + HH) + 1e-6), '--', color=GRAY, label='sum')
plt.ylim(-40, 5); plt.legend(loc='lower left'); plt.xlabel('frequency (Hz)'); plt.ylabel('dB'); plt.title('Linkwitz-Riley, order 2')
plt.show()
```

![Figure 3](lesson.py_images/cell-009-1.png)

## Check

The circuit and formula (1) agree; the peak is at $f_s$; with inverted polarity the crossover sums flat, without it it has a hole.

```python
assert np.max(np.abs(Zc - Z)/np.abs(Z)) < 1e-6, '(1)'
assert abs(resonance[0]/predicted - 1) < 0.02, 'resonance'
assert np.max(np.abs(np.abs(HL - HH) - 1)) < 1e-12, '(2)'
assert np.min(np.abs(HL + HH)) < 0.01, 'hole'
print('all checks passed')
```

```text
all checks passed
```

### Answer

At resonance the cone moves most, generates the largest back-EMF and draws little current. The nominal 8 Ω is a label, not a constant.

## Limits

- **A passive crossover** designed for 8 Ω resistive is disturbed by this curve.
- The enclosure changes the resonance; not modelled here.

## Exercises

1. Impedance at DC?
2. Effect of doubling the moving mass on $f_s$?
3. Power into 6 Ω with 10 V rms?

### Solutions

```python
print(f'1.  {Re:d} ohm')
print(f'2.  down to {predicted/np.sqrt(2):.1f} Hz')
print(f'3.  {100/6:.1f} W')
```

```text
1.  6 ohm
2.  down to 35.6 Hz
3.  16.7 W
```

## Summary

- Mechanics shows up as a resonant circuit.

**Next:** [chapter 14.6](../06-tone-controls/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
