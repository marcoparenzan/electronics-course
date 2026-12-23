# 24.5 Optical fibre and the laser diode

**Question.** Light is guided in a glass thread by total internal reflection: what angle of light does it accept, how far can a link go before the signal is too weak, and how fast can it carry bits before the pulses of a step-index fibre smear into each other? What does the laser diode that feeds it do with temperature, and how is its power held constant?

**You need:** [chapter 24.2](../02-driving-leds/lesson.m.md) (driving an LED) and [chapter 24.3](../03-photoresistors-photodiodes-and-the-transimpedance-amplifier/lesson.m.md) (the receiver). **You get:** the numerical aperture and the acceptance angle, the power budget of a link in decibels, the modal dispersion of a step-index and of a graded-index fibre with the bandwidth it allows, and the light–current curve of a laser diode with its threshold, slope and temperature drift.

## The circuit

A transmitter (LED or laser), a length of fibre with two connectors, and a receiver (a photodiode and the amplifier of chapter 24.3).

| Symbol | Meaning | Glass (multimode) | Plastic (POF) |
|---|---|---|---|
| $n_1$, $n_2$ | core and cladding index | 1.48, 1.46 | 1.49, 1.40 |
| $\alpha$ | attenuation | 3 dB/km | 0.2 dB/m |
| $P_s$ | power coupled into the fibre | −15 dBm | −10 dBm |
| $P_r$ | receiver sensitivity | −32 dBm | −30 dBm |
| connectors, margin | two connectors, ageing and temperature | 2 × 0.5 dB, 3 dB | 2 × 0.5 dB, 3 dB |

Laser diode: $I_{th}$ = 10 mA at 25 °C, slope 0.4 W/A, characteristic temperature $T_0$ = 60 K. All the values are **chosen for the lesson**, near those of a short-range multimode link.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 5 V',
    'wire 0,8 3,8',
    'resistor 3,8 3,3 R',
    'wire 0,3 3,3',
    'ground 0,3',
], 'The transmitter: a source and the resistor that sets the drive')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Guiding.** A ray in the core meets the cladding at an angle larger than the critical one, $\theta_c = \arcsin(n_2/n_1)$, and is reflected without loss. The rays that enter within the **acceptance angle** are guided:

$$\mathrm{NA} = \sqrt{n_1^2 - n_2^2} = \sin\theta_{max} \tag{1}$$

**Budget.** In decibels the losses add: $P_r + M = P_s - \alpha L - N_c\,\ell_c$, so the reach is

$$L_{max} = \frac{P_s - P_r - N_c\,\ell_c - M}{\alpha} \tag{2}$$

**Modal dispersion.** In a step-index fibre the axial ray and the steepest guided ray differ in path by the factor $n_1/n_2$, so a pulse spreads over

$$\Delta t = \frac{L\,n_1}{c}\,\frac{n_1 - n_2}{n_2} \tag{3}$$

A graded-index core, whose index falls from the axis to the cladding, equalises the paths: $\Delta t \approx L n_1\Delta^2/(8c)$ with $\Delta = (n_1 - n_2)/n_1$. The bandwidth is about $0.44/\Delta t$ and a bit rate without return to zero up to about $0.7/\Delta t$.

**Laser diode.** Below the threshold only a weak spontaneous light; above it

$$P = \eta_s\,(I - I_{th}), \qquad I_{th}(T) = I_{th0}\,e^{(T - 25)/T_0} \tag{4}$$

The threshold grows with the temperature and the slope stays: at constant current the power falls, until the laser goes out. A monitor photodiode and a feedback loop raise the current to hold the power.

## Compute

The numerical aperture, the reach of the two links, the dispersion, and the laser curves.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
c = 2.99792458e8
n1 = [1.48, 1.49]; n2 = [1.46, 1.40]; nm = ['glass', 'plastic']
Ps = [-15, -10]; Pr = [-32, -30]; al = [3, 200]; Nc = 2; lc = 0.5; M = 3
NA = [0, 0]; Lmax = [0, 0]
for k in range(2):
    NA[k] = np.sqrt(n1[k]**2 - n2[k]**2)
    Lmax[k] = (Ps[k] - Pr[k] - Nc*lc - M)/al[k]
    print(f'{nm[k]:<8} NA {NA[k]:.3f}, acceptance {np.degrees(np.arcsin(NA[k])):.1f} deg, critical angle {np.degrees(np.arcsin(n2[k]/n1[k])):.1f} deg; reach {Lmax[k]:.3f} km ({1e3*Lmax[k]:.0f} m)')
