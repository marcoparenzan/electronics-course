# 3.4 AC analysis

**Question.** A loudspeaker box has a woofer for low notes and a tweeter for high ones. A network of a coil and a capacitor sends each to the right place. At which frequency do they share equally?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) (impedance) and [chapter 1.7](../../01-circuits-constant-in-time/07-nodal-analysis/lesson.m.md) (nodal analysis). **You get:** simulator v3, which computes a circuit at every frequency.

## The circuit

A first-order crossover. The loudspeakers are taken as 8 Ω resistors, which they are only roughly.

| Symbol | Meaning | Value |
|---|---|---|
| $L$ | coil in series with the woofer | 1 mH |
| $C$ | capacitor in series with the tweeter | 15.6 µF |
| $R$ | each loudspeaker | 8 Ω |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left V',
    'wire 0,3 3,3',
    'inductor 3,3 6,3 L',
    'resistor 6,3 6,0 woofer',
    'capacitor 3,3 3,1.5 @left C',
    'resistor 3,1.5 3,0 @left tweeter',
    'wire 6,0 0,0',
], 'A two-way crossover')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### The complex system

For each frequency the nodal equations of chapter 1.7 are written with admittances:

$$Y_R = \frac1R, \qquad Y_C = j\omega C, \qquad Y_L = \frac{1}{j\omega L}$$

A branch of admittance $Y$ stamps the four numbers $\pm Y$. A voltage source adds its current as an unknown, as in chapter 1.8. The result is $\mathbf{M}(\omega)\,\mathbf{u} = \mathbf{z}$, a complex linear system to be solved once per frequency.

### The inductor as an unknown current

$Y_L$ is infinite at $\omega = 0$. As in the transient, keep the inductor's current as an unknown: the row reads $v_a - v_b - j\omega L\,i = 0$. It works also at DC.

### The crossover by hand

Each path is a divider. For the woofer and tweeter:

$$H_w = \frac{R}{R + j\omega L} = \frac{1}{1 + j\omega L/R}, \qquad H_t = \frac{R}{R + 1/(j\omega C)} = \frac{j\omega RC}{1 + j\omega RC} \tag{1}$$

The two powers are equal when $\lvert H_w\rvert = \lvert H_t\rvert$. With $\omega_L = R/L$ and $\omega_C = 1/(RC)$, choose $\omega_L = \omega_C = \omega_x$. Then

$$\lvert H_w\rvert^2 = \lvert H_t\rvert^2 = \tfrac12 \quad\text{at}\quad \omega = \omega_x = \frac{R}{L} = \frac{1}{RC} \tag{2}$$

and $C = L/R^2$.

## Compute

### The simulator

The same parts as in chapter 1.8, with `C` and `L`; the output is a matrix of node voltages, one column per frequency.

```python
import numpy as np
import matplotlib.pyplot as plt

def ac_solve(lines, f):
    f = np.atleast_1d(f)
    parts, nodes, kept = [], [], []
    for line in lines:
        w = line.split()
        p = {'name': w[0], 'kind': w[0][0].upper(), 'a': w[1], 'b': w[2], 'value': float(w[3])}
        parts.append(p)
        for name in (p['a'], p['b']):
            if name != '0' and name not in nodes:
                nodes.append(name)
        if p['kind'] in 'VL':
            kept.append(p['name'])
    nn = len(nodes)
    size = nn + len(kept)
    row = {name: i for i, name in enumerate(nodes)}
    row['0'] = size
    extra = {name: nn + i for i, name in enumerate(kept)}
    result = np.zeros((nn, len(f)), dtype=complex)
    for q in range(len(f)):
        w = 2 * np.pi * float(f[q])
        M = np.zeros((size + 1, size + 1), dtype=complex)
        z = np.zeros(size + 1, dtype=complex)
        for p in parts:
            a, b, x = row[p['a']], row[p['b']], p['value']
            if p['kind'] in 'RC':
                y = 1 / x if p['kind'] == 'R' else 1j * w * x
                M[a, a] += y
                M[b, b] += y
                M[a, b] -= y
                M[b, a] -= y
            else:
                j = extra[p['name']]
                M[a, j] += 1
                M[b, j] -= 1
                M[j, a] += 1
                M[j, b] -= 1
                if p['kind'] == 'L':
                    M[j, j] = -1j * w * x
                else:
                    z[j] = x
        u = np.linalg.solve(M[:size, :size], z[:size])
        result[:, q] = u[:nn]
    return {'f': f, 'nodes': nodes, 'v': {name: result[row[name]] for name in nodes}}
```

