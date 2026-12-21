# 12.1 Boolean algebra and gates

**Question.** Can every logic function be built from one kind of gate?

**You need:** nothing beyond arithmetic. **You get:** truth tables, identities proved by enumeration, and everything from NAND.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $a, b, c$ | logic variables | 0 or 1 |
| $\bar a$, $ab$, $a+b$ | NOT, AND, OR | |

```ndsharp
Schematic("Exclusive OR from four NAND gates",
    "terminal -1,4.5 @left a",
    "terminal -1,-0.5 @left b",
    "wire -1,4.5 4.5,4.5",
    "wire 0,4.5 0,2.5",
    "wire 0,2.5 0.5,2.5",
    "wire -1,-0.5 4.5,-0.5",
    "wire 0,-0.5 0,1.5",
    "wire 0,1.5 0.5,1.5",
    "nand 2,2",
    "wire 3.5,2 4,2",
    "wire 4,3.5 4,0.5",
    "wire 4,3.5 4.5,3.5",
    "wire 4,0.5 4.5,0.5",
    "nand 6,4",
    "nand 6,0",
    "wire 7.5,4 8,4",
    "wire 8,4 8,2.5",
    "wire 8,2.5 8.5,2.5",
    "wire 7.5,0 8,0",
    "wire 8,0 8,1.5",
    "wire 8,1.5 8.5,1.5",
    "nand 10,2",
    "wire 11.5,2 12.5,2",
    "terminal 12.5,2 @right y");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

A logic variable takes two values, so an identity in $n$ variables can be **proved by trying all $2^n$ cases**. The most used:

$$\overline{ab} = \bar a + \bar b, \qquad \overline{a+b} = \bar a\,\bar b \quad \text{(De Morgan)} \tag{1}$$

$$a(b+c) = ab + ac, \qquad a + bc = (a+b)(a+c) \tag{2}$$

With $N(a,b) = \overline{ab}$:

$$\bar a = N(a,a), \quad ab = N(N(a,b),N(a,b)), \quad a+b = N(\bar a,\bar b) \tag{3}$$

$$a \oplus b = N\big(N(a,N(a,b)),\; N(b,N(a,b))\big) \tag{4}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var n = Enumerable.Range(0, 8).ToArray();
var c = n.Map(x => (x % 2) == 1);
var b = n.Map(x => ((x/2) % 2) == 1);
var a = n.Map(x => (x/4) == 1);
var morgan = n.All(i => !(a[i] & b[i]) == (!a[i] | !b[i])) && n.All(i => !(a[i] | b[i]) == (!a[i] & !b[i]));
Console.WriteLine($"morgan = {morgan}");
var distrib = n.All(i => (a[i] & (b[i] | c[i])) == ((a[i] & b[i]) | (a[i] & c[i]))) && n.All(i => (a[i] | (b[i] & c[i])) == ((a[i] | b[i]) & (a[i] | c[i])));
Console.WriteLine($"distrib = {distrib}");
```

```text
morgan = True
distrib = True
```

```ndsharp
bool[] N(bool[] x, bool[] y) => x.Map(y, (p, q) => !(p & q));

var n1 = N(a, b);
var xorFromNand = N(N(a, n1), N(b, n1));
foreach (var row in new[] { a, b, N(a, a), N(N(a, b), N(a, b)), N(N(a, a), N(b, b)), xorFromNand })
    Console.WriteLine(Show(row.Map(v => v ? 1 : 0)));
```

```text
[0 0 0 0 1 1 1 1]
[0 0 1 1 0 0 1 1]
[1 1 1 1 0 0 0 0]
[0 0 0 0 0 0 1 1]
[0 0 1 1 1 1 1 1]
[0 0 1 1 1 1 0 0]
```

## Check

Equations (3) and (4) agree with the built-in operators on every input.

```ndsharp
Check(morgan && distrib, "(1), (2)");
Check(n.All(i => N(a, a)[i] == !a[i]) && n.All(i => N(n1, n1)[i] == (a[i] & b[i])) && n.All(i => N(N(a, a), N(b, b))[i] == (a[i] | b[i])), "(3)");
Check(n.All(i => xorFromNand[i] == (a[i] != b[i])), "(4)");
Console.WriteLine("all checks passed");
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

```ndsharp
Console.WriteLine($"1.  a;  check: {(n.All(i => ((a[i] & b[i]) | (a[i] & !b[i])) == a[i]) ? 1 : 0)}");
Console.WriteLine($"2.  2^(2^2) = {(int)Pow(2, 4)}");
Console.WriteLine("3.  NOR(a, a)");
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
