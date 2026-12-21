# 3.5 Power in AC

**Question.** A small motor draws 4 A from 230 V but converts only 600 W. Where does the rest of the current go, and what capacitor removes it?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) (impedance) and [chapter 3.2](../02-eulers-formula-and-phasors/lesson.m.md). **You get:** effective values, real and reactive power, power factor correction.

## The circuit

The motor is modelled as a resistance and an inductance in series.

| Symbol | Meaning | Unit |
|---|---|---|
| $V_{rms}, I_{rms}$ | effective values | V, A |
| $P$ | real power, the work done | W |
| $Q$ | reactive power, the energy that goes back and forth | var |
| $S = V_{rms} I_{rms}$ | apparent power | VA |
| $\cos\varphi = P/S$ | power factor | |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left V',
    'current 0,3 3,3 I',
    'resistor 3,3 3,1.5 @left R',
    'inductor 3,1.5 3,0 @left L',
    'capacitor 5,3 5,0 C',
    'wire 3,3 5,3',
    'wire 5,0 0,0',
], 'A motor and its correction capacitor')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### Effective value

The average power in a resistor with $v = V\cos\omega t$ is $\frac{V^2}{R}\,\overline{\cos^2} = \frac{V^2}{2R}$. Define $V_{rms}$ as the DC voltage that gives the same heat:

$$V_{rms} = \sqrt{\overline{v^2}} = \frac{V}{\sqrt 2} \tag{1}$$

230 V of the mains is this value; the peak is 325 V.

### Real and reactive power

With voltage $\cos\omega t$ and current $\cos(\omega t - \varphi)$, the product is

$$p(t) = V_{rms}I_{rms}\,\big[\cos\varphi\,(1 + \cos 2\omega t) + \sin\varphi\,\sin 2\omega t\big] \tag{2}$$

The first term has average $P = S\cos\varphi$: energy that goes one way. The second averages to zero: energy that goes back and forth, amplitude $Q = S\sin\varphi$. So

$$S^2 = P^2 + Q^2 \tag{3}$$

With phasors of effective values, the **complex power** is $\tilde S = \tilde V \tilde I^* = P + jQ$.

### Correction

A capacitor in parallel takes a current that leads by 90 degrees, opposite to the motor's lagging part. Its reactive power is $Q_C = V_{rms}^2\,\omega C$. To cancel a part $Q_0 - Q_1$ of it:

$$C = \frac{Q_0 - Q_1}{\omega V_{rms}^2} \tag{4}$$

## Compute

$S = 230 \times 4 = 920$ VA, $P = 600$ W.

```python
import numpy as np
import matplotlib.pyplot as plt

V, I, P, f = 230, 4, 600, 50
w = 2 * np.pi * f
S = V * I
Q = np.sqrt(S**2 - P**2)                        # (3)
pf = P / S
C = Q / (w * V**2)                              # (4), farad
print(f'S = {S:g} VA, Q = {Q:.5g} var, pf = {pf:.5g}, C = {C:.5g} F')
```

```text
S = 920 VA, Q = 697.42 var, pf = 0.65217, C = 4.1965e-05 F
```

```python
Z = V / I * np.exp(1j * np.arccos(pf))          # the motor's impedance
R, L = Z.real, Z.imag / w
Im = V / Z                                      # effective-value phasors
Ic = V * 1j * w * C
It = Im + Ic
print(f'motor {abs(Im):.2f} A, capacitor {abs(Ic):.2f} A, line {abs(It):.2f} A, '
      f'power factor {(V*It.conjugate()).real/(V*abs(It)):.3f}')
```

```text
motor 4.00 A, capacitor 3.03 A, line 2.61 A, power factor 1.000
```

```python
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
for z, color, label in [(Im, BLUE, 'motor current'), (Ic, ORANGE, 'capacitor current'), (It, (0, 0, 0), 'line current')]:
    plt.plot([0, z.real], [0, z.imag], 'o-', color=color, linewidth=2, label=label)
plt.plot([Im.real, It.real], [Im.imag, It.imag], 'k:')
plt.legend(loc='upper right')
plt.axis('equal'); plt.xlim(-1, 6); plt.ylim(-4, 4)
plt.xlabel('in phase with the voltage (A)'); plt.ylabel('at 90 degrees (A)')
plt.title('Phasors of current')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

## Check

**First:** (1) by integrating a sine over a period. **Second:** the power (2) averaged numerically must be $P$. **Third:** the circuit at 50 Hz through the library.

```python
from circuits import circuit_ac

t = np.linspace(0, 1 / f, 20001)
v = np.sqrt(2) * V * np.cos(w * t)
assert abs(np.sqrt(np.trapz(v**2, t) * f) - V) < 1e-6, 'rms'
i = np.sqrt(2) * abs(Im) * np.cos(w * t + np.angle(Im))
assert abs(np.trapz(v * i, t) * f - P) < 1e-6, 'real power'

r = circuit_ac([f'V1 a 0 {np.sqrt(2)*V:.12g}', f'R1 a b {R:.12g}', f'L1 b 0 {L:.12g}', f'C1 a 0 {C:.12g}'], f)
line = -r.current['V1'][0] / np.sqrt(2)
assert abs(line - It) < 1e-9, 'library'
assert abs(abs(It) - P / V) < 1e-9, 'the line carries only the real part'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The other part is reactive current, 697 var, moving back and forth between motor and supply. A capacitor of 42 µF takes it over, and the line current falls from 4 A to 2.6 A: less heat in the wires, same work.

## Limits

- **Full correction is risky**: with a capacitor in parallel and no load, voltages can rise, and utilities ask for a factor near 0.95, not 1.
- **A motor's $R$ and $L$ change with load**: the fixed capacitor is right at one load.
- **Distorted currents** of electronic supplies are not fixed by a capacitor (chapter 16.9).
- **Motor capacitors must be rated for AC mains.**

## Exercises

1. A heater of 2000 W at 230 V has which effective current and power factor?
2. $P = 3$ kW and $\cos\varphi = 0.6$. Find $S$ and $Q$.
3. Which capacitor brings that load from 0.6 to 0.95?

### Solutions

```python
print(f'1.  {2000/230:.2f} A, 1')
S2 = 3000 / 0.6
Q2 = np.sqrt(S2**2 - 3000**2)
print(f'2.  S = {S2:.0f} VA, Q = {Q2:.0f} var')
Qn = 3000 * np.tan(np.arccos(0.95))
print(f'3.  {1e6*(Q2 - Qn)/(2*np.pi*50*230**2):.0f} uF')
```

```text
1.  8.70 A, 1
2.  S = 5000 VA, Q = 4000 var
3.  181 uF
```

## Summary

- $V_{rms} = V/\sqrt2$ for a sine.
- $P = V_{rms} I_{rms}\cos\varphi$, $Q = V_{rms} I_{rms}\sin\varphi$, $\tilde S = \tilde V\tilde I^*$.
- A parallel capacitor removes lagging reactive current.

**Next:** [chapter 3.6](../06-resonance-and-q/lesson.m.md) lets the coil and capacitor cancel each other exactly.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The motor values are made up for this lesson.
