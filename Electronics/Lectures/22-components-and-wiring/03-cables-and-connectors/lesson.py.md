# 22.3 Cables and connectors

**Question.** A coaxial cable has a core of 0.85 mm inside a shield of 2.95 mm, with polyethylene between. What is its impedance, how fast does a signal travel in it, and how much does it attenuate at 10 MHz, 100 MHz and 1 GHz? What does a connector add? And how do you join a 75 Ω cable to a 50 Ω one without a reflection?

**You need:** [chapter 19.1](../../19-lines-coupling-and-decoupling/01-when-a-wire-is-a-line/lesson.m.md), [chapter 19.3](../../19-lines-coupling-and-decoupling/03-matching-and-standing-waves/lesson.m.md), [chapter 20.2](../../20-machines-and-magnetics/02-losses-in-a-magnetic-part/lesson.m.md) (skin effect) and [chapter 22.2](../02-wires-gauge-resistance-and-ampacity/lesson.m.md). **You get:** the capacitance, inductance and impedance of a coaxial cable from its geometry, the velocity set by the dielectric, the two losses that grow with frequency (conductor and dielectric), the heating of a poor contact, and the resistive pad that matches two impedances.

## The circuit

A source, a length of coaxial cable and a load, with a connector in series, and a pad between two cables of different impedance.

| Symbol | Meaning | Value |
|---|---|---|
| $d$, $D$ | core diameter, inner diameter of the shield | 0.85 mm, 2.95 mm |
| $\varepsilon_r$, $\tan\delta$ | polyethylene | 2.25, 4×10⁻⁴ |
| $\rho$ | copper | 1.72×10⁻⁸ Ω m |
| $R_c$ | contact resistance of a good / a corroded connector | 5 mΩ / 100 mΩ |
| pad | 75 Ω cable to 50 Ω cable | |

The geometry and the loss tangent are **chosen for the lesson** (close to a common 50 Ω cable, not the figures of a catalogue); real cables also have a braided shield, a stranded core and a rougher surface, and lose more.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,7 V',
    'resistor 0,7 4,7 Z0 (cable)',
    'resistor 4,7 8,7 R_c (connector)',
    'resistor 8,7 8,3 load',
    'wire 0,3 8,3',
    'ground 0,3',
], 'A cable, a connector and a load: the connector is a resistor in series')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Per unit length** of a coaxial line, from the geometry:

$$C' = \frac{2\pi\varepsilon_0\varepsilon_r}{\ln(D/d)},\qquad L' = \frac{\mu_0}{2\pi}\ln\frac{D}{d} \tag{1}$$

$$Z_0 = \sqrt{\frac{L'}{C'}} = \frac{60}{\sqrt{\varepsilon_r}}\ln\frac{D}{d},\qquad v = \frac{1}{\sqrt{L'C'}} = \frac{c}{\sqrt{\varepsilon_r}} \tag{2}$$

The impedance depends on the *ratio* of the diameters, not on the size; the velocity depends only on the dielectric.

**Attenuation.** The conductor loss uses the skin resistance $R_s=\sqrt{\pi f\mu_0\rho}$ on the core and on the shield:

$$R' = \frac{R_s}{\pi}\left(\frac1d + \frac1D\right),\qquad \alpha_c = \frac{R'}{2Z_0}\ \text{(Np/m)} \tag{3}$$

and the dielectric loss, with the loss tangent $\tan\delta$:

$$\alpha_d = \frac{\pi f\sqrt{\varepsilon_r}\tan\delta}{c} \tag{4}$$

$\alpha_c$ grows as $\sqrt f$, $\alpha_d$ as $f$; in decibels, 8.686 times the sum.

**Contact.** A connector of resistance $R_c$ carrying $I$ dissipates $I^2R_c$ and drops $IR_c$, and a corroded contact grows hotter as it does.

**Pad.** To match $Z_1 > Z_2$ with the least loss, a series resistor $R_A$ and a shunt resistor $R_B$ (the L-pad):

$$R_B = Z_2\sqrt{\frac{Z_1}{Z_1 - Z_2}},\qquad R_A = \sqrt{Z_1(Z_1 - Z_2)} \tag{5}$$

so that $R_A + R_B\parallel Z_2 = Z_1$ and $R_B\parallel(R_A+Z_1) = Z_2$: both sides see their own impedance.

