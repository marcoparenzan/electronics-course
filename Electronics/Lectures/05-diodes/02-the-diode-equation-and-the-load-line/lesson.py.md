# 5.2 The diode equation and the load line

**Question.** A diode and a 1 kΩ resistor hang on 5 V. What current flows?

**You need:** [chapter 5.1](../01-semiconductors-and-the-pn-junction/lesson.m.md) and [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md). **You get:** the exponential law, the load line, and three ways to solve one circuit.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V, R$ | supply and resistor | 5 V, 1 kΩ |
| $I_S$ | saturation current | $10^{-14}$ A |
| $n$ | ideality factor | 1 |
| $V_t$ | thermal voltage | 25.85 mV |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left V',
    'resistor 0,3 3,3 R',
    'diode 3,3 3,0 D',
    'wire 3,0 0,0',
    'voltage 4.5,2.6 4.5,0.4 v',
], 'Source, resistor, diode')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### The diode

$$i = I_S\left(e^{v/(nV_t)} - 1\right) \tag{1}$$

Reverse: $i \approx -I_S$, practically nothing. Forward: every increase of $v$ by

$$\Delta v = nV_t \ln 10 \approx 60\ \text{mV (for } n = 1) \tag{2}$$

multiplies the current by ten.

### The resistor's side

$$i = \frac{V - v}{R} \tag{3}$$

This is a straight line in the $(v, i)$ plane, the **load line**: all that the rest of the circuit allows. The operating point is where it crosses (1). Because of Thevenin (chapter 1.5) any linear circuit reduces to such a line.

### Three solutions

1. **Constant drop**: $v = 0.7$ V, so $i = (V - 0.7)/R$.
2. **Iteration**: from (1), $v = nV_t \ln(i/I_S + 1)$; from (3), $i = (V-v)/R$. Alternate.
3. **Root finding**: solve $f(v) = I_S(e^{v/nV_t}-1) - (V-v)/R = 0$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.optimize import brentq

V, R, Is = 5, 1e3, 1e-14
Vt = 8.617333262e-5 * 300

def diode(v):
    return Is * (np.exp(v / Vt) - 1)

i1 = (V - 0.7) / R                              # constant drop
print(f'i1 = {i1:.5g} A')

v = 0.7
for k in range(1, 6):
    i = (V - v) / R
    v = Vt * np.log(i / Is + 1)
    print(f'iteration {k}: v = {v:.6f} V')

vq = brentq(lambda v: diode(v) - (V - v) / R, 0, 1)
iq = (V - vq) / R
print(f'operating point: {vq:.4f} V, {1000*iq:.4f} mA')
```

```text
i1 = 0.0043 A
iteration 1: v = 0.692499 V
iteration 2: v = 0.692544 V
iteration 3: v = 0.692544 V
iteration 4: v = 0.692544 V
iteration 5: v = 0.692544 V
operating point: 0.6925 V, 4.3075 mA
```

```python
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
u = np.linspace(0, 0.76, 500)
plt.figure()
plt.plot(u, 1000 * diode(u), color=BLUE, linewidth=2, label='diode')
plt.plot([0, 0.76], 1000 * (V - np.array([0, 0.76])) / R, color=ORANGE, linewidth=2, label='load line')
plt.plot(vq, 1000 * iq, 'ko')
plt.ylim(0, 8); plt.xlabel('diode voltage (V)'); plt.ylabel('current (mA)'); plt.title('The load line meets the diode')
plt.legend(loc='upper left')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

```python
u = np.linspace(0.4, 0.75, 200)
plt.figure()
plt.semilogy(u, diode(u), color=BLUE, linewidth=2)
plt.xlabel('diode voltage (V)'); plt.ylabel('current (A)'); plt.title('On a logarithmic axis the exponential is a straight line')
plt.show()
```

![Figure 3](lesson.py_images/cell-007-1.png)

## Check

The circuit solver, which knows the diode, must find the same point.

```python
from circuits import circuit_dc

r = circuit_dc(['V1 a 0 5', 'R1 a d 1k', 'D1 d 0'])
print(f"solver: {r.v['d']:.4f} V")
assert abs(r.v['d'] - vq) < 1e-6, 'solver'
assert abs(v - vq) < 1e-6, 'iteration'
assert abs(diode(vq + Vt * np.log(10)) / diode(vq) - 10) < 1e-6, '(2)'
print('all checks passed')
```

```text
solver: 0.6925 V
all checks passed
```

### Answer

4.31 mA, with 0.69 V on the diode. The crude guess of 0.7 V is within a quarter of a percent.

## Limits

- **$I_S$ grows fast with temperature**: at constant current the voltage falls about 2 mV per kelvin.
- **At large currents** the resistance of the silicon adds to the voltage.
- **The constant-drop model fails** at small supply voltages.

## Exercises

1. Current with $V = 1$ V, by root finding, against the constant-drop guess.
2. How much does $v$ change if the current doubles?
3. Two such diodes in series on 5 V and 1 kΩ: current?

### Solutions

```python
v1 = brentq(lambda v: diode(v) - (1 - v) / R, 0, 1)
print(f'1.  {1000*(1 - v1)/R:.3f} mA against {0.3:.3f} mA')
print(f'2.  {1000*Vt*np.log(2):.1f} mV')
v2 = brentq(lambda v: diode(v) - (V - 2 * v) / R, 0, 1)
print(f'3.  {1000*(V - 2*v2)/R:.3f} mA')
```

```text
1.  0.371 mA against 0.300 mA
2.  17.9 mV
3.  3.624 mA
```

## Summary

- $i = I_S(e^{v/nV_t}-1)$: 60 mV per decade.
- The load line is the rest of the circuit.
- Alternating between the two equations converges here.

**Next:** [chapter 5.3](../03-newtons-method/lesson.m.md) solves any circuit with diodes.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on diodes.
