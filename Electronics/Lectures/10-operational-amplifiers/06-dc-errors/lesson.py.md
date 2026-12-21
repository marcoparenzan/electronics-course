# 10.6 DC errors

**Question.** An amplifier of gain 100 for a sensor shows an output with no input. Where does it come from and how large can it be?

**You need:** [chapter 10.1](../01-the-ideal-op-amp/lesson.m.md). **You get:** offset voltage, bias and offset currents, finite gain, and an error budget.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{OS}$ | input offset voltage | 2 mV max |
| $I_B, I_{OS}$ | bias, offset current | 500 nA, 50 nA |
| $R_1, R_2$ | | 1 kΩ, 99 kΩ |
| $R_3$ | on the plus input | 0 or $R_1\parallel R_2$ |

```python
from circuits import schematic

schematic([
    'vsource 0,2.5 0,0 @left v_{in}',
    'resistor 0,2.5 1.8,2.5 R_1',
    'wire 1.8,2.5 2.5,2.5',
    'wire 1.8,2.5 1.8,4',
    'resistor 1.8,4 5.5,4 R_2',
    'wire 5.5,4 5.5,2',
    'opamp 4,2',
    'wire 2.5,1.5 2.5,0',
    'wire 5.5,2 6.5,2',
    'wire 0,0 6.5,0',
], 'The non-ideal sources are added at the inputs')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Model the real op-amp as an ideal one with three sources. By superposition, with $G = 1 + R_2/R_1$:

$$v_o = G\,V_{OS} + R_2 I_{B-} - G\,R_3 I_{B+} \tag{1}$$

With $R_3 = R_1\parallel R_2$ we have $G R_3 = R_2$, so only the **difference** $I_{OS} = I_{B-} - I_{B+}$ remains:

$$v_o = G\,V_{OS} + R_2\,I_{OS} \tag{2}$$

Finite gain adds a relative error $1/(A\beta)$. Independent worst cases add; typical values add in squares.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Vos, Ib, Ios, R1, R2 = 2e-3, 500e-9, 50e-9, 1e3, 99e3
G = 1 + R2/R1
Rp = R1*R2/(R1 + R2)

def run(r3, vos, ibm, ibp):
    return circuit_dc([f'V1 p q {vos:.9g}', f'R3 q 0 {r3:.9g}',
                       'R1 m 0 1k', 'R2 o m 99k', 'E1 o 0 p m 1e7', f'I1 m 0 {ibm:.9g}', f'I2 q 0 {ibp:.9g}'])

a = run(1e-3, Vos, Ib + Ios/2, Ib - Ios/2)
b = run(Rp, Vos, Ib + Ios/2, Ib - Ios/2)
print(f"without R3: {1e3*a.v['o']:.0f} mV;  with R3: {1e3*b.v['o']:.0f} mV")
```

```text
without R3: 252 mV;  with R3: 205 mV
```

```python
parts = 1e3*np.array([G*Vos, R2*Ib, R2*Ios])
names = ['offset voltage', 'bias current (no R3)', 'offset current']
for name, p in zip(names, parts):
    print(f'{name:<22} {p:6.1f} mV')
np.random.seed(5)
N = 3000
e = np.zeros(N)
for j in range(N):
    e[j] = G*Vos*(2*np.random.rand() - 1) + R2*Ios*(2*np.random.rand() - 1)
plt.figure()
plt.plot(np.arange(1, N + 1), 1e3*np.sort(e), color=BLUE, linewidth=2)
plt.plot([1, N], [1e3*(G*Vos + R2*Ios)]*2, '--', color=ORANGE)
plt.plot([1, N], [-1e3*(G*Vos + R2*Ios)]*2, '--', color=ORANGE)
plt.xlabel('circuit, sorted'); plt.ylabel('output error (mV)'); plt.title('The worst case is rarely reached')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
offset voltage          200.0 mV
bias current (no R3)     49.5 mV
offset current            4.9 mV
```

## Check

Formulas (1) and (2) against the solver.

```python
assert abs(a.v['o'] - (G*Vos + R2*(Ib + Ios/2) - G*1e-3*(Ib - Ios/2))) < 1e-4, '(1)'
assert abs(b.v['o'] - (G*Vos + R2*Ios)) < 1e-4, '(2)'
assert np.max(np.abs(e)) <= G*Vos + R2*Ios, 'bound'
print('all checks passed')
```

```text
all checks passed
```

### Answer

From the offset voltage multiplied by the gain, and the input currents in the resistors: up to about a quarter of a volt, mostly from $V_{OS}$.

## Limits

- **Offsets drift with temperature**: trimming at one temperature is not enough.
- For better, use chopper or auto-zero amplifiers, or block DC with a capacitor.

## Exercises

1. $V_{OS}$ needed for under 10 mV of output error?
2. Bias error with FET inputs, $I_B = 10$ pA?
3. Gain error with $A = 10^5$ and $G = 100$?

### Solutions

```python
print(f'1.  {1e6*10e-3/G:.0f} uV')
print(f'2.  {1e6*R2*10e-12:.1f} uV')
print(f'3.  {100*G/1e5:.1f}%')
```

```text
1.  100 uV
2.  1.0 uV
3.  0.1%
```

## Summary

- $G V_{OS} + R_2 I_{OS}$ with a matched $R_3$.
- Make a budget before choosing the part.

**Next:** [chapter 10.7](../07-speed-limits/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