## Compute

The cable, the loss at three frequencies, the contact, and the pad.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
c0, mu0, e0 = 299792458.0, 4e-7*np.pi, 8.854e-12
d, D, er, tand, rho = 0.85e-3, 2.95e-3, 2.25, 4e-4, 1.72e-8
Cp = 2*np.pi*e0*er/np.log(D/d); Lp = mu0/(2*np.pi)*np.log(D/d)
Z0 = np.sqrt(Lp/Cp); Z0f = 60/np.sqrt(er)*np.log(D/d); v = 1/np.sqrt(Lp*Cp)
print(f'C = {Cp*1e12:.1f} pF/m, L = {Lp*1e9:.1f} nH/m, Z0 = {Z0:.2f} ohm (formula {Z0f:.2f}), v = {v:.3e} m/s = {v/c0:.3f} c')
ac = lambda f: 8.686*np.sqrt(np.pi*f*mu0*rho)/np.pi*(1/d + 1/D)/(2*Z0)*100
ad = lambda f: 8.686*np.pi*f*np.sqrt(er)*tand/c0*100
for f in (1e7, 1e8, 1e9):
    print(f'{f/1e6:6.0f} MHz: conductor {ac(f):6.2f} dB/100 m, dielectric {ad(f):5.2f} dB/100 m, total {ac(f) + ad(f):6.2f} dB/100 m')
