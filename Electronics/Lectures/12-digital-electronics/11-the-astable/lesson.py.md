# 12.11 The astable

**Question.** I want a square wave of a chosen frequency, and of a chosen duty cycle, with no input at all. How do the same two thresholds produce it from two resistors and a capacitor?

**You need:** [chapter 12.9](../09-inside-the-555/lesson.m.md), [chapter 12.10](../10-the-monostable/lesson.m.md) and [chapter 12.8](../08-the-clock/lesson.m.md). **You get:** the period and the duty cycle in closed form; why a 555 astable cannot go below 50 % duty; the diode that fixes it; and a simulation that agrees with the formulas.

## The circuit

The capacitor is tied to THRESHOLD and TRIGGER together (the Schmitt trigger of chapter 12.9). Two resistors in series connect it to the supply, and the node between them is the discharge pin.

| Symbol | Meaning | Value |
|---|---|---|
| $R_1,\ R_2$ | the two timing resistors; $R_1$ from the supply to the discharge pin, $R_2$ from there to the capacitor | |
| $C$ | timing capacitor | |
| $t_H,\ t_L$ | time the output is high and low | |
| $T,\ f,\ D$ | period, frequency, duty cycle | |

While the output is high the discharge transistor is off and the capacitor charges through $R_1 + R_2$. When it reaches $\tfrac23 V_{CC}$ the output falls, the transistor conducts and the capacitor discharges through $R_2$ alone. When it reaches $\tfrac13 V_{CC}$ the output rises again. No trigger is needed: the capacitor oscillates between the two thresholds.

```python
from circuits import schematic

schematic([
    'terminal 0,8.5 @left V_{CC}',
    'wire 0,8.5 3,8.5',
    'wire 3,8.5 6,8.5',
    'wire 6,8.5 6,7',
    'resistor 3,8.5 3,5.2 R_1',
    'resistor 3,5.2 3,2.8 R_2',
    'capacitor 3,2.8 3,0.5 C',
    'ground 3,0.5',
    'dot 3,5.2',
    'dot 3,2.8',
    'wire 3,5.2 5,5.2',
    'wire 3,2.8 5,2.8',
    'wire 5,1 7,1',
    'wire 7,1 7,7',
    'wire 7,7 5,7',
    'wire 5,7 5,1',
    'text 6,4 555',
    'wire 6,1 6,0.5',
    'ground 6,0.5',
    'wire 7,4 8.5,4',
    'terminal 8.5,4 @right OUT',
], 'The astable')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Between the two thresholds the capacitor follows an exponential towards a target. Charging, from $\tfrac13 V_{CC}$ towards $V_{CC}$ with time constant $(R_1+R_2)C$, until $\tfrac23 V_{CC}$:

$$t_H = (R_1+R_2)\,C\,\ln\frac{V_{CC} - \tfrac13 V_{CC}}{V_{CC} - \tfrac23 V_{CC}} = \ln 2\,(R_1+R_2)\,C \tag{1}$$

Discharging, from $\tfrac23 V_{CC}$ towards 0 with time constant $R_2 C$, until $\tfrac13 V_{CC}$:

$$t_L = R_2\,C\,\ln\frac{\tfrac23 V_{CC}}{\tfrac13 V_{CC}} = \ln 2\; R_2\,C \tag{2}$$

Both are independent of $V_{CC}$. The period, the frequency and the duty cycle follow:

$$T = \ln 2\,(R_1 + 2R_2)\,C, \qquad f = \frac{1.44}{(R_1+2R_2)\,C}, \qquad D = \frac{t_H}{T} = \frac{R_1+R_2}{R_1+2R_2} \tag{3}$$

Since $R_1 + R_2 > R_2$ the duty cycle is **always above 50 %**, and it approaches 50 % only for $R_1 \ll R_2$.

**With a diode** across $R_2$, pointing from the discharge pin to the capacitor, the charge current bypasses $R_2$ (an ideal diode, with no voltage drop):

$$t_H = \ln 2\; R_1\,C, \qquad t_L = \ln 2\; R_2\,C, \qquad D = \frac{R_1}{R_1+R_2} \tag{4}$$

and $D$ can be anything between 0 and 1.

## Compute

The function advances the capacitor with the exact exponential step, with the time constant and the target given by the state of the latch: charge through $R_1+R_2$ (or $R_1$ with the diode) when the output is high, discharge through $R_2$ when it is low. The step is a fixed fraction of the formula's period, and `meas` reads the frequency and the duty cycle from the rising edges, discarding the first, longer, cycle which starts from an empty capacitor.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vcc = 9

def latch(q, thr, trg, vh, vl):
    if trg < vl:
        return 1
    if thr > vh:
        return 0
    return q

def astable(R1, R2, C, Vcc, diode, ncyc, per):
    T = np.log(2)*((R1 + R2) if diode else (R1 + 2*R2))*C
    N = ncyc*per
    dt = T/per
    t = np.arange(1, N + 1)*dt
    vc, q = np.zeros(N), np.zeros(N)
    v, s = 0.0, 0
    for n in range(N):
        s = latch(s, v, v, 2/3*Vcc, 1/3*Vcc)
        if s == 1:
            tau = R1*C if diode else (R1 + R2)*C
            v = v + (Vcc - v)*(1 - np.exp(-dt/tau))
        else:
            v = v*np.exp(-dt/(R2*C))
        vc[n], q[n] = v, s
    return t, vc, q

def meas(q, dt):
    idx = np.where(np.diff(q) > 0)[0] + 1
    f = 1/((idx[-1] - idx[0])/(len(idx) - 1)*dt)
    d = q[idx[0]:idx[-1]].sum()/(idx[-1] - idx[0])
    return f, d
```

