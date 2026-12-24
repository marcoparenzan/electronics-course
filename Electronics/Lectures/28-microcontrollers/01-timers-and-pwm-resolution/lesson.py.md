# 28.1 Timers and PWM: frequency, resolution and filtering

**Question.** A microcontroller timer divides its clock by a prescaler and counts up to a top value: what PWM frequencies can it make, how many steps of duty cycle are left at each, and how far from a wanted frequency does an 8-bit timer fall? What does an RC filter turn a PWM into, how large is the ripple that is left, and how long does the output take to settle? How much of the duty does the dead time of a half bridge take?

**You need:** [chapter 12.14](../../12-digital-electronics/14-pwm-and-crystals/lesson.m.md) (PWM and crystals) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) (the RC time constant). **You get:** the frequency and the resolution of a timer as a function of prescaler and top, the error of an 8-bit timer against a 16-bit one, the gain in bits of dithering, the ripple and the settling time of a PWM filtered by an RC, and the duty lost to the dead time.

## The circuit

A timer output (a switch between 0 and $V_{CC}$) with a duty cycle $D$, and a first-order RC filter that averages it into a voltage.

| Symbol | Meaning | Value |
|---|---|---|
| $f_{clk}$ | clock of the timer | 16 MHz |
| prescaler | available divisors | 1, 8, 64, 256, 1024 |
| top | 8-bit timer, 16-bit timer | 255, up to 65 535 |
| $V_{CC}$ | output swing | 5 V |
| $R$, $C$ | filter | corner 100 Hz: 1.59 kΩ and 1 µF |
| $t_{dead}$ | dead time of a half bridge | 500 ns |

The clock and the filter are **chosen for the lesson**.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 5 V',
    'wire 0,8 2,8',
    'switch 2,8 5,8 PWM',
    'resistor 5,8 9,8 R 1.59 kohm',
    'capacitor 9,8 9,3 C 1 uF',
    'wire 0,3 9,3',
    'ground 0,3',
], 'A PWM output and its RC filter: an average voltage')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Frequency and resolution.** A timer that counts from 0 to top with a prescaler $p$ gives a PWM of

$$f_{pwm} = \frac{f_{clk}}{p\,(\mathrm{top} + 1)},\qquad \text{steps} = \mathrm{top} + 1,\qquad \text{bits} = \log_2(\mathrm{top} + 1) \tag{1}$$

(for the "phase-correct" mode the frequency is half). A frequency is a trade against the number of bits.

**Dithering.** Varying the duty cycle by one step over $M$ periods gives the average of $M$ times more levels, i.e. $\log_2M$ more bits, at the price of a component at $f_{pwm}/M$ in the output.

**Filter.** For $RC \gg 1/f_{pwm}$ the output is $DV_{CC}$ plus a triangular ripple

$$\Delta V_{pp} \approx \frac{V_{CC}\,D(1 - D)}{f_{pwm}RC} \tag{2}$$

and the time to settle to one step of an $n$-bit PWM after a full change is $RC\ln 2^n$.

**Dead time.** In a half bridge both switches are off for $t_{dead}$ at each edge: the duty lost is $2t_{dead}f_{pwm}$.

## Compute

The frequencies of the 8-bit timer, the 16-bit timer and the resolution, the dither, the ripple with a simulation, and the dead time.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
fclk = 16e6; pres = [1, 8, 64, 256, 1024]
for p in pres:
    print(f'prescaler {p:4d}, top 255: {fclk/(p*256):9.2f} Hz')
for ft in (1e3, 20e3, 100e3):
    best, fb, pb = 1e9, 0, 0
    for p in pres:
        f = fclk/(p*256); e = abs(f/ft - 1)
        if e < best: best, fb, pb = e, f, p
    top = round(fclk/ft) - 1
    print(f'wanted {ft:6.0f} Hz: 8-bit timer {fb:9.2f} Hz (prescaler {pb}, error {100*(fb/ft - 1):+.1f} %); 16-bit timer, top {top}: {fclk/(top + 1):.2f} Hz, {np.log2(top + 1):.2f} bits')
for f in (1e3, 20e3, 100e3, 500e3):
    print(f'PWM at {f:6.0f} Hz from 16 MHz: {fclk/f:6.0f} steps = {np.log2(fclk/f):.2f} bits; with a dither over 16 periods {np.log2(fclk/f) + 4:.2f} bits (ripple at {f/16:.0f} Hz)')
