# 26.2 The multimeter as a circuit

**Question.** A meter is not an ideal voltmeter: it has an input resistance, and as an ammeter it adds a resistance of its own. How much does it change what it measures? What do "3½ digits" and "±(0.5 % + 2 digits)" mean for a small reading, why does a resistance of one ohm read wrong with two wires, and why does a meter that only averages read a square wave or a pulse train wrong?

**You need:** [chapter 1.2](../../01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.m.md) (the divider) and [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) (the RMS value). **You get:** the loading error of a voltmeter and the burden of an ammeter, the resolution and the accuracy of a digital meter on its ranges, the error of a two-wire ohm measurement, the response of an averaging and of a true-RMS meter to different waveforms, and the rejection of the mains by an integrating converter.

## The circuit

A divider of two resistors, measured by a meter that is a resistance in parallel with the lower one.

| Symbol | Meaning | Value |
|---|---|---|
| $R_{in}$ | input resistance of the voltage ranges | 10 MΩ (or 1 GΩ on the best range) |
| $R_{sh}$ | shunt of the current ranges | 1 Ω (200 mA), 10 Ω (20 mA) |
| range, digits | 3½ digits: counts up to 1999 | 2 V and 200 mV |
| accuracy | ± (% of reading + digits) | ±(0.5 % + 2 digits) |
| $R_{lead}$ | resistance of one test lead | 0.3 Ω |
| $T$ | integration time of the converter | 100 ms |

The values are those of a common handheld meter, **chosen for the lesson**.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 10 V',
    'wire 0,8 4,8',
    'resistor 4,8 4,5 R1 1 Mohm',
    'resistor 4,5 4,3 R2 1 Mohm',
    'wire 0,3 4,3',
    'ground 0,3',
], 'The divider that the meter measures across R2')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Loading.** The meter is in parallel with the resistor it measures, so the reading is

$$V_m = V_s\,\frac{R_2\parallel R_{in}}{R_1 + R_2\parallel R_{in}} \tag{1}$$

and the error is small only for a source resistance far below $R_{in}$. As an ammeter the meter is in series and adds $R_{sh}$: $I_m = V/(R + R_{sh})$.

**Accuracy.** The error is $\pm(p\,\%\ \text{of reading} + d\ \text{digits})$, a digit being the value of the last place of the range: for a small reading on a large range the digits are the larger part.

**Waveforms.** An averaging meter measures the mean of $|v|$ and multiplies by $\pi/(2\sqrt2) = 1.1107$ (right for a sine only); a true-RMS meter measures $\sqrt{\overline{v^2}}$. The **crest factor** is the peak over the RMS; a meter is specified up to a crest factor of three or so.

**Integrating converter.** Integrating a signal over $T$ attenuates a disturbance of frequency $f$ by $|\mathrm{sinc}(\pi fT)| = |\sin(\pi fT)/(\pi fT)|$: zero at the multiples of $1/T$, so a time of five periods of the mains cancels it.

## Compute

The loading of the voltmeter, the burden of the ammeter, the accuracy on a range, the ohms with two and four wires, the waveforms and the rejection of the mains.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
par = lambda a, b: a*b/(a + b)
for R in (1e5, 1e6, 1e7):
    for Rin in (10e6, 1e9):
        Vm = 10*par(R, Rin)/(R + par(R, Rin))
        print(f'divider of two {R*1e-6:.1f} Mohm, meter {Rin*1e-6:4.0f} Mohm: reads {Vm:.4f} V instead of 5 (error {100*(Vm/5 - 1):.2f} %)')
for Rsh in (1, 10):
    Im = 3.3/(330 + Rsh)
    print(f'ammeter with {Rsh:2d} ohm in a loop of 3.3 V and 330 ohm: reads {Im*1e3:.3f} mA instead of 10 (error {100*(Im/0.01 - 1):.2f} %), burden {Im*Rsh*1e3:.1f} mV')
for rd in (1.5, 0.1):
    for rng in (2, 0.2):
        if rd < rng:
            dg = rng/2000; err = 0.005*rd + 2*dg
            print(f'reading {rd:.1f} V on the {rng:.1f} V range: resolution {dg:.4f} V, accuracy +-{err:.4f} V = +-{100*err/rd:.2f} %')
Rl = 0.3
for Rx in (1, 10, 100):
    print(f'resistor of {Rx:3d} ohm, two wires: reads {Rx + 2*Rl:.2f} ohm (error {100*2*Rl/Rx:.1f} %); four wires: {Rx:.2f} ohm')
