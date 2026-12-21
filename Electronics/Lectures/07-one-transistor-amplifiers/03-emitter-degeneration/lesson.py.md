# 7.3 Emitter degeneration

**Question.** The gain of chapter 7.2 depends on the current and the temperature. Can we have a gain set by two resistors?

**You need:** [chapter 7.2](../02-common-emitter/lesson.m.md). **You get:** feedback in its simplest form, before its name (part 9).

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_e$ | unbypassed part of the emitter resistor | 220 Ω |
| $R_C$ | collector | 4.7 kΩ |

```python
from circuits import schematic

schematic([
    'wire 0,4.5 3,4.5',
    'resistor 3,4.5 3,3 R_C',
    'npn 3,2',
    'wire 0,2 2,2',
    'resistor 3,1 3,-0.5 R_e',
], 'The signal path with an emitter resistor')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The signal voltage now divides between $v_{BE}$ and $R_e$: more current, more emitter voltage, less $v_{BE}$. Solving $v_i = v_{be} + g_m v_{be} R_e$:

$$A_v \approx -\frac{g_m R_C}{1 + g_m R_e} \;\xrightarrow{g_m R_e \gg 1}\; -\frac{R_C}{R_e} \tag{1}$$

and the input resistance at the base grows to

$$r_{ib} = r_\pi + (\beta+1)R_e \tag{2}$$

The same factor $1 + g_mR_e$ divides the gain, the sensitivity to $g_m$ and, roughly, the distortion.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc, circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
def stage(re, q):
    return ['V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', f'R4 e m {re:g}', f'R7 m 0 {1000 - re:g}',
            'C3 m 0 10000u', 'V2 s 0 ac(1,0)', 'C1 s b 100u', f'Q1 c b e npn bf={q}']

res = [0.001, 47, 100, 220, 470]
G = [-circuit_ac(stage(re, 150), 1e3).v['c'][0].real for re in res]
bias = circuit_dc(stage(220, 150))
gm = bias.current['Q1'] / Vt
for re, g in zip(res, G):
    print(f'Re = {re:5.0f} ohm: solver {g:6.1f},  formula (1) {gm*4.7e3/(1 + gm*re):6.1f}')
```

```text
Re =     0 ohm: solver  247.0,  formula (1)  247.0
Re =    47 ohm: solver   70.8,  formula (1)   71.2
Re =   100 ohm: solver   39.3,  formula (1)   39.5
Re =   220 ohm: solver   19.5,  formula (1)   19.7
Re =   470 ohm: solver    9.5,  formula (1)    9.6
```

### Over the spread of transistors

```python
betas = np.arange(100, 401, 50)
bare = np.array([-circuit_ac(stage(0.001, q), 1e3).v['c'][0].real for q in betas])
deg = np.array([-circuit_ac(stage(220, q), 1e3).v['c'][0].real for q in betas])
plt.figure()
plt.plot(betas, bare/bare[1], color=ORANGE, linewidth=2, label='bypassed')
plt.plot(betas, deg/deg[1], color=BLUE, linewidth=2, label='Re = 220 ohm')
plt.legend(loc='lower right'); plt.xlabel('beta'); plt.ylabel('gain relative to beta = 150'); plt.title('Degeneration steadies the gain')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

## Check

Formula (1) against the solver for every $R_e$; less spread with degeneration.

```python
for re, g in zip(res, G):
    assert abs(g / (gm*4.7e3/(1 + gm*re)) - 1) < 0.03, '(1)'
assert np.max(deg)/np.min(deg) < np.max(bare)/np.min(bare), 'steadier'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, approximately $R_C/R_e$: about 20 with 220 Ω, against about 250 without, and much steadier.

## Limits

- **Less gain**: two stages may be needed.
- **Less swing**, since part of the supply stands across the emitter.

## Exercises

1. Gain from (1) with $R_e = 1$ kΩ and large $g_m$?
2. $r_{ib}$ with $R_e = 220$ Ω, $\beta = 150$?
3. The improvement factor $1 + g_m R_e$ here?

### Solutions

```python
print(f'1.  about {4.7:.1f}')
print(f'2.  {(150/gm + 151*220)/1e3:.1f} kohm')
print(f'3.  {1 + gm*220:.1f}')
```

```text
1.  about 4.7
2.  36.1 kohm
3.  12.6
```

## Summary

- $A_v pprox -R_C/R_e$.
- Input resistance rises, gain spread falls.

**Next:** [chapter 7.4](../04-the-emitter-follower/lesson.m.md) takes the output from the emitter.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
