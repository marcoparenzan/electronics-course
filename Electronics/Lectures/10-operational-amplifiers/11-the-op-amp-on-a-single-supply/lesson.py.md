# 10.11 The op-amp on a single supply

**Question.** The op-amp circuits so far ran from ±15 V, with the signal centred on ground. A battery or a USB port gives one supply, 0 to 5 V, and an audio signal swings both ways. How is the circuit biased at mid-supply, which capacitors set the low-frequency corners, how large may the signal be with an ordinary output stage and with a rail-to-rail one, and how much supply ripple gets into the bias?

**You need:** [lesson 10.1](../01-the-ideal-op-amp/lesson.m.md) (the ideal op-amp), [lesson 8.1](../../08-frequency-limits-and-multi-transistor-circuits/01-low-frequency-response/lesson.m.md) (low-frequency response) and [lesson 10.10](../10-designing-a-gain-stage-resistor-values-and-errors/lesson.m.md) (a gain stage). **You get:** the three low-frequency corners and the overall response, the gain at 20 Hz, the largest input and output signals for two output stages, and the rejection of supply ripple by the bias filter.

## The circuit

A non-inverting stage of gain 10 runs from a single 5 V supply. A divider of two 100 kΩ resistors makes 2.5 V, filtered by a 10 µF capacitor; it biases the non-inverting input through the divider's own resistance (50 kΩ). The signal comes in through $C_{in}$. The gain resistor $R_g$ goes to ground through $C_g$, so the DC gain is 1 and the output sits at 2.5 V. The output reaches a 10 kΩ load through $C_{out}$.

| Symbol | Meaning | Value |
|---|---|---|
| supply | | 5 V |
| bias | divider, filter capacitor | 2 × 100 kΩ, 10 µF |
| $R_f$, $R_g$ | gain resistors | 90 kΩ, 10 kΩ |
| $C_{in}$, $C_g$, $C_{out}$ | coupling capacitors | 1 µF, 10 µF, 10 µF |
| load | | 10 kΩ |
| output swing | ordinary stage; rail-to-rail | 1.5 V from each rail; 50 mV from each rail |
| ripple | on the supply | 100 Hz |

The values are **chosen for the lesson**.

## Equations

Each capacitor makes a high-pass corner with the resistance it sees:

$$f_{in} = \frac{1}{2\pi C_{in} R_{bias}}, \qquad f_g = \frac{1}{2\pi C_g R_g}, \qquad f_{out} = \frac{1}{2\pi C_{out} R_L} \tag{1}$$

with $R_{bias}$ = 100 kΩ ∥ 100 kΩ. The midband gain is $1 + R_f/R_g$; the $C_g$ branch gives a gain falling to 1 below $f_g$:

$$H(f) = \frac{jf/f_{in}}{1 + jf/f_{in}}\cdot\left(1 + \frac{R_f/R_g}{1 + f_g/(jf)}\right)\cdot\frac{jf/f_{out}}{1 + jf/f_{out}} \tag{2}$$

**Headroom.** Around a 2.5 V bias, an output that can reach within $V_{sat}$ of each rail swings $\pm(2.5 - V_{sat})$ peak.

**Ripple.** The bias divider passes half of the supply ripple, attenuated by its filter: $V_{bias}/V_{ripple} = \tfrac12\cdot 1/\sqrt{1 + (2\pi f R_{bias} C)^2}$, and the stage multiplies what reaches its input by the gain.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

Rb = 50e3; Cin = 1e-6; Rf = 90e3; Rg = 10e3; Cg = 10e-6; Cout = 10e-6; RL = 10e3; Cb = 10e-6
fin = 1/(2*np.pi*Cin*Rb); fg = 1/(2*np.pi*Cg*Rg); fo = 1/(2*np.pi*Cout*RL)
print(f'corners: input {fin:.2f} Hz, gain leg {fg:.2f} Hz, output {fo:.2f} Hz; midband gain {1 + Rf/Rg:.0f}')
H = lambda f: np.abs((1j*f/fin)/(1 + 1j*f/fin)*(1 + (Rf/Rg)/(1 + fg/(1j*f)))*(1j*f/fo)/(1 + 1j*f/fo))
print('f (Hz)  gain (dB)')
for f in (2, 5, 10, 20, 50, 1000):
    print(f'{f:<6g}  {20*np.log10(H(f)):.2f}')
lo, hi = 0.5, 1000
for it in range(60):
    fm = np.sqrt(lo*hi)
    if H(fm) < 10/np.sqrt(2): lo = fm
    else: hi = fm
print(f'overall -3 dB corner: {fm:.2f} Hz')
for vs in (1.5, 0.05):
    print(f'output reaching {vs:.2f} V from the rails: {2.5 - vs:.2f} V peak out, {(2.5 - vs)/10:.3f} V peak in')
