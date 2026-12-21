# 9.6 Gain margin and phase margin

**Question.** A loop is stable. How far is it from oscillating, and how will its step response look?

**You need:** [chapter 9.5](../05-the-nyquist-criterion/lesson.m.md) and [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** the two margins from a Bode plot and their link with overshoot.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\omega_c$ | crossover, $\lvert L\rvert = 1$ | |
| $\omega_{180}$ | phase $-180°$ | |
| PM, GM | margins | |

## Equations

$$\mathrm{PM} = 180° + \arg L(j\omega_c), \qquad \mathrm{GM} = \frac{1}{\lvert L(j\omega_{180})\rvert} \tag{1}$$

For the loop $L = \dfrac{\omega_0^2}{s(s + 2\zeta\omega_0)}$, the closed loop is the standard second-order system of chapter 4.8, and

$$\mathrm{PM} = \arctan\frac{2\zeta}{\sqrt{\sqrt{1+4\zeta^4} - 2\zeta^2}} \approx 100\,\zeta \ \text{degrees (for } \zeta < 0.6) \tag{2}$$

So a phase margin of 60° means little overshoot, 45° about 23%, 20° a ringing circuit.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
w = logspace(-2, 2, 4001);
L = 4./(1 + 1j*w).^3;
ph = cumsum([angle(L(1)), angle(L(2:end)./L(1:end-1))])*180/pi;      % unwrapped phase
kc = find(abs(L) < 1, 1);  k180 = find(ph < -180, 1);
PM = 180 + ph(kc);  GM = 1/abs(L(k180));
printf('K = 4: crossover %.2f, PM %.1f degrees, GM %.2f (%.1f dB)\n', w(kc), PM, GM, 20*log10(GM))
```

```text
K = 4: crossover 1.23, PM 27.1 degrees, GM 2.00 (6.0 dB)
```

```matlab
figure('Position', [0 0 620 600])
subplot(2,1,1); semilogx(w, 20*log10(abs(L)), 'Color', blue, 'LineWidth', 2); hold on
semilogx(w, 0*w, ':', 'Color', gray); plot(w(k180), -20*log10(GM), 'o', 'Color', orange); ylabel('gain (dB)'); title('Margins read from the Bode plot')
subplot(2,1,2); semilogx(w, ph, 'Color', blue, 'LineWidth', 2); hold on
semilogx(w, -180 + 0*w, ':', 'Color', gray); plot(w(kc), ph(kc), 'o', 'Color', orange); ylabel('phase (degrees)'); xlabel('angular frequency')
```

![Figure 1](lesson.m_images/cell-006-1.png)

### Margin and overshoot

```matlab
z = 0.05:0.025:0.9;
pm = atan(2*z./sqrt(sqrt(1 + 4*z.^4) - 2*z.^2))*180/pi;
os = 100*exp(-pi*z./sqrt(1 - z.^2));
figure; plot(pm, os, 'Color', blue, 'LineWidth', 2)
xlabel('phase margin (degrees)'); ylabel('overshoot (%)'); title('Second-order loop')
for target = [30 45 60]
  printf('PM %d: overshoot about %.0f%%\n', target, interp1(pm, os, target))
end
```

```text
PM 30: overshoot about 42%
PM 45: overshoot about 23%
PM 60: overshoot about 9%
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The gain margin of the three-pole loop is $8/K = 2$; formula (2) against a numerical crossover.

```matlab
assert(abs(GM/2 - 1) < 0.01, 'GM')
zt = 0.3;  H = 1./(1j*w.*(1j*w + 2*zt));
k = find(abs(H) < 1, 1);
num = 180 + angle(H(k))*180/pi;
assert(abs(num - atan(2*zt/sqrt(sqrt(1+4*zt^4) - 2*zt^2))*180/pi) < 0.3, '(2)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Its distance is read as a factor in gain (2 here) and as degrees of phase (27°); about 27° predicts a lively overshoot.

## Limits

- **Two margins can both look fine** while the curve passes near $-1$.
- (2) is exact only for the second-order loop.

## Exercises

1. $K$ that gives $\mathrm{GM} = 4$?
2. A delay $T_d$ takes how much phase at $\omega_c$?
3. Largest delay the loop above tolerates?

### Solutions

```matlab
printf('1.  K = 2\n2.  omega_c Td radians\n3.  %.2f time units\n', PM*pi/180/w(kc))
```

```text
1.  K = 2
2.  omega_c Td radians
3.  0.38 time units
```

## Summary

- PM at crossover, GM at $-180°$.
- Aim for 45° to 60°.

**Next:** [chapter 9.7](../07-compensation/lesson.m.md): how to get the margin.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
