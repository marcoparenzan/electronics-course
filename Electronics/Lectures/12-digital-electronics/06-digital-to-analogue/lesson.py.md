# 12.6 Digital to analogue

**Question.** How do resistors of only two values turn a binary number into a voltage, and how precise must they be?

**You need:** [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md) and [chapter 12.5](../05-counters-and-state-machines/lesson.m.md). **You get:** the R-2R ladder, solved, and its errors from mismatch.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | bits | 8 |
| $V_{ref}$ | reference | 2.56 V |
| $R, 2R$ | | 10 kΩ, 20 kΩ |

```python
from circuits import schematic

schematic([
    'resistor -0.8,2 -0.8,0 @left 2R',
    'ground -0.8,0',
    'wire -0.8,2 1,2',
    'resistor 1,2 3,2 R',
    'resistor 3,2 5,2 R',
    'resistor 1,2 1,0 2R',
    'resistor 3,2 3,0 2R',
    'resistor 5,2 5,0 2R',
    'terminal 1,0 @below b_0',
    'terminal 3,0 @below b_1',
    'terminal 5,0 @below b_2',
    'wire 5,2 6.5,2',
    'terminal 6.5,2 @right v_o',
], 'R-2R ladder, three bits shown')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Looking down the ladder from any node, the resistance is always $2R$ to either side: each node halves what comes from the previous one. By superposition

$$v_o = V_{ref}\sum_{k=0}^{N-1} \frac{b_k}{2^{N-k}} = V_{ref}\frac{D}{2^N} \tag{1}$$

One step is the **LSB**, $V_{ref}/2^N$. Two measures of error:

$$DNL_D = \frac{v_D - v_{D-1}}{LSB} - 1, \qquad INL_D = \frac{v_D - v_D^{ideal}}{LSB} \tag{2}$$

A $DNL$ below $-1$ means the output **goes down** when the code goes up.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
N, Vref = 8, 2.56
LSB = Vref/2**N

def ladder(D, rs, rb, Vref, N):
    lines = [f'R0 n0 0 {rs[N - 1]:.9g}']
    for k in range(N):
        bit = (D >> k) & 1
        lines.append(f'V{k+1} b{k} 0 {Vref*bit:.9g}')
        lines.append(f'R{k+1} b{k} n{k} {rb[k]:.9g}')
        if k < N - 1:
            lines.append(f'R{20+k} n{k} n{k+1} {rs[k]:.9g}')
    return lines
```

```python
np.random.seed(4)
series, shunt = 10e3*np.ones(N), 20e3*np.ones(N)
series[N - 1] = 20e3
r1 = series*(1 + 0.01*np.random.randn(N))
r2 = shunt*(1 + 0.01*np.random.randn(N))
v = np.array([circuit_dc(ladder(D, series, shunt, Vref, N)).v['n7'] for D in range(256)])
w = np.array([circuit_dc(ladder(D, r1, r2, Vref, N)).v['n7'] for D in range(256)])
codes = np.arange(256)
dnl = np.diff(w)/LSB - 1
inl = (w - codes*LSB)/LSB
```

```python
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(codes, inl, color=BLUE, linewidth=2); plt.ylabel('INL (LSB)'); plt.title('1% resistors in an 8-bit ladder')
plt.subplot(2, 1, 2); plt.plot(codes[1:], dnl, color=ORANGE); plt.ylabel('DNL (LSB)'); plt.xlabel('code')
plt.show()
worstINL = np.max(np.abs(inl))
print(f'worstINL = {worstINL:.4f}')
worstDNL = np.max(np.abs(dnl))
print(f'worstDNL = {worstDNL:.4f}')
code = np.argmax(np.abs(dnl)) + 1
print(f'code = {code:d}')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
worstINL = 0.6483
worstDNL = 1.0847
code = 128
```

## Check

The ideal ladder gives (1) for all 256 codes, and the largest step error is at a major carry.

```python
assert np.max(np.abs(v - codes*LSB)) < 1e-6, '(1)'
assert worstDNL > 0.2 and worstDNL < 4, 'mismatch visible'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Each node halves the contribution of the previous bit. Errors of 1% are already of the order of an LSB at 8 bits: precision, not topology, limits the converter.

## Limits

- **The bit switches have resistance**, not included.
- The output needs a buffer: its source resistance is $R$.

## Exercises

1. LSB of a 12-bit converter with 3.3 V?
2. Resistor matching needed for 12 bits, roughly?
3. Output impedance of the ladder?

### Solutions

```python
print(f'1.  {1e6*3.3/2**12:.0f} uV')
print(f'2.  better than 1/2^12 = {100/2**12:.3f}%')
print('3.  R, whatever the code')
```

```text
1.  806 uV
2.  better than 1/2^12 = 0.024%
3.  R, whatever the code
```

## Summary

- R-2R: two values, binary weights.
- DNL below $-1$ means non-monotonic.

**Next:** [chapter 12.7](../07-analogue-to-digital/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
