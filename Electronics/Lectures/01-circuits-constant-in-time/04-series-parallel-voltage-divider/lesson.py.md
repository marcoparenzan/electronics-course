# 1.4 Series, parallel and the voltage divider

**Question.** Two equal resistors of 10 kΩ turn 12 V into 6 V. We connect a small radio that needs 6 V and behaves like 1 kΩ. The 6 V become 1 V. Why, and can better resistors save the idea?

**You need:** [chapter 1.2](../02-resistance-and-real-resistors/lesson.m.md) (Ohm's law) and [chapter 1.3](../03-kirchhoffs-two-laws/lesson.m.md) (Kirchhoff's laws). **You get:** two rules that shrink circuits, and the reason why every output must be judged together with its load.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply | 12 V |
| $R_1,\ R_2$ | the divider | 10 kΩ each |
| $R_L$ | the load: whatever we connect | 1 kΩ |
| $v$ | output voltage | unknown |
| $v_0$ | output voltage with no load | unknown |

```python
from circuits import schematic

schematic([
    'vsource 0,4 0,0 @left V',
    'wire 0,4 3,4',
    'resistor 3,4 3,2 @left R_1',
    'resistor 3,2 3,0 @left R_2',
    'wire 3,2 5,2',
    'switch 5,2 6.5,2',
    'resistor 6.5,2 6.5,0 R_L',
    'wire 0,0 3,0',
    'wire 3,0 6.5,0',
    'voltage 4.2,1.8 4.2,0.2 v',
], 'A voltage divider and its load')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### Series: one current

Two resistors are in **series** when the same current must cross both. The voltage law adds their voltages:

$$v = R_1 i + R_2 i = (R_1 + R_2)\,i \quad\Rightarrow\quad R_s = R_1 + R_2 \tag{1}$$

### Parallel: one voltage

Two resistors are in **parallel** when they join the same two nodes. The current law adds their currents:

$$i = \frac{v}{R_1} + \frac{v}{R_2} \quad\Rightarrow\quad \frac{1}{R_p} = \frac{1}{R_1} + \frac{1}{R_2}, \qquad R_p = \frac{R_1 R_2}{R_1 + R_2} \tag{2}$$

We write it $R_1 \parallel R_2$. Two facts are worth remembering. The result is always smaller than the smaller of the two, because a second path can only help the current. And two equal resistors give half of one.

### The divider with no load

The current in both resistors is $V/(R_1+R_2)$, so

$$v_0 = V\,\frac{R_2}{R_1 + R_2} \tag{3}$$

Only the **ratio** of the resistors counts. This is why dividers look so easy.

### The divider with a load

With $R_L$ connected, $R_1$ carries more current than $R_2$: they are no longer in series. But $R_2$ and $R_L$ are in parallel, so (3) holds with $R_2 \parallel R_L$ in place of $R_2$:

$$v = V\,\frac{R_2 \parallel R_L}{R_1 + R_2 \parallel R_L} \tag{4}$$

Correct, but it hides the reason. Expand the parallel:

$$v = V\,\frac{R_2 R_L}{R_1 R_2 + R_1 R_L + R_2 R_L}$$

Divide above and below by $R_1 + R_2$, and recognise $v_0$ and $R_1 \parallel R_2$:

$$v = v_0\,\frac{R_L}{R_L + R_p}, \qquad R_p = R_1 \parallel R_2 \tag{5}$$

Read it slowly. The divider behaves like a source of $v_0$ **with a resistance $R_p$ in series**. That resistance and the load form a second divider. If the load is much larger than $R_p$, almost nothing changes. If it is smaller, the output collapses.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

def par(a, b):
    return a * b / (a + b)                          # (2)

V, R1, R2, RL = 12, 10e3, 10e3, 1e3
v0 = V * R2 / (R1 + R2)                             # (3)
Rp = par(R1, R2)
v = v0 * RL / (RL + Rp)                             # (5)
print(f'v0 = {v0:g} V, Rp = {Rp:g} ohm, v = {v:.4f} V')
```

```text
v0 = 6 V, Rp = 5000 ohm, v = 1.0000 V
```

