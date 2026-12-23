# 22.9 Real resistors

**Question.** You need a divider from 3.3 V to 2.5 V. With the resistors of the E12, E24 or E96 series, how close can you get? A divider of two equal resistors is heated by 50 K: how much does its output move with carbon-film and with metal-film resistors? What power can a resistor take at 100 °C? What noise does a resistor make, and above what frequency is it no longer a resistor?

**You need:** [chapter 1.2](../../01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.m.md), [chapter 22.1](../01-conduction-from-electrons-to-ohms-law/lesson.m.md) and [chapter 22.3](../03-cables-and-connectors/lesson.m.md). **You get:** the preferred-value series and the best pair for a ratio, the temperature coefficient and the drift of a divider, the self-heating and the derating of the power, the Johnson noise $\sqrt{4kTRB}$, and the impedance of a resistor with its lead inductance and its stray capacitance.

## The circuit

A divider of two resistors from a supply, and the model of one real resistor: the resistance in series with the inductance of the leads, in parallel with the capacitance of the body.

| Symbol | Meaning | Value |
|---|---|---|
| target | ratio of the divider 2.5 V / 3.3 V | 0.7576 |
| TC | carbon film, metal film | ±100 ppm/K, ±25 ppm/K |
| $P_n$, $T_n$, $T_{max}$ | rating, ambient of the rating, maximum body temperature | 0.25 W, 70 °C, 155 °C |
| $L$, $C$ | lead inductance, body capacitance | 10 nH, 0.15 pF |
| $B$, $T$ | noise bandwidth, temperature | 20 kHz, 300 K |

The temperature coefficients, the rating and the parasitic elements are **chosen for the lesson** (typical of a small axial or chip part; a datasheet gives the values of the part you use).

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 3.3 V',
    'resistor 0,8 5,8 Ra',
    'resistor 5,8 5,3 Rb',
    'wire 0,3 5,3',
    'wire 5,8 8,8',
    'ground 0,3',
], 'The divider: its ratio depends on the values, the tolerances and the temperature')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Preferred values.** The series $E_n$ divides a decade in $n$ steps of ratio $10^{1/n}$, rounded to two (E6 to E24) or three (E48 to E192) digits: the tolerance of the series (20, 10, 5, 2, 1, 0.5 %) is about half the step, so the values touch. The largest error of a value to the nearest one of the series is about $\tfrac12(10^{1/n} - 1)$.

**Temperature.** $R(T) = R_{20}[1 + \mathrm{TC}\,(T - 20)\cdot10^{-6}]$, and in a divider of $R_a$, $R_b$ with the coefficients $\mathrm{TC}_a$ and $\mathrm{TC}_b$ the ratio $R_b/(R_a+R_b)$ moves with the *difference*: for equal resistors, $\Delta r/r \approx \tfrac12(\mathrm{TC}_b - \mathrm{TC}_a)\,\Delta T\cdot10^{-6}$.

**Power.** The body is heated by $P\,\theta$ above the air; with the rating $P_n$ at $T_n$ and a maximum body temperature $T_{max}$, $\theta = (T_{max} - T_n)/P_n$, and the power allowed at the ambient $T_a > T_n$ falls linearly:

$$P(T_a) = P_n\,\frac{T_{max} - T_a}{T_{max} - T_n} \tag{1}$$

**Noise.** Any resistor at the temperature $T$ has a noise voltage in the bandwidth $B$, whatever the current, of

$$v_n = \sqrt{4kTRB} \tag{2}$$

**High frequency.** The resistor is $R + j\omega L$ in parallel with $1/j\omega C$:

$$Z(\omega) = \frac{R + j\omega L}{1 + j\omega C\,(R + j\omega L)} \tag{3}$$

For a high resistor the capacitance bends it at $f \approx 1/2\pi RC$, for a low one the inductance at $f \approx R/2\pi L$.

## Compute

