# 29.2 Adders in a programmable device: ripple, carry chain and lookahead

**Question.** An adder of $n$ bits written as $n$ full adders waits for the carry to cross all the cells: how long does it take, in a device where every LUT is followed by a routing hop? How much does a dedicated carry chain gain, and what depth does a carry-lookahead tree have? Does the lookahead give the same sums as the ripple?

**You need:** [chapter 29.1](../01-lookup-tables-and-logic-cells/lesson.m.md) (lookup tables) and [chapter 12.3](../../12-digital-electronics/03-combinational-circuits/lesson.m.md) (combinational circuits). **You get:** the delay and the maximum clock of a ripple adder made of LUTs, of an adder with a carry chain and of a lookahead tree, for 8 to 64 bits, and the exhaustive check of the lookahead equations on 4 bits.

## The circuit

A chain of full adders, each with the generate $g_j = a_jb_j$ and the propagate $p_j = a_j\oplus b_j$ of its bit:

$$c_{j+1} = g_j + p_jc_j,\qquad s_j = p_j\oplus c_j$$

| Symbol | Meaning | Value |
|---|---|---|
| $t_{lut}$ | delay of a LUT | 0.5 ns |
| $t_{route}$ | routing hop between two cells | 1.0 ns |
| $t_{carry}$ | dedicated carry, per bit | 0.05 ns |
| group | inputs of a lookahead cell | 4 |

The delays are **chosen for the lesson**; they are of the order of those of a small device, and the data sheet or the tool report gives the real ones.

## Equations

**Ripple in LUTs.** The carry crosses $n$ cells, each a LUT and a hop:

$$t_{ripple} = n\,(t_{lut} + t_{route}) \tag{1}$$

**Carry chain.** One LUT and one hop to enter, then $t_{carry}$ per bit, and one LUT to leave: $t_{chain} = (t_{lut} + t_{route}) + n\,t_{carry} + t_{lut}$.

**Lookahead.** Four bits at once: $c_4 = g_3 + p_3g_2 + p_3p_2g_1 + p_3p_2p_1g_0 + p_3p_2p_1p_0c_0$. A tree with groups of 4 has $L = \lceil\log_4n\rceil$ levels, up and down, and

$$t_{look} = (2 + 2L)(t_{lut} + t_{route}) \tag{2}$$

for the $p, g$ cell, $L$ levels up, $L$ levels down and the sum. The maximum clock of a path is $1/t$.

## Compute

```ndsharp
double tl = 0.5, tr = 1.0, tc = 0.05; int grp = 4;
Console.WriteLine("bits  ripple (ns)  chain (ns)  lookahead (ns)  levels  fmax ripple/chain/look (MHz)");
foreach (var n in new[] { 8, 16, 32, 64 })
{
    var trip = n*(tl + tr);
    var tch = (tl + tr) + n*tc + tl;
    int L = (int)Math.Ceiling(Math.Log(n)/Math.Log(grp) - 1e-12);
    var tlk = (2 + 2*L)*(tl + tr);
    Console.WriteLine($"{n,4}  {trip,11:0.0}  {tch,10:0.00}  {tlk,14:0.0}  {L,6}  {1e3/trip,6:0} / {1e3/tch,5:0} / {1e3/tlk,5:0}");
}

Func<int, int, int> bit = (x, j) => (x >> j) & 1;
int good = 0;
for (int a = 0; a < 16; a++)
    for (int b = 0; b < 16; b++)
        for (int c0 = 0; c0 < 2; c0++)
        {
            var g = new int[4]; var p = new int[4];
            for (int j = 0; j < 4; j++) { g[j] = bit(a, j) & bit(b, j); p[j] = bit(a, j) ^ bit(b, j); }
            var c = new int[5]; c[0] = c0;
            c[1] = g[0] | (p[0] & c0);
            c[2] = g[1] | (p[1] & g[0]) | (p[1] & p[0] & c0);
            c[3] = g[2] | (p[2] & g[1]) | (p[2] & p[1] & g[0]) | (p[2] & p[1] & p[0] & c0);
            c[4] = g[3] | (p[3] & g[2]) | (p[3] & p[2] & g[1]) | (p[3] & p[2] & p[1] & g[0]) | (p[3] & p[2] & p[1] & p[0] & c0);
            int s = c[4] << 4;
            for (int j = 0; j < 4; j++) s += (p[j] ^ c[j]) << j;
            if (s == a + b + c0) good++;
        }
Console.WriteLine($"lookahead against a+b+c0: {good} of 512 agree");
var nv = new[] { 8.0, 16, 32, 64 };
NewFigure();
Plot(nv.Map(n => Math.Log2(n)), nv.Map(n => n*(tl + tr)), "#2a78d6", 2, label: "ripple");
Plot(nv.Map(n => Math.Log2(n)), nv.Map(n => (tl + tr) + n*tc + tl), "#eb6834", 2, label: "carry chain");
Plot(nv.Map(n => Math.Log2(n)), nv.Map(n => (2 + 2*Math.Ceiling(Math.Log(n)/Math.Log(grp) - 1e-12))*(tl + tr)), "#8c8c8c", 2, label: "lookahead");
XLabel("log2 of the bits"); YLabel("delay (ns)");
Title("Adder delay: ripple, carry chain, lookahead");
ShowFigure();
```