fp, Vcc, R, C, D = 20e3, 5, 1.59e3, 1e-6, 0.3
rip = Vcc*D*(1 - D)/(fp*R*C)
ns = 100; dt = 1/(fp*ns); v = 0.0; vmin, vmax = 9.0, 0.0
for per in range(1, 401):
    for j in range(1, ns + 1):
        vin = Vcc if j <= D*ns else 0
        v = v + dt*(vin - v)/(R*C)
        if per > 360:
            vmin = min(vmin, v); vmax = max(vmax, v)
print(f'filter 100 Hz at 20 kHz, D = 0.3: mean {v:.3f} V, ripple {rip*1e3:.1f} mV pp by the formula, {(vmax - vmin)*1e3:.1f} mV in the simulation')
for fc in (1, 10, 100):
    RC = 1/(2*np.pi*fc); rp = Vcc*0.25/(fp*RC)
    print(f'corner {fc:3d} Hz: ripple at D = 0.5 {rp*1e3:.2f} mV ({rp/(Vcc/1024):.2f} LSB of 10 bits), settling to 1 LSB of 10 bits {RC*np.log(1024)*1e3:.0f} ms')
td = 500e-9
print(f'dead time {td*1e9:.0f} ns = {td*fclk:.1f} cycles of 16 MHz: at 20 kHz the duty lost is {100*2*td*20e3:.1f} %, at 100 kHz {100*2*td*100e3:.0f} %')
fz = np.logspace(3, 6, 40)
plt.figure()
plt.semilogx(fz, np.log2(fclk/fz), color=BLUE, linewidth=2)
plt.xlabel('PWM frequency (Hz)'); plt.ylabel('bits of duty cycle'); plt.title('Resolution of a PWM from a 16 MHz timer')
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
prescaler    1, top 255:  62500.00 Hz
prescaler    8, top 255:   7812.50 Hz
prescaler   64, top 255:    976.56 Hz
prescaler  256, top 255:    244.14 Hz
prescaler 1024, top 255:     61.04 Hz
wanted   1000 Hz: 8-bit timer    976.56 Hz (prescaler 64, error -2.3 %); 16-bit timer, top 15999: 1000.00 Hz, 13.97 bits
wanted  20000 Hz: 8-bit timer   7812.50 Hz (prescaler 8, error -60.9 %); 16-bit timer, top 799: 20000.00 Hz, 9.64 bits
wanted 100000 Hz: 8-bit timer  62500.00 Hz (prescaler 1, error -37.5 %); 16-bit timer, top 159: 100000.00 Hz, 7.32 bits
PWM at   1000 Hz from 16 MHz:  16000 steps = 13.97 bits; with a dither over 16 periods 17.97 bits (ripple at 62 Hz)
PWM at  20000 Hz from 16 MHz:    800 steps = 9.64 bits; with a dither over 16 periods 13.64 bits (ripple at 1250 Hz)
PWM at 100000 Hz from 16 MHz:    160 steps = 7.32 bits; with a dither over 16 periods 11.32 bits (ripple at 6250 Hz)
PWM at 500000 Hz from 16 MHz:     32 steps = 5.00 bits; with a dither over 16 periods 9.00 bits (ripple at 31250 Hz)
filter 100 Hz at 20 kHz, D = 0.3: mean 1.484 V, ripple 33.0 mV pp by the formula, 33.0 mV in the simulation
corner   1 Hz: ripple at D = 0.5 0.39 mV (0.08 LSB of 10 bits), settling to 1 LSB of 10 bits 1103 ms
corner  10 Hz: ripple at D = 0.5 3.93 mV (0.80 LSB of 10 bits), settling to 1 LSB of 10 bits 110 ms
corner 100 Hz: ripple at D = 0.5 39.27 mV (8.04 LSB of 10 bits), settling to 1 LSB of 10 bits 11 ms
dead time 500 ns = 8.0 cycles of 16 MHz: at 20 kHz the duty lost is 2.0 %, at 100 kHz 10 %
```

With 8 bits and the prescalers of the timer, the frequencies are 62 500, 7 812.5, 976.56, 244.14 and 61.04 Hz: a PWM wanted at 1 kHz comes out at 976.56 Hz (**−2.3 %**), one at 20 kHz at 7 812.5 Hz (**−61 %**) and one at 100 kHz at 62 500 Hz (−37.5 %). A 16-bit timer with a top of 15 999, 799 and 159 gives exactly 1, 20 and 100 kHz, with **13.97, 9.64 and 7.32 bits** of duty cycle; at 500 kHz only 32 steps (5 bits) are left. A dither over 16 periods adds four bits but puts a component at 1/16 of the frequency (1250 Hz for the 20 kHz PWM). The filter of 100 Hz at 20 kHz and D = 0.3 has a ripple of **33.0 mV** peak to peak, in the formula and in the simulation (the output ends the period at 1.484 V, the mean being 1.5 V). For a ripple under one step of 10 bits (4.9 mV) a corner of 10 Hz is needed, with a settling to one step of **110 ms**; at 1 Hz it is 1.1 s. A dead time of 500 ns takes 2.0 % of the duty at 20 kHz and **10 %** at 100 kHz.

## Check

```python
assert abs(fclk/(64*256) - 976.5625) < 1e-9 and abs(100*(976.5625/1e3 - 1) + 2.34) < 0.01 and abs(fclk/(8*256) - 7812.5) < 1e-9, '8-bit timer'
assert abs(np.log2(16000) - 13.97) < 0.01 and abs(np.log2(800) - 9.644) < 0.001 and abs(np.log2(160) - 7.32) < 0.01 and abs(np.log2(32) - 5) < 1e-12, 'bits'
assert abs(rip*1e3 - 33.0) < 0.1 and abs((vmax - vmin)*1e3 - 33.0) < 1.5 and abs(v - 1.484) < 0.01, 'ripple and simulation'
assert abs(5*0.25/(20e3/(2*np.pi*10)*0 + 20e3/(2*np.pi*10))*1e3 - 3.93) < 0.01 and abs(np.log(1024)/(2*np.pi*10)*1e3 - 110.3) < 0.2, 'filter at 10 Hz'
assert abs(100*2*td*20e3 - 2) < 1e-9 and abs(100*2*td*100e3 - 10) < 1e-9, 'dead time'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A timer makes a PWM of $f_{clk}/(p(\mathrm{top}+1))$ with $\mathrm{top}+1$ steps: frequency and resolution are the same resource, so a faster PWM has fewer bits (9.6 at 20 kHz, 5 at 500 kHz on a 16 MHz clock). An 8-bit timer can only make the frequencies of its prescalers, and a wanted frequency may be far from them (−61 % at 20 kHz), which is the reason for the 16-bit timer with a programmable top. The RC filter has the same trade: its ripple is $V_{CC}D(1-D)/(fRC)$, its settling $RC\ln2^n$, so a quiet output and a fast one are opposite wishes, and a dither buys bits at the price of a low frequency in the ripple. In a half bridge the dead time is a part of the period that no duty cycle can use: 2 % at 20 kHz, 10 % at 100 kHz.

