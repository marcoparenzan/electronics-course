# 12.10 The monostable

**Question.** I press a button once and want one clean pulse of a chosen length, whatever the button does afterwards. How do I get it from a 555, a resistor and a capacitor?

**You need:** [chapter 12.9](../09-inside-the-555/lesson.m.md) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md). **You get:** the pulse width $t = RC\ln 3$, derived and then checked on a simulation of the whole loop; what the trigger can and cannot do while the pulse runs; and the effect of the CONTROL pin.

## The circuit

One resistor $R$ from the supply to the capacitor node, the capacitor $C$ to ground, and that node tied to THRESHOLD and to the discharge pin. The trigger input is a separate pin, idle high.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{CC}$ | supply | 9 V |
| $R,\ C$ | timing resistor and capacitor | 10 kΩ, 10 µF |
| $v_C$ | capacitor voltage | |
| $t_p$ | pulse width | |

At rest the latch is reset, the discharge transistor conducts and holds $v_C$ at 0. A falling trigger below $\tfrac13 V_{CC}$ sets the latch: the output goes high, the transistor lets go, and $v_C$ rises through $R$ until it reaches $\tfrac23 V_{CC}$, where the latch is reset again.

```python
from circuits import schematic

schematic([
    'terminal 0,7 @left V_{CC}',
    'wire 0,7 3,7',
    'wire 3,7 6,7',
    'wire 6,7 6,6',
    'resistor 3,7 3,4.6 R',
    'capacitor 3,4.6 3,2 C',
    'ground 3,2',
    'dot 3,4.6',
    'wire 3,4.6 5,4.6',
    'terminal 1.5,3.3 @left TRG',
    'wire 1.5,3.3 5,3.3',
    'wire 5,2 7,2',
    'wire 7,2 7,6',
    'wire 7,6 5,6',
    'wire 5,6 5,2',
    'text 6,4 555',
    'wire 6,2 6,1.5',
    'ground 6,1.5',
    'wire 7,4 8.5,4',
    'terminal 8.5,4 @right OUT',
], 'The monostable')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

While the output is high the capacitor charges from 0 towards $V_{CC}$:

$$v_C(t) = V_{CC}\left(1 - e^{-t/RC}\right) \tag{1}$$

The pulse ends when $v_C$ reaches the upper threshold $\tfrac23 V_{CC}$:

$$1 - e^{-t_p/RC} = \tfrac23 \;\Rightarrow\; t_p = RC\ln 3 \approx 1.0986\,RC \tag{2}$$

$V_{CC}$ has disappeared: the capacitor charges towards the supply and the threshold is a fraction of the supply, so the **width does not depend on the supply**. With a voltage $v_{ctl}$ on the CONTROL pin the threshold is $v_{ctl}$, and

$$t_p = RC\ln\frac{V_{CC}}{V_{CC} - v_{ctl}} \tag{3}$$

which does depend on it. The latch is *set-dominant* in the model: while the trigger is held low the output stays high, so the width is the longer of (2) and the time the trigger stays low.

## Compute

One function simulates the whole loop of chapter 12.9 with a capacitor on the discharge pin. The trigger is described by the intervals during which it is held low. The capacitor update is the exact exponential step, so the step $\Delta t$ only limits the resolution of the edges.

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

def mono(R, C, tend, N, pulses, Vcc):
    dt = tend/N
    t = np.arange(1, N + 1)*dt
    vc, q, trg = np.zeros(N), np.zeros(N), np.zeros(N)
    v, s = 0.0, 0
    for n in range(N):
        x = Vcc
        for a, b in pulses:
            if a <= t[n] < b:
                x = 0
        s = latch(s, v, x, 2/3*Vcc, 1/3*Vcc)
        v = v + (Vcc - v)*(1 - np.exp(-dt/(R*C))) if s == 1 else 0.0
        vc[n], q[n], trg[n] = v, s, x
    return t, vc, q, trg
```

### One pulse

$R = 10$ kΩ and $C = 10$ µF give $RC = 0.1$ s and, by (2), $t_p = 0.1099$ s. A trigger pulse of 10 ms starts it.

```python
R, C = 10e3, 10e-6
RC = R*C
t, vc, q, trg = mono(R, C, 5*RC, 2500, [(0.3*RC, 0.4*RC)], Vcc)
dt = t[1] - t[0]
tp = q.sum()*dt
print(f'measured {tp:.4f} s, formula {RC*np.log(3):.4f} s')
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(t, vc, color=BLUE, linewidth=2)
plt.plot([0, 5*RC], [6, 6], color=GRAY); plt.plot([0, 5*RC], [3, 3], color=GRAY)
plt.ylabel('capacitor (V)'); plt.title('The capacitor charges until it meets the upper threshold')
plt.subplot(2, 1, 2); plt.plot(t, trg, color=GRAY); plt.plot(t, q*Vcc, color=ORANGE, linewidth=2)
plt.xlabel('time (s)'); plt.ylabel('V'); plt.legend(['trigger', 'output'])
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
measured 0.1100 s, formula 0.1099 s
```