### One oscillator

$R_1 = 1$ kΩ, $R_2 = 10$ kΩ, $C = 10$ µF: (3) gives $f = 6.86$ Hz and a duty cycle of 52.4 %.

```python
R1, R2, C = 1e3, 10e3, 10e-6
per = 400
t, vc, q = astable(R1, R2, C, Vcc, False, 8, per)
dt = t[1] - t[0]
f, d = meas(q, dt)
print(f'f = {f:.3f} Hz (formula {1/(np.log(2)*(R1 + 2*R2)*C):.3f}),  duty = {d:.3f} (formula {(R1 + R2)/(R1 + 2*R2):.3f})')
T = 1/f
m = t <= 4*T
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(t[m], vc[m], color=BLUE, linewidth=2)
plt.plot([0, 4*T], [6, 6], color=GRAY); plt.plot([0, 4*T], [3, 3], color=GRAY)
plt.ylabel('capacitor (V)'); plt.title('The capacitor swings between the two thresholds')
plt.subplot(2, 1, 2); plt.plot(t[m], q[m]*Vcc, color=ORANGE, linewidth=2)
plt.xlabel('time (s)'); plt.ylabel('output (V)')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
f = 6.853 Hz (formula 6.870),  duty = 0.524 (formula 0.524)
```

### Three oscillators

Frequency from (3) for three combinations, from a few hertz to a few hundred hertz.

```python
Rs1, Rs2, Cs = np.array([1e3, 10e3, 4.7e3]), np.array([10e3, 10e3, 47e3]), np.array([10e-6, 1e-6, 0.1e-6])
fm, dm, ff = [], [], []
for j in range(3):
    t, vc, q = astable(Rs1[j], Rs2[j], Cs[j], Vcc, False, 8, per)
    f_, d_ = meas(q, t[1] - t[0])
    fm.append(f_); dm.append(d_)
    ff.append(1/(np.log(2)*(Rs1[j] + 2*Rs2[j])*Cs[j]))
    print(f'{Rs1[j]/1e3:5.1f} k  {Rs2[j]/1e3:5.1f} k  {Cs[j]*1e6:6.2f} uF   f = {fm[j]:9.3f} Hz  (formula {ff[j]:9.3f})')
fm, dm, ff = np.array(fm), np.array(dm), np.array(ff)
```

```text
  1.0 k   10.0 k   10.00 uF   f =     6.853 Hz  (formula     6.870)
 10.0 k   10.0 k    1.00 uF   f =    47.851 Hz  (formula    48.090)
  4.7 k   47.0 k    0.10 uF   f =   145.805 Hz  (formula   146.170)
```

