# 28.8 Clocks and reset of a modern microcontroller (an ESP32-S3 class part)

**Question.** A part of the ESP32-S3 class runs from a 40 MHz crystal, multiplies it by a PLL to 240 MHz, and keeps time in sleep with a 32.768 kHz crystal or with an internal RC. How are the load capacitors of the crystal chosen, and how much does an error of 1 pF move the frequency? Is the frequency tolerance enough for the radio? How much does the time drift in a day with a crystal and with the internal oscillator? And how long must the reset line stay low after the supply is up?

**You need:** [chapter 12.14](../../12-digital-electronics/14-pwm-and-crystals/lesson.m.md) (PWM and crystals) and [chapter 28.7](../07-inside-a-microcontroller-cycles-memory-and-peripherals/lesson.m.md) (inside a microcontroller). **You get:** the two load capacitors, the pulling of the frequency with the load, the tolerance budget of the main clock against the 20 ppm of the radio, the drift of the real-time clock, the PLL ratio and the reset delay of an RC.

## The circuit

A crystal between the two pins of an oscillator, with a capacitor from each pin to ground; and an RC on the reset (enable) pin.

| Symbol | Meaning | Value |
|---|---|---|
| $f_x$ | main crystal | 40 MHz |
| $C_L$ | load capacitance required by the crystal | 10 pF |
| $C_s$ | stray capacitance (pins and traces) | 3 pF |
| $C_0$, $C_1$ | crystal shunt and motional capacitance | 3 pF, 10 fF |
| tolerance | initial, temperature, load capacitors | ±10 ppm, ±10 ppm, ±5 % |
| RTC | crystal, internal RC | 32.768 kHz at ±20 ppm, 150 kHz at ±5 % |
| reset RC | $R$, $C$, threshold | 10 kΩ, 1 µF, 0.6 $V_{CC}$ |
| supply ramp | time to reach 3.3 V | 2 ms |

The values are **chosen for the lesson**; the data sheet of the part and of the crystal give the real ones.

## Equations

**Load capacitors.** The two capacitors $C_a = C_b$ appear in series with the strays: $C_L = C_aC_b/(C_a + C_b) + C_s$, so

$$C_a = C_b = 2(C_L - C_s) \tag{1}$$

**Pulling.** A change $\Delta C_L$ moves the frequency by $\Delta f/f \approx -\dfrac{C_1}{2(C_0 + C_L)^2}\Delta C_L$ (a *sensitivity* of about 30 ppm/pF here).

**Budget.** Independent tolerances are added as a worst case or as a root of the sum of squares; the radio needs $\pm20$ ppm.

**RTC drift.** A clock off by $p$ ppm gains or loses $86\,400\cdot p\cdot10^{-6}$ s in a day.

**Reset.** An RC that charges from 0 reaches the fraction $\alpha$ of the supply at $t = RC\ln\frac{1}{1-\alpha}$; it must be longer than the ramp of the supply.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

cl = 10e-12; cs = 3e-12; c0 = 3e-12; c1 = 10e-15
ca = 2*(cl - cs)
print(f'load capacitors: {ca*1e12:.0f} pF each (series {ca/2*1e12:.1f} pF + stray {cs*1e12:.0f} pF = {(ca/2 + cs)*1e12:.0f} pF)')
sens = c1/(2*(c0 + cl)**2)
print(f'sensitivity: {sens*1e-12*1e6:.1f} ppm per pF')
dca = 0.05*ca; dcl = dca/2
print(f'capacitors of +-5 %: load changes by {dcl*1e12:.2f} pF, frequency by {sens*dcl*1e6:.1f} ppm')
print(f'stray capacitance wrong by 2 pF: {sens*2e-12*1e6:.1f} ppm')
wc = 10 + 10 + sens*dcl*1e6; rss = np.sqrt(10**2 + 10**2 + (sens*dcl*1e6)**2)
print(f'budget: worst case {wc:.1f} ppm, RSS {rss:.1f} ppm, radio limit 20 ppm')
print()
for p in (20, 5e4):
    print(f'RTC off by {p:g} ppm: {86400*p*1e-6:.2f} s per day')
