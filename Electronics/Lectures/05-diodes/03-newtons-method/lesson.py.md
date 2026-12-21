# 5.3 Newton's method

**Question.** The nodal equations of chapter 1.8 were linear. With diodes they are not. How does a simulator solve them, and why does it sometimes fail?

**You need:** [chapter 5.2](../02-the-diode-equation-and-the-load-line/lesson.m.md) and [chapter 1.8](../../01-circuits-constant-in-time/08-modified-nodal-analysis/lesson.m.md). **You get:** Newton's method, the companion model of a diode, voltage limiting, and **simulator v4**.

## The circuit

| Symbol | Meaning |
|---|---|
| $v_k$ | voltage guess at iteration $k$ |
| $g_k, I_k$ | companion conductance and source |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left V',
    'resistor 0,3 3,3 R_1',
    'diode 3,3 3,0 D_1',
    'resistor 3,3 6,3 R_2',
    'diode 6,3 6,0 D_2',
    'wire 0,0 6,0',
], 'Two diodes, two resistors')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### Newton

To solve $f(v) = 0$, replace $f$ near the guess $v_k$ by its tangent and solve that:

$$v_{k+1} = v_k - \frac{f(v_k)}{f'(v_k)} \tag{1}$$

Close to the solution the number of correct digits **doubles** at each step.

### For a circuit: the companion model

The tangent of the diode law at $v_k$ is a straight line

$$i \approx g_k v + I_k, \qquad g_k = \frac{I_S}{V_t}e^{v_k/V_t}, \qquad I_k = i(v_k) - g_k v_k \tag{2}$$

that is, a **conductance with a current source**. Stamp them into the matrix, solve the linear circuit, take the new voltages, repeat. Newton's method on a circuit is a sequence of ordinary nodal analyses.

### Why it fails

The exponential is very asymmetric. From $v = 0$ the tangent is nearly flat, so the first step jumps to almost the whole supply voltage, where the current is astronomically large. Coming back takes about $V_t$ per step.

### Limiting

Simulators do not trust a large step upwards: above the knee they move along the logarithm instead,

$$v_{new} = v_k + V_t\ln\!\left(1 + \frac{v_{wanted}-v_k}{V_t}\right) \tag{3}$$

## Compute

First one diode, with and without (3).

```python
import numpy as np
import matplotlib.pyplot as plt

V, R, Is = 5, 1e3, 1e-14
Vt = 8.617333262e-5 * 300

def f(v):
    return Is * (np.exp(v / Vt) - 1) - (V - v) / R

def df(v):
    return Is / Vt * np.exp(v / Vt) + 1 / R

critical = Vt * np.log(Vt / (np.sqrt(2) * Is))

def limit(wanted, old, Vt, critical):
    if wanted > critical and abs(wanted - old) > 2 * Vt:
        if old > 0:
            return old + Vt * np.log(max(1 + (wanted - old) / Vt, 1e-9))
        return Vt * np.log(wanted / Vt)
    return wanted

v, plain = 0.0, []
for k in range(300):
    step = f(v) / df(v)
    v = v - step
    plain.append(v)
    if abs(step) < 1e-9:
        break
v, limited = 0.0, []
for k in range(300):
    new = limit(v - f(v) / df(v), v, Vt, critical)
    step = new - v
    v = new
    limited.append(v)
    if abs(step) < 1e-9:
        break
print(f'plain Newton: {len(plain)} iterations;  with limiting: {len(limited)}')
```

```text
plain Newton: 173 iterations;  with limiting: 12
```

```python
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
plt.plot(np.arange(1, len(plain) + 1), plain, color=ORANGE, linewidth=2, label='plain')
plt.plot(np.arange(1, len(limited) + 1), limited, 'o-', color=BLUE, linewidth=2, label='limited')
plt.legend(loc='upper right'); plt.xlabel('iteration'); plt.ylabel('diode voltage (V)'); plt.title('The same equation, two behaviours')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

### Simulator v4

Unknowns: node voltages and source currents. `G` and `b` hold the linear parts; each row of `D` is a diode, anode and cathode node (0 is ground).

```python
def newton4(G, b, D, Is, Vt):
    critical = Vt * np.log(Vt / (np.sqrt(2) * Is))
    u = np.zeros(len(b))
    vd = [0.0] * len(D)
    history = []
    for it in range(100):
        M, r = G.copy(), b.copy()
        for k, (anode, cathode) in enumerate(D):                # stamp the companions (2)
            g = Is / Vt * np.exp(vd[k] / Vt)
            I = Is * (np.exp(vd[k] / Vt) - 1) - g * vd[k]
            e = np.zeros(len(b))
            if anode > 0:
                e[anode - 1] = 1
            if cathode > 0:
                e[cathode - 1] = -1
            M = M + g * np.outer(e, e)
            r = r - I * e
        new = np.linalg.solve(M, r)
        before = list(vd)
        for k, (anode, cathode) in enumerate(D):
            a = float(new[anode - 1]) if anode > 0 else 0.0
            c = float(new[cathode - 1]) if cathode > 0 else 0.0
            vd[k] = limit(a - c, vd[k], Vt, critical)
        history.append(np.linalg.norm(np.concatenate([new - u, np.array(vd) - np.array(before)])))
        u = new
        if history[-1] < 1e-9:
            return u, np.array(history)
    raise RuntimeError('newton4 does not converge')

# nodes: 1 = supply, 2 = first diode, 3 = second diode; 4th unknown = source current
g1, g2 = 1 / 1e3, 1 / 470
G = np.array([[g1, -g1, 0, 1],
              [-g1, g1 + g2, -g2, 0],
              [0, -g2, g2, 0],
              [1, 0, 0, 0]])
b = np.array([0.0, 0, 0, 5])
u, history = newton4(G, b, [(2, 0), (3, 0)], Is, Vt)
print(f'nodes: {u[1]:.5f} V, {u[2]:.5f} V after {len(history)} iterations')
```

```text
nodes: 0.69148 V, 0.60961 V after 12 iterations
```

```python
shown = history[history > 0]
plt.figure()
plt.semilogy(np.arange(1, len(shown) + 1), shown, 'o-', color=BLUE, linewidth=2)
plt.xlabel('iteration'); plt.ylabel('size of the step'); plt.title('Quadratic convergence at the end')
plt.show()
```

![Figure 3](lesson.py_images/cell-009-1.png)

## Check

The library solver must agree; and Kirchhoff's current law must hold at the middle node with the exact diode law.

```python
from circuits import circuit_dc

r = circuit_dc(['V1 a 0 5', 'R1 a x 1k', 'D1 x 0', 'R2 x y 470', 'D2 y 0'])
assert abs(r.v['x'] - u[1]) < 1e-6, 'node x'
assert abs(r.v['y'] - u[2]) < 1e-6, 'node y'
kcl = (5 - u[1]) * g1 - Is * (np.exp(u[1] / Vt) - 1) - (u[1] - u[2]) * g2
assert abs(kcl) < 1e-9, 'KCL'
assert abs(plain[-1] - limited[-1]) < 1e-9, 'same root'
print('all checks passed')
```

```text
all checks passed
```

### Answer

By a sequence of linear circuits. It fails, or crawls, when a tangent step lands far up the exponential; limiting the step, and if necessary raising the sources gradually, cures most cases.

## Limits

- **Newton needs a reasonable start**; some circuits have several solutions (chapter 12.4).
- **A circuit node held only by reverse-biased diodes** is badly determined; simulators add a tiny conductance.
- **Discontinuous models** (ideal switches) defeat the method and need other techniques (chapter 15.7).

## Exercises

1. Newton for $x^2 = 2$ from $x = 1$: the first three guesses.
2. The companion model of our diode at 0.6 V.
3. Solve a diode in series with a second diode and 1 kΩ on 5 V with `circuit_dc`.

### Solutions

```python
x = 1
for k in range(3):
    x = x - (x**2 - 2) / (2 * x)
    print(f'1.  {x:.8f}')
g = Is / Vt * np.exp(0.6 / Vt)
print(f'2.  g = {1000*g:.4f} mS, source {1000*(Is*(np.exp(0.6/Vt)-1) - g*0.6):.4f} mA')
r = circuit_dc(['V1 a 0 5', 'R1 a b 1k', 'D1 b c', 'D2 c 0'])
print(f"3.  {1000*r.current['D1']:.3f} mA")
```

```text
1.  1.50000000
1.  1.41666667
1.  1.41421569
2.  g = 4.6458 mS, source -2.6674 mA
3.  3.624 mA
```

## Summary

- Newton: solve the tangent, repeat.
- A diode becomes a conductance plus a source at each step.
- Limit the voltage steps.

**Next:** [chapter 5.4](../04-rectifiers/lesson.m.md) puts diodes to work on alternating current.

**Further reading** (not consulted while writing this lesson). Texts on the numerical methods of circuit simulation, for instance on SPICE.
