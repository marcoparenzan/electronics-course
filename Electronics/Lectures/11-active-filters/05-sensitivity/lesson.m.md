# 11.5 Sensitivity

**Question.** With real tolerances and a real op-amp, how far is the built filter from the designed one?

**You need:** [chapter 11.3](../03-sallen-key/lesson.m.md) and [chapter 10.7](../../10-operational-amplifiers/07-speed-limits/lesson.m.md). **You get:** sensitivity functions, Monte Carlo and the effect of the op-amp.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R$ tolerance | uniform | ±1% |
| $C$ tolerance | uniform | ±5% |
| $GBW, r_o$ | op-amp | 1 MHz, 100 Ω |

## Equations

The **sensitivity** of a quantity $y$ to a component $x$ is the relative change per relative change:

$$S^y_x = \frac{\partial y}{\partial x}\frac{x}{y} \tag{1}$$

For the unity-gain Sallen-Key with equal resistors,

$$S^{\omega_0}_{R,C} = -\tfrac12, \qquad S^Q_{C_1} = \tfrac12, \quad S^Q_{C_2} = -\tfrac12, \quad S^Q_R = 0 \tag{2}$$

All small. Another popular design uses equal $R$ and $C$ and an amplifier of gain $K$; then $Q = 1/(3-K)$ and

$$S^Q_K = \frac{K}{3-K} = 3Q - 1 \tag{3}$$

which grows with $Q$: the same topology can be robust or fragile.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
wp = 2*pi*1e3;  ws = 2*pi*5e3;  Ap = 1;  As = 40;
e2 = 10^(Ap/10) - 1;  n = 4;  wc = wp*e2^(-1/(2*n));
p = wc*exp(1j*pi*(2*(1:n) + n - 1)/(2*n));
R = 1e4;  Q = abs(p(1:2))./(-2*real(p(1:2)));
C1 = 2*Q/(wc*R);  C2 = 1./(2*Q*wc*R);
% sensitivities by finite differences
q = @(r1, r2, c1, c2) sqrt(r1*r2*c1*c2)/(c2*(r1 + r2));
h = 1e-6;  x = [R R C1(2) C2(2)];
for k = 1:4
  y = x;  y(k) = y(k)*(1 + h);
  S(k) = (q(y(1),y(2),y(3),y(4))/q(x(1),x(2),x(3),x(4)) - 1)/h;
end
S
```

```text
S =

   -0.0000   -0.0000    0.5000   -0.5000
```

### Monte Carlo

```matlab
rand('seed', 1);
f = logspace(2, 4.3, 200);  s = 1j*2*pi*f;  N = 300;
tol = @(v, t) v*(1 + t*(2*rand(1, 1) - 1));
all = zeros(N, numel(f));
for m = 1:N
  H = ones(size(s));
  for k = 1:2
    r1 = tol(R, 0.01);  r2 = tol(R, 0.01);  c1 = tol(C1(k), 0.05);  c2 = tol(C2(k), 0.05);
    H = H ./ (1 + s*c2*(r1 + r2) + s.^2*r1*r2*c1*c2);
  end
  all(m, :) = 20*log10(abs(H));
end
nom = -10*log10(1 + (2*pi*f/wc).^(2*n));
figure('Position', [0 0 620 560])
subplot(2,1,1); semilogx(f, nom, 'Color', blue, 'LineWidth', 2); hold on
semilogx(f, max(all), '--', 'Color', orange); semilogx(f, min(all), '--', 'Color', orange); ylabel('gain (dB)'); title('300 circuits: envelope and deviation')
subplot(2,1,2); semilogx(f, max(all) - nom, 'Color', orange); hold on; semilogx(f, min(all) - nom, 'Color', orange); ylabel('dB'); xlabel('frequency (Hz)')
dev = max(max(abs(all(:, f <= 1000) - repmat(nom(f <= 1000), N, 1))))
```

```text
dev = 0.7126
```

![Figure 1](lesson.m_images/cell-007-1.png)

### A real op-amp

```matlab
% one-pole amplifier with output resistance
amp = @(n, in, out, k) {sprintf('G%d 0 z%d %s %s 0.1', k, k, in, out), sprintf('R%d8 z%d 0 1meg', k, k), ...
      sprintf('C%d8 z%d 0 %.9g', k, k, 0.1/(2*pi*1e6)), sprintf('E%d y%d 0 z%d 0 1', k, k, k), sprintf('R%d9 y%d %s 100', k, k, out)};
g = logspace(2, 6.5, 400);
net = [{'V1 i 0 ac(1,0)', 'R1 i a 10k', 'R2 a b 10k', sprintf('C1 a m %.9g', C1(1)), sprintf('C2 b 0 %.9g', C2(1)), ...
        'R3 m c 10k', 'R4 c d 10k', sprintf('C3 c o %.9g', C1(2)), sprintf('C4 d 0 %.9g', C2(2))}, amp(1, 'b', 'm', 1), amp(2, 'd', 'o', 2)];
a = circuit_ac(net, g);
H = a.v(strcmp('o', a.nodes), :);
ideal = -10*log10(1 + (2*pi*g/wc).^(2*n));
figure; semilogx(g, ideal, '--', 'Color', gray); hold on; semilogx(g, 20*log10(abs(H)), 'Color', blue, 'LineWidth', 2)
ylim([-160 10]); xlabel('frequency (Hz)'); ylabel('gain (dB)'); title('The stopband stops improving'); legend('ideal', 'real op-amps', 'Location', 'southwest')
floor_dB = 20*log10(abs(H(end)))
```

```text
floor_dB = -81.2212
```

![Figure 2](lesson.m_images/cell-009-1.png)

## Check

The sensitivities are those of (2), and at high frequency the real circuit is far above the ideal one.

```matlab
assert(max(abs(S - [0 0 0.5 -0.5])) < 1e-4, '(2)')
assert(dev < 1.5, 'passband')
assert(20*log10(abs(H(end))) > ideal(end) + 40, 'feedthrough')
assert(max(abs(20*log10(abs(H(g <= 1000))) - ideal(g <= 1000))) < 0.3, 'passband with real op-amp')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

In the passband, within about a decibel, mostly because of the capacitors. Far in the stopband the op-amp sets the limit, not the design.

## Limits

- **Uniform tolerances** are an assumption; real parts have other distributions and drift with temperature.
- Add an $RC$ section at the output if the high-frequency floor matters.

## Exercises

1. $S^Q_K$ for $Q = 5$ in the gain-$K$ design?
2. Change of $Q$ for a 1% gain error there?
3. Which parts would you buy at 1%?

### Solutions

```matlab
printf('1.  %d\n', 3*5 - 1)
printf('2.  about %d%%\n', 3*5 - 1)
printf('3.  the capacitors: they dominate the spread\n')
```

```text
1.  14
2.  about 14%
3.  the capacitors: they dominate the spread
```

## Summary

- Check sensitivity before choosing a topology.
- Monte Carlo shows the spread; a simulation with a real amplifier shows the limits.

**Next:** part 12, digital electronics.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
