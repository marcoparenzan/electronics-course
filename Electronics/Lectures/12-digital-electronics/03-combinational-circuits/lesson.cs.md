# 12.3 Combinational circuits

**Question.** How do gates add numbers, including negative ones?

**You need:** [chapter 12.1](../01-boolean-algebra-and-gates/lesson.m.md). **You get:** minimisation, the full adder, a 4-bit adder, two's complement and overflow.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $a, b$ | 4-bit operands | |
| $c_i, c_o$ | carry in and out | |

```ndsharp
Schematic("Full adder",
    "terminal -1,6 @left a",
    "terminal -1,5 @left b",
    "terminal -1,3 @left c_i",
    "wire -1,6 1.5,6",
    "wire -1,5 1.5,5",
    "xor 3,5.5",
    "wire 4.5,5.5 6,5.5",
    "wire -1,3 5,3",
    "wire 5,3 5,4.5",
    "wire 5,4.5 6,4.5",
    "xor 7.5,5",
    "terminal 9,5 @right s",
    "and 7.5,1.5",
    "wire 5,3 5,2",
    "wire 5,2 6,2",
    "wire 5.5,5.5 5.5,1",
    "wire 5.5,1 6,1",
    "and 3,0",
    "wire 0,6 0,0.5",
    "wire 0,0.5 1.5,0.5",
    "wire 0.5,5 0.5,-0.5",
    "wire 0.5,-0.5 1.5,-0.5",
    "wire 4.5,0 9.5,0",
    "wire 9,1.5 9.5,1.5",
    "wire 9.5,1.5 9.5,1",
    "or 11,0.5",
    "terminal 12.5,0.5 @right c_o");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

One column of a binary addition takes two bits and a carry and gives a sum bit and a carry:

$$s = a \oplus b \oplus c_i, \qquad c_o = ab + c_i(a \oplus b) \tag{1}$$

Chaining $n$ of them gives a **ripple-carry adder**; its delay grows with $n$, since the carry crosses every stage.

In $n$ bits, **two's complement** represents $-x$ by $2^n - x$, that is $\bar x + 1$. The same adder then subtracts. A signed result is wrong (**overflow**) when the carry into the top bit differs from the carry out of it.

**Minimisation** looks for the shortest sum of products equal to a truth table. For the majority function $c_o = ab + ac + bc$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var n = Enumerable.Range(0, 8).ToArray();
var c = n.Map(x => x % 2);
var b = n.Map(x => (x/2) % 2);
var a = n.Map(x => x/4);
var s = n.Map(i => a[i] ^ b[i] ^ c[i]);
var co = n.Map(i => (a[i] & b[i]) | (c[i] & (a[i] ^ b[i])));
foreach (var row in new[] { a, b, c, co, s })
    Console.WriteLine(Show(row));
var majority = n.Map(i => (a[i] & b[i]) | (a[i] & c[i]) | (b[i] & c[i]));
```

```text
[0 0 0 0 1 1 1 1]
[0 0 1 1 0 0 1 1]
[0 1 0 1 0 1 0 1]
[0 0 0 1 0 1 1 1]
[0 1 1 0 1 0 0 1]
```

### Four bits

```ndsharp
(int sum, bool over, int carry) Add4(int x, int y)
{
    int c = 0, s = 0, cin = 0;
    for (int k = 0; k < 4; k++)
    {
        int a = (x >> k) & 1, b = (y >> k) & 1;
        cin = c;
        s = s + (1 << k)*(a ^ b ^ c);
        c = (a & b) | (c & (a ^ b));
    }
    return (s, cin != c, c);          // sum, signed overflow, carry
}

int Signed(int u) => u - 16*(u > 7 ? 1 : 0);

int wrong = 0, flagged = 0;
for (int x = 0; x < 16; x++)
    for (int y = 0; y < 16; y++)
    {
        var (sum, ov, carry) = Add4(x, y);
        var bad = Signed(sum) != Signed(x) + Signed(y);
        if (sum + 16*carry != x + y) wrong++;
        if (bad != ov) flagged++;
    }
var unsignedErrors = wrong;
Console.WriteLine($"unsignedErrors = {unsignedErrors}");
var overflowMisses = flagged;
Console.WriteLine($"overflowMisses = {overflowMisses}");
var (r, over, _) = Add4(7, 16 - 3);
Console.WriteLine($"r = {r}, over = {(over ? 1 : 0)}");
var (r2, over2, _) = Add4(6, 5);
Console.WriteLine($"r2 = {r2}, over2 = {(over2 ? 1 : 0)}");
```

```text
unsignedErrors = 0
overflowMisses = 0
r = 4, over = 0
r2 = 11, over2 = 1
```

## Check

All 256 additions are right, and the overflow flag is raised exactly when the signed result is wrong.

```ndsharp
Check(n.All(i => 2*co[i] + s[i] == a[i] + b[i] + c[i]), "(1)");
Check(n.All(i => majority[i] == co[i]), "minimised carry");
Check(unsignedErrors == 0 && overflowMisses == 0, "adder");
Check(r == 4 && !over && over2, "examples");
Console.WriteLine("all checks passed");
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

```ndsharp
Console.WriteLine($"1.  {256 - 5} = {Convert.ToString(256 - 5, 2).PadLeft(8, '0')}");
Console.WriteLine("2.  -128 ... 127");
Console.WriteLine($"3.  {32*0.1:F1} ns");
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
