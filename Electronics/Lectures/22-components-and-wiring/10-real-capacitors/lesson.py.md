# 22.10 Real capacitors

**Question.** A ceramic capacitor of 22 µF is marked X7R. What does it give with 5 V across it, at 85 °C, after ten years? An electrolytic of 1000 µF has an ESR of 0.1 Ω and carries a ripple of 1.5 A: how long does it live at 65 °C and at 85 °C? Which of the two makes the smaller ripple on a 100 kHz supply? And what voltage comes back after a capacitor has been charged and shorted?

**You need:** [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md), [chapter 22.9](../09-real-resistors/lesson.m.md) and [chapter 19.5](../../19-lines-coupling-and-decoupling/05-decoupling-and-ground-bounce/lesson.m.md). **You get:** the loss of capacitance of a ceramic dielectric with the bias, the temperature and the age; the electrolytic with its ESR, the heating by the ripple current and its life with the doubling-per-10-K rule; the ripple voltage as the sum of an ESR step and a charge ramp; the leakage and the dielectric absorption.

## The circuit

A capacitor with its parasitic elements (series resistance ESR and inductance ESL, leakage in parallel) fed by a square ripple current, as at the output of a switching supply.

| Symbol | Meaning | Value |
|---|---|---|
| ceramic | $C_0$, $V_h$ (bias at which it loses half), ESR | 22 µF X7R, 6 V, 5 mΩ |
| aging | X7R, per decade of hours | −2.5 % |
| temperature | X7R, Y5V at the ends | −15 % over 100 K, −82 % over 60 K (quadratic) |
| electrolytic | $C$, ESR, $L_0$ at 105 °C, $\theta$ | 1000 µF, 0.1 Ω, 2000 h, 40 K/W |
| ripple | square current, frequency | ±1.5 A, 100 kHz |
| DA | dielectric absorption of film, X7R, electrolytic | 0.1 %, 2.5 %, 10 % |

The shapes and the numbers are **chosen for the lesson**: the dependence on the bias, on the temperature and on the age follows the trend of real parts (the details change with the size of the case and the maker), and the datasheet of the part gives the curves.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 V',
    'resistor 0,8 4,8 ESR',
    'inductor 4,8 7,8 ESL',
    'capacitor 7,8 7,3 C',
    'resistor 10,8 10,3 R_leak',
    'wire 7,8 10,8',
    'wire 0,3 10,3',
    'ground 0,3',
], 'A real capacitor: C with its series resistance and inductance and a leakage in parallel')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Ceramic.** The capacitance of a class 2 dielectric (X7R, Y5V) is a product of factors:

$$C = \frac{C_0}{1 + (V/V_h)^2}\cdot\bigl[1 - k_T\bigl(\tfrac{T - 25}{\Delta T}\bigr)^2\bigr]\cdot\bigl[1 - 0.025\,\log_{10}(t/1\ \mathrm h)\bigr] \tag{1}$$

with the loss of bias, the temperature curve ($k_T$ = 0.15 over $\Delta T$ = 100 K for X7R; 0.82 over 60 K for Y5V) and the aging after the last heating of the part ($t$ in hours). A class 1 dielectric (C0G) has none of the three.

**Electrolytic.** The ripple current heats the core by $\Delta T = I_{rms}^2\,\mathrm{ESR}\,\theta$, and the life, from the rating $L_0$ at 105 °C, doubles for every 10 K of cooler core:

$$L = L_0\cdot 2^{(105 - T_a - \Delta T)/10} \tag{2}$$

**Ripple.** A square current $\pm I$ of period $T_s$ through $C$ with $\mathrm{ESR}$ makes a voltage

$$\Delta V_{pp} \approx 2\,I\,\mathrm{ESR} + \frac{I\,T_s}{2\,C} \tag{3}$$

the first term a square wave (the resistance), the second a triangle (the charge). Which is the larger depends on the capacitor: electrolytics are limited by their ESR, ceramics by their capacitance.

**Dielectric absorption.** After a long charge and a short discharge, the charge stored in the slow part of the dielectric ($C_a$, with a time constant of minutes) returns: the open-circuit voltage comes back to $\mathrm{DA}\cdot V_0$.

## Compute

