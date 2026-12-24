# 9.9 Output impedance with feedback, across frequency

**Question.** Negative feedback divides an amplifier's output resistance by $1 + T$: a follower with 50 Ω inside looks like a fraction of a milliohm at DC. But the loop gain falls with frequency, so the output impedance rises. How large is it at 1 kHz, 100 kHz and 10 MHz, why does it look like an inductor, and what does that inductor do with a capacitive load?

**You need:** [lesson 9.2](../02-the-four-feedback-topologies/lesson.m.md) (the four topologies) and [lesson 9.8](../08-driving-a-capacitive-load-phase-margin-and-the-isolation-resistor/lesson.m.md) (the capacitive load). **You get:** the closed-loop output impedance of a follower and of a gain-of-10 stage at six frequencies, the equivalent inductance, its resonance with a 10 nF load, and the two impedance curves.

## The circuit

The same op-amp as in lesson 9.8 (single pole at 100 Hz, GBW 10 MHz, $R_o$ = 50 Ω) is used as a follower ($\beta$ = 1) and as a non-inverting stage of gain 10 ($\beta$ = 0.1). Its output feeds a load through nothing else.

| Symbol | Meaning | Value |
|---|---|---|
| $A_0$, $f_a$ | DC gain, open-loop pole | $10^5$, 100 Hz |
| $R_o$ | open-loop output resistance | 50 Ω |
| $\beta$ | feedback fraction | 1 and 0.1 |
| $C_L$ | load for the resonance | 10 nF |

The values are **chosen for the lesson**.

## Equations

Voltage sampling divides the output impedance by one plus the loop gain:

$$Z_{out}(f) = \frac{R_o}{1 + \beta A(f)}, \qquad A(f) = \frac{A_0}{1 + jf/f_a} \tag{1}$$

Between $f_a$ and the closed-loop bandwidth $\beta\,\mathrm{GBW}$, $\beta A \approx \beta\,\mathrm{GBW}/(jf)$ is large, so

$$Z_{out} \approx \frac{R_o}{\beta A} = j\,\frac{R_o f}{\beta\,\mathrm{GBW}} = j\omega L_{eq}, \qquad L_{eq} = \frac{R_o}{2\pi\,\beta\,\mathrm{GBW}} \tag{2}$$

an inductance. With a load capacitance it resonates at

$$f_r = \frac{1}{2\pi\sqrt{L_{eq} C_L}} \tag{3}$$

which is the same phenomenon lesson 9.8 described as a loss of phase margin.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

A0 = 1e5; fa = 100; Ro = 50; GBW = A0*fa
Z = lambda f, b: np.abs(Ro/(1 + b*A0/(1 + 1j*f/fa)))
print('f (Hz)    follower (ohm)  gain 10 (ohm)')
for f in (1, 100, 1e3, 1e5, 1e6, 1e7):
    print(f'{f:<8g}  {Z(f, 1):<14.4g}  {Z(f, 0.1):.4g}')
