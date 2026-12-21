# 2.7 Capacitors and inductors as companion models

**Question.** The simulator of chapter 1.8 solves circuits of resistors and sources. How do we teach it capacitors and inductors with almost no new code?

**You need:** [chapter 1.8](../../01-circuits-constant-in-time/08-modified-nodal-analysis/lesson.m.md) (modified nodal analysis) and [chapter 2.6](../06-integrating-in-time/lesson.m.md) (the trapezoidal rule). **You get:** simulator v2, which computes transients.

## The circuit

The test circuit is a series RLC with the step of chapter 2.5.

| Symbol | Meaning |
|---|---|
| $h$ | time step |
| $v_n,\ i_n$ | voltage and current of a part at step $n$ |
| $G_c,\ I_c$ | conductance and source that replace a capacitor |
| $R_c,\ E_c$ | resistance and source that replace an inductor |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left V',
    'resistor 0,3 2,3 R',
    'inductor 2,3 4,3 L',
    'capacitor 4,3 4,0 C',
    'wire 4,0 0,0',
], 'The test circuit')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

```python
schematic([
    'resistor 0,3 0,0 @left G_c',
    'wire 0,3 2,3',
    'isource 2,0 2,3 I_c',
    'wire 2,0 0,0',
    'current 0,4 0,3 i',
], 'The companion of a capacitor')
```

![Figure 2](lesson.py_images/cell-003-1.svg)

## Equations

### The capacitor at one step

Apply the trapezoidal rule to $i = C\,dv/dt$ between steps $n$ and $n+1$:

$$v_{n+1} - v_n = \frac{h}{2C}\,(i_n + i_{n+1})$$

Solve for the new current:

$$i_{n+1} = \underbrace{\frac{2C}{h}}_{G_c}\,v_{n+1} - \underbrace{\left(\frac{2C}{h}\,v_n + i_n\right)}_{I_c} \tag{1}$$

At step $n+1$ this is a **resistor in parallel with a current source**, and the source holds only old values: the memory of the capacitor. This is its **companion model**.

### The inductor

The same on $v = L\,di/dt$:

$$v_{n+1} = \underbrace{\frac{2L}{h}}_{R_c}\,i_{n+1} - \underbrace{\left(\frac{2L}{h}\,i_n + v_n\right)}_{E_c} \tag{2}$$

A resistor in series with a voltage source. We keep the current as an unknown, as for a voltage source, so the row reads $v_a - v_b - R_c\,i = -E_c$.

### The algorithm

1. Build the matrix **once**: the conductances of the resistors and of the capacitors, $-R_c$ in the rows of the inductors.
2. At each step fill the right side from the sources and from $I_c$, $E_c$.
3. Solve; compute the currents of the capacitors from (1); go on.

Nothing else is needed. The part of chapter 1.8 that stamps is unchanged.

### The start

Formulas (1) and (2) need $v_n$ **and** $i_n$, so before the first step we need both for every part, just after the sources have jumped. A capacitor still has its voltage (here zero) and an inductor its current (zero); the rest is not zero. In our test circuit the inductor carries no current, so it has all the 5 V across it at $0^+$. Forget this, and the whole simulation is slightly wrong.

A simple way to find the state at $0^+$: take **one backward Euler step a million times shorter** than the others, $h_0$. In so short a time capacitors and inductors have no time to change, and everything else takes its value. Backward Euler replaces a capacitor by $G = C/h_0$ with the source $G\,v_{old}$, and an inductor by $R = L/h_0$ with $E = R\,i_{old}$; here the old values are zero.

## Compute

### The simulator

The netlist is as in chapter 1.8, with two new letters. A source value written `step` jumps from 0 to that value at time 0.

