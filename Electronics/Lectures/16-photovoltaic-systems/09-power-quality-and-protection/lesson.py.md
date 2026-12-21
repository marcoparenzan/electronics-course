# 16.9 Power quality and protection

**Question.** What must an inverter do when the grid disappears?

**You need:** [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) and [chapter 16.8](../08-the-grid-connected-inverter/lesson.m.md). **You get:** harmonics, reactive power and the detection of an island.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $S$ | inverter rating | 5 kVA |
| $P_L$ | local load, parallel RLC | 3 kW |
| $Q_f, f_0$ | its quality factor and resonance | 1, 50 Hz |
| limits | invented for the lesson | 0.85 to 1.1 of 230 V, 47.5 to 51.5 Hz |

```python
from circuits import schematic

schematic([
    'isource 0,0 0,2 inverter',
    'wire 0,2 2,2',
    'resistor 2,2 2,0 R',
    'wire 2,2 3.5,2',
    'inductor 3.5,2 3.5,0 L',
    'wire 3.5,2 5,2',
    'capacitor 5,2 5,0 C',
    'switch 5,2 7,2 grid',
    'vsource 7,2 7,0 e',
    'wire 0,0 7,0',
], 'Inverter, local load and the grid breaker')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

With harmonics $I_h$ and a sinusoidal voltage,

$$THD = \frac{\sqrt{\sum_{h>1}I_h^2}}{I_1}, \qquad PF = \frac{P}{S} = \frac{\cos\varphi_1}{\sqrt{1+THD^2}} \tag{1}$$

The rating limits $\sqrt{P^2+Q^2} \le S$.

If the breaker opens, the inverter goes on feeding the load: an **island**. It injects current in phase with the voltage, so voltage and frequency settle at

$$V = V_0\frac{P_{inv}}{P_L}, \qquad f = f_0 \tag{2}$$

If both stay within limits, nothing notices. **Frequency drift** adds a phase $\theta = k(f-50)$ to the current. The load needs $\varphi_Z(f) = -\theta$, with $\tan\varphi_Z = Q_f(f_0/f - f/f_0)$; when $k > 2Q_f/f_0$ the point 50 Hz becomes unstable.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
h = np.array([1, 3, 5, 7])
inverter = np.array([1, 0.02, 0.02, 0.01])
rectifier = np.array([1, 0.80, 0.50, 0.25])          # invented, a capacitor-input supply

def thd(a):
    return np.sqrt(np.sum(a[1:]**2))/a[0]

THD = np.array([thd(inverter), thd(rectifier)])
PF = 1/np.sqrt(1 + THD**2)
print(f'THD = [{THD[0]:.4f} {THD[1]:.4f}]')
print(f'PF = [{PF[0]:.4f} {PF[1]:.4f}]')
```

```text
THD = [0.0300 0.9760]
PF = [0.9996 0.7157]
```

```python
t = np.linspace(0, 0.04, 800)

def wave(a):
    return sum(ak*np.sin(hk*(2*np.pi*50*t)) for ak, hk in zip(a, h))

plt.figure()
plt.plot(1e3*t, wave(inverter), color=BLUE, linewidth=2, label='inverter')
plt.plot(1e3*t, wave(rectifier), color=ORANGE, linewidth=2, label='rectifier load')
plt.xlabel('time (ms)'); plt.ylabel('current (per unit)'); plt.legend(); plt.title('Same fundamental, different distortion')
plt.show()
p = np.linspace(0, 5, 200)
plt.figure()
plt.plot(p, np.sqrt(25 - p**2), color=BLUE, linewidth=2)
plt.xlabel('P (kW)'); plt.ylabel('largest Q (kvar)'); plt.title('Capability of a 5 kVA inverter')
plt.show()
Qat4 = np.sqrt(25 - 4**2)
print(f'Qat4 = {Qat4:g}')
```

![Figure 2](lesson.py_images/cell-007-1.png)

![Figure 3](lesson.py_images/cell-007-2.png)

```text
Qat4 = 3
```

### The non-detection zone

```python
ratios, freqs = np.linspace(0.6, 1.4, 81), np.linspace(45, 55, 101)
ratio, f0 = np.meshgrid(ratios, freqs)
hidden = (ratio >= 0.85 - 1e-9) & (ratio <= 1.1 + 1e-9) & (f0 >= 47.5 - 1e-9) & (f0 <= 51.5 + 1e-9)
plt.figure()
plt.imshow(np.where(hidden, 1.0, 0.0), extent=(0.6, 1.4, 45, 55), origin='lower', aspect='auto', interpolation='nearest')
plt.xlabel('P inverter / P load'); plt.ylabel('load resonance (Hz)'); plt.title('Bright: the island is not detected by limits alone')
plt.show()
```

![Figure 4](lesson.py_images/cell-009-1.png)

### Frequency drift

```python
Qf, f0, cycles = 1, 50, 25
hist = np.full((2, cycles), np.nan)
for s in range(2):
    k = s*0.08                                   # rad per Hz
    f = 50.01
    for n in range(cycles):
        hist[s, n] = f
        tn = np.tan(k*(f - 50))/Qf
        f = f0*(tn + np.sqrt(tn**2 + 4))/2
        if f > 51.5:                             # the protection opens
            if n < cycles - 1:
                hist[s, n+1] = f
            break
plt.figure()
cycle = np.arange(1, cycles + 1)
plt.plot(cycle, hist[0], color=GRAY, linewidth=2, label='no drift')
plt.plot(cycle, hist[1], color=ORANGE, linewidth=2, label='with drift')
plt.plot(cycle, 51.5*np.ones(cycles), '--', color=BLUE, label='trip level')
plt.xlabel('cycle'); plt.ylabel('Hz'); plt.ylim(49.5, 53); plt.legend(); plt.title('A small error grows until the protection trips')
plt.show()
tripped = np.flatnonzero(hist[1] > 51.5)
tripCycle = tripped[0] + 1
print(f'tripCycle = {tripCycle}')
```

![Figure 5](lesson.py_images/cell-011-1.png)

```text
tripCycle = 9
```

## Check

A matched load hides the island from the limits, and the drift method pushes the frequency out.

```python
assert abs(THD[0] - 0.03) < 1e-9 and PF[0] > 0.999 and PF[1] < 0.75, '(1)'
assert abs(Qat4 - 3) < 1e-9, 'capability'
assert np.max(np.abs(hist[0] - 50)) < 0.02, 'island hidden'
assert len(tripped) > 0 and tripCycle < 20, 'detected'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Stop, within a short time. Limits on voltage and frequency catch mismatched islands; matched ones need an active method.

## Limits

- Real limits and times are set by the grid code of the country; those here are invented.
- Grid codes also ask the opposite: to **stay connected** through short dips.

## Exercises

1. $PF$ of a current with 10% THD in phase?
2. Island voltage when the inverter gives 80% of the load power?
3. Why is the drift harmless with the grid connected?

### Solutions

```python
print(f'1.  {1/np.sqrt(1.01):.4f}')
print(f'2.  {230*0.8:.0f} V')
print('3.  the grid holds the frequency at 50 Hz')
```

```text
1.  0.9950
2.  184 V
3.  the grid holds the frequency at 50 Hz
```

## Summary

- Clean current, limited rating, and no islands.

**Next:** [chapter 16.10](../10-a-year-of-energy/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
