# 7.6 The field-effect stages

**Question.** How do common source, follower and common gate compare with their bipolar cousins?

**You need:** [chapter 6.8](../../06-transistors/08-small-signal-models/lesson.m.md) and [chapter 7.4](../04-the-emitter-follower/lesson.m.md). **You get:** the three FET stages with the same numbers side by side.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $k, V_T$ | MOSFET | 20 mA/V², 2 V |
| $I_D$ | current | about 1.25 mA |
| $R_D, R_S$ | | 2.2 kΩ, 1 kΩ |

```python
from circuits import schematic

schematic([
    'wire 0,4.5 3,4.5',
    'resistor 3,4.5 3,3 R_D',
    'nmos 3,2',
    'wire 0,2 2,2',
    'resistor 3,1 3,-0.5 R_S',
], 'One circuit, three stages')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

| Stage | Gain | $R_{in}$ | $R_{out}$ |
|---|---|---|---|
| common source | $-g_m R_D$ | $R_G$ (very large) | $R_D$ |
| source follower | $\dfrac{g_m R_S}{1+g_m R_S}$ | $R_G$ | $R_S \parallel 1/g_m$ |
| common gate | $+g_m R_D$ | $1/g_m$ | $R_D$ |

with $g_m = \sqrt{2kI_D}$. A MOSFET's $g_m$ grows with the **square root** of the current, a BJT's in proportion to it: at equal current the BJT gives several times more gain. The FET's advantage is its open input.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc, circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
def net(extra):
    return ['V1 v 0 12', 'V2 g 0 3.6', 'R1 v d 2.2k', 'R2 s 0 1k', 'M1 d g s nmos k=20m vt=2'] + extra

# common source and common gate with the source bypassed or driven
bias = circuit_dc(net([]))
ID = bias.current['M1']
gm = np.sqrt(2 * 20e-3 * ID)
print(f'ID = {1e3*ID:.3f} mA, gm = {1e3*gm:.2f} mA/V, BJT at this current: {1e3*ID/Vt:.0f} mA/V')
```

```text
ID = 1.247 mA, gm = 7.06 mA/V, BJT at this current: 48 mA/V
```

```python
driven = ['V1 v 0 12', 'V2 g0 0 3.6', 'V3 g g0 ac(1,0)', 'R1 v d 2.2k', 'R2 s 0 1k', 'M1 d g s nmos k=20m vt=2']
cs = circuit_ac(driven + ['C1 s 0 1'], 1e3)
cd = circuit_ac(driven, 1e3)
cg = circuit_ac(net(['V4 x 0 ac(1,0)', 'C1 x s 1']), 1e3)
A = np.array([cs.v['d'][0].real, cd.v['s'][0].real, cg.v['d'][0].real])
F = np.array([-gm*2.2e3, gm*1e3/(1 + gm*1e3), gm*2.2e3])
for name, a, f in zip(['common source', 'follower', 'common gate'], A, F):
    print(f'{name:<14} solver {a:7.2f}   formula {f:7.2f}')
Rin_cg = 1 / abs(cg.current['V4'][0])
RinS = Rin_cg
print(f'Rin_cg = {Rin_cg:.4f}')
```

```text
common source  solver  -15.54   formula  -15.54
follower       solver    0.88   formula    0.88
common gate    solver   15.54   formula   15.54
Rin_cg = 124.0347
```

```python
I = np.linspace(0.1e-3, 10e-3, 200)
plt.figure()
plt.plot(1e3*I, 1e3*np.sqrt(2*20e-3*I), color=BLUE, linewidth=2, label='MOSFET')
plt.plot(1e3*I, 1e3*I/Vt, color=ORANGE, linewidth=2, label='BJT')
plt.ylim(0, 100)
plt.legend(loc='upper left'); plt.xlabel('current (mA)'); plt.ylabel('gm (mA/V)'); plt.title('Transconductance for the same current')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

## Check

The solver against the table.

```python
assert np.max(np.abs(A/F - 1)) < 0.01, 'table'
assert abs(RinS - 1/(1/1e3 + gm)) < 2, 'common gate input, with RS in parallel'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The same shapes with smaller $g_m$: less voltage gain, a follower further from 1, but an input that draws no current.

## Limits

- **Gate capacitance** makes the input far from open at high frequency (chapter 8.2).
- **$V_T$ spreads widely**; bias with feedback (chapter 6.4).
- JFET stages obey the same table with their own $g_m$.

## Exercises

1. $g_m$ at four times the current?
2. Follower gain with $R_S = 10$ kΩ?
3. Gain of a JFET common source with $g_m = 3.6$ mA/V and the same $R_D$?

### Solutions

```python
print(f'1.  {2e3*gm:.1f} mA/V, twice')
print(f'2.  {gm*1e4/(1 + gm*1e4):.3f}')
print(f'3.  {-3.6e-3*2.2e3:.1f}')
```

```text
1.  14.1 mA/V, twice
2.  0.986
3.  -7.9
```

## Summary

- Common source inverts, follower buffers, common gate takes current.
- $g_m \propto \sqrt{I_D}$.

**Next:** [chapter 7.7](../07-distortion/lesson.m.md) measures what these linear formulas leave out.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