```python
import numpy as np
import matplotlib.pyplot as plt

def transient(lines, h, tend):
    parts, nodes, kept = [], [], []
    for line in lines:
        w = line.split()
        p = {'name': w[0], 'kind': w[0][0].upper(), 'a': w[1], 'b': w[2], 'value': float(w[3].replace('u', 'e-6'))}
        parts.append(p)
        for name in (p['a'], p['b']):
            if name != '0' and name not in nodes:
                nodes.append(name)
        if p['kind'] in 'VL':
            kept.append(p['name'])
    nn = len(nodes)
    size = nn + len(kept)
    row = {name: i for i, name in enumerate(nodes)}
    row['0'] = size                                             # the ground: last row and column
    extra = {name: nn + i for i, name in enumerate(kept)}

    def conductance(M, p, g):
        a, b = row[p['a']], row[p['b']]
        M[a, a] += g
        M[b, b] += g
        M[a, b] -= g
        M[b, a] -= g

    M = np.zeros((size + 1, size + 1))                          # the matrix, built once
    for p in parts:
        x = p['value']
        if p['kind'] == 'R':
            conductance(M, p, 1 / x)
        elif p['kind'] == 'C':
            conductance(M, p, 2 * x / h)                        # (1)
        else:
            j, a, b = extra[p['name']], row[p['a']], row[p['b']]
            M[a, j] += 1
            M[b, j] -= 1
            M[j, a] += 1
            M[j, b] -= 1
            if p['kind'] == 'L':
                M[j, j] = -2 * x / h                            # (2)
    K = np.linalg.inv(M[:size, :size])

    h0 = h * 1e-6                                               # one tiny backward Euler step
    M0 = M.copy()
    z = np.zeros(size + 1)
    for p in parts:
        x = p['value']
        if p['kind'] == 'C':
            conductance(M0, p, x / h0 - 2 * x / h)
        if p['kind'] == 'L':
            j = extra[p['name']]
            M0[j, j] = -x / h0
        if p['kind'] == 'V':
            z[extra[p['name']]] = x
    u0 = np.append(np.linalg.solve(M0[:size, :size], z[:size]), 0)

    N = round(tend / h)
    v, i = [0.0] * len(parts), [0.0] * len(parts)               # state of every part at 0+
    for k, p in enumerate(parts):
        x = p['value']
        v[k] = float(u0[row[p['a']]] - u0[row[p['b']]])
        if p['kind'] == 'R':
            i[k] = v[k] / x
        elif p['kind'] == 'C':
            i[k] = x / h0 * v[k]
        else:
            i[k] = float(u0[extra[p['name']]])
    history = np.zeros((nn, N + 1))
    history[:, 0] = u0[:nn]
    for step in range(1, N + 1):
        z = np.zeros(size + 1)
        for k, p in enumerate(parts):
            x = p['value']
            if p['kind'] == 'V':
                z[extra[p['name']]] = x
            elif p['kind'] == 'C':
                source = 2 * x / h * v[k] + i[k]                # (1)
                z[row[p['a']]] += source
                z[row[p['b']]] -= source
            elif p['kind'] == 'L':
                z[extra[p['name']]] = -(2 * x / h * i[k] + v[k])        # (2)
        u = (K @ z[:size]).tolist() + [0.0]
        for k, p in enumerate(parts):
            x = p['value']
            vnew = u[row[p['a']]] - u[row[p['b']]]
            if p['kind'] == 'R':
                i[k] = vnew / x
            elif p['kind'] == 'C':
                i[k] = 2 * x / h * (vnew - v[k]) - i[k]         # (1)
            else:
                i[k] = u[extra[p['name']]]
            v[k] = vnew
        history[:, step] = u[:nn]
    return {'t': np.arange(N + 1) * h, 'nodes': nodes, 'v': {name: history[row[name]] for name in nodes}}
```

```python
circuit = ['V1 a 0 5', 'R1 a b 0.3', 'L1 b c 1e-6', 'C1 c 0 10e-6']
r = transient(circuit, 1e-7, 60e-6)
out = r['v']['c']

plt.figure()
plt.plot(1e6 * r['t'], out, color=(0.165, 0.471, 0.839), linewidth=2)
plt.plot([0, 60], [5, 5], 'k:')
plt.xlabel('time (us)'); plt.ylabel('voltage on the capacitor (V)'); plt.title('Simulator v2: series RLC')
plt.show()
```

![Figure 3](lesson.py_images/cell-007-1.png)

## Check

A step of 0.1 µs against a period of about 20 µs. Three tests.

**1. The formula** of chapter 2.5. **2. The library** `circuit_tran`, written separately from the same method: the two must agree closely: they differ only in how they find the state at $0^+$. **3. Order:** halving the step must divide the error by four.