```text
bits  ripple (ns)  chain (ns)  lookahead (ns)  levels  fmax ripple/chain/look (MHz)
   8         12.0        2.40             9.0       2      83 /   417 /   111
  16         24.0        2.80             9.0       2      42 /   357 /   111
  32         48.0        3.60            12.0       3      21 /   278 /    83
  64         96.0        5.20            12.0       3      10 /   192 /    83
lookahead against a+b+c0: 512 of 512 agree
```

![Figure 1](lesson.cs_images/cell-002-1.png)

With LUTs and routing only, the ripple takes 12.0, 24.0, 48.0 and **96.0 ns** for 8, 16, 32 and 64 bits (83 to 10 MHz). The dedicated carry chain takes 2.40, 2.80, 3.60 and **5.20 ns** (417 to 192 MHz). The lookahead tree has 2, 2, 3 and 3 levels and takes 9.0, 9.0, 12.0 and 12.0 ns: it is much faster than the ripple in LUTs and slower than the carry chain at these widths. The chain becomes slower than the 3-level tree only beyond $2 + 0.05\,n = 12$, i.e. **200 bits**. The lookahead equations agree with $a + b + c_0$ for all **512** inputs of 4 bits.

## Check

```ndsharp
Check(Abs(64*(tl + tr) - 96) < 1e-9 && Abs((tl + tr) + 64*tc + tl - 5.2) < 1e-9 && Abs((2 + 2*3)*(tl + tr) - 12) < 1e-9, "delays");
Check(Math.Ceiling(Math.Log(16)/Math.Log(4) - 1e-12) == 2 && Math.Ceiling(Math.Log(32)/Math.Log(4)) == 3 && Abs((tl + tr) + tl + 200*tc - 12) < 1e-9, "levels and crossover");
Check(good == 512, "lookahead");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The carry of a ripple adder crosses every bit, so the delay grows as $n$, and in a device where every cell is followed by a hop (1.5 ns here) a 64-bit adder is a 10 MHz path. The dedicated carry chain is a wire of its own with 0.05 ns per bit: it is why synthesis tools map an adder on it and not on LUTs. A lookahead tree makes the depth grow as $\log n$ (equation 2) and has the same sums (512 of 512), but each level costs a LUT and a hop; it wins over the chain only for very wide words or when no chain exists. A path is slow because of its depth in cells, not because of its logic.

## Limits

- The delays are invented and equal for every bit; real routing has a spread of a factor of two or more between nets, and the tool gives the delay after placement.
- The lookahead tree is counted at two levels per group of 4 and one cell for the sum, without the extra fan-out of the group signals.
- The exhaustive check covers only 4 bits (512 cases); for wider words the equations are the same, but the proof is by induction and the tests are by sample.
- The chain makes the carry local to a column of cells: the placement of a wide adder is constrained, and a chain that must cross a boundary of the device is slower.
- The registers before and after the adder (setup and clock-to-output times) are not in the delay (chapter 29.4).

## Exercises

1. What is the delay of a 24-bit carry chain?
2. How many levels has a lookahead tree of 256 bits with groups of 4, and its delay?
3. At what width does the 4-bit lookahead tree of 2 levels beat the ripple in LUTs?

### Solutions

1. $1.5 + 24\cdot0.05 + 0.5 = 3.2$ ns.
2. $\log_4256 = 4$ levels and $(2 + 8)\cdot1.5 = 15$ ns.
3. $n\cdot1.5 > 9$ gives $n > 6$: from 7 bits (a width where the tree has 2 levels, $n \le 16$).
