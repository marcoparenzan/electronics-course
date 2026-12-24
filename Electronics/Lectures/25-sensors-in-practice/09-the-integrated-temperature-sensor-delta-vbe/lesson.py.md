# 25.9 The integrated temperature sensor: ΔVbe

**Question.** A thermocouple needs a cold junction, a thermistor is strongly non-linear; yet a three-pin chip gives 10 mV per degree, straight, from −40 °C to 125 °C, and every microcontroller has one inside. Where does the linear voltage come from, and how is the same trick turned around into a voltage reference that does *not* change with temperature?

**You need:** [lesson 5.2](../../05-diodes/02-the-diode-equation-and-the-load-line/lesson.m.md) (the diode equation) and [lesson 6.1](../../06-transistors/01-the-bipolar-transistor/lesson.m.md) (the bipolar transistor). **You get:** the difference of two base-emitter voltages against temperature, the gain for 10 mV/K, the reading of a sensor with a 500 mV offset at 0 °C, the bandgap voltage that cancels the temperature, and the error from a 1 % mismatch of the current ratio.

## The circuit

Two identical transistors carry currents in the ratio $N$ (or one current through transistors of areas 1 and $N$). Each base-emitter voltage depends on the saturation current, which is badly known and strongly temperature-dependent; their *difference* does not. An amplifier scales the difference to 10 mV/K and adds an offset so that 0 °C reads 500 mV. A bandgap reference adds a scaled $\Delta V_{BE}$ to one $V_{BE}$, so that their temperature slopes cancel.

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | current ratio | 8 |
| $V_{BE}$ | at 300 K | 0.65 V |
| $V_{g0}$ | extrapolated bandgap of silicon | 1.205 V |
| output | slope, offset | 10 mV/K, 500 mV at 0 °C |
| range | | −40 to 125 °C |
| mismatch | of the current ratio | 1 % |

The values are **chosen for the lesson**.

## Equations

From $I_C = I_S e^{V_{BE}/V_T}$, two transistors at currents $I$ and $NI$ differ by

$$\Delta V_{BE} = V_T \ln N = \frac{kT}{q}\ln N \tag{1}$$

exactly proportional to absolute temperature ("PTAT"), with a slope $(k/q)\ln N$. A single $V_{BE}$ falls nearly linearly with temperature, extrapolating to the bandgap at 0 K:

$$V_{BE}(T) \approx V_{g0} - \left(V_{g0} - V_{BE0}\right)\frac{T}{T_0} \tag{2}$$

so $\mathrm{d}V_{BE}/\mathrm{d}T \approx -1.85$ mV/K here. Adding $K\,\Delta V_{BE}$ with $K = \left|\mathrm{d}V_{BE}/\mathrm{d}T\right| / \left(\mathrm{d}\Delta V_{BE}/\mathrm{d}T\right)$ cancels the slope and leaves

$$V_{ref} = V_{BE} + K\,\Delta V_{BE} = V_{g0} \tag{3}$$

A mismatch $\varepsilon$ in $N$ changes $\ln N$ by about $\varepsilon/\ln N$, a gain error of that fraction on the absolute temperature.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

kq = 1.380649e-23/1.602176634e-19; N = 8; T0 = 300; Vbe0 = 0.65; Vg0 = 1.205
print(f'Delta Vbe at 300 K: {kq*T0*np.log(N)*1e3:.2f} mV, slope {kq*np.log(N)*1e3:.4f} mV/K')
G = 10e-3/(kq*np.log(N))
print(f'gain for 10 mV/K: {G:.2f}')
print('T (C)   Delta Vbe (mV)  sensor output (mV)  Vbe (V)  bandgap (V)')
K = ((Vg0 - Vbe0)/T0)/(kq*np.log(N))
for t in (-40, 0, 25, 85, 125):
    T = t + 273.15; dv = kq*T*np.log(N); vbe = Vg0 - (Vg0 - Vbe0)*T/T0
    print(f'{t:<6g}  {dv*1e3:<14.2f}  {500 + 10*t:<18.1f}  {vbe:<7.4f}  {vbe + K*dv:.4f}')