The ceramic after bias, temperature and age; the electrolytic life; the ripple, by formula and by simulation; the leakage.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
C0, Vh = 22e-6, 6.0
fb = lambda V: 1/(1 + (V/Vh)**2)
fx = lambda T: 1 - 0.15*((T - 25)/100)**2
fy = lambda T: 1 - 0.82*((T - 25)/60)**2
fa = lambda t: 1 - 0.025*np.log10(t)
print(f'bias: {100*fb(3.3):.0f} % of C at 3.3 V, {100*fb(5):.0f} % at 5 V, {100*fb(12):.0f} % at 12 V')
print(f'temperature: X7R {100*(fx(85) - 1):.1f} % at 85 C, {100*(fx(125) - 1):.1f} % at 125 C; Y5V {100*(fy(85) - 1):.1f} % at 85 C')
print(f'aging of X7R: {100*(fa(1000) - 1):.1f} % after 1000 h, {100*(fa(87600) - 1):.1f} % after 10 years')
Cw = C0*fb(5)*fx(85)*fa(87600)
print(f'22 uF X7R at 5 V, 85 C, after 10 years: {1e6*Cw:.2f} uF ({100*Cw/C0:.0f} % of the marking)')
Ce, ESRe, L0, th, I = 1000e-6, 0.1, 2000.0, 40.0, 1.5
life = lambda Ta, I: L0*2.0**((105 - Ta - I**2*ESRe*th)/10)
print(f'electrolytic: core rise {I**2*ESRe*th:.1f} K at {I:.1f} A, {(2*I)**2*ESRe*th:.1f} K at {2*I:.1f} A')
for Ta in (40, 65, 85, 105):
    print(f'  ambient {Ta:3d} C: life {life(Ta, I):7.0f} h ({life(Ta, I)/8766:.1f} years) at 1.5 A; {life(Ta, 2*I):7.0f} h at 3 A')
f = 100e3; Ts = 1/f; N = 1000; dt = Ts/N
def ripple(C, ESR, I):
    vc, v = 0.0, []
    for p in range(4):
        for q in range(N):
            i = I if q < N//2 else -I
            vc += dt*i/C; v.append(vc + ESR*i)
    r = np.array(v[2*N:]); return r - r.mean()
