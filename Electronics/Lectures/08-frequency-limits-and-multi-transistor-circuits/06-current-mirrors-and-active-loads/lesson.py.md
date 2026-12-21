# 8.6 Current mirrors and active loads

**Question.** Integrated circuits have few resistors. How do they set currents and get high gain?

**You need:** [chapter 6.2](../../06-transistors/02-characteristic-curves/lesson.m.md). **You get:** the current mirror, its errors, and the gain with a transistor as load.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_{ref}$ | reference current | 1 mA |
| $\beta, V_A$ | | 150, 80 V |

```python
from circuits import schematic

schematic([
    'wire 0,4 6,4',
    'resistor 2,4 2,2.5 @left R_{ref}',
    'npn 2,1.5 @mirror',
    'npn 4,1.5',
    'wire 3,1.5 3,2.5',
    'wire 2,2.5 3,2.5',
    'wire 4,2.5 4,4',
    'wire 2,0.5 2,0',
    'wire 4,0.5 4,0',
    'wire 0,0 6,0',
], 'Current mirror: two transistors with the same base-emitter voltage')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Two matched transistors with the same $v_{BE}$ carry the same $I_S e^{v_{BE}/V_t}$. The first is connected as a diode. The reference supplies its collector and both bases:

$$I_o = \frac{I_{ref}}{1 + 2/\beta}\;\cdot\;\frac{1 + v_{CE2}/V_A}{1 + v_{CE1}/V_A} \tag{1}$$

Changing the emitter area of the second scales the current.

**Active load.** A pnp mirror as the collector load of a common emitter presents its $r_o$, not a resistor:

$$A_v = -g_m\,(r_{o1} \parallel r_{o2}) \approx -\frac{V_A}{2V_t} \tag{2}$$

about 1500, with no large resistor and no large supply.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc, circuit_ac
from scipy.optimize import brentq

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
def net(vo):
    return ['I1 0 a 1m', 'Q1 a a 0 npn bf=150 va=80', f'V1 o 0 {vo:.9g}', 'Q2 o a 0 npn bf=150 va=80']

vo = np.arange(1, 201) * 0.05
io = np.array([circuit_dc(net(v)).current['Q2'] for v in vo])
d = circuit_dc(net(5))
vbe = d.v['a']
plt.figure()
plt.plot(vo, 1e3*io, color=BLUE, linewidth=2)
plt.xlabel('output voltage (V)'); plt.ylabel('output current (mA)'); plt.title('A current source down to a few tenths of a volt')
plt.show()
print(f"at 5 V: {1e3*d.current['Q2']:.4f} mA")
```

![Figure 2](lesson.py_images/cell-006-1.png)

```text
at 5 V: 1.0404 mA
```

### The active load

The pnp is biased as a current source; a small voltage sets the npn so that both carry the same current with the output in the middle.

```python
def stage(vb):
    return ['V1 v 0 10', 'I1 p 0 1m', 'Q3 p p v pnp bf=150 va=80', 'Q4 o p v pnp bf=150 va=80', f'V2 b 0 {vb:.12g}', 'Q1 o b 0 npn bf=150 va=80']

def out(vb):
    return circuit_dc(stage(vb)).v['o'] - 5

vb = brentq(out, 0.6, 0.7)
d = circuit_dc(stage(vb))
ic = d.current['Q1']
ac = circuit_ac(stage(vb) + ['V3 x 0 0'], 1)
g = circuit_ac(['V1 v 0 10', 'I1 p 0 1m', 'Q3 p p v pnp bf=150 va=80', 'Q4 o p v pnp bf=150 va=80', f'V2 b0 0 {vb:.12g}', 'V3 b b0 ac(1,0)', 'Q1 o b 0 npn bf=150 va=80'], 1)
A = g.v['o'][0].real
print(f'gain {A:.0f};  formula (2): {-80/(2*Vt):.0f}')
```

```text
gain -1631;  formula (2): -1547
```

## Check

Formula (1); the gain within the accuracy of (2), where $V_A + V_{CE}$ replaces $V_A$.

```python
d = circuit_dc(net(5))
model = 1e-3/(1 + 2/150)*(1 + 5/80)/(1 + vbe/80)
assert abs(d.current['Q2']/model - 1) < 0.01, '(1)'
gm = ic / Vt
ro = (80 + 5) / ic
assert abs(A/(-gm*ro/2) - 1) < 0.03, '(2)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

With mirrors: one reference current copied wherever needed, and a transistor as load giving gains above a thousand.

## Limits

- **The operating point of a high-gain stage is delicate**: in practice feedback fixes it (part 9).
- **Matching** holds only for transistors made together on one chip.

## Exercises

1. Mirror error from $\beta = 150$?
2. Output resistance of the mirror at 1 mA?
3. Why does the gain (2) not depend on the current?

### Solutions

```python
print(f'1.  {100*2/150/(1 + 2/150):.1f}%')
print(f'2.  {(80 + 5)/1e-3/1e3:.0f} kohm')
print('3.  gm grows with the current as much as ro falls')
```

```text
1.  1.3%
2.  85 kohm
3.  gm grows with the current as much as ro falls
```

## Summary

- Same $v_{BE}$, same current.
- Active loads turn $r_o$ into gain.

**Next:** [chapter 8.7](../07-the-differential-pair/lesson.m.md): the input stage of every op-amp.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
