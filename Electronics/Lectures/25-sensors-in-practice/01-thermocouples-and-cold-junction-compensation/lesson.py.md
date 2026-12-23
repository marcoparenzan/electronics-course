# 25.1 Thermocouples and cold-junction compensation

**Question.** Two dissimilar metals joined at one end make a voltage that depends on a *difference* of temperature, a few tens of microvolts per kelvin. How is that voltage turned into the temperature of the hot junction when the other end is at the room temperature of the terminals, how much does the room temperature matter, and what do the amplifier and the converter add to the error?

**You need:** [chapter 18.2](../../18-sensors-measurement-and-tolerances/02-bridges-and-the-instrumentation-amplifier/lesson.m.md) (instrumentation amplifier) and [chapter 18.3](../../18-sensors-measurement-and-tolerances/03-averaging-and-the-noise-floor/lesson.m.md) (noise and averaging). **You get:** the thermoelectric voltage and its sensitivity, the cold-junction compensation by a second sensor and the inversion of the curve, the error budget of the amplifier and the converter, and the bias resistor that signals a broken wire.

## The circuit

The hot junction, the wire (a resistance), and the input of the amplifier at the terminals, whose temperature $T_c$ is not zero.

| Symbol | Meaning | Value |
|---|---|---|
| $E(T)$ | voltage against a reference at 0 °C | $a_1T + a_2T^2$ with $a_1$ = 39.5 µV/K, $a_2$ = 0.0085 µV/K² |
| $R_{tc}$ | resistance of the thermocouple wire | 100 Ω |
| $T_c$ | temperature of the terminals | 25 °C (sensor reading 25.5 °C) |
| $G$ | gain for 0 to 500 °C into 0 to 5 V | 228 |
| $V_{os}$ | offset of the amplifier | 20 µV |
| ADC | 12 bit, 5 V | 1.22 mV per step |
| $R_{bias}$ | resistor from the input to 5 V that signals a broken wire | 10 MΩ or 100 MΩ |

The polynomial, the wire and the amplifier values are **chosen for the lesson** (the sensitivity is that of a type K thermocouple); the real curves are tabulated in higher-order polynomials in the standards.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 E(T) - E(Tc)',
    'wire 0,8 3,8',
    'resistor 3,8 7,8 Rtc 100',
    'resistor 7,8 7,3 Rin amplifier',
    'wire 0,3 7,3',
    'ground 0,3',
], 'A thermocouple: the voltage is a difference between the hot junction and the terminals')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Seebeck voltage.** The circuit with the two metals produces $V = E(T_{hot}) - E(T_c)$, with $E$ the curve against a junction at 0 °C. The **sensitivity** is $S(T) = dE/dT = a_1 + 2a_2T$: a few tens of µV/K, which changes a little with the temperature.

**Cold-junction compensation.** The terminals are a second junction, at $T_c$. We measure $T_c$ with another sensor, add $E(T_c)$ to the reading and invert the curve:

$$E(T) = V + E(T_c), \qquad T = \frac{-a_1 + \sqrt{a_1^2 + 4a_2E}}{2a_2}\ \ (E \text{ in µV}) \tag{1}$$

**Error.** An error $\delta T_c$ in the sensor and an offset $V_{os}$ of the amplifier enter as a voltage, and the error in temperature is that voltage over the sensitivity at the hot junction:

$$\delta T = \frac{S(T_c)\,\delta T_c + V_{os} + V_{q}/2}{S(T)} \tag{2}$$

with $V_q$ the step of the converter referred to the input.

**Broken wire.** A resistor $R_{bias}$ to the supply pushes a current $I = V_{cc}/R_{bias}$ through the wire resistance, a bias error $I R_{tc}$; when the wire opens the input goes to the supply and the converter saturates.

## Compute

