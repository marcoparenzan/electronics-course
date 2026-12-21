# 12.1 Boolean algebra and gates

**Question.** Can every logic function be built from one kind of gate?

**You need:** nothing beyond arithmetic. **You get:** truth tables, identities proved by enumeration, and everything from NAND.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $a, b, c$ | logic variables | 0 or 1 |
| $\bar a$, $ab$, $a+b$ | NOT, AND, OR | |

```python
from circuits import schematic

schematic([
    'terminal -1,4.5 @left a',
    'terminal -1,-0.5 @left b',
    'wire -1,4.5 4.5,4.5',
    'wire 0,4.5 0,2.5',
    'wire 0,2.5 0.5,2.5',
    'wire -1,-0.5 4.5,-0.5',
    'wire 0,-0.5 0,1.5',
    'wire 0,1.5 0.5,1.5',
    'nand 2,2',
    'wire 3.5,2 4,2',
    'wire 4,3.5 4,0.5',
    'wire 4,3.5 4.5,3.5',
    'wire 4,0.5 4.5,0.5',
    'nand 6,4',
    'nand 6,0',
    'wire 7.5,4 8,4',
    'wire 8,4 8,2.5',
    'wire 8,2.5 8.5,2.5',
    'wire 7.5,0 8,0',
    'wire 8,0 8,1.5',
    'wire 8,1.5 8.5,1.5',
    'nand 10,2',
    'wire 11.5,2 12.5,2',
    'terminal 12.5,2 @right y',
], 'Exclusive OR from four NAND gates')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

A logic variable takes two values, so an identity in $n$ variables can be **proved by trying all $2^n$ cases**. The most used:

$$\overline{ab} = \bar a + \bar b, \qquad \overline{a+b} = \bar a\,\bar b \quad \text{(De Morgan)} \tag{1}$$

$$a(b+c) = ab + ac, \qquad a + bc = (a+b)(a+c) \tag{2}$$

With $N(a,b) = \overline{ab}$:

$$\bar a = N(a,a), \quad ab = N(N(a,b),N(a,b)), \quad a+b = N(\bar a,\bar b) \tag{3}$$

$$a \oplus b = N\big(N(a,N(a,b)),\; N(b,N(a,b))\big) \tag{4}$$

## Compute

```python
import numpy as np

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
n = np.arange(8)
c, b, a = (n % 2) == 1, ((n//2) % 2) == 1, (n//4) == 1
morgan = bool(np.all(~(a & b) == (~a | ~b)) and np.all(~(a | b) == (~a & ~b)))
print(f'morgan = {morgan}')
distrib = bool(np.all((a & (b | c)) == ((a & b) | (a & c))) and np.all((a | (b & c)) == ((a | b) & (a | c))))
print(f'distrib = {distrib}')
```

```text
morgan = True
distrib = True
```

```python
def N(x, y):
    return ~(x & y)

n1 = N(a, b)
xorFromNand = N(N(a, n1), N(b, n1))
table = np.array([a, b, N(a, a), N(N(a, b), N(a, b)), N(N(a, a), N(b, b)), xorFromNand]).astype(int)
print(table)
```

```text
[[0 0 0 0 1 1 1 1]
 [0 0 1 1 0 0 1 1]
 [1 1 1 1 0 0 0 0]
 [0 0 0 0 0 0 1 1]
 [0 0 1 1 1 1 1 1]
 [0 0 1 1 1 1 0 0]]
```

## Check

Equations (3) and (4) agree with the built-in operators on every input.

```python
assert morgan and distrib, '(1), (2)'
assert np.all(N(a, a) == ~a) and np.all(N(n1, n1) == (a & b)) and np.all(N(N(a, a), N(b, b)) == (a | b)), '(3)'
assert np.all(xorFromNand == (a != b)), '(4)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes: NAND alone gives NOT, AND and OR, therefore any function. NOR does the same.

## Limits

- **Logic ignores time**: real gates have delay and can produce short glitches (chapter 12.2).

## Exercises

1. Simplify $ab + a\bar b$.
2. How many different functions of 2 variables exist?
3. NOT from NOR?

### Solutions

```python
print(f'1.  a;  check: {int(np.all(((a & b) | (a & ~b)) == a)):d}')
print(f'2.  2^(2^2) = {2**(2**2):d}')
print('3.  NOR(a, a)')
```

```text
1.  a;  check: 1
2.  2^(2^2) = 16
3.  NOR(a, a)
```

## Summary

- Prove identities by enumeration.
- NAND is universal.

**Next:** [chapter 12.2](../02-gates-from-transistors/lesson.m.md) builds the gate.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
