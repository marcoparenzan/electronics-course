# 16.5 Maximum power point tracking

**Question.** How does a converter find the maximum without knowing the curve?

**You need:** [chapter 15.4](../../15-power-electronics/04-boost-and-buck-boost/lesson.m.md) and [chapter 16.3](../03-from-cell-to-module/lesson.m.md). **You get:** perturb and observe, and incremental conductance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_b$ | output of the boost | 60 V |
| $D$ | duty cycle | the control variable |
| $\Delta D$ | step | 0.005 |
| $G$ | irradiance | 1000, then 500, then 800 W/m² |

```python
from circuits import schematic

schematic([
    'box 0,0 0,2 PV',
    'wire 0,2 1,2',
    'inductor 1,2 3,2 L',
    'diode 4,2 5.5,2 D',
    'wire 3,2 4,2',
    'switch 3,2 3,0 S',
    'capacitor 5.5,2 5.5,0 C',
    'wire 5.5,2 7,2',
    'vsource 7,2 7,0 V_b',
    'wire 0,0 7,0',
], 'Module, boost converter, fixed output voltage')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

An ideal boost with fixed output imposes on its input, on average,

$$v_{pv} = (1 - D)V_b \tag{1}$$

so moving $D$ moves the point on the curve. At the maximum $dP/dV = 0$, that is

$$\frac{dI}{dV} = -\frac{I}{V} \tag{2}$$

**Perturb and observe**: change $D$; if power rose keep going, otherwise turn back. **Incremental conductance**: compare the two sides of (2) and stand still when they agree.

The converter settles far faster than the tracker steps, so each step uses (1) directly: the *averaged* time scale of chapter 15.8.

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
Vb, N, dD = 60, 300, 0.005
curves = [pvcurve(G, 25, 60) for G in [1000, 500, 800]]
best = [np.max(v*i) for v, i in curves]
```

### Perturb and observe

```python
D, direction, Pold = 0.4, 1, 0
po, vpo = np.zeros(N), np.zeros(N)
for k in range(N):
    cv, ci = curves[k//100]
    v = (1 - D)*Vb
    i = np.interp(v, cv, ci)
    P = v*i
    po[k], vpo[k] = P, v
    if P < Pold:
        direction = -direction
    Pold = P
    D = D + direction*dD
```

### Incremental conductance

```python
D, vold, iold = 0.4, 0, 0
ic_, vic = np.zeros(N), np.zeros(N)
for k in range(N):
    cv, ci = curves[k//100]
    v = (1 - D)*Vb
    i = np.interp(v, cv, ci)
    ic_[k], vic[k] = v*i, v
    dv, di = v - vold, i - iold
    up = 0                                  # up: raise the voltage
    if abs(dv) < 1e-9:
        if abs(di) > 0.02:
            up = np.sign(di)
    else:
        e = di/dv + i/v
        if abs(e) > 0.02:
            up = np.sign(e)
    vold, iold = v, i
    D = D - up*dD
```

```python
plt.figure(figsize=(6.2, 5.2))
ideal = np.repeat(best, 100)
steps = np.arange(1, N + 1)
plt.subplot(2, 1, 1); plt.plot(steps, ideal, '--', color=GRAY, label='available'); plt.plot(steps, po, color=ORANGE, linewidth=2, label='P and O'); plt.plot(steps, ic_, color=BLUE, label='inc. conductance'); plt.ylabel('W'); plt.title('Power found by the two trackers'); plt.legend()
plt.subplot(2, 1, 2); plt.plot(steps, vpo, color=ORANGE); plt.plot(steps, vic, color=BLUE); plt.ylabel('V'); plt.xlabel('step')
plt.show()
steady = np.concatenate([np.arange(39, 100), np.arange(139, 200), np.arange(239, 300)])
efficiency = np.array([np.sum(po[steady]), np.sum(ic_[steady])])/np.sum(ideal[steady])
print(f'efficiency = [{efficiency[0]:.4f} {efficiency[1]:.4f}]')
```

![Figure 2](lesson.py_images/cell-012-1.png)

```text
efficiency = [0.9995 0.9998]
```

## Check

Once settled, both collect more than 99% of the available power.

```python
assert np.all(efficiency > 0.99), 'tracking'
print('all checks passed')
```

```text
all checks passed
```

### Answer

By trying: it moves, measures and compares. The price is a small oscillation around the maximum and a delay after changes.

## Limits

- **Partial shade** (chapter 16.4) gives two peaks: these methods find only the nearest; a periodic sweep is needed.
- Noise in the measurements is ignored.

## Exercises

1. Duty cycle for 31.5 V?
2. Effect of a larger step?
3. Why can P and O go the wrong way under changing light?

### Solutions

```python
print(f'1.  {1 - 31.5/60:.3f}')
print('2.  faster, with a larger oscillation')
print('3.  it credits to its step a change due to the sun')
```

```text
1.  0.475
2.  faster, with a larger oscillation
3.  it credits to its step a change due to the sun
```

## Summary

- MPPT: hill climbing on the power curve.

**Next:** [chapter 16.6](../06-batteries/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
