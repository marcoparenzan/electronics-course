# 1.8 Modified nodal analysis: our first simulator

**Question.** The gain of an amplifier can be 100 or 400, depending on the sample we bought. We add **one resistor** from the output back to the input. What gain do we get now? All the formulas of chapter 1.6 must be done again, unless a program does it for us. Let us write that program.

**You need:** [chapter 1.6](../06-linearity-superposition-controlled-sources/lesson.m.md) (controlled sources) and [chapter 1.7](../07-nodal-analysis/lesson.m.md) (stamps). **You get:** a simulator that reads any linear DC circuit from a few lines of text.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_s,\ R_s$ | source and its resistance | 10 mV, 10 kΩ |
| $R_i$ | input resistance of the amplifier | 100 kΩ |
| $A$ | gain, negative: the output goes down when the input goes up | −200, or −100, or −400 |
| $R_o$ | output resistance | 1 Ω |
| $R_L$ | load | 8 Ω |
| $R_f$ | the new resistor | 100 kΩ |
| `in`, `s`, `x`, `out` | names of the nodes; `0` is the ground | |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left V_s',
    'resistor 0,3 2.6,3 R_s',
    'wire 2.6,3 4.2,3',
    'resistor 4.2,3 4.2,0 @left R_i',
    'vcontrolled 7,3 7,0 @left A v_{in}',
    'resistor 7,3 9.4,3 R_o',
    'resistor 9.4,3 9.4,0 R_L',
    'wire 2.6,3 2.6,4.8',
    'resistor 2.6,4.8 9.4,4.8 R_f',
    'wire 9.4,4.8 9.4,3',
    'wire 0,0 4.2,0',
    'wire 4.2,0 7,0',
    'wire 7,0 9.4,0',
    'ground 4.2,0',
    'text 0,3.4 s',
    'text 4.4,3.35 in',
    'text 6.8,3.35 x',
    'text 9.9,3 out',
], 'An amplifier with a resistor from output to input')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### What an ideal voltage source needs

In chapter 1.7 each part told us its current when we knew the voltages. A voltage source cannot: it fixes $v_a - v_b = V$, and its current is whatever the rest asks. So we keep that current $j$ as one more **unknown**, and the law of the source as one more **equation**:

$$v_a - v_b = V \tag{1}$$

The current $j$ enters the source at $a$ and leaves at $b$, the passive convention. So it appears with $+1$ in the current law of $a$ and with $-1$ in that of $b$. The system becomes

$$\begin{bmatrix} \mathbf{G} & \mathbf{B} \\ \mathbf{C} & \mathbf{D} \end{bmatrix}
\begin{bmatrix} \mathbf{v} \\ \mathbf{j} \end{bmatrix} =
\begin{bmatrix} \mathbf{s} \\ \mathbf{e} \end{bmatrix} \tag{2}$$

This is **modified nodal analysis**. The unknowns are all the node voltages and only those currents that cannot be avoided.

### The stamps

Every part goes from node $a$, its $+$, to node $b$. For controlled sources, $c$ and $d$ are the nodes that control, and $j_c$ is the current that controls. The letters are those used by SPICE.

| Part | Law | Where it goes |
|---|---|---|
| R | $i = G(v_a - v_b)$ | $\pm G$ in rows $a,b$, columns $a,b$ |
| I | $i = I$ from $a$ to $b$ | right side: $-I$ in $a$, $+I$ in $b$ |
| V | $v_a - v_b = V$ | $\pm1$ in column $j$ and in row $j$; right side: $V$ |
| G | $i = g(v_c - v_d)$ | $\pm g$ in rows $a,b$, columns $c,d$ |
| E | $v_a - v_b = A(v_c - v_d)$ | as V, and $\mp A$ in row $j$, columns $c,d$ |
| F | $i = \beta\,j_c$ | $\pm\beta$ in rows $a,b$, column $j_c$ |
| H | $v_a - v_b = r\,j_c$ | as V, and $-r$ in row $j$, column $j_c$ |