## Limits

- The simulation is a first-order filter with an ideal switch; the output resistance of the pin (tens of ohms) and the load of the filter shift the mean and the ripple, and the load must be a high impedance or a buffer.
- The prescaler list, the modes (fast, phase-correct, frequency-correct) and the width of the registers are those of a typical 8-bit microcontroller; each family has its own, and the datasheet is the reference.
- The frequency of the clock has a tolerance (a crystal of 20 ppm, an internal oscillator of 1 to 2 %) that goes straight into the PWM frequency (chapter 27.3 for the crystal).
- The dither in software costs interrupts; hardware that does a sigma–delta of the duty is better, and a ripple at a low frequency may be audible or visible (a flicker of a LED).
- A dead time that is too short makes shoot-through in the half bridge and a too long one distorts the output with the current; it depends on the gate drive and the MOSFETs (chapter 28.4).

## Exercises

1. What are the frequency and the bits of a 16 MHz timer with top = 399 (prescaler 1)?
2. What RC gives a ripple of half an LSB (10 bits, 5 V) at 31.25 kHz and D = 0.5?
3. What dead time costs 1 % at 50 kHz?

### Solutions

1. $f = 16\,\mathrm{MHz}/400 = 40$ kHz and $\log_2400 = 8.64$ bits.
2. $\Delta V = 5\cdot0.25/(f\,RC) = 2.44$ mV so $RC = 1.25/(31\,250\cdot2.44\cdot10^{-3}) = 16.4$ ms (corner 9.7 Hz).
3. $t = 0.01/(2\cdot50\,000) = 100$ ns.