The radio has 1 kΩ, the divider shows 5 kΩ: five sixths of the 6 V are lost inside.

### Better resistors?

Accept a relative drop $d$, for instance 5%. From (5), $R_L/(R_L+R_p) = 1-d$, so

$$R_p = R_L\,\frac{d}{1-d} \tag{6}$$

With $R_1 = R_2$, each must be $2R_p$. What does it cost? The supply gives $V$ times the current in $R_1$, and only $v^2/R_L$ reaches the load. The **efficiency** $\eta$ is their ratio:

$$\eta = \frac{v^2/R_L}{V\,(V-v)/R_1} \tag{7}$$

```python
for d in [0.20, 0.05, 0.01]:
    Rp = RL * d / (1 - d)                           # (6)
    R = 2 * Rp
    v = v0 * (1 - d)
    p_supply = V * (V - v) / R
    p_load = v**2 / RL
    print(f'drop {100*d:2.0f}%: R1 = R2 = {R:5.1f} ohm, supply {1000*p_supply:6.1f} mW, '
          f'load {1000*p_load:4.1f} mW, efficiency {100*p_load/p_supply:4.1f}%')
```

```text
drop 20%: R1 = R2 = 500.0 ohm, supply  172.8 mW, load 23.0 mW, efficiency 13.3%
drop  5%: R1 = R2 = 105.3 ohm, supply  718.2 mW, load 32.5 mW, efficiency  4.5%
drop  1%: R1 = R2 =  20.2 ohm, supply 3599.6 mW, load 35.3 mW, efficiency  1.0%
```

It works, at an absurd price. To keep the voltage within 5% we burn 95% of the energy, and the waste goes on when the radio is off.

The trade does not depend on our values. Write $x = R_L/R_p$ and keep $R_1 = R_2$. Both the voltage and the efficiency become functions of $x$ only:

$$\frac{v}{v_0} = \frac{x}{1+x}, \qquad \eta = \frac{x}{(1+x)(2+x)} \tag{8}$$

The second comes from (7), with $V = 2v_0$ and $R_1 = 2R_p$.

```python
x = np.linspace(0, 25, 501)
ratio = x / (1 + x)                                 # (8)
eta = x / ((1 + x) * (2 + x))

BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1)
plt.plot(x, 100 * ratio, color=BLUE, linewidth=2)
plt.plot(0.2, 100 * 0.2 / 1.2, 'ko', markersize=6)
plt.text(0.9, 15, 'our radio')
plt.ylim(0, 100); plt.ylabel('voltage kept (%)'); plt.title('What a divider gives to its load')
plt.subplot(2, 1, 2)
plt.plot(x, 100 * eta, color=ORANGE, linewidth=2)
plt.ylim(0, 20); plt.ylabel('efficiency (%)'); plt.xlabel('load resistance, divided by that of R1 and R2 in parallel')
plt.show()

k = int(np.argmax(eta))
print(f'best efficiency {100*eta[k]:.1f}% at x = {x[k]:.2f}, where the voltage is down to {100*ratio[k]:.0f}%')
```

![Figure 2](lesson.py_images/cell-009-1.png)

```text
best efficiency 17.2% at x = 1.40, where the voltage is down to 58%
```

Even at its best, this divider delivers about one sixth of the energy it takes, and there the voltage has already lost 40%.

## Check

**First check: Kirchhoff without shortcuts.** The unknowns are the currents $i_1, i_2, i_L$. One node and two loops give

$$\begin{bmatrix} 1 & -1 & -1 \\ R_1 & R_2 & 0 \\ 0 & R_2 & -R_L \end{bmatrix}
\begin{bmatrix} i_1 \\ i_2 \\ i_L \end{bmatrix} =
\begin{bmatrix} 0 \\ V \\ 0 \end{bmatrix} \tag{9}$$

We compare $R_L i_L$ with (4) and (5) on a thousand random circuits. One circuit could agree by luck.

**Second check:** the efficiency (8) against the powers computed from the currents of (9), with $R_1 = R_2$.