V, E and H add a current to the unknowns. F and H are controlled by the current of one of these.

As chapter 1.6 announced, controlled sources go in the matrix and only I and V appear on the right.

## Compute

### Reading the text

One part per line: name, the two nodes, then what controls it if anything does, then the value. The first letter of the name says what the part is. Values can end with a letter, as in `10k` or `4.7meg`.

```python
import numpy as np
import matplotlib.pyplot as plt

def value(word):
    units = [('meg', 1e6), ('k', 1e3), ('m', 1e-3), ('u', 1e-6), ('n', 1e-9), ('p', 1e-12)]
    word, factor = word.lower(), 1
    for unit, power in units:
        if len(word) > len(unit) and word.endswith(unit):
            word, factor = word[:-len(unit)], power
            break
    try:
        return factor * float(word)
    except ValueError:
        raise ValueError(f'cannot read the value "{word}"')

def read_circuit(lines):
    parts = []
    for line in lines:
        w = line.split()
        parts.append({'name': w[0], 'kind': w[0][0].upper(), 'a': w[1], 'b': w[2],
                      'control': w[3:-1], 'value': value(w[-1])})
    return parts
```

### Writing and solving the system

Two passes. The first one gives a number to every node and to every current we must keep. The second one stamps. The ground has a row and a column like the others, the last ones, and we delete them at the end: no special cases.

```python
def simulate(lines):
    parts = read_circuit(lines)

    nodes, kept = [], []                                # first pass: names
    for p in parts:
        used = [p['a'], p['b']]
        if p['kind'] in 'EG':
            used += p['control']
        for name in used:
            if name != '0' and name not in nodes:
                nodes.append(name)
        if p['kind'] in 'VEH':
            kept.append(p['name'])
    n = len(nodes)
    ground = n + len(kept)                              # the last row and column

    row = {name: i for i, name in enumerate(nodes)}     # row of a node
    row['0'] = ground
    current_row = {name: n + i for i, name in enumerate(kept)}
    M = np.zeros((ground + 1, ground + 1))
    z = np.zeros(ground + 1)

    def stamp(rows, columns, x):                        # x [1 -1; -1 1]
        for i, si in zip(rows, (1, -1)):
            for j, sj in zip(columns, (1, -1)):
                M[i, j] += si * sj * x

    for p in parts:                                     # second pass: stamps
        x, kind = p['value'], p['kind']
        ab = [row[p['a']], row[p['b']]]
        if kind in 'VEH':
            j = current_row[p['name']]
            M[ab[0], j] += 1
            M[ab[1], j] -= 1
            M[j, ab[0]] += 1
            M[j, ab[1]] -= 1
        if kind in 'EG':
            cd = [row[p['control'][0]], row[p['control'][1]]]
        if kind in 'FH':
            jc = current_row[p['control'][0]]
        if kind == 'R':
            stamp(ab, ab, 1 / x)
        elif kind == 'G':
            stamp(ab, cd, x)
        elif kind == 'E':
            M[j, cd[0]] -= x
            M[j, cd[1]] += x
        elif kind == 'F':
            M[ab[0], jc] += x
            M[ab[1], jc] -= x
        elif kind == 'H':
            M[j, jc] -= x
        elif kind == 'I':
            z[ab[0]] -= x
            z[ab[1]] += x
        elif kind == 'V':
            z[j] = x
        else:
            raise ValueError(f"{p['name']}: unknown kind of part")

    M = M[:ground, :ground]                             # delete the ground
    z = z[:ground]
    if np.linalg.matrix_rank(M) < ground:
        raise ValueError('no unique solution: look for a node without a path to ground, or a loop of voltage sources')
    u = np.append(np.linalg.solve(M, z), 0)

    r = {'nodes': nodes, 'v': {name: float(u[row[name]]) for name in nodes},
         'names': [], 'voltage': {}, 'current': {}, 'power': {}}
    for p in parts:                                     # voltage and current of every part
        name, x, kind = p['name'], p['value'], p['kind']
        voltage = float(u[row[p['a']]] - u[row[p['b']]])
        if kind == 'R':
            current = voltage / x
        elif kind == 'I':
            current = x
        elif kind == 'G':
            current = x * float(u[row[p['control'][0]]] - u[row[p['control'][1]]])
        elif kind == 'F':
            current = x * float(u[current_row[p['control'][0]]])
        else:
            current = float(u[current_row[name]])
        r['names'].append(name)
        r['voltage'][name] = voltage
        r['current'][name] = current
        r['power'][name] = voltage * current            # absorbed, if positive
    return r

def report(r):
    for node in r['nodes']:
        print(f"node {node:<5} {r['v'][node]:12.6g} V")
    for name in r['names']:
        print(f"{name:<4} {r['voltage'][name]:12.4g} V {r['current'][name]:12.4g} A {r['power'][name]:12.4g} W")
```

