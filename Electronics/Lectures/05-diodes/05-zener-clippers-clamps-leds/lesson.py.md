# 5.5 Zener, clippers, clamps, LEDs

**Question.** How do we hold a voltage still, cut it off, shift it, or make light with a diode?

**You need:** [chapter 5.4](../04-rectifiers/lesson.m.md). **You get:** four small circuits and the estimate behind each.

## The circuits

| Symbol | Meaning | Value |
|---|---|---|
| $V_Z$ | breakdown (Zener) voltage | 5.1 V |
| $R_S$ | series resistor of the regulator | 220 Ω |
| $R_L$ | load | 1 kΩ |
| $V_F$ | forward voltage of the LED | about 1.9 V |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left V',
    'resistor 0,3 3,3 R_S',
    'zener 3,0 3,3 D_Z',
    'resistor 5,3 5,0 R_L',
    'wire 3,3 5,3',
    'wire 0,0 5,0',
], 'Zener regulator')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

```python
schematic([
    'vsource 0,3 0,0 @left V',
    'resistor 0,3 3,3 R',
    'led 3,3 3,0 D',
    'wire 3,0 0,0',
], 'An LED and its resistor')
```

![Figure 2](lesson.py_images/cell-003-1.svg)

## Equations

### Zener

In breakdown the voltage stays near $V_Z$ whatever the current. The resistor sets the total current and the load takes its share:

$$I_Z = \frac{V - V_Z}{R_S} - \frac{V_Z}{R_L} \tag{1}$$

Regulation is lost when $I_Z$ would be negative, that is below

$$V_{min} = V_Z\left(1 + \frac{R_S}{R_L}\right) \tag{2}$$

### LED

$$R = \frac{V - V_F}{I} \tag{3}$$

### Clipper

Two diodes back to back across the output conduct beyond about $\pm 0.6$ V: the output cannot exceed it.

### Clamp

A capacitor in series and a diode to ground: the capacitor charges once to the negative peak, and from then on the whole signal rides above $-V_D$:

$$v_{out} \approx v_{in} + \hat V - V_D \tag{4}$$

## Compute

### The regulator, over a range of supplies

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

VZ, RS, RL = 5.1, 220, 1e3
V = np.linspace(3, 12, 91)
out = np.zeros(len(V))
iz = np.zeros(len(V))
for k in range(len(V)):
    r = circuit_dc([f'V1 a 0 {V[k]:g}', 'R1 a z 220', 'D1 0 z bv=5.1 ibv=5m', 'R2 z 0 1k'])
    out[k] = r.v['z']
    iz[k] = -r.current['D1']
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
plt.plot(V, out, color=BLUE, linewidth=2, label='output')
plt.plot(V, V * RL / (RS + RL), ':', color=ORANGE, linewidth=1.5, label='divider alone')
plt.xlabel('supply (V)'); plt.ylabel('output (V)'); plt.title('Zener regulator'); plt.legend(loc='lower right')
plt.show()
at8 = out[int(np.flatnonzero(V >= 8)[0])]
print(f'from 8 V to 12 V the output moves by {1000*(out[-1] - at8):.0f} mV')
```

![Figure 3](lesson.py_images/cell-006-1.png)

```text
from 8 V to 12 V the output moves by 30 mV
```

### LED, clipper, clamp

```python
from circuits import circuit_tran

Vt = 8.617333262e-5 * 300
r = circuit_dc(['V1 a 0 5', 'R1 a d 330', 'D1 d 0 is=1e-18 n=2'])
vf, il = r.v['d'], r.current['D1']
print(f'LED: {vf:.2f} V, {1000*il:.1f} mA with 330 ohm')

clip = circuit_tran(['V1 a 0 sin(0,5,1k)', 'R1 a o 1k', 'D1 o 0', 'D2 0 o'], 2e-6, 2e-3)
clamp = circuit_tran(['V1 a 0 sin(0,5,1k)', 'C1 a o 1u', 'D1 0 o', 'R1 o 0 100k'], 2e-6, 5e-3)
vc, vk = clip.v['o'], clamp.v['o']
```

```text
LED: 1.90 V, 9.4 mA with 330 ohm
```

```python
plt.figure(figsize=(6.2, 6.2))
plt.subplot(2, 1, 1)
plt.plot(1000 * clip.t, 5 * np.sin(2 * np.pi * 1000 * clip.t), color=ORANGE)
plt.plot(1000 * clip.t, vc, color=BLUE, linewidth=2); plt.ylabel('clipper (V)'); plt.title('Clipper above, clamp below')
plt.subplot(2, 1, 2)
plt.plot(1000 * clamp.t, 5 * np.sin(2 * np.pi * 1000 * clamp.t), color=ORANGE)
plt.plot(1000 * clamp.t, vk, color=BLUE, linewidth=2); plt.ylabel('clamp (V)'); plt.xlabel('time (ms)')
plt.show()
```

![Figure 4](lesson.py_images/cell-009-1.png)

## Check

Each simulated result against its estimate.

```python
k = int(np.flatnonzero(V >= 9)[0])
assert abs(iz[k] - ((V[k] - out[k]) / RS - out[k] / RL)) < 1e-9, '(1)'
assert abs(out[-1] - VZ) < 0.1, 'zener voltage'
assert abs(out[0] - V[0] * RL / (RS + RL)) < 1e-3, 'below (2) it is a divider'
assert abs(il - (5 - vf) / 330) < 1e-9, '(3)'
assert abs(il - 1e-18 * (np.exp(vf / (2 * Vt)) - 1)) < 1e-7, 'LED law'
assert np.max(np.abs(vc)) < 0.8, 'clip'
late = clamp.t > 3e-3
low, high = np.min(vk[late]), np.max(vk[late])
assert -0.8 < low < -0.3 and abs(high - low - 10) < 0.2, 'clamp'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A Zener in breakdown holds 5.1 V; diodes back to back limit a signal to about ±0.65 V; a capacitor and one diode move a signal upwards; an LED needs only a resistor chosen from (3).

## Limits

- **A Zener regulator wastes current** also with no load; see chapter 5.7.
- **The Zener voltage depends on temperature and current.**
- **LEDs of different colours** have different $V_F$; never connect one straight to a supply.

## Exercises

1. Lowest supply for regulation with our values?
2. Resistor for 5 mA in the LED from 12 V?
3. Power in the Zener at 12 V with no load?

### Solutions

```python
print(f'1.  {VZ*(1 + RS/RL):.2f} V')
print(f'2.  about {(12 - vf)/5e-3:.0f} ohm')
print(f'3.  {1000*VZ*(12 - VZ)/RS:.0f} mW')
```

```text
1.  6.22 V
2.  about 2020 ohm
3.  160 mW
```

## Summary

- Breakdown gives a reference voltage.
- Forward conduction limits and clamps.
- An LED is set by its series resistor.

**Next:** [chapter 5.6](../06-small-signals/lesson.m.md) treats a diode as a resistor, for small changes.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on diode circuits.
