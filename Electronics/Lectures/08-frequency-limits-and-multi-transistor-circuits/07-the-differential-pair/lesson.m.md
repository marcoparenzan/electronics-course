# 8.7 The differential pair

**Question.** How do we amplify the difference of two voltages and ignore what they have in common?

**You need:** [chapter 8.6](../06-current-mirrors-and-active-loads/lesson.m.md) and [chapter 7.7](../../07-one-transistor-amplifiers/07-distortion/lesson.m.md). **You get:** the long-tailed pair, its hyperbolic tangent, and common-mode rejection.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_T$ | tail current | 2 mA |
| $R_C$ | collectors | 4.7 kΩ |
| $v_d, v_{cm}$ | difference, common part | |

```matlab
schematic({
  'wire 0,5 6,5'
  'resistor 2,5 2,3.5 @left R_C'
  'resistor 4,5 4,3.5 R_C'
  'npn 2,2.5'
  'npn 4,2.5 @mirror'
  'wire 2,1.5 4,1.5'
  'isource 3,1.5 3,0 I_T'
  'wire 0,0 6,0'
}, 'Differential pair')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The tail current is shared. From the two exponentials with a common emitter:

$$i_1 = \frac{\alpha I_T}{1 + e^{-v_d/V_t}}, \qquad i_1 - i_2 = \alpha I_T \tanh\frac{v_d}{2V_t} \tag{1}$$

At the origin the slope is $g_m = I_C/V_t$ with $I_C = I_T/2$, so the differential output between collectors has gain

$$A_d = -g_m R_C \tag{2}$$

A common signal moves both bases together; with a tail resistance $R_T$ instead of an ideal source,

$$A_{cm} \approx -\frac{R_C}{2R_T + 1/g_m}, \qquad \mathrm{CMRR} = \frac{\lvert A_d\rvert}{2\lvert A_{cm}\rvert} \tag{3}$$

(for one output). The curve is **odd**, so there is no second harmonic.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
pair = @(a, b, tail) [{'V1 v 0 10', 'R1 v c1 4.7k', 'R2 v c2 4.7k', sprintf('V2 b1 0 %s', a), sprintf('V3 b2 0 %s', b), ...
   'Q1 c1 b1 e npn bf=150', 'Q2 c2 b2 e npn bf=150'}, tail];
vd = linspace(-0.2, 0.2, 81);  i1 = zeros(size(vd));  i2 = zeros(size(vd));
for j = 1:numel(vd)
  d = circuit_dc(pair(sprintf('%.9g', vd(j)/2), sprintf('%.9g', -vd(j)/2), {'I1 e 0 2m'}));
  i1(j) = cur(d,'Q1');  i2(j) = cur(d,'Q2');
end
al = 150/151;
figure; hold on
plot(1e3*vd, 1e3*i1, 'Color', blue, 'LineWidth', 2); plot(1e3*vd, 1e3*i2, 'Color', orange, 'LineWidth', 2)
legend('i_1', 'i_2'); xlabel('difference of the inputs (mV)'); ylabel('collector current (mA)'); title('The current steers from one side to the other')
```

![Figure 2](lesson.m_images/cell-006-1.png)

### Difference and common mode, with a resistor in the tail

```matlab
tail = {'V9 m 0 -5', 'R9 e m 2.2k'};
d = circuit_dc(pair('0', '0', tail));  gm = cur(d,'Q1')/Vt;
a = circuit_ac(pair('ac(0.5,0)', 'ac(0.5,180)', tail), 1e3);
dbias = pair('0', '0', tail);
ad = circuit_ac([dbias(1:3), {'V2 b1 x1 ac(0.5,0)', 'V4 x1 0 0', 'V3 b2 x2 ac(0.5,180)', 'V5 x2 0 0'}, dbias(6:end)], 1e3);
ac = circuit_ac([dbias(1:3), {'V2 b1 x1 ac(1,0)', 'V4 x1 0 0', 'V3 b2 x2 ac(1,0)', 'V5 x2 0 0'}, dbias(6:end)], 1e3);
Ad = real(at(ad,'c1') - at(ad,'c2'));
Acm = real(at(ac,'c1'));
printf('differential gain %.1f (formula %.1f)\n', Ad, -gm*4.7e3)
printf('common-mode gain %.3f;  CMRR %.0f, %.0f dB\n', Acm, abs(Ad/(2*Acm)), 20*log10(abs(Ad/(2*Acm))))
```

```text
differential gain -178.4 (formula -178.4)
common-mode gain -1.055;  CMRR 85, 39 dB
```

## Check

The tanh law (1), and the gains (2) and (3).

```matlab
assert(max(abs((i1 - i2) - al*2e-3*tanh(vd/(2*Vt)))) < 1e-7, '(1)')
assert(abs(Ad/(-gm*4.7e3) - 1) < 0.02, '(2)')
assert(abs(Acm/(-al*4.7e3/(2*2.2e3 + 1/gm)) - 1) < 0.02, '(3)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The pair steers a fixed current according to the difference; a common change cannot alter a current that is fixed. With a current source in the tail, the rejection becomes very large.

## Limits

- **Mismatch** between the two halves turns common signals into differences and gives an offset.
- **Linear only for some tens of millivolts**; degeneration widens the range.

## Exercises

1. $v_d$ that gives 90% of the current to one side?
2. CMRR if $R_T$ is ten times larger (same current)?
3. $g_m$ of the pair seen from the difference, output as $i_1 - i_2$?

### Solutions

```matlab
printf('1.  %.0f mV\n', 1e3*Vt*log(9))
printf('2.  about ten times more, +20 dB\n')
printf('3.  %.1f mA/V\n', 1e3*al*2e-3/(2*Vt))
```

```text
1.  57 mV
2.  about ten times more, +20 dB
3.  38.4 mA/V
```

## Summary

- $\tanh$ characteristic, no even harmonics.
- The tail sets the rejection.

**Next:** [chapter 8.8](../08-output-stages/lesson.m.md): delivering power.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