That is the whole simulator. A first try with the divider of chapter 1.4, where we know that the answer is 1 V:

```python
report(simulate([
    'V1 top 0 12',
    'R1 top mid 10k',
    'R2 mid 0 10k',
    'RL mid 0 1k']))
```

```text
node top             12 V
node mid              1 V
V1             12 V      -0.0011 A      -0.0132 W
R1             11 V       0.0011 A       0.0121 W
R2              1 V       0.0001 A       0.0001 W
RL              1 V        0.001 A        0.001 W
```

The source has a negative current and a negative power: with the passive convention, it gives.

### The amplifier with the new resistor

```python
def amplifier(A, Rf=None):
    lines = ['Vs s 0 10m', 'Rs s in 10k', 'Ri in 0 100k', f'E1 x 0 in 0 {A}', 'Ro x out 1', 'RL out 0 8']
    if Rf is not None:
        lines.append(f'Rf out in {Rf}')
    return lines

def output_of(lines):
    return simulate(lines)['v']['out']

report(simulate(amplifier(-200, 100e3)))
```

```text
node s             0.01 V
node in     0.000526936 V
node x        -0.105387 V
node out     -0.0936768 V
Vs           0.01 V   -9.473e-07 A   -9.473e-09 W
Rs       0.009473 V    9.473e-07 A    8.974e-09 W
Ri      0.0005269 V    5.269e-09 A    2.777e-12 W
E1        -0.1054 V      0.01171 A    -0.001234 W
Ro       -0.01171 V     -0.01171 A    0.0001371 W
RL       -0.09368 V     -0.01171 A     0.001097 W
Rf        -0.0942 V    -9.42e-07 A    8.874e-08 W
```

```python
for A in [100, 200, 400]:
    print(f'A = -{A}:   without Rf {output_of(amplifier(-A))/10e-3:7.2f}    with Rf {output_of(amplifier(-A, 100e3))/10e-3:6.3f}')
```

```text
A = -100:   without Rf  -80.81    with Rf -8.811
A = -200:   without Rf -161.62    with Rf -9.368
A = -400:   without Rf -323.23    with Rf -9.674
```

Without $R_f$ the gain follows the sample: from −81 to −323, a factor of four. With $R_f$ it goes from −8.8 to −9.7. We gave away gain and received certainty. This exchange is called **feedback**, and part 9 is about it.

```python
sweep = [10, 20, 35] + list(range(50, 501, 25))
plain = np.array([-output_of(amplifier(-A)) / 10e-3 for A in sweep])
fed = np.array([-output_of(amplifier(-A, 100e3)) / 10e-3 for A in sweep])
middle = sweep.index(200)

BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
plt.plot(sweep, 100 * plain / plain[middle], color=ORANGE, linewidth=2, label='without the resistor')
plt.plot(sweep, 100 * fed / fed[middle], color=BLUE, linewidth=2, label='with the resistor')
plt.plot(200, 100, 'ko', markersize=6)
plt.legend(loc='upper left')
plt.xlabel('gain A of the sample (absolute value)'); plt.ylabel('gain of the circuit (% of that at 200)')
plt.title('One resistor against the spread of the gain')
plt.ylim(0, 260)
plt.show()
```

