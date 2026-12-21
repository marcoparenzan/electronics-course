# 4.10 Poles of a circuit from its matrix

**Question.** A circuit has five capacitors and resistors everywhere. Must we really expand its polynomial by hand to find the poles?

**You need:** [chapter 4.4](../04-poles-and-zeros/lesson.m.md) and [chapter 1.7](../../01-circuits-constant-in-time/07-nodal-analysis/lesson.m.md). **You get:** the poles as eigenvalues of a matrix built by stamps.

## The circuit

A ladder of five equal RC sections.

| Symbol | Meaning |
|---|---|
| $\mathbf G$ | conductances |
| $\mathbf C$ | capacitances |
| $p_k$ | poles |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left V',
    'resistor 0,3 2,3 R', 'capacitor 2,3 2,0 C',
    'resistor 2,3 4,3 R', 'capacitor 4,3 4,0 C',
    'resistor 4,3 6,3 R', 'capacitor 6,3 6,0 C',
    'resistor 6,3 8,3 R', 'capacitor 8,3 8,0 C',
    'resistor 8,3 10,3 R', 'capacitor 10,3 10,0 C',
    'wire 0,0 10,0',
], 'Five RC sections')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### The matrix

With impedances in $s$, nodal analysis reads

$$(\mathbf G + s\,\mathbf C)\,\mathbf v = \mathbf b\,V_{in} \tag{1}$$

where $\mathbf G$ holds the resistor stamps and $\mathbf C$ the capacitor stamps, with the same pattern.

### Poles

A pole is an $s$ at which a response exists with no input:

$$(\mathbf G + s\,\mathbf C)\,\mathbf v = 0, \quad \mathbf v \neq 0 \tag{2}$$

Multiply by $\mathbf G^{-1}$ and divide by $s$:

$$\mathbf G^{-1}\mathbf C\,\mathbf v = -\frac1s\,\mathbf v \tag{3}$$

So with $\lambda$ the eigenvalues of $\mathbf G^{-1}\mathbf C$,

$$p_k = -\frac{1}{\lambda_k} \tag{4}$$

Eigenvalues equal to zero belong to nodes without capacitors: they give no pole. Written like this, (3) needs no inverse of $\mathbf C$, which is often singular.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

R, C, n = 1e3, 1e-6, 5
G = np.zeros((n, n))
Cm = np.zeros((n, n))
G[0, 0] = 1 / R                                 # the first resistor goes to the source
for k in range(n - 1):
    G[k, k] += 1 / R
    G[k + 1, k + 1] += 1 / R
    G[k, k + 1] -= 1 / R
    G[k + 1, k] -= 1 / R
for k in range(n):
    Cm[k, k] = C
lam = np.linalg.eig(np.linalg.solve(G, Cm))[0]
poles = np.sort((-1 / lam).real)
print('poles =', poles)
```

```text
poles = [-3682.50706566 -2830.830026   -1715.37032345  -690.27853211
   -81.01405277]
```

```python
plt.figure()
plt.plot(poles, 0 * poles, 'x', color=(0.165, 0.471, 0.839), markersize=10)
plt.ylim(-500, 500); plt.xlabel('real part (1/s)'); plt.ylabel('imaginary part'); plt.title('All five poles are real and negative')
plt.show()
print(f'the slowest pole: {poles[-1]:.1f} per second, time constant {-1000/poles[-1]:.2f} ms')
```

![Figure 2](lesson.py_images/cell-006-1.png)

```text
the slowest pole: -81.0 per second, time constant 12.34 ms
```

The ladder's time constant is 12 ms, not $RC = 1$ ms: each section loads the others.

## Check

**First:** determinant: $\det(\mathbf G + s\mathbf C) = 0$ at every pole. **Second:** the known formula for this ladder. For $n$ equal sections, open at the far end,

$$p_k = -\frac{4}{RC}\,\sin^2\!\frac{(2k-1)\pi}{2(2n+1)}, \qquad k = 1\dots n \tag{5}$$

**Third:** the slowest pole against the decay measured in a simulation.

```python
from circuits import circuit_tran

for k in range(n):
    assert abs(np.linalg.det((G + float(poles[k]) * Cm) * R)) < 1e-8, 'determinant'
k = np.arange(1, n + 1)
formula = np.sort(-4 / (R * C) * np.sin((2 * k - 1) * np.pi / (2 * (2 * n + 1)))**2)
assert np.max(np.abs(poles - formula)) < 1e-6 / (R * C), '(5)'

sim = circuit_tran(['V1 in 0 step(0,1,0)', 'R1 in a 1k', 'C1 a 0 1u', 'R2 a b 1k', 'C2 b 0 1u', 'R3 b c 1k', 'C3 c 0 1u',
                    'R4 c d 1k', 'C4 d 0 1u', 'R5 d e 1k', 'C5 e 0 1u'], 2e-5, 80e-3)
err = 1 - sim.v['e']
a = int(np.flatnonzero(sim.t >= 40e-3)[0])
b = int(np.flatnonzero(sim.t >= 60e-3)[0])
measured = np.log(err[b] / err[a]) / (sim.t[b] - sim.t[a])
print(f'measured = {measured:.5g} per second')
assert abs(measured / np.max(poles) - 1) < 1e-3, 'decay'
print('all checks passed')
```

```text
measured = -81.014 per second
all checks passed
```

### Answer

No. Stamp two matrices and ask for eigenvalues: five poles, from $-81$ to $-3683$ per second, in one line.

## Limits

- **Inductors and voltage sources** need the extra unknowns of chapter 1.8; the same method then works with $\mathbf G$ and $\mathbf C$ of that system.
- **Very spread poles** lose accuracy in the small ones.
- **Controlled sources** can give complex or right-half-plane poles (part 9).

## Exercises

1. The pole of one RC section by this method?
2. How does the slowest pole of the ladder change if all capacitors are doubled?
3. Two sections: compare with the roots of $(s\tau)^2 + 3 s\tau + 1$ of chapter 4.3.

### Solutions

```python
print(f'1.  -1/(RC) = {-1/(R*C):g} per second')
print(f'2.  it halves: {np.max(poles)/2:.1f} per second')
G2 = np.array([[2, -1], [-1, 1]]) / R
C2 = np.eye(2) * C
a = np.sort((-1 / np.linalg.eig(np.linalg.solve(G2, C2))[0]).real)
b = np.sort(np.roots([(R * C)**2, 3 * R * C, 1]).real)
print(f'3.  {a[0]:.1f} {a[1]:.1f}  and  {b[0]:.1f} {b[1]:.1f}')
```

```text
1.  -1/(RC) = -1000 per second
2.  it halves: -40.5 per second
3.  -2618.0 -382.0  and  -2618.0 -382.0
```

## Summary

- $(\mathbf G + s\mathbf C)\mathbf v = 0$ defines the poles.
- They are $-1/\lambda$ with $\lambda$ the eigenvalues of $\mathbf G^{-1}\mathbf C$.
- No polynomial needs to be written.

**End of part 4.** Part 5 leaves linear circuits: the diode.

**Further reading** (not consulted while writing this lesson). Numerical treatments of circuit analysis, for instance on the SPICE pole-zero analysis.
