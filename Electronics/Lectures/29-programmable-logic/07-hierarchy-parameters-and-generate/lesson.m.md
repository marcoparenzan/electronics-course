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

```matlab
% structural adder: half adder inside full adder inside N-bit adder
N = 6;
bad = 0;  cnt = 0;
for a = 0:2^N-1
  for b = 0:2^N-1
    for ci = 0:1
      c = ci;  s = 0;
      for i = 0:N-1
        ai = mod(floor(a/2^i), 2);  bi = mod(floor(b/2^i), 2);
        s1 = mod(ai + bi, 2);  c1 = ai*bi;      % half adder 1
        sm = mod(s1 + c, 2);   c2 = s1*c;       % half adder 2
        c = max(c1, c2);                         % OR
        s = s + sm*2^i;
      end
      s = s + c*2^N;
      bad = bad + (s ~= a + b + ci);
      cnt = cnt + 1;
    end
  end
end
printf('%d-bit structural adder: %d mismatches in %d inputs\n', N, bad, cnt)
disp(' ')
disp(' N   gates   carry depth   chain AND depth   tree AND depth   AND gates')
for n = [4 8 16 32 64]
  printf('%2d   %5d   %11d   %15d   %14d   %9d\n', n, 5*n, 2*n, n-1, ceil(log2(n)), n-1)
end
printf('half adder %d gates, full adder %d gates\n', 2, 2*2 + 1)
nv = 1:64;
figure
plot(nv, nv - 1, 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
hold on
plot(nv, ceil(log2(nv)), 'Color', [0.922 0.408 0.204], 'LineWidth', 2)
xlabel('inputs N'), ylabel('depth (gate delays)')
title('AND of N bits: chain against tree')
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

![Figure 1](lesson.m_images/cell-002-1.png)

The structural adder, with the half adder inside the full adder inside the loop over the bits, agrees with $a + b + c_{in}$ for all **8 192** inputs of 6 bits. The hierarchy gives 2 gates for the half adder, **5** for the full adder and 20, 40, 80, 160 and 320 for 4, 8, 16, 32 and 64 bits; the carry depth is 8, 16, 32, 64 and 128 gate delays. An AND of $N$ inputs uses $N - 1$ gates in any case, with a depth of $N - 1$ as a chain and of **6** as a tree for $N$ = 64 (against 63).

## Check

```matlab
assert(bad == 0 && cnt == 8192, 'structural adder')
assert(5*64 == 320 && 2*64 == 128 && ceil(log2(64)) == 6 && ceil(log2(4)) == 2, 'counts')
assert(all(ceil(log2(nv)) <= nv - 1), 'tree is never deeper than the chain')
disp('all checks passed')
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
