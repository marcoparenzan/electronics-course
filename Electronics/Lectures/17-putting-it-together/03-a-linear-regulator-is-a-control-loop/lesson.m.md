# 17.3 A linear regulator is a control loop

**Question.** Why does the datasheet of a regulator care about the output capacitor?

**You need:** [chapter 5.7](../../05-diodes/07-workshop-a-linear-power-supply/lesson.m.md) and [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md). **You get:** reference, error amplifier and pass transistor seen as a loop, with its load steps.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{ref}$ | reference | 5 V |
| $\beta$ | divider | 5/12, output 12 V |
| $A_0, f_a$ | error amplifier | 1000, 10 kHz |
| $g_m$ | pass transistor | 5 A/V |
| $C, r_e$ | output capacitor and its series resistance | 10 µF, 0 or 0.3 Ω |

```matlab
schematic({
  'terminal 0,2 V_{in}'
  'wire 0,2 1,2'
  'box 1,2 3,2 pass'
  'wire 3,2 5,2'
  'resistor 5,2 5,0.5 R1'
  'resistor 5,0.5 5,-1.5 R2'
  'wire 5,2 7,2'
  'capacitor 7,2 7,0 C'
  'resistor 7,0 7,-1.5 r_e'
  'wire 7,2 8.5,2'
  'resistor 8.5,2 8.5,-1.5 load'
  'box 2,0.5 3.6,0.5 A'
  'wire 3.6,0.5 5,0.5'
  'wire 2.8,0.85 2.8,1.6'
  'terminal 1,0.5 V_{ref}'
  'wire 1,0.5 2,0.5'
  'wire 0,-1.5 8.5,-1.5'
  'ground 5,-1.5'
}, 'Series regulator')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The amplifier compares a fraction $\beta$ of the output with the reference and drives the pass transistor, which behaves as a follower: $i = g_m(v_g - v_o)$. The loop gain is

$$L(s) = \frac{A_0\beta}{1 + s/\omega_a}\cdot\frac{g_mZ(s)}{1 + g_mZ(s)}, \qquad Z = R_L \parallel \left(r_e + \frac1{sC}\right) \tag{1}$$

Two poles (amplifier and output) give a phase that approaches $-180^\circ$: a small margin, hence ringing. The series resistance of the capacitor adds a **zero** at $1/r_eC$ that returns phase.

The static output is

$$V_o = \frac{A_0V_{ref}\,g_mR}{1 + g_mR(1 + A_0\beta)} \tag{2}$$

for an ideal follower driven by $v_g = A_0(V_{ref} - \beta V_o)$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Vref = 5;  beta = 5/12;  A0 = 1000;  wa = 2*pi*10e3;  gm = 5;  C = 10e-6;
f = logspace(2, 8, 600);  s = 2j*pi*f;
function T = loopgain(s, R, re, A0, beta, wa, gm, C)
  Z = 1./(1/R + s*C./(1 + s*re*C));
  T = A0*beta./(1 + s/wa).*gm.*Z./(1 + gm*Z);
end
```

```matlab
res = [0 0.3];  R = 24;
for k = 1:2
  T = loopgain(s, R, res(k), A0, beta, wa, gm, C);
  ph = cumsum([angle(T(1)), angle(T(2:end)./T(1:end-1))])*180/pi;
  i = find(abs(T) < 1, 1);
  fc(k) = f(i);  PM(k) = 180 + ph(i);
  mag(k, :) = 20*log10(abs(T));  phase(k, :) = ph;
end
crossover_kHz = fc/1e3
PM
figure('Position', [0 0 620 520])
subplot(2,1,1); semilogx(f, mag(1,:), 'Color', orange, 'LineWidth', 2); hold on; semilogx(f, mag(2,:), 'Color', blue, 'LineWidth', 2); ylabel('dB'); title('Loop gain'); legend('no series resistance', '0.3 ohm')
subplot(2,1,2); semilogx(f, phase(1,:), 'Color', orange, 'LineWidth', 2); hold on; semilogx(f, phase(2,:), 'Color', blue, 'LineWidth', 2); ylabel('degrees'); xlabel('Hz')
```

```text
crossover_kHz =

   1.0e+03 *

    0.5838    2.4965

PM =

    8.8071   89.7450
```

![Figure 2](lesson.m_images/cell-007-1.png)

### Load steps

```matlab
% load 24 ohm (0.5 A), then 12 ohm (1 A), then back
function [t, vo] = regulator(re, Vref, beta, A0, wa, gm, C)
  dt = 20e-9;  N = 40000;  t = (0:N-1)*dt;
  vg = 0;  vc = 12;  v = 12;
  vg = 12 + 0.5/gm;
  for k = 1:N
    R = 24;  if t(k) > 1e-4 && t(k) < 4e-4, R = 12; end
    v = (vc + re*gm*vg)/(1 + re/R + re*gm);      % follower current and capacitor branch solved together
    if vg < v, v = vc/(1 + re/R); end            % the follower cannot take current back
    ip = max(gm*(vg - v), 0);
    vc = vc + dt*(ip - v/R)/C;
    vg = vg + dt*wa*(min(max(A0*(Vref - beta*v), 0), 18) - vg);
    vo(k) = v;
  end
end
[t, v0] = regulator(0, Vref, beta, A0, wa, gm, C);
[t, v3] = regulator(0.3, Vref, beta, A0, wa, gm, C);
figure; plot(1e6*t, v0, 'Color', orange); hold on; plot(1e6*t, v3, 'Color', blue, 'LineWidth', 2); xlabel('time (us)'); ylabel('V'); title('Load from 0.5 A to 1 A and back'); legend('no series resistance', '0.3 ohm')
dip = [min(v0) min(v3)]
```

```text
dip =

   11.9408   11.9118
```

![Figure 3](lesson.m_images/cell-009-1.png)

```matlab
Vo24 = v3(4000)
Vo12 = v3(18000)
formula = @(R) A0*Vref*gm*R/(1 + gm*R*(1 + A0*beta));
static_ = [formula(24) formula(12)]
load_regulation_percent = 100*(static_(1) - static_(2))/static_(1)
```

```text
Vo24 = 11.9710
Vo12 = 11.9708
static_ =

   11.9710   11.9708

load_regulation_percent = 0.0020
```

## Check

The series resistance improves the margin, and the simulation settles on the static values of (2).

```matlab
assert(PM(2) > PM(1) + 20, '(1)')
assert(max(abs([Vo24 Vo12] - static_)) < 0.003, '(2)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Because the capacitor is part of the loop: its value places a pole and its series resistance a zero. The same circuit can ring with one capacitor and behave with another. The resistance is not free: at a load step the output also jumps by about $r_e\,\Delta I$, visible in the plot.

## Limits

- Ideal follower and one-pole amplifier; no current limit, no input ripple.
- Real low-dropout regulators have a different pass stage and are even more sensitive.

## Exercises

1. Frequency of the zero with 0.3 Ω and 10 µF?
2. Dissipation at 1 A from 18 V?
3. Efficiency?

### Solutions

```matlab
printf('1.  %.0f kHz\n', 1/(2*pi*0.3*C)/1e3)
printf('2.  %d W\n', (18 - 12)*1)
printf('3.  %.0f %%\n', 100*12/18)
```

```text
1.  53 kHz
2.  6 W
3.  67 %
```

## Summary

- A regulator is a feedback loop: judge it by its margin.

**Next:** [chapter 17.4](../04-photovoltaic-plant-part-1/lesson.m.md).

**Further reading** (not consulted while writing this lesson). B. Cordell, *Designing Audio Power Amplifiers*, McGraw-Hill, 2011.
