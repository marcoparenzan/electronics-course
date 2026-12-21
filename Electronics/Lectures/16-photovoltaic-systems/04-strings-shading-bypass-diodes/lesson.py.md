# 16.4 Strings, shading, bypass diodes

**Question.** Why can one shaded group of cells cost so much?

**You need:** [chapter 16.3](../03-from-cell-to-module/lesson.m.md) and [chapter 5.5](../../05-diodes/05-zener-clippers-clamps-leds/lesson.m.md). **You get:** mismatch in series and power curves with two peaks.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| module | three groups of 20 cells | |
| $G$ | two groups | 1000 W/m² |
| $G_{sh}$ | shaded group | 300 W/m² |
| $V_D$ | bypass diode drop | 0.6 V |

```python
from circuits import schematic

schematic([
    'box 0,0 0,2 G1',
    'box 0,2 0,4 G2',
    'box 0,4 0,6 G3',
    'wire 0,0 2,0',
    'wire 0,2 2,2',
    'wire 0,4 2,4',
    'wire 0,6 2,6',
    'diode 2,0 2,2 D1',
    'diode 2,2 2,4 D2',
    'diode 2,4 2,6 D3',
    'terminal 0,6 +',
    'terminal 0,0 -',
], 'Three groups, three bypass diodes')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

In series every group carries the **same current**, and voltages add. A shaded group cannot supply more than its own short-circuit current. Without protection it limits the whole string, or it is driven backwards and heats up. A **bypass diode** lets the excess current go around it:

$$V = \sum_k \max\big(V_k(I),\,-V_D\big) \tag{1}$$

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
v1, i1 = pvcurve(1000, 25, 20)
vs, is_ = pvcurve(300, 25, 20)
i = np.linspace(0, 9.45, 2000)
Vsun = np.interp(i, i1[::-1], v1[::-1], left=np.nan, right=np.nan)
Vsh = np.interp(i, is_[::-1], vs[::-1], left=np.nan, right=np.nan)
Vsh = np.where(np.isnan(Vsh), -100, Vsh)                  # more current than the shaded group can make
withD = 2*Vsun + np.maximum(Vsh, -0.6)
without = 2*Vsun + Vsh
pD = np.where(withD < 0, 0, withD*i)
pN = np.where(without < 0, 0, without*i)
```

```python
plt.figure(figsize=(6.2, 5.2))
ok, okn = withD >= 0, without >= 0
plt.subplot(2, 1, 1); plt.plot(withD[ok], i[ok], color=BLUE, linewidth=2, label='with bypass diodes'); plt.plot(without[okn], i[okn], '--', color=GRAY, label='without'); plt.ylabel('A'); plt.title('One group at 300 W/m^2'); plt.legend()
plt.subplot(2, 1, 2); plt.plot(withD[ok], pD[ok], color=ORANGE, linewidth=2); plt.plot(without[okn], pN[okn], '--', color=GRAY); plt.ylabel('W'); plt.xlabel('module voltage (V)')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

```python
fullv, fulli = pvcurve(1000, 25, 60)
unshaded = np.max(fullv*fulli)
bypass = np.max(pD)
bare = np.max(pN)
peaks = i[np.flatnonzero((np.diff(np.sign(np.diff(pD))) < 0) & (pD[1:-1] > 50)) + 1]
peakPowers = np.interp(peaks, i, pD)
print(f'unshaded = {unshaded:.4f}')
print(f'bypass = {bypass:.4f}')
print(f'bare = {bare:.4f}')
print('peaks = [' + ' '.join(f'{x:.4f}' for x in peaks) + ']')
print('peakPowers = [' + ' '.join(f'{x:.4f}' for x in peakPowers) + ']')
```

```text
unshaded = 276.9413
bypass = 179.3309
bare = 93.0175
peaks = [2.7088 8.8213]
peakPowers = [93.0175 179.3309]
```

## Check

With bypass diodes the curve has two maxima and the best is larger than without them.

```python
assert len(peakPowers) == 2, 'two peaks'
assert bare < bypass < unshaded, 'order'
assert abs(1 - bypass/unshaded - 1/3) < 0.08, 'about one group lost'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Because current is common. With bypass diodes the loss is about the shaded group; without them it is much larger.

## Limits

- Shade on single cells and reverse breakdown are not modelled.
- Two peaks can trap the tracker of chapter 16.5 on the lower one.

## Exercises

1. Power lost in a conducting bypass diode at 9 A?
2. Voltage of the module with one group bypassed, at open circuit?
3. Why blocking diodes on parallel strings?

### Solutions

```python
print(f'1.  {0.6*9:.1f} W')
print('2.  all three groups conduct at zero current: the diodes do nothing')
print('3.  to stop current flowing back into a weak string')
```

```text
1.  5.4 W
2.  all three groups conduct at zero current: the diodes do nothing
3.  to stop current flowing back into a weak string
```

## Summary

- Series: same current. The weakest decides, unless bypassed.

**Next:** [chapter 16.5](../05-maximum-power-point-tracking/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
