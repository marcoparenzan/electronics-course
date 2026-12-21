# 5.4 Rectifiers

**Question.** 12 V of alternating voltage must feed a 100 Ω load with direct current. How big must the capacitor be?

**You need:** [chapter 5.3](../03-newtons-method/lesson.m.md) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md). **You get:** half wave, bridge, ripple and the diode current peaks.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $v_s$ | 50 Hz sine, amplitude $\hat V$ | 17 V (12 V rms) |
| $C$ | reservoir capacitor | 2200 µF |
| $R_L$ | load | 100 Ω |
| $\Delta V$ | ripple, peak to peak | |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left v_s',
    'diode 0,3 3,3 D',
    'capacitor 3,3 3,0 @left C',
    'resistor 5,3 5,0 R_L',
    'wire 3,3 5,3',
    'wire 0,0 5,0',
], 'Half-wave rectifier')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

```python
schematic([
    'acsource 0,3.8 0,2.6 @left v_s',
    'wire 0,3.8 3,3.8',
    'wire 0,2.6 5,2.6',
    'diode 3,3.8 3,6 @left D_1',
    'diode 5,2.6 5,6 D_2',
    'diode 3,0 3,3.8 @left D_3',
    'diode 5,0 5,2.6 D_4',
    'wire 3,6 9,6',
    'wire 3,0 9,0',
    'capacitor 7,6 7,0 @left C',
    'resistor 9,6 9,0 R_L',
], 'Bridge rectifier: two diodes conduct at a time')
```

![Figure 2](lesson.py_images/cell-003-1.svg)

## Equations

### Half wave

The diode conducts only when the source is above the capacitor. The output peak is $\hat V - V_D$ (one diode drop). Between peaks the capacitor alone feeds the load:

$$v(t) = V_p\,e^{-(t - t_p)/(R_L C)} \tag{1}$$

With a small ripple, one peak per period $T = 1/f$:

$$\Delta V \approx \frac{I_L}{f C}, \qquad I_L \approx \frac{V_p}{R_L} \tag{2}$$

### Bridge

Both half waves are used: **two** diode drops, but two peaks per period,

$$\Delta V \approx \frac{I_L}{2 f C} \tag{3}$$

### Where the recharge starts

The capacitor meets the source again when

$$V_p\,e^{-(t-t_p)/(R_LC)} = \lvert v_s(t)\rvert - V_D \tag{4}$$

which we solve numerically. All the charge lost in a half period comes back in the short time between that instant and the next peak: the diode current is a narrow, tall pulse.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_tran

Vhat, f, C, RL = 17, 50, 2200e-6, 100
half = circuit_tran(['V1 a 0 sin(0,17,50)', 'D1 a p', 'C1 p 0 2200u', 'R1 p 0 100'], 2e-5, 0.1)
bridge = circuit_tran(['V1 a b sin(0,17,50)', 'D1 a p', 'D2 b p', 'D3 0 a', 'D4 0 b', 'C1 p 0 2200u', 'R1 p 0 100'], 2e-5, 0.1)
vh = half.v['p']
vb = bridge.v['p']
late = half.t > 0.06
rippleH = np.max(vh[late]) - np.min(vh[late])
rippleB = np.max(vb[late]) - np.min(vb[late])
print(f'half wave: peak {np.max(vh[late]):.2f} V, ripple {rippleH:.2f} V')
print(f'bridge:    peak {np.max(vb[late]):.2f} V, ripple {rippleB:.2f} V')
```

```text
half wave: peak 16.20 V, ripple 1.31 V
bridge:    peak 15.38 V, ripple 0.60 V
```

```python
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
plt.plot(1000 * half.t, Vhat * np.abs(np.sin(2 * np.pi * f * half.t)), color=(0.7, 0.7, 0.7), label='|source|')
plt.plot(1000 * half.t, vh, color=ORANGE, linewidth=2, label='half wave')
plt.plot(1000 * bridge.t, vb, color=BLUE, linewidth=2, label='bridge')
plt.legend(loc='lower center'); plt.xlabel('time (ms)'); plt.ylabel('V'); plt.title('Output voltage')
plt.show()
```

![Figure 3](lesson.py_images/cell-007-1.png)

```python
i = bridge.current['D1']
il = bridge.voltage['R1'] / RL
plt.figure()
plt.plot(1000 * bridge.t[late], i[late], color=BLUE, linewidth=2, label='one diode')
plt.plot(1000 * bridge.t[late], il[late], color=ORANGE, linewidth=2, label='load')
plt.legend(); plt.xlabel('time (ms)'); plt.ylabel('current (A)'); plt.title('The diode works in short pulses')
plt.show()
print(f'peak diode current {np.max(i[late]):.2f} A, load current {np.mean(il[late]):.3f} A')
```

![Figure 4](lesson.py_images/cell-008-1.png)

```text
peak diode current 2.58 A, load current 0.151 A
```

## Check

**A second model**, by hand: constant drop, (1) and (4). **And** conservation of charge: over one period the capacitor gets back what it gives, so the two conducting paths together deliver the average load current.

```python
from scipy.optimize import brentq

