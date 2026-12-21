# 16.10 A year of energy

**Question.** How many kilowatt-hours does a 3 kWp roof give?

**You need:** [chapter 16.1](../01-the-sun-as-a-source/lesson.m.md) and [chapter 16.3](../03-from-cell-to-module/lesson.m.md). **You get:** hourly yield, losses and performance ratio.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $P_{STC}$ | installed | 3 kWp, tilt 35°, latitude 45° |
| sky | monthly factor on clear sky | 0.40 to 0.72, invented |
| $\gamma$ | power coefficient | −0.4%/K |
| losses | wiring and mismatch, inverter | 4%, 3% |
| inverter | AC limit | 2.5 kW |

## Equations

This is the **energy** time scale: one value per hour, converters reduced to efficiencies.

$$P = P_{STC}\frac{G}{1000}\big(1 + \gamma(T_c - 25)\big)\,\eta_{wires}\,\eta_{inv}, \qquad P \le P_{max} \tag{1}$$

The **performance ratio** compares the energy with that of a system with no losses receiving the same sun:

$$PR = \frac{E}{P_{STC}\,H/1000} \tag{2}$$

where $H$ is the yearly irradiation on the plane (Wh/m²).

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
# clear sky on a plane facing south, hour by hour: latitude, tilt (degrees), day of the year, solar hour
def clearsky(lat, tilt, day, hour):
    d = np.radians(23.45*np.sin(np.radians(360*(284 + day)/365)))
    w = np.radians(15*(hour - 12))
    la, ti = np.radians(lat), np.radians(tilt)
    cz = np.sin(la)*np.sin(d) + np.cos(la)*np.cos(d)*np.cos(w)
    ct = np.sin(la - ti)*np.sin(d) + np.cos(la - ti)*np.cos(d)*np.cos(w)
    up = cz > 0.02
    am = 1/np.maximum(cz, 0.02)
    dni = 1361*0.7**(am**0.678)*up
    dhi = 0.1*dni
    return dni*np.maximum(ct, 0) + dhi*(1 + np.cos(ti))/2
```

```python
# hourly AC power (W) of a 3 kWp roof for one year; k = sky factor of each day (1 = clear)
def roofyear(k):
    hh, dd = np.meshgrid(np.arange(0.5, 24, 1), np.arange(1, 366))
    g = clearsky(45, 35, dd, hh)*np.asarray(k).reshape(365, 1)
    Ta = 13 - 11*np.cos(2*np.pi*(dd - 20)/365) + 5*np.cos(2*np.pi*(hh - 15)/24)
    Tc = Ta + (45 - 20)/800*g
    pdc = 3000*g/1000*(1 - 0.004*(Tc - 25))*0.96
    return np.minimum(pdc*0.97, 2500), g, Ta, Tc
```

```python
length = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
sky = [0.45, 0.50, 0.55, 0.58, 0.62, 0.68, 0.72, 0.70, 0.63, 0.52, 0.43, 0.40]
kday = np.repeat(sky, length)
```

```python
p, g, Ta, Tc = roofyear(kday)
E = np.sum(p)/1000
H = np.sum(g)/1000
PR = E/(3*H)
print(f'E = {E:.4f}')
print(f'H = {H:.4f}')
print(f'PR = {PR:.4f}')
```

```text
E = 3562.3177
H = 1314.6113
PR = 0.9033
```

```python
first = 0
monthly = []
for days in length:
    monthly.append(np.sum(p[first:first+days, :])/1000)
    first = first + days
plt.figure()
plt.bar(np.arange(1, 13), monthly)
plt.xlabel('month'); plt.ylabel('kWh'); plt.title('Energy by month')
plt.show()
plt.figure()
hours = np.arange(0.5, 24, 1)
plt.plot(hours, p[171, :], color=ORANGE, linewidth=2, label='21 June')
plt.plot(hours, p[354, :], color=BLUE, linewidth=2, label='21 December')
plt.xlabel('hour'); plt.ylabel('W'); plt.legend(); plt.title('Two days')
plt.show()
```

![Figure 1](lesson.py_images/cell-009-1.png)

![Figure 2](lesson.py_images/cell-009-2.png)

### Where the energy goes

```python
ideal = 3000*g/1000
afterT = ideal*(1 - 0.004*(Tc - 25))
afterW = afterT*0.96
afterI = afterW*0.97
lossT = (np.sum(ideal) - np.sum(afterT))/1000
lossW = (np.sum(afterT) - np.sum(afterW))/1000
lossI = (np.sum(afterW) - np.sum(afterI))/1000
lossClip = (np.sum(afterI) - np.sum(p))/1000
print(f'lossT = {lossT:.4f}')
print(f'lossW = {lossW:.4f}')
print(f'lossI = {lossI:.4f}')
print(f'lossClip = {lossClip:.4f}')
```

```text
lossT = 118.3208
lossW = 153.0205
lossI = 110.1748
lossClip = 0.0000
```

## Check

The losses add up to the difference between the ideal and the delivered energy, and $PR$ is in the usual range.

```python
assert abs(3*H - E - (lossT + lossW + lossI + lossClip)) < 1e-6, 'balance'
assert 0.75 < PR < 0.95, 'PR'
assert monthly[6] > 2*monthly[11], 'season'
print('all checks passed')
```

```text
all checks passed
```

### Answer

About 3560 kWh with these assumptions, roughly 1190 per installed kWp, and more than twice as much in July as in December.

## Limits

- The weather is a fixed factor per month: a real study uses measured years.
- Soiling, shading, ageing and downtime are not included and lower $PR$.

## Exercises

1. Specific yield in kWh per kWp?
2. Capacity factor?
3. Why is $PR$ higher in winter?

### Solutions

```python
print(f'1.  {E/3:.0f}')
print(f'2.  {100*E/(3*8760):.1f} %')
print('3.  colder cells')
```

```text
1.  1187
2.  13.6 %
3.  colder cells
```

## Summary

- Sum hours, account for every loss.

**Next:** [chapter 16.11](../11-storage-and-self-consumption/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
