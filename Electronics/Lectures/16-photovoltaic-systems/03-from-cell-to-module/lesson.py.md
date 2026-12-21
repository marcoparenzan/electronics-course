# 16.3 From cell to module

**Question.** What does a module give on a hot afternoon?

**You need:** [chapter 16.2](../02-the-solar-cell/lesson.m.md). **You get:** a 60-cell module, with irradiance and temperature.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N_s$ | cells in series | 60 |
| $G$ | irradiance | 200 to 1000 W/m² |
| $T_c$ | cell temperature | 25 to 65 °C |
| $k_I, k_V$ | coefficients per kelvin | +0.05%, −0.33% |

## Equations

$N_s$ cells in series multiply voltages and resistances. Irradiance sets the photocurrent, temperature mostly the voltage:

$$I_{ph} \approx I_{sc}\frac{G}{1000}, \qquad V_{oc}(T) = V_{oc} + N_sk_V(T - 25) \tag{1}$$

In sunlight the cells are hotter than the air. With the **NOCT** (cell temperature at 800 W/m² and 20 °C air, here 45 °C):

$$T_c = T_a + \frac{NOCT - 20}{800}G \tag{2}$$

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
plt.figure()
for G in [200, 400, 600, 800, 1000]:
    v, i = pvcurve(G, 25, 60)
    use = (v >= 0) & (i >= 0)
    plt.plot(v[use], i[use], color=BLUE, linewidth=1.5)
plt.xlabel('voltage (V)'); plt.ylabel('A'); plt.title('Irradiance from 200 to 1000 W/m^2 at 25 C')
plt.show()
```

![Figure 1](lesson.py_images/cell-006-1.png)

```python
plt.figure()
Pmp = []
for temp, colour in [(25, BLUE), (45, GRAY), (65, ORANGE)]:
    v, i = pvcurve(1000, temp, 60)
    use = (v >= 0) & (i >= 0)
    plt.plot(v[use], v[use]*i[use], color=colour, linewidth=2, label=f'{temp} C')
    Pmp.append(np.max(v[use]*i[use]))
plt.xlabel('voltage (V)'); plt.ylabel('W'); plt.title('Power at 25, 45 and 65 C'); plt.legend()
plt.show()
gamma = (Pmp[2] - Pmp[0])/Pmp[0]/40
print('Pmp = [' + ' '.join(f'{x:.4f}' for x in Pmp) + ']')
print(f'gamma = {gamma:.4f}')
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
Pmp = [276.9413 254.3511 231.6519]
gamma = -0.0041
```

### A hot afternoon

```python
Ta, G = 35, 900
Tc = Ta + (45 - 20)/800*G
v, i = pvcurve(G, Tc, 60)
Phot = np.max(v*i)
share = Phot/Pmp[0]
print(f'Tc = {Tc:.4f}')
print(f'Phot = {Phot:.4f}')
print(f'share = {share:.4f}')
```

```text
Tc = 63.1250
Phot = 210.1274
share = 0.7587
```

## Check

The rated power is about 290 W, it falls roughly 0.4% per kelvin, and current follows irradiance.

```python
v, i = pvcurve(1000, 25, 60)
v2, i2 = pvcurve(500, 25, 60)
assert 270 < Pmp[0] < 310, 'rating'
assert -0.006 < gamma < -0.003, 'temperature coefficient'
assert abs(np.interp(0, v2, i2)/np.interp(0, v, i) - 0.5) < 0.01, '(1)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Much less than the label: both the lower irradiance and the hot cells reduce it.

## Limits

- Parameters are invented but typical; a real design reads them from a datasheet.
- Wind cools the module and is not in (2).

## Exercises

1. $V_{oc}$ of the module at −10 °C?
2. Why does that matter for the inverter?
3. Cell temperature at 1000 W/m², 30 °C air?

### Solutions

```python
print(f'1.  {60*(0.645 + 0.0021*35):.1f} V')
print('2.  the cold open-circuit voltage of the string must stay below its input limit')
print(f'3.  {30 + 25/800*1000:.1f} C')
```

```text
1.  43.1 V
2.  the cold open-circuit voltage of the string must stay below its input limit
3.  61.2 C
```

## Summary

- Current from light, voltage from temperature.

**Next:** [chapter 16.4](../04-strings-shading-bypass-diodes/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
