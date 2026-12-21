# 6.2 Characteristic curves

**Question.** Where must a transistor sit to amplify, and where to act as a switch?

**You need:** [chapter 6.1](../01-the-bipolar-transistor/lesson.m.md). **You get:** the output curves, the three regions and the Early effect.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $v_{CE}$ | collector-emitter voltage | 0 to 10 V |
| $i_B$ | base current, the parameter of the family | 10 to 50 µA |
| $V_A$ | Early voltage | 80 V |

```python
from circuits import schematic

schematic([
    'isource 0,0 0,2 @left i_B',
    'wire 0,2 2,2',
    'npn 3,2',
    'wire 3,3 5,3',
    'vsource 5,3 5,0 v_{CE}',
    'wire 3,1 3,0',
    'wire 0,0 5,0',
], 'Tracing the output curves')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

| Region | Junctions | Behaviour |
|---|---|---|
| cutoff | both reversed | $i_C \approx 0$ |
| active | BE forward, BC reversed | $i_C \approx \beta i_B$ |
| saturation | both forward | $v_{CE}$ small, $i_C < \beta i_B$ |

### Early effect

A higher collector voltage widens the collector depletion region and thins the base, so the current rises a little:

$$i_C \approx \beta i_B\left(1 + \frac{v_{CE}}{V_A}\right), \qquad r_o = \frac{V_A + v_{CE}}{i_C} \tag{1}$$

All the straight parts, extended to the left, meet at $-V_A$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
ibs = np.arange(10, 51, 10) * 1e-6
vce = np.concatenate([np.linspace(0, 0.6, 31), 0.8 + 0.4 * np.arange(24)])
I = np.zeros((len(ibs), len(vce)))
for k in range(len(ibs)):
    for j in range(len(vce)):
        r = circuit_dc([f'I1 0 b {ibs[k]:.12g}', f'V1 c 0 {vce[j]:.12g}', 'Q1 c b 0 npn bf=150 br=2 va=80'])
        I[k, j] = r.current['Q1']
plt.figure()
for k in range(len(ibs)):
    plt.plot(vce, 1e3 * I[k], color=BLUE, linewidth=1.5)
plt.xlabel('collector-emitter voltage (V)'); plt.ylabel('collector current (mA)'); plt.title('Output curves, 10 to 50 uA of base current')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

```python
j1 = int(np.flatnonzero(vce >= 2)[0])
j2 = len(vce) - 1
slope = (I[2, j2] - I[2, j1]) / (vce[j2] - vce[j1])
VA = I[2, j2] / slope - vce[j2]
print(f'at 30 uA: ro = {1e-3/slope:.1f} kohm, Early voltage from the slope: {VA:.1f} V')
```

```text
at 30 uA: ro = 17.8 kohm, Early voltage from the slope: 79.3 V
```

## Check

The extrapolated lines must meet near the Early voltage of the model, and in saturation the current is below $\beta i_B$.

```python
assert abs(VA - 80) < 3, 'early voltage'
low = int(np.flatnonzero(vce >= 0.1)[0])
assert I[2, low] < 0.9 * 150 * 30e-6, 'saturation'
assert abs(I[2, j1] / (150 * 30e-6) - 1) < 0.1, 'active'
print('all checks passed')
```

```text
all checks passed
```

### Answer

To amplify, in the active region, with room on both sides. To switch, at the two ends: cutoff (open) and saturation (nearly a short, about 0.1 to 0.2 V).

## Limits

- **Power**: $v_{CE} i_C$ heats the device; a safe operating area limits where you may sit.
- **Curves move with temperature.**

## Exercises

1. Power at 5 V and 30 µA of base current?
2. Forced beta in saturation at $v_{CE} = 0.1$ V, 50 µA?
3. $r_o$ for $V_A = 100$ V, 1 mA, 5 V?

### Solutions

```python
j = int(np.flatnonzero(vce >= 5)[0])
print(f'1.  {1e3*vce[j]*I[2, j]:.1f} mW')
print(f'2.  {I[4, low]/50e-6:.0f}')
print(f'3.  {(100 + 5)/1e-3/1e3:.0f} kohm')
```

```text
1.  24.7 mW
2.  56
3.  105 kohm
```

## Summary

- Three regions: cutoff, active, saturation.
- The Early effect gives a finite output resistance.

**Next:** [chapter 6.3](../03-the-transistor-as-a-switch/lesson.m.md) uses the two ends.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics.
