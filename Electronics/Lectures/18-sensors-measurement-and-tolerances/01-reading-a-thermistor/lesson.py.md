# 18.1 Reading a thermistor

**Question.** A 10 kΩ thermistor and one resistor make a temperature sensor for a 12-bit converter. Which resistor, how fine a temperature step can the converter see, and what does the current that reads the sensor do to the sensor?

**You need:** [chapter 1.4](../../01-circuits-constant-in-time/04-series-parallel-voltage-divider/lesson.m.md) and [chapter 12.7](../../12-digital-electronics/07-analogue-to-digital/lesson.m.md). **You get:** the resistance of an NTC thermistor against temperature, the best divider and its sensitivity, the temperature error that self-heating adds, the resolution set by the converter, and what a parallel resistor does for linearity.

## The circuit

The thermistor $R_T$ sits between the output and ground, the fixed resistor $R_f$ between the reference and the output; a 12-bit converter reads the output.

| Symbol | Meaning | Value |
|---|---|---|
| $R_0$ | thermistor resistance at $T_0 = 25\,^\circ$C | 10 kΩ |
| $\beta$ | material constant | 3950 K |
| $V_{ref}$ | reference and converter full scale | 3.3 V |
| $R_f$ | fixed resistor | to be chosen |
| $\delta$ | dissipation constant | 2 mW/K |
| $N$ | converter bits | 12 |

None of these numbers comes from a datasheet: they are values **chosen for the lesson**, of the size common for this kind of part.

```python
from circuits import schematic

schematic([
    'terminal 0,7 @left V_{ref}',
    'wire 0,7 3,7',
    'resistor 3,7 3,4.6 R_f',
    'dot 3,4.6',
    'wire 3,4.6 5.5,4.6',
    'terminal 5.5,4.6 @right ADC',
    'resistor 3,4.6 3,2 R_T',
    'ground 3,2',
], 'The thermistor divider')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

For an NTC thermistor, with $T$ in kelvin, the usual two-parameter model is

$$R_T(T) = R_0\,\exp\!\left[\beta\left(\frac1T - \frac1{T_0}\right)\right] \tag{1}$$

The resistance falls by a large factor over a few tens of degrees. The divider turns it into a voltage:

$$V_{out} = V_{ref}\,\frac{R_T}{R_T + R_f} \tag{2}$$

The sensitivity follows from $dR_T/dT = -\beta R_T/T^2$:

$$S = \frac{dV_{out}}{dT} = -\,\frac{V_{ref}\,\beta}{T^2}\cdot\frac{R_T R_f}{(R_T + R_f)^2} \tag{3}$$

The last factor is largest, equal to $\tfrac14$, when $R_T = R_f$. So at the temperature where the sensor is read best

$$|S|_{max} = \frac{V_{ref}\,\beta}{4\,T^2} \tag{4}$$

A converter with $N$ bits has a step $V_{ref}/2^N$, and the smallest temperature change it can tell apart is

$$\Delta T_{min} = \frac{V_{ref}/2^N}{|S|} \tag{5}$$

The current that reads the sensor heats it: the power $P = V_{out}^2/R_T$ raises the body of the thermistor above its surroundings by $P/\delta$, and the resistance then belongs to the **warmer** body, so

$$T_{body} = T_{amb} + \frac{P(T_{body})}{\delta} \tag{6}$$

which is solved by repeating the substitution.

## Compute

The model (1)-(3) as functions of the temperature in kelvin.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
R0, T0, beta, Vref, delta, nbits = 10e3, 298.15, 3950.0, 3.3, 2e-3, 12

def Rntc(T):
    return R0*np.exp(beta*(1/T - 1/T0))

def divider(T, Rf):
    return Vref*Rntc(T)/(Rntc(T) + Rf)

def sens(T, Rf):
    return -Vref*beta/T**2*Rntc(T)*Rf/(Rntc(T) + Rf)**2
```

### The resistance

Five temperatures, and the curve on a logarithmic axis: it is nearly a straight line, which is what (1) says when $\ln R$ is plotted against $1/T$.