### Width against $R$

The same experiment for five resistors, $C$ unchanged: the width is proportional to $R$, with the slope $C\ln 3$.

```python
Rs = np.array([4.7, 10, 22, 47, 100])*1e3
widths = []
for Rj in Rs:
    RCj = Rj*C
    t, vc, q, trg = mono(Rj, C, 4*RCj, 2000, [(0.3*RCj, 0.4*RCj)], Vcc)
    widths.append(q.sum()*(t[1] - t[0]))
widths = np.array(widths)
print(np.round(np.column_stack([Rs/1e3, widths*1000, Rs*C*np.log(3)*1000]), 3))
plt.figure()
plt.plot(Rs/1e3, Rs*C*np.log(3)*1000, color=GRAY, linewidth=2)
plt.plot(Rs/1e3, widths*1000, 'o', color=BLUE)
plt.xlabel('R (kOhm)'); plt.ylabel('pulse width (ms)'); plt.title('Width is proportional to R'); plt.legend(['formula (2)', 'simulation'])
plt.show()
```

![Figure 3](lesson.py_images/cell-009-1.png)

```text
[[   4.7     51.7     51.635]
 [  10.     110.     109.861]
 [  22.     242.     241.695]
 [  47.     517.     516.348]
 [ 100.    1100.    1098.612]]
```

### What the trigger can and cannot do

Three triggers on the same circuit: one short pulse; two short pulses, the second **during** the output; and a trigger held low for $2RC$, much longer than $t_p$.

```python
t, vc, q1, trg = mono(R, C, 4*RC, 4000, [(0.3*RC, 0.4*RC)], Vcc)
t, vc, q2, trg = mono(R, C, 4*RC, 4000, [(0.3*RC, 0.4*RC), (0.7*RC, 0.8*RC)], Vcc)
t, vc, q3, trg = mono(R, C, 4*RC, 4000, [(0.3*RC, 2.0*RC)], Vcc)
dt = t[1] - t[0]
wide = np.array([q1.sum(), q2.sum(), q3.sum()])*dt/RC
print('widths in units of RC:', np.round(wide, 4))
```

```text
widths in units of RC: [1.099 1.099 1.7  ]
```

## Check

The measured widths agree with (2) within 1 %; a second trigger during the pulse changes nothing (the circuit is *not retriggerable*); and a trigger held low longer than the pulse sets the width: $2RC - 0.3RC$.

```python
assert np.max(np.abs(widths/(Rs*C*np.log(3)) - 1)) < 0.01, '(2)'
assert abs(wide[0] - np.log(3)) < 0.01, 'one pulse'
assert abs(wide[1] - wide[0]) < 0.005, 'a second trigger changes nothing'
assert abs(wide[2] - 1.7) < 0.01, 'a long trigger sets the width'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A falling trigger sets the latch; the capacitor then charges through $R$ and, when it reaches two thirds of the supply, resets it: one pulse of $t_p = RC\ln 3$, independent of the supply, and insensitive to further triggers while it runs.

## Limits

- The trigger must return high **before** the pulse ends, or the output stays high with it (the set-dominant latch of the model). Real parts differ; a differentiating network on the trigger is the usual cure.
- The capacitor is ideal: no leakage. An electrolytic capacitor has a large tolerance and leakage, so long widths are only as good as the capacitor.
- The discharge transistor is assumed to hold $v_C$ at exactly 0 V and to act instantly.
- Resistor and capacitor tolerances are not applied here; chapter 12.12 does it.

## Exercises

1. Choose $R$ for a pulse of 2 s with $C = 100$ µF.
2. What does (3) give for $v_{ctl} = 4$ V with $R = 10$ kΩ, $C = 10$ µF at $V_{CC} = 9$ V?
3. The supply drops from 9 V to 5 V. By how much does the width change with the CONTROL pin open, and with the CONTROL pin fixed at 4 V?

### Solutions

```python
print(f'1.  R = {2/(100e-6*np.log(3))/1e3:.2f} kOhm')
print(f'2.  {RC*np.log(9/(9 - 4)):.4f} s')
print(f'3.  open: 0 %;  fixed at 4 V: {(np.log(5/(5 - 4))/np.log(9/(9 - 4)) - 1)*100:.1f} %')
```

```text
1.  R = 18.20 kOhm
2.  0.0588 s
3.  open: 0 %;  fixed at 4 V: 173.8 %
```

## Summary

- The monostable gives one pulse of $t_p = RC\ln 3 \approx 1.1\,RC$ after a falling trigger.
- The width does not depend on the supply when the CONTROL pin is open, because the threshold follows it.
- It ignores triggers while it runs; a trigger held low makes the pulse as long as the trigger.

**Next:** [chapter 12.11](../11-the-astable/lesson.m.md).
