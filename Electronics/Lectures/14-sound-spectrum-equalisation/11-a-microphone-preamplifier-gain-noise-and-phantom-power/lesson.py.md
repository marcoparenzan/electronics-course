# 14.11 A microphone preamplifier: gain, noise and phantom power

**Question.** A dynamic microphone gives a couple of millivolts for a loud voice; a mixer wants more than a volt. The preamplifier must add some 50 dB of gain without adding audible hiss, and for a condenser microphone it must also send it power down the same cable. How much gain is needed, how much noise does the preamplifier add compared with the microphone's own resistance, and how much voltage does the microphone get from phantom power?

**You need:** [lesson 18.7](../../18-sensors-measurement-and-tolerances/07-noise-in-an-amplifier-and-the-source-resistance/lesson.m.md) (noise and the source resistance), [lesson 14.10](../10-sound-pressure-level-loudness-and-a-weighting/lesson.m.md) (sound pressure level) and [lesson 14.5](../05-microphones-loudspeakers-crossovers/lesson.m.md) (microphones). **You get:** the gain for two microphones, the noise of the source and of the preamplifier over the audio band, the equivalent input noise in dBu, the noise figure, the equivalent noise level in dB SPL, and the phantom voltage at the microphone.

## The circuit

A balanced microphone line feeds a low-noise differential preamplifier. A dynamic microphone is a coil: a source of 200 Ω. A condenser microphone has its own electronics, powered by "phantom" 48 V fed to both signal wires through two 6.81 kΩ resistors and returned on the shield.

| Symbol | Meaning | Value |
|---|---|---|
| dynamic microphone | sensitivity, resistance | 2 mV/Pa, 200 Ω |
| condenser microphone | sensitivity, current drawn | 10 mV/Pa, 5 mA |
| target | output for 94 dB SPL (1 Pa) | +4 dBu (1.228 V rms) |
| preamplifier | $e_n$, $i_n$ | 1 nV/√Hz, 2 pA/√Hz |
| band | | 20 Hz – 20 kHz |
| phantom | supply, feed resistors | 48 V, 2 × 6.81 kΩ |
| temperature | | 300 K |

The values are **chosen for the lesson**.

## Equations

**Gain.** $G = V_{out}/(S \cdot 1\,\mathrm{Pa})$, in dB $20\log_{10}G$; 0 dBu is 0.775 V rms.

**Noise.** Over a bandwidth $B$ the source resistance and the amplifier give

$$v_{n} = \sqrt{\left(4kTR_s + e_n^2 + (i_n R_s)^2\right)B} \tag{1}$$

The equivalent input noise is $\mathrm{EIN} = 20\log_{10}(v_n/0.775)$ dBu; the noise figure is the ratio of the total to the source's own noise, $\mathrm{NF} = 10\log_{10}\left[(4kTR_s + e_n^2 + i_n^2R_s^2)/(4kTR_s)\right]$.

**Equivalent noise level.** The pressure that would give the same voltage as the noise: $20\log_{10}\left(\dfrac{v_n/S}{20\,\mu\mathrm{Pa}}\right)$ dB SPL.

**Phantom.** Both wires are fed in parallel, $R = 6.81\,\mathrm{k}/2$: the microphone sees $48 - I R$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

k4T = 4*1.380649e-23*300; en = 1e-9; i_n = 2e-12; B = 20e3 - 20; Vout = 0.775*10**(4/20)
print('microphone  sensitivity (mV/Pa)  gain (dB)')
for name, S in (('dynamic', 2e-3), ('condenser', 10e-3)):
    print(f'{name:<10s}  {S*1e3:<19.0f}  {20*np.log10(Vout/S):.1f}')
