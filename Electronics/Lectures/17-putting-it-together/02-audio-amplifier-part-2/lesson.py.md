# 17.2 Audio amplifier, part 2

**Question.** Is it stable, how clean is it, and how hot does it get?

**You need:** [chapter 17.1](../01-audio-amplifier-part-1/lesson.m.md), [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md) and [chapter 7.8](../../07-one-transistor-amplifiers/08-noise/lesson.m.md). **You get:** stability margin, distortion, noise and dissipation.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_m$ | compensation capacitor | 10 pF, then 470 pF |
| parasitics | invented, in place of the transistor capacitances | 100 pF to 4 nF |
| $\hat v$ | output amplitude | 12 V |
| $R_s$ | source resistance | 1 kΩ |

## Equations

**Stability.** Break the loop at the inverting input: the **loop gain** $T(s)$ is what comes back. With the phase of $-T$ included, the **phase margin** at $|T| = 1$ is

$$PM = 180^\circ + \arg T(j\omega_c) \tag{1}$$

A capacitor $C_m$ across the voltage stage (Miller, chapter 8.3) makes one pole dominant: less bandwidth, more margin.

**Distortion** is divided by about $1+T$ by the feedback, which is why $T$ should be large in the audio band.

**Noise** at the input, from the resistances seen there:

$$e_n^2 = 4kT\,(R_s + R_1\parallel R_2) + e_{pair}^2 \tag{2}$$

**Dissipation** of the output stage with a sine of amplitude $\hat v$:

$$P_d = \frac{2V_{CC}\hat v}{\pi R_L} - \frac{\hat v^2}{2R_L} \tag{3}$$

largest at $\hat v = 2V_{CC}/\pi$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_ac, circuit_tran

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
# the whole amplifier as a netlist: signal source src, spread of bias voltage vb
def amp(src, vb):
    return ['V1 p 0 18', 'V2 m 0 -18', 'V3 in 0 ' + src,
            'I1 p t 2m', 'Q1 c1 fb t pnp bf=200', 'Q2 c2 in t pnp bf=200',
            'Q3 c1 c1 m npn bf=200', 'Q4 c2 c1 m npn bf=200',
            'Q5 b c2 m npn bf=200', 'I2 p a 20m', f'V4 a b {vb:.9g}',
            'Q6 p a e1 npn bf=150', 'Q7 m b e2 pnp bf=150', 'R3 e1 out 0.33', 'R4 out e2 0.33',
            'R5 out 0 8', 'R2 out fb 22k', 'R1 fb 0 1k', 'C1 c2 b 470p']
```

```python
vb = 1.5926
# parasitic capacitances, invented: they give the other poles a real transistor would have
par = ['C3 a e1 4n', 'C4 b e2 4n', 'C5 c2 m 100p', 'C6 b 0 100p', 'C7 fb 0 100p']

# loop broken at the inverting input: the inductor keeps the DC bias, the source drives fb for AC
def loop(vb, cm, par):
    n = amp('0', vb)
    n[-3], n[-2], n[-1] = 'R2 out x 22k', 'R1 x 0 1k', f'C1 c2 b {cm:.12g}'
    return n + par + ['L9 x fb 1000', 'C9 fb s 1', 'V9 s 0 ac(1,0)']

f = np.logspace(1, 10, 600)
T = []
for cm in [10e-12, 470e-12]:
    r = circuit_ac(loop(vb, cm, par), f)
    T.append(-r.v['x']/r.v['fb'])
```

```python
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1)
plt.semilogx(f, 20*np.log10(np.abs(T[0])), color=ORANGE, linewidth=2, label='10 pF')
plt.semilogx(f, 20*np.log10(np.abs(T[1])), color=BLUE, linewidth=2, label='470 pF')
plt.semilogx(f, np.zeros(len(f)), '--', color=GRAY)
plt.ylabel('dB'); plt.title('Loop gain'); plt.legend()
ph, fc, PM = [], [], []
for Tk_ in T:
    phase = np.cumsum(np.append(np.angle(Tk_[0]), np.angle(Tk_[1:]/Tk_[:-1])))*180/np.pi
    i = np.flatnonzero(np.abs(Tk_) < 1)[0]
    ph.append(phase)
    fc.append(f[i])
    PM.append(180 + phase[i])
plt.subplot(2, 1, 2)
plt.semilogx(f, ph[0], color=ORANGE, linewidth=2)
plt.semilogx(f, ph[1], color=BLUE, linewidth=2)
plt.ylabel('degrees'); plt.xlabel('Hz')
plt.show()
crossover_kHz = [x/1e3 for x in fc]
T1k_dB = 20*np.log10(abs(np.interp(1e3, f, np.abs(T[1]))))
print(f'crossover_kHz = [{crossover_kHz[0]:.4f} {crossover_kHz[1]:.4f}]')
print(f'PM = [{PM[0]:.4f} {PM[1]:.4f}]')
print(f'T1k_dB = {T1k_dB:.4f}')
```

![Figure 1](lesson.py_images/cell-007-1.png)

```text
crossover_kHz = [20441.7244 540.6151]
PM = [69.2539 89.9286]
T1k_dB = 50.1384
```

### Distortion, with and without bias

```python
def thd(v):
    X = np.abs(np.fft.fft(v))
    h = X[5:51:5]
    return np.sqrt(np.sum(h[1:]**2))/h[0]