The best pair for the divider in each series; the drift with the temperature; the power; the noise; the impedance.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
E12 = np.array([1.0, 1.2, 1.5, 1.8, 2.2, 2.7, 3.3, 3.9, 4.7, 5.6, 6.8, 8.2])
E24 = np.array([1.0, 1.1, 1.2, 1.3, 1.5, 1.6, 1.8, 2.0, 2.2, 2.4, 2.7, 3.0, 3.3, 3.6, 3.9, 4.3, 4.7, 5.1, 5.6, 6.2, 6.8, 7.5, 8.2, 9.1])
E96 = np.round(100*10.0**(np.arange(96)/96))/100
def bestpair(E, target):
    best, ra, rb = 1e9, 0.0, 0.0
    for a in E:
        for b in E:
            for dj in (0, 1):
                A, B = a*1e3, b*1e3*10**dj
                e = abs(B/(A + B)/target - 1)
                if e < best: best, ra, rb = e, A, B
    return best, ra, rb
target = 2.5/3.3
names = ['E12', 'E24', 'E96']; Es = [E12, E24, E96]
tols = [0.10, 0.05, 0.01]
for nm, E, tl in zip(names, Es, tols):
    e, A, B = bestpair(E, target); rr = B/(A + B); wc = e + (1 - rr)*2*tl
    print(f'{nm:<3} ({len(E):2d} values, +-{100*tl:2.0f} %): Ra = {A:6.0f}, Rb = {B:6.0f}: ratio {rr:.5f}, error {100*e:.3f} % -> {3.3*rr:.4f} V; worst case with the tolerances +-{100*wc:.2f} % (+-{1e3*3.3*rr*wc:.0f} mV)')
print(f'largest step of the series: E12 {100*(np.max(E12[1:]/E12[:-1]) - 1):.1f} %, E24 {100*(np.max(E24[1:]/E24[:-1]) - 1):.1f} %, E96 {100*(np.max(E96[1:]/E96[:-1]) - 1):.2f} %')
dT, r0 = 50, 0.5
for tc in (100, 25):
    Ra = 1e4*(1 + tc*1e-6*dT); Rb = 1e4*(1 - tc*1e-6*dT)
    print(f'TC +-{tc:3d} ppm/K, opposite signs, +{dT} K: ratio {Rb/(Ra + Rb):.5f} ({100*(Rb/(Ra + Rb)/r0 - 1):.3f} %), output of 5 V: {1e3*5*(Rb/(Ra + Rb) - r0):.2f} mV change')
Pn, Tn, Tmax = 0.25, 70.0, 155.0; theta = (Tmax - Tn)/Pn
Pa = lambda Ta: Pn*(Tmax - Ta)/(Tmax - Tn)
print(f'theta = {theta:.0f} K/W; allowed power: {Pa(70):.3f} W at 70 C, {Pa(100):.3f} W at 100 C, {Pa(125):.3f} W at 125 C; 10 mW heats by {0.01*theta:.1f} K, 0.25 W by {Pn*theta:.0f} K ({100*100e-6*Pn*theta:.2f} % of R for 100 ppm/K)')
kB, B, T = 1.380649e-23, 20e3, 300.0
vn = lambda R: np.sqrt(4*kB*T*R*B)
print(f'noise in 20 kHz: 1 kohm {1e6*vn(1e3):.3f} uV, 100 kohm {1e6*vn(1e5):.2f} uV, 1 Mohm {1e6*vn(1e6):.2f} uV (ratio of the last two {vn(1e6)/vn(1e5):.2f})')
L, Cb = 10e-9, 0.15e-12
Zf = lambda R, f: np.abs((R + 1j*2*np.pi*f*L)/(1 + 1j*2*np.pi*f*Cb*(R + 1j*2*np.pi*f*L)))
for R in (100, 1e4, 1e6):
    print(f'{R:8.0f} ohm: corner by C {1e-6/(2*np.pi*R*Cb):.1f} MHz, by L {1e-6*R/(2*np.pi*L):.1f} MHz, |Z| at 1 GHz = {Zf(R, 1e9):.1f} ohm')