Rs = 200
vs = np.sqrt(k4T*Rs*B); vt = np.sqrt((k4T*Rs + en**2 + (i_n*Rs)**2)*B)
print(f'source noise {vs*1e6:.3f} uV, total {vt*1e6:.3f} uV over {B:.0f} Hz')
print(f'EIN {20*np.log10(vt/0.775):.1f} dBu (the 200 ohm resistor alone: {20*np.log10(vs/0.775):.1f} dBu); noise figure {10*np.log10((k4T*Rs + en**2 + (i_n*Rs)**2)/(k4T*Rs)):.2f} dB')
print(f'equivalent noise level with the dynamic microphone: {20*np.log10(vt/2e-3/20e-6):.1f} dB SPL')
print(f'signal-to-noise for 94 dB SPL: {20*np.log10(2e-3/vt):.1f} dB')
Rp = 6.81e3/2
print(f'phantom: {48 - 5e-3*Rp:.2f} V at the microphone at 5 mA; {48/Rp*1e3:.1f} mA into a short')
R = np.logspace(1, 5, 200)
plt.figure()
plt.loglog(R, np.sqrt(k4T*R)*1e9, color=(0.55, 0.55, 0.55), lw=2)
plt.loglog(R, np.sqrt(k4T*R + en**2 + (i_n*R)**2)*1e9, color=(0.165, 0.471, 0.839), lw=2)
plt.xlabel('source resistance (ohm)'); plt.ylabel('noise density (nV/rtHz)')
plt.title('Noise: source resistor alone (gray), with the preamplifier (blue)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
microphone  sensitivity (mV/Pa)  gain (dB)
dynamic     2                    55.8
condenser   10                   41.8
source noise 0.257 uV, total 0.299 uV over 19980 Hz
EIN -128.3 dBu (the 200 ohm resistor alone: -129.6 dBu); noise figure 1.30 dB
equivalent noise level with the dynamic microphone: 17.5 dB SPL
signal-to-noise for 94 dB SPL: 76.5 dB
phantom: 30.98 V at the microphone at 5 mA; 14.1 mA into a short
```

To turn 94 dB SPL into +4 dBu, the dynamic microphone needs **55.8 dB** of gain and the condenser 41.8 dB. Over the audio band the 200 Ω source alone makes 0.257 µV of noise; the preamplifier raises it to **0.299 µV**, an equivalent input noise of **−128.3 dBu** against −129.6 dBu for an ideal amplifier: a noise figure of 1.3 dB. With the dynamic microphone that noise equals a sound of 17.5 dB SPL, and a 94 dB voice is 76.5 dB above it. Phantom power through 3.4 kΩ leaves **31.0 V** at a condenser microphone drawing 5 mA; a short on the line draws 14.1 mA.

## Check

```python
import numpy as np
k4T = 4*1.380649e-23*300; B = 19980
vt = np.sqrt((k4T*200 + 1e-18 + (2e-12*200)**2)*B)
assert abs(20*np.log10(0.775*10**0.2/2e-3) - 55.8) < 0.05, 'gain'
assert abs(20*np.log10(vt/0.775) + 128.3) < 0.05 and abs(20*np.log10(vt/2e-3/20e-6) - 17.5) < 0.05, 'noise'
assert abs(48 - 5e-3*3405 - 30.98) < 0.01, 'phantom'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A microphone preamplifier has two jobs: a lot of gain, 40 to 60 dB, and very little added noise. The noise floor is set first by the microphone itself: a 200 Ω coil makes its own thermal noise, and a good preamplifier adds only a decibel or so to it. The figure of merit printed on mixing desks, an EIN near −128 dBu, is exactly this: the noise of a 200 Ω resistor plus a little. The equivalent noise of about 18 dB SPL is quieter than any room, so in practice the room and the singer's distance decide the hiss, not the electronics. Condenser microphones are more sensitive and need less gain, but contain an amplifier that must be powered; phantom power sends 48 V through matched resistors on both signal wires, so the balanced audio signal does not see it, and limits the current so a short does no harm.

## Limits

- The amplifier noise is flat; real $e_n$ rises at low frequency (flicker noise), adding to the low end of the band.
- No weighting is applied; A-weighted noise (lesson 14.10) is a few decibels lower.
- The microphone is a resistor; a dynamic capsule's impedance rises with frequency, and its own noise is that of its real part.
- The gain of the preamplifier is assumed exact; its input stage also has a maximum input level, which a loud source near a condenser microphone can exceed.
- Phantom power has several voltage standards (12, 24, 48 V); the feed resistors and the current allowed differ.

## Exercises

1. What gain brings a condenser microphone (10 mV/Pa) at 110 dB SPL to +4 dBu?
2. What EIN and noise figure does a preamplifier with $e_n$ = 3 nV/√Hz give with the 200 Ω source?
3. What voltage reaches a microphone drawing 10 mA from phantom power?

### Solutions

1. 110 dB SPL is 6.32 Pa, so 63.2 mV; $20\log_{10}(1.228/0.0632) = 25.8$ dB.
2. −123.8 dBu, noise figure 5.8 dB.
3. $48 - 10\,\mathrm{mA}\cdot3.405\,\mathrm{k}\Omega = 13.95$ V, too little for many microphones.