L1 = Ro/(2*np.pi*GBW); L10 = Ro/(2*np.pi*0.1*GBW)
print(f'equivalent inductance: follower {L1*1e6:.3f} uH, gain 10 {L10*1e6:.2f} uH')
print(f'resonance with 10 nF: follower {1/(2*np.pi*np.sqrt(L1*10e-9))/1e6:.2f} MHz, gain 10 {1/(2*np.pi*np.sqrt(L10*10e-9))/1e6:.3f} MHz')
print(f'check at 10 kHz: |Z| = {Z(1e4, 1):.4f} ohm, 2 pi f L = {2*np.pi*1e4*L1:.4f} ohm')
f = np.logspace(0, 8, 400)
plt.figure()
plt.loglog(f, Z(f, 1), color=(0.165, 0.471, 0.839), lw=2)
plt.loglog(f, Z(f, 0.1), color=(0.922, 0.408, 0.204), lw=2)
plt.loglog([1, 1e8], [Ro, Ro], '--', color=(0.55, 0.55, 0.55), lw=1)
plt.xlabel('frequency (Hz)'); plt.ylabel('|Z_{out}| (ohm)')
plt.title('Output impedance: follower (blue), gain 10 (orange), open loop (gray)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
f (Hz)    follower (ohm)  gain 10 (ohm)
1         0.0005          0.005
100       0.0007071       0.00707
1000      0.005025        0.05024
100000    0.5             4.975
1e+06     4.975           35.35
1e+07     35.36           49.75
equivalent inductance: follower 0.796 uH, gain 10 7.96 uH
resonance with 10 nF: follower 1.78 MHz, gain 10 0.564 MHz
check at 10 kHz: |Z| = 0.0500 ohm, 2 pi f L = 0.0500 ohm
```

At DC the follower's output impedance is **0.5 mΩ**, 50 Ω divided by the loop gain of $10^5$. Above the 100 Hz pole it rises with frequency: 5 mΩ at 1 kHz, **0.5 Ω** at 100 kHz, 5 Ω at 1 MHz, 35 Ω at 10 MHz, close to the open-loop 50 Ω. The gain-of-10 stage has ten times less loop gain and ten times the impedance at every frequency up to its own bandwidth. In between the impedance is that of an inductance of **0.80 µH** (follower) or 7.96 µH (gain 10), which resonates with a 10 nF load at 1.78 MHz or 0.564 MHz: the crossover frequencies found in lesson 9.8.

## Check

```python
import numpy as np
Z = lambda f, b: abs(50/(1 + b*1e5/(1 + 1j*f/100)))
assert abs(Z(0, 1) - 50/(1 + 1e5)) < 1e-12 and abs(Z(1e5, 1) - 0.5) < 0.001, 'follower impedance'
L = 50/(2*np.pi*1e7)
assert abs(Z(1e4, 1) - 2*np.pi*1e4*L) < 1e-4 and abs(1/(2*np.pi*np.sqrt(L*10e-9)) - 1.78e6) < 0.01e6, 'inductance and resonance'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Feedback makes the output impedance tiny only where there is loop gain to spare. Since the loop gain falls by 20 dB per decade above the op-amp's dominant pole, the output impedance rises by 20 dB per decade over most of the audio and radio range: it behaves like a small inductor in series with the output, $L = R_o/(2\pi\beta\,\mathrm{GBW})$. That inductor explains two things at once: a fast load current step produces a voltage spike, and a capacitive load forms an LC resonance with it, the oscillation of lesson 9.8 seen from the load's side. A stage with more closed-loop gain has a larger inductance and a lower resonance. Where a really low impedance is needed at high frequency (a reference for an ADC, a supply rail), the op-amp is helped by a capacitor at the load, which takes over above the frequency where its impedance falls below the op-amp's, with a small resistor to damp the resonance.

## Limits

- The op-amp has a single pole; above its GBW other poles make the impedance rise further or peak.
- $R_o$ is a pure resistance; real output stages have a resistance that changes with current and class of operation.
- Output current limiting is ignored: for large steps the output stage saturates and no small-signal model holds.
- The resonance frequency assumes an ideal inductor; the real impedance also has a resistive part, which sets the damping.
- Only voltage feedback is treated; current-feedback amplifiers behave differently.

## Exercises

1. What is a follower's output impedance at 1 kHz with GBW = 1 MHz and $R_o$ = 50 Ω?
2. What is the equivalent inductance of a gain-of-2 stage with the op-amp of this lesson?
3. A load step of 10 mA has most of its energy around 100 kHz. Roughly what voltage spike does the follower show?

### Solutions

1. $R_o f/\mathrm{GBW} = 50\cdot10^3/10^6 = 0.05$ Ω.
2. $50/(2\pi\cdot0.5\cdot10^7) = 1.59$ µH.
3. $10\,\mathrm{mA}\cdot0.5\,\Omega = 5$ mV.
