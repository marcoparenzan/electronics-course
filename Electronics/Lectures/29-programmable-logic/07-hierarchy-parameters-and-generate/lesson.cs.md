# 29.7 Modular design: hierarchy, parameters and generate

**Question.** A hardware design is built from modules that instantiate other modules: a half adder inside a full adder inside an $N$-bit adder, with $N$ as a parameter. How are the gates and the depth counted from the hierarchy? Does the structural adder give the same sums as the arithmetic? How does a reduction (an AND of $N$ bits) written as a loop of instances compare with a chain and with a tree?

**You need:** [chapter 29.2](../02-adders-carry-chains-and-logic-depth/lesson.m.md) (adders and logic depth) and [chapter 29.6](../06-describing-hardware-combinational-and-sequential-blocks/lesson.m.md) (describing hardware). **You get:** the gate count and depth of the half adder, the full adder and the $N$-bit adder, the exhaustive check of a 6-bit structural adder, and the depth of an AND of $N$ bits as a chain and as a tree.

## The circuit

The hierarchy, in the style of a hardware language (illustrative):

```
module half_adder(a, b, s, c);        assign s = a ^ b; assign c = a & b;
module full_adder(a, b, ci, s, co);   half_adder h1(a, b, s1, c1); half_adder h2(s1, ci, s, c2); assign co = c1 | c2;
module adder #(N)(a, b, ci, s, co);   genvar i; generate for (i = 0; i < N; i++) full_adder fa(a[i], b[i], c[i], s[i], c[i+1]); endgenerate
```

| Item | Gates | Depth (gate delays) |
|---|---|---|
| half adder | XOR, AND | 1 |
| full adder | 2 half adders, 1 OR = 5 | sum 2, carry 3 |
| $N$-bit adder | $5N$ | carry chain: 2 per bit |

The gate counts are those of the structure above, each gate (XOR, AND, OR) counted as one; the delay unit is one gate.

## Equations

**Hierarchy.** Counts add through the levels: $G_{HA} = 2$, $G_{FA} = 2G_{HA} + 1 = 5$, $G_{adder}(N) = N\,G_{FA} = 5N$.

**Depth.** Inside a full adder the carry goes through the AND of the second half adder and the OR: two gate delays per bit, so the carry out of an $N$-bit ripple adder comes $2N$ gate delays after the carry in (the table counts these).

**Reduction.** An AND of $N$ bits with 2-input gates takes $N - 1$ gates in all cases; as a chain its depth is $N - 1$, as a balanced tree $\lceil\log_2N\rceil$.

## Compute

```ndsharp
int N = 6, bad = 0, cnt = 0;
for (int a = 0; a < (1 << N); a++)
    for (int b = 0; b < (1 << N); b++)
        for (int ci = 0; ci < 2; ci++)
        {
            int c = ci, s = 0;
            for (int i = 0; i < N; i++)
            {
                int ai = (a >> i) & 1, bi = (b >> i) & 1;
                int s1 = ai ^ bi, c1 = ai & bi;
                int sm = s1 ^ c, c2 = s1 & c;
                c = c1 | c2;
                s += sm << i;
            }
            s += c << N;
            if (s != a + b + ci) bad++;
            cnt++;
        }
Console.WriteLine($"{N}-bit structural adder: {bad} mismatches in {cnt} inputs");
Console.WriteLine();
Console.WriteLine(" N   gates   carry depth   chain AND depth   tree AND depth   AND gates");
foreach (var n in new[] { 4, 8, 16, 32, 64 })
    Console.WriteLine($"{n,2}   {5*n,5}   {2*n,11}   {n - 1,15}   {(int)Math.Ceiling(Math.Log2(n)),14}   {n - 1,9}");
Console.WriteLine($"half adder {2} gates, full adder {2*2 + 1} gates");
var nv = Arange(1, 65.0);
NewFigure();
Plot(nv, nv.Map(n => n - 1), "#2a78d6", 2, label: "chain");
Plot(nv, nv.Map(n => Math.Ceiling(Math.Log2(n))), "#eb6834", 2, label: "tree");
XLabel("inputs N"); YLabel("depth (gate delays)");
Title("AND of N bits: chain against tree");
ShowFigure();
```

```text
6-bit structural adder: 0 mismatches in 8192 inputs

 N   gates   carry depth   chain AND depth   tree AND depth   AND gates
 4      20             8                 3                2           3
 8      40            16                 7                3           7
16      80            32                15                4          15
32     160            64                31                5          31
64     320           128                63                6          63
half adder 2 gates, full adder 5 gates
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The structural adder, with the half adder inside the full adder inside the loop over the bits, agrees with $a + b + c_{in}$ for all **8 192** inputs of 6 bits. The hierarchy gives 2 gates for the half adder, **5** for the full adder and 20, 40, 80, 160 and 320 for 4, 8, 16, 32 and 64 bits; the carry depth is 8, 16, 32, 64 and 128 gate delays. An AND of $N$ inputs uses $N - 1$ gates in any case, with a depth of $N - 1$ as a chain and of **6** as a tree for $N$ = 64 (against 63).

## Check

```ndsharp
Check(bad == 0 && cnt == 8192, "structural adder");
Check(5*64 == 320 && 2*64 == 128 && Math.Ceiling(Math.Log2(64)) == 6 && Math.Ceiling(Math.Log2(4)) == 2, "counts");
Check(Enumerable.Range(0, nv.Length).All(i => Math.Ceiling(Math.Log2(nv[i])) <= nv[i] - 1), "tree is never deeper than the chain");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A design is a tree of instances: each module is described once and used many times, and the counts of gates and of delays add through the levels (5 gates per full adder, 2 gate delays of carry per bit). A parameter makes the same description a 4-bit or a 64-bit adder, and a `generate` loop is not a loop in time but a repetition in space: 64 copies of the full adder, all existing at once. The structure decides the speed, not the language: the same AND of 64 inputs is 63 gates deep as a chain and 6 as a tree, with the same number of gates, and the tools restructure only what the description lets them.

## Limits

- A gate is counted as one unit whatever its type and fan-in; a real device maps groups of gates in LUTs (chapter 29.1) and uses the carry chain (chapter 29.2), which changes both counts.
- The exhaustive test covers 6 bits; the equality for larger widths follows from the structure, but a test of 64 bits is only a sample (chapter 29.5).
- Parameters must be constants known when the design is built; a parameter that depends on a run-time value cannot generate hardware.
- The depth in gate delays ignores the wire delay, which in a device is larger than the gate delay (chapter 29.4).
- No timing of the clock, no registers: all the blocks of this lesson are combinational.

## Exercises

1. How many gates has a 12-bit structural adder?
2. What is the depth of an AND tree of 100 inputs?
3. How many full adders does a 4×4 array multiplier need (with the half adders counted as full)?

### Solutions

1. $5\cdot12 = 60$ gates.
2. $\lceil\log_2100\rceil = 7$.
3. A multiplier of $n\times n$ bits has $n(n-1)$ adders after the $n^2$ AND gates: $4\cdot3 = 12$ adders.
