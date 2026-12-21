# 13.3 Step response and steady-state error

**Question.** Which numbers say whether a loop is good?

**You need:** [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** overshoot, peak and settling time from the poles; steady error from the system type.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\zeta$ | damping | 0.2 to 0.8 |
| $\omega_n$ | natural frequency | 10 rad/s |
| $K$ | loop gain | 10 |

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
}, 'Unity feedback')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

For $\dfrac{\omega_n^2}{s^2 + 2\zeta\omega_n s + \omega_n^2}$ with $\zeta < 1$:

$$M_p = e^{-\pi\zeta/\sqrt{1-\zeta^2}}, \quad t_p = \frac{\pi}{\omega_n\sqrt{1-\zeta^2}}, \quad t_s \approx \frac{4}{\zeta\omega_n}\ (2\%) \tag{1}$$

With unity feedback the error is $E = R/(1+L)$, and by the final value theorem

$$e_\infty = \lim_{s\to0} \frac{sR(s)}{1 + L(s)} \tag{2}$$

The **type** is the number of integrators in $L$. Type 0: step error $1/(1+K)$. Type 1: no step error, ramp error $1/K_v$ with $K_v = \lim sL(s)$.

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
wn = 10;  zeta = [0.2 0.5 0.8];  t = 0:0.001:3;
figure; hold on; col = {blue, orange, gray};
for k = 1:3
  y = tfstep(wn^2, [1 2*zeta(k)*wn wn^2], t);
  plot(t, y, 'Color', col{k}, 'LineWidth', 2)
  [pk, j] = max(y);  Mp(k) = pk - 1;  tp(k) = t(j);
  out = find(abs(y - 1) > 0.02);  ts(k) = t(out(end));
end
legend('0.2', '0.5', '0.8'); xlabel('time (s)'); ylabel('output'); title('Damping sets the overshoot')
measured = [zeta; Mp; tp; ts]
```

```text
measured =

    0.2000    0.5000    0.8000
    0.5266    0.1630    0.0152
    0.3210    0.3630    0.5240
    1.9600    0.8070    0.3750
```

![Figure 2](lesson.m_images/cell-007-1.png)

### Error: type 0 and type 1

```matlab
K = 10;  t = 0:0.002:30;
y0 = tfstep(K, [1 1+K], t);                % L = K/(s+1)
y1 = tfstep(K, [1 1 K], t);                % L = K/(s(s+1))
ramp1 = tfstep(K, [1 1 K 0], t);           % ramp response of the type 1 loop
err = [1 - y0(end), 1 - y1(end), t(end) - ramp1(end)]
```

```text
err =

    0.0909    0.0000    0.1000
```

## Check

The measured values agree with (1) and (2).

```matlab
assert(max(abs(Mp - exp(-pi*zeta./sqrt(1 - zeta.^2)))) < 0.002, 'Mp')
assert(max(abs(tp - pi./(wn*sqrt(1 - zeta.^2)))) < 0.002, 'tp')
assert(max(ts./(4./(zeta*wn))) < 1.2, 'ts')
assert(max(abs(err - [1/(1+K), 0, 1/K])) < 0.002, '(2)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Overshoot, settling time and steady error. The first two come from the dominant poles, the last from the gain and the integrators at zero frequency.

## Limits

- **Formulas (1) are for two poles and no zeros**; use them as estimates elsewhere.

## Exercises

1. $\zeta$ for 5% overshoot?
2. Gain for 1% step error, type 0?
3. Ramp error of a type 0 loop?

### Solutions

```matlab
printf('1.  %.2f\n', -log(0.05)/sqrt(pi^2 + log(0.05)^2))
printf('2.  %d\n', 99)
printf('3.  grows without bound\n')
```

```text
1.  0.69
2.  99
3.  grows without bound
```

## Summary

- Poles give speed and ringing.
- Integrators remove steady error.

**Next:** [chapter 13.4](../04-root-locus/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
