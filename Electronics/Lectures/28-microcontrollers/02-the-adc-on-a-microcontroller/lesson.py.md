# 28.2 The ADC of a microcontroller: source impedance, reference and oversampling

**Question.** The ADC of a microcontroller charges a small sampling capacitor through an internal switch during a short acquisition time: how large may the impedance of the source be before the reading is wrong? What does a supply that is also the reference do to a reading? How many bits does a noisy signal really give, and how many more does averaging many samples (oversampling) add?

**You need:** [chapter 12.7](../../12-digital-electronics/07-analogue-to-digital/lesson.m.md) (analogue to digital), [chapter 13.10](../../13-automatic-control/10-sampling/lesson.m.md) (sampling) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) (the RC time constant). **You get:** the maximum source impedance for a given resolution, the error of a source that is too weak, the reading of a ratiometric measurement against an absolute one, the effective number of bits of a noisy converter and the error of the average of $N$ samples with dither.

## The circuit

The source (resistance $R_s$, with a capacitor $C_{ext}$ at the pin) charges the sampling capacitor $C_{sh}$ through the switch $R_{sw}$.

| Symbol | Meaning | Value |
|---|---|---|
| $n$ | bits of the converter | 10 |
| $V_{ref}$ | reference | 5 V (the supply) |
| $C_{sh}$, $R_{sw}$ | sampling capacitor and switch | 14 pF, 1 kΩ |
| $t_{acq}$ | acquisition time | 12 µs (1.5 cycles of a 125 kHz ADC clock) |
| $C_{ext}$ | capacitor at the pin | 100 nF |
| $\sigma$ | noise of the converter | 1.5 LSB rms |

The values are **chosen for the lesson**; they are typical orders of magnitude for a 10-bit converter, and the datasheet gives the real ones.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 2.3 V',
    'resistor 0,8 5,8 Rs 10 kohm',
    'switch 5,8 8,8 SAMPLE',
    'resistor 8,8 11,8 Rsw 1 kohm',
    'capacitor 11,8 11,3 Csh 14 pF',
    'wire 0,3 11,3',
    'ground 0,3',
], 'A source, the sampling switch and the sampling capacitor')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Acquisition.** The sampling capacitor charges with the time constant $\tau = (R_s + R_{sw})C_{sh}$, so after $t_{acq}$ the error left from a full-scale step is $V_{ref}e^{-t_{acq}/\tau}$. For an error of half an LSB with $n$ bits

$$R_s \le \frac{t_{acq}}{C_{sh}\ln 2^{\,n+1}} - R_{sw} \tag{1}$$

A capacitor $C_{ext} \gg C_{sh}$ at the pin changes the problem: it gives the charge and the error is the charge sharing $C_{sh}/(C_{sh}+C_{ext})$ of the previous voltage.

**Ratiometric reading.** The code is $2^nV_{in}/V_{ref}$: if $V_{ref}$ is the supply and $V_{in}$ is a divider of the same supply, the supply cancels; if $V_{in}$ is fixed, it does not.

**Noise.** Quantisation alone has $\sigma_q = \mathrm{LSB}/\sqrt{12}$ and a signal to noise of $6.02\,n + 1.76$ dB. With a further noise $\sigma$ the effective number of bits is

$$\mathrm{ENOB} = n - \log_2\sqrt{\frac{\sigma^2 + \sigma_q^2}{\sigma_q^2}} \tag{2}$$

**Oversampling.** The mean of $N$ independent samples has the noise $\sigma/\sqrt{N}$: $4$ times the samples give one bit more. With a deterministic dither (a sawtooth of one LSB peak to peak) the error of the mean falls as $1/N$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

n = 10; vref = 5; lsb = vref/2**n
csh = 14e-12; rsw = 1e3; tacq = 12e-6; cext = 100e-9; sig = 1.5

