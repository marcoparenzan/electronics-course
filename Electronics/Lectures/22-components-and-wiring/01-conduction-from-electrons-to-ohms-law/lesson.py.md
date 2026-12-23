# 22.1 Conduction: from electrons to Ohm's law

**Question.** Chapter 1.2 gave the resistance of a wire as $\rho\ell/A$, with a $\rho$ taken from a table. What is $\rho$ in terms of the electrons of the metal? How fast do they really move when a wire carries current? And why does a semiconductor conduct so much worse, and so much better when it is warm?

**You need:** [chapter 1.1](../../01-circuits-constant-in-time/01-charge-current-voltage-power/lesson.m.md) and [chapter 1.2](../../01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.m.md). **You get:** the free-electron (Drude) model of a metal, the drift velocity and why it is slow, the scattering time that sets $\rho$ and its change with temperature, the thermal speed and the mean free path, and the contrast with the intrinsic carriers of silicon.

## The circuit

A copper wire of 12 AWG carrying a small and a large current.

| Symbol | Meaning | Value |
|---|---|---|
| $n$ | free-electron density of copper | 8.5×10²⁸ m⁻³ (about one per atom) |
| $\rho_{20}$, $\alpha_T$ | resistivity of copper at 20 °C, its temperature coefficient | 1.72×10⁻⁸ Ω m, 0.39 %/K |
| $d$ | diameter of the wire (12 AWG) | 2.05 mm |
| $I$ | current | 0.1 A and 15 A |
| $v_F$ | Fermi speed of the electrons of copper (quantum model) | 1.57×10⁶ m/s |
| silicon | intrinsic density at 300 K, band gap, mobilities | 10¹⁶ m⁻³, 1.12 eV, 0.135 and 0.048 m²/V s |

The constants are the usual rounded values of a handbook of physics; they are not measured here.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,6 V',
    'wire 0,6 3,6',
    'resistor 3,6 7,6 R = rho l / A',
    'wire 7,6 9,6',
    'wire 9,6 9,3',
    'wire 9,3 0,3',
    'ground 4,3',
], 'A wire is a resistor whose value comes from n, e, m and tau')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

In the free-electron model each electron of charge $-e$ and mass $m$ moves freely, and loses its momentum in a collision after a mean time $\tau$. In an electric field $E$ it gains a small average velocity, the **drift velocity**, against the field:

$$v_d = \frac{eE\tau}{m} \tag{1}$$

The current density is $J = n e v_d$, so $J = \sigma E$ with

$$\sigma = \frac{n e^2\tau}{m}, \qquad \rho = \frac1\sigma = \frac{m}{n e^2\tau} \tag{2}$$

which is Ohm's law, with $\rho$ expressed through $\tau$. For a wire of section $A$, $v_d = J/(ne) = I/(neA)$.

Between collisions the electron has a speed much larger than $v_d$. In the classical model its thermal speed is $v_{th} = \sqrt{3kT/m}$; in the quantum model it is $v_F$, nearly independent of temperature. The **mean free path** is $\lambda = v\tau$.

**Temperature.** Hotter lattice, more collisions, shorter $\tau$: $\rho(T) = \rho_{20}[1 + \alpha_T(T - 20)]$ for a metal, and so $\tau(T) = \tau_{20}/[1 + \alpha_T(T-20)]$.

**Semiconductor.** In a pure semiconductor the carriers must be created: electrons jump across the gap $E_g$, and

$$n_i(T) = n_{i0}\left(\frac{T}{T_0}\right)^{3/2}\exp\left[\frac{E_g}{2k}\left(\frac1{T_0} - \frac1T\right)\right], \qquad \rho_i = \frac{1}{e\,n_i\,(\mu_n + \mu_p)} \tag{3}$$

The density of carriers, and with it $\sigma$, grows with temperature: the opposite of a metal.

## Compute

The scattering time of copper from (2), the drift velocity in the wire for the two currents, the speeds and the mean free paths, then the resistivity of copper and of intrinsic silicon against temperature.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
e, me, kB, n, rho20, aT = 1.602e-19, 9.109e-31, 1.381e-23, 8.5e28, 1.72e-8, 0.0039
d = 2.05e-3
A = np.pi*d**2/4
vF = 1.57e6
tau = me/(n*e**2*rho20)
vth = np.sqrt(3*kB*293.15/me)
print(f'tau = {tau:.3e} s; thermal speed {vth:.3e} m/s, mean free path {vth*tau:.2e} m; Fermi speed {vF:.2e} m/s, mean free path {vF*tau:.2e} m')
for I in (0.1, 15):
    J = I/A
    vd = J/(n*e)
    print(f'I = {I:5.1f} A: J = {J:.3e} A/m2, drift velocity {vd:.3e} m/s = {vd*1e3:.4f} mm/s; 1 m takes {1/vd/60:.1f} min; ratio vF/vd = {vF/vd:.1e}')