Rc1, Rc2, I = 0.005, 0.1, 10.0
print(f'contact at {I:g} A: good {I**2*Rc1:.2f} W ({1e3*I*Rc1:.0f} mV), corroded {I**2*Rc2:.1f} W ({1e3*I*Rc2:.0f} mV): ratio {Rc2/Rc1:.0f}')
Z1, Z2 = 75.0, 50.0
RB = Z2*np.sqrt(Z1/(Z1 - Z2)); RA = np.sqrt(Z1*(Z1 - Z2))
Zin1 = RA + RB*Z2/(RB + Z2); Zin2 = RB*(RA + Z1)/(RB + RA + Z1)
Vs = 2.0; Ipad = Vs/(Z1 + Zin1)
Pload = (Ipad*RB*Z2/(RB + Z2))**2/Z2; Pav = Vs**2/(4*Z1)
loss = 10*np.log10(Pav/Pload)
G = (Z1 - Z2)/(Z1 + Z2)
print(f'pad {Z1:g} -> {Z2:g} ohm: RA = {RA:.2f}, RB = {RB:.2f}; from the 75 side {Zin1:.2f} ohm, from the 50 side {Zin2:.2f} ohm; loss {loss:.2f} dB')
print(f'without the pad: |Gamma| = {G:.3f} (VSWR {(1 + G)/(1 - G):.2f}), return loss {-20*np.log10(G):.1f} dB')
f = np.logspace(6, 10, 100)
plt.figure()
plt.loglog(f, ac(f), color=BLUE, linewidth=2)
plt.loglog(f, ad(f), color=ORANGE, linewidth=2)
plt.loglog(f, ac(f) + ad(f), color=GRAY, linewidth=1.5)
plt.xlabel('frequency (Hz)'); plt.ylabel('attenuation (dB / 100 m)'); plt.title('The conductor loss goes as sqrt(f), the dielectric as f'); plt.legend(['conductor', 'dielectric', 'total'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
C = 100.6 pF/m, L = 248.9 nH/m, Z0 = 49.74 ohm (formula 49.77), v = 1.999e+08 m/s = 0.667 c
    10 MHz: conductor   3.47 dB/100 m, dielectric  0.05 dB/100 m, total   3.53 dB/100 m
   100 MHz: conductor  10.98 dB/100 m, dielectric  0.55 dB/100 m, total  11.52 dB/100 m
  1000 MHz: conductor  34.71 dB/100 m, dielectric  5.46 dB/100 m, total  40.17 dB/100 m
contact at 10 A: good 0.50 W (50 mV), corroded 10.0 W (1000 mV): ratio 20
pad 75 -> 50 ohm: RA = 43.30, RB = 86.60; from the 75 side 75.00 ohm, from the 50 side 50.00 ohm; loss 5.72 dB
without the pad: |Gamma| = 0.200 (VSWR 1.50), return loss 14.0 dB
```

The cable has $Z_0 = 49.7$ Ω (the handbook "50 Ω"), 100.6 pF and 249 nH per metre, and carries the signal at 0.667 of the speed of light, 20 cm per nanosecond. It loses 3.5 dB per 100 m at 10 MHz, 11.5 dB at 100 MHz and 40 dB at 1 GHz: at 10 MHz almost all of it is the conductor (3.47 against 0.05), at 1 GHz the dielectric is 5.5 dB and the conductor 35 dB, and the line of the dielectric climbs faster and would pass the conductor only near 40 GHz. A good contact carrying 10 A dissipates 0.5 W and drops 50 mV; a corroded one, 20 times worse, dissipates 10 W and drops a full volt, and is the point where a connector burns. The pad from 75 to 50 Ω has $R_A = 43.3$ Ω and $R_B = 86.6$ Ω, each side sees its own impedance, and it costs 5.7 dB: the price of removing a reflection of 20 % (|Γ| = 0.2, VSWR 1.5) that would otherwise return to the source.

## Check

```python
assert abs(Z0/Z0f - 1) < 1e-3 and abs(Z0 - 49.77) < 0.1, 'Z0'
assert abs(v/c0*np.sqrt(er) - 1) < 1e-3, 'velocity'
assert abs(ac(4e8)/ac(1e8) - 2) < 1e-9 and abs(ad(4e8)/ad(1e8) - 4) < 1e-9, 'sqrt(f) and f'
assert abs(ac(1e8) + ad(1e8) - 11.5) < 0.1 and ad(1e11) > ac(1e11), 'sum and crossing'
assert abs(Zin1 - Z1) < 1e-9 and abs(Zin2 - Z2) < 1e-9, 'the pad is matched on both sides'
assert abs(loss - 5.72) < 0.02 and abs(RA - 43.30) < 0.01 and abs(RB - 86.60) < 0.01, 'minimum-loss pad'
assert abs(I**2*Rc2/(I**2*Rc1) - 20) < 1e-9, 'contact heating'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A coaxial cable is a line whose impedance depends on the ratio of its diameters and whose speed depends on its dielectric: 49.7 Ω and 0.667 c for this one. Its loss has two parts that grow with frequency, the conductor as $\sqrt f$ (skin effect) and the dielectric as $f$; at 1 GHz it loses 40 dB per 100 m. The connector is a resistance in series: negligible when good, a heater when corroded. Two cables of different impedance are joined without reflection by an L-pad, at the price of its attenuation (5.7 dB from 75 to 50 Ω); a quarter-wave section or a transformer (chapter 19.3) does it without the loss, but only over a band.

## Limits

- The formulas hold for a smooth solid core and shield. Braided shields and stranded cores have a longer current path and lose 20 to 50 % more at high frequency.
- The dielectric constant and the loss tangent change with frequency and temperature; the values of the lesson are those of a good polyethylene at room temperature.
- Above a limit frequency (a few GHz for this size) the cable carries higher modes and is no longer a simple line.
- The contact values are illustrations; a real contact's resistance depends on force, plating and age, and rises with each cycle of use.
- A twisted pair, a flat cable and a coaxial cable are three geometries of the same idea: a conductor and its return, close, with the field between them; the pair has a lower $f$ limit and a worse screening.

## Exercises

1. What is $Z_0$ of a cable with $D/d = 3.5$ and $\varepsilon_r = 2.25$? And with air ($\varepsilon_r = 1$)?
2. How long, in nanoseconds, is the delay of 10 m of this cable? How long is a quarter of a wavelength at 100 MHz?
3. A pad has to match 200 Ω to 50 Ω. What are $R_A$, $R_B$ and the loss?

### Solutions

1. $Z_0 = 60/1.5\cdot\ln 3.5 = 50.1$ Ω; in air $Z_0 = 60\ln 3.5 = 75.2$ Ω: the dielectric lowers the impedance by $\sqrt{\varepsilon_r}$.
2. $v = 2.0\cdot10^8$ m/s: 10 m take 50 ns; $\lambda = v/f = 2$ m, a quarter is 0.5 m.
3. $R_B = 50\sqrt{200/150} = 57.7$ Ω, $R_A = \sqrt{200\cdot150} = 173.2$ Ω; the loss is 11.4 dB.
