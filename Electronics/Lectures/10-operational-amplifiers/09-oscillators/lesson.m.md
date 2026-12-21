# 10.9 Oscillators

**Question.** An amplifier with no input delivers a sine, or a square wave. How is the frequency set?

**You need:** [chapter 9.4](../../09-feedback-and-stability/04-loop-gain-when-feedback-oscillates/lesson.m.md) and [chapter 10.8](../08-comparators-and-the-schmitt-trigger/lesson.m.md). **You get:** the Wien bridge oscillator and the relaxation oscillator.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R, C$ | Wien network | 10 kΩ, 16 nF |
| $K$ | amplifier gain | about 3 |
| $\beta$ | relaxation: hysteresis fraction | 0.5 |

```matlab
schematic({
  'capacitor 0,3 2,3 C'
  'resistor 2,3 4,3 R'
  'resistor 4,3 4,0 @left R'
  'capacitor 5.5,3 5.5,0 C'
  'wire 4,3 5.5,3'
  'wire 4,0 5.5,0'
}, 'The Wien network, between the output (left) and the plus input (right)')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

**Wien bridge.** The network passes to the input a fraction $H(s) = \dfrac{sRC}{(sRC)^2 + 3sRC + 1}$ of the output. Closing the loop with gain $K$:

$$(sRC)^2 + (3 - K)\,sRC + 1 = 0 \tag{1}$$

At $K = 3$ the poles are exactly on the axis: a sine at $f_0 = 1/2\pi RC$. Below 3 it dies, above 3 it grows. So the gain is made to **fall with amplitude**: it starts above 3 and settles where it is 3 on average. With $K(v) = 3.2 - 0.2v^2$ and $v = a\sin\omega t$, the gain of the fundamental is $3.2 - 0.15a^2$, so the amplitude is $a = 2/\sqrt3$.

**Relaxation oscillator.** A Schmitt trigger whose input is its own output through an $RC$. The capacitor travels between $\pm\beta V_{sat}$:

$$T = 2RC\,\ln\frac{1+\beta}{1-\beta} \tag{2}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
R = 1e4;  C = 16e-9;  tau = R*C;  f0 = 1/(2*pi*tau);
printf('f0 = %.1f Hz\n', f0)
% states: v1 = voltage on the series capacitor, v2 = on the parallel one (the plus input)
K = @(v) 3.2 - 0.2*v.^2;                       % gain falls with amplitude
function d = wien(t, x, tau, K)
  v1 = x(1);  v2 = x(2);
  vo = K(v2)*v2;
  i = (vo - v1 - v2)/1e4;                       % through the series branch
  d = [i/16e-9; (i - v2/1e4)/16e-9];
end
[t, x] = ode45(@(t, x) wien(t, x, tau, K), [0 25e-3], [0; 1e-3], odeset('RelTol', 1e-8, 'MaxStep', 1e-5));
vo = K(x(:,2)).*x(:,2);
figure; plot(1e3*t, vo, 'Color', blue); xlabel('time (ms)'); ylabel('output (V)'); title('The oscillation builds up and settles')
```

```text
f0 = 994.7 Hz
```

![Figure 2](lesson.m_images/cell-006-1.png)

```matlab
late = find(t > 20e-3);
up = late(vo(late(1:end-1)) < 0 & vo(late(2:end)) >= 0);
measured = 1/mean(diff(t(up)))
X = vo(late);  peak = max(X)
```

```text
measured = 992.5558
peak = 3.3877
```

### The relaxation oscillator

```matlab
beta = 0.5;  Vs = 12;  dt = tau/2000;  N = 30000;
v = zeros(1,N);  y = zeros(1,N);  state = Vs;  vc = 0;
for k = 1:N
  vc = vc + (state - vc)*(1 - exp(-dt/tau));
  if state > 0 && vc > beta*state, state = -Vs; elseif state < 0 && vc < beta*state, state = Vs; end
  v(k) = vc;  y(k) = state;
end
tt = (1:N)*dt;
figure; plot(1e3*tt, y, 'Color', orange, 'LineWidth', 1.5); hold on; plot(1e3*tt, v, 'Color', blue, 'LineWidth', 2)
xlabel('time (ms)'); ylabel('V'); legend('output', 'capacitor'); title('Square wave and exponential ramps')
flips = find(diff(y) > 0);
T = mean(diff(tt(flips)))
```

```text
T = 3.5168e-04
```

![Figure 3](lesson.m_images/cell-009-1.png)

## Check

Frequency of the Wien oscillator against $f_0$; period of the relaxation oscillator against (2); amplitude where the average gain is 3.

```matlab
assert(abs(measured/f0 - 1) < 0.01, 'Wien frequency')
assert(abs(max(x(late,2))/(2/sqrt(3)) - 1) < 0.05, 'amplitude')
assert(abs(T/(2*tau*log((1+beta)/(1-beta))) - 1) < 0.01, '(2)')
assert(max(abs(roots([tau^2 0 1]).*tau) - 1) < 1e-9, '(1)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

By the network: $1/2\pi RC$ for the sine, $RC$ and the thresholds for the square wave.

## Limits

- **Amplitude control** distorts a little: a slow control (lamp, FET) is cleaner.
- **RC oscillators drift**; crystals are used for accuracy.

## Exercises

1. $RC$ product for 1 kHz?
2. What happens with $K = 2.9$?
3. Relaxation period with $\beta = 0.5$ in units of $RC$?

### Solutions

```matlab
printf('1.  %.0f us\n', 1e6/(2*pi*1e3))
printf('2.  the poles move left: the oscillation dies\n')
printf('3.  %.3f RC\n', 2*log(3))
```

```text
1.  159 us
2.  the poles move left: the oscillation dies
3.  2.197 RC
```

## Summary

- Sine: poles on the axis, gain controlled.
- Square: a capacitor between two thresholds.

**End of part 10.** Part 11 is active filters.

**Next:** part 11, active filters.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
