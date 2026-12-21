# 1.5 Thévenin, Norton and maximum power

**Question.** A 9 V battery reads 9.40 V on a voltmeter, and 8.00 V with a 47 Ω resistor across it. Without opening it: what will it give to 10 Ω? And what is the most power that anything can take from it?

**You need:** [chapter 1.3](../03-kirchhoffs-two-laws/lesson.m.md) (circuits as linear systems) and [chapter 1.4](../04-series-parallel-voltage-divider/lesson.m.md) (the loaded divider). **You get:** a way to replace any linear circuit with two numbers.

## The circuit

On the left, whatever is in the box. On the right, what we claim it is.

| Symbol | Meaning | Unit |
|---|---|---|
| $v,\ i$ | voltage at the two terminals, current out of them | V, A |
| $V_{th}$ | Thévenin voltage | V |
| $R_{th}$ | Thévenin resistance | Ω |
| $I_N$ | Norton current | A |
| $R_L$ | load | Ω |

```python
from circuits import schematic

schematic([
    'box 0,3 0,0 box',
    'current 0,3 2,3 i',
    'resistor 2,3 2,0 @left R_L',
    'wire 0,0 2,0',
    'voltage 2.8,2.7 2.8,0.3 v',
    'text 4.2,1.5 =',
    'vsource 6.2,3 6.2,0 @left V_{th}',
    'resistor 6.2,3 8.4,3 R_{th}',
    'current 8.4,3 10,3 i',
    'resistor 10,3 10,0 @left R_L',
    'wire 6.2,0 10,0',
    'voltage 10.8,2.7 10.8,0.3 v',
], 'A box with two terminals and its equivalent')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### Why two numbers are enough

Take any circuit of resistors and sources, and bring out two terminals. Let the current $i$ leave them. Kirchhoff's laws and Ohm's law give a linear system for all the voltages and currents inside, as in chapter 1.3. The unknowns are a list $x$, and the known quantities are on the right:

$$M x = s + i\,t$$

Here $s$ contains the sources inside the box, and $t$ says in which equations the terminal current appears. If the system has one solution, it is

$$x = M^{-1}s + i\,M^{-1}t$$

So **every** quantity in the box is a constant plus another constant times $i$. The voltage at the terminals too:

$$v = V_{th} - R_{th}\,i \tag{1}$$

We gave names to the two constants. This is **Thévenin's theorem**: from outside, the box is one source with one resistor in series. Nothing we measure at the terminals can tell them apart.

### The three special points

- **Open circuit**, $i=0$: the voltmeter reads $v = V_{th}$.
- **Short circuit**, $v=0$: the current is $I_N = V_{th}/R_{th}$.
- **Sources off**, $s=0$: then $V_{th}=0$ and $v = -R_{th}\,i$. The box is a plain resistor $R_{th}$. A voltage source that is off is a wire; a current source that is off is an open gap.

Divide (1) by $R_{th}$ to get the same line seen from the other side, **Norton's theorem**: a current source with the resistor in parallel.

$$i = I_N - \frac{v}{R_{th}}, \qquad I_N = \frac{V_{th}}{R_{th}} \tag{2}$$

### Measuring the two numbers

Read the open voltage $V_{th}$, then the voltage $v_1$ with a known load $R_1$. The current is $v_1/R_1$, and (1) gives

$$R_{th} = \frac{V_{th} - v_1}{v_1/R_1} = R_1\left(\frac{V_{th}}{v_1} - 1\right) \tag{3}$$

### Maximum power

The power that leaves the terminals is $p = v\,i$. Put $i$ from (1):

$$p = \frac{v\,(V_{th} - v)}{R_{th}}$$

Complete the square:

$$p = \frac{1}{R_{th}}\left[\frac{V_{th}^2}{4} - \left(v - \frac{V_{th}}{2}\right)^2\right] \tag{4}$$

A square is never negative, so the best we can do is make it zero: $v = V_{th}/2$. The voltage is halved when the load equals the internal resistance:

$$R_L = R_{th}, \qquad p_{max} = \frac{V_{th}^2}{4R_{th}} \tag{5}$$

As a function of the load, with $v = V_{th} R_L/(R_{th}+R_L)$:

$$p = V_{th}^2\,\frac{R_L}{(R_{th}+R_L)^2} \tag{6}$$

The same current crosses $R_{th}$ and $R_L$. So the fraction of the energy that reaches the load is $\eta = R_L/(R_{th}+R_L)$: at maximum power, one half.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

Vth, v1, R1 = 9.40, 8.00, 47
Rth = R1 * (Vth / v1 - 1)                           # (3)
v10 = Vth * 10 / (Rth + 10)                         # volt on 10 ohm
pmax = Vth**2 / (4 * Rth)                           # (5), watt
print(f'Rth = {Rth:.4f} ohm, v10 = {v10:.4f} V, pmax = {pmax:.4f} W')
```

