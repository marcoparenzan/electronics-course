# 6.9 Transistors in the simulator

**Question.** What must we add to the Newton solver of chapter 5.3 for a transistor?

**You need:** [chapter 5.3](../../05-diodes/03-newtons-method/lesson.m.md) and [chapter 6.1](../01-the-bipolar-transistor/lesson.m.md). **You get:** **simulator v5**: a three-terminal stamp, and the curves of 6.2 and 6.6 reproduced.

## The circuit

| Symbol | Meaning |
|---|---|
| $\mathbf i(\mathbf v)$ | currents into the three terminals |
| $\mathbf J$ | 3×3 Jacobian $\partial \mathbf i/\partial \mathbf v$ |

```python
from circuits import schematic

schematic([
    'vsource 0,4.5 0,0 @left V_{CC}',
    'wire 0,4.5 5,4.5',
    'resistor 3,4.5 3,2 @left R_B',
    'wire 3,2 4,2',
    'npn 5,2',
    'resistor 5,4.5 5,3 R_C',
    'wire 5,1 5,0',
    'wire 0,0 5,0',
], 'The test circuit')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

A nonlinear device with terminals $c, b, e$ gives currents $\mathbf i(\mathbf v)$. Near the guess $\mathbf v_k$:

$$\mathbf i \approx \mathbf J\,\mathbf v + (\mathbf i(\mathbf v_k) - \mathbf J\,\mathbf v_k) \tag{1}$$

Add $\mathbf J$ to the matrix in the rows and columns of the three nodes, and subtract the constant part from the right side. A diode is the 2×2 case. Each column and each row of $\mathbf J$ adds to zero: currents add to zero, and only voltage differences matter.

The Jacobian can be obtained numerically, which needs no derivative by hand:

$$J_{mn} \approx \frac{i_m(\mathbf v + h\,\mathbf e_n) - i_m(\mathbf v - h\,\mathbf e_n)}{2h} \tag{2}$$

## Compute

The transistor and its limiting on the base-emitter voltage.

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
def bjt(v, Vt):                                         # v = [vc, vb, ve]
    f = 1e-14 * (np.exp((v[1] - v[2]) / Vt) - 1)
    r = 1e-14 * (np.exp((v[1] - v[0]) / Vt) - 1)
    ic = f - 2 * r
    ib = f / 100 + r
    return np.array([ic, ib, -ic - ib])

def jac(fun, v):
    h = 1e-6
    J = np.zeros((3, 3))
    for n in range(3):
        e = np.zeros(3)
        e[n] = h
        J[:, n] = (fun(v + e) - fun(v - e)) / (2 * h)
    return J

def newton5(G, b, nodes, dev):                          # nodes are numbered from 1, 0 is ground
    u = np.zeros(len(b))
    for it in range(1, 501):
        v = np.array([float(u[n - 1]) if n > 0 else 0.0 for n in nodes])
        J = jac(dev, v)
        I = dev(v) - J @ v                              # the constant part of (1)
        M, r = G.copy(), b.copy()
        for m in range(3):
            if nodes[m] == 0:
                continue
            r[nodes[m] - 1] -= I[m]
            for n in range(3):
                if nodes[n] > 0:
                    M[nodes[m] - 1, nodes[n] - 1] += J[m, n]
        step = np.linalg.solve(M, r) - u
        c, base = nodes[0] - 1, nodes[1] - 1
        dvb = abs(step[base]) if nodes[1] > 0 else 0
        if nodes[0] > 0 and nodes[1] > 0:
            wanted = u[base] + step[base] - u[c] - step[c]              # base-collector voltage
            if wanted > 0.3:
                dvb = max(dvb, abs(step[base] - step[c]))
        u = u + step * min(1, 0.1 / max(dvb, 1e-12))    # shorten the whole step: junctions move at most 0.1 V
        if np.max(np.abs(step)) < 1e-9:
            return u, it
    raise RuntimeError('newton5 does not converge')

# nodes: 1 supply, 2 base, 3 collector; unknown 4 is the source current. Start the sources at full value.
RB, RC = 1e6, 4.7e3
G = np.array([[1 / RB + 1 / RC, -1 / RB, -1 / RC, 1],
              [-1 / RB, 1 / RB, 0, 0],
              [-1 / RC, 0, 1 / RC, 0],
              [1, 0, 0, 0]])
b = np.array([0.0, 0, 0, 10])
```