![Figure 2](lesson.py_images/cell-014-1.png)

## Check

A simulator is trusted only after it has reproduced what we know. Four tests.

**1. Known answers.** The car of chapter 1.3, the bridge of chapter 1.5, the microphones of chapter 1.6, the cube of chapter 1.7.

**2. The new circuit by hand.** The current law at `in` and at `out`:

$$\frac{v_{in} - V_s}{R_s} + \frac{v_{in}}{R_i} + \frac{v_{in} - v_{out}}{R_f} = 0, \qquad
\frac{v_{out} - A\,v_{in}}{R_o} + \frac{v_{out}}{R_L} + \frac{v_{out} - v_{in}}{R_f} = 0 \tag{3}$$

From the second one, with $G = 1/R$ for each resistor:

$$v_{out} = K\,v_{in}, \qquad K = \frac{A\,G_o + G_f}{G_o + G_L + G_f}$$

and from the first one

$$v_{out} = \frac{K\,G_s\,V_s}{G_s + G_i + (1-K)\,G_f} \tag{4}$$

**3. Power balance.** The sum of the powers absorbed by all the parts must be zero, in every circuit.

**4. All seven kinds of part**, F and H included, in a circuit small enough to solve in the head: 1 mA flows in a 1 kΩ resistor. F copies it three times into 2 kΩ. H turns it into a voltage with 4000 V/A. G takes 2 mA/V from the 1 V of the first resistor and sends it into 500 Ω.

```python
def checked(lines):
    r = simulate(lines)
    power = [r['power'][name] for name in r['names']]
    assert abs(sum(power)) <= 1e-9 * max(abs(p) for p in power), 'the powers do not add up to zero'     # test 3
    return r

def close_to(x, y):
    return abs(x - y) <= 1e-9 * abs(y)

# 1: the car with three lamps
r = checked(['V1 p 0 14', 'R1 p a 0.1', 'V2 q 0 12.6', 'R2 q a 0.05', 'R a 0 2'])
assert close_to(r['v']['a'], (14 / 0.1 + 12.6 / 0.05) / (1 / 0.1 + 1 / 0.05 + 1 / 2))

# 1: the bridge with a 1 kohm instrument, against Thevenin
r = checked(['V t 0 5', 'R1 t a 350', 'R2 a 0 351.4', 'R3 t b 350', 'R4 b 0 350', 'RL a b 1k'])
Vth = 5 * (351.4 / 701.4 - 1 / 2)
Rth = 350 * 351.4 / 701.4 + 175
assert close_to(r['current']['RL'], Vth / (Rth + 1000))

# 1: the two microphones
r = checked(['V1 m1 0 10m', 'R1 m1 i 10k', 'V2 m2 0 5m', 'R2 m2 i 10k', 'Ri i 0 100k', 'E x 0 i 0 200', 'Ro x o 1', 'RL o 0 8'])
vi = (10e-3 / 10e3 + 5e-3 / 10e3) / (2 / 10e3 + 1 / 100e3)
assert close_to(r['v']['o'], 200 * vi * 8 / 9)

# 1: the cube, fed by 1 A
edges = [(1, 2), (2, 3), (3, 4), (4, 1), (5, 6), (6, 0), (0, 8), (8, 5), (1, 5), (2, 6), (3, 0), (4, 8)]    # node 7 is the ground
lines = ['I 0 1 1'] + [f'R{k} {a} {b} 1k' for k, (a, b) in enumerate(edges, 1)]
assert close_to(checked(lines)['v']['1'], 5000 / 6)

# 2: the amplifier with feedback, against (4)
for A in [-100, -200, -400]:
    Gs, Gi, Gf, Go, GL = 1 / 10e3, 1 / 100e3, 1 / 100e3, 1, 1 / 8
    K = (A * Go + Gf) / (Go + GL + Gf)
    assert close_to(checked(amplifier(A, 100e3))['v']['out'], K * Gs * 10e-3 / (Gs + Gi + (1 - K) * Gf))

# 4: all the kinds of part; the current into the + of V1 is -1 mA
r = checked(['V1 a 0 1', 'R1 a 0 1k', 'F1 b 0 V1 3', 'R2 b 0 2k', 'H1 c 0 V1 4k', 'R3 c 0 1k', 'G1 0 d a 0 2m', 'R4 d 0 500'])
assert close_to(r['v']['b'], 6) and close_to(r['v']['c'], -4) and close_to(r['v']['d'], 1)
print('all checks passed')
```

