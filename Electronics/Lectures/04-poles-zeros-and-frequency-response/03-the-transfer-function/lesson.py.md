# 4.3 The transfer function

**Question.** Two equal RC low-pass filters are connected one after the other. Is the result the product of the two?

**You need:** [chapter 4.2](../02-the-laplace-transform/lesson.m.md) and [chapter 1.4](../../01-circuits-constant-in-time/04-series-parallel-voltage-divider/lesson.m.md) (loading). **You get:** $H(s)$, a ratio of polynomials that describes a circuit for every input.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $H(s)$ | output over input, at zero initial conditions | |
| $R, C$ | each section | 1 kΩ, 1 µF |
| $\tau = RC$ | | 1 ms |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left V_{in}',
    'resistor 0,3 3,3 R',
    'capacitor 3,3 3,0 @left C',
    'resistor 3,3 6,3 R',
    'capacitor 6,3 6,0 C',
    'wire 0,0 3,0',
    'wire 3,0 6,0',
    'voltage 7.5,2.6 7.5,0.4 v_{out}',
], 'Two RC sections in a row')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### The definition

With zero initial conditions, every element is an impedance in $s$: $R$, $sL$, $1/(sC)$. All of part 1 holds with these, and the answer is

$$H(s) = \frac{V_{out}(s)}{V_{in}(s)} = \frac{b_0 s^m + \dots + b_m}{a_0 s^n + \dots + a_n} \tag{1}$$

Two facts follow. Put $s = j\omega$ and we get the **frequency response** (chapter 3.4). Multiply by $V_{in}(s)$ and we get the response to **any** input.

### One section

$$H_1(s) = \frac{1}{1 + s\tau} \tag{2}$$

### Two sections

The second loads the first: we cannot multiply. Nodal analysis at the middle node $x$ and at the output:

$$\frac{V_{in} - X}{R} = sCX + \frac{X - V_o}{R}, \qquad \frac{X - V_o}{R} = sCV_o$$

From the second, $X = (1 + s\tau)V_o$. Put it in the first:

$$H_2(s) = \frac{1}{(s\tau)^2 + 3 s\tau + 1} \tag{3}$$

The product $H_1^2 = 1/(s\tau+1)^2$ has a 2 where (3) has a 3. That extra 1 is the loading.

With a buffer between the sections (chapter 10.1) the product would be right.

## Compute

Polynomials as vectors of coefficients, highest power first. `polyval` evaluates, `conv` multiplies.

```python
import numpy as np
import matplotlib.pyplot as plt

tau = 1e-3
num = [1]
one = [tau, 1]
two_product = np.convolve(one, one)             # H1 squared
two_loaded = [tau**2, 3 * tau, 1]               # (3)
print('two_product =', two_product)
print('two_loaded =', two_loaded)

def H(b, a, s):
    return np.polyval(b, s) / np.polyval(a, s)

f = np.logspace(0, 4, 401)
s = 1j * 2 * np.pi * f
```

```text
two_product = [1.e-06 2.e-03 1.e+00]
two_loaded = [1e-06, 0.003, 1]
```

```python
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
plt.semilogx(f, 20 * np.log10(np.abs(H(num, two_loaded, s))), color=BLUE, linewidth=2, label='real circuit, (3)')
plt.semilogx(f, 20 * np.log10(np.abs(H(num, two_product, s))), color=ORANGE, linewidth=2, label='product of two sections')
plt.legend(loc='lower left')
plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)'); plt.title('Loading is not a detail')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

```python
print(f'at 159 Hz:  loaded {abs(H(num, two_loaded, 1j/tau)):.2f}, product {abs(H(num, two_product, 1j/tau)):.2f}')
```

```text
at 159 Hz:  loaded 0.33, product 0.50
```

## Check

**First:** (3) against the circuit solver. **Second:** the step response from (3) against the simulator. **Third:** at $s=0$ the gain is 1: capacitors are open at DC.

For the step, $V_o = H_2(s)/s$. The denominator has two real roots $p_1, p_2$, and partial fractions (chapter 4.5 in general) give

$$v(t) = 1 + \frac{e^{p_1 t}}{\tau^2\,p_1 (p_1 - p_2)} + \frac{e^{p_2 t}}{\tau^2\,p_2 (p_2 - p_1)} \tag{4}$$

```python
from circuits import circuit_ac, circuit_tran

r = circuit_ac(['V1 in 0 1', 'R1 in x 1k', 'C1 x 0 1u', 'R2 x out 1k', 'C2 out 0 1u'], f)
assert np.max(np.abs(r.v['out'] - H(num, two_loaded, s))) < 1e-12, 'ac'

p1, p2 = np.roots(two_loaded)
sim = circuit_tran(['V1 in 0 step(0,1,0)', 'R1 in x 1k', 'C1 x 0 1u', 'R2 x out 1k', 'C2 out 0 1u'], 1e-6, 15e-3)
step = (1 + np.exp(p1 * sim.t) / (tau**2 * p1 * (p1 - p2)) + np.exp(p2 * sim.t) / (tau**2 * p2 * (p2 - p1))).real     # (4)
assert np.max(np.abs(sim.v['out'] - step)) < 1e-4, 'step'
assert H(num, two_loaded, 0) == 1
print('all checks passed')
```

```text
all checks passed
```

### Answer

No. The real pair has $s^2\tau^2 + 3s\tau + 1$, not $(s\tau+1)^2$: at the corner frequency it gives 0.33 instead of 0.50.

## Limits

- **$H(s)$ is for linear circuits** with constant parts.
- **It hides what happens inside**: internal voltages may be large while the output is small.
- **Initial conditions are left out**; add them as in chapter 4.2.

## Exercises

1. Find $H(s)$ of the RC high-pass (C first, R to ground).
2. Make the second section 10 kΩ and 0.1 µF. How close is it to the product?
3. What is $H(s)$ of a series RLC with the output on R?

### Solutions

```python
print('1.  s tau / (1 + s tau)')
r2 = circuit_ac(['V1 in 0 1', 'R1 in x 1k', 'C1 x 0 1u', 'R2 x out 10k', 'C2 out 0 0.1u'], 1 / (2 * np.pi * tau))
print(f"2.  {abs(r2.v['out'][0]):.3f} against 0.500 for the product")
print('3.  s R C / (s^2 L C + s R C + 1)')
```

```text
1.  s tau / (1 + s tau)
2.  0.476 against 0.500 for the product
3.  s R C / (s^2 L C + s R C + 1)
```

## Summary

- $H(s)$ is a ratio of polynomials, obtained with impedances in $s$.
- $H(j\omega)$ is the frequency response.
- Cascaded sections load each other: solve the whole circuit.

**Next:** [chapter 4.4](../04-poles-and-zeros/lesson.m.md) reads the circuit from the roots of those polynomials.

**Further reading** (not consulted while writing this lesson). Any introduction to signals and systems; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