```python
R, L = 8, 1e-3
C = L / R**2
fx = R / (2 * np.pi * L)                        # (2), Hz
print(f'C = {C:.5g} F, fx = {fx:.5g} Hz')
box = ['V1 in 0 1', 'L1 in w 1e-3', 'Rw w 0 8', f'C1 in t {C:.10g}', 'Rt t 0 8']
f = np.logspace(np.log10(20), np.log10(20000), 301)
r = ac_solve(box, f)
woofer = r['v']['w']
tweeter = r['v']['t']
```

```text
C = 1.5625e-05 F, fx = 1273.2 Hz
```

```python
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure(figsize=(6.2, 5.6))
plt.subplot(2, 1, 1)
plt.semilogx(f, np.abs(woofer), color=BLUE, linewidth=2, label='woofer')
plt.semilogx(f, np.abs(tweeter), color=ORANGE, linewidth=2, label='tweeter')
plt.semilogx([fx, fx], [0, 1], 'k:')
plt.legend(); plt.ylabel('amplitude (V)'); plt.title('The crossover, 1 V in')
plt.subplot(2, 1, 2)
plt.semilogx(f, np.angle(woofer) * 180 / np.pi, color=BLUE, linewidth=2)
plt.semilogx(f, np.angle(tweeter) * 180 / np.pi, color=ORANGE, linewidth=2)
plt.ylabel('phase (degrees)'); plt.xlabel('frequency (Hz)')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

## Check

**First:** formulas (1). **Second:** the library `circuit_ac`. **Third:** the two halves split the power of the input evenly at $f_x$.

```python
from circuits import circuit_ac

w = 2 * np.pi * f
Hw = 1 / (1 + 1j * w * L / R)
Ht = 1j * w * R * C / (1 + 1j * w * R * C)
assert np.max(np.abs(woofer - Hw)) < 1e-12 and np.max(np.abs(tweeter - Ht)) < 1e-12, 'formulas'

lib = circuit_ac(['V1 in 0 1', 'L1 in w 1m', 'R1 w 0 8', f'C1 in t {C:.10g}', 'R2 t 0 8'], f)
assert np.max(np.abs(lib.v['w'] - woofer)) < 1e-12, 'library'

atx = ac_solve(box, fx)
a, b = abs(atx['v']['w'][0]), abs(atx['v']['t'][0])
assert abs(a - 1 / np.sqrt(2)) < 1e-9 and abs(b - 1 / np.sqrt(2)) < 1e-9, 'half power'
print('all checks passed')
```

```text
all checks passed
```

### Answer

At 1273 Hz, where each loudspeaker gets half of the power. Below it the woofer dominates, above it the tweeter.

Note a pleasant accident of this network: the two voltages add back to the input, $H_w + H_t = 1$, although 90 degrees apart at the crossover.

## Limits

- **A loudspeaker is not a resistor**: its impedance changes with frequency (chapter 14.5).
- **One coil and one capacitor give a gentle slope**; steeper ones use more parts (chapter 11.2).
- **A solver for one frequency at a time** is simple and exact; only linear circuits (chapter 5.3 does otherwise).

## Exercises

1. Which $L$ and $C$ put the crossover at 3 kHz with 8 Ω?
2. Verify that $H_w + H_t = 1$ at 500 Hz.
3. What is the input impedance of the box at the crossover?

### Solutions

```python
print(f'1.  L = {1000*8/(2*np.pi*3000):.3f} mH, C = {1e6/(2*np.pi*3000*8):.2f} uF')
q = ac_solve(box, 500)
print(f"2.  |Hw + Ht - 1| = {abs(q['v']['w'][0] + q['v']['t'][0] - 1):.1e}")
s = 1j * 2 * np.pi * fx
Zin = 1 / (1 / (8 + s * L) + 1 / (8 + 1 / (s * C)))
print(f'3.  {abs(Zin):.2f} ohm at {np.angle(Zin)*180/np.pi:.1f} degrees: the same resistance at all frequencies')
```

```text
1.  L = 0.424 mH, C = 6.63 uF
2.  |Hw + Ht - 1| = 0.0e+00
3.  8.00 ohm at 0.0 degrees: the same resistance at all frequencies
```

## Summary

- AC analysis is nodal analysis with complex admittances, once per frequency.
- A crossover splits the spectrum between two dividers.
- The library's `circuit_ac` does the same.

**Next:** [chapter 3.5](../05-power-in-ac/lesson.m.md) counts the energy, when voltage and current are not in step.

**Further reading** (not consulted while writing this lesson). The method is that of the SPICE family of simulators. The loudspeaker values are round numbers chosen for this lesson.