T = np.linspace(250, 400, 151)
rcu = rho20*(1 + aT*(T - 293.15))
ni = 1e16*(T/300)**1.5*np.exp(1.12/(2*8.617e-5)*(1/300 - 1/T))
rsi = 1/(e*ni*(0.135 + 0.048))
print(f'copper: {rho20:.3e} ohm m at 20 C, {rho20*(1 + aT*80):.3e} at 100 C (x{1 + aT*80:.3f}); silicon: {1/(e*1e16*0.183):.3e} ohm m at 300 K, copper/silicon = 1 : {(1/(e*1e16*0.183))/rho20:.1e}')
k300, k310 = np.argmax(T >= 300), np.argmax(T >= 310)
print(f'silicon n_i: x{ni[k310]/ni[k300]:.2f} from 300 K to 310 K (copper rho: x{rcu[k310]/rcu[k300]:.4f})')
plt.figure()
plt.semilogy(T, rsi, color=ORANGE, linewidth=2)
plt.semilogy(T, rcu, color=BLUE, linewidth=2)
plt.xlabel('temperature (K)'); plt.ylabel('resistivity (ohm m)'); plt.title('A metal gets worse with heat, a semiconductor better, by a factor of 10^11'); plt.legend(['intrinsic silicon', 'copper'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
tau = 2.428e-14 s; thermal speed 1.155e+05 m/s, mean free path 2.80e-09 m; Fermi speed 1.57e+06 m/s, mean free path 3.81e-08 m
I =   0.1 A: J = 3.030e+04 A/m2, drift velocity 2.225e-06 m/s = 0.0022 mm/s; 1 m takes 7490.8 min; ratio vF/vd = 7.1e+11
I =  15.0 A: J = 4.545e+06 A/m2, drift velocity 3.337e-04 m/s = 0.3337 mm/s; 1 m takes 49.9 min; ratio vF/vd = 4.7e+09
copper: 1.720e-08 ohm m at 20 C, 2.257e-08 at 100 C (x1.312); silicon: 3.411e+03 ohm m at 300 K, copper/silicon = 1 : 2.0e+11
silicon n_i: x2.11 from 300 K to 310 K (copper rho: x1.0380)
```

The scattering time of copper is 24 femtoseconds, the same as the one a handbook quotes: this is the whole content of $\rho$. The electrons move between collisions at 120 km/s (classical) or 1570 km/s (quantum), over 3 nm or 40 nm; but under an applied field their average velocity along the wire is only 0.0022 mm/s for 0.1 A, and 0.33 mm/s for 15 A, so that an electron takes 50 minutes to cross a metre of the wire. The signal does not wait for it: the field is set up along the wire at a large fraction of the speed of light (chapter 19.1), and the electrons everywhere start together. Intrinsic silicon is 10¹¹ times worse a conductor than copper at 300 K, and its conductivity grows by a factor 2.1 for 10 K, where the resistivity of copper grows by 3.8 % for the same 10 K.

## Check

```python
assert abs(tau/2.4e-14 - 1) < 0.03, 'the scattering time of the free-electron model'
assert abs(0.1/A/(n*e)*1e3 - 0.0022) < 0.0002, 'drift velocity at 0.1 A: 0.0022 mm/s'
assert abs(vth*tau/2.9e-9 - 1) < 0.05 and abs(vF*tau/3.9e-8 - 1) < 0.05, 'mean free paths'
assert abs(rcu[np.argmax(T >= 373.15)]/rho20 - 1 - aT*80) < 0.01, 'copper at 100 C'
assert 1.8 < ni[k310]/ni[k300] < 2.4, 'carriers of silicon rise by 1.8 to 2.4 for 10 K'
assert rsi[k300]/rcu[k300] > 1e10, 'silicon against copper'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Ohm's law is the drift of a gas of electrons that collide every $\tau = 2.4\times10^{-14}$ s: $\rho = m/(ne^2\tau)$. Their drift velocity is $I/(neA)$: 0.0022 mm/s for 0.1 A in a 12 AWG wire, a few tenths of a millimetre per second at 15 A, orders of magnitude below their thermal speed and below the speed of the signal. Heating a metal shortens $\tau$ and raises $\rho$ by 0.39 % per kelvin; heating a semiconductor creates carriers and lowers $\rho$ by about 7 % per kelvin, which is why the junction of a transistor can run away (chapter 6.4).

## Limits

- The free-electron model gives the right $\tau$ only because $\tau$ is *derived* from the measured $\rho$; the classical thermal speed is too slow by a factor of 13 against the quantum Fermi speed, and the classical mean free path 13 times too short. The model explains the form of Ohm's law, not the value of $\rho$.
- Alloys, impurities and thin films add scattering that does not depend on temperature: the temperature coefficient of a resistance wire (constantan) is nearly zero.
- At high frequency the current crowds near the surface (skin effect, chapter 20.2); the drift picture is for a uniform current.
- The silicon values are intrinsic ones (a pure crystal); a doped crystal has carriers fixed by the dopant over the working range (chapter 5.1) and a much lower resistivity.

## Exercises

1. What is the drift velocity of the electrons in a 24 AWG wire (diameter 0.51 mm) carrying 20 mA?
2. A copper conductor runs at 80 °C. By how much does its scattering time fall with respect to 20 °C?
3. By what factor does the intrinsic carrier density of silicon rise from 300 K to 350 K?

### Solutions

1. $A = \pi(0.51\text{ mm})^2/4 = 0.204$ mm²; $J = 0.02/(2.04\cdot10^{-7}) = 9.8\cdot10^4$ A/m²; $v_d = J/(ne) = 9.8\cdot10^4/(8.5\cdot10^{28}\cdot1.6\cdot10^{-19}) = 7.2\cdot10^{-6}$ m/s = 0.0072 mm/s.
2. $\tau \propto 1/\rho$: $\rho$ is $1 + 0.0039\cdot60 = 1.234$ times larger, so $\tau$ falls by 19 % (to 0.81 of its value).
3. From (3): $(350/300)^{1.5}\exp[6499\,(1/300 - 1/350)] = 1.26\cdot\exp(3.095) = 1.26\cdot22.1 = 27.8$: about 28 times.
