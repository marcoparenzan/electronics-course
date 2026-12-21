# 16.1 The sun as a source

**Question.** How much should a panel be tilted?

**You need:** [chapter 1.1](../../01-circuits-constant-in-time/01-charge-current-voltage-power/lesson.m.md) for power and energy. **You get:** the position of the sun and the irradiance on a tilted plane.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\varphi$ | latitude | 45° |
| $\beta$ | tilt of the panel | to be chosen |
| $n$ | day of the year | 1 to 365 |
| $\omega$ | hour angle | 15° per hour from noon |

## Equations

The axis of the Earth is inclined, so the **declination** of the sun swings during the year:

$$\delta = 23.45^\circ \sin\frac{360(284+n)}{365} \tag{1}$$

The angle $\theta$ between the sun and the normal to a plane facing south, tilted by $\beta$, satisfies

$$\cos\theta = \sin(\varphi-\beta)\sin\delta + \cos(\varphi-\beta)\cos\delta\cos\omega \tag{2}$$

and with $\beta = 0$ it gives the zenith angle $\theta_z$. The longer the path through the atmosphere, the weaker the beam. A common clear-sky approximation, with air mass $AM = 1/\cos\theta_z$:

$$G_{beam} = 1361\cdot 0.7^{AM^{0.678}} \tag{3}$$

plus a diffuse part, here taken as 10% of the beam.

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
lat = 45
hour = np.arange(4, 20.01, 0.25)
plt.figure()
for day, colour, label in [(355, GRAY, '21 December'), (80, BLUE, '21 March'), (172, ORANGE, '21 June')]:
    plt.plot(hour, clearsky(lat, 35, day, hour), color=colour, linewidth=2, label=label)
plt.xlabel('solar time (h)'); plt.ylabel('W/m^2'); plt.title('Clear days on a plane tilted 35 degrees'); plt.legend()
plt.show()
```

![Figure 1](lesson.py_images/cell-006-1.png)

### A whole year for every tilt

```python
tilts = np.arange(0, 91, 5)
hh, dd = np.meshgrid(np.arange(0.5, 24, 1), np.arange(1, 366))
year = np.array([np.sum(clearsky(lat, tilt, dd, hh))/1000 for tilt in tilts])     # kWh/m2
kb = np.argmax(year)
best = year[kb]
bestTilt = tilts[kb]
gain = best/year[0] - 1
print(f'bestTilt = {bestTilt}')
print(f'gain = {gain:.4f}')
plt.figure()
plt.plot(tilts, year, color=ORANGE, linewidth=2)
plt.xlabel('tilt (degrees)'); plt.ylabel('kWh/m^2 per year'); plt.title('Clear-sky energy against tilt')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
bestTilt = 35
gain = 0.2093
```

## Check

The declination is $\pm23.45^\circ$ at the solstices, and the best tilt is a little below the latitude.

```python
def d(n):
    return 23.45*np.sin(np.radians(360*(284 + n)/365))

assert abs(d(172) - 23.45) < 0.01 and abs(d(355) + 23.45) < 0.01, '(1)'
assert 25 <= bestTilt <= 45, 'tilt'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A tilt somewhat below the latitude, and the maximum is flat: a roof a few degrees off loses very little.

## Limits

- **Clear sky only.** Clouds add diffuse light and lower the best tilt.
- Solar time differs from clock time by longitude and by the equation of time.

## Exercises

1. Height of the sun at noon on 21 June at 45°?
2. Why is winter weaker, besides the short day?
3. Loss with the panel flat?

### Solutions

```python
print(f'1.  {90 - 45 + 23.45:.2f} degrees')
print('2.  low sun: longer air path and large angle on the ground')
print(f'3.  {100*(1 - year[0]/best):.1f} % less than the best tilt')
```

```text
1.  68.45 degrees
2.  low sun: longer air path and large angle on the ground
3.  17.3 % less than the best tilt
```

## Summary

- Geometry gives the angle, the atmosphere the strength.

**Next:** [chapter 16.2](../02-the-solar-cell/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
