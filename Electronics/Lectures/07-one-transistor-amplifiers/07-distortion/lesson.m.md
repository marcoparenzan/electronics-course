# 7.7 Distortion

**Question.** A sine goes into the amplifier. What else comes out, and how much?

**You need:** [chapter 5.6](../../05-diodes/06-small-signals/lesson.m.md), [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md) and [chapter 7.3](../03-emitter-degeneration/lesson.m.md). **You get:** harmonics, total harmonic distortion measured with the FFT, and what degeneration does to it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A$ | input amplitude | 1 to 10 mV |
| $H_k$ | amplitude of harmonic $k$ | |
| $R_e$ | unbypassed emitter resistance | 0 or 100 Ω |

```matlab
schematic({
  'wire 0,4.5 3,4.5'
  'resistor 3,4.5 3,3 R_C'
  'npn 3,2'
  'wire 0,2 2,2'
  'resistor 3,1 3,-0.5 R_e'
}, 'The stage under test')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

$$\mathrm{THD} = \frac{\sqrt{H_2^2 + H_3^2 + \dots}}{H_1} \tag{1}$$

For the exponential characteristic, $H_2/H_1 \approx A/(4V_t)$. Degeneration reduces the part of the signal across the junction by $1+g_mR_e$ **and** the curvature by the same feedback, so roughly

$$\frac{H_2}{H_1} \approx \frac{A}{4V_t\,(1+g_mR_e)^2} \tag{2}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
function [h, o] = measure(re, A)
  net = {'V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', sprintf('R4 e m %g', re), sprintf('R7 m 0 %g', 1000 - re), 'Q1 c b e npn bf=150'};
  d = circuit_dc(net);
  v = @(n) d.v(strcmp(n, d.nodes));
  ac = [net, {sprintf('C3 m 0 1000u ic=%.9g', v('m')), sprintf('V2 s 0 sin(0,%.9g,1k)', A), sprintf('C1 s b 100u ic=%.9g', -v('b'))}];
  t = circuit_tran(ac, 1e-6, 3e-3);
  o = t.v(strcmp('c', t.nodes), 2002:3001);          % the third period, 1000 samples
  X = abs(fft(o - mean(o)));
  h = X(2:6)/X(2);
end
[h0, o0] = measure(0.001, 5e-3);
[h1, o1] = measure(100, 5e-3);
printf('5 mV, no degeneration: H2 %.2f%%, H3 %.3f%%, THD %.2f%%\n', 100*h0(2), 100*h0(3), 100*norm(h0(2:end)))
printf('5 mV, Re = 100 ohm:    H2 %.3f%%, THD %.3f%%\n', 100*h1(2), 100*norm(h1(2:end)))
```

```text
5 mV, no degeneration: H2 4.83%, H3 0.135%, THD 4.83%
5 mV, Re = 100 ohm:    H2 0.122%, THD 0.122%
```

```matlab
figure
semilogy(2:5, 100*h0(2:5), 'o-', 'Color', orange, 'LineWidth', 2); hold on
semilogy(2:5, 100*h1(2:5), 's-', 'Color', blue, 'LineWidth', 2)
xlabel('harmonic number'); legend('Re = 0', 'Re = 100 ohm'); ylabel('per cent of the fundamental'); title('Harmonics 2 to 5 at 5 mV')
```

![Figure 2](lesson.m_images/cell-007-1.png)

```matlab
amps = [1 2 5 10]*1e-3;  thd = zeros(size(amps));
for k = 1:numel(amps)
  h = measure(0.001, amps(k));  thd(k) = 100*norm(h(2:end));
end
figure; plot(1e3*amps, thd, 'o-', 'Color', blue, 'LineWidth', 2); hold on
plot(1e3*amps, 100*amps/(4*Vt), '--', 'Color', orange)
legend('simulation', 'A/(4 Vt)', 'Location', 'northwest'); xlabel('input amplitude (mV)'); ylabel('THD (%)'); title('Distortion grows with the signal')
```

![Figure 3](lesson.m_images/cell-008-1.png)

## Check

The rule $A/4V_t$ for small amplitude; degeneration must improve THD by much more than it reduces gain alone.

```matlab
assert(abs(thd(1)/100/(amps(1)/(4*Vt)) - 1) < 0.1, 'rule')
bias = circuit_dc({'V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', 'R4 e 0 1k', 'Q1 c b e npn bf=150'});
F = 1 + cur(bias,'Q1')/Vt*100;
ratio = h0(2)/h1(2)
assert(ratio > 0.6*F^2 && ratio < 1.6*F^2, '(2)')
disp('all checks passed')
```

```text
ratio = 39.5108
all checks passed
```

### Answer

Harmonics, mainly the second: about 5% of the signal at 5 mV without degeneration, and dozens of times less with 100 Ω in the emitter.

## Limits

- **THD says nothing about intermodulation**, which the ear notices more.
- **The numerical method adds its own error**: keep the time step small and use whole periods (chapter 3.10).

## Exercises

1. Predicted $H_2/H_1$ at 3 mV?
2. THD if $H_2 = 3$%, $H_3 = 4$%?
3. Why does a differential pair have almost no second harmonic? (chapter 8.7)

### Solutions

```matlab
printf('1.  %.1f%%\n', 100*3e-3/(4*Vt))
printf('2.  %.0f%%\n', norm([3 4]))
printf('3.  its characteristic is symmetric, so even terms cancel\n')
```

```text
1.  2.9%
2.  5%
3.  its characteristic is symmetric, so even terms cancel
```

## Summary

- Curvature makes harmonics.
- Measure with the FFT over whole periods.
- Feedback reduces them.

**Next:** [chapter 7.8](../08-noise/lesson.m.md): what comes out with no signal at all.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