The curve, the error of ignoring the terminals, the error with the compensation, and the budget of the chain.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
a1, a2 = 39.5, 0.0085
E = lambda T: a1*T + a2*T**2
S = lambda T: a1 + 2*a2*T
Tof = lambda e: (-a1 + np.sqrt(a1**2 + 4*a2*e))/(2*a2)
Tc, Tcm = 25, 25.5
print(f'E(100) = {E(100)*1e-3:.3f} mV, E(300) = {E(300)*1e-3:.3f} mV, E(500) = {E(500)*1e-3:.3f} mV; sensitivity {S(25):.1f} uV/K at 25 C, {S(300):.1f} at 300 C, {S(500):.1f} at 500 C')
for T in (100, 300, 500):
    V = E(T) - E(Tc)
    Tn = Tof(V); Tk = Tof(V + E(Tcm))
    print(f'T = {T:3d} C: voltage {V*1e-3:.3f} mV; ignoring the terminals reads {Tn:.1f} C (error {Tn - T:.1f} K); compensated with a 0.5 K error reads {Tk:.2f} C (error {Tk - T:.2f} K)')
G = 5/(E(500)*1e-6); Vq = 5/4096/228*1e6
print(f'gain for 5 V at 500 C: {G:.1f}; one converter step is {Vq:.2f} uV at the input = {Vq/S(500):.3f} K at 500 C')
for T in (100, 300, 500):
    dT = (S(Tc)*0.5 + 20 + Vq/2)/S(T)
    print(f'T = {T:3d} C: worst error from the terminal sensor (0.5 K), the offset (20 uV) and the quantisation: {dT:.2f} K')
Rtc, Vcc = 100, 5
for Rb in (10e6, 100e6):
    print(f'bias {Rb*1e-6:3.0f} Mohm: current {Vcc/Rb*1e9:.0f} nA, error {Vcc/Rb*Rtc*1e6:.1f} uV = {Vcc/Rb*Rtc*1e6/S(300):.2f} K at 300 C; open wire: the input goes to {Vcc:.1f} V')
