# 12.3 Combinational circuits

**Question.** How do gates add numbers, including negative ones?

**You need:** [chapter 12.1](../01-boolean-algebra-and-gates/lesson.m.md). **You get:** minimisation, the full adder, a 4-bit adder, two's complement and overflow.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $a, b$ | 4-bit operands | |
| $c_i, c_o$ | carry in and out | |

```python
from circuits import schematic

schematic([
    'terminal -1,6 @left a',
    'terminal -1,5 @left b',
    'terminal -1,3 @left c_i',
    'wire -1,6 1.5,6',
    'wire -1,5 1.5,5',
    'xor 3,5.5',
    'wire 4.5,5.5 6,5.5',
    'wire -1,3 5,3',
    'wire 5,3 5,4.5',
    'wire 5,4.5 6,4.5',
    'xor 7.5,5',
    'terminal 9,5 @right s',
    'and 7.5,1.5',
    'wire 5,3 5,2',
    'wire 5,2 6,2',
    'wire 5.5,5.5 5.5,1',
    'wire 5.5,1 6,1',
    'and 3,0',
    'wire 0,6 0,0.5',
    'wire 0,0.5 1.5,0.5',
    'wire 0.5,5 0.5,-0.5',
    'wire 0.5,-0.5 1.5,-0.5',
    'wire 4.5,0 9.5,0',
    'wire 9,1.5 9.5,1.5',
    'wire 9.5,1.5 9.5,1',
    'or 11,0.5',
    'terminal 12.5,0.5 @right c_o',
], 'Full adder')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

One column of a binary addition takes two bits and a carry and gives a sum bit and a carry:

$$s = a \oplus b \oplus c_i, \qquad c_o = ab + c_i(a \oplus b) \tag{1}$$

Chaining $n$ of them gives a **ripple-carry adder**; its delay grows with $n$, since the carry crosses every stage.

In $n$ bits, **two's complement** represents $-x$ by $2^n - x$, that is $\bar x + 1$. The same adder then subtracts. A signed result is wrong (**overflow**) when the carry into the top bit differs from the carry out of it.

**Minimisation** looks for the shortest sum of products equal to a truth table. For the majority function $c_o = ab + ac + bc$.

## Compute

```python
import numpy as np

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
n = np.arange(8)
c, b, a = n % 2, (n//2) % 2, n//4
s = a ^ b ^ c
co = (a & b) | (c & (a ^ b))
table = np.array([a, b, c, co, s])
print(table)
majority = (a & b) | (a & c) | (b & c)
```

```text
[[0 0 0 0 1 1 1 1]
 [0 0 1 1 0 0 1 1]
 [0 1 0 1 0 1 0 1]
 [0 0 0 1 0 1 1 1]
 [0 1 1 0 1 0 0 1]]
```

### Four bits

```python
def add4(x, y):
    c, s, cin = 0, 0, 0
    for k in range(4):
        a, b = (x >> k) & 1, (y >> k) & 1
        cin = c
        s = s + (1 << k)*(a ^ b ^ c)
        c = (a & b) | (c & (a ^ b))
    return s, cin != c, c          # sum, signed overflow, carry

def signed(u):
    return u - 16*(u > 7)

wrong, flagged = 0, 0
for x in range(16):
    for y in range(16):
        r, over, carry = add4(x, y)
        bad = signed(r) != signed(x) + signed(y)
        wrong += r + 16*carry != x + y
        flagged += bad != over
unsignedErrors = int(wrong)
print(f'unsignedErrors = {unsignedErrors}')
overflowMisses = int(flagged)
print(f'overflowMisses = {overflowMisses}')
r, over, _ = add4(7, (-3) % 16)
print(f'r = {r}, over = {int(over)}')
r2, over2, _ = add4(6, 5)
print(f'r2 = {r2}, over2 = {int(over2)}')
```

```text
unsignedErrors = 0
overflowMisses = 0
r = 4, over = 0
r2 = 11, over2 = 1
```

## Check

All 256 additions are right, and the overflow flag is raised exactly when the signed result is wrong.

```python
assert np.all(2*co + s == a + b + c), '(1)'
assert np.all(majority == co), 'minimised carry'
assert unsignedErrors == 0 and overflowMisses == 0, 'adder'
assert r == 4 and not over and over2, 'examples'
print('all checks passed')
```

```text
all checks passed
```

### Answer

With XOR, AND and OR for one bit, chained for more; negative numbers need no new hardware, only two's complement.

## Limits

- **Ripple carry is slow** for wide words; carry look-ahead trades gates for speed.

## Exercises

1. Two's complement of 5 in 8 bits?
2. Range of 8-bit signed numbers?
3. Worst-case delay of a 32-bit ripple adder at 100 ps per stage?

### Solutions

```python
print(f'1.  {256 - 5:d} = {256 - 5:08b}')
print('2.  -128 ... 127')
print(f'3.  {32*0.1:.1f} ns')
```

```text
1.  251 = 11111011
2.  -128 ... 127
3.  3.2 ns
```

## Summary

- $s = a\oplus b\oplus c$, $c_o = ab + c(a\oplus b)$.
- Overflow: carry into and out of the sign bit differ.

**Next:** [chapter 12.4](../04-latches-and-flip-flops/lesson.m.md) adds memory.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