f = np.logspace(5, 10, 100)
plt.figure()
plt.loglog(f, Zf(100, f), color=BLUE, linewidth=2)
plt.loglog(f, Zf(1e4, f), color=ORANGE, linewidth=2)
plt.loglog(f, Zf(1e6, f), color=GRAY, linewidth=2)
plt.xlabel('frequency (Hz)'); plt.ylabel('|Z| (ohm)'); plt.title('A resistor is a resistor up to a corner: C for high values, L for low values'); plt.legend(['100 ohm', '10 kohm', '1 Mohm'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
E12 (12 values, +-10 %): Ra =   1500, Rb =   4700: ratio 0.75806, error 0.065 % -> 2.5016 V; worst case with the tolerances +-4.90 % (+-123 mV)
E24 (24 values, +- 5 %): Ra =   2400, Rb =   7500: ratio 0.75758, error 0.000 % -> 2.5000 V; worst case with the tolerances +-2.42 % (+-61 mV)
E96 (96 values, +- 1 %): Ra =   1150, Rb =   3570: ratio 0.75636, error 0.161 % -> 2.4960 V; worst case with the tolerances +-0.65 % (+-16 mV)
largest step of the series: E12 25.0 %, E24 15.4 %, E96 3.01 %
TC +-100 ppm/K, opposite signs, +50 K: ratio 0.49750 (-0.500 %), output of 5 V: -12.50 mV change
TC +- 25 ppm/K, opposite signs, +50 K: ratio 0.49938 (-0.125 %), output of 5 V: -3.12 mV change
theta = 340 K/W; allowed power: 0.250 W at 70 C, 0.162 W at 100 C, 0.088 W at 125 C; 10 mW heats by 3.4 K, 0.25 W by 85 K (0.85 % of R for 100 ppm/K)
noise in 20 kHz: 1 kohm 0.576 uV, 100 kohm 5.76 uV, 1 Mohm 18.20 uV (ratio of the last two 3.16)
     100 ohm: corner by C 10610.3 MHz, by L 1591.5 MHz, |Z| at 1 GHz = 124.9 ohm
   10000 ohm: corner by C 106.1 MHz, by L 159154.9 MHz, |Z| at 1 GHz = 1055.8 ohm
 1000000 ohm: corner by C 1.1 MHz, by L 15915494.3 MHz, |Z| at 1 GHz = 1061.0 ohm
```

The three series reach the divider with the pairs 1.5k/4.7k (E12, error 0.065 %), 2.4k/7.5k (E24, exact: 2.5000 V) and 1.15k/3.57k (E96, error 0.16 %). The finest series is not the best *match*: the values of the E96 are all steps of $10^{1/96}$ of each other, so the ratio of two of them is itself a multiple of that step (2.4 %), and the target happens to fall half way; the E24 pair lands on it by chance. What decides is the tolerance: with the tolerances of the series, the worst case of the ratio is ±4.9 % (E12, 10 %), ±2.4 % (E24, 5 %) and ±0.65 % (E96, 1 %), that is ±123 mV, ±61 mV and ±16 mV on the 2.5 V. The temperature does the same: two 10 kΩ resistors with opposite coefficients of ±100 ppm/K, heated by 50 K, move the ratio by −0.5 % (−12.5 mV on 5 V); with metal film (±25 ppm/K), −0.125 %. A resistor of 0.25 W at 100 °C can take only 0.16 W, at 125 °C 0.09 W; it heats by 340 K/W, so 10 mW gives 3.4 K and 0.25 W gives 85 K (0.85 % of the resistance for 100 ppm/K). The noise of 100 kΩ in 20 kHz is 5.8 µV, 18 µV for 1 MΩ (the ratio $\sqrt{10}$). With 10 nH of lead and 0.15 pF of body, 1 MΩ is a capacitor from 1 MHz, 10 kΩ from 106 MHz, and at 1 GHz both have an impedance of about 1 kΩ (1/ωC): 100 Ω is an inductor of 125 Ω.

## Check

```python
p12, p24, p96 = bestpair(E12, target), bestpair(E24, target), bestpair(E96, target)
assert p12[0] < 0.001 and p24[0] < 1e-4 and p96[0] < 0.002, 'best pairs'
w = lambda p, tl: p[0] + (1 - p[2]/(p[1] + p[2]))*2*tl
assert w(p96, 0.01) < w(p24, 0.05) < w(p12, 0.10) and w(p96, 0.01) < 0.007, 'the tolerance decides'
assert abs(np.max(E12[1:]/E12[:-1]) - 1.25) < 1e-9 and np.max(E96[1:]/E96[:-1]) < 1.031, 'steps'
Ra = 1e4*(1 + 100e-6*dT); Rb = 1e4*(1 - 100e-6*dT)
assert abs(Rb/(Ra + Rb) - 0.4975) < 1e-5, 'drift of the divider'
assert abs(Pa(100) - 0.1618) < 1e-3 and abs(theta - 340) < 1e-9, 'derating'
assert abs(vn(1e6)/vn(1e5) - np.sqrt(10)) < 1e-12 and abs(1e6*vn(1e5) - 5.76) < 0.02, 'noise'
assert abs(Zf(1e6, 1e9) - 1/(2*np.pi*1e9*Cb)) < 0.03*1061 and Zf(100, 1e9) > 1.2*100 and abs(Zf(1e4, 1e5)/1e4 - 1) < 1e-3, 'high frequency'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The preferred values are a geometric series, and a tolerance equal to half the step makes the series cover every value; a divider from them has the error of the pair (0.07 % to 0.16 % here) **plus** the tolerance of the resistors, which dominates: a 1 % pair is 4 to 8 times better in the worst case than a 5 % one. The temperature coefficient moves a divider only through the *difference* of the coefficients of its two resistors, so two of the same kind at the same temperature track each other. The power is limited by the heating of the body and falls linearly above the temperature of the rating; every resistor makes a noise of $\sqrt{4kTRB}$, and above a corner at $1/2\pi RC$ (high values) or $R/2\pi L$ (low values) it is a capacitor or an inductor.

## Limits

- The preferred values of the E12 and E24 are tabulated (they are not exactly the rounded powers of $10^{1/n}$ for a few values), those of the E48 and above are the rounded powers.
- The temperature coefficient is not linear on a wide range, and the resistance also changes with ageing (a fraction of a per cent a year for a good film) and with the voltage across a very high resistor.
- The model of the high frequency is a first order one: a real part has a distributed structure (the film, the caps), and a wire-wound resistor is mostly an inductor.
- Low-frequency noise is added to the thermal one in carbon and thick-film parts ("excess" noise, proportional to the current), which does not appear in (2).
- The rating of a resistor on a board depends on the copper that cools it; the derating curve of the datasheet is for a stated mounting.

## Exercises

1. What resistor of the E24 is nearest to 3.17 kΩ, and what is the error?
2. A resistor of 47 kΩ is across a 300 K environment, measured in 10 kHz. What is its noise voltage?
3. At what frequency is a 10 kΩ resistor with 0.2 pF of stray capacitance 3 dB lower (for the capacitance only)?

### Solutions

1. The E24 has 3.0 and 3.3: the nearest to 3.17 is 3.3 kΩ (+4.1 %); 3.0 is −5.4 %. (The error of the series is up to 5 %: a precision part from the E96, 3.16 kΩ, is 0.3 % away.)
2. $v_n = \sqrt{4\cdot1.38\cdot10^{-23}\cdot300\cdot47\,000\cdot10\,000} = 2.79$ µV.
3. $f = 1/(2\pi RC) = 1/(2\pi\cdot10^4\cdot2\cdot10^{-13}) = 79.6$ MHz.
