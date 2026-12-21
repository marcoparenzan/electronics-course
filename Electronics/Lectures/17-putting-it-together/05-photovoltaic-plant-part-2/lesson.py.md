# 17.5 Photovoltaic plant, part 2

**Question.** Does a model built from the course explain the data of a plant?

**You need:** [chapter 17.4](../04-photovoltaic-plant-part-1/lesson.m.md), [chapter 16.8](../../16-photovoltaic-systems/08-the-grid-connected-inverter/lesson.m.md) and [chapter 16.11](../../16-photovoltaic-systems/11-storage-and-self-consumption/lesson.m.md). **You get:** 56 days of hourly data, the energy model fitted to them, a day with storage, and the three time scales compared.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| plant | | 1 MWp, inverter 600 kW AC |
| data | `plant-hourly.csv` in this folder | **synthetic**, 56 days from 27 July |
| $\gamma$ | power coefficient | −0.4%/K |
| battery | on the DC side | 600 kWh, 95% per passage |
| grid | three phase | 325 V peak per phase |

```python
from circuits import schematic

schematic([
    'box 0,2 1.6,2 array',
    'wire 1.6,2 3,2',
    'box 1.4,0 3,0 battery',
    'wire 2.2,2 2.2,0.35',
    'box 3,2 5,2 inverter',
    'wire 5,2 6,2',
    'box 6,2 7.6,2 grid',
], 'The plant')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The data come from the suite (MathemaSharp, scenario D) and were **made by a program**, whose true soiling rate, cleaning day and fault are known. They test the method, not a real plant.

The **energy model** of chapter 16.10, with one unknown efficiency $\eta$:

$$P = \min\left(\eta\,P_{STC}\frac{G}{1000}\big(1 + \gamma(T_m - 25)\big),\; 600\,\text{kW}\right) \tag{1}$$

$\eta$ is found by least squares, leaving out night, clipping and faults. Computed day by day, it shows **soiling** as a slow fall and a rain as a jump.

The grid current of a three-phase inverter at unit power factor is

$$\hat I = \frac{2P}{3\hat V} \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
import pandas as pd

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
M = pd.read_csv('plant-hourly.csv')          # time, G, forecast G, air T, module T, AC kW, inverter state
G, Tm, P, ok = [np.array(M.iloc[:, c].tolist(), dtype=float) for c in [1, 4, 5, 6]]
days = len(G)//24
x = 1000*G/1000*(1 - 0.004*(Tm - 25))        # kW with eta = 1
use = (G > 100) & (P < 599) & (ok == 1)
eta = np.sum(P[use]*x[use])/np.sum(x[use]**2)
model = np.minimum(eta*x, 600)
rmse_kW = np.sqrt(np.mean((model[ok == 1] - P[ok == 1])**2))
print(f'days = {days}')
print(f'eta = {eta:.4f}')
print(f'rmse_kW = {rmse_kW:.4f}')
```

```text
days = 56
eta = 0.8426
rmse_kW = 3.1906
```

### Soiling, cleaning, fault

```python
daily = []
for d in range(days):
    k = 24*d + np.arange(24)
    k = k[use[k]]
    daily.append(np.sum(P[k]*x[k])/np.sum(x[k]**2))
daily = np.array(daily)
c = np.polyfit(np.arange(1, 31), daily[:30], 1)
soiling_per_day = -c[0]/c[1]
cleaning_day = np.argmax(np.diff(daily)) + 1         # counted from 0
bad = np.flatnonzero((G > 100) & (P < 0.5*model))
fault_day = int(bad[0])//24
fault_hours = len(bad)
print(f'soiling_per_day = {soiling_per_day:.4g}')
print(f'cleaning_day = {cleaning_day}')
print(f'fault_day = {fault_day}')
print(f'fault_hours = {fault_hours}')
plt.figure()
plt.plot(np.arange(days), daily, 'o-', color=BLUE)
plt.xlabel('day'); plt.ylabel('efficiency'); plt.title('Slow soiling, then rain')
plt.show()
```

![Figure 2](lesson.py_images/cell-009-1.png)

```text
soiling_per_day = 0.0009153
cleaning_day = 30
fault_day = 38
fault_hours = 5
```

### The best day, with storage

