# 16.11 Storage and self-consumption

**Question.** How large a battery is worth having?

**You need:** [chapter 16.6](../06-batteries/lesson.m.md) and [chapter 16.10](../10-a-year-of-energy/lesson.m.md). **You get:** the energy balance of a house with roof and battery, hour by hour.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| roof | chapter 16.10, with cloudy and clear days | 3 kWp |
| load | daily profile, invented | 3500 kWh a year |
| $B$ | usable capacity | 0 to 15 kWh |
| $\eta_c, \eta_d$ | charge, discharge | 95% each |
| $P_b$ | battery power limit | 2.5 kW |

## Equations

Each hour the surplus $P_{pv} - P_{load}$ charges the battery, then goes to the grid; a deficit is taken from the battery, then from the grid. The stored energy obeys

$$E_{k+1} = E_k + \eta_c P_{ch}\Delta t - \frac{P_{dis}\Delta t}{\eta_d}, \qquad 0 \le E \le B \tag{1}$$

Two measures:

$$\text{self-consumption} = 1 - \frac{\text{export}}{\text{production}}, \qquad \text{self-sufficiency} = 1 - \frac{\text{import}}{\text{load}} \tag{2}$$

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
np.random.seed(7)
kd = np.minimum(np.maximum(kday*(1 + 0.45*np.random.randn(365)), 0.12), 1)      # days differ
p = roofyear(kd)[0]
shape = np.array([0.20, 0.17, 0.16, 0.16, 0.17, 0.22, 0.45, 0.60, 0.45, 0.35, 0.33, 0.40, 0.55, 0.45, 0.33, 0.32, 0.38, 0.55, 0.85, 1.00, 0.90, 0.70, 0.45, 0.28])
load_ = np.ones((365, 1))*shape.reshape(1, 24)
load_ = load_*3500e3/np.sum(load_)
pv = p.flatten()
ld = load_.flatten()
```

```python
def house(pv, ld, B):
    soc = []
    e = imp = ex = chg = dis = 0.0
    for made, used in zip(pv.tolist(), ld.tolist()):
        d = made - used
        if d > 0:
            c = min(d, 2500, (B - e)/0.95)
            e = e + 0.95*c
            chg += c
            ex += d - c
        else:
            u = min(-d, 2500, e*0.95)
            e = e - u/0.95
            dis += u
            imp += -d - u
        soc.append(e)
    return imp, ex, chg, dis, np.array(soc)

sizes = np.array([0, 2500, 5000, 7500, 10000, 15000])
results = [house(pv, ld, B) for B in sizes.tolist()]
imp, ex, chg, dis = [np.array([r[n] for r in results]) for n in range(4)]
last = np.array([r[4][-1] for r in results])
selfUse = 1 - ex/np.sum(pv)
selfSuff = 1 - imp/np.sum(ld)
print('selfUse = [' + ' '.join(f'{x:.4f}' for x in selfUse) + ']')
print('selfSuff = [' + ' '.join(f'{x:.4f}' for x in selfSuff) + ']')
```

```text
selfUse = [0.3809 0.6084 0.7780 0.8271 0.8452 0.8618]
selfSuff = [0.3786 0.5827 0.7348 0.7788 0.7951 0.8099]
```

```python
plt.figure()
plt.plot(sizes/1000, 100*selfUse, 'o-', color=BLUE, linewidth=2, label='self-consumption')
plt.plot(sizes/1000, 100*selfSuff, 'o-', color=ORANGE, linewidth=2, label='self-sufficiency')
plt.xlabel('battery (kWh)'); plt.ylabel('%'); plt.legend(loc='lower right'); plt.title('Each further kilowatt-hour adds less')
plt.show()
i5, e5, c5, d5, s5 = house(pv, ld, 5000)
k = 24*150 + np.arange(96)
hour = np.arange(1, 97)
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(hour, pv[k], color=ORANGE, linewidth=2, label='roof'); plt.plot(hour, ld[k], color=GRAY, linewidth=2, label='house'); plt.ylabel('W'); plt.legend(); plt.title('Four days with 5 kWh')
plt.subplot(2, 1, 2); plt.plot(hour, s5[k]/1000, color=BLUE, linewidth=2); plt.ylabel('kWh stored'); plt.xlabel('hour')
plt.show()
```

![Figure 1](lesson.py_images/cell-010-1.png)

![Figure 2](lesson.py_images/cell-010-2.png)

### Worth it?

```python
price, feed, cost = 0.25, 0.08, 500                  # EUR/kWh bought, sold, per kWh of battery: invented
saving = ((imp[0] - imp)*price - (ex[0] - ex)*feed)/1000
payback = cost*sizes[1:]/1000/saving[1:]
print('payback = [' + ' '.join(f'{x:.4f}' for x in payback) + ']')
```

```text
payback = [10.8457 12.4264 16.5891 21.2561 30.7881]
```

## Check

Energy is conserved, both measures rise with capacity, and each step adds less than the one before.

```python
assert np.max(np.abs((np.sum(pv) + imp + dis) - (np.sum(ld) + ex + chg))) < 1, 'balance'
assert np.max(np.abs(0.95*chg - dis/0.95 - last)) < 1, '(1)'
assert np.all(np.diff(selfSuff) > 0) and selfSuff[1] - selfSuff[0] > selfSuff[-1] - selfSuff[-2], 'diminishing'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A few kWh take most of the daily surplus; beyond that the battery is rarely full or rarely empty. Compare the payback printed with the life of a battery.

## Limits

- Hourly averages hide short peaks and overstate self-consumption.
- Prices and load are invented; the conclusion depends on them.

## Exercises

1. Why cannot a battery cover December?
2. Effect of moving the washing machine to noon?
3. Equivalent full cycles per year at 5 kWh?

### Solutions

```python
print('1.  there is no surplus to store')
print('2.  more self-consumption without any battery')
print(f'3.  {d5/0.95/5000:.0f}')
```

```text
1.  there is no surplus to store
2.  more self-consumption without any battery
3.  262
```

## Summary

- Storage shifts energy within a day, not across seasons.

**Next:** part 17, putting it together.

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
