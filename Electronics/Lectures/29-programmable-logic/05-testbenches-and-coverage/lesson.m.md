# 29.5 Simulation and testbenches: how many vectors find a bug

**Question.** A design is checked in simulation by a testbench that applies inputs and compares the outputs with a reference model. How many random vectors find a bug that appears only for one input pattern in 32? How many does the same kind of bug need in a 32-bit adder, where the pattern is one in $2^{33}$? What does an exhaustive test cost, and what takes its place when it is too long?

**You need:** [chapter 29.2](../02-adders-carry-chains-and-logic-depth/lesson.m.md) (adders and logic depth) and [chapter 29.3](../03-registers-state-machines-and-clocked-simulation/lesson.m.md) (registers and state machines). **You get:** a 4-bit lookahead adder with one missing term, the failing inputs found by the exhaustive test, the probability and the number of random vectors to find it, the first vector of a fixed pseudo-random sequence that does, and the same figures for 8 and 32 bits.

## The circuit

The lookahead adder of 29.2 with the last carry written **without** the term $p_3p_2p_1p_0c_0$:

$$c_4' = g_3 + p_3g_2 + p_3p_2g_1 + p_3p_2p_1g_0$$

The sum bits are right; only the carry out is wrong, and only when the four propagates are 1 and $c_0 = 1$.

| Symbol | Meaning | Value |
|---|---|---|
| width | adder under test | 4, 8, 32 bits |
| vectors | inputs $a, b, c_0$ | $2^{2n+1}$ in all |
| generator | pseudo-random vectors | $x \leftarrow (75x + 74) \bmod 65537$, start 1 |

The generator is **chosen for the lesson**: a small integer recurrence that gives the same sequence in the three languages.

## Equations

**Failing fraction.** With $F$ failing vectors among $V = 2^{2n+1}$ the fraction is $p = F/V$; for the missing term, $F = 2^n$ ($b = \bar a$ and $c_0 = 1$), so

$$p = \frac{2^n}{2^{2n+1}} = 2^{-(n+1)} \tag{1}$$

**Random vectors.** The probability to see the bug in $N$ independent vectors is $1 - (1-p)^N$, and the number for a confidence $C$ is

$$N_C = \left\lceil \frac{\ln(1 - C)}{\ln(1 - p)} \right\rceil \tag{2}$$

**Exhaustive.** $V$ vectors: $2^9 = 512$ at 4 bits, $2^{17}$ at 8, $2^{65}$ at 32 (not possible: at $10^9$ vectors per second, $10^{3}$ years).

## Compute

```matlab
bit = @(x, j) mod(floor(x/2^j), 2);
function r = buggy(a, b, c0)
  g = zeros(1,4);  p = zeros(1,4);
  for j = 0:3
    aj = mod(floor(a/2^j), 2);  bj = mod(floor(b/2^j), 2);
    g(j+1) = aj*bj;  p(j+1) = mod(aj + bj, 2);
  end
  c4 = g(4) | (p(4) & g(3)) | (p(4) & p(3) & g(2)) | (p(4) & p(3) & p(2) & g(1));
  c3 = g(3) | (p(3) & g(2)) | (p(3) & p(2) & g(1)) | (p(3) & p(2) & p(1) & c0);
  c2 = g(2) | (p(2) & g(1)) | (p(2) & p(1) & c0);
  c1 = g(1) | (p(1) & c0);
  c = [c0 c1 c2 c3];
  r = c4*16;
  for j = 0:3
    r = r + mod(p(j+1) + c(j+1), 2)*2^j;
  end
end
fails = 0;
for a = 0:15
  for b = 0:15
    for c0 = 0:1
      fails = fails + (buggy(a, b, c0) ~= a + b + c0);
    end
  end
end
p4 = fails/512;
printf('exhaustive: %d failing vectors of 512 (%.2f %%), 2^-(n+1) = %.4f\n', fails, 100*p4, 2^-5)
x = 1;  first = 0;  hits100 = 0;
for t = 1:100
  v = mod(x, 512);
  a = mod(v, 16);  b = mod(floor(v/16), 16);  c0 = floor(v/256);
  bad = buggy(a, b, c0) ~= a + b + c0;
  if bad && first == 0, first = t; end
  hits100 = hits100 + bad;
  x = mod(75*x + 74, 65537);
end
printf('pseudo-random vectors: first failure at vector %d, %d failures in 100\n', first, hits100)
disp(' ')
disp('width   p            P(100 vectors)   N for 95 %    exhaustive vectors')
for n = [4 8 16 32]
  p = 2^-(n+1);
  printf('%5d  %.3e  %14.4f  %12.0f  %.3e\n', n, p, 1-(1-p)^100, ceil(log(0.05)/log(1-p)), 2^(2*n+1))
end
printf('exhaustive 32 bits at 1e9 vectors/s: %.2e years\n', 2^65/1e9/3600/24/365)
```

