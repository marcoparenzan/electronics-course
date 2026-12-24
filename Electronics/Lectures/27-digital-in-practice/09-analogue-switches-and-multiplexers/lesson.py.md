# 27.9 Analogue switches and multiplexers

**Question.** One ADC often reads eight sensors through an analogue multiplexer, and a sample-and-hold or a gain switch uses a CMOS analogue switch. A closed switch is not a wire and an open one is not an insulator. How much does its on-resistance change the gain and add distortion, how much charge does it dump into a capacitor when it opens, how long must the ADC wait after changing channel, and how much of a signal leaks through an open switch?

**You need:** [lesson 6.7](../../06-transistors/07-mosfet-switch-and-cmos-inverter/lesson.m.md) (the MOSFET switch), [lesson 28.2](../../28-microcontrollers/02-the-adc-on-a-microcontroller/lesson.m.md) (the ADC input) and [lesson 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) (RC settling). **You get:** the gain error and its spread with the on-resistance, the step left by charge injection on three capacitors, the settling time to 12 bits for three source resistances, and the off-isolation at two frequencies.

## The circuit

A CMOS switch is an N-channel and a P-channel MOSFET in parallel, driven in opposite phase. Closed, it has an on-resistance $R_{on}$ that changes with the signal voltage; when it opens, the charge in its channels and its gate overlap splits between source and drain (charge injection). A multiplexer is eight such switches on a common output, which has its own capacitance; it feeds an ADC whose sampling capacitor must charge through the source and the switch. Open, the switch couples input to output through a small capacitance.

| Symbol | Meaning | Value |
|---|---|---|
| $R_{on}$ | on-resistance, and its variation over the signal | 100 Ω, ±20 Ω |
| load | after the switch | 10 kΩ |
| $Q_{inj}$ | charge injection | 5 pC |
| hold capacitors | | 100 pF, 1 nF, 10 nF |
| $C_{mux}$, $C_{adc}$ | multiplexer output, ADC sampling capacitance | 10 pF, 10 pF |
| sources | resistance | 1 kΩ, 10 kΩ, 100 kΩ |
| ADC | resolution | 12 bits |
| $C_{off}$ | off capacitance; load for isolation | 1 pF; 1 kΩ |

The values are **chosen for the lesson**.

## Equations

**Gain.** Into a load $R_L$, the switch is a divider: $G = R_L/(R_L + R_{on})$. If $R_{on}$ moves with the signal, so does the gain: a distortion.

**Charge injection.** Dumped into a hold capacitor $C_h$, the charge gives a step $\Delta V = Q_{inj}/C_h$.

**Settling.** After a channel change the ADC capacitance charges through the source and the switch with $\tau = (R_s + R_{on})(C_{mux} + C_{adc})$; to settle within half an LSB of an $N$-bit converter,

$$t = \tau \ln 2^{N+1} \tag{1}$$

**Off-isolation.** Through $C_{off}$ into $R_L$: $|H| = \omega R_L C_{off}/\sqrt{1 + (\omega R_L C_{off})^2}$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

Ron = 100; RL = 10e3
G = lambda r: RL/(RL + r)
print(f'gain {G(Ron):.5f} (error {100*(1 - G(Ron)):.2f} %); with Ron 80..120 ohm the gain moves by {100*(G(80) - G(120)):.3f} %')
print('hold capacitor  step from 5 pC')
for Ch in (100e-12, 1e-9, 10e-9):
    print(f'{f"{Ch*1e12:g} pF":<14s}  {5e-12/Ch*1e3:.2f} mV')
C = 20e-12; n = np.log(2**13)
print('source (kohm)  tau (ns)  settling to 12 bits (us)')
for Rs in (1e3, 10e3, 100e3):
    print(f'{Rs/1e3:<13g}  {(Rs + Ron)*C*1e9:<8.1f}  {(Rs + Ron)*C*n*1e6:.3f}')
for f in (1e6, 10e6):
    x = 2*np.pi*f*1e3*1e-12
    print(f'off-isolation at {f/1e6:g} MHz: {20*np.log10(x/np.sqrt(1 + x**2)):.1f} dB')
