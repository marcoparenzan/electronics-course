# 8.5 Multistage amplifiers

**Question.** Two stages of gain 20 do not give 400, and two of bandwidth 1 MHz do not give 1 MHz. Why?

**You need:** [chapter 7.3](../../07-one-transistor-amplifiers/03-emitter-degeneration/lesson.m.md) and [chapter 8.4](../04-open-circuit-time-constants/lesson.m.md). **You get:** loading between stages and the shrinking of bandwidth.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A, R_{in}, R_{out}$ | one stage, unloaded | from the solver |
| $n$ | identical stages | 1 to 5 |

```matlab
schematic({
  'vcontrolled 0,3 0,0 @left A_1 v_1'
  'resistor 0,3 3,3 R_{out1}'
  'resistor 3,3 3,0 R_{in2}'
  'vcontrolled 6,3 6,0 @left A_2 v_2'
  'resistor 6,3 9,3 R_{out2}'
  'wire 0,0 6,0'
}, 'Two stages in cascade')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

With resistances between them the gain is not the product of the unloaded gains:

$$A_{12} = A_1\,A_2\,\frac{R_{in2}}{R_{in2}+R_{out1}} \tag{1}$$

For $n$ equal poles at $f_1$ separated by buffers, $\lvert H\rvert = (1 + (f/f_1)^2)^{-n/2}$, and the $-3$ dB frequency is

$$f_n = f_1\sqrt{2^{1/n} - 1} \tag{2}$$

0.64 $f_1$ for two stages, 0.51 for three.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
one = {'V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', 'R4 e m 220', 'R5 m 0 780', 'C3 m 0 1000u', 'Q1 c b e npn bf=150', ...
       'V2 s 0 ac(1,0)', 'C1 s b 100u'};
a = circuit_ac(one, 1e3);
A = real(at(a,'c'));  Rin = 1/abs(cur(a,'V2'));  Rout = 4.7e3;
two = [one, {'C2 c b2 100u', 'R11 v b2 47k', 'R12 b2 0 10k', 'R13 v c2 4.7k', 'R14 e2 m2 220', 'R15 m2 0 780', 'C13 m2 0 1000u', 'Q2 c2 b2 e2 npn bf=150'}];
d = circuit_ac(two, 1e3);
A12 = real(at(d,'c2'));
printf('one stage %.1f;  product %.0f;  real two stages %.0f;  formula (1) %.0f\n', A, A^2, A12, A^2*Rin/(Rin + Rout))
```

```text
one stage -19.5;  product 382;  real two stages 225;  formula (1) 225
```

```matlab
f1 = 1e6;  f = logspace(4, 7, 500);
figure; hold on
for n = 1:5
  semilogx(f, -10*n*log10(1 + (f/f1).^2), 'Color', blue, 'LineWidth', 1.5)
  fn(n) = f(find((1 + (f/f1).^2).^(-n/2) < 1/sqrt(2), 1));
end
semilogx([1e4 1e7], [-3 -3], '--', 'Color', orange); ylim([-20 1])
xlabel('frequency (Hz)'); ylabel('gain (dB, relative)'); title('1 to 5 equal stages')
printf('%.0f kHz ', fn/1e3); printf('\n')
```

```text
1005 kHz 645 kHz 517 kHz 438 kHz 387 kHz 
```

![Figure 2](lesson.m_images/cell-007-1.png)

## Check

Formula (1) with measured $R_{in}$; formula (2) against the curves.

```matlab
assert(abs(A12/(A^2*Rin/(Rin + Rout)) - 1) < 0.01, '(1)')
for n = 1:5, assert(abs(fn(n)/(f1*sqrt(2^(1/n) - 1)) - 1) < 0.02, '(2)'), end
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The second stage loads the first, and each extra pole takes away more at every frequency, so the combined corner moves down.

## Limits

- **Unequal poles** shrink less: the lowest dominates.
- **More stages mean more phase shift**, a problem for feedback (chapter 9.5).

## Exercises

1. Gain of the pair with a follower between them (no loading)?
2. $f_1$ needed so that three stages reach 1 MHz?
3. Is it better to get a gain of 100 with one stage or two?

### Solutions

```matlab
printf('1.  %.0f\n', A^2)
printf('2.  %.2f MHz\n', 1/sqrt(2^(1/3) - 1))
printf('3.  two: each needs a gain of 10, and with a fixed gain-bandwidth product each is 10 times wider\n')
```

```text
1.  382
2.  1.96 MHz
3.  two: each needs a gain of 10, and with a fixed gain-bandwidth product each is 10 times wider
```

## Summary

- Include loading: $R_{in}$ of the next stage is the load.
- $n$ equal stages: $f_1\sqrt{2^{1/n}-1}$.

**Next:** [chapter 8.6](../06-current-mirrors-and-active-loads/lesson.m.md) replaces resistors with transistors.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