```text
Rth = 8.2250 ohm, v10 = 5.1578 V, pmax = 2.6857 W
```

```python
RL = np.linspace(0.2, 60, 600)
p = Vth**2 * RL / (Rth + RL)**2                     # (6)
eta = RL / (Rth + RL)

BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1)
plt.plot(RL, p, color=BLUE, linewidth=2)
plt.plot(Rth, pmax, 'ko', markersize=6)
plt.text(Rth + 3, pmax + 0.2, 'load equal to the internal resistance')
plt.xlim(0, 60); plt.ylim(0, 3.2); plt.ylabel('power to the load (W)'); plt.title('The same battery with different loads')
plt.subplot(2, 1, 2)
plt.plot(RL, 100 * eta, color=ORANGE, linewidth=2)
plt.xlim(0, 60); plt.ylim(0, 100); plt.ylabel('efficiency (%)'); plt.xlabel('load resistance (ohm)')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

The maximum is flat: a load twice too large or twice too small still gets 89% of it. The efficiency is not flat at all.

### A circuit that series and parallel cannot reduce

The bridge measures tiny changes of a resistor, for instance a strain gauge glued on a beam. Four resistors of 350 Ω; the beam bends and one becomes 351.4 Ω. The instrument sits between the two midpoints, so no two resistors are in series or in parallel.

```python
schematic([
    'vsource 0,4 0,0 @left V',
    'wire 0,4 2,4',
    'wire 2,4 6,4',
    'resistor 2,4 2,2 @left R_1',
    'resistor 2,2 2,0 @left R_2',
    'resistor 6,4 6,2 R_3',
    'resistor 6,2 6,0 R_4',
    'resistor 2,2 6,2 R_L',
    'wire 0,0 2,0',
    'wire 2,0 6,0',
], 'The bridge')
```

![Figure 3](lesson.py_images/cell-008-1.svg)

Remove the instrument. What is left is two dividers with no load, and the open voltage is their difference:

$$V_{th} = V\left(\frac{R_2}{R_1+R_2} - \frac{R_4}{R_3+R_4}\right) \tag{7}$$

Turn the supply off, that is, replace it with a wire. Now $R_1$ and $R_2$ join the same two nodes, and so do $R_3$ and $R_4$:

$$R_{th} = R_1 \parallel R_2 + R_3 \parallel R_4 \tag{8}$$

```python
def par(a, b):
    return a * b / (a + b)

V = 5
r = [350, 351.4, 350, 350]                                      # R1 .. R4; R2 is the gauge

Vb = V * (r[1] / (r[0] + r[1]) - r[3] / (r[2] + r[3]))          # (7)
Rb = par(r[0], r[1]) + par(r[2], r[3])                          # (8)
print(f'the bridge is a source of {1000*Vb:.3f} mV with {Rb:.1f} ohm in series')
```

```text
the bridge is a source of 4.990 mV with 350.3 ohm in series
```

## Check

**First check: the bridge by brute force.** Kirchhoff's laws give five equations for $i_1 \dots i_4$ and $i_L$: two nodes and three loops.

$$\begin{aligned}
i_1 - i_2 - i_L &= 0 \\
i_3 - i_4 + i_L &= 0 \\
R_1 i_1 + R_2 i_2 &= V \\
R_3 i_3 + R_4 i_4 &= V \\
R_1 i_1 + R_L i_L - R_3 i_3 &= 0
\end{aligned} \tag{9}$$

For every load the current must be $V_{th}/(R_{th}+R_L)$. We use random resistors, far from balance, to make the test hard.

**Second check:** no load in a long list takes more than (5).

```python
def bridge(V, r, RL):
    r1, r2, r3, r4 = float(r[0]), float(r[1]), float(r[2]), float(r[3])
    M = np.array([[1, -1, 0, 0, -1],
                  [0, 0, 1, -1, 1],
                  [r1, r2, 0, 0, 0],
                  [0, 0, r3, r4, 0],
                  [r1, 0, -r3, 0, RL]])                         # (9)
    return np.linalg.solve(M, np.array([0, 0, V, V, 0]))[4]

