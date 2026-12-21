# 4.2 The Laplace transform

**Question.** A capacitor already at 2 V is switched to a 5 V supply through 1 kΩ. Can we find $v(t)$ without solving a differential equation?

**You need:** [chapter 4.1](../01-complex-frequency-s/lesson.m.md) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md). **You get:** the Laplace transform, its few rules, and initial conditions that enter by themselves.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply after $t = 0$ | 5 V |
| $v_0$ | voltage on the capacitor at $t=0$ | 2 V |
| $R, C$ | | 1 kΩ, 1 µF |
| $X(s)$ | transform of $x(t)$ | |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left V',
    'resistor 0,3 3,3 R',
    'capacitor 3,3 3,0 C',
    'wire 3,0 0,0',
    'voltage 4.5,2.6 4.5,0.4 v',
], 'An RC with a charge already there')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### The definition

$$X(s) = \int_0^\infty x(t)\,e^{-st}\,dt \tag{1}$$

It asks how much of the behaviour $e^{st}$ is in $x$. It exists when $\mathrm{Re}\,s$ is large enough to make the integrand die.

### Four transforms

$$1 \to \frac1s, \qquad e^{-at} \to \frac{1}{s+a}, \qquad t \to \frac1{s^2}, \qquad \sin\omega t \to \frac{\omega}{s^2+\omega^2} \tag{2}$$

The second: $\int_0^\infty e^{-(s+a)t}dt = 1/(s+a)$.

### The rule that does the work

Integrate (1) by parts, applied to $dx/dt$:

$$\mathcal L\left\{\frac{dx}{dt}\right\} = s\,X(s) - x(0) \tag{3}$$

A derivative becomes a multiplication by $s$, and the **initial value** appears on its own. The transform is also linear.

### Our circuit

Transform $RC\,v' + v = V$ (a step, so $V/s$):

$$RC\,(sV_C - v_0) + V_C = \frac{V}{s} \quad\Rightarrow\quad V_C(s) = \frac{V/s + RC\,v_0}{1 + sRC} \tag{4}$$

Split into known pieces with $a = 1/RC$:

$$V_C(s) = \frac{V}{s} - \frac{V - v_0}{s + a} \quad\Rightarrow\quad v(t) = V - (V - v_0)\,e^{-at} \tag{5}$$

The same as chapter 2.3, by algebra.

### The capacitor in the $s$ world

(3) applied to $i = C\,dv/dt$ gives $I = sC\,V_C - C v_0$: an impedance $1/(sC)$ **in series with a source** $v_0/s$. The companion model of chapter 2.7 is the discrete cousin of this.

## Compute

The transforms (2) by brute force: integrate (1) numerically for a few values of $s$.

```python
import numpy as np
import matplotlib.pyplot as plt

def laplace(x, s, T):
    t = np.linspace(0, T, 200001)
    return np.trapz(x(t) * np.exp(-s * t), t)

pairs = [(lambda t: np.ones(len(t)), lambda s: 1 / s),
         (lambda t: np.exp(-3 * t), lambda s: 1 / (s + 3)),
         (lambda t: t, lambda s: 1 / s**2),
         (lambda t: np.sin(4 * t), lambda s: 4 / (s**2 + 16))]
for k, (f, F) in enumerate(pairs, 1):
    s = 2 + 1j
    print(f'pair {k}: error {abs(laplace(f, s, 25) - F(s)):.1e}')
```

```text
pair 1: error 2.9e-09
pair 2: error 6.6e-09
pair 3: error 1.3e-09
pair 4: error 5.2e-09
```

```python
V, v0, R, C = 5, 2, 1e3, 1e-6
a = 1 / (R * C)
t = np.linspace(0, 6e-3, 601)
v = V - (V - v0) * np.exp(-a * t)                       # (5)
plt.figure()
plt.plot(1000 * t, v, color=(0.165, 0.471, 0.839), linewidth=2)
plt.ylim(0, 5.5); plt.xlabel('time (ms)'); plt.ylabel('v (V)'); plt.title('From 2 V toward 5 V')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

## Check

**First:** the four pairs against their integrals. **Second:** (5) against the simulator with `ic=2`. **Third:** (4) evaluated at some $s$ equals the integral of (5).

```python
from circuits import circuit_tran

for f, F in pairs:
    assert abs(laplace(f, 2 + 1j, 25) - F(2 + 1j)) < 1e-6, 'pair'
sim = circuit_tran(['V1 a 0 step(0,5,0)', 'R1 a b 1k', 'C1 b 0 1u ic=2'], 1e-6, 6e-3)
out = sim.v['b']
assert np.max(np.abs(out - (V - (V - v0) * np.exp(-a * sim.t)))) < 1e-4, 'simulation'
s = 800 + 300j
formula = (V / s + R * C * v0) / (1 + s * R * C)
numeric = laplace(lambda t: V - (V - v0) * np.exp(-a * t), s, 40e-3)
assert abs(numeric - formula) < 1e-6 * abs(formula), '(4)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes: $v(t) = 5 - 3e^{-t/1\,\text{ms}}$, from two lines of algebra on (4).

## Limits

- **Initial conditions at $0^-$ or $0^+$** must be chosen with care when the source contains impulses.
- **Only linear, constant circuits**: a switch changes the equations, so each interval is solved separately.
- **Not every signal has a transform**, for instance $e^{t^2}$.

## Exercises

1. Transform of $3e^{-2t} + 4$?
2. Invert $10/(s+5)$.
3. Invert $1/(s(s+1))$ by splitting it in two.

### Solutions

```python
print('1.  3/(s+2) + 4/s')
print('2.  10 exp(-5t)')
s = 0.7
print(f'3.  1/s - 1/(s+1), so 1 - exp(-t);  check at s = 0.7: {1/(s*(s+1)):.6f} = {1/s - 1/(s+1):.6f}')
```

```text
1.  3/(s+2) + 4/s
2.  10 exp(-5t)
3.  1/s - 1/(s+1), so 1 - exp(-t);  check at s = 0.7: 0.840336 = 0.840336
```

## Summary

- $X(s) = \int_0^\infty x e^{-st}dt$.
- A derivative becomes $sX - x(0)$.
- Algebra, then split into known pieces.

**Next:** [chapter 4.3](../03-the-transfer-function/lesson.m.md) keeps only what belongs to the circuit: the transfer function.

**Further reading** (not consulted while writing this lesson). Any introduction to signals and systems; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, for the circuits.
