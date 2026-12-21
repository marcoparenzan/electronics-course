# 15.3 The buck converter

**Question.** What is the output of the buck converter, and why?

**You need:** [chapter 2.2](../../02-circuits-with-memory/02-the-inductor/lesson.m.md) and [chapter 15.1](../01-why-switch/lesson.m.md). **You get:** volt-second and charge balance, confirmed by an exact switched simulation.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 24 V |
| $D$ | duty cycle | 0.5 |
| $L, C, R$ | | 100 µH, 100 µF, 6 Ω |
| $f$ | | 100 kHz |

```matlab
schematic({
  'vsource 0,2 0,0 @left V_{in}'
  'switch 0,2 2,2 S'
  'diode 2,0 2,2 D'
  'inductor 2,2 4,2 L'
  'capacitor 4,2 4,0 C'
  'wire 4,2 6,2'
  'resistor 6,2 6,0 R'
  'wire 0,0 6,0'
}, 'Buck converter')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

In periodic steady state the current of the inductor and the voltage of the capacitor return to where they started. Therefore the **average voltage across $L$ is zero** and the **average current into $C$ is zero**:

$$D(V_{in} - V_o) + (1-D)(-V_o) = 0 \;\Rightarrow\; V_o = DV_{in}, \qquad I_L = \frac{V_o}{R} \tag{1}$$

The state $x = [i_L, v_C]^T$ obeys $\dot x = Ax + b$, the same $A$ in both states, $b = [V_{in}/L, 0]$ with the switch closed and zero with the diode conducting.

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
Vin = 24;  D = 0.5;  L = 100e-6;  C = 100e-6;  R = 6;  T = 10e-6;
A = [0 -1/L; 1/C -1/(R*C)];  b = [Vin/L; 0];
[t, x] = switched(A, b, A, [0; 0], D, T, 1500, 40, [0; 0]);
```

```matlab
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(1e3*t, x(2,:), 'Color', blue, 'LineWidth', 2); ylabel('output (V)'); title('Start-up and steady state')
k = numel(t) - 120 : numel(t);
subplot(2,1,2); plot(1e6*(t(k) - t(k(1))), x(1,k), 'Color', orange, 'LineWidth', 2); ylabel('inductor current (A)'); xlabel('time (us), last three periods')
last = numel(t) - 40 : numel(t);
Vo = trapz(t(last), x(2,last))/T
IL = trapz(t(last), x(1,last))/T
ripple = max(x(1,last)) - min(x(1,last))
predicted = (Vin - D*Vin)*D*T/L
```

```text
Vo = 12.0000
IL = 2.0000
ripple = 0.6001
predicted = 0.6000
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The averages are those of (1) and the current ripple is the slope times the on-time.

```matlab
assert(abs(Vo - D*Vin) < 1e-3 && abs(IL - D*Vin/R) < 1e-3, '(1)')
assert(abs(ripple/predicted - 1) < 0.01, 'ripple')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

$V_o = DV_{in}$: the inductor cannot hold a DC voltage, so the output must equal the average of the switch node.

## Limits

- **Continuous conduction** assumed: the current never reaches zero (chapter 15.5).
- Ideal switch and diode.

## Exercises

1. $D$ for 5 V from 24 V?
2. Ripple with 47 µH?
3. Why does the start-up overshoot?

### Solutions

```matlab
printf('1.  %.3f\n', 5/24)
printf('2.  %.2f A\n', predicted*100/47)
printf('3.  L and C form a lightly damped resonance, Q = %.1f\n', R*sqrt(C/L))
```

```text
1.  0.208
2.  1.28 A
3.  L and C form a lightly damped resonance, Q = 6.0
```

## Summary

- Balance of volt-seconds and of charge.

**Next:** [chapter 15.4](../04-boost-and-buck-boost/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
