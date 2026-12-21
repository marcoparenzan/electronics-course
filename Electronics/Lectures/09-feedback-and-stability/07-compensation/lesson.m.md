# 9.7 Compensation

**Question.** A two-stage amplifier rings or oscillates with unity feedback. How can one small capacitor cure it?

**You need:** [chapter 9.6](../06-gain-margin-and-phase-margin/lesson.m.md), [chapter 8.3](../../08-frequency-limits-and-multi-transistor-circuits/03-the-miller-effect/lesson.m.md) and [chapter 4.10](../../04-poles-zeros-and-frequency-response/10-poles-of-a-circuit-from-its-matrix/lesson.m.md). **You get:** Miller compensation, pole splitting and the nulling resistor.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $g_{m1}, R_1, C_1$ | first stage | 0.1 mA/V, 1 MΩ, 2 pF |
| $g_{m2}, R_2, C_2$ | second stage | 2 mA/V, 50 kΩ, 20 pF |
| $C_c$ | compensation | 5 pF |

```matlab
schematic({
  'icontrolled 0,3 0,0 @left g_{m1} v'
  'resistor 2,3 2,0 R_1'
  'capacitor 4,3 4,0 C_1'
  'capacitor 4,3 6,3 C_c'
  'icontrolled 6,3 6,0 g_{m2} v_1'
  'resistor 8,3 8,0 R_2'
  'capacitor 10,3 10,0 C_2'
  'wire 0,3 4,3'
  'wire 6,3 10,3'
  'wire 0,0 10,0'
}, 'Two stages, with the capacitor across the second')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Without $C_c$ the two poles are $1/R_1C_1$ and $1/R_2C_2$, both well below the frequency where the gain reaches 1: the phase approaches $-180°$.

With $C_c$, by the Miller effect the first pole goes **down** and, because $C_c$ turns the second stage into a low resistance at high frequency, the second goes **up**:

$$p_1 \approx \frac{1}{g_{m2}R_2R_1C_c}, \qquad p_2 \approx \frac{g_{m2}C_c}{C_1C_2 + C_c(C_1+C_2)}, \qquad \omega_u \approx \frac{g_{m1}}{C_c} \tag{1}$$

There is also a zero in the right half plane at $g_{m2}/C_c$ (chapter 4.9). A resistor $1/g_{m2}$ in series with $C_c$ removes it.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
gm1 = 1e-4;  R1 = 1e6;  C1 = 2e-12;  gm2 = 2e-3;  R2 = 5e4;  C2 = 20e-12;  Cc = 5e-12;
base = {'V1 i 0 ac(1,0)', 'G1 0 a i 0 0.1m', 'R1 a 0 1meg', 'C1 a 0 2p', 'G2 b 0 a 0 2m', 'R2 b 0 50k', 'C2 b 0 20p'};
f = logspace(2, 9, 1400);
```

```matlab
function [G, ph, PM, fu] = loop(lines, f)
  a = circuit_ac(lines, f);
  G = -a.v(strcmp('b', a.nodes), :);             % the two inversions are taken as negative feedback
  G = G*sign(real(G(1)));
  ph = cumsum([angle(G(1)), angle(G(2:end)./G(1:end-1))])*180/pi;
  k = find(abs(G) < 1, 1);  PM = 180 + ph(k);  fu = f(k);
end
cases = {base, [base, {'C3 a b 5p'}], [base, {'C3 a m 5p', 'R3 m b 500'}]};
names = {'uncompensated', 'Miller', 'Miller + 500 ohm'};  col = {orange, gray, blue};
for k = 1:3
  [G{k}, ph{k}, PM(k), fu(k)] = loop(cases{k}, f);
  printf('%-18s unity gain %7.2f MHz,  phase margin %5.1f degrees\n', names{k}, fu(k)/1e6, PM(k))
end
```

```text
uncompensated      unity gain   11.31 MHz,  phase margin   1.2 degrees
Miller             unity gain    3.04 MHz,  phase margin  71.5 degrees
Miller + 500 ohm   unity gain    3.04 MHz,  phase margin  74.2 degrees
```

```matlab
figure('Position', [0 0 620 600])
subplot(2,1,1); hold on
for k = 1:3, semilogx(f, 20*log10(abs(G{k})), 'Color', col{k}, 'LineWidth', 2), end
legend(names{:}, 'Location', 'southwest'); ylabel('gain (dB)'); title('One capacitor, a straight slope through 0 dB')
subplot(2,1,2); hold on
for k = 1:3, semilogx(f, ph{k}, 'Color', col{k}, 'LineWidth', 2), end
ylabel('phase (degrees)'); xlabel('frequency (Hz)')
```

![Figure 2](lesson.m_images/cell-008-1.png)

### The poles themselves

```matlab
Gm = [1/R1 0; gm2 1/R2];
split = @(cc) sort(real(eig([C1+cc, -cc; -cc, C2+cc]\Gm)))'/(2*pi);
p0 = split(0)
pc = split(Cc)
```

```text
p0 =

   1.0e+05 *

    0.7958    1.5915

pc =

   1.0e+07 *

    0.0000    1.0785
```

## Check

The approximations (1), and a margin that is now sufficient.

```matlab
p1 = 1/(gm2*R2*R1*Cc)/(2*pi);  p2 = gm2*Cc/(C1*C2 + Cc*(C1+C2))/(2*pi);
assert(abs(pc(1)/p1 - 1) < 0.1 && abs(pc(2)/p2 - 1) < 0.15, '(1)')
assert(PM(1) < 30 && PM(3) > 55 && PM(3) > PM(2), 'margin')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

It moves one pole far down and the other far up, so that the gain falls to 1 with only one pole acting.

## Limits

- **Bandwidth is traded** for stability.
- **A capacitive load** lowers $p_2$ and eats the margin.
- The nulling resistor follows $1/g_{m2}$ only if it is made to track it.

## Exercises

1. $\omega_u/2\pi$ from (1)?
2. $C_c$ for half that bandwidth?
3. Where is the zero without the resistor?

### Solutions

```matlab
printf('1.  %.1f MHz\n2.  10 pF\n3.  %.0f MHz, on the right\n', gm1/Cc/(2*pi*1e6), gm2/Cc/(2*pi*1e6))
```

```text
1.  3.2 MHz
2.  10 pF
3.  64 MHz, on the right
```

## Summary

- Dominant-pole compensation by the Miller effect.
- Pole splitting; watch the right-half-plane zero.

**End of part 9.** Part 10 is the operational amplifier.

**Next:** part 10, operational amplifiers.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