```python
u, it = newton5(G, b, [3, 2, 0], lambda v: bjt(v, Vt))
print(f'base {u[1]:.4f} V, collector {u[2]:.4f} V after {it} iterations')
```

```text
base 0.6530 V, collector 5.6069 V after 14 iterations
```

### The output curves of chapter 6.2 again

```python
vce = np.linspace(0, 8, 81)
plt.figure()
for ib in np.arange(10, 51, 10) * 1e-6:
    ic = np.zeros(len(vce))
    for j in range(len(vce)):
        r = circuit_dc([f'I1 0 b {ib:.12g}', f'V1 c 0 {vce[j]:.12g}', 'Q1 c b 0 npn va=80'])
        ic[j] = r.current['Q1']
    plt.plot(vce, 1e3 * ic, color=BLUE, linewidth=1.5)
plt.xlabel('collector-emitter voltage (V)'); plt.ylabel('collector current (mA)'); plt.title('The library solver: curves with Early effect')
plt.show()
```

![Figure 2](lesson.py_images/cell-009-1.png)

## Check

The library solver on the same circuit; the Jacobian rows and columns add to zero.

```python
r = circuit_dc(['V1 s 0 10', 'R1 s b 1meg', 'R2 s c 4.7k', 'Q1 c b 0 npn bf=100 br=1'])
assert abs(r.v['b'] - u[1]) < 1e-6 and abs(r.v['c'] - u[2]) < 1e-5, 'library'
J = jac(lambda v: bjt(v, Vt), np.array([5, 0.65, 0]))
assert np.max(np.abs(np.sum(J, axis=0))) < 1e-6 and np.max(np.abs(np.sum(J, axis=1))) < 1e-6, 'sums'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A function for the three currents, their Jacobian, and the same loop. Limiting is what needs care; a MOSFET needs only another function.

## Limits

- **Numerical derivatives** cost more evaluations and lose a few digits.
- **Real simulators** have far richer device models (charges, temperature, breakdown).

## Exercises

1. $g_m$ read from the Jacobian at 0.65 V.
2. Replace the function with a MOSFET square law: what changes elsewhere?
3. How many iterations if the base resistor is 100 kΩ?

### Solutions

```python
print(f'1.  {1e3*J[0, 1]:.2f} mA/V')
print('2.  only the function: the gate current is zero')
G2 = G.copy()
G2[0, 0] = 1 / 1e5 + 1 / RC
G2[0, 1] = -1 / 1e5
G2[1, 0] = -1 / 1e5
G2[1, 1] = 1 / 1e5
u2, n2 = newton5(G2, b, [3, 2, 0], lambda v: bjt(v, Vt))
print(f'3.  {n2} iterations, collector {u2[2]:.3f} V (saturated)')
r = circuit_dc(['V1 s 0 10', 'R1 s b 100k', 'R2 s c 4.7k', 'Q1 c b 0 npn bf=100 br=1'])
assert abs(r.v['c'] - u2[2]) < 1e-5, 'saturated solution'
```

```text
1.  32.14 mA/V
2.  only the function: the gate current is zero
3.  19 iterations, collector 0.089 V (saturated)
```

## Summary

- A device is a current function plus its Jacobian.
- The simulator of part 1, with a loop around it, now handles transistors.

**End of part 6.** Part 7 builds amplifiers.

**Further reading** (not consulted while writing this lesson). Texts on circuit simulation.