```text
all checks passed
```

And when the circuit makes no sense, the program must say so instead of inventing numbers:

```python
nonsense = [['V1 a 0 5', 'R1 b c 1k'], ['V1 a 0 5', 'V2 a 0 6', 'R1 a 0 1k']]
for circuit in nonsense:
    try:
        simulate(circuit)
        stop = False
    except ValueError as problem:
        print(problem)
        stop = True
    assert stop, 'this circuit has no solution'
```

```text
no unique solution: look for a node without a path to ground, or a loop of voltage sources
no unique solution: look for a node without a path to ground, or a loop of voltage sources
```

### Answer

With $R_f$ the gain is about −9.4, and it stays between −8.8 and −9.7 while the gain of the sample changes by a factor of four. The limit, for an infinite $A$, is $-R_f/R_s = -10$: two resistors decide it, and resistors are parts we can trust (chapter 1.2). That is how operational amplifiers are used (chapter 10.1).

## Limits

- **Only linear parts.** No diode, no transistor. They come with Newton's method (chapter 5.3), and the matrix we built today will be solved again at every step.
- **Only constant values.** Capacitors and inductors will enter as resistors with a source, at each instant (chapter 2.7).
- **A solution is not a promise.** With $A = +200$ the simulator happily gives numbers for the same circuit, but a real one would run away to its limits. DC analysis does not know about stability (part 9).
- **The test with `rank` is simple, not cheap.** Professional programs watch the pivots during the elimination and say which node is guilty.

## Exercises

1. Break the edge 1-2 of the cube. The simulator must agree with exercise 2 of chapter 1.7.
2. What is the output resistance of our amplifier with $R_f$? Switch $V_s$ off, remove $R_L$, push 1 A into `out` and read the voltage. Compare with $R_o$.
3. A controlled current source with $g$ = 40 mA/V is controlled by the voltage at its own terminals. Confirm that it is a resistor of 25 Ω.

### Solutions

```python
# 1: without the first edge; lines[0] is the source, lines[1] the edge 1-2
r = checked([lines[0]] + lines[2:])
print(f"1.  {r['v']['1']:.1f} ohm")

# 2: 1 A from ground into out
r = checked(['Vs s 0 0', 'Rs s in 10k', 'Ri in 0 100k', 'E1 x 0 in 0 -200', 'Ro x out 1', 'Rf out in 100k', 'It 0 out 1'])
print(f"2.  {r['v']['out']:.3f} ohm instead of 1")

# 3: the same probe
r = checked(['G1 a 0 a 0 40m', 'It 0 a 1'])
print(f"3.  {r['v']['a']:.0f} ohm")
```

```text
1.  1100.0 ohm
2.  0.057 ohm instead of 1
3.  25 ohm
```

Exercise 2 is a surprise: feedback did not only fix the gain, it also made the output resistance about seventeen times smaller.

## Summary

- A voltage source adds one unknown, its current, and one equation, its voltage. That is all that "modified" means.
- Seven stamps describe every linear DC circuit.
- A simulator earns trust by reproducing known answers, and by balancing the power every time.

**End of part 1.** We can solve any circuit that does not change in time. Part 2 gives circuits a memory.

**Further reading** (not consulted while writing this lesson). Modified nodal analysis was published by C.-W. Ho, A. Ruehli and P. Brennan, *The modified nodal approach to network analysis*, IEEE Transactions on Circuits and Systems, 1975. The letters of the parts follow SPICE. The code is written for this lesson.
