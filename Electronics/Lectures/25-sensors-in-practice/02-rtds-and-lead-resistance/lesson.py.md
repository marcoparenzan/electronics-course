# 25.2 RTDs and lead resistance

**Question.** A platinum resistor of 100 Ω at 0 °C changes by only 0.385 Ω per kelvin. How does the resistance give the temperature, how much does the current that measures it also heat it, and how much do the wires to a sensor three metres away add to the reading with two, three or four wires?

**You need:** [chapter 18.2](../../18-sensors-measurement-and-tolerances/02-bridges-and-the-instrumentation-amplifier/lesson.m.md) (bridges) and [chapter 15.16](../../15-power-electronics/16-heat/lesson.m.md) (thermal resistance). **You get:** the Callendar–Van Dusen law and its inverse, the self-heating of the sensor, and the error of the two-wire, three-wire bridge and four-wire connections.

## The circuit

A bridge with the sensor in one arm, a fixed resistor of 100 Ω in the adjacent one and two arms of 100 Ω; the leads of the sensor have a resistance of their own.

| Symbol | Meaning | Value |
|---|---|---|
| $R_0$ | resistance at 0 °C | 100 Ω |
| $A$, $B$ | coefficients of the platinum | 3.9083·10⁻³ K⁻¹, −5.775·10⁻⁷ K⁻² |
| $R_L$ | resistance of one lead (3 m of thin wire) | 0.5 Ω |
| $\Delta R_L$ | mismatch between two leads | 0.02 Ω |
| $\delta$ | dissipation constant in still air | 5 mW/K (**chosen for the lesson**) |
| $V_s$ | bridge supply | 2.5 V |
| ADC | 16 bit over 2.5 V | 38 µV per step |

The coefficients are those of the standard for industrial platinum sensors; the lead values and the dissipation constant are chosen for the lesson.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 2.5 V',
    'wire 0,8 4,8',
    'resistor 4,8 8,8 R3 100',
    'resistor 8,8 8,3 Rt+2RL RTD',
    'wire 0,3 8,3',
    'ground 0,3',
], 'The sensor arm of the bridge: the leads add to the sensor')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Callendar–Van Dusen** for $T \ge 0$ °C:

$$R(T) = R_0\,(1 + AT + BT^2) \tag{1}$$

and its inverse, from the quadratic,

$$T = \frac{-A + \sqrt{A^2 - 4B\,(1 - R/R_0)}}{2B} \tag{2}$$

The sensitivity is $dR/dT = R_0(A + 2BT)$: 0.39 Ω/K at 0 °C and a little less when hot. A line with the 0 °C slope is **not** exact (the curve bends).

**Self-heating.** The current dissipates $P = I^2R$ in the sensor, which settles above the medium by $\Delta T = P/\delta$.

**Leads.** With two wires the leads add in series, $R_{meas} = R_t + 2R_L$, so the error is $2R_L/S$. In the three-wire bridge one lead goes in the sensor arm and the other in the adjacent arm, and the third carries only the sense current:

$$V_{out} = V_s\left(\frac{R_t + R_{L1}}{R_t + R_{L1} + R_3 + R_{L2}} - \frac12\right) \tag{3}$$

and the effect is cancelled for equal leads at the balance, left small elsewhere. The four-wire connection forces a current through two leads and senses the voltage with two others, with no current: the leads are out of the result.

## Compute

The curve, the self-heating, the lead error with two, three and four wires, and the bridge reading.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
R0, A, B = 100, 3.9083e-3, -5.775e-7
Rf = lambda T: R0*(1 + A*T + B*T**2)
Sf = lambda T: R0*(A + 2*B*T)
Tof = lambda R: (-A + np.sqrt(A**2 - 4*B*(1 - R/R0)))/(2*B)
print(f'R(0) = {Rf(0):.2f}, R(100) = {Rf(100):.2f}, R(200) = {Rf(200):.2f} ohm; sensitivity {Sf(0):.4f}, {Sf(100):.4f}, {Sf(200):.4f} ohm/K; inverse of R(137) = {Tof(Rf(137)):.4f} C')
Tl = (Rf(200) - R0)/Sf(0)
print(f'a straight line with the 0 C slope reads {Tl:.1f} C at 200 C (error {Tl - 200:.1f} K) and {(Rf(100) - R0)/Sf(0):.1f} C at 100 C (error {(Rf(100) - R0)/Sf(0) - 100:.2f} K)')
delta = 5e-3
for I in (0.2e-3, 1e-3, 2e-3, 5e-3):
    print(f'excitation {I*1e3:.1f} mA at 100 C: {I**2*Rf(100)*1e3:.2f} mW, self-heating {I**2*Rf(100)/delta:.3f} K, signal {I*Sf(100)*1e6:.0f} uV/K')
RL, dRL, Vs, R3 = 0.5, 0.02, 2.5, 100
def e3f(T):
    Rt = Rf(T); v = Vs*((Rt + RL)/(Rt + RL + R3 + RL + dRL) - 0.5); x = 0.5 + v/Vs
    return (R3*x/(1 - x) - Rt)/Sf(T)
for T in (0, 50, 100, 200):
    print(f'T = {T:3d} C: two wires error {2*RL/Sf(T):.2f} K; three-wire bridge (leads 0.5 and 0.52 ohm) error {e3f(T):.3f} K; four wires 0')