# 1. maximum source impedance for half an LSB
print('bits  max Rs (kohm)')
for nb in (8, 10, 12):
    rm = tacq/(csh*np.log(2**(nb+1))) - rsw
    print(f'{nb:4d}  {rm/1e3:8.1f}')
rmax = tacq/(csh*np.log(2**(n+1))) - rsw

# 2. error left by a source that is too weak (full-scale step)
print()
print('Rs (kohm)  error (LSB)')
for rs in (1e3, 10e3, 100e3, 1e6):
    e = vref*np.exp(-tacq/((rs+rsw)*csh))/lsb
    print(f'{rs/1e3:9.0f}  {e:12.3g}')
chs = csh/(csh+cext)*2**n
print(f'charge sharing with {cext*1e9:g} nF at the pin: {chs:.2f} LSB')

# 3. the supply is the reference
vin = 2.5; c5 = vin/5*2**n; c475 = vin/4.75*2**n
print(f'fixed 2.5 V: code {c5:.0f} at 5 V, {c475:.0f} at 4.75 V ({c475-c5:+.0f} LSB)')
print(f'divider of the supply: {0.5*2**n:.0f} at 5 V, {0.5*2**n:.0f} at 4.75 V')

# 4. noise and effective bits
sq = 1/np.sqrt(12)
for nb in (8, 10, 12):
    print(f'{nb:2d} bits: SQNR {6.02*nb+1.76:.2f} dB')
enob = lambda s: n - np.log2(np.sqrt(s**2+sq**2)/sq)
print(f'ENOB with {sig:.1f} LSB noise: {enob(sig):.2f} bits; with 16 samples averaged: {enob(sig/4):.2f} bits')

# 5. oversampling with a sawtooth dither: worst error over many inputs
Ns = [1, 4, 16, 64, 256]; worst = []
for N in Ns:
    d = (np.arange(N)+0.5)/N - 0.5
    w = 0
    for j in range(20):
        x = 471 + (j+0.5)/20
        m = np.mean(np.floor(x + d + 0.5))
        w = max(w, abs(m - x))
    worst.append(w)
print()
print('N    worst error (LSB)')
for N, w in zip(Ns, worst):
    print(f'{N:4d}  {w:.4f}')
rs = np.logspace(2, 6, 60)
e = vref*np.exp(-tacq/((rs+rsw)*csh))/lsb
plt.figure()
plt.loglog(rs/1e3, e, color=(0.165, 0.471, 0.839), lw=2)
plt.loglog(rs/1e3, 0.5*np.ones_like(rs), color=(0.55, 0.55, 0.55))
plt.xlabel('source impedance Rs (kohm)'); plt.ylabel('error left (LSB)')
plt.title('Settling error at the end of the acquisition')
plt.show()
```

![Figure 2](lesson.py_images/cell-003-1.png)

```text
bits  max Rs (kohm)
   8     136.4
  10     111.4
  12      94.1

Rs (kohm)  error (LSB)
        1     7.66e-184
       10      1.48e-31
      100         0.211
     1000           435
charge sharing with 100 nF at the pin: 0.14 LSB
fixed 2.5 V: code 512 at 5 V, 539 at 4.75 V (+27 LSB)
divider of the supply: 512 at 5 V, 512 at 4.75 V
 8 bits: SQNR 49.92 dB
10 bits: SQNR 61.96 dB
12 bits: SQNR 74.00 dB
ENOB with 1.5 LSB noise: 7.60 bits; with 16 samples averaged: 9.29 bits

N    worst error (LSB)
   1  0.4750
   4  0.1250
  16  0.0250
  64  0.0063
 256  0.0016