```python
clip = [np.sum(np.maximum(eta*x[24*d:24*d + 24] - 600, 0)) for d in range(days)]
best = np.argmax(clip)
k = 24*best + np.arange(24)
free = eta*x[k]                                      # kW the array could deliver
soc, B = 0.0, 600
out, store, charged, drawn = np.zeros(24), np.zeros(24), np.zeros(24), np.zeros(24)
for h in range(24):
    hour = h + 1
    direct = min(free[h], 600)
    charge = min((free[h] - direct)/0.97, (B - soc)/0.95)
    soc = soc + 0.95*charge
    discharge = 0
    if hour >= 19:
        discharge = min(150, soc*0.95, 600 - direct)
    soc = soc - discharge/0.95
    out[h], store[h], charged[h], drawn[h] = direct + 0.97*discharge, soc, charge, discharge
clipped_kWh = np.sum(np.maximum(free - 600, 0))
recovered_kWh = 0.97*np.sum(drawn)
peakCurrent_A = 2*np.max(out)*1e3/(3*325)
print(f'clipped_kWh = {clipped_kWh:.4f}')
print(f'recovered_kWh = {recovered_kWh:.4f}')
print(f'peakCurrent_A = {peakCurrent_A:.4f}')
```

```text
clipped_kWh = 127.0962
recovered_kWh = 114.7043
peakCurrent_A = 1230.7692
```

```python
plt.figure(figsize=(6.2, 5.2))
hours = np.arange(24)
plt.subplot(2, 1, 1); plt.plot(hours, free, '--', color=GRAY, linewidth=2, label='array'); plt.plot(hours, out, color=ORANGE, linewidth=2, label='to the grid, with battery'); plt.plot(hours, P[k], 'o', color=BLUE, label='data, without'); plt.ylabel('kW'); plt.title('One day'); plt.legend()
plt.subplot(2, 1, 2); plt.plot(hours, store, color=BLUE, linewidth=2); plt.ylabel('kWh stored'); plt.xlabel('hour')
plt.show()
```

![Figure 3](lesson.py_images/cell-012-1.png)

### Three time scales

```python
# the hour around the cloud of chapter 17.4: second by second against one value for the hour
ns = 20*60
levels = np.arange(100, 1001, 50)
Pm = []
for level in levels.tolist():
    v, i = pvcurve(level, 45, ns)
    Pm.append(np.max(v*i))
t = np.arange(3600)
Gs = np.interp(t, [0, 1220, 1224, 1249, 1255, 3599], [900, 900, 250, 250, 900, 900])
second_by_second = np.mean(np.interp(Gs, levels, Pm))
one_value = np.interp(np.mean(Gs), levels, Pm)
difference = abs(one_value/second_by_second - 1)
print(f'second_by_second = {second_by_second:.4f}')
print(f'one_value = {one_value:.4f}')
print(f'difference = {difference:.4g}')
```

```text
second_by_second = 4545.6143
one_value = 4545.9043
difference = 6.38e-05
```

## Check

The model fitted to the data finds the soiling rate, the cleaning day and the fault that the generator put in.

```python
assert abs(soiling_per_day - 0.0009) < 0.0003, 'soiling'
assert cleaning_day == 30 or cleaning_day == 29, 'cleaning'
assert fault_day == 38 and fault_hours == 5, 'fault'
assert rmse_kW < 10, 'model'
assert np.all(out <= 600 + 1e-9) and abs(0.95*np.sum(charged) - np.sum(drawn)/0.95 - soc) < 1e-6, 'storage'
assert difference < 0.005, 'time scales'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, for these data: one efficiency and the temperature coefficient explain them to a few kilowatts, and what is left over is the soiling and the fault. An hourly value is enough for energy.

## Limits

- **Synthetic data**: the generator uses almost the same equation as the model, so the agreement says nothing about real plants. Measured data would be the real test.
- The battery rule is fixed; a market would choose the hours by price, and forecasts would matter.

## Exercises

1. Why fit $\eta$ instead of taking it from datasheets?
2. Three-phase peak current at 600 kW?
3. Where did the course models come from?

### Solutions

```python
print('1.  it includes wiring, mismatch and dirt, known only from the plant')
print(f'2.  {2*600e3/(3*325):.0f} A')
print('3.  diode, converter, loop and Fourier: the threads of the whole course')
```

```text
1.  it includes wiring, mismatch and dirt, known only from the plant
2.  1231 A
3.  diode, converter, loop and Fourier: the threads of the whole course
```

## Summary

- Each model is checked against a finer one, and the coarsest against data.

**End of the course.** Back to the [plan of the course](../../../PLAN.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
