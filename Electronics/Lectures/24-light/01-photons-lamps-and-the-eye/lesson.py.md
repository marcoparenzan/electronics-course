# 24.1 Photons, lamps and the eye

**Question.** What is the energy of a photon of red, green and blue light, and what does it say about the voltage across the LED that emits it? A 12 V, 21 W filament lamp glows at 2800 K: what fraction of its radiation is visible, how many lumens does a watt of it give, and what current does it draw in the first millisecond, cold? How long does it take to light?

**You need:** [chapter 22.1](../../22-components-and-wiring/01-conduction-from-electrons-to-ohms-law/lesson.m.md) (resistivity with the temperature) and [chapter 15.16](../../15-power-electronics/16-heat/lesson.m.md). **You get:** the energy of a photon from its wavelength, Planck's law for a hot body, the fraction of the radiation in the visible band and the luminous efficacy with the response of the eye, and the electrical and thermal model of a tungsten filament that explains its inrush current.

## The circuit

A supply and a filament lamp. The filament is a resistance that grows with the temperature and loses heat by radiation.

| Symbol | Meaning | Value |
|---|---|---|
| $V$, $P$ | rating of the lamp | 12 V, 21 W at 2800 K |
| $R(T)$ | resistance of the tungsten | $R_{hot}(T/2800)^{1.2}$ |
| $C_{th}$ | heat capacity of the filament | 0.005 J/K |
| $\sigma\varepsilon A$ | radiating factor (set by the rating) | from 21 W at 2800 K |
| $T_0$ | ambient | 293 K |
| $V(\lambda)$ | response of the eye | $1.019\,e^{-285.4(\lambda - 0.559\,\mu\mathrm m)^2}$ |

The exponent of the resistance, the heat capacity and the radiating factor are **chosen for the lesson** (a small halogen lamp); the response of the eye is a standard approximation, with a maximum of 683 lm/W at 555 nm.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 12 V',
    'wire 0,8 4,8',
    'resistor 4,8 4,3 filament R(T)',
    'wire 0,3 4,3',
    'ground 0,3',
], 'The lamp: a resistance that depends on the temperature it makes itself')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Photon.** $E = hf = hc/\lambda$; in electronvolts and nanometres, $E = 1239.84/\lambda$. A junction emits photons of about the energy of its gap, so the voltage across a good LED is near $E/q$.

**Planck's law.** The power radiated by a hot body per unit area, wavelength and solid angle is

$$B(\lambda, T) = \frac{2hc^2}{\lambda^5}\,\frac{1}{e^{hc/\lambda kT} - 1} \tag{1}$$

and its integral over all wavelengths is $\sigma T^4/\pi$ (Stefan–Boltzmann). The **visible fraction** is the integral between 380 and 780 nm over the total.

**Luminous efficacy** of the radiation (lumens per radiated watt), with the response of the eye $V(\lambda)$:

$$K = 683\,\frac{\int V(\lambda)B(\lambda,T)\,d\lambda}{\int B(\lambda,T)\,d\lambda}\ \ \mathrm{lm/W} \tag{2}$$

**The filament.** $C_{th}\,dT/dt = V^2/R(T) - \sigma\varepsilon A\,(T^4 - T_0^4)$, with $R(T) = R_{hot}(T/T_{hot})^{1.2}$: cold, the resistance is about a tenth of the hot one and the current is ten times the rated one.

## Compute

The photon and the LED, the spectrum of hot bodies, the efficacy, and the switch-on of the lamp.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
h, c, kB, q, sg = 6.62607e-34, 2.99792458e8, 1.380649e-23, 1.602177e-19, 5.670374e-8
lam = np.array([940, 635, 590, 525, 470])*1e-9; vf = [1.5, 1.8, 2.1, 2.2, 3.4]; nm = ['infrared', 'red', 'yellow', 'green', 'blue']
for k in range(5):
    E = h*c/lam[k]/q
    print(f'{nm[k]:<9} {lam[k]*1e9:4.0f} nm: photon {E:.2f} eV (1239.84/lambda = {1239.84/(lam[k]*1e9):.2f}), f = {1e-12*c/lam[k]:.0f} THz; typical LED voltage {vf[k]:.1f} V (ratio {vf[k]/E:.2f})')