```

For a 10-bit converter with 12 µs of acquisition the source may have up to **111 kΩ** (136 kΩ at 8 bits, 94 kΩ at 12 bits); a source of 100 kΩ leaves 0.21 LSB, one of 1 MΩ leaves 435 LSB, a full-scale error. A capacitor of 100 nF at the pin makes the charge sharing 0.14 LSB. When the supply is the reference, a fixed 2.5 V reads 512 at 5 V and **539** at 4.75 V (+27 LSB, 5.3 %), while a divider of the same supply reads 512 in both cases. Quantisation alone gives 49.9, 62.0 and 74.0 dB at 8, 10 and 12 bits; with 1.5 LSB of noise the converter is a **7.60-bit** one, and 16 averaged samples bring it to **9.29 bits**. With the dither the worst error of the mean is 0.475, 0.125, 0.025, 0.0063 and 0.0016 LSB for $N$ = 1, 4, 16, 64 and 256.

## Check

```python
assert abs(rmax/1e3 - 111.4) < 0.1 and abs(tacq/(csh*np.log(2**9)) - rsw - 136.4e3) < 100 and abs(tacq/(csh*np.log(2**13)) - rsw - 94.1e3) < 100, 'maximum Rs'
assert abs(vref*np.exp(-tacq/((100e3+rsw)*csh))/lsb - 0.211) < 0.001 and abs(vref*np.exp(-tacq/((1e6+rsw)*csh))/lsb - 435) < 1 and abs(chs - 0.14) < 0.005, 'settling'
assert abs(c475 - c5 - 27) < 0.5 and c5 == 512, 'ratiometric'
assert abs(6.02*10+1.76 - 61.96) < 1e-9 and abs(enob(sig) - 7.60) < 0.01 and abs(enob(sig/4) - 9.29) < 0.01, 'ENOB'
assert abs(worst[0] - 0.475) < 1e-9 and abs(worst[1] - 0.125) < 1e-9 and abs(worst[4] - 0.0016) < 1e-4 and worst[4] < worst[3] < worst[2], 'oversampling'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The source must charge $C_{sh}$ through $R_s + R_{sw}$ to within half an LSB in $t_{acq}$, and the allowed $R_s$ falls with the number of bits (111 kΩ at 10 bits here); beyond it the error grows exponentially, and a capacitor at the pin turns the problem into a small charge-sharing error. A reference that is the supply moves every reading when it sags, unless the measurement is ratiometric. Noise costs bits (1.5 LSB of noise leaves 7.6 of 10), and averaging gives them back at the rate of one bit for four samples, or faster with a dither that is a known sequence; either way the signal must be still during the $N$ samples.

## Limits

- The datasheets ask for much lower source impedances (often 10 kΩ) than equation (1) gives: there are leakage currents, the charge injected by the switch and the crosstalk of the multiplexer that the one-pole model does not have.
- The error of the oversampling holds only if the noise is white and at least about one LSB; with less noise the average converges to the quantised value and not to the signal, which is why the dither is added.
- Offset, gain error and non-linearity of the converter (a few LSB) do not average out; only the noise does.
- A signal that moves during the $N$ samples is low-pass filtered by the average, and the sample rate falls by $N$ (chapter 13.10).
- The sawtooth dither is an ideal sequence; a real one is a PWM or a noise source and has its own limits (chapter 28.1).

## Exercises

1. What is the maximum source impedance for 12 bits with $t_{acq}$ = 24 µs?
2. How many samples must be averaged to bring 1.5 LSB of noise to an ENOB of 9 bits at 10 bits?
3. How many LSB does a fixed voltage move at 12 bits when the 5 V reference falls by 5 %?

### Solutions

1. $24\,\mu\mathrm{s}/(14\,\mathrm{pF}\cdot\ln8192) - 1\,\mathrm{k}\Omega = 190.3 - 1 = 189.2$ kΩ.
2. $\mathrm{ENOB} = 9$ needs $\sqrt{\sigma^2+\sigma_q^2}/\sigma_q = 2$, so $\sigma = \sqrt3\,\sigma_q = 0.5$ LSB and $N = (1.5/0.5)^2 = 9$.
3. The code changes by the factor $1/0.95 - 1 = 5.26$ %, i.e. $2048\cdot0.0526 \approx 108$ LSB.
