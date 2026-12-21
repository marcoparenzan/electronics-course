# 15.8 The averaged model

**Question.** Why does the output of a boost first go down when we ask for more?

**You need:** [chapter 4.9](../../04-poles-zeros-and-frequency-response/09-phase-delay-and-right-half-plane-zeros/lesson.m.md) and [chapter 15.4](../04-boost-and-buck-boost/lesson.m.md). **You get:** the averaged model, its small-signal transfer function and the right-half-plane zero.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 12 V |
| $L, C, R$ | | 1 mH, 100 µF, 10 Ω |
| $D$ | | 0.5, then 0.55 |
| $f$ | | 100 kHz |

## Equations

If the circuit moves slowly compared with the switching period, average the two configurations:

$$\dot{\bar x} = \big(dA_{on} + (1-d)A_{off}\big)\bar x + b \tag{1}$$

For the boost, with $d' = 1-d$: $L\dot i = V_{in} - d'v$, $C\dot v = d'i - v/R$. Linearising around an operating point,

$$\frac{\hat v(s)}{\hat d(s)} = \frac{V_o}{d'}\;\frac{1 - \dfrac{sL}{d'^2R}}{1 + \dfrac{sL}{d'^2R} + \dfrac{s^2LC}{d'^2}} \tag{2}$$

The numerator has a zero in the **right half plane**, at $\omega_z = d'^2R/L$: more duty means less time feeding the output, so it dips before it rises.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
% exact solution of a circuit that alternates between x' = A1 x + b1 (fraction D of the period) and x' = A2 x + b2
function [t, x] = switched(A1, b1, A2, b2, D, T, periods, steps, x0)
  n = numel(x0);  n1 = max(1, round(D*steps));  n2 = max(1, steps - n1);
  M1 = expm([A1 b1; zeros(1, n+1)]*(D*T/n1));
  M2 = expm([A2 b2; zeros(1, n+1)]*((1-D)*T/n2));
  x = zeros(n, periods*(n1+n2) + 1);  t = zeros(1, periods*(n1+n2) + 1);
  x(:, 1) = x0;  k = 1;
  for p = 1:periods
    for j = 1:n1+n2
      if j <= n1, M = M1; h = D*T/n1; else, M = M2; h = (1-D)*T/n2; end
      x(:, k+1) = M(1:n, 1:n)*x(:, k) + M(1:n, n+1);
      t(k+1) = t(k) + h;  k = k + 1;
    end
  end
end
```

```matlab
Vin = 12;  L = 1e-3;  C = 100e-6;  R = 10;  T = 10e-6;  D1 = 0.5;  D2 = 0.55;
Aon = [0 0; 0 -1/(R*C)];  Aoff = [0 -1/L; 1/C -1/(R*C)];  b = [Vin/L; 0];
x0 = [Vin/((1-D1)^2*R); Vin/(1-D1)];
[t1, x1] = switched(Aon, b, Aoff, b, D1, T, 300, 20, x0);
[t2, x2] = switched(Aon, b, Aoff, b, D2, T, 900, 20, x1(:, end));
t = [t1, t1(end) + t2(2:end)];  x = [x1, x2(:, 2:end)];
```

```matlab
rhs = @(tt, z) [(Vin - (1 - D1 - 0.05*(tt > 3e-3))*z(2))/L; ((1 - D1 - 0.05*(tt > 3e-3))*z(1) - z(2)/R)/C];
[ta, za] = ode45(rhs, [0 12e-3], x0, odeset('RelTol', 1e-7, 'MaxStep', 2e-5));
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(1e3*t, x(2,:), 'Color', gray); hold on; plot(1e3*ta, za(:,2), 'Color', blue, 'LineWidth', 2); ylabel('output (V)'); title('A step of duty cycle at 3 ms'); legend('switched', 'averaged', 'Location', 'southeast')
subplot(2,1,2); plot(1e3*t, x(1,:), 'Color', gray); hold on; plot(1e3*ta, za(:,1), 'Color', orange, 'LineWidth', 2); ylabel('inductor current (A)'); xlabel('time (ms)')
before = za(find(ta > 2.9e-3, 1), 2)
dip = min(za(ta > 3e-3 & ta < 3.5e-3, 2)) - before
after = za(end, 2)
```

```text
before = 24
dip = -0.3909
after = 26.6588
```

![Figure 1](lesson.m_images/cell-007-1.png)

### The transfer function

```matlab
d = 1 - D1;  Vo = Vin/d;
num = Vo/d*[-L/(d^2*R) 1];  den = [L*C/d^2, L/(d^2*R), 1];
zero = roots(num)
w = logspace(1, 5, 500);  H = polyval(num, 1j*w)./polyval(den, 1j*w);
ph = cumsum([angle(H(1)), angle(H(2:end)./H(1:end-1))])*180/pi;
figure('Position', [0 0 620 520])
subplot(2,1,1); semilogx(w, 20*log10(abs(H)), 'Color', blue, 'LineWidth', 2); ylabel('dB'); title('Duty cycle to output')
subplot(2,1,2); semilogx(w, ph, 'Color', orange, 'LineWidth', 2); ylabel('phase (deg)'); xlabel('rad/s')
```

```text
zero = 2.5000e+03
```

![Figure 2](lesson.m_images/cell-009-1.png)

## Check

The averaged model follows the switched one, dips first, and settles at the new ratio.

```matlab
avg = @(a, b_) interp1(t, x(2,:), a);
assert(max(abs(interp1(t, x(2,:), ta) - za(:,2))) < 0.8, '(1)')
assert(dip < -0.1 && after > before + 1.5, 'initial inverse response')
assert(abs(zero - (1-D1)^2*R/L) < 1e-6 && zero > 0, 'RHP zero')
assert(ph(end) < -240, 'phase')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

To raise the output the switch must stay closed longer, and during that time the capacitor gets nothing. The zero adds phase lag while the gain rises: the loop must be slow compared with it.

## Limits

- **Averaging loses the ripple** and is valid well below the switching frequency.
- The zero moves with load and duty cycle: design for the worst case.

## Exercises

1. Zero frequency in hertz?
2. At what load does it get lowest?
3. Why has the buck no such zero?

### Solutions

```matlab
printf('1.  %.0f Hz\n', zero/(2*pi))
printf('2.  at the heaviest load (smallest R)\n')
printf('3.  its switch connects the source to the output filter directly\n')
```

```text
1.  398 Hz
2.  at the heaviest load (smallest R)
3.  its switch connects the source to the output filter directly
```

## Summary

- Average the states; linearise; watch for the RHP zero.

**Next:** [chapter 15.9](../09-controlling-a-converter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