B = lambda l, T: 2*h*c**2/l**5/(np.exp(h*c/(l*kB*T)) - 1)
V = lambda l: 1.019*np.exp(-285.4*(l*1e6 - 0.559)**2)
l = np.arange(100, 30001, 5)*1e-9; lv = np.arange(380, 781, 1)*1e-9
for T in (2800, 5800):
    tot = np.sum(B(l, T))*5e-9; vis = np.sum(B(lv, T))*1e-9
    K = 683*np.sum(V(lv)*B(lv, T))*1e-9/tot
    print(f'T = {T:4d} K: peak at {1e9*2.8978e-3/T:.0f} nm (Wien {1e9*2.8978e-3/T:.0f} nm), total {tot:.3e} W/m2/sr (sigma T^4/pi {sg*T**4/np.pi:.3e}), visible fraction {100*vis/tot:.1f} %, efficacy {K:.1f} lm/W')
Vr, Pr, Th, T0 = 12.0, 21.0, 2800.0, 293.0; Rh = Vr**2/Pr; Rc = Rh*(T0/Th)**1.2
Cth = 0.005; sea = Pr/(Th**4 - T0**4)
print(f'hot resistance {Rh:.2f} ohm, cold {Rc:.3f} ohm (ratio {Rh/Rc:.1f}); inrush {Vr/Rc:.1f} A against {Pr/Vr:.2f} A rated')
dt, n = 1e-5, 100000; T = T0; tt = np.arange(1, n + 1)*dt; ii = np.zeros(n); Tk = np.zeros(n)
for k in range(n):
    R = Rh*(T/Th)**1.2; i = Vr/R
    T += dt*(Vr*i - sea*(T**4 - T0**4))/Cth
    ii[k] = i; Tk[k] = T