```python
Tc = np.arange(-20, 80.5, 0.5)
T = Tc + 273.15
for t in (-20, 0, 25, 50, 80):
    print(f'{t:5.0f} C  {Rntc(t + 273.15):9.1f} ohm')
plt.figure()
plt.semilogy(Tc, Rntc(T), color=BLUE, linewidth=2)
plt.xlabel('temperature (C)'); plt.ylabel('resistance (ohm)'); plt.title('A thermistor changes by a factor of 80 in 100 degrees')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
  -20 C   105384.7 ohm
    0 C    33620.6 ohm
   25 C    10000.0 ohm
   50 C     3588.2 ohm
   80 C     1270.3 ohm
```

### Which resistor

Five values of $R_f$. A small one favours the warm end, a large one the cold end; $R_f = R_0$ makes the last factor of (3) largest at 25 °C, as (4) says; the factor $1/T^2$ moves the true peak a few degrees lower (about 18 °C on the plot).

```python
Rfs = np.array([2.2, 4.7, 10, 22, 47])*1e3
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1)
for Rf in Rfs:
    plt.plot(Tc, divider(T, Rf), linewidth=1.5)
plt.ylabel('V_out (V)'); plt.title('Output voltage for five fixed resistors')
plt.subplot(2, 1, 2)
for Rf in Rfs:
    plt.plot(Tc, -1000*sens(T, Rf), linewidth=1.5)
plt.xlabel('temperature (C)'); plt.ylabel('sensitivity (mV/K)'); plt.legend(['2.2k', '4.7k', '10k', '22k', '47k'])
plt.show()
Smax = Vref*beta/(4*T0**2)
print(f'best sensitivity at 25 C: formula {1000*Smax:.2f} mV/K, at Rf = 10k: {-1000*sens(T0, 10e3):.2f} mV/K')
```

![Figure 3](lesson.py_images/cell-009-1.png)

```text
best sensitivity at 25 C: formula 36.66 mV/K, at Rf = 10k: 36.66 mV/K
```

### What the converter sees, and what the current does

For $R_f = 10$ kΩ, the temperature step (5) of a 12-bit converter at 25 °C, and the self-heating (6) at three ambient temperatures.

```python
Rf = 10e3
lsb = Vref/2**nbits
dTmin = lsb/abs(sens(T0, Rf))
print(f'LSB {1000*lsb:.3f} mV -> temperature step {dTmin:.4f} K at 25 C')
rise = []
for Ta in (273.15, 298.15, 323.15):
    Tb = Ta
    for k in range(30):
        r = Rntc(Tb)
        v = Vref*r/(r + Rf)
        Tb = Ta + v**2/r/delta
    rise.append(Tb - Ta)
print('self-heating at 0, 25, 50 C: %.3f  %.3f  %.3f K' % tuple(rise))
```

```text
LSB 0.806 mV -> temperature step 0.0220 K at 25 C
self-heating at 0, 25, 50 C: 0.096  0.136  0.106 K
```

The converter can tell apart 0.022 K, but reading the sensor already warms it by 0.14 K at 25 °C: **the reading current is a larger error than the converter step**. A smaller reference, a larger $R_f$ or a switched reference that is on only while converting would shrink it; each costs sensitivity or complexity.

### Straightening the curve

A resistor $R_p$ in parallel with the thermistor makes the curve straighter and the sensitivity smaller. The nonlinearity below is the largest distance from the best straight line, as a percentage of the span of the output, between 0 and 50 °C; the first row is no resistor at all (the printed 10¹² Ω stands for infinity) and 32.7 kΩ is the best value found by a scan.

```python
Tl = np.arange(0, 50.5, 0.5)
Tk = Tl + 273.15
Gp = np.array([0, 1/47e3, 1/32.7e3, 1/22e3, 1/10e3])
nl, sl = [], []
for g in Gp:
    req = 1/(1/Rntc(Tk) + g)
    v = Vref*req/(req + Rf)
    c = np.polyfit(Tl, v, 1)
    nl.append(np.max(np.abs(v - np.polyval(c, Tl)))/(v.max() - v.min())*100)
    sl.append(c[0]*1000)
    print(f'Rp = {round(1/max(g, 1e-12)):>7}   nonlinearity {nl[-1]:.2f} % of span   slope {sl[-1]:6.2f} mV/K')
```

```text
Rp = 1000000000000   nonlinearity 3.92 % of span   slope -34.64 mV/K
Rp =   47000   nonlinearity 2.46 % of span   slope -28.22 mV/K
Rp =   32700   nonlinearity 1.88 % of span   slope -25.98 mV/K
Rp =   22000   nonlinearity 2.70 % of span   slope -22.93 mV/K
Rp =   10000   nonlinearity 4.89 % of span   slope -15.44 mV/K
```

