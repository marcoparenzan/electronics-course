# 6.5 The JFET

**Question.** Can a voltage control a current while drawing no current at all?

**You need:** [chapter 5.1](../../05-diodes/01-semiconductors-and-the-pn-junction/lesson.m.md) and [chapter 6.2](../02-characteristic-curves/lesson.m.md). **You get:** pinch-off, the square law, self-bias and transconductance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_{DSS}$ | current with $v_{GS}=0$ | 10 mA |
| $V_P$ | pinch-off voltage (n channel: negative) | −3 V |
| $R_D, R_S$ | drain, source resistors | 1.8 kΩ, 470 Ω |

```python
from circuits import schematic

schematic([
    'vsource 0,5 0,0 @left V_{DD}',
    'wire 0,5 5,5',
    'njf 5,2.5',
    'resistor 5,5 5,3.5 R_D',
    'resistor 5,1.5 5,0 R_S',
    'resistor 3,2.5 3,0 @left R_G',
    'wire 3,2.5 4,2.5',
    'wire 0,0 5,0',
], 'Self-biased JFET')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

A channel of n silicon between source and drain, with a p gate on its side. A negative $v_{GS}$ reverse-biases the junction, the depletion region (chapter 5.1) widens and the channel narrows. At $V_P$ it closes. No gate current flows except leakage.

Above pinch-off ($v_{DS} \ge v_{GS} - V_P$):

$$i_D = I_{DSS}\left(1 - \frac{v_{GS}}{V_P}\right)^2 \tag{1}$$

Below it the channel behaves like a voltage-controlled resistor.

### Self-bias

The gate is at 0 V through $R_G$, the source at $i_D R_S$, so $v_{GS} = -i_D R_S$. Put this in (1): a quadratic in $i_D$. Only the root with $v_{GS} > V_P$ is real.

### Transconductance

$$g_m = \frac{di_D}{dv_{GS}} = \frac{2 I_{DSS}}{-V_P}\left(1 - \frac{v_{GS}}{V_P}\right) = \frac{2}{\lvert V_P\rvert}\sqrt{I_{DSS}\,i_D} \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Idss, Vp, Rs, Rd = 10e-3, -3, 470, 1.8e3
# i = Idss (1 + i Rs/Vp)^2
x = np.roots([Idss * (Rs / Vp)**2, 2 * Idss * Rs / Vp - 1, Idss])
drain_current = float(np.min(x.real))
vgs = -drain_current * Rs
gm = 2 / abs(Vp) * np.sqrt(Idss * drain_current)
print(f'id = {1e3*drain_current:.3f} mA, vgs = {vgs:.3f} V, gm = {1e3*gm:.2f} mA/V, drain at {15 - Rd*drain_current:.2f} V')
```

```text
id = 2.929 mA, vgs = -1.376 V, gm = 3.61 mA/V, drain at 9.73 V
```

```python
u = np.linspace(-3, 0, 200)
plt.figure()
plt.plot(u, 1e3 * Idss * (1 - u / Vp)**2, color=BLUE, linewidth=2)
plt.plot([0, -3], 1e3 * np.array([0, 3 / Rs]), color=ORANGE, linewidth=1.5)
plt.plot(vgs, 1e3 * drain_current, 'ko'); plt.ylim(0, 10); plt.xlabel('gate-source voltage (V)'); plt.ylabel('drain current (mA)'); plt.title('Transfer curve and self-bias line')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

## Check

The solver on the whole circuit, and (2) by finite difference.

```python
r = circuit_dc(['V1 v 0 15', 'R1 v d 1.8k', 'R2 s 0 470', 'R3 g 0 1meg', 'J1 d g s njf idss=10m vp=-3'])
assert abs(r.current['J1'] - drain_current) < 1e-7, 'bias'
assert abs(r.v['d'] - (15 - Rd * drain_current)) < 1e-3, 'drain'
h = 1e-5
dg = Idss * ((1 - (vgs + h) / Vp)**2 - (1 - (vgs - h) / Vp)**2) / (2 * h)
assert abs(dg - gm) < 1e-6 * gm, 'gm'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes: the gate is a reverse-biased junction, so only picoamperes flow, and its voltage sets the drain current by a square law.

## Limits

- **$I_{DSS}$ and $V_P$ spread widely** between parts, more than $\beta$ matters in a BJT bias.
- **The gate conducts** if driven positive; our model ignores this.
- **Low noise** at high source impedance is its strength; transconductance is smaller than a BJT's at the same current.

## Exercises

1. Current at $v_{GS} = -1.5$ V?
2. $g_m$ at $v_{GS}=0$?
3. $g_m$ of a BJT at the same current as our bias, for comparison.

### Solutions

```python
print(f'1.  {1e3*Idss*(1 - 1.5/3)**2:.2f} mA')
print(f'2.  {1e3*2*Idss/3:.2f} mA/V')
print(f'3.  {1e3*drain_current/Vt:.0f} mA/V against {1e3*gm:.2f}')
```

```text
1.  2.50 mA
2.  6.67 mA/V
3.  113 mA/V against 3.61
```

## Summary

- The gate voltage narrows the channel.
- $i_D = I_{DSS}(1 - v_{GS}/V_P)^2$ above pinch-off.
- A source resistor biases it from a grounded gate.

**Next:** [chapter 6.6](../06-the-mosfet/lesson.m.md): the gate behind glass.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on field-effect transistors.
