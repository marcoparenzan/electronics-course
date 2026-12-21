# 8.8 Output stages

**Question.** How do we drive a loudspeaker of 8 Ω without wasting most of the power?

**You need:** [chapter 7.4](../../07-one-transistor-amplifiers/04-the-emitter-follower/lesson.m.md) and [chapter 7.7](../../07-one-transistor-amplifiers/07-distortion/lesson.m.md). **You get:** classes A, B and AB, crossover distortion and efficiency.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\pm V_S$ | supplies | ±12 V |
| $R_L$ | load | 8 Ω |
| $\hat V$ | output amplitude | |
| $V_{bias}$ | half of the spread between the bases | 0 or 0.68 V |

```matlab
schematic({
  'wire 2,4 5,4'
  'npn 3,3'
  'pnp 3,1'
  'wire 2,1 2,3'
  'wire 3,0 5,0'
  'resistor 5,2 5,0.5 R_L'
  'wire 3,2 5,2'
}, 'Complementary push-pull follower')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

**Class A**: one transistor always conducting, with a current source. It draws the same power with and without signal; efficiency at most 25%.

**Class B**: an npn pushes, a pnp pulls, each for half a period. The supply gives $I$ only when needed:

$$P_{out} = \frac{\hat V^2}{2R_L}, \qquad P_{supply} = \frac{2 V_S \hat V}{\pi R_L}, \qquad \eta = \frac{\pi \hat V}{4 V_S} \le 78.5\% \tag{1}$$

But neither conducts while $\lvert v\rvert < 0.6$ V: **crossover distortion**.

**Class AB**: the two bases are held apart by about two $v_{BE}$, so that a small current always flows.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
stage = @(Vb, A) {'V1 p 0 12', 'V2 n 0 -12', sprintf('V3 s 0 sin(0,%g,1k)', A), sprintf('V4 b1 s %g', Vb), sprintf('V5 s b2 %g', Vb), ...
   'Q1 p b1 o npn bf=100', 'Q2 n b2 o pnp bf=100', 'R1 o 0 8'};
B = circuit_tran(stage(0.001, 8), 2e-6, 2e-3);
AB = circuit_tran(stage(0.68, 8), 2e-6, 2e-3);
o = @(t) t.v(strcmp('o', t.nodes), :);  s = @(t) t.v(strcmp('s', t.nodes), :);
figure; plot(1e3*B.t, s(B), 'Color', [0.6 0.6 0.6]); hold on
plot(1e3*B.t, o(B), 'Color', orange, 'LineWidth', 2); plot(1e3*AB.t, o(AB), 'Color', blue, 'LineWidth', 2)
legend('input', 'class B', 'class AB'); xlabel('time (ms)'); ylabel('V'); title('The dead zone around zero')
```

![Figure 2](lesson.m_images/cell-006-1.png)

```matlab
function [thd, eta, pq] = figures(t)
  k = 501:1000;                                          % one period, 500 samples
  o = t.v(strcmp('o', t.nodes), k);
  X = abs(fft(o - mean(o)));  thd = norm(X(3:12))/X(2);
  i1 = t.current(strcmp('Q1', t.names), k);  i2 = t.current(strcmp('Q2', t.names), k);
  Ps = mean(12*i1 - 12*i2);
  eta = mean(o.^2/8)/Ps;  pq = Ps;
end
[thdB, etaB] = figures(B);  [thdAB, etaAB] = figures(AB);
printf('class B:  THD %.2f%%, efficiency %.0f%%\nclass AB: THD %.2f%%, efficiency %.0f%%\n', 100*thdB, 100*etaB, 100*thdAB, 100*etaAB)
```

```text
class B:  THD 5.90%, efficiency 47%
class AB: THD 0.72%, efficiency 52%
```

```matlab
V = linspace(0.1, 12, 100);
figure; plot(V, 100*pi*V/(4*12), 'Color', blue, 'LineWidth', 2); hold on
plot(V, 100*(V.^2)/(2*12^2)*0.5, 'Color', orange, 'LineWidth', 2)
legend('class B', 'class A (biased for full swing)', 'Location', 'northwest'); xlabel('output amplitude (V)'); ylabel('efficiency (%)'); title('Ideal efficiencies')
```

![Figure 3](lesson.m_images/cell-008-1.png)

## Check

The efficiency against (1), using the measured output amplitude; AB distorts less than B.

```matlab
Ah = (max(o(AB)) - min(o(AB)))/2;
assert(abs(etaAB/(pi*Ah/(4*12)) - 1) < 0.1, '(1)')
assert(thdAB < thdB/2, 'crossover')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A complementary pair biased slightly into conduction: little current at rest, up to about 78% efficiency, and small distortion that feedback reduces further.

## Limits

- **Thermal runaway**: the bias must follow the temperature of the output devices.
- **A follower needs a large base current** into 8 Ω: real stages use Darlingtons.
- **Class D** switches instead (part 15).

## Exercises

1. Power in the load at 8 V amplitude?
2. Heat in the two transistors then, class B ideal?
3. At what amplitude is that heat largest?

### Solutions

```matlab
printf('1.  %.1f W\n', 8^2/16)
printf('2.  %.1f W\n', 2*12*8/(pi*8) - 8^2/16)
printf('3.  at 2 Vs/pi = %.1f V\n', 2*12/pi)
```

```text
1.  4.0 W
2.  3.6 W
3.  at 2 Vs/pi = 7.6 V
```

## Summary

- A: simple, hot. B: efficient, distorts. AB: the compromise.

**End of part 8.** Part 9 puts feedback to work.

**Next:** part 9, feedback and stability.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