The best parallel resistor halves the nonlinearity (3.9 % to 1.9 % of span) and costs a quarter of the sensitivity. The straightening is modest; a better cure is to **invert (1) in software**.

### Inverting the model

The processor knows $V_{ref}$, $R_f$, $R_0$, $\beta$ and $T_0$. From the converter code it computes $V_{out}$, then $R_T = R_f V_{out}/(V_{ref} - V_{out})$, then

$$T = \left[\frac1{T_0} + \frac1\beta \ln\frac{R_T}{R_0}\right]^{-1} \tag{7}$$

Here the voltage is rounded to the converter step first, so the remaining error is the quantisation alone.

```python
v = divider(Tk, Rf)
vq = np.round(v/lsb)*lsb
Rm = Rf*vq/(Vref - vq)
Tm = 1/(1/T0 + np.log(Rm/R0)/beta) - 273.15
err = Tm - Tl
print(f'largest error after inversion: {np.max(np.abs(err)):.4f} K')
plt.figure()
plt.plot(Tl, 1000*err, color=BLUE, linewidth=1.5)
plt.xlabel('temperature (C)'); plt.ylabel('error (mK)'); plt.title('Quantisation is the only error left')
plt.show()
```

![Figure 4](lesson.py_images/cell-015-1.png)

```text
largest error after inversion: 0.0145 K
```

## Check

Formula (4) against the model, the resolution, the self-heating, and the straightening.

```python
assert abs(Rntc(T0) - 10e3) < 1e-6, 'R at T0'
assert abs(-sens(T0, 10e3) - Smax) < 1e-9, '(4)'
assert abs(dTmin - 0.022) < 0.001, '(5)'
assert abs(rise[1] - 0.136) < 0.002, '(6)'
assert nl[2] < nl[0], 'a parallel resistor straightens'
assert abs(sl[2]) < abs(sl[0]), 'and costs sensitivity'
assert np.max(np.abs(err)) < 0.03, '(7)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Take $R_f$ equal to the thermistor resistance in the middle of the range, 10 kΩ here: the sensitivity is then $V_{ref}\beta/4T^2 = 36.7$ mV/K at 25 °C and the 12-bit converter sees steps of 0.022 K. The reading current heats the thermistor by 0.14 K, more than that step, so the power in the sensor, not the converter, limits the accuracy; and inverting the model in software straightens the curve better than any resistor.

## Limits

- The $\beta$ model (1) is a **two-parameter** fit: over a wide range the real curve departs from it by tenths of a kelvin, and a three-parameter law is used then. The numbers above are those of the model, not of a part.
- The tolerance of the thermistor ($R_0$ and $\beta$) and of $R_f$ is not applied; it is the subject of chapters 18.4 and 18.5.
- The dissipation constant $\delta$ depends on the mounting, in air or in a liquid, by a large factor; 2 mW/K is a value chosen for the lesson.
- The converter is ideal apart from the step: no offset, gain error, noise or reference drift.

## Exercises

1. With $R_f = 10$ kΩ, what is the sensitivity at 0 °C and at 50 °C? Compare with the plot.
2. How large must $R_f$ be to cut the self-heating at 25 °C to 0.03 K? What does it do to the sensitivity?
3. Redo the inversion for a 10-bit converter. By what factor does the largest error grow?

### Solutions

1. From (3) with $R_T(0\,^\circ C) = 33.6$ kΩ: $S = 30.9$ mV/K, and $S = 24.3$ mV/K at 50 °C (3.6 kΩ). The maximum, 36.7 mV/K, is at 25 °C.
2. The heating is $P/\delta$ with $P = V_{out}^2/R_T$. Solving (6) for several values gives 0.060 K at $R_f = 20$ kΩ, 0.034 K at 30 kΩ and 0.029 K at 33 kΩ, where the sensitivity is 26.2 mV/K: 71 % of the maximum. A larger resistor reduces the heating faster than the sensitivity; $R_f = 1$ kΩ would be worse, 0.46 K, because it puts more voltage across the thermistor. Lowering $V_{ref}$ cuts the heating by its square and the sensitivity only by its first power, and is the better knob when the converter allows it.
3. A 10-bit step is four times larger, so the largest error grows by a factor of four, to about 0.06 K.