k90 = int(np.argmax(Tk > T0 + 0.9*(Th - T0)))
print(f'after 1 s: T = {Tk[-1]:.0f} K, I = {ii[-1]:.3f} A; 90 % of the temperature rise after {1e3*tt[k90]:.1f} ms; current at 1 ms {ii[99]:.1f} A, at 10 ms {ii[999]:.1f} A, at 50 ms {ii[4999]:.2f} A')
lp = np.arange(200, 3001, 10)*1e-9
plt.figure()
plt.plot(lp*1e9, B(lp, 2800)/B(lp, 5800).max(), color=ORANGE, linewidth=2)
plt.plot(lp*1e9, B(lp, 5800)/B(lp, 5800).max(), color=BLUE, linewidth=2)
plt.plot(lp*1e9, V(lp), color=GRAY, linewidth=2)
plt.xlabel('wavelength (nm)'); plt.ylabel('relative'); plt.title('Planck spectra at 2800 K and 5800 K and the response of the eye'); plt.legend(['2800 K', '5800 K', 'eye V(lambda)'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
infrared   940 nm: photon 1.32 eV (1239.84/lambda = 1.32), f = 319 THz; typical LED voltage 1.5 V (ratio 1.14)
red        635 nm: photon 1.95 eV (1239.84/lambda = 1.95), f = 472 THz; typical LED voltage 1.8 V (ratio 0.92)
yellow     590 nm: photon 2.10 eV (1239.84/lambda = 2.10), f = 508 THz; typical LED voltage 2.1 V (ratio 1.00)
green      525 nm: photon 2.36 eV (1239.84/lambda = 2.36), f = 571 THz; typical LED voltage 2.2 V (ratio 0.93)
blue       470 nm: photon 2.64 eV (1239.84/lambda = 2.64), f = 638 THz; typical LED voltage 3.4 V (ratio 1.29)
T = 2800 K: peak at 1035 nm (Wien 1035 nm), total 1.109e+06 W/m2/sr (sigma T^4/pi 1.109e+06), visible fraction 9.8 %, efficacy 14.8 lm/W
T = 5800 K: peak at 500 nm (Wien 500 nm), total 2.042e+07 W/m2/sr (sigma T^4/pi 2.043e+07), visible fraction 46.7 %, efficacy 92.4 lm/W
hot resistance 6.86 ohm, cold 0.457 ohm (ratio 15.0); inrush 26.3 A against 1.75 A rated
after 1 s: T = 2799 K, I = 1.751 A; 90 % of the temperature rise after 319.6 ms; current at 1 ms 21.3 A, at 10 ms 10.1 A, at 50 ms 4.58 A
```

A photon of 635 nm carries 1.95 eV, one of 470 nm 2.64 eV; the voltage across a typical red LED is 1.8 V, a yellow one 2.1 V, a green one 2.2 V: within a few per cent of the photon energy (ratio 0.92 to 1.00), because the electron that crosses the gap gives up about that energy as a photon. The blue LED, at 3.4 V (ratio 1.29), loses the rest in the series resistance and the heterostructure. A body at 2800 K radiates 9.8 % of its power in the visible band and its spectrum peaks at 1035 nm, in the infrared; the efficacy of its radiation is 14.8 lm/W. The surface of the Sun (5800 K) has a peak at 500 nm, a visible fraction of 47 % and an efficacy of 92 lm/W; the numeric integral of Planck's law agrees with $\sigma T^4/\pi$ to three digits. The lamp is 6.86 Ω hot and 0.457 Ω cold, fifteen times less: at the switch-on it draws **26 A** against the rated 1.75 A, 21 A after 1 ms, 10 A after 10 ms and 4.6 A after 50 ms; the filament reaches 90 % of its temperature rise after 320 ms (with the heat capacity chosen here) and 1.75 A at the end.

## Check

```python
assert abs(h*c/lam[1]/q - 1.95) < 0.01 and abs(h*c/lam[1]/q - 1239.84/(lam[1]*1e9)) < 1e-3, 'photon energy'
r = np.array(vf)/(h*c/lam/q); assert np.all(r > 0.9) and np.all(r < 1.3), 'LED voltage near the photon energy'
tot = np.sum(B(l, 2800))*5e-9; assert abs(tot/(sg*2800**4/np.pi) - 1) < 2e-3, 'Stefan-Boltzmann'
vis = np.sum(B(lv, 2800))*1e-9/tot; K = 683*np.sum(V(lv)*B(lv, 2800))*1e-9/tot
assert abs(100*vis - 9.8) < 0.3 and abs(K - 14.8) < 0.5, 'visible fraction and efficacy'
assert abs(Rh/Rc - 15.0) < 0.2 and abs(Vr/Rc - 26.3) < 0.3, 'cold resistance and inrush'
assert abs(Tk[-1] - Th) < 10 and abs(ii[-1] - Pr/Vr) < 0.05 and ii[0] > 20 and ii[4999] < ii[999], 'the filament heats to its rating and the current falls'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A photon carries $E = hc/\lambda$: 1.95 eV for red, 2.64 eV for blue; a diode that emits it has a voltage of about that value, which is why a red LED lights at 1.8 V and a blue one needs 3.4 V. A hot body radiates all wavelengths; at 2800 K only 10 % of it is visible and the efficacy is 15 lm/W, at the surface of the Sun 47 % and 92 lm/W: the eye is made for a hot source at 5800 K. A filament lamp is a resistance that grows with the temperature: cold it is a fifteenth of its hot value, so it draws 26 A at the switch-on and needs a fuse and a switch rated for it.

## Limits

- The response of the eye is the photopic one (daylight, 555 nm peak); at low light the maximum moves to 507 nm.
- A real tungsten filament has an emissivity that depends on the wavelength (lower in the infrared than a black body), which lifts the visible fraction a little; the lesson treats it as a black body.
- The resistance law $T^{1.2}$ and the heat capacity are a model for a small lamp: a real lamp takes between 50 ms and several hundreds of milliseconds to reach full light, depending on the filament.
- Photon energies are given for vacuum wavelengths; in a medium of refractive index $n$ the wavelength is $\lambda/n$ and the energy does not change.
- The luminous efficacy of a *lamp* is lower than that of its radiation, because the filament also loses heat by conduction and the glass absorbs part of the infrared.

## Exercises

1. What is the wavelength of a photon of 1.12 eV (the gap of silicon)?
2. At what temperature does a black body peak at 600 nm?
3. A 60 W, 230 V lamp has a cold resistance of one fifteenth of the hot one. What is the inrush current?

### Solutions

1. $\lambda = 1239.84/1.12 = 1107$ nm: infrared, so silicon sees to 1.1 µm and a silicon photodiode is blind beyond it.
2. Wien: $T = 2.8978\cdot10^{-3}/600\cdot10^{-9} = 4830$ K.
3. $R_{hot} = 230^2/60 = 882$ Ω, $R_{cold} = 58.8$ Ω, $I = 230/58.8 = 3.9$ A (peak at the crest of the mains $325/58.8 = 5.5$ A), against 0.26 A rated.
