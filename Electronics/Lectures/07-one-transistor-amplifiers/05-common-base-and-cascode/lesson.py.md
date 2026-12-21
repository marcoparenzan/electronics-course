# 7.5 Common base and cascode

**Question.** What happens when the signal enters at the emitter, and why stack two transistors?

**You need:** [chapter 7.2](../02-common-emitter/lesson.m.md). **You get:** a stage with very low input resistance, and the cascode with very high output resistance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_C$ | current | about 1 mA |
| $V_A$ | Early voltage | 80 V |

```python
from circuits import schematic

schematic([
    'wire 3,5 6,5',
    'npn 3,3',
    'npn 3,1',
    'wire 0,1 2,1',
    'wire 1,3 2,3',
    'wire 3,4 3,5',
    'wire 3,0 3,-0.5',
], 'Cascode: a common-emitter below, a common-base above')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

**Common base.** The base is at signal ground, the source drives the emitter:

$$R_{in} \approx \frac1{g_m}, \qquad A_v = +g_m R_C, \qquad \text{current gain} \approx 1 \tag{1}$$

**Cascode.** The lower transistor turns voltage into current; the upper one passes that current on while holding the lower collector nearly still. Its own output resistance is raised by the resistance under its emitter:

$$R_{out} \approx r_{o2}\,\big(1 + g_{m2}(r_{o1}\parallel r_{\pi2})\big) \approx \beta\, r_o \tag{2}$$

The same stillness of the middle node is what defeats the Miller effect (chapter 8.3).

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc, circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
cb = ['V1 v 0 12', 'V2 b 0 2', 'R1 v c 4.7k', 'R2 e 0 1.33k', 'Q1 c b e npn bf=150']
bias = circuit_dc(cb)
gm = bias.current['Q1'] / Vt
a = circuit_ac(cb + ['V3 s 0 ac(1,0)', 'C1 s e 1000'], 1e3)
Av = a.v['c'][0].real
Rin = 1 / abs(a.current['V3'][0])
print(f'common base: gain {Av:.0f} (formula {gm*4.7e3:.0f}), Rin {Rin:.1f} ohm')
```

```text
common base: gain 183 (formula 183), Rin 25.1 ohm
```

### Output resistance: one transistor against two

The collector is held by a voltage source and wiggled; the current drawn gives the resistance.

```python
one = circuit_ac(['V1 b 0 0.65', 'V2 c 0 8', 'V3 d c ac(1,0)', 'Q1 d b 0 npn bf=150 va=80'], 1e3)
r1 = 1 / abs(one.current['V3'][0])
two = circuit_ac(['V1 b 0 0.65', 'V4 b2 0 2', 'V2 c 0 8', 'V3 d c ac(1,0)', 'Q1 m b 0 npn bf=150 va=80', 'Q2 d b2 m npn bf=150 va=80'], 1e3)
r2 = 1 / abs(two.current['V3'][0])
print(f'one transistor {r1/1e3:.0f} kohm;  cascode {r2/1e6:.1f} Mohm')
```

```text
one transistor 96 kohm;  cascode 15.9 Mohm
```

```python
vc = np.arange(4, 10.25, 0.5)
i1 = np.array([circuit_dc(['V1 b 0 0.65', f'V2 c 0 {v:g}', 'Q1 c b 0 npn bf=150 va=80']).current['Q1'] for v in vc])
i2 = np.array([circuit_dc(['V1 b 0 0.65', 'V4 b2 0 2', f'V2 c 0 {v:g}', 'Q1 m b 0 npn bf=150 va=80', 'Q2 c b2 m npn bf=150 va=80']).current['Q2'] for v in vc])

def rel(i):
    return 100 * (i / i[vc == 8][0] - 1)

plt.figure()
plt.plot(vc, rel(i1), color=ORANGE, linewidth=2, label='one transistor')
plt.plot(vc, rel(i2), color=BLUE, linewidth=2, label='cascode')
plt.legend(loc='upper left')
plt.xlabel('output voltage (V)'); plt.ylabel('change of current (%)'); plt.title('A flat curve is a high resistance')
plt.show()
```

![Figure 2](lesson.py_images/cell-009-1.png)

## Check

The common-base formulas, and the cascode gaining roughly a factor $\beta$.

```python
assert abs(Av/(gm*4.7e3) - 1) < 0.02, 'gain'
assert abs(Rin*gm - 1) < 0.03, 'Rin'
assert r2/r1 > 50 and r2/r1 < 200, '(2)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

At the emitter the input resistance is a few tens of ohms and there is no inversion. Stacked, two transistors make a current source more than a hundred times better.

## Limits

- **A common base loads its source** heavily; it suits current sources and low-resistance signals.
- **A cascode needs headroom**: two transistors in series on the supply.

## Exercises

1. $R_{in}$ of a common base at 0.1 mA?
2. Intrinsic gain of the cascode with an ideal current source load?
3. Why is the current gain of a common base below 1?

### Solutions

```python
print(f'1.  {Vt/1e-4:.0f} ohm')
print(f'2.  about {gm*r2:.0f}')
print(f'3.  the base takes 1/(beta+1) of the emitter current: {150/151:.4f} remains')
```

```text
1.  259 ohm
2.  about 619016
3.  the base takes 1/(beta+1) of the emitter current: 0.9934 remains
```

## Summary

- Common base: low input, high output, no inversion.
- Cascode: the output resistance of one device multiplied by about $\beta$.

**Next:** [chapter 7.6](../06-the-field-effect-stages/lesson.m.md) repeats the stages with field-effect transistors.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
