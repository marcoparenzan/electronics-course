# 12.1 Boolean algebra and gates

**Question.** Can every logic function be built from one kind of gate?

**You need:** nothing beyond arithmetic. **You get:** truth tables, identities proved by enumeration, and everything from NAND.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $a, b, c$ | logic variables | 0 or 1 |
| $\bar a$, $ab$, $a+b$ | NOT, AND, OR | |

```matlab
schematic({
  'terminal -1,4.5 @left a'
  'terminal -1,-0.5 @left b'
  'wire -1,4.5 4.5,4.5'
  'wire 0,4.5 0,2.5'
  'wire 0,2.5 0.5,2.5'
  'wire -1,-0.5 4.5,-0.5'
  'wire 0,-0.5 0,1.5'
  'wire 0,1.5 0.5,1.5'
  'nand 2,2'
  'wire 3.5,2 4,2'
  'wire 4,3.5 4,0.5'
  'wire 4,3.5 4.5,3.5'
  'wire 4,0.5 4.5,0.5'
  'nand 6,4'
  'nand 6,0'
  'wire 7.5,4 8,4'
  'wire 8,4 8,2.5'
  'wire 8,2.5 8.5,2.5'
  'wire 7.5,0 8,0'
  'wire 8,0 8,1.5'
  'wire 8,1.5 8.5,1.5'
  'nand 10,2'
  'wire 11.5,2 12.5,2'
  'terminal 12.5,2 @right y'
}, 'Exclusive OR from four NAND gates')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

A logic variable takes two values, so an identity in $n$ variables can be **proved by trying all $2^n$ cases**. The most used:

$$\overline{ab} = \bar a + \bar b, \qquad \overline{a+b} = \bar a\,\bar b \quad \text{(De Morgan)} \tag{1}$$

$$a(b+c) = ab + ac, \qquad a + bc = (a+b)(a+c) \tag{2}$$

With $N(a,b) = \overline{ab}$:

$$\bar a = N(a,a), \quad ab = N(N(a,b),N(a,b)), \quad a+b = N(\bar a,\bar b) \tag{3}$$

$$a \oplus b = N\big(N(a,N(a,b)),\; N(b,N(a,b))\big) \tag{4}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
[c, b, a] = deal(mod(0:7, 2), mod(floor((0:7)/2), 2), floor((0:7)/4));
morgan = all(~(a & b) == (~a | ~b)) && all(~(a | b) == (~a & ~b))
distrib = all((a & (b | c)) == ((a & b) | (a & c))) && all((a | (b & c)) == ((a | b) & (a | c)))
```

```text
morgan = 1
distrib = 1
```

```matlab
N = @(x, y) ~(x & y);
n1 = N(a, b);  xorFromNand = N(N(a, n1), N(b, n1));
table = double([a; b; N(a,a); N(N(a,b), N(a,b)); N(N(a,a), N(b,b)); xorFromNand])
```

```text
table =

     0     0     0     0     1     1     1     1
     0     0     1     1     0     0     1     1
     1     1     1     1     0     0     0     0
     0     0     0     0     0     0     1     1
     0     0     1     1     1     1     1     1
     0     0     1     1     1     1     0     0
```

## Check

Equations (3) and (4) agree with the built-in operators on every input.

```matlab
assert(morgan && distrib, '(1), (2)')
assert(all(N(a,a) == ~a) && all(N(n1,n1) == (a & b)) && all(N(N(a,a), N(b,b)) == (a | b)), '(3)')
assert(all(xorFromNand == xor(a, b)), '(4)')
disp('all checks passed')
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

```matlab
printf('1.  a;  check: %d\n', all(((a & b) | (a & ~b)) == a))
printf('2.  2^(2^2) = %d\n', 2^(2^2))
printf('3.  NOR(a, a)\n')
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
