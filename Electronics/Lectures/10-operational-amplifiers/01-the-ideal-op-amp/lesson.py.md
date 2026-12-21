# 10.1 The ideal op-amp

**Question.** With one integrated circuit and two resistors, how do we get an exact gain of −10 or +11?

**You need:** [chapter 9.1](../../09-feedback-and-stability/01-negative-feedback/lesson.m.md). **You get:** the two golden rules and the two basic amplifiers.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_1, R_2$ | | 1 kΩ, 10 kΩ |
| $A$ | open-loop gain | very large |

```python
from circuits import schematic

schematic([
    'vsource 0,2.5 0,0 @left v_{in}',
    'resistor 0,2.5 1.8,2.5 R_1',
    'wire 1.8,2.5 2.5,2.5',
    'wire 1.8,2.5 1.8,4',
    'resistor 1.8,4 5.5,4 R_2',
    'wire 5.5,4 5.5,2',
    'opamp 4,2',
    'wire 2.5,1.5 2.5,0',
    'wire 5.5,2 6.5,2',
    'wire 0,0 6.5,0',
], 'Inverting amplifier')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

An op-amp amplifies the difference of its inputs by a huge factor and draws practically no input current. With negative feedback and the output not saturated, two rules follow:

1. **The inputs are at the same voltage** (the virtual short): $v_+ - v_- = v_o/A \to 0$.
2. **No current enters the inputs.**

Inverting: the minus input is a virtual ground, so the current $v_{in}/R_1$ continues through $R_2$:

$$\frac{v_o}{v_{in}} = -\frac{R_2}{R_1}, \qquad R_{in} = R_1 \tag{1}$$

Non-inverting (signal on the plus input, $R_1$ to ground):

$$\frac{v_o}{v_{in}} = 1 + \frac{R_2}{R_1}, \qquad R_{in} \to \infty \tag{2}$$

With finite $A$ and $\beta = R_1/(R_1+R_2)$ both are multiplied by $A\beta/(1+A\beta)$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
A, R1, R2 = 1e5, 1e3, 10e3
beta = R1 / (R1 + R2)
inv = circuit_dc(['V1 i 0 1', 'R1 i m 1k', 'R2 m o 10k', 'E1 o 0 0 m 1e5'])
non = circuit_dc(['V1 i 0 1', 'R1 0 m 1k', 'R2 m o 10k', 'E1 o 0 i m 1e5'])
print(f"inverting: {inv.v['o']:.5f}  (virtual ground at {inv.v['m']:.1e} V)\nnon-inverting: {non.v['o']:.5f}")
```

```text
inverting: -9.99890  (virtual ground at 1.0e-04 V)
non-inverting: 10.99879
```

```python
A = np.logspace(1, 6, 200)
plt.figure()
plt.semilogx(A, -R2/R1*A*beta/(1 + A*beta), color=BLUE, linewidth=2)
plt.semilogx([10, 1e6], [-R2/R1, -R2/R1], '--', color=ORANGE)
plt.xlabel('open-loop gain'); plt.ylabel('gain'); plt.title('How large must A be?')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

## Check

The formulas with finite gain against the solver.

```python
A = 1e5
f = A*beta / (1 + A*beta)
assert abs(inv.v['o'] + R2/R1*f) < 1e-9, '(1)'
assert abs(non.v['o'] - (1 + R2/R1)*f) < 1e-9, '(2)'
assert abs(inv.current['V1'] + 1/R1) < 1e-6, 'input resistance'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Ten times the resistor ratio: inverting $-R_2/R_1$, non-inverting $1 + R_2/R_1$, both accurate to the accuracy of the resistors.

## Limits

- **The rules need negative feedback** and an output inside the supply rails.
- Real op-amps: offset, currents, speed (10.6, 10.7).

## Exercises

1. Resistors for a gain of +2?
2. $R_{in}$ of the inverting amplifier with gain −100 and $R_2 = 100$ kΩ?
3. A follower: what are $R_1$ and $R_2$?

### Solutions

```python
print(f'1.  equal resistors\n2.  {100/100:.0f} kohm\n3.  R1 open, R2 a wire: gain 1')
```

```text
1.  equal resistors
2.  1 kohm
3.  R1 open, R2 a wire: gain 1
```

## Summary

- Virtual short, no input current.
- $-R_2/R_1$ and $1 + R_2/R_1$.

**Next:** [chapter 10.2](../02-sum-difference-instrumentation/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
