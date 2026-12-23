# 20.2 Losses in a magnetic part

**Question.** The 0.84 mH coil of chapter 20.1 carries 1 A of direct current with a ripple of 0.2 A at 100 kHz. How much power does it lose in the core and in the winding, and how hot does it get? How do the two losses change with frequency?

**You need:** [chapter 20.1](../01-a-core-and-its-saturation/lesson.m.md) and [chapter 15.6](../../15-power-electronics/06-ripple-and-component-sizing/lesson.m.md). **You get:** the ripple flux density of a core, the loss per volume of a ferrite (Steinmetz), the copper loss with its rise at high frequency (skin depth), the temperature of the part, and a feedback that makes the copper loss depend on the temperature it causes.

## The circuit

The coil of chapter 20.1 in a switching converter: a direct current with a small triangular ripple at the switching frequency.

| Symbol | Meaning | Value |
|---|---|---|
| $L$, $N$, $A_e$, $l_e$ | the coil of chapter 20.1 | 0.838 mH, 20, 50 mm², 60 mm |
| $I_{dc}$, $\Delta I$, $f$ | direct current, ripple (peak to peak), frequency | 1 A, 0.2 A, 100 kHz |
| $C_m$, $\alpha$, $\beta$ | Steinmetz coefficients of the core | 50, 1.4, 2.5 |
| winding | 20 turns of 0.5 mm wire, 50 mm per turn | 1.0 m in all |
| $\rho_{20}$, $\alpha_T$ | resistivity of copper at 20 °C and its temperature coefficient | 1.72×10⁻⁸ Ω m, 0.39 %/K |
| $R_{th}$, $T_{amb}$ | thermal resistance of the part to the air, and the air | 40 K/W, 40 °C |

The Steinmetz coefficients and the thermal resistance are **chosen for the lesson**, of the size of a power ferrite and of a small part in still air; they are not those of a catalogue material.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,6 V_in',
    'wire 0,6 2,6',
    'resistor 2,6 4,6 R_cu(T)',
    'inductor 4,6 7,6 L',
    'wire 7,6 9,6',
    'resistor 9,6 9,3 load',
    'wire 9,3 0,3',
    'ground 4,3',
], 'The coil with its winding resistance in the circuit')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Flux density of the ripple.** The ripple of the current moves the flux by $\Delta\psi = L\,\Delta I$, so the peak of the ripple flux density is

$$B_{pk} = \frac{L\,\Delta I}{2 N A_e} \tag{1}$$

(the direct current only moves the working point; chapter 20.1 limits it).

**Core loss.** Steinmetz's law gives the loss per volume of a ferrite in a sinusoidal or triangular flux:

$$P_v = C_m\, f^{\alpha} B_{pk}^{\beta}, \qquad P_{core} = P_v\,A_e l_e \tag{2}$$

with $f$ in kHz, $B$ in tesla and $P_v$ in kW/m³. For a fixed voltage across the winding, $B_{pk} \propto 1/f$ and $P_v \propto f^{\alpha-\beta}$: a higher frequency *reduces* the core loss of an inductor or transformer that is excited by a given voltage.

**Copper loss.** At direct current $R_{dc} = \rho\,\ell/A_w$ and $\rho$ rises with the temperature, $\rho(T) = \rho_{20}\,[1 + \alpha_T(T - 20)]$. At frequency $f$ the current flows in a layer of depth $\delta = \sqrt{\rho/(\pi f \mu_0)}$. For a round wire of radius $r > \delta$ a simple estimate of the ratio of the resistances is the area of the ring of depth $\delta$,

$$F_r = \frac{R_{ac}}{R_{dc}} \approx \frac{r^2}{2r\delta - \delta^2}, \qquad F_r = 1 \text{ for } \delta \ge r \tag{3}$$

The loss is $P_{cu} = I_{dc}^2 R_{dc} + I_{ac,rms}^2 R_{dc} F_r$, with $I_{ac,rms} = \Delta I/(2\sqrt3)$ for a triangle.

**Temperature.** The part heats by $R_{th}$ times its losses, and the copper loss rises with the temperature: $T = T_{amb} + R_{th}\,[P_{core} + P_{cu20}(1 + \alpha_T (T - 20))]$. Solving for $T$,

$$T = \frac{T_{amb} + R_{th}\,[P_{core} + P_{cu20}(1 - 20\alpha_T)]}{1 - R_{th} P_{cu20}\,\alpha_T} \tag{4}$$

The denominator is positive as long as $R_{th}P_{cu20}\alpha_T < 1$; if it is not, there is no stable temperature (thermal runaway).

## Compute

The operating point, then the temperature by iteration and by (4), then the sweep of the frequency at a fixed voltage across the winding.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
mu0, N, Ae, le, L = 4*np.pi*1e-7, 20, 50e-6, 0.06, 0.8382e-3
Idc, dI, f0, Cm, al, be = 1.0, 0.2, 100e3, 50.0, 1.4, 2.5
rho20, aT, r, length, Rth, Tamb = 1.72e-8, 0.0039, 0.25e-3, 1.0, 40.0, 40.0
Rdc20 = rho20*length/(np.pi*r**2)
delta = lambda f, rho: np.sqrt(rho/(np.pi*f*mu0))
def Fr(f):
    d = np.minimum(delta(f, rho20), r)
    return r**2/(2*r*d - d**2)
Bpk = L*dI/(2*N*Ae)
Pcore = Cm*(f0/1e3)**al*Bpk**be*1e3*Ae*le
Iac = dI/(2*np.sqrt(3))
Pcu20 = Idc**2*Rdc20 + Iac**2*Rdc20*Fr(f0)
print(f'Bpk = {Bpk:.4f} T, Pcore = {Pcore:.4f} W, Rdc = {Rdc20:.4f} ohm, delta = {delta(f0, rho20)*1e3:.3f} mm, Fr = {Fr(f0):.3f}, Pcu(20 C) = {Pcu20:.4f} W')
T = Tamb
for k in range(60):
    T = Tamb + Rth*(Pcore + Pcu20*(1 + aT*(T - 20)))
