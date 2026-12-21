# 7.3 Emitter degeneration

**Question.** The gain of chapter 7.2 depends on the current and the temperature. Can we have a gain set by two resistors?

**You need:** [chapter 7.2](../02-common-emitter/lesson.m.md). **You get:** feedback in its simplest form, before its name (part 9).

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_e$ | unbypassed part of the emitter resistor | 220 Ω |
| $R_C$ | collector | 4.7 kΩ |

```matlab
schematic({
  'wire 0,4.5 3,4.5'
  'resistor 3,4.5 3,3 R_C'
  'npn 3,2'
  'wire 0,2 2,2'
  'resistor 3,1 3,-0.5 R_e'
}, 'The signal path with an emitter resistor')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The signal voltage now divides between $v_{BE}$ and $R_e$: more current, more emitter voltage, less $v_{BE}$. Solving $v_i = v_{be} + g_m v_{be} R_e$:

$$A_v \approx -\frac{g_m R_C}{1 + g_m R_e} \;\xrightarrow{g_m R_e \gg 1}\; -\frac{R_C}{R_e} \tag{1}$$

and the input resistance at the base grows to

$$r_{ib} = r_\pi + (\beta+1)R_e \tag{2}$$

The same factor $1 + g_mR_e$ divides the gain, the sensitivity to $g_m$ and, roughly, the distortion.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
ce = @(extra) [{'V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', 'Q1 c b e npn bf=150'}, extra];
stage = @(re, q) [{'V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', sprintf('R4 e m %g', re), sprintf('R7 m 0 %g', 1000 - re), ...
   'C3 m 0 10000u', 'V2 s 0 ac(1,0)', 'C1 s b 100u'}, {['Q1 c b e npn bf=' q]}];
res = [0.001 47 100 220 470];  G = zeros(size(res));
for k = 1:numel(res)
  a = circuit_ac(stage(res(k), '150'), 1e3);
  G(k) = -real(at(a,'c'));
end
bias = circuit_dc(stage(220, '150'));  gm = cur(bias,'Q1')/Vt;
for k = 1:numel(res)
  printf('Re = %5.0f ohm: solver %6.1f,  formula (1) %6.1f\n', res(k), G(k), gm*4.7e3/(1 + gm*res(k)))
end
```

```text
Re =     0 ohm: solver  247.0,  formula (1)  247.0
Re =    47 ohm: solver   70.8,  formula (1)   71.2
Re =   100 ohm: solver   39.3,  formula (1)   39.5
Re =   220 ohm: solver   19.5,  formula (1)   19.7
Re =   470 ohm: solver    9.5,  formula (1)    9.6
```

### Over the spread of transistors

```matlab
betas = 100:50:400;  bare = zeros(size(betas));  deg = zeros(size(betas));
for k = 1:numel(betas)
  q = sprintf('%g', betas(k));
  a = circuit_ac(stage(0.001, q), 1e3);  bare(k) = -real(at(a,'c'));
  a = circuit_ac(stage(220, q), 1e3);    deg(k) = -real(at(a,'c'));
end
figure; hold on
plot(betas, bare/bare(2), 'Color', orange, 'LineWidth', 2)
plot(betas, deg/deg(2), 'Color', blue, 'LineWidth', 2)
legend('bypassed', 'Re = 220 ohm', 'Location', 'southeast'); xlabel('beta'); ylabel('gain relative to beta = 150'); title('Degeneration steadies the gain')
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

Formula (1) against the solver for every $R_e$; less spread with degeneration.

```matlab
for k = 1:numel(res)
  assert(abs(G(k)/(gm*4.7e3/(1 + gm*res(k))) - 1) < 0.03, '(1)')
end
assert(max(deg)/min(deg) < max(bare)/min(bare), 'steadier')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, approximately $R_C/R_e$: about 20 with 220 Ω, against about 250 without, and much steadier.

## Limits

- **Less gain**: two stages may be needed.
- **Less swing**, since part of the supply stands across the emitter.

## Exercises

1. Gain from (1) with $R_e = 1$ kΩ and large $g_m$?
2. $r_{ib}$ with $R_e = 220$ Ω, $\beta = 150$?
3. The improvement factor $1 + g_m R_e$ here?

### Solutions

```matlab
printf('1.  about %.1f\n', 4.7)
printf('2.  %.1f kohm\n', (150/gm + 151*220)/1e3)
printf('3.  %.1f\n', 1 + gm*220)
```

```text
1.  about 4.7
2.  36.1 kohm
3.  12.6
```

## Summary

- $A_v pprox -R_C/R_e$.
- Input resistance rises, gain spread falls.

**Next:** [chapter 7.4](../04-the-emitter-follower/lesson.m.md) takes the output from the emitter.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
