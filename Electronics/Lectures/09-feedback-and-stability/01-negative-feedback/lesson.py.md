# 9.1 Negative feedback

**Question.** An amplifier's gain is anywhere between 500 and 2000. How do we make a gain of exactly 10 with it?

**You need:** [chapter 7.3](../../07-one-transistor-amplifiers/03-emitter-degeneration/lesson.m.md). **You get:** the feedback equation, loop gain and sensitivity.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A$ | open-loop gain | 500 to 2000 |
| $\beta$ | feedback fraction | 0.1 |
| $T = A\beta$ | loop gain | |

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,0 @left v_s',
    'vcontrolled 4,3 4,0 A v_e',
    'resistor 4,3 7,3 R_2',
    'resistor 7,3 7,0 R_1',
    'wire 0,0 7,0',
], 'A divider returns part of the output')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The amplifier sees the difference between the input and what is fed back:

$$v_o = A\,(v_s - \beta v_o) \quad\Rightarrow\quad A_f = \frac{v_o}{v_s} = \frac{A}{1 + A\beta} = \frac1\beta\,\frac{T}{1+T} \tag{1}$$

With $T$ large, $A_f \to 1/\beta$: the gain is set by two resistors, $\beta = R_1/(R_1+R_2)$. Differentiating,

$$\frac{dA_f}{A_f} = \frac{1}{1+T}\,\frac{dA}{A} \tag{2}$$

The **error voltage** $v_e = v_s/(1+T)$ is small: this becomes the virtual short of chapter 10.1.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
beta = 0.1
A = np.array([500, 1000, 2000])
Af = A / (1 + A*beta)
print(f'Af = {Af}')
print(f'A changes by a factor {np.max(A)/np.min(A):g}, the closed-loop gain by {100*(np.max(Af)/np.min(Af) - 1):.2f}%')
```

```text
Af = [9.80392157 9.9009901  9.95024876]
A changes by a factor 4, the closed-loop gain by 1.49%
```

```python
A = np.logspace(0, 5, 300)
plt.figure()
plt.loglog(A, A/(1 + A*beta), color=BLUE, linewidth=2, label='closed loop')
plt.loglog([1, 1e5], [1/beta, 1/beta], '--', color=ORANGE, label='1/beta')
plt.loglog(A, A, ':', color=GRAY, label='open loop')
plt.ylim(0.5, 100)
plt.legend(loc='upper left'); plt.xlabel('open-loop gain'); plt.ylabel('gain'); plt.title('Above T = 1 the gain stops following A')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

## Check

The circuit with a controlled source and a real divider; (2) against a finite change.

```python
for Ak in [500, 2000]:
    d = circuit_dc(['V1 s 0 1', f'E1 o 0 s f {Ak:g}', 'R1 f 0 1k', 'R2 o f 9k'])
    assert abs(d.v['o'] - Ak/(1 + Ak*beta)) < 1e-9, '(1)'
    assert abs((d.v['s'] - d.v['f']) - 1/(1 + Ak*beta)) < 1e-9, 'error voltage'

def g(a):
    return a / (1 + a*beta)

rel = (g(1001) - g(1000)) / g(1000)
assert abs(rel/(1/1000/(1 + 100)) - 1) < 0.01, '(2)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Return a tenth of the output and subtract it from the input: a fourfold uncertainty in $A$ becomes less than 1.5% in the gain.

## Limits

- **The gain given up** is the price: from 1000 to 10.
- **$\beta$ must be accurate**: errors in the feedback network are not reduced.
- With frequency dependence, feedback may oscillate (9.4).

## Exercises

1. $A_f$ with $A = 10^5$, $\beta = 0.01$?
2. $T$ needed for a gain error of 0.1%?
3. What if the sign of $\beta$ is reversed?

### Solutions

```python
print(f'1.  {1e5/(1 + 1e3):.3f}')
print(f'2.  about {999:d}')
print('3.  positive feedback: the denominator 1 - A beta; for A beta >= 1 there is no stable operating point')
```

```text
1.  99.900
2.  about 999
3.  positive feedback: the denominator 1 - A beta; for A beta >= 1 there is no stable operating point
```

## Summary

- $A_f = A/(1+A\beta)$.
- Sensitivity divided by $1 + T$.

**Next:** [chapter 9.2](../02-the-four-feedback-topologies/lesson.m.md): what feedback does to the resistances.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
