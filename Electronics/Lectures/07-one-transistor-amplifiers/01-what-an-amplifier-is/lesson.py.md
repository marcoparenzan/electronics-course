# 7.1 What an amplifier is

**Question.** An amplifier with a gain of 100 is placed between a microphone of 10 kΩ and a load of 8 Ω. Why does almost nothing come out?

**You need:** [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md) and [chapter 1.6](../../01-circuits-constant-in-time/06-linearity-superposition-controlled-sources/lesson.m.md). **You get:** gain, input and output resistance, and the four kinds of amplifier.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A$ | unloaded voltage gain | 100 |
| $R_{in}, R_{out}$ | the amplifier's resistances | 10 kΩ, 1 kΩ |
| $R_s, R_L$ | source and load | 10 kΩ, 8 Ω |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left v_s',
    'resistor 0,3 3,3 R_s',
    'resistor 3,3 3,0 R_{in}',
    'vcontrolled 6,3 6,0 @left A v_i',
    'resistor 6,3 9,3 R_{out}',
    'resistor 9,3 9,0 R_L',
    'wire 0,0 9,0',
], 'A voltage amplifier seen from outside')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Three numbers describe an amplifier from outside: what it presents to the source, what it computes, and what it presents to the load. Two dividers appear:

$$\frac{v_o}{v_s} = \frac{R_{in}}{R_{in}+R_s}\; A\; \frac{R_L}{R_L + R_{out}} \tag{1}$$

| Kind | Input | Output | Ideal $R_{in}$ | Ideal $R_{out}$ |
|---|---|---|---|---|
| voltage | V | V | ∞ | 0 |
| current | I | I | 0 | ∞ |
| transconductance | V | I | ∞ | ∞ |
| transresistance | I | V | 0 | 0 |

A **buffer** has $A \approx 1$, large $R_{in}$ and small $R_{out}$: no voltage gain, but power gain.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
A, Ri, Ro, Rs = 100, 10e3, 1e3, 10e3

def gain(RL):
    return Ri / (Ri + Rs) * A * RL / (RL + Ro)

print(f'into 8 ohm: {gain(8):.3f};  into 10 kohm: {gain(10e3):.1f}')
```

```text
into 8 ohm: 0.397;  into 10 kohm: 45.5
```

```python
RL = np.logspace(0, 6, 300)
plt.figure()
plt.semilogx(RL, gain(RL), color=BLUE, linewidth=2)
plt.xlabel('load resistance (ohm)'); plt.ylabel('overall gain'); plt.title('The gain you get depends on the load')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

### With a buffer after it

A follower with a large input resistance and 0.1 Ω of output resistance.

```python
with_buffer = gain(1e6) * 8 / (8 + 0.1)
power_gain = (with_buffer**2 / 8) / (1 / (Rs + Ri))
print(f'with_buffer = {with_buffer:.4f}')
print(f'power_gain = {power_gain:.4e}')
```

```text
with_buffer = 49.3334
power_gain = 6.0845e+06
```

## Check

Formula (1) against the circuit solver, with the controlled source `E`.

```python
r = circuit_dc(['V1 s 0 1', 'R1 s i 10k', 'R2 i 0 10k', 'E1 x 0 i 0 100', 'R3 x o 1k', 'R4 o 0 8'])
assert abs(r.v['o'] - gain(8)) < 1e-12, '(1)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The two dividers: half the signal is lost at the input and 992 parts in 1000 at the output, leaving a gain of 0.4. A buffer restores it.

## Limits

- **Resistances become impedances** at high frequency.
- **The model is linear**: real amplifiers clip and distort (chapters 7.2, 7.7).

## Exercises

1. Gain with $R_L = R_{out}$ and a voltage source of zero resistance?
2. Which load takes the most power?
3. $R_{in}$ needed to lose under 1% of a 10 kΩ source?

### Solutions

```python
print(f'1.  {A/2:g}')
print(f'2.  RL = Rout = {Ro:g} ohm (maximum power transfer)')
print(f'3.  {99*Rs/1e3:.0f} kohm')
```

```text
1.  50
2.  RL = Rout = 1000 ohm (maximum power transfer)
3.  990 kohm
```

## Summary

- Gain alone says little: $R_{in}$ and $R_{out}$ decide what is left.
- Buffers trade voltage gain for drive.

**Next:** [chapter 7.2](../02-common-emitter/lesson.m.md) builds a real one.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