source = f'sin(0,{12/23:.6g},1k)'
out, THD = [], []
for bias in [vb, 1.0]:
    r = circuit_tran(amp(source, bias), 1e-6, 7e-3)
    o = r.v['out'][-5000:]                        # five whole periods
    out.append(o)
    THD.append(thd(o))
THD_percent = [100*x for x in THD]
print(f'THD_percent = [{THD_percent[0]:.4f} {THD_percent[1]:.4f}]')
plt.figure()
plt.plot(np.arange(1, 5001)/1000, out[1] - out[0], color=ORANGE)
plt.xlabel('time (ms)'); plt.ylabel('V'); plt.title('What under-biasing adds to the output')
plt.show()
```

![Figure 2](lesson.py_images/cell-009-1.png)

```text
THD_percent = [0.0003 0.0118]
```

### Noise

```python
k_, Tk, Rs = 1.380649e-23, 298, 1000
Rfb = 1/(1/1000 + 1/22000)
gm = 1e-3/(k_*Tk/1.602176634e-19)                        # each input transistor at 1 mA
e2 = 4*k_*Tk*(Rs + Rfb) + 2*(2*k_*Tk/gm)                 # two transistors, shot noise
noise_in_uV = 1e6*np.sqrt(e2*20e3)
noise_out_uV = 23*noise_in_uV
SNR_dB = 20*np.log10((12.65/np.sqrt(2))/(noise_out_uV*1e-6))
print(f'noise_in_uV = {noise_in_uV:.4f}')
print(f'noise_out_uV = {noise_out_uV:.4f}')
print(f'SNR_dB = {SNR_dB:.4f}')
```

```text
noise_in_uV = 0.8077
noise_out_uV = 18.5779
SNR_dB = 113.6516
```

### Heat

```python
v = np.linspace(0, 17, 200)
Pd = 2*18*v/(np.pi*8) - v**2/(2*8)
i = np.argmax(Pd)
Pdmax = Pd[i]
plt.figure()
plt.plot(v**2/16, Pd, color=ORANGE, linewidth=2)
plt.xlabel('output power (W)'); plt.ylabel('dissipation (W)'); plt.title('The heat is largest well below full power')
plt.show()
at_volts = v[i]
Rsa = (125 - 40)/(Pdmax + 2*18*0.08) - 1.0          # K/W, chapter 15.16, quiescent power included
print(f'Pdmax = {Pdmax:.4f}')
print(f'at_volts = {at_volts:.4f}')
print(f'Rsa = {Rsa:.4f}')
```

![Figure 3](lesson.py_images/cell-013-1.png)

```text
Pdmax = 8.2070
at_volts = 11.4472
Rsa = 6.6666
```

## Check

More compensation gives more margin and less bandwidth; correct bias gives much less distortion; (3) peaks at $2V_{CC}/\pi$.

```python
assert PM[1] > 60 and PM[1] > PM[0] and fc[1] < fc[0], '(1)'
assert THD[1] > 3*THD[0] and THD[0] < 0.001, 'distortion'
assert abs(at_volts - 36/np.pi) < 0.1 and SNR_dB > 90, 'noise and heat'
print('all checks passed')
```

```text
all checks passed
```

### Answer

With 470 pF it has a comfortable margin, distortion is tiny with the right bias, and the heat sink is set by the worst case, not by full power.

## Limits

- The capacitances are stand-ins: the margin of a real circuit must be **measured**, with a square wave and a capacitive load.
- Simulated distortion with identical, ideal transistors is far lower than real.

## Exercises

1. Loop gain at 20 kHz, if it falls 20 dB per decade and is 40 dB at 200 kHz... at 20 kHz?
2. Output noise if $R_s = 0$?
3. Why not compensate with a very large capacitor?

### Solutions

```python
print(f'1.  {40 + 20} dB')
print(f'2.  {23*1e6*np.sqrt((4*k_*Tk*Rfb + 4*k_*Tk/gm)*20e3):.1f} uV')
print(f'3.  less loop gain at high audio frequencies, and the VAS cannot charge it: slew rate {20e-3/470e-12/1e6:.1f} V/us')
```

```text
1.  60 dB
2.  13.1 uV
3.  less loop gain at high audio frequencies, and the VAS cannot charge it: slew rate 42.6 V/us
```

## Summary

- Margin, distortion, noise, heat: the four checks before building.

**Next:** [chapter 17.3](../03-a-linear-regulator-is-a-control-loop/lesson.m.md).

**Further reading** (not consulted while writing this lesson). B. Cordell, *Designing Audio Power Amplifiers*, McGraw-Hill, 2011.