### The duty cycle, with and without the diode

$R_2 = 10$ kΩ and $R_1$ from 1 kΩ to 100 kΩ, the diode being ideal.

```python
ratio = np.array([0.1, 0.5, 1, 2, 5, 10])
R2, C = 10e3, 1e-6
d1, d2 = [], []
for r in ratio:
    R1 = r*R2
    t, vc, q = astable(R1, R2, C, Vcc, False, 8, per); d1.append(meas(q, t[1] - t[0])[1])
    t, vc, q = astable(R1, R2, C, Vcc, True, 8, per); d2.append(meas(q, t[1] - t[0])[1])
d1, d2 = np.array(d1), np.array(d2)
x = np.logspace(-1, 1, 200)
plt.figure()
plt.semilogx(x, (x + 1)/(x + 2)*100, color=BLUE, linewidth=2)
plt.semilogx(x, x/(x + 1)*100, color=ORANGE, linewidth=2)
plt.semilogx(ratio, d1*100, 'o', color=BLUE); plt.semilogx(ratio, d2*100, 'o', color=ORANGE)
plt.xlabel('R_1 / R_2'); plt.ylabel('duty cycle (%)'); plt.title('Without the diode the duty cycle stays above 50 %')
plt.legend(['(3)', '(4), diode', 'simulation', 'simulation'])
plt.show()
```

![Figure 3](lesson.py_images/cell-011-1.png)

## Check

Simulated frequencies agree with (3) within 1.5 %, duty cycles within two points of (3) and (4), and without the diode no duty cycle falls below 50 %.

```python
assert np.max(np.abs(fm/ff - 1)) < 0.015, 'frequency (3)'
assert np.max(np.abs(dm - (Rs1 + Rs2)/(Rs1 + 2*Rs2))) < 0.02, 'duty (3)'
assert np.max(np.abs(d1 - (ratio + 1)/(ratio + 2))) < 0.02, 'duty (3), sweep'
assert np.max(np.abs(d2 - ratio/(ratio + 1))) < 0.02, 'duty (4)'
assert d1.min() > 0.5, 'above 50 percent'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The capacitor charges through $R_1+R_2$ and discharges through $R_2$ between the same two thresholds, so $f = 1.44/((R_1+2R_2)C)$ and $D = (R_1+R_2)/(R_1+2R_2)$, both independent of the supply. The duty cycle cannot be below 50 %; a diode across $R_2$ removes the limit.

## Limits

- Ideal comparators, ideal transistor, ideal diode (no 0.6 V drop, which in reality shifts the duty cycle) and a capacitor without leakage.
- The discharge transistor is assumed to hold the pin at exactly 0 V; the output stage and its load do not enter the timing.
- The numbers are those of the model. A real part adds delay and offsets: chapter 12.12.

## Exercises

1. Choose $R_2$ and $C$ for a clock of 1 kHz with $R_1 = 1$ kΩ and $C = 100$ nF.
2. What duty cycle does that give?
3. With the diode, what $R_1$ and $R_2$ give a 1 kHz square wave at 50 % with $C = 100$ nF?

### Solutions

```python
C1, R1a = 100e-9, 1e3
R2a = (1/(np.log(2)*1000*C1) - R1a)/2
print(f'1.  R2 = {R2a/1e3:.2f} kOhm')
print(f'2.  D = {(R1a + R2a)/(R1a + 2*R2a)*100:.1f} %')
Rb = 1/(np.log(2)*1000*C1)/2
print(f'3.  R1 = R2 = {Rb/1e3:.2f} kOhm')
```

```text
1.  R2 = 6.71 kOhm
2.  D = 53.5 %
3.  R1 = R2 = 7.21 kOhm
```

## Summary

- The astable makes the capacitor oscillate between $\tfrac13$ and $\tfrac23$ of the supply: $T = \ln 2\,(R_1+2R_2)\,C$.
- The duty cycle is $(R_1+R_2)/(R_1+2R_2)$, always above 50 %; a diode across $R_2$ gives $R_1/(R_1+R_2)$.
- Frequency and duty cycle do not depend on the supply.

**Next:** [chapter 12.12](../12-beyond-the-formulas/lesson.m.md).
