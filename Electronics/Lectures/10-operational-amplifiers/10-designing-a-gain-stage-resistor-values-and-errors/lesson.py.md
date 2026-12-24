# 10.10 Designing a gain stage: choosing the resistors and adding up the errors

**Question.** "Gain of 10" is one ratio of two resistors, but which two: 100 Ω and 1 kΩ, or 100 kΩ and 1 MΩ? How do the input impedance, the load on the output, the bias current, the thermal noise and the bandwidth choose the scale, and what is the total error of the gain and of the output at zero input?

**You need:** [lesson 10.1](../01-the-ideal-op-amp/lesson.m.md) (the ideal op-amp), [lesson 10.6](../06-dc-errors/lesson.m.md) (DC errors) and [lesson 10.7](../07-speed-limits/lesson.m.md) (speed limits). **You get:** the gain, input impedance, bandwidth and errors of an inverting stage of gain −10 and a non-inverting stage of gain 11 for four scales of resistors, and a procedure to pick the scale.

## The circuit

An inverting amplifier: input through $R_1$ to the inverting input, $R_2$ from output to inverting input, the non-inverting input to ground (through $R_3 = R_1\parallel R_2$ for bias compensation). The non-inverting amplifier uses the same divider in the feedback with the input on the non-inverting pin.

| Symbol | Meaning | Value |
|---|---|---|
| $A_0$ | open-loop gain | $10^5$ |
| GBW | gain-bandwidth | 1 MHz |
| $V_{os}$ | offset | 2 mV |
| $I_b$, $I_{os}$ | bias and offset current | 100 nA, 10 nA |
| output | maximum current | 20 mA |
| resistors | tolerance | 1 % |
| output swing | | ±10 V |

The values are **chosen for the lesson**, typical of a general-purpose bipolar op-amp.

## Equations

With the feedback factor $\beta = R_1/(R_1 + R_2)$ the **noise gain** is $1/\beta$, and

$$G_{inv} = -\frac{R_2}{R_1}\cdot\frac{1}{1 + 1/(A_0\beta)}, \qquad G_{non} = \left(1 + \frac{R_2}{R_1}\right)\frac{1}{1 + 1/(A_0\beta)} \tag{1}$$

**Bandwidth:** $f_{-3} = \mathrm{GBW}\cdot\beta$ (the same for both, since the noise gain is 11).

**Output at zero input:** $V_{os}/\beta$ plus the bias error: $I_bR_2$ without compensation, $I_{os}R_2$ with $R_3 = R_1\parallel R_2$.

**Input impedance:** $R_1$ for the inverting stage; very high for the non-inverting one.

**Load:** at ±10 V the output drives $R_2$ (inverting, the inverting input is a virtual ground) or $R_1 + R_2$ (non-inverting), plus the external load.

**Thermal noise** of the resistors at the output, inverting: $\sqrt{4kT R_2(1 + R_2/R_1)}$ per √Hz, approximately.

**Gain tolerance:** two resistors of 1 % give up to ±2 % on the ratio.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

A0 = 1e5; GBW = 1e6; Vos = 2e-3; Ib = 100e-9; Ios = 10e-9; kT4 = 4*1.38e-23*300
print('R1        R2        Rin (inv)  load at 10 V (mA)  Ib*R2 (mV)  Ios*R2 (mV)  noise at out (nV/rtHz)')
for R1, R2 in ((100, 1e3), (1e3, 10e3), (10e3, 100e3), (1e6, 10e6)):
    print(f'{R1:<8g}  {R2:<8g}  {R1:<9g}  {10/R2*1e3:<17.2f}  {Ib*R2*1e3:<10.2f}  {Ios*R2*1e3:<11.3f}  {np.sqrt(kT4*R2*(1 + R2/R1))*1e9:.0f}')