```python
np.random.seed(1)
worst = 0
for trial in range(1000):
    r = 10 ** (1 + 5 * np.random.rand(3))                       # from 10 ohm to 1 Mohm
    r1, r2, r3 = float(r[0]), float(r[1]), float(r[2])
    i = np.linalg.solve(np.array([[1, -1, -1], [r1, r2, 0], [0, r2, -r3]]), np.array([0, V, 0]))     # (9)
    exact = r3 * i[2]
    four = V * par(r2, r3) / (r1 + par(r2, r3))                 # (4)
    five = V * r2 / (r1 + r2) * r3 / (r3 + par(r1, r2))         # (5)
    worst = max(worst, abs(four / exact - 1), abs(five / exact - 1))
print(f'worst = {worst:.3e}')
assert worst < 1e-8, 'the shortcuts disagree with Kirchhoff'

for xk in [0.2, 1, 5, 20]:
    r, rl = 2e3, xk * 2e3 / 2
    i = np.linalg.solve(np.array([[1, -1, -1], [r, r, 0], [0, r, -rl]]), np.array([0, V, 0]))
    assert abs(rl * i[2]**2 / (V * i[0]) - xk / ((1 + xk) * (2 + xk))) < 1e-12, 'efficiency'
print('all checks passed')
```

```text
worst = 6.661e-16
all checks passed
```

### Answer

The divider has an internal resistance of 5 kΩ, and the radio puts 1 kΩ after it: five sixths of the voltage stay inside. Smaller resistors cure the voltage and waste the energy. **A divider is for signals, not for power.** To feed a radio we need a regulator (chapter 5.7).

As a signal tool it is everywhere: volume controls, sensors, the input of a voltmeter. There the load is often an amplifier input of a megohm or more, and $v/v_0$ is close to 1.

## Limits

- **Not every circuit is made of series and parallel.** Five resistors in a bridge have no two in series and no two in parallel. Chapter 1.5 opens that case, chapter 1.7 solves all of them.
- **Tolerances pass to the output.** With 1% resistors and a ratio of one half, the output can be wrong by up to 1%.
- **Voltmeters are loads too.** A typical digital one has 10 MΩ. See exercise 1.
- **Very large resistors** pick up noise and suffer from leakage on dirty boards.

## Exercises

1. Two resistors of 1 MΩ divide 12 V. What does a voltmeter of 10 MΩ read?
2. Find the resistance between the ends of this network: 100 Ω in series with the parallel of 220 Ω and a branch of two 330 Ω in series.
3. A temperature sensor has 10 kΩ at 25 °C and 4 kΩ at 50 °C. It is the $R_2$ of a divider fed with 5 V, with $R_1$ = 10 kΩ. What are the two output voltages? What changes if the next stage has 100 kΩ?

### Solutions

```python
# 1: equation (5)
print(f'1.  {6 * 10e6/(10e6 + par(1e6, 1e6)):.2f} V instead of 6 V')

# 2: from the inside out
print(f'2.  {100 + par(220, 330 + 330):.0f} ohm')

# 3: equations (3) and (4)
sensor = np.array([10e3, 4e3])
unloaded = 5 * sensor / (10e3 + sensor)
print(f'3.  no load:   {unloaded[0]:.3f} V at 25 C,  {unloaded[1]:.3f} V at 50 C')
loaded = par(sensor, 100e3)
result = 5 * loaded / (10e3 + loaded)
print(f'    100 kohm:  {result[0]:.3f} V at 25 C,  {result[1]:.3f} V at 50 C')
```

```text
1.  5.71 V instead of 6 V
2.  265 ohm
3.  no load:   2.500 V at 25 C,  1.429 V at 50 C
    100 kohm:  2.381 V at 25 C,  1.389 V at 50 C
```

## Summary

- Same current: resistances add. Same voltage: conductances add.
- A divider gives $v_0 = V R_2/(R_1+R_2)$ only when nothing is connected to it.
- Seen from its output, it is a source $v_0$ with the resistance $R_1 \parallel R_2$ in series. The load decides the rest.

**Next:** [chapter 1.5](../05-thevenin-norton-maximum-power/lesson.m.md) shows that this was no coincidence: every linear circuit looks like that.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The radio and the temperature sensor are made up for this lesson.
