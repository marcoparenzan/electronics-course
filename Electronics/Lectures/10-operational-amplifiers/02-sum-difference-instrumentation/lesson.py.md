# 10.2 Sum, difference, instrumentation amplifier

**Question.** A sensor gives 10 mV of difference riding on 2 V common to both wires. How do we amplify only the difference?

**You need:** [chapter 10.1](../01-the-ideal-op-amp/lesson.m.md) and [chapter 1.6](../../01-circuits-constant-in-time/06-linearity-superposition-controlled-sources/lesson.m.md). **You get:** adders, the difference amplifier, its sensitivity to resistors, and the instrumentation amplifier.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R, kR$ | difference amplifier | 10 kΩ, 100 kΩ |
| tolerance | | 1% |

```python
from circuits import schematic

schematic([
    'resistor 0,2.5 1.8,2.5 R',
    'wire 1.8,2.5 2.5,2.5',
    'wire 1.8,2.5 1.8,4',
    'resistor 1.8,4 5.5,4 kR',
    'wire 5.5,4 5.5,2',
    'opamp 4,2',
    'resistor 0,1.5 2,1.5 R',
    'wire 2,1.5 2.5,1.5',
    'resistor 2,1.5 2,-0.5 kR',
    'wire 5.5,2 6.5,2',
], 'Difference amplifier')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

**Adder**: several inputs into the virtual ground, $v_o = -R_f \sum v_k/R_k$.

**Difference**: by superposition, with matched ratios $k$:

$$v_o = k\,(v_b - v_a) \tag{1}$$

With ratios $k_1$ (feedback) and $k_2$ (divider) not equal, $v_o = \dfrac{k_2(1+k_1)}{1+k_2} v_b - k_1 v_a$, so a common signal leaks through, and in the worst case with resistor tolerance $t$

$$\mathrm{CMRR} \approx \frac{1+k}{4t} \tag{2}$$

**Instrumentation amplifier**: two non-inverting stages with a shared gain resistor $R_G$ in front. The difference is multiplied by $1 + 2R_f/R_G$, the common part by 1; the gain is set by **one** resistor, and the inputs draw no current.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
k, t = 10, 0.01

def out(r, va, vb):
    return vb*(r[3]/(r[2] + r[3]))*(1 + r[1]/r[0]) - va*r[1]/r[0]

np.random.seed(3)
N = 2000
cmrr = np.zeros(N)
for j in range(N):
    r = np.array([10e3, 100e3, 10e3, 100e3]) * (1 + t*(2*np.random.rand(4) - 1))
    Acm, Ad = out(r, 1, 1), out(r, -0.5, 0.5)
    cmrr[j] = 20*np.log10(abs(Ad/Acm))
print(f'worst {np.min(cmrr):.0f} dB, median {np.median(cmrr):.0f} dB, formula (2) {20*np.log10((1 + k)/(4*t)):.0f} dB')
```

```text
worst 50 dB, median 63 dB, formula (2) 49 dB
```

```python
plt.figure()
plt.plot(np.arange(1, N + 1), np.sort(cmrr), color=BLUE, linewidth=2)
plt.plot([1, N], [20*np.log10((1 + k)/(4*t))]*2, '--', color=ORANGE)
plt.xlabel('circuit, sorted'); plt.ylabel('CMRR (dB)'); plt.title('2000 difference amplifiers with 1% resistors')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

### The instrumentation amplifier

Three ideal op-amps; 1% resistors only matter in the last stage, where the gain before it multiplies the CMRR.

```python
net = ['V1 a 0 1.995', 'V2 b 0 2.005', 'E1 x 0 a p 1e7', 'R1 x p 49.5k', 'R2 p q 1k', 'R3 q y 49.5k', 'E2 y 0 b q 1e7',
       'R4 x m 10.1k', 'R5 m o 9.9k', 'R6 y n 9.9k', 'R7 n 0 10.1k', 'E3 o 0 n m 1e7']
d = circuit_dc(net)
G = 1 + 2*49.5e3/1e3
print(f'G = {G:g}')
vo = d.v['o']
print(f'vo = {vo:.4f}')
```

```text
G = 100
vo = 1.0297
```

## Check

The worst case against (2); the instrumentation amplifier output is close to gain times difference, the common 2 V nearly gone.

```python
r = [10e3*(1 + t), 100e3*(1 - t), 10e3*(1 - t), 100e3*(1 + t)]
w = 20*np.log10(abs(out(r, -0.5, 0.5)/out(r, 1, 1)))
assert abs(w - 20*np.log10((1 + k)/(4*t))) < 1, '(2)'
assert np.min(cmrr) >= w - 0.5, 'worst case'
assert abs(vo/(G*0.01) - 1) < 0.1, 'instrumentation'
print('all checks passed')
```

```text
all checks passed
```

### Answer

With an instrumentation amplifier: a large first-stage gain for the difference, gain 1 for the common part, then a difference amplifier that removes it.

## Limits

- **The inputs must stay inside the op-amp's common-mode range.**
- **At high frequency** the rejection falls.
- Buy a monolithic instrumentation amplifier: its resistors are trimmed.

## Exercises

1. An adder with $R_f = 10$ kΩ, inputs 10 kΩ and 5 kΩ, both at 1 V: output?
2. Tolerance for 80 dB with $k = 10$?
3. $R_G$ for a gain of 500 with $R_f = 49.5$ kΩ?

### Solutions

```python
print(f'1.  {-10e3*(1/10e3 + 1/5e3):.0f} V')
print(f'2.  {100*(1+10)/(4*10**(80/20)):.3f}%')
print(f'3.  {2*49.5e3/499:.0f} ohm')
```

```text
1.  -3 V
2.  0.028%
3.  198 ohm
```

## Summary

- Superposition gives (1); mismatch spoils the rejection.
- The instrumentation amplifier puts gain before the subtraction.

**Next:** [chapter 10.3](../03-integrator-and-differentiator/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
