# 8.1 Low-frequency response

**Question.** Why does the stage of chapter 7.2 lose the bass, and which capacitor is to blame?

**You need:** [chapter 7.2](../../07-one-transistor-amplifiers/02-common-emitter/lesson.m.md) and [chapter 4.6](../../04-poles-zeros-and-frequency-response/06-bode-plots-one-pole-one-zero/lesson.m.md). **You get:** each coupling and bypass capacitor as a pole, and how to size them.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_1, C_2$ | coupling | 10 µF, 1 µF |
| $C_E$ | bypass | 100 µF |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left v_s',
    'resistor 0,3 2,3 R_s',
    'capacitor 2,3 4,3 C_1',
    'resistor 4,3 4,0 R_{in}',
    'wire 0,0 4,0',
], 'Each coupling capacitor is a high-pass with the resistances around it')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

A capacitor in series with the signal makes a high-pass: zero at the origin, pole at

$$f_1 = \frac{1}{2\pi C_1 (R_s + R_{in})}, \qquad f_2 = \frac{1}{2\pi C_2 (R_C + R_L)} \tag{1}$$

The bypass capacitor sees the small resistance at the emitter, so it needs to be large:

$$f_{E} = \frac{1}{2\pi C_E\,R_e'}, \qquad R_e' = R_E \parallel \frac{r_\pi + R_s \parallel R_1 \parallel R_2}{\beta+1} \tag{2}$$

and it gives a zero at $1/(2\pi R_E C_E)$, where the gain stops falling. When one pole is far above the others, it sets the $-3$ dB point.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc, circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
def ce(C1, C2, CE):
    return ['V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', 'R4 e 0 1k', 'Q1 c b e npn bf=150', 'V2 s 0 ac(1,0)', 'R5 s x 600',
            f'C1 x b {C1:.9g}', f'C3 e 0 {CE:.9g}', f'C2 c o {C2:.9g}', 'R6 o 0 47k']

bias = circuit_dc(['V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', 'R4 e 0 1k', 'Q1 c b e npn bf=150'])
gm = bias.current['Q1'] / Vt
rpi = 150 / gm
Rin = 1 / (1/47e3 + 1/10e3 + 1/rpi)
Rsp = 1 / (1/600 + 1/47e3 + 1/10e3)
Re = 1 / (1/1e3 + 151/(rpi + Rsp))
C1, C2, CE = 10e-6, 1e-6, 100e-6
f1 = 1 / (2*np.pi*C1*(600 + Rin))
f2 = 1 / (2*np.pi*C2*(4.7e3 + 47e3))
fE = 1 / (2*np.pi*CE*Re)
print(f'Re seen by CE: {Re:.1f} ohm;  poles: C1 {f1:.0f} Hz, C2 {f2:.1f} Hz, CE {fE:.0f} Hz')
```

```text
Re seen by CE: 22.1 ohm;  poles: C1 6 Hz, C2 3.1 Hz, CE 72 Hz
```

```python
f = np.logspace(0, 4, 400)
a = circuit_ac(ce(C1, C2, CE), f)
G = np.abs(a.v['o'])
mid = circuit_ac(ce(1, 1, 1), 1e3)
Gm = abs(mid.v['o'][0])
fL = f[G > Gm/np.sqrt(2)][0]
print(f'midband gain {Gm:.0f}, -3 dB at {fL:.0f} Hz')
plt.figure()
plt.semilogx(f, 20*np.log10(G), color=BLUE, linewidth=2)
plt.semilogx([f[0], f[-1]], 20*np.log10(Gm/np.sqrt(2))*np.array([1, 1]), '--', color=ORANGE)
plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)'); plt.title('The bass is set by the bypass capacitor')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
midband gain 175, -3 dB at 77 Hz
```

### Sizing for 20 Hz

Give the dominant role to $C_E$, and put the coupling poles ten times lower.

```python
CE_new = 1 / (2*np.pi*20*Re)
C1_new = 1 / (2*np.pi*2*(600 + Rin))
C2_new = 1 / (2*np.pi*2*(4.7e3 + 47e3))
print(f'CE = {1e6*CE_new:.0f} uF, C1 = {1e6*C1_new:.0f} uF, C2 = {1e6*C2_new:.1f} uF')
b = circuit_ac(ce(C1_new, C2_new, CE_new), f)
H = np.abs(b.v['o'])
fL2 = f[H > Gm/np.sqrt(2)][0]
print(f'fL2 = {fL2:.4f}')
```

```text
CE = 360 uF, C1 = 29 uF, C2 = 1.5 uF
fL2 = 22.0475
```

## Check

The first corner is near the largest pole; the new values meet the specification.

```python
assert abs(fL/fE - 1) < 0.2, 'dominant pole'
assert fL2 > 18 and fL2 < 26, 'design'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The bypass capacitor: it sees only about 20 Ω. With 400 µF or so the stage reaches down to 20 Hz.

## Limits

- **Electrolytic capacitors** have wide tolerances and series resistance.
- **Poles interact** when they are close: (1) and (2) are then estimates.

## Exercises

1. Pole of a 100 nF coupling capacitor into 10 kΩ from a source of 1 kΩ?
2. Effect of doubling $C_E$ on $f_L$?
3. How can the bypass capacitor be avoided?

### Solutions

```python
print(f'1.  {1/(2*np.pi*100e-9*11e3):.0f} Hz')
print(f'2.  halves it: about {fL/2:.0f} Hz')
print('3.  accept degeneration (chapter 7.3), or bias with two supplies or a differential pair (8.7)')
```

```text
1.  145 Hz
2.  halves it: about 38 Hz
3.  accept degeneration (chapter 7.3), or bias with two supplies or a differential pair (8.7)
```

## Summary

- Series capacitors are high-pass poles.
- The bypass capacitor usually dominates.

**Next:** [chapter 8.2](../02-high-frequency-response/lesson.m.md): the other end.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics.