Tq = np.arange(0, 201, 5)
ee2 = 2*RL/Sf(Tq); ee3 = np.array([e3f(t) for t in Tq]); eli = (Rf(Tq) - R0)/Sf(0) - Tq
plt.figure()
plt.plot(Tq, ee2, color=ORANGE, linewidth=2)
plt.plot(Tq, ee3, color=BLUE, linewidth=2)
plt.plot(Tq, eli, color=GRAY, linewidth=2)
plt.xlabel('temperature (C)'); plt.ylabel('error (K)'); plt.title('RTD: error of two wires, of a three-wire bridge, and of a straight-line law'); plt.legend(['two wires', 'three-wire bridge', 'straight line (0 C slope)'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
R(0) = 100.00, R(100) = 138.51, R(200) = 175.86 ohm; sensitivity 0.3908, 0.3793, 0.3677 ohm/K; inverse of R(137) = 137.0000 C
a straight line with the 0 C slope reads 194.1 C at 200 C (error -5.9 K) and 98.5 C at 100 C (error -1.48 K)
excitation 0.2 mA at 100 C: 0.01 mW, self-heating 0.001 K, signal 76 uV/K
excitation 1.0 mA at 100 C: 0.14 mW, self-heating 0.028 K, signal 379 uV/K
excitation 2.0 mA at 100 C: 0.55 mW, self-heating 0.111 K, signal 759 uV/K
excitation 5.0 mA at 100 C: 3.46 mW, self-heating 0.693 K, signal 1896 uV/K
T =   0 C: two wires error 2.56 K; three-wire bridge (leads 0.5 and 0.52 ohm) error -0.051 K; four wires 0
T =  50 C: two wires error 2.60 K; three-wire bridge (leads 0.5 and 0.52 ohm) error -0.312 K; four wires 0
T = 100 C: two wires error 2.64 K; three-wire bridge (leads 0.5 and 0.52 ohm) error -0.578 K; four wires 0
T = 200 C: two wires error 2.72 K; three-wire bridge (leads 0.5 and 0.52 ohm) error -1.121 K; four wires 0
```

The platinum gives 100.00, 138.51 and 175.86 Ω at 0, 100 and 200 °C, with a sensitivity of 0.3908, 0.3793 and 0.3677 Ω/K; the inverse brings back 137.0000 °C exactly. A line with the slope at 0 °C reads 98.5 °C at 100 °C and 194.1 °C at 200 °C: **1.5 K and 5.9 K low**. The self-heating at 100 °C is 0.028 K for 1 mA, 0.11 K for 2 mA and **0.69 K for 5 mA**, and the signal grows with the current (379 µV/K for 1 mA). Two wires of 0.5 Ω add 1 Ω: an error of **2.56 K at 0 °C and 2.72 K at 200 °C**. The three-wire bridge, with leads of 0.50 and 0.52 Ω, leaves −0.05 K at the balance (0 °C), but −0.58 K at 100 °C and −1.12 K at 200 °C: the leads cancel only where the bridge is balanced. Four wires: none.

## Check

```python
assert abs(Rf(100) - 138.51) < 0.005 and abs(Rf(200) - 175.86) < 0.005 and abs(Tof(Rf(137)) - 137) < 1e-9, 'platinum curve'
assert abs(Tl - 194.1) < 0.1 and abs((Rf(100) - R0)/Sf(0) - 100 + 1.48) < 0.02, 'straight-line law'
assert abs(5e-3**2*Rf(100)/delta - 0.693) < 0.002 and abs(1e-3**2*Rf(100)/delta - 0.0277) < 0.001, 'self-heating'
assert abs(2*RL/Sf(0) - 2.56) < 0.01 and abs(ee3[0] + 0.051) < 0.002 and abs(ee3[-1]) > 1 and abs(ee3[-1]) < abs(ee2[-1]), 'leads'
assert abs(ee3[0]) < abs(ee3[20]) < abs(ee3[40]), 'the three-wire error grows away from the balance'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The platinum resistor is accurate and nearly linear, but not exactly: a straight line is wrong by several kelvin over 200 °C, and the quadratic inverse (2) removes it. The current that reads the sensor also heats it, and the compromise is 1 mA (0.03 K, 380 µV/K). The wires are in series with 0.385 Ω/K: 1 Ω of leads is **2.6 K**, hence the three- and four-wire connections. The three-wire bridge cancels the leads only at its balance; four wires cancel them at every temperature, at the cost of two more wires and a current source.

## Limits

- Callendar–Van Dusen below 0 °C has a third term, not used here; and above about 600 °C the sensor wire and the insulation change.
- The tolerance of the sensor (class A: ±0.15 K at 0 °C; class B: ±0.3 K) is part of the error and is often larger than the electronics'.
- The dissipation constant depends on the medium (it is 30 times larger in a stirred liquid than in still air) and on how the sensor is mounted.
- The leads that change with temperature (the resistance of copper rises by 0.4 % per kelvin) are not treated; the three-wire bridge still keeps a mismatch.
- The thermal response of the sensor (its time constant, from seconds to tens of seconds) is a different limit from the electrical one.

## Exercises

1. What resistance gives 250 °C for a Pt100 with the coefficients above?
2. What current gives 0.1 K of self-heating at 100 °C in still air?
3. How many metres of wire of 0.1 Ω/m give a two-wire error of 1 K at 0 °C?

### Solutions

1. $R = 100\,(1 + 0.97708 - 0.03609) = 194.10$ Ω.
2. $I = \sqrt{0.1\cdot5\cdot10^{-3}/138.51} = 1.9$ mA.
3. $R_{lead}$ total $= 0.3908$ Ω, so $0.3908/0.1/2 = 1.95$ m of each lead.
