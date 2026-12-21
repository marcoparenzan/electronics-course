# 9.4 Loop gain: when feedback oscillates

**Question.** The more loop gain, the better. Why not take as much as possible?

**You need:** [chapter 4.4](../../04-poles-zeros-and-frequency-response/04-poles-and-zeros/lesson.m.md) and [chapter 9.3](../03-feedback-bandwidth-and-distortion/lesson.m.md). **You get:** closed-loop poles moving with the gain, and the limit of stability.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(s)$ | loop gain | $K/(1+s\tau)^3$ |
| $\tau$ | each stage | 1 (time unit) |

## Equations

The closed loop $H = A/(1+L)$ has its poles where $1 + L(s) = 0$. For three equal stages:

$$(1 + s\tau)^3 + K = 0 \tag{1}$$

whose roots are $s\tau = -1 + \sqrt[3]{K}\,e^{\pm j\pi/3}$ and $-1 - \sqrt[3]{K}$. The complex pair reaches the imaginary axis when

$$\sqrt[3]{K}\cos 60^\circ = 1 \;\Rightarrow\; K = 8, \qquad \omega_{osc} = \frac{\sqrt3}{\tau} \tag{2}$$

At that gain the phase of $L$ is $-180°$ and its magnitude 1: the fed-back signal arrives in step and as large as it left.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
K = linspace(0, 20, 201);  P = zeros(3, numel(K));
for j = 1:numel(K), P(:,j) = roots([1 3 3 1+K(j)]); end
figure; plot(real(P(:)), imag(P(:)), '.', 'Color', blue); hold on
plot([0 0], [-2.6 2.6], 'k'); plot(-1, 0, 'x', 'Color', orange, 'MarkerSize', 12)
xlim([-4 1]); xlabel('real part'); ylabel('imaginary part'); title('Closed-loop poles as K goes from 0 to 20')
```

![Figure 1](lesson.m_images/cell-005-1.png)

### In time

The step response for three values of $K$: three first-order stages with feedback, by `ode45`.

```matlab
figure('Position', [0 0 620 700])
Ks = [2 6 10];
for k = 1:3
  K3 = Ks(k);
  [t, x] = ode45(@(t, x) [K3*(1 - x(3)) - x(1); x(1) - x(2); x(2) - x(3)], [0 30], [0; 0; 0], odeset('RelTol', 1e-8));
  subplot(3,1,k); plot(t, x(:,3), 'Color', blue, 'LineWidth', 2); ylabel(sprintf('K = %d', K3))
  if k == 1, title('Step response'), end
  last{k} = x(:,3);  tt{k} = t;
end
xlabel('time / tau')
```

![Figure 2](lesson.m_images/cell-007-1.png)

## Check

The roots against (2); growth or decay as predicted; the period of the oscillation at the limit.

```matlab
assert(abs(max(real(roots([1 3 3 9])))) < 1e-6, '(2)')
assert(abs(max(abs(imag(roots([1 3 3 9])))) - sqrt(3)) < 1e-6, 'frequency')
amp = @(k, a, b) max(abs(last{k}(tt{k} > a & tt{k} < b) - Ks(k)/(1 + Ks(k))));
assert(amp(1, 20, 30) < amp(1, 0, 10) && amp(3, 20, 30) > amp(3, 0, 10), 'decay and growth')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Because the poles of the closed loop move with the gain: with three lags, above a loop gain of 8 the circuit oscillates and grows.

## Limits

- **Real oscillations stop growing** when the amplifier saturates.
- **Delays** add phase without limit and lower the safe gain further.

## Exercises

1. Can two poles become unstable?
2. Maximum $K$ for four equal poles?
3. Steady-state error of the step with $K = 6$?

### Solutions

```matlab
printf('1.  no: their phase only approaches 180 degrees\n')
printf('2.  %.0f\n', 1/cos(pi/4)^4)
printf('3.  1/7 = %.3f of the final value\n', 1/7)
```

```text
1.  no: their phase only approaches 180 degrees
2.  4
3.  1/7 = 0.143 of the final value
```

## Summary

- Closed-loop poles: $1 + L(s) = 0$.
- Phase $-180°$ with $\lvert L\rvert \ge 1$: instability.

**Next:** [chapter 9.5](../05-the-nyquist-criterion/lesson.m.md): deciding it from a drawing.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