T4 = (Tamb + Rth*(Pcore + Pcu20*(1 - 20*aT)))/(1 - Rth*Pcu20*aT)
print(f'temperature by iteration {T:.3f} C, by (4) {T4:.3f} C; copper loss at that temperature {Pcu20*(1 + aT*(T - 20)):.4f} W; runaway margin Rth*Pcu*aT = {Rth*Pcu20*aT:.4f}')
f = np.logspace(np.log10(20e3), np.log10(2e6), 100)
Pc = Cm*(f/1e3)**al*(Bpk*f0/f)**be*1e3*Ae*le
slope = (np.log(Pc[-1]) - np.log(Pc[0]))/(np.log(f[-1]) - np.log(f[0]))
print(f'core loss at fixed voltage: {Pc[0]:.4f} W at 20 kHz, {Pc[-1]:.4f} W at 2 MHz, slope {slope:.3f} (alpha - beta = {al - be:.1f}); Fr at 2 MHz = {Fr(2e6):.2f}')
plt.figure()
plt.loglog(f/1e3, Pc/Pcore, color=BLUE, linewidth=2)
plt.loglog(f/1e3, Fr(f), color=ORANGE, linewidth=2)
plt.xlabel('frequency (kHz)'); plt.ylabel('relative to 100 kHz (core) and to dc (copper)'); plt.title('Higher frequency: less core loss, more copper loss'); plt.legend(['core loss at fixed voltage', 'Rac / Rdc'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
Bpk = 0.0838 T, Pcore = 0.1925 W, Rdc = 0.0876 ohm, delta = 0.209 mm, Fr = 1.028, Pcu(20 C) = 0.0879 W
temperature by iteration 51.650 C, by (4) 51.650 C; copper loss at that temperature 0.0987 W; runaway margin Rth*Pcu*aT = 0.0137
core loss at fixed voltage: 1.1306 W at 20 kHz, 0.0071 W at 2 MHz, slope -1.100 (alpha - beta = -1.1); Fr at 2 MHz = 2.95
```

At the working point the ripple moves the flux by 84 mT peak and the core dissipates well under a watt; the winding, at 100 kHz, is still deep in the DC regime (the skin depth, 0.21 mm, is almost the radius of the wire), so the copper loss is the $I^2R$ of the DC current. The two together heat the part by about 12 K above the air. Over the sweep, at a fixed voltage across the winding, the core loss falls with the slope $\alpha - \beta = -1.1$; the winding resistance rises from 1.03 times its DC value at 100 kHz to 1.8 at 600 kHz and 3.0 at 2 MHz. That is why a high-frequency design wants a thinner or stranded wire (Litz) and a smaller core, not a bigger one.

## Check

```python
assert abs(Bpk - 0.0838) < 1e-4, '(1)'
assert abs(Rdc20 - 0.0876) < 1e-4 and abs(Fr(f0) - 1) < 0.05, 'copper at 100 kHz'
assert abs(T - T4) < 1e-9, 'iteration and (4) agree'
assert Rth*Pcu20*aT < 1, 'no runaway'
assert abs(slope - (al - be)) < 1e-9, 'slope of the core loss at fixed voltage'
assert 2 < Fr(2e6) < 4 and abs(Fr(1e3) - 1) < 1e-12, 'skin effect'
print('all checks passed')
```

```text
all checks passed
```

### Answer

For a ripple of 0.2 A in 0.84 mH on a core of 3 cm³ the flux density is 84 mT; the core loses 0.19 W by (2), the winding 0.09 W, and the part settles at 52 °C, 12 K above the air. A higher frequency at the same voltage lowers the core loss as $f^{-1.1}$ and raises the winding resistance by the skin effect (1.2 times at 200 kHz, 3 times at 2 MHz in this wire).

## Limits

- Steinmetz's law holds for a limited range of frequency and flux; the coefficients vary with temperature (a ferrite has a minimum of loss near 100 °C). The three used here are declared, not read from a catalogue.
- The ring estimate (3) is rough near $\delta \approx r$; for several layers of turns the **proximity** effect adds to the skin effect and can be larger.
- The ripple is taken as a triangle and the DC bias is supposed not to change the core loss, which it does a little.
- The thermal resistance is one number; in a real part the core and the winding are at different temperatures.

## Exercises

1. What is the skin depth in copper at 1 MHz and 20 °C, and for which wire diameter does $F_r$ reach 2 there?
2. The ripple is doubled (0.4 A) at the same frequency. By what factor does the core loss increase?
3. At which thermal resistance would the copper of this coil run away, for a copper loss of 0.09 W at 20 °C?

### Solutions

1. $\delta = \sqrt{\rho/(\pi f\mu_0)} = \sqrt{1.72\cdot10^{-8}/(\pi\cdot10^6\cdot4\pi\cdot10^{-7})} = 66\ \mu$m. From (3), $F_r = 2$ for $r/\delta \approx 3.4$ (the ring estimate: $x^2 = 2(2x - 1)$, $x = 2 + \sqrt2$): $r \approx 0.23$ mm, a wire of about 0.45 mm.
2. $B_{pk}$ doubles and $P \propto B^{2.5}$: $2^{2.5} = 5.7$ times.
3. The runaway starts when $R_{th}P_{cu20}\alpha_T = 1$: $R_{th} = 1/(0.09\cdot0.0039) = 2850$ K/W, far from the 40 K/W of the part: copper alone is no danger here.
