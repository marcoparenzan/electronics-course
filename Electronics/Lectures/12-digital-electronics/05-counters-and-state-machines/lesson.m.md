# 12.5 Counters and state machines

**Question.** How does a chip produce an adjustable average voltage with only two output levels?

**You need:** [chapter 12.4](../04-latches-and-flip-flops/lesson.m.md) and [chapter 4.1](../../04-poles-zeros-and-frequency-response/01-complex-frequency-s/lesson.m.md). **You get:** state tables, a counter and a comparator as a PWM generator, its filtered output.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | counter bits | 6 |
| $f_{clk}$ | clock | 1 MHz |
| $V$ | output high level | 3.3 V |
| $R, C$ | output filter | 10 kΩ, 100 nF |

```matlab
schematic({
  'box 1,2 3,2 counter'
  'box 4,2 7,2 x<D'
  'wire 3,2 4,2'
  'terminal 3.5,0.5 @right clock'
  'wire 3.5,0.5 1.5,0.5'
  'wire 1.5,0.5 1.5,1.6'
  'terminal 5.5,4 @above D'
  'wire 5.5,4 5.5,2.4'
  'resistor 7,2 9,2 R'
  'capacitor 9,2 9,0 C'
  'ground 9,0'
  'terminal 10,2 @right v_o'
  'wire 9,2 10,2'
}, 'Digital PWM')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

A **state machine** is a register plus logic: $x_{k+1} = f(x_k, u_k)$, $y_k = g(x_k)$. A counter is the simplest: $x_{k+1} = (x_k + 1) \bmod 2^N$.

Comparing the count with a number $D$ gives a square wave with **duty cycle** $D/2^N$, at frequency $f_{clk}/2^N$. Its average is

$$\bar v = V\frac{D}{2^N} \tag{1}$$

The low-pass filter keeps the average. For $T \ll RC$ the peak-to-peak ripple is

$$\Delta v \approx V\,\delta(1-\delta)\frac{T}{RC}, \qquad \delta = D/2^N \tag{2}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
N = 6;  fclk = 1e6;  V = 3.3;  R = 1e4;  C = 1e-7;
T = 2^N/fclk;  D = 16;  delta = D/2^N
x = 0;  out = zeros(1, 3*2^N);  count = out;
for k = 1:numel(out)
  count(k) = x;  out(k) = x < D;
  x = mod(x + 1, 2^N);
end
figure('Position', [0 0 620 460])
subplot(2,1,1); plot(0:numel(out)-1, count, 'Color', blue); ylabel('count'); title('Counter and comparator')
subplot(2,1,2); plot(0:numel(out)-1, V*out, 'Color', orange, 'LineWidth', 2); ylabel('output (V)'); xlabel('clock cycles')
```

```text
delta = 0.2500
```

![Figure 2](lesson.m_images/cell-006-1.png)

### Through the filter

```matlab
t = circuit_tran({sprintf('V1 i 0 pulse(0,3.3,0,%.9g,%.9g)', delta*T, T), 'R1 i o 10k', 'C1 o 0 100n'}, 0.25e-6, 12e-3);
o = t.v(strcmp('o', t.nodes), :);
figure; plot(1e3*t.t, o, 'Color', blue); hold on; plot([0 12], V*delta*[1 1], '--', 'Color', orange)
xlabel('time (ms)'); ylabel('V'); title('The filter recovers the average')
tail = t.t > 12e-3 - 4*T;
average = mean(o(tail))
ripple = max(o(tail)) - min(o(tail))
predicted = V*delta*(1 - delta)*T/(R*C)
```

```text
average = 0.8258
ripple = 0.0401
predicted = 0.0396
```

![Figure 3](lesson.m_images/cell-008-1.png)

### A three-state machine

```matlab
% traffic light: red 3 ticks, green 3, yellow 1
next = [2 3 1];  len = [3 3 1];
state = 1;  timer = 0;
for k = 1:14
  seq(k) = state;  timer = timer + 1;
  if timer == len(state)
    state = next(state);  timer = 0;
  end
end
seq
```

```text
seq =

 Columns 1 through 13

     1     1     1     2     2     2     3     1     1     1     2     2     2

 Column 14

     3
```

## Check

The average is (1), the ripple (2), and the machine has a period of 7.

```matlab
printf('ripple %.6g predicted %.6g average %.6g\n', ripple, predicted, average)
assert(mean(out) == delta, 'duty')
assert(abs(average/(V*delta) - 1) < 0.01, '(1)')
assert(abs(ripple/predicted - 1) < 0.05, '(2)')
assert(isequal(seq(1:7), seq(8:14)), 'period')
disp('all checks passed')
```

```text
ripple 0.0401488 predicted 0.0396 average 0.825797
all checks passed
```

### Answer

By switching quickly and letting a filter average: the duty cycle sets the voltage, in $2^N$ steps.

## Limits

- **Resolution against frequency**: one more bit halves the PWM frequency for the same clock.
- The filter settles with $RC$: a slow output.

## Exercises

1. PWM frequency with 10 bits and 16 MHz?
2. Voltage step of our 6-bit PWM?
3. Duty cycle of worst ripple?

### Solutions

```matlab
printf('1.  %.1f kHz\n', 16e6/2^10/1e3)
printf('2.  %.1f mV\n', 1e3*V/2^N)
printf('3.  one half\n')
```

```text
1.  15.6 kHz
2.  51.6 mV
3.  one half
```

## Summary

- State, next-state logic, output logic.
- Counter + comparator = PWM.

**Next:** [chapter 12.6](../06-digital-to-analogue/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
