# 15.11 Half bridge and H bridge

**Question.** How do four switches drive a motor forwards and backwards, and what is dead time for?

**You need:** [chapter 13.2](../../13-automatic-control/02-modelling-a-dc-motor/lesson.m.md) and [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** bipolar PWM on a DC motor, and the voltage error caused by dead time.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply | 24 V |
| motor | $R, L, K, J, b$ | 1 Ω, 2 mH, 0.05, 2·10⁻⁴, 10⁻⁴ |
| $f$ | PWM frequency | 20 kHz |
| $t_d$ | dead time | 1 µs |

```matlab
schematic({
  'wire 1,6 7,6'
  'text 0.5,6 +V'
  'nmos 2,4.5'
  'nmos 6,4.5 @mirror'
  'nmos 2,1.5'
  'nmos 6,1.5 @mirror'
  'wire 2,5.5 2,6'
  'wire 6,5.5 6,6'
  'wire 2,3.5 2,2.5'
  'wire 6,3.5 6,2.5'
  'box 2,3 6,3 motor'
  'wire 2,0.5 2,0'
  'wire 6,0.5 6,0'
  'wire 2,0 6,0'
  'ground 4,0'
}, 'H bridge')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Each leg is a **half bridge**: its output is $+V$ or 0, never floating on purpose. With diagonal pairs driven alternately (**bipolar PWM**) the motor sees $\pm V$, with average

$$\bar v = (2D - 1)V \tag{1}$$

Both switches of a leg closed would short the supply, so there is a **dead time** $t_d$ with both off. The current then flows in the diodes, which fixes the voltage according to its sign. The average error is

$$\Delta v = -\,\frac{2t_d}{T}\,V\,\mathrm{sign}(i) \tag{2}$$

A distortion that matters near the zero crossings of a sinusoidal current.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
V = 24;  R = 1;  L = 2e-3;  K = 0.05;  J = 2e-4;  b = 1e-4;  T = 50e-6;  td = 1e-6;
% averaged over the PWM period, with and without dead time
run = @(Dfun, dead) ode45(@(t, x) [((2*Dfun(t)-1)*V - dead*2*td/T*V*tanh(x(1)/0.05) - R*x(1) - K*x(2))/L; (K*x(1) - b*x(2))/J], [0 1.2], [0; 0], odeset('RelTol', 1e-6, 'MaxStep', 2e-3));
D = @(t) 0.75 - 0.5*(t > 0.6);
[t, x] = run(D, 0);
[t2, x2] = run(D, 1);
```

```matlab
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(t, x(:,2), 'Color', blue, 'LineWidth', 2); hold on; plot(t2, x2(:,2), 'Color', orange, 'LineWidth', 2); ylabel('speed (rad/s)'); title('Forward, then reverse at 0.6 s'); legend('no dead time', 'with dead time')
subplot(2,1,2); plot(t, x(:,1), 'Color', gray, 'LineWidth', 2); ylabel('current (A)'); xlabel('time (s)')
speeds = [x(find(t > 0.55, 1), 2), x(end, 2)]
predicted = 0.5*V*K/(R*b + K^2)
errorVolts = 2*td/T*V
```

```text
speeds =

   230.6159  -230.6110

predicted = 230.7692
errorVolts = 0.9600
```

![Figure 2](lesson.m_images/cell-007-1.png)

### Current ripple at 20 kHz

```matlab
ripple = @(d) 2*V*d.*(1 - d)*T/L;
d = linspace(0, 1, 101);
figure; plot(d, ripple(d), 'Color', blue, 'LineWidth', 2); xlabel('duty cycle'); ylabel('peak-to-peak current (A)'); title('Ripple is largest at zero average voltage')
worst = max(ripple(d))
```

```text
worst = 0.3000
```

![Figure 3](lesson.m_images/cell-009-1.png)

## Check

The speeds are those of (1), symmetric in the two directions, and dead time reduces them.

```matlab
assert(abs(speeds(1)/predicted - 1) < 0.01 && abs(speeds(2)/(-predicted) - 1) < 0.01, '(1)')
assert(abs(x2(end,2)) < abs(x(end,2)), '(2)')
assert(min(x(:,1)) < -5, 'braking current')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The duty cycle chooses the average voltage, positive or negative; dead time prevents a short circuit at the price of a small voltage error.

## Limits

- **Reversing at full speed** drives a large current and returns energy to the supply, which must be able to take it.
- Unipolar PWM halves the ripple at the same switching frequency.

## Exercises

1. $D$ for zero average voltage?
2. Stall current at $D = 0.75$?
3. Dead-time error at 100 kHz?

### Solutions

```matlab
printf('1.  0.5\n')
printf('2.  %d A\n', 0.5*V/R)
printf('3.  %.1f V\n', 2*td*100e3*V)
```

```text
1.  0.5
2.  12 A
3.  4.8 V
```

## Summary

- H bridge: $(2D-1)V$; dead time costs $2t_dV/T$.

**Next:** [chapter 15.12](../12-pulse-width-modulation/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