Ta = np.arange(0, 51, 2); Tt = 300
en = np.array([Tof(E(Tt) - E(t)) - Tt for t in Ta])
ek = np.array([Tof(E(Tt) - E(t) + E(t + 0.5)) - Tt for t in Ta])
plt.figure()
plt.plot(Ta, en, color=ORANGE, linewidth=2)
plt.plot(Ta, ek, color=BLUE, linewidth=2)
plt.xlabel('temperature of the terminals (C)'); plt.ylabel('error at 300 C (K)'); plt.title('Reading a thermocouple: without and with the cold-junction compensation'); plt.legend(['terminals ignored', 'compensated, 0.5 K sensor error'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
E(100) = 4.035 mV, E(300) = 12.615 mV, E(500) = 21.875 mV; sensitivity 39.9 uV/K at 25 C, 44.6 at 300 C, 48.0 at 500 C
T = 100 C: voltage 3.042 mV; ignoring the terminals reads 75.8 C (error -24.2 K); compensated with a 0.5 K error reads 100.48 C (error 0.48 K)
T = 300 C: voltage 11.622 mV; ignoring the terminals reads 277.6 C (error -22.4 K); compensated with a 0.5 K error reads 300.45 C (error 0.45 K)
T = 500 C: voltage 20.882 mV; ignoring the terminals reads 479.2 C (error -20.8 K); compensated with a 0.5 K error reads 500.42 C (error 0.42 K)
gain for 5 V at 500 C: 228.6; one converter step is 5.35 uV at the input = 0.112 K at 500 C
T = 100 C: worst error from the terminal sensor (0.5 K), the offset (20 uV) and the quantisation: 1.03 K
T = 300 C: worst error from the terminal sensor (0.5 K), the offset (20 uV) and the quantisation: 0.96 K
T = 500 C: worst error from the terminal sensor (0.5 K), the offset (20 uV) and the quantisation: 0.89 K
bias  10 Mohm: current 500 nA, error 50.0 uV = 1.12 K at 300 C; open wire: the input goes to 5.0 V
bias 100 Mohm: current 50 nA, error 5.0 uV = 0.11 K at 300 C; open wire: the input goes to 5.0 V
```

The curve gives 4.035, 12.615 and 21.875 mV at 100, 300 and 500 °C, with a sensitivity of 39.9, 44.6 and 48.0 µV/K. At room temperature of the terminals (25 °C) the thermocouple at 300 °C gives only 11.622 mV, and a reader that ignores the terminals says 277.6 °C: **22.4 K too low**, 24.2 K at 100 °C. With the compensation and a sensor wrong by 0.5 K the error is 0.45 K (0.48 K at 100 °C, 0.42 K at 500 °C). The chain adds the offset of 20 µV and half a converter step (5.35 µV at the input for a gain of 228): in total a worst case of **1.03 K at 100 °C, 0.96 K at 300 °C and 0.89 K at 500 °C**, mostly the offset. The bias resistor of 10 MΩ costs 50 µV (1.12 K at 300 °C); 100 MΩ costs 5 µV (0.11 K), and both push the input to the supply if the wire opens.

## Check

```python
assert abs(E(300)*1e-3 - 12.615) < 1e-3 and abs(Tof(E(437.5)) - 437.5) < 1e-9, 'curve and its inverse'
assert abs(Tof(E(300) - E(25)) - 277.6) < 0.05 and abs(Tof(E(300) - E(25) + E(Tcm)) - 300 - 0.45) < 0.01, 'terminals ignored and compensated'
assert abs((S(25)*0.5 + 20 + Vq/2)/S(100) - 1.03) < 0.01 and abs((S(25)*0.5 + 20 + Vq/2)/S(500) - 0.89) < 0.01, 'error budget'
assert abs(5/1e8*100*1e6 - 5) < 1e-9 and abs(5/1e7*100*1e6/S(300) - 1.12) < 0.01, 'bias resistor'
assert np.max(np.abs(ek)) < 0.5 and np.min(en) < -20, 'compensation holds over the range of the terminals'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A thermocouple makes a voltage proportional (nearly) to the *difference* between the hot junction and the terminals, about 40 µV/K, so the terminals are a junction too and their temperature must be measured and added: ignoring a room at 25 °C reads 22 K too low at 300 °C. With a compensation sensor good to 0.5 K the error is 0.45 K; the rest of the budget is the offset of the amplifier, which at microvolt scale is as important as the sensor, then the step of the converter. A bias resistor to the supply tells a broken wire from a cold reading, and costs a current times the wire resistance: use a large value.

## Limits

- A quadratic is a model for the lesson. The standard curves are polynomials of the ninth degree or more, in two ranges, and the sensitivity is not the same for the other types (J, T, E, N, S).
- The compensation assumes the terminals and the sensor are at the same temperature: a gradient across a terminal block, or self-heating of the amplifier next to it, is an error that no formula removes; an isothermal block is part of the design.
- The extension wire between the thermocouple and the terminals must be of the same type or of a compensating alloy, otherwise there is another junction.
- Thermocouple wires pick up mains and noise over a long run; the amplifier needs a common-mode input range and filters, and the converter should average (chapter 18.3).
- The accuracy of the thermocouple itself (a tolerance of 1.5 K or 0.4 %) is larger than the electronics' error here.

## Exercises

1. With the terminals at 40 °C what does a reader that ignores them say for a junction at 200 °C (the same curve)?
2. How many µV of offset gives 0.1 K at 300 °C?
3. What current through 100 Ω gives 0.5 K at 500 °C?

### Solutions

1. $V = E(200) - E(40) = 8\,240 - 1\,593.6 = 6\,646.4$ µV; the inverse gives 162.6 °C, so 37.4 K low.
2. $0.1\cdot44.6 = 4.46$ µV.
3. $0.5\cdot48.0 = 24$ µV, so $24\,\mu V/100\ \Omega = 0.24$ µA.
