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

```python
from circuits import schematic

schematic([
    'box 1,2 3,2 counter',
    'box 4,2 7,2 x<D',
    'wire 3,2 4,2',
    'terminal 3.5,0.5 @right clock',
    'wire 3.5,0.5 1.5,0.5',
    'wire 1.5,0.5 1.5,1.6',
    'terminal 5.5,4 @above D',
    'wire 5.5,4 5.5,2.4',
    'resistor 7,2 9,2 R',
    'capacitor 9,2 9,0 C',
    'ground 9,0',
    'terminal 10,2 @right v_o',
    'wire 9,2 10,2',
], 'Digital PWM')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

A **state machine** is a register plus logic: $x_{k+1} = f(x_k, u_k)$, $y_k = g(x_k)$. A counter is the simplest: $x_{k+1} = (x_k + 1) \bmod 2^N$.

Comparing the count with a number $D$ gives a square wave with **duty cycle** $D/2^N$, at frequency $f_{clk}/2^N$. Its average is

$$\bar v = V\frac{D}{2^N} \tag{1}$$

The low-pass filter keeps the average. For $T \ll RC$ the peak-to-peak ripple is

$$\Delta v \approx V\,\delta(1-\delta)\frac{T}{RC}, \qquad \delta = D/2^N \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_tran

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
N, fclk, V, R, C = 6, 1e6, 3.3, 1e4, 1e-7
T = 2**N/fclk
D = 16
delta = D/2**N
print(f'delta = {delta:.4f}')
x = 0
count = np.zeros(3*2**N)
out = np.zeros(3*2**N)
for k in range(len(out)):
    count[k] = x
    out[k] = x < D
    x = (x + 1) % 2**N
plt.figure(figsize=(6.2, 4.6))
plt.subplot(2, 1, 1); plt.plot(np.arange(len(out)), count, color=BLUE); plt.ylabel('count'); plt.title('Counter and comparator')
plt.subplot(2, 1, 2); plt.plot(np.arange(len(out)), V*out, color=ORANGE, linewidth=2); plt.ylabel('output (V)'); plt.xlabel('clock cycles')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

```text
delta = 0.2500
```

### Through the filter

```python
t = circuit_tran([f'V1 i 0 pulse(0,3.3,0,{delta*T:.9g},{T:.9g})', 'R1 i o 10k', 'C1 o 0 100n'], 0.25e-6, 12e-3)
o = t.v['o']
plt.figure()
plt.plot(1e3*t.t, o, color=BLUE)
plt.plot([0, 12], [V*delta, V*delta], '--', color=ORANGE)
plt.xlabel('time (ms)'); plt.ylabel('V'); plt.title('The filter recovers the average')
plt.show()
tail = t.t > 12e-3 - 4*T
average = np.mean(o[tail])
print(f'average = {average:.4f}')
ripple = np.max(o[tail]) - np.min(o[tail])
print(f'ripple = {ripple:.4f}')
predicted = V*delta*(1 - delta)*T/(R*C)
print(f'predicted = {predicted:.4f}')
```

![Figure 3](lesson.py_images/cell-008-1.png)

```text
average = 0.8258
ripple = 0.0401
predicted = 0.0396
```

### A three-state machine

```python
# traffic light: red 3 ticks, green 3, yellow 1
following = [2, 3, 1]
length = [3, 3, 1]
state, timer = 1, 0
seq = []
for k in range(14):
    seq.append(state)
    timer += 1
    if timer == length[state - 1]:
        state, timer = following[state - 1], 0
print(f'seq = {seq}')
```

```text
seq = [1, 1, 1, 2, 2, 2, 3, 1, 1, 1, 2, 2, 2, 3]
```

## Check

The average is (1), the ripple (2), and the machine has a period of 7.

```python
print(f'ripple {ripple:.6g} predicted {predicted:.6g} average {average:.6g}')
assert np.mean(out) == delta, 'duty'
assert abs(average/(V*delta) - 1) < 0.01, '(1)'
assert abs(ripple/predicted - 1) < 0.05, '(2)'
assert seq[:7] == seq[7:14], 'period'
print('all checks passed')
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

```python
print(f'1.  {16e6/2**10/1e3:.1f} kHz')
print(f'2.  {1e3*V/2**N:.1f} mV')
print('3.  one half')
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
