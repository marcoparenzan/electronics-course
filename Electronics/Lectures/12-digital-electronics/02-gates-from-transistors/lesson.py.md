# 12.2 Gates from transistors

**Question.** What limits how fast a CMOS gate switches, and what does switching cost?

**You need:** [chapter 6.6](../../06-transistors/06-the-mosfet/lesson.m.md) and [chapter 12.1](../01-boolean-algebra-and-gates/lesson.m.md). **You get:** the CMOS inverter and NAND in the simulator: noise margins, delay, power.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{DD}$ | supply | 3.3 V |
| $k, V_t$ | both transistor types | 1 mA/V², 0.7 V |
| $C_L$ | load | 1 pF |

```python
from circuits import schematic

schematic([
    'wire 1,6 7,6',
    'text 0.5,6 V_{DD}',
    'pmos 2,5',
    'pmos 6,5 @mirror',
    'wire 2,4 6,4',
    'wire 4,4 4,3.5',
    'nmos 4,2.5',
    'nmos 4,0.5',
    'terminal 1,5 @left a',
    'terminal 7,5 @right b',
    'terminal 3,2.5 @left a',
    'terminal 3,0.5 @left b',
    'ground 4,-0.5',
    'wire 6,4 7.5,4',
    'terminal 7.5,4 @right y',
], 'CMOS NAND: p-channel in parallel, n-channel in series')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

An n-channel MOSFET conducts when its gate is high, a p-channel one when its gate is low. In CMOS one network pulls the output up and the complementary one pulls it down; at rest one of the two is off, and **no current flows**.

Switching charges and discharges the load. Each cycle takes $C_LV_{DD}$ of charge from the supply, so

$$P = C_L V_{DD}^2 f \tag{1}$$

A transistor in saturation delivers $I \approx \frac k2 (V_{DD}-V_t)^2$, so the delay to half swing is about

$$t_d \approx \frac{C_L V_{DD}/2}{I} \tag{2}$$

The **noise margins** are read where the transfer curve has slope $-1$: $NM_L = V_{IL} - V_{OL}$, $NM_H = V_{OH} - V_{IH}$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc, circuit_tran

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
VDD, k, Vth, CL = 3.3, 1e-3, 0.7, 1e-12

def inv(source):
    return ['V1 dd 0 3.3', source, 'M1 o i 0 nmos k=1m vt=0.7 lambda=0.02', 'M2 o i dd pmos k=1m vt=0.7 lambda=0.02']

vi = np.linspace(0, VDD, 331)
vo = np.array([circuit_dc(inv(f'V2 i 0 {v:.6g}')).v['o'] for v in vi])
slope = np.diff(vo)/np.diff(vi)
steep = np.flatnonzero(slope < -1)
VIL, VIH = vi[steep[0]], vi[steep[-1] + 1]
NML = VIL - vo[-1]
print(f'NML = {NML:.4f}')
NMH = vo[0] - VIH
print(f'NMH = {NMH:.4f}')
```

```text
NML = 1.4000
NMH = 1.4000
```

```python
plt.figure()
plt.plot(vi, vo, color=BLUE, linewidth=2)
plt.plot([VIL, VIL], [0, VDD], '--', color=ORANGE); plt.plot([VIH, VIH], [0, VDD], '--', color=ORANGE)
plt.xlabel('input (V)'); plt.ylabel('output (V)'); plt.title('Transfer curve of the inverter')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

### Delay and energy

```python
t = circuit_tran(inv('V2 i 0 pulse(0,3.3,5n,10n,20n)') + ['C1 o 0 1p'] + ['M9 0 0 0 nmos'], 0.02e-9, 45e-9)
o, i = t.v['o'], t.v['i']
```

```python
plt.figure()
plt.plot(1e9*t.t, i, color=GRAY, label='input')
plt.plot(1e9*t.t, o, color=BLUE, linewidth=2, label='output')
plt.legend(); plt.xlabel('time (ns)'); plt.ylabel('V'); plt.title('The output follows with a delay')
plt.show()
k1 = np.flatnonzero((t.t > 25e-9) & (i < VDD/2))[0]
k2 = np.flatnonzero((t.t > t.t[k1]) & (o > VDD/2))[0]
tdRise = t.t[k2] - t.t[k1]
print(f'tdRise = {tdRise:.4e}')
estimate = CL*VDD/2/(k/2*(VDD - Vth)**2)
print(f'estimate = {estimate:.4e}')
sel = (t.t >= 20e-9) & (t.t < 40e-9)
iv = t.current['V1']
energy = -VDD*np.trapz(iv[sel], t.t[sel])
print(f'energy = {energy:.4e}')
cv2 = CL*VDD**2
print(f'cv2 = {cv2:.4e}')
```

![Figure 3](lesson.py_images/cell-010-1.png)

```text
tdRise = 4.8000e-10
estimate = 4.8817e-10
energy = 1.0890e-11
cv2 = 1.0890e-11
```

### The NAND

```python
y = np.zeros((2, 2))
for a in range(2):
    for b in range(2):
        d = circuit_dc(['V1 dd 0 3.3', f'V2 a 0 {VDD*a:g}', f'V3 b 0 {VDD*b:g}',
                        'M1 y a x nmos k=1m vt=0.7', 'M2 x b 0 nmos k=1m vt=0.7', 'M3 y a dd pmos k=1m vt=0.7', 'M4 y b dd pmos k=1m vt=0.7'])
        y[a, b] = d.v['y']
print(y)
```

```text
[[3.30000000e+00 3.30000000e+00]
 [3.30000000e+00 5.07689975e-09]]
```

## Check

The truth table is that of NAND, the measured energy per cycle is $C_LV^2$, and the delay is of the order of (2).

```python
assert np.all((y > VDD/2) == np.array([[True, True], [True, False]])), 'NAND'
assert abs(energy/cv2 - 1) < 0.1, '(1)'
assert tdRise/estimate > 0.6 and tdRise/estimate < 1.8, '(2)'
assert NML > 0.8 and NMH > 0.8, 'margins'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The current of the transistors against the capacitance to be charged; and every cycle costs $C_LV_{DD}^2$ whatever the speed.

## Limits

- **Square-law model**, no transistor capacitances except the load: real short-channel devices differ.
- Leakage, ignored here, matters in modern processes.

## Exercises

1. Power of $10^6$ such nodes switching at 100 MHz?
2. Same at $V_{DD}$ = 1.8 V?
3. Why is a NAND preferred to a NOR in CMOS?

### Solutions

```python
print(f'1.  {1e6*cv2*1e8:.2f} W')
print(f'2.  {1e6*CL*1.8**2*1e8:.2f} W')
print('3.  its series transistors are the n-channel ones, which have the higher mobility')
```

```text
1.  1089.00 W
2.  324.00 W
3.  its series transistors are the n-channel ones, which have the higher mobility
```

## Summary

- No static current; $P = CV^2f$.
- Speed is current over capacitance.

**Next:** [chapter 12.3](../03-combinational-circuits/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