print(f'K = {K:.2f}; slope of Vbe {-(Vg0 - Vbe0)/T0*1e3:.3f} mV/K')
e = np.log(N*1.01)/np.log(N) - 1
print(f'1 % mismatch of N: gain error {100*e:.3f} %, {e*298.15:.2f} K at 25 C')
print(f'reading 770 mV: {(770 - 500)/10:.0f} C')
t = np.linspace(-40, 125, 200); T = t + 273.15
plt.figure()
plt.plot(t, Vg0 - (Vg0 - Vbe0)*T/T0, color=(0.922, 0.408, 0.204), lw=2)
plt.plot(t, K*kq*T*np.log(N), color=(0.55, 0.55, 0.55), lw=2)
plt.plot(t, Vg0 - (Vg0 - Vbe0)*T/T0 + K*kq*T*np.log(N), color=(0.165, 0.471, 0.839), lw=2)
plt.xlabel('temperature (C)'); plt.ylabel('voltage (V)')
plt.title('Bandgap: Vbe (orange) + K Delta Vbe (gray) = flat reference (blue)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
Delta Vbe at 300 K: 53.76 mV, slope 0.1792 mV/K
gain for 10 mV/K: 55.81
T (C)   Delta Vbe (mV)  sensor output (mV)  Vbe (V)  bandgap (V)
-40     41.78           100.0               0.7737   1.2050
0       48.95           500.0               0.6997   1.2050
25      53.43           750.0               0.6534   1.2050
85      64.18           1350.0              0.5424   1.2050
125     71.35           1750.0              0.4684   1.2050
K = 10.32; slope of Vbe -1.850 mV/K
1 % mismatch of N: gain error 0.479 %, 1.43 K at 25 C
reading 770 mV: 27 C
```

With a current ratio of 8, $\Delta V_{BE}$ is **53.76 mV** at 300 K and grows by 0.179 mV per kelvin, exactly in proportion to absolute temperature. A gain of **55.8** turns it into 10 mV/K; with an offset, the sensor reads 100 mV at −40 °C, 500 mV at 0 °C and 1750 mV at 125 °C, and a reading of 770 mV means 27 °C. A single $V_{BE}$ falls by 1.85 mV/K; adding $K$ = 10.32 times $\Delta V_{BE}$ cancels the slope and gives **1.2050 V** at every temperature: the bandgap reference. A 1 % error in the current ratio is a 0.48 % gain error, **1.4 K** at room temperature, which is why these sensors are trimmed at one temperature.

## Check

```python
import numpy as np
kq = 1.380649e-23/1.602176634e-19
assert abs(kq*300*np.log(8) - 53.76e-3) < 0.01e-3, 'Delta Vbe'
assert abs(10e-3/(kq*np.log(8)) - 55.81) < 0.01, 'gain'
K = (0.555/300)/(kq*np.log(8))
for T in (233.15, 398.15):
    assert abs(1.205 - 0.555*T/300 + K*kq*T*np.log(8) - 1.205) < 1e-12, 'flat bandgap'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The voltage of a single junction depends on its saturation current, which varies from part to part and enormously with temperature. The *difference* between two junctions at a known current ratio cancels the saturation current and leaves $(kT/q)\ln N$: a voltage proportional to absolute temperature, set only by physical constants and a ratio that an integrated circuit can make very accurately. Amplified and offset, it becomes a linear temperature sensor with no calibration table. The same two ingredients give the opposite: a $V_{BE}$ falls with temperature, a scaled $\Delta V_{BE}$ rises, and their sum is flat at about the silicon bandgap, 1.2 V. That bandgap reference is inside every regulator, ADC and microcontroller. The sensor's accuracy is set by the ratio's matching and by the amplifier; after a single trim at one temperature, 0.5 K over a wide range is common.

## Limits

- $V_{BE}$ is taken as exactly linear in temperature; the real one has a small curvature, so a simple bandgap varies by a few millivolts over the range (second-order compensation removes most of it).
- The transistors' base currents and series resistances add small errors to $\Delta V_{BE}$.
- The chip measures its own temperature; its self-heating and its thermal contact with the object matter more than its accuracy (lesson 18.1).
- Digital sensors put the ADC on the chip; their error budget includes its reference, itself a bandgap.
- Microcontroller internal sensors are usually not trimmed and are good to a few kelvin.

## Exercises

1. What is $\Delta V_{BE}$ at 300 K with a ratio of 4?
2. The sensor reads 1.20 V. What is the temperature?
3. With a ratio of 4, what $K$ makes the bandgap flat?

### Solutions

1. $25.85\,\mathrm{mV}\cdot\ln4 = 35.8$ mV.
2. $(1200 - 500)/10 = 70$ °C.
3. $K = 1.85/(0.0862\cdot\ln4) = 15.5$.