t = np.linspace(0, 20e-6, 400)
plt.figure()
plt.semilogy(t*1e6, 4096*np.exp(-t/((1e3 + Ron)*C)), color=(0.55, 0.55, 0.55), lw=2)
plt.semilogy(t*1e6, 4096*np.exp(-t/((10e3 + Ron)*C)), color=(0.922, 0.408, 0.204), lw=2)
plt.semilogy(t*1e6, 4096*np.exp(-t/((100e3 + Ron)*C)), color=(0.165, 0.471, 0.839), lw=2)
plt.semilogy([0, 20], [0.5, 0.5], '--', color=(0.55, 0.55, 0.55), lw=1)
plt.ylim(1e-3, 1e4)
plt.xlabel('time after the channel change (us)'); plt.ylabel('error (LSB)')
plt.title('Settling of a full-scale step: 1 k (gray), 10 k (orange), 100 k (blue); half an LSB dashed')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
gain 0.99010 (error 0.99 %); with Ron 80..120 ohm the gain moves by 0.392 %
hold capacitor  step from 5 pC
100 pF          50.00 mV
1000 pF         5.00 mV
10000 pF        0.50 mV
source (kohm)  tau (ns)  settling to 12 bits (us)
1              22.0      0.198
10             202.0     1.820
100            2002.0    18.040
off-isolation at 1 MHz: -44.0 dB
off-isolation at 10 MHz: -24.1 dB
```

Into 10 kΩ, a 100 Ω switch has a gain of 0.9901, an error of 0.99 %; if its resistance moves from 80 to 120 Ω with the signal, the gain moves by **0.39 %**, a distortion. Opening the switch dumps 5 pC: a **50 mV** step on a 100 pF hold capacitor, 5 mV on 1 nF, 0.5 mV on 10 nF. After a channel change the 20 pF of multiplexer and ADC charge in 0.20 µs to 12 bits from a 1 kΩ source, **1.82 µs** from 10 kΩ and 18 µs from 100 kΩ. An open switch with 1 pF into 1 kΩ isolates by **44 dB** at 1 MHz but only 24 dB at 10 MHz.

## Check

```python
import numpy as np
assert abs(10e3/10.1e3 - 0.990099) < 1e-6 and abs(100*(10e3/10.08e3 - 10e3/10.12e3) - 0.392) < 0.001, 'gain and its spread'
assert abs(5e-12/100e-12 - 0.05) < 1e-12, 'charge injection'
assert abs(10.1e3*20e-12*np.log(2**13) - 1.820e-6) < 1e-9, 'settling from 10 kohm'
x = 2*np.pi*1e6*1e-9
assert abs(20*np.log10(x/np.sqrt(1 + x**2)) + 44.0) < 0.05, 'off-isolation'
print('all checks passed')
```

```text
all checks passed
```

### Answer

An analogue switch is a resistor when closed and a capacitor when open, and both matter. Its on-resistance is harmless into a high impedance (an op-amp input, an ADC buffer) and becomes a gain error, and a distortion because it moves with the signal, into a low one; so a switch is placed where little current flows through it. Charge injection is a fixed packet of charge, so it matters on small capacitors: sample-and-hold circuits use large hold capacitors, or a dummy switch that cancels the charge. A multiplexer in front of an ADC adds its own capacitance, and the converter must wait for it to settle after every channel change; a high source resistance makes that wait long, which is why sensors with high output resistance are buffered or given a capacitor at the multiplexer input. At high frequency an open switch is a small capacitor, and isolation falls by 20 dB per decade.

## Limits

- $R_{on}$ is taken as 100 Ω ± 20 Ω; real switches have a resistance that peaks near mid-supply and rises steeply near the rails or at low supply voltages.
- Charge injection depends on the signal level and the switching edge; datasheets give a curve.
- The settling assumes a single RC; the ADC input often has its own switched-capacitor kick-back that disturbs the source.
- Leakage currents of open switches, nanoamperes when hot, matter with high-resistance sources.
- Crosstalk between channels of a multiplexer adds to the off-isolation of each switch.

## Exercises

1. How long does a 16-bit converter wait after a channel change with a 10 kΩ source?
2. What hold capacitor keeps the charge-injection step below 1 mV?
3. What is the gain error of the switch into a 1 kΩ load?

### Solutions

1. $202\,\mathrm{ns}\cdot\ln 2^{17} = 2.38$ µs.
2. $5\,\mathrm{pC}/1\,\mathrm{mV} = 5$ nF.
3. $100/1100 = 9.1$ %.
