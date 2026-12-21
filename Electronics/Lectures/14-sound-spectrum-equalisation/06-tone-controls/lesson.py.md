# 14.6 Tone controls

**Question.** How can one potentiometer boost or cut the bass and leave the rest alone?

**You need:** [chapter 10.3](../../10-operational-amplifiers/03-integrator-and-differentiator/lesson.m.md) and [chapter 4.7](../../04-poles-zeros-and-frequency-response/07-bode-plots-putting-the-pieces-together/lesson.m.md). **You get:** the Baxandall circuit solved for every knob position.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| bass | pot, end resistors, capacitors | 100 kΩ, 10 kΩ, 47 nF |
| treble | pot, capacitors, wiper resistor | 100 kΩ, 3.3 nF, 3.3 kΩ |
| $x$ | knob position | 0.02 to 0.98 |

```python
from circuits import schematic

schematic([
    'terminal 0,3 @left in',
    'box 0,3 3,3 Z_1',
    'wire 3,3 4,3',
    'wire 4,3 4,4.5',
    'box 4,4.5 7,4.5 Z_2',
    'wire 7,4.5 7,2.5',
    'opamp 5.5,2.5',
    'wire 4,2 4,1',
    'ground 4,1',
    'wire 7,2.5 9,2.5',
    'terminal 9,2.5 @right out',
], 'Inverting amplifier whose two impedances move with the knob')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The network is placed between input and output, with the wipers to the virtual ground. The potentiometer divides itself between $Z_1$ and $Z_2$, so that

$$H(j\omega) = -\frac{Z_2(x)}{Z_1(x)}, \qquad Z_1(x) = Z_2(1-x) \tag{1}$$

Two consequences: with the knob in the middle $|H| = 1$, and turning by the same amount on the other side gives the exact inverse,

$$H(x)\,H(1-x) = 1 \tag{2}$$

For the **bass**, capacitors across the two halves of the pot short it at high frequency, so it acts only at low ones. For the **treble**, series capacitors open the branch at low frequency. (With both networks on the same amplifier (2) holds when both knobs are mirrored together.)

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
def net(x, y):
    return ['V1 i 0 ac(1,0)',
            'R1 i a 10k', f'R2 a w {100e3*x:.9g}', f'R3 w b {100e3*(1-x):.9g}', 'R4 b o 10k', 'C1 a w 47n', 'C2 w b 47n', 'R5 w m 10k',
            'C3 i c 3.3n', f'R6 c v {100e3*y:.9g}', f'R7 v d {100e3*(1-y):.9g}', 'C4 d o 3.3n', 'R8 v m 3.3k',
            'E1 o 0 0 m 1e7']

f = np.logspace(1, np.log10(20000), 300)

def resp(net, x, y, f):
    return circuit_ac(net(x, y), f).v['o']
```

```python
knob = [0.02, 0.25, 0.5, 0.75, 0.98]
plt.figure(figsize=(6.2, 5.6))
plt.subplot(2, 1, 1)
for k in knob:
    plt.semilogx(f, 20*np.log10(np.abs(resp(net, k, 0.5, f))), color=BLUE, linewidth=1.5)
plt.ylabel('bass (dB)'); plt.title('Five positions of each knob')
plt.subplot(2, 1, 2)
for k in knob:
    plt.semilogx(f, 20*np.log10(np.abs(resp(net, 0.5, k, f))), color=ORANGE, linewidth=1.5)
plt.ylabel('treble (dB)'); plt.xlabel('frequency (Hz)')
plt.show()

def gain_dB(x, y, frequency):
    return 20*np.log10(np.abs(resp(net, x, y, frequency)[0]))

bassRange = gain_dB(0.02, 0.5, 20)
print(f'bassRange = {bassRange:.4f}')
trebleRange = gain_dB(0.5, 0.02, 18000)
print(f'trebleRange = {trebleRange:.4f}')
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
bassRange = 17.5360
trebleRange = 14.1220
```

## Check

The middle position is flat, mirrored positions are inverses, and each control leaves the other end of the band almost alone.

```python
assert np.max(np.abs(np.abs(resp(net, 0.5, 0.5, f)) - 1)) < 1e-3, 'flat'
assert np.max(np.abs(resp(net, 0.2, 0.7, f)*resp(net, 0.8, 0.3, f) - 1)) < 1e-3, '(2)'
assert abs(bassRange) > 12 and abs(trebleRange) > 10, 'range'
assert abs(gain_dB(0.02, 0.5, 18000)) < 3 and abs(gain_dB(0.5, 0.02, 20)) < 3, 'independent'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The capacitors make the pot matter only in one part of the band, and the symmetry of the circuit makes boost and cut mirror images.

## Limits

- **The two controls interact** a little around 1 kHz.
- Pots with logarithmic or linear tracks change the feel, not the curves.

## Exercises

1. Gain at mid-knob?
2. Response at $x = 0.3$ knowing that at 0.7?
3. Why is it called active?

### Solutions

```python
print('1.  -1: unity, inverted')
print('2.  its reciprocal')
print('3.  the network is in the feedback of an amplifier: it can boost, not only cut')
```

```text
1.  -1: unity, inverted
2.  its reciprocal
3.  the network is in the feedback of an amplifier: it can boost, not only cut
```

## Summary

- Symmetric network in feedback: symmetric boost and cut.

**Next:** [chapter 14.7](../07-digital-filters/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
