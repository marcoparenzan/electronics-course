# 13.6 Tuning a PID

**Question.** How do we find the gains, and what happens when the actuator saturates?

**You need:** [chapter 13.5](../05-the-pid-controller/lesson.m.md). **You get:** Ziegler-Nichols, its limits, windup and anti-windup.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s+1)^3$ |
| $K_u, T_u$ | ultimate gain and period | computed |
| $u_{max}$ | actuator limit | ±1.5 |

```matlab
schematic({
  'terminal 0,2 @left r'
  'box 0,2 2,2 r-y'
  'box 2,2 4,2 PID+sat'
  'box 4,2 6,2 G(s)'
  'wire 6,2 8,2'
  'terminal 8,2 @right y'
  'wire 7,2 7,0.5'
  'wire 7,0.5 1,0.5'
  'wire 1,0.5 1,1.62'
}, 'PID with a limited actuator')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

**Ziegler-Nichols, closed-loop method.** Raise a pure proportional gain until the loop oscillates steadily: that gain is $K_u$, the period $T_u$. Then

$$K_p = 0.6K_u, \quad T_i = T_u/2, \quad T_d = T_u/8, \qquad K_i = K_p/T_i,\ K_d = K_pT_d \tag{1}$$

For $1/(s+1)^3$ the denominator $(s+1)^3 + K$ has roots on the axis when $K_u = 8$, $\omega_u = \sqrt3$.

**Windup.** While $u$ is clipped the integral keeps growing and must later be paid back with a large overshoot. **Clamping**: stop integrating when the output is saturated and the error would push further.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Ku = 8;  Tu = 2*pi/sqrt(3)
poles_at_Ku = roots([1 3 3 1+Ku]).'
Kp = 0.6*Ku;  Ki = Kp/(Tu/2);  Kd = Kp*Tu/8;
printf('Kp = %.2f  Ki = %.2f  Kd = %.2f\n', Kp, Ki, Kd)
```

```text
Tu = 3.6276
poles_at_Ku =

   -3.0000 + 0.0000i    0.0000 + 1.7321i    0.0000 - 1.7321i

Kp = 4.80  Ki = 2.65  Kd = 2.18
```

```matlab
% three lags in series; derivative on the measurement
function [t, y, u] = simulate(Kp, Ki, Kd, umax, clamp, r)
  dt = 0.002;  t = 0:dt:30;  x = [0 0 0];  I = 0;  N = 20;  f = 0;
  for k = 1:numel(t)
    y(k) = x(3);
    D = N*(Kd*x(3) - f);  f = f + dt*D;
    e = r - x(3);
    v = Kp*e + I - D;
    u(k) = max(-umax, min(umax, v));
    if ~(clamp && u(k) ~= v && e*v > 0)
      I = I + Ki*e*dt;
    end
    x = x + dt*[u(k) - x(1), x(1) - x(2), x(2) - x(3)];
  end
end
[t, y1] = simulate(Kp, Ki, Kd, 1e9, false, 1);
[t, y2, u2] = simulate(Kp, Ki, Kd, 1.5, false, 1);
[t, y3, u3] = simulate(Kp, Ki, Kd, 1.5, true, 1);
```

```matlab
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(t, y1, 'Color', gray); hold on; plot(t, y2, 'Color', orange, 'LineWidth', 2); plot(t, y3, 'Color', blue, 'LineWidth', 2)
ylabel('output'); title('Windup and anti-windup'); legend('no limit', 'windup', 'clamping')
subplot(2,1,2); plot(t, u2, 'Color', orange, 'LineWidth', 2); hold on; plot(t, u3, 'Color', blue, 'LineWidth', 2); ylabel('actuator'); xlabel('time (s)')
overshoot = 100*([max(y1) max(y2) max(y3)] - 1)
```

```text
overshoot =

   52.4351   43.7519    1.6567
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

At $K_u$ two poles are at $\pm j\sqrt3$; Ziegler-Nichols gives a large overshoot; clamping reduces the one caused by saturation.

```matlab
assert(min(abs(poles_at_Ku - 1j*sqrt(3))) < 1e-9, 'Ku')
assert(overshoot(1) > 25, 'ZN is aggressive')
assert(overshoot(3) < overshoot(2) - 5, 'anti-windup')
assert(abs(y3(end) - 1) < 0.01, 'no error')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Ziegler-Nichols gives a starting point, not a final tuning: expect a large overshoot and reduce. With a limited actuator add anti-windup, always.

## Limits

- **Making a real plant oscillate** may be unacceptable; relay methods or a model are alternatives.
- The simulation uses Euler steps small compared with the plant.

## Exercises

1. ZN proportional-only gain?
2. Integral time here?
3. Why derivative on the measurement?

### Solutions

```matlab
printf('1.  %.1f\n', 0.5*Ku)
printf('2.  %.2f s\n', Tu/2)
printf('3.  a step of the reference would otherwise give an impulse at the actuator\n')
```

```text
1.  4.0
2.  1.81 s
3.  a step of the reference would otherwise give an impulse at the actuator
```

## Summary

- $K_u$, $T_u$, table (1), then refine.
- Saturation and integrators do not mix without care.

**Next:** [chapter 13.7](../07-lead-and-lag-design/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
