# 13.5 The PID controller

**Question.** What does each of the three terms of a PID do?

**You need:** [chapter 13.3](../03-step-response-and-steady-state-error/lesson.m.md). **You get:** P, PI, PD and PID on the same plant.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s+1)^3$ |
| $K_p, K_i, K_d$ | gains | 3, 1.5, 2 |
| $N$ | derivative filter | 20 rad/s |

```matlab
schematic({
  'terminal 0,2 @left r'
  'box 0,2 2,2 r-y'
  'box 2,2 4,2 PID'
  'box 4,2 6,2 G(s)'
  'wire 6,2 8,2'
  'terminal 8,2 @right y'
  'wire 7,2 7,0.5'
  'wire 7,0.5 1,0.5'
  'wire 1,0.5 1,1.62'
}, 'PID in a unity loop')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

$$u = K_pe + K_i\int e\,dt + K_d\frac{de}{dt} \quad\Longleftrightarrow\quad C(s) = K_p + \frac{K_i}{s} + \frac{K_ds}{1 + s/N} \tag{1}$$

- **P**: acts on the present error; alone it leaves $e_\infty = 1/(1+K_p)$.
- **I**: acts on the past; the error must go to zero, at the price of phase.
- **D**: acts on the trend; adds phase lead and damping, amplifies noise, hence the filter.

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
G_num = 1;  G_den = [1 3 3 1];  N = 20;
function [num, den] = closed(Kp, Ki, Kd, N, Gn, Gd)
  if Ki == 0
    cn = [Kp/N + Kd, Kp];  cd = [1/N 1];
  else
    cn = [Kp/N + Kd, Kp + Ki/N, Ki];  cd = [1/N 1 0];
  end
  num = conv(cn, Gn);
  den = padd(conv(cd, Gd), num);
end
```

```matlab
gains = [3 0 0; 3 1.5 0; 3 0 2; 3 1.5 2];
t = 0:0.01:40;  col = {gray, orange, 'k', blue};
figure; hold on
for m = 1:4
  [n, d] = closed(gains(m,1), gains(m,2), gains(m,3), N, G_num, G_den);
  y(m, :) = tfstep(n, d, t);
  plot(t, y(m, :), 'Color', col{m}, 'LineWidth', 2)
  over(m) = max(y(m, :)) - y(m, end);
  err(m) = 1 - y(m, end);
end
legend('P', 'PI', 'PD', 'PID'); xlabel('time (s)'); ylabel('output'); title('Same plant, four controllers')
overshoot = over
steadyError = err
```

```text
overshoot =

    0.3233    0.6430    0.1540    0.1726

steadyError =

    0.2500   -0.0030    0.2500   -0.0000
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

P and PD leave the error $1/(1+K_p)$; PI and PID remove it; D lowers the overshoot.

```matlab
assert(max(abs(err([1 3]) - 1/4)) < 1e-3, 'P error')
assert(max(abs(err([2 4]))) < 0.01, 'I removes it')
assert(over(3) < over(1) && over(4) < over(2), 'D damps')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

P sets the strength of the reaction, I removes the residual error, D damps. Together they give a fast, exact and calm response.

## Limits

- **Ideal derivative is not realisable** and would amplify noise without bound.
- Gains here were chosen by hand; chapter 13.6 gives a method.

## Exercises

1. Proportional error with $K_p = 9$?
2. Largest $K_p$ for P control of this plant?
3. High-frequency gain of our D term?

### Solutions

```matlab
printf('1.  %.0f%%\n', 100/(1 + 9))
printf('2.  8 (see chapter 13.6)\n')
printf('3.  Kd N = %d\n', 2*N)
```

```text
1.  10%
2.  8 (see chapter 13.6)
3.  Kd N = 40
```

## Summary

- P: present, I: past, D: trend.

**Next:** [chapter 13.6](../06-tuning-a-pid/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
