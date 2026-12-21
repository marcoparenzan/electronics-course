# 12.6 Digital to analogue

**Question.** How do resistors of only two values turn a binary number into a voltage, and how precise must they be?

**You need:** [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md) and [chapter 12.5](../05-counters-and-state-machines/lesson.m.md). **You get:** the R-2R ladder, solved, and its errors from mismatch.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | bits | 8 |
| $V_{ref}$ | reference | 2.56 V |
| $R, 2R$ | | 10 kΩ, 20 kΩ |

```matlab
schematic({
  'resistor -0.8,2 -0.8,0 @left 2R'
  'ground -0.8,0'
  'wire -0.8,2 1,2'
  'resistor 1,2 3,2 R'
  'resistor 3,2 5,2 R'
  'resistor 1,2 1,0 2R'
  'resistor 3,2 3,0 2R'
  'resistor 5,2 5,0 2R'
  'terminal 1,0 @below b_0'
  'terminal 3,0 @below b_1'
  'terminal 5,0 @below b_2'
  'wire 5,2 6.5,2'
  'terminal 6.5,2 @right v_o'
}, 'R-2R ladder, three bits shown')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Looking down the ladder from any node, the resistance is always $2R$ to either side: each node halves what comes from the previous one. By superposition

$$v_o = V_{ref}\sum_{k=0}^{N-1} \frac{b_k}{2^{N-k}} = V_{ref}\frac{D}{2^N} \tag{1}$$

One step is the **LSB**, $V_{ref}/2^N$. Two measures of error:

$$DNL_D = \frac{v_D - v_{D-1}}{LSB} - 1, \qquad INL_D = \frac{v_D - v_D^{ideal}}{LSB} \tag{2}$$

A $DNL$ below $-1$ means the output **goes down** when the code goes up.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
N = 8;  Vref = 2.56;  LSB = Vref/2^N;
function lines = ladder(D, rs, rb, Vref, N)
  lines = {sprintf('R0 n0 0 %.9g', rs(N))};
  for k = 0:N-1
    bit = mod(floor(D/2^k), 2);
    lines{end+1} = sprintf('V%d b%d 0 %.9g', k+1, k, Vref*bit);
    lines{end+1} = sprintf('R%d b%d n%d %.9g', k+1, k, k, rb(k+1));
    if k < N-1
      lines{end+1} = sprintf('R%d n%d n%d %.9g', 20+k, k, k+1, rs(k+1));
    end
  end
end
```

```matlab
randn('seed', 4);
ideal = {10e3*ones(1, N), 20e3*ones(1, N)};  ideal{1}(N) = 20e3;
r1 = ideal{1}.*(1 + 0.01*randn(1, N));  r2 = ideal{2}.*(1 + 0.01*randn(1, N));
for D = 0:255
  a = circuit_dc(ladder(D, ideal{1}, ideal{2}, Vref, N));  v(D+1) = at(a, 'n7');
  b = circuit_dc(ladder(D, r1, r2, Vref, N));  w(D+1) = at(b, 'n7');
end
dnl = diff(w)/LSB - 1;  inl = (w - (0:255)*LSB)/LSB;
```

```matlab
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(0:255, inl, 'Color', blue, 'LineWidth', 2); ylabel('INL (LSB)'); title('1% resistors in an 8-bit ladder')
subplot(2,1,2); plot(1:255, dnl, 'Color', orange); ylabel('DNL (LSB)'); xlabel('code')
worstINL = max(abs(inl))
worstDNL = max(abs(dnl))
[m, code] = max(abs(dnl));  code
```

```text
worstINL = 0.4622
worstDNL = 0.5646
code = 192
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The ideal ladder gives (1) for all 256 codes, and the largest step error is at a major carry.

```matlab
assert(max(abs(v - (0:255)*LSB)) < 1e-6, '(1)')
assert(worstDNL > 0.2 && worstDNL < 4, 'mismatch visible')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Each node halves the contribution of the previous bit. Errors of 1% are already of the order of an LSB at 8 bits: precision, not topology, limits the converter.

## Limits

- **The bit switches have resistance**, not included.
- The output needs a buffer: its source resistance is $R$.

## Exercises

1. LSB of a 12-bit converter with 3.3 V?
2. Resistor matching needed for 12 bits, roughly?
3. Output impedance of the ladder?

### Solutions

```matlab
printf('1.  %.0f uV\n', 1e6*3.3/2^12)
printf('2.  better than 1/2^12 = %.3f%%\n', 100/2^12)
printf('3.  R, whatever the code\n')
```

```text
1.  806 uV
2.  better than 1/2^12 = 0.024%
3.  R, whatever the code
```

## Summary

- R-2R: two values, binary weights.
- DNL below $-1$ means non-monotonic.

**Next:** [chapter 12.7](../07-analogue-to-digital/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
