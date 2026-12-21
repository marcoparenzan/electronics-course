# 11.4 Multiple feedback and state-variable filters

**Question.** Can one circuit give low-pass, band-pass and high-pass at once, with frequency and Q set separately?

**You need:** [chapter 11.3](../03-sallen-key/lesson.m.md) and [chapter 10.3](../../10-operational-amplifiers/03-integrator-and-differentiator/lesson.m.md). **You get:** the multiple-feedback section and the state-variable filter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_0$ | natural frequency | 1 kHz |
| $Q$ | quality factor | 5 |
| $R$ | | 10 kΩ |

```matlab
schematic({
  'vsource 0,2.5 0,0 @left v_{in}'
  'resistor 0,2.5 1.8,2.5 R_1'
  'wire 1.8,2.5 2,2.5'
  'capacitor 2,2.5 2,0 C_1'
  'resistor 2,2.5 3.8,2.5 R_3'
  'wire 3.8,2.5 4,2.5'
  'opamp 5.5,2'
  'wire 4,1.5 4,0'
  'wire 4,2.5 4,3.8'
  'capacitor 4,3.8 7,3.8 C_2'
  'wire 7,3.8 7,2'
  'wire 2,2.5 2,5'
  'resistor 2,5 7.6,5 R_2'
  'wire 7.6,5 7.6,2'
  'wire 7,2 8.5,2'
  'wire 0,0 8.5,0'
}, 'Multiple-feedback low-pass')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

**Multiple feedback** (inverting). With all resistors equal,

$$H = \frac{-1}{1 + 3sRC_2 + s^2R^2C_1C_2}, \qquad \omega_0 = \frac{1}{R\sqrt{C_1C_2}}, \qquad Q = \frac13\sqrt{\frac{C_1}{C_2}} \tag{1}$$

**State variable.** Solve the second-order equation with two integrators, exactly as an analogue computer does:

$$v_{hp} = v_{in} + \frac{v_{bp}}{Q} - v_{lp}, \qquad v_{bp} = -\frac{\omega_0}{s}v_{hp}, \qquad v_{lp} = -\frac{\omega_0}{s}v_{bp} \tag{2}$$

Eliminating, with $D = s^2 + s\,\omega_0/Q + \omega_0^2$:

$$H_{hp} = \frac{s^2}{D}, \quad H_{bp} = \frac{-s\,\omega_0}{D}, \quad H_{lp} = \frac{\omega_0^2}{D}, \quad H_{notch} = H_{hp}+H_{lp} \tag{3}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
f0 = 1e3;  Q = 5;  R = 1e4;  w0 = 2*pi*f0;
C1 = 3*Q/(w0*R);  C2 = 1/(3*Q*w0*R);
printf('multiple feedback: C1 = %.1f nF, C2 = %.2f nF, ratio %d\n', 1e9*C1, 1e9*C2, round(C1/C2))
f = logspace(2, 4, 801);
m = circuit_ac({'V1 i 0 ac(1,0)', 'R1 i x 10k', sprintf('C1 x 0 %.9g', C1), 'R2 x o 10k', 'R3 x m 10k', sprintf('C2 m o %.9g', C2), 'E1 o 0 0 m 1e6'}, f);
Hm = m.v(strcmp('o', m.nodes), :);
```

```text
multiple feedback: C1 = 238.7 nF, C2 = 1.06 nF, ratio 225
```

```matlab
C = 1/(w0*R);
% the summer is drawn as sources in series: they add their voltages
sv = circuit_ac({'V1 i 0 ac(1,0)', 'E2 a 0 i 0 1', 'E3 b a bp 0 0.2', 'E4 hp b 0 lp 1', ...
                 'R1 hp m1 10k', sprintf('C1 m1 bp %.9g', C), 'E5 bp 0 0 m1 1e6', ...
                 'R2 bp m2 10k', sprintf('C2 m2 lp %.9g', C), 'E6 lp 0 0 m2 1e6', ...
                 'E7 c 0 hp 0 1', 'E8 notch c lp 0 1'}, f);
g = @(name) sv.v(strcmp(name, sv.nodes), :);
db = @(h) 20*log10(abs(h) + 1e-6);
```

```matlab
figure; semilogx(f, db(g('lp')), 'Color', blue, 'LineWidth', 2); hold on
semilogx(f, db(g('bp')), 'Color', orange, 'LineWidth', 2); semilogx(f, db(g('hp')), 'Color', gray, 'LineWidth', 2)
semilogx(f, db(g('notch')), 'k'); ylim([-50 20]); legend('low-pass', 'band-pass', 'high-pass', 'notch', 'Location', 'southwest')
xlabel('frequency (Hz)'); ylabel('gain (dB)'); title('One circuit, four responses')
[pk, k] = max(abs(g('bp')));
above = f(abs(g('bp')) >= pk/sqrt(2));
measured = [f(k), pk, f(k)/(above(end) - above(1))]
```

```text
measured =

   1.0e+03 *

    1.0000    0.0050    0.0051
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

Both circuits match (1) and (3); the band-pass has bandwidth $f_0/Q$.

```matlab
s = 1j*2*pi*f;  D = s.^2 + s*w0/Q + w0^2;
err1 = max(abs(Hm + 1./(1 + 3*s*R*C2 + s.^2*R^2*C1*C2)))
assert(err1 < 1e-3, '(1)')
assert(max(abs(g('lp') - w0^2./D)) < 1e-3 && max(abs(g('bp') + s*w0./D)) < 1e-3 && max(abs(g('hp') - s.^2./D)) < 1e-3, '(3)')
assert(abs(measured(3)/Q - 1) < 0.05, 'Q')
disp('all checks passed')
```

```text
err1 = 3.8174e-04
all checks passed
```

### Answer

Yes. Two integrators and a summer give all the responses; $R$ and $C$ set $f_0$, the summer's feedback gain sets $Q$.

## Limits

- **Three op-amps** against one: the price of independent adjustment.
- The multiple-feedback circuit needs a capacitor ratio of $9Q^2$: impractical for high Q.

## Exercises

1. Capacitor ratio of the MFB section for $Q = 0.707$?
2. Peak gain of the band-pass?
3. Where is the notch zero?

### Solutions

```matlab
printf('1.  %.1f\n', 9*0.5)
printf('2.  Q = %d\n', Q)
printf('3.  at s = +- j w0: the low-pass and high-pass cancel\n')
```

```text
1.  4.5
2.  Q = 5
3.  at s = +- j w0: the low-pass and high-pass cancel
```

## Summary

- MFB: one op-amp, moderate Q.
- State variable: integrators solve the differential equation.

**Next:** [chapter 11.5](../05-sensitivity/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