rc = ripple(Ce, ESRe, I); rs = ripple(Cw, 0.005, I)
print(f'ripple pp at 100 kHz: electrolytic 1000 uF/0.1 ohm: {1e3*(rc.max() - rc.min()):.1f} mV (formula {1e3*(2*I*ESRe + I*Ts/(2*Ce)):.1f} mV); ceramic {1e6*Cw:.1f} uF/5 mohm: {1e3*(rs.max() - rs.min()):.1f} mV (formula {1e3*(2*I*0.005 + I*Ts/(2*Cw)):.1f} mV)')
Ileak = 0.01*Ce*16
print(f'electrolytic leakage 0.01 CV at 16 V: {1e6*Ileak:.0f} uA, R = {16/Ileak/1e3:.0f} kohm, tau = {16/Ileak*Ce:.0f} s; DA recovers {10*0.001:.2f} V (film), {10*0.025:.2f} V (X7R), {10*0.10:.2f} V (electrolytic) from 10 V')
t = np.arange(2*N)*dt*1e6
plt.figure()
plt.plot(t, 1e3*rc, color=ORANGE, linewidth=2)
plt.plot(t, 1e3*rs, color=BLUE, linewidth=2)
plt.xlabel('time (us)'); plt.ylabel('ripple voltage (mV)'); plt.title('Same ripple current: the ESR makes a square wave, the capacitance a triangle'); plt.legend(['electrolytic', 'ceramic'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
bias: 77 % of C at 3.3 V, 59 % at 5 V, 20 % at 12 V
temperature: X7R -5.4 % at 85 C, -15.0 % at 125 C; Y5V -82.0 % at 85 C
aging of X7R: -7.5 % after 1000 h, -12.4 % after 10 years
22 uF X7R at 5 V, 85 C, after 10 years: 10.76 uF (49 % of the marking)
electrolytic: core rise 9.0 K at 1.5 A, 36.0 K at 3.0 A
  ambient  40 C: life   97006 h (11.1 years) at 1.5 A;   14929 h at 3 A
  ambient  65 C: life   17148 h (2.0 years) at 1.5 A;    2639 h at 3 A
  ambient  85 C: life    4287 h (0.5 years) at 1.5 A;     660 h at 3 A
  ambient 105 C: life    1072 h (0.1 years) at 1.5 A;     165 h at 3 A
ripple pp at 100 kHz: electrolytic 1000 uF/0.1 ohm: 307.5 mV (formula 307.5 mV); ceramic 10.8 uF/5 mohm: 711.7 mV (formula 711.7 mV)
electrolytic leakage 0.01 CV at 16 V: 160 uA, R = 100 kohm, tau = 100 s; DA recovers 0.01 V (film), 0.25 V (X7R), 1.00 V (electrolytic) from 10 V
```

A ceramic of 22 µF marked X7R gives 77 % of its capacitance at 3.3 V, 59 % at 5 V and 20 % at 12 V; at 85 °C it loses 5.4 % more (an Y5V would lose 82 %), and 12.4 % after ten years of aging: **10.8 µF, 49 % of the marking**. The electrolytic of 1000 µF with 1.5 A of ripple warms its core by 9 K and lasts 17 000 h (2 years) at 65 °C, 4300 h (6 months) at 85 °C and 11 years at 40 °C; with twice the ripple the heating is four times larger (36 K) and the life is six times shorter at 65 °C. On the same ripple of ±1.5 A at 100 kHz the electrolytic makes 307 mV pp, almost all of it the ESR (300 mV, a square wave), and the ceramic, with its 10.8 µF and 5 mΩ, makes 712 mV, almost all of it the **charge** (a triangle of 697 mV): the large capacitance of the electrolytic is useless at this frequency, and the ceramic has lost half of its capacitance. A capacitor charged to 10 V and shorted returns 0.01 V (film), 0.25 V (X7R) or 1 V (electrolytic) when the short is removed: the dielectric absorption, harmless for a bypass, a problem in a sample-and-hold or an integrator.

## Check

```python
assert abs(fb(5) - 0.590) < 0.002 and abs(100*(fx(85) - 1) + 5.4) < 0.05 and abs(100*(fy(85) - 1) + 82) < 0.5 and abs(100*(fa(87600) - 1) + 12.4) < 0.1, 'factors'
assert abs(1e6*Cw - 10.76) < 0.02, 'effective capacitance'
assert abs(life(65, I) - 17148) < 5 and abs(life(85, I)/life(65, I) - 0.25) < 1e-9 and life(65, 2*I) < life(65, I)/6, 'life'
assert abs(1e3*(rc.max() - rc.min()) - 307.5) < 1 and abs(1e3*(rs.max() - rs.min()) - 711.7) < 2, 'ripple by simulation'
assert abs((rc.max() - rc.min())/(2*I*ESRe + I*Ts/(2*Ce)) - 1) < 0.01 and abs((rs.max() - rs.min())/(2*I*0.005 + I*Ts/(2*Cw)) - 1) < 0.01, 'ripple matches the formula'
assert 1e3*(rs.max() - rs.min()) > 1e3*(rc.max() - rc.min()) and abs(Ileak - 0.16e-3) < 1e-12, 'the ceramic is limited by its capacitance'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The marking of a capacitor is its capacitance with no bias, at 25 °C, when new. A class 2 ceramic loses capacitance with the voltage (here 41 % at 5 V), with the temperature (5 % at 85 °C for X7R, 82 % for Y5V) and with the time (2.5 % per decade of hours): the 22 µF of the question are 10.8 µF in the worst case, and a design must use that value. An electrolytic has a large capacitance and a large ESR, so its ripple is a square wave of $2I\cdot\mathrm{ESR}$, and its life is set by the heating of the ripple current and the ambient: it doubles for every 10 K cooler. A ceramic has a small ESR but a limited capacitance: its ripple is the triangle $IT_s/2C$. Neither alone is the answer at high ripple; in practice they are used in parallel, and the ceramic takes the frequencies at which the electrolytic is only a resistor (chapter 19.5).

## Limits

- The factors of (1) are an illustration of the trend. The loss with the bias depends on the thickness of the dielectric and on the case size, and the datasheet of the maker gives the curve; some parts lose 80 % at the rated voltage.
- Aging of a class 2 dielectric restarts after a heating above the Curie point (soldering): the percentage per decade is counted from that moment.
- The ESR of an electrolytic rises when it is cold (several times at −20 °C) and with age; the heating is computed with its value at the working temperature.
- ESL is neglected: above the self-resonance frequency, a few MHz for a large capacitor and some tens of MHz for a small ceramic, a capacitor is an inductor (chapter 19.5).
- The model of the absorption with one slow branch is the simplest: the real response is spread on many time constants.
- A ceramic capacitor can also be microphonic (piezoelectric): a class 2 dielectric changes its voltage with a mechanical stress.

## Exercises

1. A capacitor X7R of 4.7 µF has $V_h$ = 4 V. What capacitance has it at 3.3 V?
2. An electrolytic of 105 °C and 5000 h works at 75 °C with 10 K of core heating. What is its life?
3. A ripple of ±3 A at 200 kHz flows in a ceramic of 10 µF and 2 mΩ. What is the ripple, peak to peak?

### Solutions

1. $4.7/(1 + (3.3/4)^2) = 4.7/1.681 = 2.80$ µF (60 %).
2. $5000\cdot2^{(105 - 75 - 10)/10} = 5000\cdot4 = 20\,000$ h.
3. $2\cdot3\cdot0.002 + 3\cdot5\cdot10^{-6}/(2\cdot10^{-5}) = 0.012 + 0.75 = 0.76$ V ($T_s = 5$ µs).