tau = RL * C

def model(Vp, Vd, Vhat, f, tau, halves):
    tp = 1 / (4 * f)

    def g(t):
        return Vp * np.exp(-(t - tp) / tau) - (Vhat * abs(np.sin(2 * np.pi * f * t)) - Vd)

    following = tp + 1 / (halves * f)
    t1 = brentq(g, following - 1 / (4 * f), following)
    return Vp - Vp * np.exp(-(t1 - tp) / tau)

mh = model(np.max(vh[late]), Vhat - np.max(vh[late]), Vhat, f, tau, 1)
mb = model(np.max(vb[late]), Vhat - np.max(vb[late]), Vhat, f, tau, 2)
print(f'hand model: {mh:.2f} V and {mb:.2f} V')
assert abs(mh / rippleH - 1) < 0.15, 'half wave model'
assert abs(mb / rippleB - 1) < 0.15, 'bridge model'

period = (bridge.t > 0.08) & (bridge.t <= 0.1)
i2 = bridge.current['D2']
assert abs(np.mean(i[period] + i2[period]) / np.mean(il[period]) - 1) < 0.01, 'charge'
print('all checks passed')
```

```text
hand model: 1.32 V and 0.63 V
all checks passed
```

### Answer

With 2200 µF and a bridge the ripple is well under a volt on about 15 V; a half-wave circuit needs about twice the capacitance for the same ripple.

## Limits

- **A real transformer has resistance** that lowers the peaks and lengthens the pulses.
- **The first charge** draws a much larger current than the steady pulses.
- **Capacitors have series resistance** that heats with the ripple current.

## Exercises

1. Estimate (3) for our bridge.
2. Capacitance for 0.2 V ripple?
3. Reverse voltage that a diode of the half-wave circuit must stand?

### Solutions

```python
I = np.max(vb[late]) / RL
print(f'1.  {I/(2*f*C):.2f} V (an upper estimate)')
print(f'2.  about {1e6*I/(2*f*0.2):.0f} uF')
print(f'3.  {np.max(vh[late] - Vhat*np.sin(2*np.pi*f*half.t[late])):.1f} V, about twice the amplitude')
```

```text
1.  0.70 V (an upper estimate)
2.  about 7690 uF
3.  32.5 V, about twice the amplitude
```

## Summary

- Capacitor holds the peak, discharges exponentially between peaks.
- $\Delta V \approx I/(fC)$, or $I/(2fC)$ for a bridge.
- Diode currents are pulses many times the load current.

**Next:** [chapter 5.5](../05-zener-clippers-clamps-leds/lesson.m.md) uses diodes to shape and protect.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on power supplies.