dts = 1e3*n1[0]/c*(n1[0] - n2[0])/n2[0]; Dl = (n1[0] - n2[0])/n1[0]; dtg = 1e3*n1[0]*Dl**2/(8*c)
print(f'per km: step-index spread {1e9*dts:.1f} ns (bandwidth {1e-6*0.44/dts:.1f} MHz, NRZ {1e-6*0.7/dts:.1f} Mb/s), graded-index {1e12*dtg:.0f} ps (bandwidth {1e-9*0.44/dtg:.2f} GHz, NRZ {1e-9*0.7/dtg:.2f} Gb/s)')
Ls = 4.333; print(f'a step-index km-link at {Ls:.2f} km: spread {1e9*dts*Ls:.0f} ns, so at most {1e-6*0.7/(dts*Ls):.1f} Mb/s')
Pmin = 10**(Pr[0]/10)*1e-3; print(f'receiver sensitivity {Pr[0]} dBm = {1e6*Pmin:.2f} uW, photocurrent {1e6*0.6*Pmin:.2f} uA at 0.6 A/W')
Ith0 = 0.010; eta = 0.4; T0 = 60
Ith = lambda T: Ith0*np.exp((T - 25)/T0)
Pl = lambda I, T: eta*np.maximum(I - Ith(T), 0)
print(f'threshold {1e3*Ith(25):.1f} mA at 25 C, {1e3*Ith(60):.1f} mA at 60 C, {1e3*Ith(85):.1f} mA at 85 C; doubles every {T0*np.log(2):.1f} K')
print(f'at 30 mA: {1e3*Pl(0.03, 25):.2f} mW at 25 C, {1e3*Pl(0.03, 60):.2f} mW at 60 C; to keep 5 mW: {1e3*(Ith(25) + 5e-3/eta):.1f} mA at 25 C, {1e3*(Ith(60) + 5e-3/eta):.1f} mA at 60 C')
Lk = np.arange(0, 5.0001, 0.05)
plt.figure()
plt.plot(Lk, Ps[0] - al[0]*Lk - Nc*lc, color=BLUE, linewidth=2)
plt.plot(Lk, Pr[0] + M + 0*Lk, color=ORANGE, linewidth=2)
plt.xlabel('length (km)'); plt.ylabel('power (dBm)'); plt.title('Glass link: power along the fibre against the receiver limit'); plt.legend(['power at the receiver', 'sensitivity + margin'])
plt.show()
I = np.arange(0, 0.0500001, 0.0005)
plt.figure()
plt.plot(1e3*I, 1e3*Pl(I, 25), color=BLUE, linewidth=2)
plt.plot(1e3*I, 1e3*Pl(I, 60), color=ORANGE, linewidth=2)
plt.plot(1e3*I, 1e3*Pl(I, 85), color=GRAY, linewidth=2)
plt.xlabel('current (mA)'); plt.ylabel('optical power (mW)'); plt.title('Laser diode: the threshold moves with the temperature'); plt.legend(['25 C', '60 C', '85 C'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

![Figure 3](lesson.py_images/cell-004-2.png)

```text
glass    NA 0.242, acceptance 14.0 deg, critical angle 80.6 deg; reach 4.333 km (4333 m)
plastic  NA 0.510, acceptance 30.7 deg, critical angle 70.0 deg; reach 0.080 km (80 m)
per km: step-index spread 67.6 ns (bandwidth 6.5 MHz, NRZ 10.4 Mb/s), graded-index 113 ps (bandwidth 3.90 GHz, NRZ 6.21 Gb/s)
a step-index km-link at 4.33 km: spread 293 ns, so at most 2.4 Mb/s
receiver sensitivity -32 dBm = 0.63 uW, photocurrent 0.38 uA at 0.6 A/W
threshold 10.0 mA at 25 C, 17.9 mA at 60 C, 27.2 mA at 85 C; doubles every 41.6 K
at 30 mA: 8.00 mW at 25 C, 4.83 mW at 60 C; to keep 5 mW: 22.5 mA at 25 C, 30.4 mA at 60 C
```

The glass fibre has a numerical aperture of 0.242, an acceptance angle of 14.0° and a critical angle of 80.6°; the plastic one 0.510, 30.7° and 70.0°. The budget gives **4.33 km** for the glass (17 dB between the source and the receiver, less 1 dB of connectors and 3 dB of margin, over 3 dB/km) and **80 m** for the plastic. Per kilometre, the step-index fibre spreads a pulse by 67.6 ns (6.5 MHz of bandwidth, about 10 Mb/s) and the graded-index one by 113 ps (3.9 GHz, 6 Gb/s): at the 4.33 km of the budget the step-index link is limited to 2.4 Mb/s, by the dispersion and not by the power. The receiver sees 0.63 µW, a photocurrent of 0.38 µA. The laser threshold is 10.0 mA at 25 °C, 17.9 mA at 60 °C and 27.2 mA at 85 °C; at 30 mA the power drops from 8.00 mW to 4.83 mW, and to keep 5 mW the current goes from 22.5 to 30.4 mA.

## Check

```python
assert abs(NA[0] - 0.2425) < 1e-3 and abs(np.degrees(np.arcsin(NA[0])) - 14.0) < 0.1 and abs(np.degrees(np.arcsin(n2[0]/n1[0])) - 80.6) < 0.1, 'numerical aperture'
assert abs(Lmax[0] - 4.333) < 0.01 and abs(Lmax[1] - 0.08) < 1e-6, 'reach of the two links'
assert abs(1e9*dts - 67.6) < 0.2 and dts/dtg > 500, 'modal dispersion'
assert abs(Ith(60)*1e3 - 17.9) < 0.1 and abs(Pl(0.03, 60)*1e3 - 4.83) < 0.02 and abs(Pl(0.03, 25)*1e3 - 8) < 1e-9, 'laser curve'
assert abs(Ith(25 + T0*np.log(2))/Ith(25) - 2) < 1e-12 and Pl(0.005, 25) == 0, 'threshold doubling and zero power below it'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A fibre guides the light that enters within its acceptance angle (14° for the glass, 31° for the plastic, with their numerical apertures 0.24 and 0.51) and the link is a bookkeeping in decibels: from the power coupled in, subtract the attenuation, the connectors and a margin, and what is left must still be above the sensitivity of the receiver. That gives 4.3 km for the glass and 80 m for the plastic. A second limit is speed: in a step-index fibre the pulses spread by 68 ns per kilometre, which allows about 10 Mb/s over 1 km, and the graded-index core gives back hundreds of times more. The laser diode has a threshold below which it does not emit; the threshold doubles every 42 K and the power at constant current falls, so a monitor photodiode holds the power by changing the current.

## Limits

- Attenuation depends on the wavelength: the numbers are for 850 nm glass and 650 nm plastic; at 1300 and 1550 nm glass is better than 1 dB/km and 0.2 dB/km.
- The rule $0.44/\Delta t$ and the simple formulas for the spread are first-order; real multimode fibre has mode mixing, a bandwidth–length product that is *less* than linear in length, and a chromatic dispersion that adds. A single-mode fibre has no modal dispersion at all.
- The coupled power depends on the source: an LED fills the numerical aperture and couples a fraction of a percent, a laser couples much more but is not for free (eye safety, class 1 to 3).
- Numbers for the laser are chosen: a real diode has a kink in the curve, a slope that falls with the temperature too, and a mode that hops.
- The receiver must also have the bandwidth and the noise: the transimpedance of chapter 24.3 sets both, and at the sensitivity limit the photocurrent is below a microampere.

## Exercises

1. A fibre with $n_1$ = 1.46 and $n_2$ = 1.45 has what numerical aperture and acceptance angle?
2. A link has 0 dBm in, 5 dB of connectors and margin, 0.35 dB/km and a receiver of −28 dBm. How long can it be?
3. At what temperature does the laser threshold become 20 mA?

### Solutions

1. $\mathrm{NA} = \sqrt{1.46^2 - 1.45^2} = 0.170$, $\theta_{max} = 9.8^\circ$.
2. $L = (0 + 28 - 5)/0.35 = 65.7$ km.
3. $T = 25 + 60\ln 2 = 66.6$ °C.