```python
from circuits import circuit_tran

w0 = 1 / np.sqrt(1e-6 * 10e-6)
z = 0.3 / 2 * np.sqrt(10e-6 / 1e-6)
wd = w0 * np.sqrt(1 - z**2)

def exact(t):
    return 5 * (1 - np.exp(-z * w0 * t) * (np.cos(wd * t) + z / np.sqrt(1 - z**2) * np.sin(wd * t)))

lib = circuit_tran(['V1 a 0 step(0,5,0)', 'R1 a b 0.3', 'L1 b c 1u', 'C1 c 0 10u'], 1e-7, 60e-6)
other = lib.v['c']
print(f'difference from the library: {np.max(np.abs(out - other)):.1e} V')
assert np.max(np.abs(out - other)) < 1e-5, 'our simulator and the library differ'

err = np.zeros(3)
for k, step in enumerate([2e-7, 1e-7, 5e-8]):
    s = transient(circuit, step, 60e-6)
    err[k] = np.max(np.abs(s['v']['c'] - exact(s['t'])))
print('err =', err)
ratios = err[:2] / err[1:]
print('ratios =', ratios)
assert np.all(np.abs(ratios - 4) < 0.3), 'order two'
print('all checks passed')
```

```text
difference from the library: 8.9e-08 V
err = [1.14682971e-03 2.86644057e-04 7.16377563e-05]
ratios = [4.00088431 4.00129864]
all checks passed
```

### Answer

Replace each capacitor and inductor by a resistor and a source that depend on the step and on the past. The resistor goes in the matrix, the source on the right side. Fifty lines, and the simulator follows the ringing circuit to within a millivolt.

### A circuit we could not solve by hand

Three RC sections in a row, the start of a filter, excited by a step. The library takes `pulse` and `sin` sources as well.

```python
ladder = circuit_tran(['V1 in 0 pulse(0,5,0,5m,10m)', 'R1 in a 1k', 'C1 a 0 100n', 'R2 a b 10k', 'C2 b 0 100n',
                       'R3 b c 100k', 'C3 c 0 100n'], 20e-6, 30e-3)
colors = [(0.6, 0.6, 0.6), (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0, 0, 0)]
plt.figure()
for name, color, label in zip(['in', 'a', 'b', 'c'], colors, ['input', 'after 1st', 'after 2nd', 'after 3rd']):
    plt.plot(1000 * ladder.t, ladder.v[name], color=color, linewidth=1.5, label=label)
plt.legend()
plt.xlabel('time (ms)'); plt.ylabel('voltage (V)'); plt.title('A square wave through three RC sections')
plt.show()
```

![Figure 4](lesson.py_images/cell-011-1.png)

Each section slows the signal down more. Which frequencies survive is the subject of part 4.

## Limits

- **The matrix depends on the step.** Changing it means factoring again.
- **Only linear parts.** Diodes need an iteration at every step (chapter 5.3).
- **The trapezoidal rule rings on jumps** (chapter 2.6). The library offers `'euler'` for comparison.
- **Sources jump between samples**: the edge of a pulse is placed on the grid of the step.

## Exercises

1. Compute $G_c$ for 1 µF with a step of 1 µs.
2. Simulate an RL circuit, 5 V, 100 Ω, 10 mH, and compare the current at 100 µs with the formula of chapter 2.4. Use the library.
3. Add a second capacitor in parallel with the first in the test circuit and check that the ringing slows down.

### Solutions

```python
print(f'1.  {2*1e-6/1e-6:g} S')
s = circuit_tran(['V1 a 0 step(0,5,0)', 'R1 a b 100', 'L1 b 0 10m'], 1e-6, 100e-6)
print(f"2.  {1000*s.current['L1'][-1]:.4f} mA, formula {1000*0.05*(1 - np.exp(-1)):.4f} mA")
two = transient(circuit + ['C2 c 0 10e-6'], 1e-7, 60e-6)
v2 = two['v']['c']
a, b = int(np.argmax(out)), int(np.argmax(v2))
print(f"3.  first peak at {1e6*two['t'][b]:.1f} us instead of {1e6*r['t'][a]:.1f} us")
```

```text
1.  2 S
2.  31.6062 mA, formula 31.6060 mA
3.  first peak at 18.9 us instead of 11.3 us
```

## Summary

- One trapezoidal step turns C into a conductance with a current source, and L into a resistance with a voltage source.
- The matrix is built once; only the right side changes.
- The suite's `circuit_tran` does the same and gives the same numbers.

**End of part 2.** Part 3 treats sine waves, where all of this becomes algebra with complex numbers.

**Further reading** (not consulted while writing this lesson). Companion models are the method of the SPICE family of simulators; the derivation and code are written for this lesson.