print()
R1 = 10e3; R2 = 100e3; b = R1/(R1 + R2)
gi = -R2/R1/(1 + 1/(A0*b)); gn = (1 + R2/R1)/(1 + 1/(A0*b))
print(f'with 10k/100k: inverting gain {gi:.5f} (error {100*(abs(gi)/10 - 1):.3f} %), non-inverting {gn:.5f}')
print(f'bandwidth {GBW*b/1e3:.1f} kHz for both (noise gain {1/b:.0f})')
print(f'output at zero input: offset {Vos/b*1e3:.0f} mV, bias (no R3) {Ib*R2*1e3:.1f} mV, with R3 = {R1*R2/(R1 + R2):.0f} ohm {Ios*R2*1e3:.2f} mV')
print(f'worst case of the gain from 1 % resistors: {10*0.99/1.01:.3f} to {10*1.01/0.99:.3f}')
print(f'worst output at zero input with R3: {(Vos/b + Ios*R2)*1e3:.1f} mV (offset + offset current)')
R2v = np.logspace(2, 7, 100)
plt.figure()
plt.loglog(R2v, 10/R2v*1e3, color=(0.922, 0.408, 0.204), lw=2)
plt.loglog(R2v, Ib*R2v*1e3, color=(0.165, 0.471, 0.839), lw=2)
plt.loglog(R2v, 20*np.ones_like(R2v), color=(0.55, 0.55, 0.55))
plt.xlabel('R_2 (ohm), gain 10'); plt.ylabel('mA (orange), mV (blue)')
plt.title('Too small: the load current (orange); too large: the bias error (blue)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
R1        R2        Rin (inv)  load at 10 V (mA)  Ib*R2 (mV)  Ios*R2 (mV)  noise at out (nV/rtHz)
100       1000      100        10.00              0.10        0.010        13
1000      10000     1000       1.00               1.00        0.100        43
10000     100000    10000      0.10               10.00       1.000        135
1e+06     1e+07     1e+06      0.00               1000.00     100.000      1350

with 10k/100k: inverting gain -9.99890 (error -0.011 %), non-inverting 10.99879
bandwidth 90.9 kHz for both (noise gain 11)
output at zero input: offset 22 mV, bias (no R3) 10.0 mV, with R3 = 9091 ohm 1.00 mV
worst case of the gain from 1 % resistors: 9.802 to 10.202
worst output at zero input with R3: 23.0 mV (offset + offset current)
```

The ratio is the same at every scale, but the rest is not. With 100 Ω and 1 kΩ the input impedance is only 100 Ω and the feedback resistor alone draws **10 mA** at 10 V, half the output capability; with 1 MΩ and 10 MΩ the bias current makes **1 V** of error at the output and the resistor noise reaches 1 350 nV/√Hz. With 10 kΩ and 100 kΩ the load is 0.10 mA, the bias error 10.0 mV (1.00 mV with $R_3 = 9\,091\ \Omega$) and the noise 135 nV/√Hz. The finite open-loop gain costs only 0.011 % (−9.99890), the bandwidth is **90.9 kHz** with a noise gain of 11, the offset gives 22 mV at the output, and resistors of 1 % allow a gain between 9.802 and 10.202: the resistors, not the op-amp, dominate the gain error.

## Check

```python
assert abs(gi + 9.9989) < 1e-4 and abs(gn - 10.99879) < 1e-5, 'closed-loop gains'
assert abs(GBW*b - 90909) < 1, 'bandwidth'
assert abs(Vos/b - 0.022) < 1e-12 and abs(Ios*R2 - 1e-3) < 1e-12, 'output at zero input'
assert abs(10*1.01/0.99 - 10.202) < 0.001, 'tolerance'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Pick the ratio from the gain and the scale from the circuit around it. The scale has a floor and a ceiling: below about 1 kΩ the resistors load the output and the source (the inverting stage's input impedance *is* $R_1$); above some hundreds of kilohms the bias current, the resistor noise and the stray capacitance (which makes a pole with the large resistor) take over. For a bipolar general-purpose op-amp, 1–100 kΩ is the comfortable range, 10 kΩ/100 kΩ a typical choice; a FET-input op-amp with picoampere bias moves the ceiling to megohms. Then add up the errors: the gain error is set by the resistor tolerance (±2 % with 1 % parts, 0.011 % from the op-amp), the zero error by the offset times the noise gain (22 mV) plus the bias term (1 mV with the compensating resistor), and the bandwidth by GBW divided by the noise gain.

## Limits

- The errors are added as worst cases; with random parts they add roughly in quadrature (lesson 18.5).
- The noise is only the resistors' thermal noise; the op-amp's voltage and current noise (lesson 18.7) add to it.
- The input common-mode range and the output swing near the rails depend on the op-amp; a rail-to-rail part is needed on a single low supply.
- The bandwidth assumes a single-pole op-amp; a capacitive load or a large feedback resistor with stray capacitance can make the stage ring.
- The temperature drift of offset and bias (µV/K, doubling of $I_b$ every 10 K for FET inputs) is not included.

## Exercises

1. Which $R_1$ and $R_2$ give an inverting gain of −4.7 with an input impedance of 22 kΩ?
2. What is the bandwidth of a non-inverting stage of gain 101 with GBW = 1 MHz?
3. How large is the output offset of that stage with $V_{os} = 2$ mV?

### Solutions

1. $R_1 = 22$ kΩ, $R_2 = 103.4$ kΩ: take 100 kΩ (−4.55) or 100 kΩ + 3.3 kΩ in series.
2. $1\,\mathrm{MHz}/101 = 9.9$ kHz.
3. $2\,\mathrm{mV}\cdot101 = 202$ mV.