n = 20000; tt = np.arange(n)/n
wv = [np.sin(2*np.pi*tt), np.sign(np.sin(2*np.pi*tt)), 4*np.abs(tt - 0.5) - 1, 5*(tt < 0.1)]
wn = ['sine', 'square', 'triangle', 'pulses 10 %']
for k in range(4):
    w = wv[k]; rms = np.sqrt(np.mean(w**2)); av = 1.1107*np.mean(np.abs(w))
    print(f'{wn[k]:<12} true RMS {rms:.4f}, averaging meter {av:.4f} (error {100*(av/rms - 1):+.1f} %), crest factor {np.max(np.abs(w))/rms:.2f}')
T = 0.1
for f in (50, 49, 45, 25):
    a = max(abs(np.sin(np.pi*f*T)/(np.pi*f*T)), 1e-12)
    print(f'mains at {f:3d} Hz through a time of {T:.1f} s: attenuation {a:.4f} ({20*np.log10(a):.1f} dB)')
Rs = np.logspace(3, 8, 60)
plt.figure()
plt.semilogx(Rs, 100*(par(Rs, 10e6)/Rs - 1), color=ORANGE, linewidth=2)
plt.semilogx(Rs, 100*(par(Rs, 1e9)/Rs - 1), color=BLUE, linewidth=2)
plt.xlabel('resistance measured across (ohm)'); plt.ylabel('error of a lone resistor (%)'); plt.title('Loading of the meter on a resistor'); plt.legend(['10 Mohm', '1 Gohm'])
plt.show()
ff = np.arange(40, 60.001, 0.2)
plt.figure()
plt.semilogy(ff, np.abs(np.sin(np.pi*ff*T)/(np.pi*ff*T)) + 1e-6, color=BLUE, linewidth=2)
plt.xlabel('frequency of the disturbance (Hz)'); plt.ylabel('attenuation'); plt.title('Integration over 100 ms: the mains is cancelled at 50 Hz')
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

![Figure 3](lesson.py_images/cell-004-2.png)

```text
divider of two 0.1 Mohm, meter   10 Mohm: reads 4.9751 V instead of 5 (error -0.50 %)
divider of two 0.1 Mohm, meter 1000 Mohm: reads 4.9998 V instead of 5 (error -0.00 %)
divider of two 1.0 Mohm, meter   10 Mohm: reads 4.7619 V instead of 5 (error -4.76 %)
divider of two 1.0 Mohm, meter 1000 Mohm: reads 4.9975 V instead of 5 (error -0.05 %)
divider of two 10.0 Mohm, meter   10 Mohm: reads 3.3333 V instead of 5 (error -33.33 %)
divider of two 10.0 Mohm, meter 1000 Mohm: reads 4.9751 V instead of 5 (error -0.50 %)
ammeter with  1 ohm in a loop of 3.3 V and 330 ohm: reads 9.970 mA instead of 10 (error -0.30 %), burden 10.0 mV
ammeter with 10 ohm in a loop of 3.3 V and 330 ohm: reads 9.706 mA instead of 10 (error -2.94 %), burden 97.1 mV
reading 1.5 V on the 2.0 V range: resolution 0.0010 V, accuracy +-0.0095 V = +-0.63 %
reading 0.1 V on the 2.0 V range: resolution 0.0010 V, accuracy +-0.0025 V = +-2.50 %
reading 0.1 V on the 0.2 V range: resolution 0.0001 V, accuracy +-0.0007 V = +-0.70 %
resistor of   1 ohm, two wires: reads 1.60 ohm (error 60.0 %); four wires: 1.00 ohm
resistor of  10 ohm, two wires: reads 10.60 ohm (error 6.0 %); four wires: 10.00 ohm
resistor of 100 ohm, two wires: reads 100.60 ohm (error 0.6 %); four wires: 100.00 ohm
sine         true RMS 0.7071, averaging meter 0.7071 (error -0.0 %), crest factor 1.41
square       true RMS 1.0000, averaging meter 1.1106 (error +11.1 %), crest factor 1.00
triangle     true RMS 0.5774, averaging meter 0.5554 (error -3.8 %), crest factor 1.73
pulses 10 %  true RMS 1.5811, averaging meter 0.5554 (error -64.9 %), crest factor 3.16
mains at  50 Hz through a time of 0.1 s: attenuation 0.0000 (-240.0 dB)
mains at  49 Hz through a time of 0.1 s: attenuation 0.0201 (-33.9 dB)
mains at  45 Hz through a time of 0.1 s: attenuation 0.0707 (-23.0 dB)
mains at  25 Hz through a time of 0.1 s: attenuation 0.1273 (-17.9 dB)
```

