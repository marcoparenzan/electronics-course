# 18.5 Tolerances: Monte Carlo

**Question.** The worst case of chapter 18.4 says that the 1 kHz filter may be off by −10 % to +12 %. If I build many of them with random parts, what fraction meets a specification of ±5 %, and which component should get the tighter tolerance?

**You need:** [chapter 18.4](../04-tolerances-the-worst-case/lesson.m.md). **You get:** the distribution of the cutoff for random parts, the standard deviation predicted by the sensitivities, the yield against a specification, and the yield as a function of the capacitor tolerance: the quantity that decides how much a tighter part is worth.

## The setting

The filter of chapter 18.4: $R = 1.6$ kΩ with 1 % tolerance, $C = 100$ nF with 10 %, $f_c = 1/(2\pi RC)$, nominal 994.7 Hz. A tolerance only says where the value cannot be. To draw random parts we must say how it is **distributed**, and the two choices below are assumptions, not data:

| Model | Distribution of each part | Standard deviation |
|---|---|---|
| uniform | flat inside ±$t$ (a sorted batch) | $t/\sqrt3$ |
| Gaussian | bell with $\sigma = t/3$ (a process centred on the nominal value, limits at $3\sigma$) | $t/3$ |

The Gaussian parts are **not truncated**: a few exceed their tolerance, as parts that are sold with a "3σ" tolerance do.

## Equations

A random draw $x_i = x_{i,0}(1 + \tau_i)$ with $\tau_i$ of standard deviation $\sigma_i$ gives, to first order (chapter 18.4, formula (2)), a deviation of $f$

$$\frac{\delta f}{f} \approx \sum_i S_i\,\tau_i \qquad\Rightarrow\qquad \sigma_f = \sqrt{\sum_i (S_i\sigma_i)^2} \tag{1}$$

For the filter $S_R = S_C = -1$. With the uniform model $\sigma_i = t_i/\sqrt3$, so $\sigma_f$ is the root-sum-square of chapter 18.4 divided by $\sqrt3$; with the Gaussian model it is divided by 3. The sum of several independent errors tends to a bell shape whatever each one looks like; the limits of the sum never exceed the corners.

The **yield** for a specification $|\delta f/f| \le s$ is the fraction of parts that meet it,

$$Y(s) = P\!\left(\left|\frac{\delta f}{f}\right| \le s\right) \tag{2}$$

Monte Carlo estimates $Y$ by drawing $N$ parts and counting; with $N = 10^5$ the standard error of an estimated fraction $Y$ is $\sqrt{Y(1-Y)/N} \le 0.16$ %.

## Compute

$10^5$ filters for each model, and the deviation of the cutoff of each from the nominal 994.7 Hz.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
R0 = 1600;  C0 = 100e-9;  tR = 0.01;  tC = 0.10;  N = 100000;
rand('seed', 11);  randn('seed', 12);
dev = @(r, c) 100*(1./((1 + r).*(1 + c)) - 1);
du = dev(tR*(2*rand(1, N) - 1), tC*(2*rand(1, N) - 1));
dg = dev(tR/3*randn(1, N), tC/3*randn(1, N));
rss = 100*sqrt(tR^2 + tC^2);
printf('uniform : std %.2f %% (formula %.2f %%), range %.2f .. %.2f %%\n', std(du), rss/sqrt(3), min(du), max(du))
printf('gaussian: std %.2f %% (formula %.2f %%), range %.2f .. %.2f %%\n', std(dg), rss/3, min(dg), max(dg))
```

```text
uniform : std 5.84 % (formula 5.80 %), range -9.94 .. 12.23 %
gaussian: std 3.36 % (formula 3.35 %), range -12.56 .. 18.72 %
```

The standard deviations agree with (1). The uniform draws never leave the corners of chapter 18.4, −10.0 % and +12.2 %; the Gaussian ones reach well beyond them, because the model has no limit.

### The distribution

Both histograms, in percent of the 10⁵ parts per bin of 0.5 %, with the corners of the worst case.

```matlab
edges = -20:0.5:30;  centers = edges(1:end-1) + 0.25;
cu = zeros(size(centers));  cg = zeros(size(centers));
for j = 1:numel(centers)
  cu(j) = sum(du >= edges(j) & du < edges(j + 1));
  cg(j) = sum(dg >= edges(j) & dg < edges(j + 1));
end
figure
plot(centers, 100*cu/N, 'Color', blue, 'LineWidth', 2); hold on
plot(centers, 100*cg/N, 'Color', orange, 'LineWidth', 2)
plot([-9.99 -9.99], [0 9], 'Color', gray); plot([12.23 12.23], [0 9], 'Color', gray)
xlabel('deviation of the cutoff (%)'); ylabel('parts per bin (%)'); title('Random parts stay inside the corners: usually well inside'); legend('uniform parts', 'Gaussian parts', 'corners')
```

![Figure 1](lesson.m_images/cell-006-1.png)

### The yield

The fraction of parts inside ±5 % and ±10 % for both models, and how often a part leaves the worst-case range of chapter 18.4 (Gaussian parts only; the uniform ones cannot).

```matlab
for s = [5 10]
  printf('inside +-%2d %%: uniform %.2f %%, Gaussian %.2f %%\n', s, 100*mean(abs(du) <= s), 100*mean(abs(dg) <= s))
