# 3.3 Impedance

**Question.** A 50 Hz supply of 230 V feeds a lamp through a capacitor. What current flows, and why is no heat made in the capacitor?

**You need:** [chapter 3.2](../02-eulers-formula-and-phasors/lesson.m.md) (phasors) and [chapter 2.1](../../02-circuits-with-memory/01-the-capacitor/lesson.m.md). **You get:** one law for resistors, capacitors and inductors.

## The circuit

The lamp is taken as a 100 Ω resistor. 230 V is the effective value (chapter 3.5): the amplitude is $230\sqrt2$.

| Symbol | Meaning | Unit |
|---|---|---|
| $Z$ | impedance: ratio of phasors $\tilde V/\tilde I$ | Ω |
| $\mathrm{Re}\,Z = R$ | resistance | Ω |
| $\mathrm{Im}\,Z = X$ | reactance | Ω |
| $Y = 1/Z$ | admittance | S |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left V',
    'capacitor 0,3 3,3 C',
    'current 3,3 4.5,3 i',
    'lamp 4.5,3 4.5,0 @left R',
    'wire 4.5,0 0,0',
], 'A lamp fed through a capacitor')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### One law

With phasors, $d/dt$ is $j\omega$. So:

$$\text{resistor: } \tilde V = R\,\tilde I \qquad \text{capacitor: } \tilde I = j\omega C\,\tilde V \qquad \text{inductor: } \tilde V = j\omega L\,\tilde I$$

All three are $\tilde V = Z\tilde I$, **Ohm's law**, with

$$Z_R = R, \qquad Z_C = \frac{1}{j\omega C} = -\frac{j}{\omega C}, \qquad Z_L = j\omega L \tag{1}$$

Because the laws are linear and the same, everything of part 1 holds again: series and parallel, dividers, Thévenin, nodal analysis, with complex numbers.

### Lead and lag

The angle of $Z$ is the angle by which the voltage leads the current. For a capacitor it is $-90°$: the **current leads**. For an inductor $+90°$: the current lags.

### Why there is no heat

The instantaneous power is $p = v\,i$. For a capacitor $i$ is a quarter of a period ahead of $v$: the product is a sine of twice the frequency, positive half the time and negative half the time. The capacitor takes energy and gives it back. Its average is zero.

### The circuit

In series:

$$\tilde I = \frac{\tilde V}{R + 1/(j\omega C)}, \qquad \lvert \tilde I\rvert = \frac{V}{\sqrt{R^2 + 1/(\omega C)^2}} \tag{2}$$

## Compute

A capacitor of 10 µF.

```python
import numpy as np
import matplotlib.pyplot as plt

Vpk, f = 230 * np.sqrt(2), 50
w = 2 * np.pi * f
C, R = 10e-6, 100
Zc = 1 / (1j * w * C)               # (1), ohm
Z = R + Zc
I = Vpk / Z                         # (2), amplitude and phase
print(f'Zc = {Zc.real:.4f} {Zc.imag:+.4f}j ohm')
print(f'|I| = {abs(I):.3f} A, leading the voltage by {np.angle(I)*180/np.pi:.1f} degrees')
print(f'rms {abs(I)/np.sqrt(2):.3f} A, lamp power {R*abs(I)**2/2:.1f} W')
```

```text
Zc = 0.0000 -318.3099j ohm
|I| = 0.975 A, leading the voltage by 72.6 degrees
rms 0.689 A, lamp power 47.5 W
```

```python
t = np.linspace(0, 40e-3, 801)
v = Vpk * np.cos(w * t)
i = abs(I) * np.cos(w * t + np.angle(I))
vc = (I * Zc * np.exp(1j * w * t)).real
pc = vc * i

BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1)
plt.plot(1000 * t, v / 100, color=BLUE, linewidth=2, label='supply voltage, in hundreds of V')
plt.plot(1000 * t, i, color=ORANGE, linewidth=2, label='current, A')
plt.legend(); plt.ylim(-4, 6); plt.title('The current comes first')
plt.subplot(2, 1, 2)
plt.plot(1000 * t, pc, 'k', linewidth=2)
plt.ylabel('power in the capacitor (W)'); plt.xlabel('time (ms)')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

## Check

**First:** the average power of the capacitor over whole periods must be zero, and the lamp's must be $R\lvert I\rvert^2/2$. **Second:** simulate the circuit in time and compare the steady part with the phasor. The start-up transient lasts $RC = 1$ ms, so after two periods it is gone.

```python
from circuits import circuit_tran

T = 1 / f
tk = np.linspace(0, T, 1001)
ik = abs(I) * np.cos(w * tk + np.angle(I))
vck = (I * Zc * np.exp(1j * w * tk)).real
assert abs(np.trapz(vck * ik, tk) / T) < 1e-9 * abs(I) * Vpk, 'capacitor power'
assert abs(np.trapz(R * ik**2, tk) / T - R * abs(I)**2 / 2) < 1e-9 * R * abs(I)**2, 'lamp power'

sim = circuit_tran([f'V1 a 0 sin(0,{Vpk:.10g},50)', 'C1 a b 10u', 'R1 b 0 100'], 1e-5, 0.1)
last = sim.t > 0.08
ir = sim.current['R1'][last]
expect = abs(I) * np.sin(w * sim.t[last] + np.angle(I))
assert np.max(np.abs(ir - expect)) < 1e-3, 'simulation'
print('all checks passed')
```

```text
all checks passed
```

The `sin` source starts at zero and follows a sine; the phasor calculation used a cosine, so the same phase shift applies to the current.

### Answer

About 0.69 A effective, leading by 73 degrees. The capacitor makes no heat because it returns every joule it takes. This is why capacitive droppers power some small LEDs. They are not isolated from the mains: **dangerous to touch**.

## Limits

- **Real capacitors have resistance** and make a little heat (chapter 3.8).
- **At switch-on** an empty capacitor can draw a large current (chapter 2.3); droppers need a resistor in series.
- **A lamp is not a fixed resistance** (chapter 1.2).
- **Mains work needs rated parts** and training.

## Exercises

1. What is the impedance of 100 mH at 50 Hz?
2. At which frequency do 1 µF and 1 kΩ have equal magnitude?
3. Find the impedance of 100 Ω in parallel with 10 µF at 1 kHz.

### Solutions

```python
print(f'1.  {abs(1j*2*np.pi*50*0.1):.1f} ohm, inductive')
print(f'2.  {1/(2*np.pi*1e3*1e-6):.1f} Hz')

def par(a, b):
    return a * b / (a + b)

q = par(100, 1 / (1j * 2 * np.pi * 1000 * 10e-6))
print(f'3.  {abs(q):.2f} ohm at {np.angle(q)*180/np.pi:.1f} degrees')
```

```text
1.  31.4 ohm, inductive
2.  159.2 Hz
3.  15.72 ohm at -81.0 degrees
```

## Summary

- $\tilde V = Z\tilde I$ for R, C, L.
- $Z_C = 1/(j\omega C)$, $Z_L = j\omega L$.
- Ideal C and L take no average power.

**Next:** [chapter 3.4](../04-ac-analysis/lesson.m.md) gives the whole method to a computer.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The lamp and capacitor values are made up for this lesson.