```text
exhaustive: 16 failing vectors of 512 (3.12 %), 2^-(n+1) = 0.0312
pseudo-random vectors: first failure at vector 29, 1 failures in 100
 
width   p            P(100 vectors)   N for 95 %    exhaustive vectors
    4  3.125e-02          0.9582            95  5.120e+02
    8  1.953e-03          0.1776          1533  1.311e+05
   16  7.629e-06          0.0008        392656  8.590e+09
   32  1.164e-10          0.0000   25733144284  3.689e+19
exhaustive 32 bits at 1e9 vectors/s: 1.17e+03 years
```

The exhaustive test of the 4-bit adder finds **16** failing vectors among 512 (3.12 %, equation 1). The fixed pseudo-random sequence finds the first at vector **29** and has only one failure in its first 100 vectors, where the expected number is 3.1: random is a probability, not a guarantee. With $p = 2^{-5}$ the probability to find the bug in 100 random vectors is 0.958 and 95 % takes **95** vectors; at 8 bits $p = 0.00195$ and 100 vectors find it with probability 0.178 (1 533 for 95 %); at 16 bits 392 656 vectors; at 32 bits $p = 1.16\cdot10^{-10}$ and **2.6·10¹⁰** vectors. The exhaustive test of 32 bits is $2^{65}$ vectors: about **1 200 years** at $10^9$ per second.

## Check

```matlab
assert(fails == 16 && abs(p4 - 2^-5) < 1e-15, 'exhaustive')
assert(first == 29 && hits100 == 1, 'pseudo-random sequence')
assert(ceil(log(0.05)/log(1-2^-5)) == 95 && abs(1-(1-2^-5)^100 - 0.9582) < 1e-4 && ceil(log(0.05)/log(1-2^-9)) == 1533, 'random vectors')
assert(abs(2^65/1e9/3600/24/365 - 1170) < 5, 'exhaustive 32 bits')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A bug that shows only for one input pattern in $2^{n+1}$ is found by random vectors with the probability of equation (2): easy at 4 bits (95 vectors), hard at 16 bits (400 000) and out of reach at 32 bits (25 billion), while the exhaustive test is possible only for the small block (512 vectors at 4 bits) and not for the whole word. A testbench therefore has three parts: the **exhaustive** test of the small blocks, the **directed** vectors of the corner cases of the larger ones (all propagates equal 1 with a carry in: $a = \bar b$ and $c_0 = 1$, which finds this bug at any width with one vector), and the random vectors for what nobody thought of. The reference model must be independent of the design (here the plain sum `a + b + c0`).

## Limits

- The bug is one chosen term; real bugs are of every kind (a wrong reset, a missing case of the state machine, a timing error) and their probabilities are not known.
- Independent random vectors are assumed; the generator here is a short recurrence (period 65 536) and its sequence is correlated, which is the reason that the first 100 vectors have one failure and not three.
- A reference model written by the same person who wrote the design has the same misunderstandings: the test finds the differences between the two, not the errors of the specification.
- The simulation is at the level of the logic; the timing of 29.4, glitches and the physical device are not in it, and the results on the device can differ.
- Coverage by lines or states of a design (which parts the test has exercised) is a different measure from the failing fraction and is not computed here.

## Exercises

1. How many random vectors give 99 % probability to find the bug of the 4-bit adder?
2. What is the single directed vector that finds the bug for $n$ = 32?
3. If the bug appears for $a = 5$ and any $b$ (one input in 16 at 4 bits, $c_0$ free), what is $p$ and the number of vectors for 95 %?

### Solutions

1. $\lceil\ln0.01/\ln(1 - 1/32)\rceil = 145$.
2. $a$ = 0xAAAAAAAA, $b$ = 0x55555555 (all the propagates 1) and $c_0 = 1$.
3. $p = 1/16$, and $\lceil\ln0.05/\ln(15/16)\rceil = 47$.
