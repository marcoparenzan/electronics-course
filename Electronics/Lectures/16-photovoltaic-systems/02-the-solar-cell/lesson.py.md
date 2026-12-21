# 16.2 The solar cell

**Question.** Why has a solar cell a best voltage?

**You need:** [chapter 5.2](../../05-diodes/02-the-diode-equation-and-the-load-line/lesson.m.md). **You get:** the single-diode equation, the I-V and P-V curves.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_{sc}$ | short-circuit current | 9.5 A |
| $V_{oc}$ | open-circuit voltage | 0.645 V |
| $n$ | ideality | 1.2 |
| $R_s, R_{sh}$ | series, shunt resistance | 4 mΩ, 5 Ω |

```python
from circuits import schematic

schematic([
    'isource 0,0 0,2 I_{ph}',
    'wire 0,2 2,2',
    'diode 2,2 2,0 D',
    'wire 2,2 4,2',
    'resistor 4,2 4,0 R_{sh}',
    'resistor 4,2 6,2 R_s',
    'terminal 6,2 +',
    'wire 0,0 6,0',
    'terminal 6,0 -',
], 'Equivalent circuit of a cell')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Light generates a current $I_{ph}$ in parallel with the junction of chapter 5.2:

$$I = I_{ph} - I_0\left(e^{(V+IR_s)/nV_T} - 1\right) - \frac{V+IR_s}{R_{sh}} \tag{1}$$

$I$ is on both sides, but with the diode voltage $V_d = V + IR_s$ as parameter both $I$ and $V$ are explicit. The power $P = VI$ is zero at short circuit and at open circuit, so there is a maximum between: the **maximum power point**. The **fill factor** measures how square the curve is:

$$FF = \frac{P_{mp}}{V_{oc}I_{sc}} \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
# single-diode model written in the diode voltage vd, so that nothing has to be solved: ns cells, irradiance G (W/m2), cell temperature Tc (C)
def pvcurve(G, Tc, ns):
    Isc = 9.5 + 0.0047*(Tc - 25)
    Voc = ns*(0.645 - 0.0021*(Tc - 25))
    Rs, Rsh = ns*0.004, ns*5
    a = 1.2*ns*1.380649e-23*(Tc + 273.15)/1.602176634e-19
    I0 = (Isc - Voc/Rsh)/(np.exp(Voc/a) - 1)
    Iph = Isc*G/1000
    vd = np.linspace(-1, Voc + 1, 4000)
    i = Iph - I0*(np.exp(vd/a) - 1) - vd/Rsh
    return vd - i*Rs, i
```

```python
v, i = pvcurve(1000, 25, 1)
use = (v >= 0) & (i >= 0)
v, i = v[use], i[use]
p = v*i
k = np.argmax(p)
Pmp = p[k]
Vmp = v[k]
Imp = i[k]
Voc = np.max(v)
Isc = np.interp(0.001, v, i)
FF = Pmp/(Voc*Isc)
for name, value in [('Vmp', Vmp), ('Imp', Imp), ('Pmp', Pmp), ('Voc', Voc), ('Isc', Isc), ('FF', FF)]:
    print(f'{name} = {value:.4f}')
```

```text
Vmp = 0.5223
Imp = 8.8375
Pmp = 4.6157
Voc = 0.6449
Isc = 9.4922
FF = 0.7540
```

```python
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(v, i, color=BLUE, linewidth=2); plt.plot([Vmp], [Imp], 'o', color=ORANGE); plt.ylabel('A'); plt.title('Current and power of one cell')
plt.subplot(2, 1, 2); plt.plot(v, p, color=ORANGE, linewidth=2); plt.plot([Vmp], [Pmp], 'o', color=BLUE); plt.ylabel('W'); plt.xlabel('voltage (V)')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

## Check

Every point satisfies (1), and at the maximum the incremental resistance equals minus the static one.

```python
vt = 1.2*1.380649e-23*298.15/1.602176634e-19
I0 = (9.5 - 0.645/5)/(np.exp(0.645/vt) - 1)
res = i - (9.5 - I0*(np.exp((v + i*0.004)/vt) - 1) - (v + i*0.004)/5)
assert np.max(np.abs(res)) < 1e-9, '(1)'
slope = (i[k+1] - i[k-1])/(v[k+1] - v[k-1])
assert abs(slope/(-Imp/Vmp) - 1) < 0.02, 'dP/dV = 0'
assert 0.7 < FF < 0.85, 'fill factor'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Below it the current is almost constant and power grows with voltage; above it the diode takes the current away. The maximum is at the knee.

## Limits

- One diode with constant ideality; accurate work uses two.
- Uniform illumination and temperature.

## Exercises

1. Area of 243 cm²: efficiency at 1000 W/m²?
2. Slope of the curve at the maximum power point?
3. Why are cells connected in series?

### Solutions

```python
print(f'1.  {100*Pmp/(1000*0.0243):.1f} %')
print(f'2.  dI/dV = -Imp/Vmp = {-Imp/Vmp:.1f} A/V')
print('3.  to reach a useful voltage')
```

```text
1.  19.0 %
2.  dI/dV = -Imp/Vmp = -16.9 A/V
3.  to reach a useful voltage
```

## Summary

- A solar cell is a diode with a current source driven by light.

**Next:** [chapter 16.3](../03-from-cell-to-module/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