np.random.seed(1)
worst = 0
for trial in range(200):
    q = 10 + 990 * np.random.rand(4)
    vt = V * (q[1] / (q[0] + q[1]) - q[3] / (q[2] + q[3]))
    rt = par(q[0], q[1]) + par(q[2], q[3])
    for load in [0, 10, 100, 1e3, 1e4]:
        worst = max(worst, abs(bridge(V, q, load) - vt / (rt + load)) / (V / rt))
print(f'worst = {worst:.3e}')
assert worst < 1e-12, 'Thevenin and Kirchhoff disagree'

many = np.linspace(0.01, 1000, 100000)
power = Vth**2 * many / (Rth + many)**2
k = int(np.argmax(power))
assert power[k] <= pmax and power[k] > 0.99999 * pmax and abs(many[k] - Rth) < 0.02, 'maximum power'
print('all checks passed')
```

```text
worst = 3.257e-16
all checks passed
```

### Answer

The battery is a 9.40 V source with about 8.2 Ω inside. It gives 5.16 V to a 10 Ω load, and never more than 2.7 W to anything.

## Limits

- **The box must be linear.** A battery is so only roughly, and only for a short time: a large current makes $R_{th}$ grow and $V_{th}$ fall. A diode is not linear at all. Near a fixed working point it can be treated as if it were (chapter 5.6).
- **The equivalence holds outside only.** The bridge consumes power with nothing connected. Its equivalent consumes none. Never compute internal heating from $R_{th}$.
- **Do not measure $I_N$ with a real short.** On a car battery it is hundreds of ampere. Use (3).
- **Maximum power is rarely what we want.** Nobody runs a power station at 50% efficiency: there the load is kept much larger than $R_{th}$. We match loads when the signal is weak and precious, as with an antenna. A solar panel also has a load that takes the most power, but it is not a linear box, and finding that load is a subject of its own (chapter 16.5).

## Exercises

1. Find $V_{th}$ and $R_{th}$ of the divider of chapter 1.4: 12 V, two resistors of 10 kΩ. Check that 1 kΩ gets 1 V.
2. Reduce the alternator and the battery of chapter 1.3 (14 V with 0.1 Ω, 12.6 V with 0.05 Ω) to one source. Use Norton: sources in parallel add their currents. What is the voltage with three lamps, 2 Ω in all?
3. A charger gives 5.10 V with no load and 4.95 V at 2 A. Find $R_{th}$. Is it worth speaking of its maximum power?

### Solutions

```python
# 1
Vt, Rt = 12 * 10 / 20, par(10e3, 10e3)
print(f'1.  {Vt:g} V, {Rt:g} ohm, so {Vt*1e3/(Rt + 1e3):.2f} V on 1 kohm')

# 2: currents add, resistances go in parallel
In, Rt = 14 / 0.1 + 12.6 / 0.05, par(0.1, 0.05)
print(f'2.  {In*Rt:.3f} V with {Rt:.4f} ohm, so {In*Rt*2/(Rt + 2):.3f} V on the lamps')

# 3: equation (1)
Rt = (5.10 - 4.95) / 2
print(f'3.  {Rt:.3f} ohm; (5) gives {5.1**2/(4*Rt):.0f} W at {5.1/(2*Rt):.0f} A, but the charger switches off long before')
```

```text
1.  6 V, 5000 ohm, so 1.00 V on 1 kohm
2.  13.067 V with 0.0333 ohm, so 12.852 V on the lamps
3.  0.075 ohm; (5) gives 87 W at 34 A, but the charger switches off long before
```

## Summary

- From outside, every linear circuit with two terminals is $v = V_{th} - R_{th}\,i$: one voltage and one resistance, or one current and the same resistance.
- $V_{th}$ is the open voltage. $R_{th}$ is what remains with the sources off.
- A load takes the most power when $R_L = R_{th}$, and then half of the energy is lost inside.

**Next:** [chapter 1.6](../06-linearity-superposition-controlled-sources/lesson.m.md) uses linearity once more, and meets the component that makes amplifiers possible.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The measurements of the battery are made up for this lesson.
