# 10.7 Speed limits

**Question.** An op-amp with 1 MHz of bandwidth distorts a 50 kHz sine of 10 V. Why?

**You need:** [chapter 9.3](../../09-feedback-and-stability/03-feedback-bandwidth-and-distortion/lesson.m.md) and [chapter 10.4](../04-inside-the-op-amp/lesson.m.md). **You get:** gain-bandwidth product against slew rate, small signals against large.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $GBW$ | | 1 MHz |
| $SR$ | slew rate | 0.5 V/µs |
| $G$ | closed-loop gain | 2 |

## Equations

**Small signals**: a first-order system of bandwidth $GBW/G$:

$$\tau\,\dot v_o + v_o = G v_{in}, \qquad \tau = \frac{G}{2\pi\,GBW} \tag{1}$$

**Large signals**: the output cannot move faster than the slew rate,

$$\dot v_o = \mathrm{clip}\!\left(\frac{G v_{in} - v_o}{\tau},\; -SR,\; SR\right) \tag{2}$$

A sine of amplitude $V_p$ has a largest slope $2\pi f V_p$, so it passes undistorted only up to the **full-power bandwidth**

$$f_{FP} = \frac{SR}{2\pi V_p} \tag{3}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
GBW = 1e6;  SR = 0.5e6;  G = 2;  tau = G/(2*pi*GBW);
rhs = @(t, v, u) max(-SR, min(SR, (G*u(t) - v)/tau));
opts = odeset('RelTol', 1e-7, 'MaxStep', 1e-7);
[t1, s] = ode45(@(t, v) rhs(t, v, @(t) 0.05), [0 3e-6], 0, opts);
[t2, l] = ode45(@(t, v) rhs(t, v, @(t) 5), [0 30e-6], 0, opts);
figure('Position', [0 0 620 560])
subplot(2,1,1); plot(1e6*t1, 1e3*s, 'Color', blue, 'LineWidth', 2); ylabel('mV'); title('Small step: exponential. Large step: a ramp')
subplot(2,1,2); plot(1e6*t2, l, 'Color', orange, 'LineWidth', 2); ylabel('V'); xlabel('time (us)')
```

![Figure 1](lesson.m_images/cell-005-1.png)

```matlab
Vp = 10;  fFP = SR/(2*pi*Vp);
printf('full-power bandwidth for 10 V: %.1f kHz;  small-signal bandwidth: %.0f kHz\n', fFP/1e3, GBW/G/1e3)
fr = [5e3 50e3];  figure('Position', [0 0 620 560])
for k = 1:2
  f0 = fr(k);
  [t, v] = ode45(@(t, v) rhs(t, v, @(t) 5*sin(2*pi*f0*t)), [0 4/f0], 0, odeset('RelTol', 1e-7, 'MaxStep', 0.002/f0));
  subplot(2,1,k); plot(1e6*t, v, 'Color', blue, 'LineWidth', 2); hold on
  plot(1e6*t, 10*sin(2*pi*f0*t), ':', 'Color', gray); ylabel(sprintf('%g kHz (V)', f0/1e3))
  amp(k) = (max(v(t > 3/f0)) - min(v(t > 3/f0)))/2;
end
xlabel('time (us)')
amp
```

```text
full-power bandwidth for 10 V: 8.0 kHz;  small-signal bandwidth: 500 kHz
amp =

    9.9995    2.5211
```

![Figure 2](lesson.m_images/cell-006-1.png)

## Check

The small step follows the exponential of (1); the large one the slope $SR$; the 50 kHz output is a triangle of amplitude $SR/4f$.

```matlab
assert(max(abs(s - 0.1*(1 - exp(-t1/tau)))) < 1e-4, '(1)')
k = find(l > 2, 1);  m = find(l > 6, 1);
assert(abs((l(m) - l(k))/(t2(m) - t2(k))/SR - 1) < 0.01, 'slew')
assert(abs(amp(2)/(SR/(4*50e3)) - 1) < 0.03, 'triangle')
assert(amp(1) > 9.9, '5 kHz passes')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Because 50 kHz at 10 V needs 3 V/µs and the amplifier has 0.5: bandwidth is a small-signal figure.

## Limits

- **The clip model is simple**: real slewing may differ for rising and falling edges.
- **Settling time** to 0.01% depends on the whole response.

## Exercises

1. SR needed for 10 V at 20 kHz?
2. Rise time of a small step, 10% to 90%?
3. Below what step height is the response purely exponential?

### Solutions

```matlab
printf('1.  %.2f V/us\n', 2*pi*20e3*10/1e6)
printf('2.  %.2f us\n', 1e6*2.2*tau)
printf('3.  about SR tau = %.2f V at the output\n', SR*tau)
```

```text
1.  1.26 V/us
2.  0.70 us
3.  about SR tau = 0.16 V at the output
```

## Summary

- Small signals: $GBW/G$. Large: $SR/2\pi V_p$.

**Next:** [chapter 10.8](../08-comparators-and-the-schmitt-trigger/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
