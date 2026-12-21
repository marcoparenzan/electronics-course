# 13.4 Root locus

**Question.** Where do the closed-loop poles go as the gain grows?

**You need:** [chapter 9.4](../../09-feedback-and-stability/04-loop-gain-when-feedback-oscillates/lesson.m.md). **You get:** the locus computed, and the rules that predict it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(s)$ | loop | $K/(s(s+2)(s+5))$ |
| $K$ | gain | 0 to 200 |

```matlab
schematic({
  'terminal 0,2 @left r'
  'box 0,2 2,2 r-y'
  'box 2,2 4,2 K'
  'box 4,2 6,2 G(s)'
  'wire 6,2 8,2'
  'terminal 8,2 @right y'
  'wire 7,2 7,0.5'
  'wire 7,0.5 1,0.5'
  'wire 1,0.5 1,1.62'
}, 'The closed-loop poles solve 1 + K G(s) = 0')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The closed-loop poles are the roots of

$$s(s+2)(s+5) + K = 0 \tag{1}$$

Rules that predict the picture:

- it starts ($K=0$) at the open-loop poles;
- with 3 poles and no zeros, three branches leave along asymptotes at $60°, 180°, 300°$ from the centroid $\sigma = (0-2-5)/3$;
- two branches leave the real axis where $dK/ds = 0$: $3s^2 + 14s + 10 = 0$;
- they cross the imaginary axis where (1) has roots $\pm j\omega$: $K = 70$, $\omega = \sqrt{10}$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
% exact response of b(s)/a(s) to a unit step on the time grid t
function y = tfstep(b, a, t)
  b = b(:).'/a(1);  a = a(:).'/a(1);
  n = numel(a) - 1;  b = [zeros(1, n+1-numel(b)) b];
  if n == 1
    A = -a(2);
  else
    A = [zeros(n-1, 1) eye(n-1); -fliplr(a(2:end))];
  end
  B = zeros(n, 1);  B(n) = 1;
  C = fliplr(b(2:end) - b(1)*a(2:end));
  M = expm([A B; zeros(1, n+1)]*(t(2) - t(1)));
  x = zeros(n, 1);  y = zeros(size(t));
  for k = 1:numel(t)
    y(k) = C*x + b(1);
    x = M(1:n, 1:n)*x + M(1:n, n+1);
  end
end
% sum of two polynomials of different length
function s = padd(p, q)
  m = max(numel(p), numel(q));
  s = [zeros(1, m-numel(p)) p] + [zeros(1, m-numel(q)) q];
end
```

```matlab
K = linspace(0, 200, 4001);
P = zeros(3, numel(K));
for m = 1:numel(K)
  P(:, m) = roots([1 7 10 K(m)]);
end
sb = roots([3 14 10]);  sb = max(real(sb))
Kb = -polyval([1 7 10 0], sb)
```

```text
sb = -0.8804
Kb = 4.0607
```

```matlab
figure; plot(real(P(:)), imag(P(:)), '.', 'Color', blue); hold on
plot([0 -2 -5], [0 0 0], 'x', 'Color', orange); plot([0 0], sqrt(10)*[1 -1], 'o', 'Color', orange)
grid on; xlim([-9 3]); ylim([-6 6]); xlabel('real'); ylabel('imaginary'); title('Root locus')
```

![Figure 2](lesson.m_images/cell-008-1.png)

### What it looks like in time

```matlab
t = 0:0.01:12;  g = [sb*0 + Kb, 10, 40, 70];
figure; hold on; col = {gray, blue, orange, 'k'};
for m = 1:4
  plot(t, tfstep(g(m), [1 7 10 g(m)], t), 'Color', col{m}, 'LineWidth', 1.5)
end
legend('breakaway', 'K = 10', 'K = 40', 'K = 70'); xlabel('time (s)'); ylabel('output'); title('From slow to oscillating')
```

![Figure 3](lesson.m_images/cell-010-1.png)

```matlab
worst = max(real(P), [], 1);
Kcrit = K(find(worst > 0, 1))
```

```text
Kcrit = 70.0500
```

## Check

The computed locus confirms the crossing and the breakaway.

```matlab
assert(abs(Kcrit - 70) < 0.1, 'crossing')
assert(max(abs(roots([1 7 10 70]) - [-7; 1j*sqrt(10); -1j*sqrt(10)])) < 1e-6 || max(abs(real(roots([1 7 10 70])) - [-7;0;0])) < 1e-6 || abs(max(real(roots([1 7 10 70])))) < 1e-9, 'roots at 70')
assert(abs(sum(P(:, 100)) + 7) < 1e-9, 'sum of the poles is constant')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

They start at the open-loop poles, two of them meet at $-0.88$, turn complex and reach the imaginary axis at $K = 70$: beyond, the loop is unstable.

## Limits

- **The locus shows one parameter**; for two, plot families.
- Zeros of $L$ attract branches: the idea behind the PD and lead controllers.

## Exercises

1. Centroid of the asymptotes?
2. $K$ at the breakaway?
3. Sum of the three poles for any $K$?

### Solutions

```matlab
printf('1.  %.3f\n', -7/3)
printf('2.  %.2f\n', Kb)
printf('3.  -7: when two go right, the third goes left\n')
```

```text
1.  -2.333
2.  4.06
3.  -7: when two go right, the third goes left
```

## Summary

- Closed-loop poles move with the gain.
- Too much gain: instability.

**Next:** [chapter 13.5](../05-the-pid-controller/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