A divider of two 1 MΩ resistors from 10 V should read 5 V; a meter of 10 MΩ reads **4.762 V (−4.76 %)**, one of 1 GΩ 4.9975 V (−0.05 %); with two 10 MΩ the 10 MΩ meter gives 3.333 V, **−33 %**. An ammeter with 10 Ω of shunt in a loop of 3.3 V and 330 Ω reads 9.706 mA instead of 10 (−2.94 %) and takes 97 mV; with 1 Ω the error is −0.30 %. On the 2 V range a reading of 1.5 V has ±9.5 mV (0.63 %) and one of 0.1 V ±2.5 mV (**2.5 %**); the 0.2 V range gives ±0.7 mV for the same 0.1 V (0.70 %). A resistor of 1 Ω measured with two wires of 0.3 Ω reads 1.60 Ω (**60 %**), 10 Ω reads 10.60 (6 %), 100 Ω 100.60 (0.6 %). The averaging meter reads the sine right, the square wave **11.1 % high**, the triangle 3.8 % low and a train of pulses with 10 % duty **64.9 % low** (the crest factor of this one is 3.16, beyond what a handheld meter accepts). A time of 100 ms cancels the mains at 50 Hz; at 49 Hz the attenuation is 0.020 (−33.9 dB), at 45 Hz 0.071 (−23.0 dB).

## Check

```python
assert abs(10*par(1e6, 10e6)/(1e6 + par(1e6, 10e6)) - 4.7619) < 1e-4 and abs(100*(10*par(1e7, 10e6)/(1e7 + par(1e7, 10e6))/5 - 1) + 33.33) < 0.01, 'loading'
assert abs(3.3/340*1e3 - 9.706) < 0.001 and abs(100*(3.3/340/0.01 - 1) + 2.94) < 0.01, 'burden'
assert abs(0.005*1.5 + 2*2/2000 - 0.0095) < 1e-12 and abs(100*(0.005*0.1 + 2*0.2/2000)/0.1 - 0.70) < 1e-9, 'accuracy and range'
assert abs(100*2*Rl/1 - 60) < 1e-9, 'two-wire ohms'
w = wv[1]; assert abs(1.1107*np.mean(np.abs(w))/np.sqrt(np.mean(w**2)) - 1.1107) < 1e-3, 'square wave'
w = wv[3]; assert abs(np.sqrt(np.mean(w**2)) - 5*np.sqrt(0.1)) < 1e-3 and abs(1.1107*np.mean(np.abs(w))/np.sqrt(np.mean(w**2)) - 1 + 0.649) < 0.002, 'pulses'
assert abs(abs(np.sin(np.pi*49*T)/(np.pi*49*T)) - 0.0201) < 1e-4 and abs(abs(np.sin(np.pi*45*T)/(np.pi*45*T)) - 0.0707) < 1e-4, 'mains rejection'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A voltmeter is a resistor in parallel with the circuit: of 10 MΩ it is harmless on a few kΩ and wrong by 5 % on two megohms, and by a third on two 10 MΩ. An ammeter is a resistor in series: the burden of 100 mV on the small range is 3 % of a loop of 3.3 V, so a current is measured on the range with the least shunt that still has digits. The error is a percentage *plus digits*, and for a small reading on a large range the digits dominate (2.5 % for 0.1 V on 2 V): the smallest range that does not overflow is the best. Two wires add the leads to a small resistor (60 % for 1 Ω): the four-wire connection takes the leads out. An averaging meter is right only for a sine; for anything else, a square wave or a pulse train, one needs a true-RMS meter with a crest-factor margin. An integration time of a multiple of the mains period cancels it.

## Limits

- The values are those of a handheld meter of the lesson, not of a particular instrument; the datasheet gives the accuracy per range and per function, with a temperature coefficient and a calibration period.
- The input of a real meter has a capacitance (about 100 pF) and an AC range with a bandwidth of a few kHz, so an alternating measurement at high frequency is wrong in a way that is not in these numbers.
- The true-RMS meter has its own limits (the crest factor, the bandwidth, a dc-coupled or ac-coupled input), and a pulse train of 10 % is at the limit.
- A fast ripple on a dc voltage is not removed by an integration of 100 ms if its frequency is not a multiple of 10 Hz, and the rejection of the mains drops with the drift of its frequency.
- A meter on the current range of a circuit that can short (the "10 A" input on a voltage source) is a classic way to blow a fuse and to burn a lead: the test leads belong in the right sockets for the quantity measured.

## Exercises

1. A 10 MΩ meter measures the output of a divider of 470 kΩ and 470 kΩ. What does it read for 12 V?
2. On the 200 mV range (1999 counts, ±(0.5 % + 2 digits)) what is the accuracy at 150 mV?
3. What is the reading of an averaging meter for a square wave of ±5 V?

### Solutions

1. $R_2\parallel R_{in} = 449$ kΩ and $V = 12\cdot449/(470 + 449) = 5.86$ V, **2.3 % low**.
2. $\pm(0.75 + 0.2)$ mV $= \pm0.95$ mV = ±0.63 %.
3. $1.1107\cdot5 = 5.55$ V (the true RMS is 5 V).