end
outside = 100*mean(dg < -9.99 | dg > 12.23);
printf('Gaussian parts outside the corners of chapter 18.4: %.3f %%\n', outside)
```

```text
inside +- 5 %: uniform 50.27 %, Gaussian 86.56 %
inside +-10 %: uniform 95.36 %, Gaussian 99.61 %
Gaussian parts outside the corners of chapter 18.4: 0.115 %
```

With uniform 10 % capacitors **half** of the filters miss a ±5 % specification, and about 4.7 % miss ±10 % although the worst case is only 12 %; with Gaussian parts of the same nominal tolerance 86 % meet ±5 %. The distribution inside the tolerance matters as much as the tolerance: the datasheet says only the limit.

### What a better capacitor buys

The yield for ±5 % as the capacitor tolerance goes from 1 % to 20 %, resistor fixed at 1 %, uniform model, 40 000 parts per point.

```matlab
tCs = [0.01 0.02 0.05 0.10 0.20];
Y = zeros(size(tCs));
for j = 1:numel(tCs)
  d = dev(tR*(2*rand(1, 40000) - 1), tCs(j)*(2*rand(1, 40000) - 1));
  Y(j) = 100*mean(abs(d) <= 5);
  printf('capacitor %4.0f %%: yield %6.2f %%\n', 100*tCs(j), Y(j))
end
figure
semilogx(100*tCs, Y, 'o-', 'Color', blue, 'LineWidth', 2)
xlabel('capacitor tolerance (%)'); ylabel('yield for +-5 % (%)'); title('Past 5 % the capacitor decides the yield')
```

```text
capacitor    1 %: yield 100.00 %
capacitor    2 %: yield 100.00 %
capacitor    5 %: yield  94.58 %
capacitor   10 %: yield  50.13 %
capacitor   20 %: yield  24.59 %
```

![Figure 2](lesson.m_images/cell-010-1.png)

## Check

```matlab
assert(abs(std(du)/(rss/sqrt(3)) - 1) < 0.03, 'uniform standard deviation, formula (1)')
assert(abs(std(dg)/(rss/3) - 1) < 0.03, 'Gaussian standard deviation, formula (1)')
assert(min(du) >= -10.0 && max(du) <= 12.24, 'uniform parts stay inside the corners')
assert(abs(mean(abs(du) <= 5) - 0.50) < 0.02, 'half of the uniform parts meet +-5 %')
assert(abs(mean(abs(dg) <= 5) - 0.865) < 0.02, 'Gaussian yield')
assert(Y(1) > 99.9 && Y(2) > 99.9, 'tight capacitors: all parts meet the specification')
assert(Y(5) < 30 && all(diff(Y) <= 0.5), 'the yield falls as the tolerance grows')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

With a 1 % resistor and a 10 % capacitor, a uniform batch has a standard deviation of 5.8 % in the cutoff and only **half** of it meets ±5 %; the worst case of chapter 18.4 (−10 % to +12 %) is never exceeded by uniform parts and reached by almost none. The capacitor dominates, so spending on the resistor is pointless: a 2 % capacitor gives full yield for ±5 %, and the yield falls fast once the capacitor tolerance passes the specification.

## Limits

- **The distributions are assumed.** Real parts of a given tolerance may be bimodal (the good ones taken out of the batch and sold as a tighter grade), skewed, or correlated; none of that is in the draws.
- The parts are independent. Two capacitors from the same reel or two resistors on one substrate vary together, which changes the result a lot for ratios: that is the reason matched networks exist.
- Only the initial tolerance is modelled; temperature, ageing and bias are not.
- The yields are estimates with the sampling error of (2): about 0.2 % at $10^5$ draws and up to 0.25 % at 40 000. The random numbers differ between languages (MatSharp's from the others), so the second decimal of each figure may differ.
- The filter is a formula, not a simulation of the circuit; a design with more components would also need the correlation of their sensitivities.

## Exercises

1. What yield for ±3 % do you expect with a 5 % capacitor? Check with the second plot's method.
2. Show with (1) that doubling the resistor tolerance from 1 % to 2 % hardly changes $\sigma_f$ for a 10 % capacitor.
3. For the amplifier gain of chapter 18.4 with two 1 % resistors, estimate the yield for ±1 % with the uniform model.

### Solutions

1. With $t_R = 1$ %, $t_C = 5$ % uniform, $\sigma_f = \sqrt{0.01^2 + 0.05^2}/\sqrt3 = 2.9$ %; a bell of that width would have about 68 % inside ±3 %, but the sum of two flat distributions is flatter than a bell, and a Monte Carlo run with these tolerances gives about 60 %.
2. $\sigma_f \propto \sqrt{t_R^2 + t_C^2}$: from $\sqrt{1 + 100}$ to $\sqrt{4 + 100}$ is a 1.5 % change.
3. The two contributions are of equal size, $S = 0.91$ times 1 % each, uniform on $[-0.91, 0.91]$ %; their sum has a triangular distribution of half-width 1.82 %, and the fraction inside ±1 % is $1 - (1.82 - 1)^2/1.82^2 = 80$ %.