print(f'internal 150 kHz RC at +-5 %: {86400*0.05/60:.0f} min per day')
print(f'PLL: 40 MHz x 6 = {40*6:.0f} MHz')
rc = 10e3*1e-6
tr = rc*np.log(1/(1 - 0.6))
print(f'reset RC: threshold crossed after {tr*1e3:.2f} ms, supply ramp {2:.0f} ms (margin {tr*1e3/2:.1f}x)')
t = np.linspace(0, 30e-3, 100)
plt.figure()
plt.plot(t*1e3, 3.3*(1 - np.exp(-t/rc)), color=(0.165, 0.471, 0.839), lw=2)
plt.plot(t*1e3, 0.6*3.3*np.ones_like(t), color=(0.55, 0.55, 0.55))
plt.xlabel('time (ms)'); plt.ylabel('reset pin (V)')
plt.title('Reset RC: the pin crosses 60 % of the supply after 9 ms')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
load capacitors: 14 pF each (series 7.0 pF + stray 3 pF = 10 pF)
sensitivity: 29.6 ppm per pF
capacitors of +-5 %: load changes by 0.35 pF, frequency by 10.4 ppm
stray capacitance wrong by 2 pF: 59.2 ppm
budget: worst case 30.4 ppm, RSS 17.5 ppm, radio limit 20 ppm

RTC off by 20 ppm: 1.73 s per day
RTC off by 50000 ppm: 4320.00 s per day
internal 150 kHz RC at +-5 %: 72 min per day
PLL: 40 MHz x 6 = 240 MHz
reset RC: threshold crossed after 9.16 ms, supply ramp 2 ms (margin 4.6x)
```

For a crystal that wants 10 pF and a stray of 3 pF the two capacitors are **14 pF** each. The frequency moves by **29.6 ppm per pF** of load: capacitors of ±5 % give ±0.35 pF and **10.4 ppm**, and a stray capacitance wrong by 2 pF (a long trace) gives 59.2 ppm. With ±10 ppm of initial tolerance and ±10 ppm of temperature the budget is **30.4 ppm** in the worst case and **17.5 ppm** as a root sum of squares, against 20 ppm for the radio. An RTC crystal at 20 ppm drifts **1.73 s a day**; the internal RC at ±5 % up to **72 minutes**. The reset RC crosses 60 % of the supply after **9.16 ms**, 4.6 times the ramp of 2 ms.

## Check

```python
assert abs(ca*1e12 - 14) < 1e-9 and abs(sens*1e-12*1e6 - 29.6) < 0.05 and abs(sens*dcl*1e6 - 10.4) < 0.05, 'capacitors and pulling'
assert abs(wc - 30.4) < 0.05 and abs(rss - 17.5) < 0.05 and wc > 20 and rss < 20, 'budget'
assert abs(86400*20e-6 - 1.728) < 1e-9 and abs(86400*0.05/60 - 72) < 1e-9, 'drift'
assert abs(tr*1e3 - 9.16) < 0.01 and tr > 2e-3, 'reset'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The load capacitors are not free: they are set by the crystal ($C_L$) and the stray capacitance of the board, and every picofarad of error is 30 ppm, so a layout with long traces or a wrong stray estimate moves the frequency more than the crystal's own tolerance. The tolerance budget is tight: the worst case (30 ppm) is over the 20 ppm that the radio tolerates, and the statistical sum (17.5 ppm) is just under, which is the reason that crystals of ±10 ppm and capacitors of 1 or 2 % are chosen for a product, and that the frequency is measured on the board. The time kept in sleep is a different question: a watch crystal gives seconds a day and the internal RC an hour a day, so any product that needs the time of day uses the crystal or a time from the network. The reset needs a delay longer than the supply ramp (here 9.2 against 2 ms) so that the part starts from a stable supply.

## Limits

- The pulling formula is the first-order one for small changes; a crystal has a nonlinear curve and the temperature curve of an AT cut (a cubic, a few ppm at the extremes) is in the 10 ppm of the budget.
- Real crystals specify the load, the drive level and the series resistance; a part can fail to start with a crystal that has too large a resistance or a load capacitance wrong in the other direction.
- The reset RC is the simplest: a supply supervisor (brown-out detector) with a clean threshold is better, since a slow ramp or a dip leaves an RC below the threshold of the logic for long.
- The 20 ppm of the radio is the limit of the standard for the carrier; the part can compensate part of an offset by tracking the received signal.
- The PLL ratio and the other clocks of the part (80 MHz peripheral bus, 160 or 240 MHz CPU) are a function of the configuration, here only the nominal.

## Exercises

1. What are the capacitors for a crystal that wants 8 pF with 2 pF of stray?
2. What is the drift per day of an RTC with 5 ppm?
3. What RC gives a reset delay of 20 ms to 60 % of the supply with $C$ = 2.2 µF?

### Solutions

1. $2(8 - 2) = 12$ pF.
2. $86\,400\cdot5\cdot10^{-6} = 0.43$ s.
3. $R = 20\,\mathrm{ms}/(2.2\,\mu\mathrm{F}\cdot0.916) = 9.9$ kΩ.
