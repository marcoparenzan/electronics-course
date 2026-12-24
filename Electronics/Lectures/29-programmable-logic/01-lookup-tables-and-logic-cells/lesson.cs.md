# 29.1 Lookup tables: a function is a memory

**Question.** The cell of a programmable logic device is a small memory, a lookup table (LUT): how is a Boolean function turned into the bits that configure it, and how is it evaluated? How many $k$-input LUTs does a function of $n$ inputs need in general, and how many does a structured one need (an AND, a parity)? How many configuration bits is that?

**You need:** [chapter 12.1](../../12-digital-electronics/01-boolean-algebra-and-gates/lesson.m.md) (Boolean algebra and gates) and [chapter 12.3](../../12-digital-electronics/03-combinational-circuits/lesson.m.md) (combinational circuits). **You get:** the configuration word of a LUT for a given truth table (the full adder as an example), the check of a LUT against arithmetic, and the count of LUTs and bits for generic and for structured functions of 4 to 32 inputs.

## The circuit

There is no analogue circuit: a LUT with $k$ inputs is a memory of $2^k$ bits whose address is the inputs and whose content is the output.

| Symbol | Meaning | Value |
|---|---|---|
| $k$ | inputs of a LUT | 4 (so 16 bits) |
| $n$ | inputs of the function | 4 to 32 |
| majority, parity | full-adder carry and sum | 3 inputs |

The size of the LUT is **chosen for the lesson**; devices have 4 to 6 inputs.

## Equations

**Configuration word.** For a function $f$ of $k$ inputs the bit $i$ of the word is $f$ evaluated with the inputs equal to the bits of $i$:

$$\mathrm{init} = \sum_{i=0}^{2^k-1} f(i)\,2^i \tag{1}$$

and the LUT evaluates $f$ by reading bit $i$ of the word.

**A generic function of $n > k$ inputs.** Split on the $n-k$ extra inputs (Shannon): $2^{n-k}$ LUTs for the cofactors and a tree of 2:1 multiplexers, each of 3 inputs and so one LUT, $2^{n-k}-1$ of them:

$$N_{generic} = 2^{n-k} + 2^{n-k} - 1 = 2^{n-k+1} - 1 \tag{2}$$

**A structured function.** An AND, an OR or a parity of $n$ inputs is a tree in which each LUT takes $k$ signals and gives one, so it removes $k-1$ of them:

$$N_{tree} = \left\lceil \frac{n-1}{k-1} \right\rceil \tag{3}$$

## Compute

```ndsharp
int k = 4;
Func<int, int> maj = i => ((i & 1) + ((i >> 1) & 1) + ((i >> 2) & 1)) >= 2 ? 1 : 0;
Func<int, int> par = i => ((i & 1) + ((i >> 1) & 1) + ((i >> 2) & 1)) % 2;
int initc = 0, inits = 0;
for (int i = 0; i < 8; i++) { initc += maj(i) << i; inits += par(i) << i; }
Console.WriteLine($"carry (majority) = 0x{initc:X2}, sum (parity) = 0x{inits:X2}");
Func<int, int, int> lut = (w, i) => (w >> i) & 1;
int ok = 0;
for (int a = 0; a < 2; a++)
    for (int b = 0; b < 2; b++)
        for (int c = 0; c < 2; c++)
        {
            int i = a + 2*b + 4*c;
            int s = lut(inits, i) + 2*lut(initc, i);
            if (s == a + b + c) ok++;
        }
Console.WriteLine($"full adder through the two LUTs: {ok} of 8 inputs agree with a+b+c");

Console.WriteLine();
Console.WriteLine(" n   generic   tree   bits(generic)  bits(tree)");
foreach (var n in new[] { 4, 5, 6, 8, 10, 16, 32 })
{
    long ng = n <= k ? 1 : (1L << (n - k + 1)) - 1;
    int nt = (int)Math.Ceiling((n - 1.0)/(k - 1));
    Console.WriteLine($"{n,2}  {ng,8}  {nt,5}  {ng*16,13}  {nt*16,10}");
}
var nv = Arange(4, 17.0);
var g = nv.Map(n => n <= k ? 1.0 : Math.Pow(2, n - k + 1) - 1);
var t = nv.Map(n => Math.Ceiling((n - 1)/(k - 1.0)));
NewFigure();
Semilogy(nv, g, "#2a78d6", 2, label: "generic");
Semilogy(nv, t, "#eb6834", 2, label: "tree");
XLabel("inputs of the function n"); YLabel("4-input LUTs");
Title("A generic function against a tree: exponential and linear");
ShowFigure();
```

```text
carry (majority) = 0xE8, sum (parity) = 0x96
full adder through the two LUTs: 8 of 8 inputs agree with a+b+c

 n   generic   tree   bits(generic)  bits(tree)
 4         1      1             16          16
 5         3      2             48          32
 6         7      2            112          32
 8        31      3            496          48
10       127      3           2032          48
16      8191      5         131056          80
32  536870911     11     8589934576         176
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The majority of three inputs (the carry of a full adder) is the word **0xE8** and the parity (its sum) is **0x96**; read through the two LUTs, all **8 of 8** input combinations give $a+b+c$. For a function of $n$ inputs with 4-input LUTs, the Shannon construction needs 1, 3, 7, 31, 127, 8 191 and 536 870 911 LUTs for $n$ = 4, 5, 6, 8, 10, 16 and 32, while a tree (AND, parity) needs 1, 2, 2, 3, 3, 5 and **11**: for $n$ = 32 that is 176 bits against 8.6·10⁹.

## Check

```ndsharp
Check(initc == 0xE8 && inits == 0x96 && ok == 8, "full adder words");
Check(Math.Pow(2, 8 - k + 1) - 1 == 31 && Math.Pow(2, 16 - k + 1) - 1 == 8191 && Math.Ceiling(31/3.0) == 11 && Math.Ceiling(15/3.0) == 5, "counts");
Check(g[6] == 127 && t[6] == 3 && g.Zip(t, (x, y) => x >= y).All(b => b), "curves");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A LUT is a memory that holds the truth table: any function of $k$ inputs fits, whatever its complexity, and the configuration word is read off the table (0xE8 and 0x96 for the carry and the sum of a full adder). The cost of a function of more inputs depends on its structure: a generic one grows as $2^n$ (equation 2, an upper bound by this construction), but the functions that a design is made of (AND, parity, adders, comparators) are trees or chains and grow linearly (equation 3), which is why a device with thousands of 4-input LUTs can hold a processor.

## Limits

- Equation (2) is an upper bound from one construction; a particular function may need fewer cells, and finding the minimum is a hard problem the tools solve by heuristics.
- The count ignores the flip-flop that sits beside each LUT, the carry chains and the dedicated multipliers, which make arithmetic much cheaper than a tree of LUTs.
- The size $k = 4$ is a choice; with 6 inputs the tree for 32 inputs has 7 cells, with a slower cell.
- Routing, not the LUTs, takes most of the area and the delay of a real device (chapter 29.4).

## Exercises

1. What is the word of the 3-input AND in a LUT of 3 inputs?
2. How many 6-input LUTs does a parity of 32 inputs need?
3. How many LUTs does a generic 7-input function need with $k$ = 4, and how many bits?

### Solutions

1. Only $i = 7$ gives 1: the word is $2^7 = $ **0x80**.
2. $\lceil31/5\rceil = 7$.
3. $2^{7-4+1} - 1 = 15$ LUTs and $15\cdot16 = 240$ bits.