k = 0.5/np.sqrt(1 + (2*np.pi*100*Rb*Cb)**2)
print(f'100 Hz ripple at the bias: {k:.5f} of the supply ({20*np.log10(k):.1f} dB); at the output {10*k:.4f} ({20*np.log10(10*k):.1f} dB)')
f = np.logspace(0, 4, 300)
plt.figure()
plt.semilogx(f, 20*np.log10(H(f)), color=(0.165, 0.471, 0.839), lw=2)
plt.semilogx([1, 1e4], [17, 17], '--', color=(0.55, 0.55, 0.55), lw=1)
plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)')
plt.title('Single-supply stage of gain 10: response (blue), -3 dB line (gray)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
corners: input 3.18 Hz, gain leg 1.59 Hz, output 1.59 Hz; midband gain 10
f (Hz)  gain (dB)
2       10.28
5       17.69
10      19.36
20      19.84
50      19.97
1000    20.00
overall -3 dB corner: 4.30 Hz
output reaching 1.50 V from the rails: 1.00 V peak out, 0.100 V peak in
output reaching 0.05 V from the rails: 2.45 V peak out, 0.245 V peak in
100 Hz ripple at the bias: 0.00159 of the supply (-56.0 dB); at the output 0.0159 (-36.0 dB)
```

The three corners are at 3.18 Hz (input), 1.59 Hz (gain leg) and 1.59 Hz (output); together they put the overall −3 dB point at **4.30 Hz**, and the stage is within 0.16 dB of its midband 20 dB at 20 Hz. With an output that comes within 1.5 V of each rail the signal can swing only **1.0 V peak** (0.1 V at the input); a rail-to-rail output reaching within 50 mV allows **2.45 V peak** (0.245 V in). The 10 µF on the bias divider passes 0.00159 of a 100 Hz supply ripple (−56 dB) to the input, and the gain of 10 brings it to −36 dB at the output.

## Check

```python
import numpy as np
fin = 1/(2*np.pi*1e-6*50e3); fg = 1/(2*np.pi*10e-6*10e3)
assert abs(fin - 3.183) < 0.001 and abs(fg - 1.592) < 0.001, 'corners'
H = lambda f: abs((1j*f/fin)/(1 + 1j*f/fin)*(1 + 9/(1 + fg/(1j*f)))*(1j*f/fg)/(1 + 1j*f/fg))
assert abs(H(4.30) - 10/np.sqrt(2)) < 0.01 and abs(20*np.log10(H(20)) - 19.84) < 0.01, 'response'
assert abs(20*np.log10(0.5/np.sqrt(1 + (2*np.pi*100*0.5)**2)) + 56.0) < 0.05, 'ripple'
print('all checks passed')
```

```text
all checks passed
```

### Answer

On a single supply the signal must live around a bias point, normally half the supply, so that it can swing both ways. A divider makes the bias; a capacitor on it keeps the supply's noise out of the signal; coupling capacitors keep the DC levels of source, stage and load apart, and a capacitor in series with the gain resistor makes the DC gain 1 so the output sits exactly at the bias. Each capacitor adds a high-pass corner, and the corners stack: three corners near 2–3 Hz give an overall corner above 4 Hz. Headroom is the other constraint: from 5 V an ordinary op-amp output gives away 3 V of the 5, while a rail-to-rail output keeps almost all of it, which is why single-supply designs use rail-to-rail parts. The bias filter is what decides how much of the supply's hum reaches the output: here −36 dB, which is audible in a quiet system and is improved by a larger capacitor or a separate reference.

## Limits

- The op-amp is ideal apart from its output swing; its own supply rejection, input range (which must include the bias point) and bandwidth are ignored.
- Electrolytic coupling capacitors have tolerances of ±20 % and leakage, which shifts the DC levels slightly.
- At power-up the capacitors charge and the output moves from 0 to 2.5 V: a "thump" in an audio system.
- The load is a resistor to ground after the output capacitor; a load returned to the bias would not need it.
- Rail-to-rail outputs come close to the rails only at light load; at 10 kΩ, 50 mV is typical, at 600 Ω much more.

## Exercises

1. What input capacitor gives an input corner of 1 Hz?
2. With a rail-to-rail output and a gain of 20, what is the largest input signal?
3. What is the ripple at the output with a 100 µF bias capacitor?

### Solutions

1. $1/(2\pi\cdot50\,\mathrm{k}\Omega\cdot1\,\mathrm{Hz}) = 3.18$ µF.
2. $2.45/20 = 0.1225$ V peak.
3. $10\cdot0.5/\sqrt{1 + (2\pi\cdot100\cdot5)^2} = 0.00159$ of the supply, −56 dB.
