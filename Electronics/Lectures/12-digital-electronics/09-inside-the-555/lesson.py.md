# 12.9 Inside the 555

**Question.** A well-known chip makes pulses and clocks from one capacitor and two resistors, with no program. What is inside, and why does it work?

**You need:** [chapter 10.8](../../10-operational-amplifiers/08-comparators-and-the-schmitt-trigger/lesson.m.md), [chapter 12.4](../04-latches-and-flip-flops/lesson.m.md) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md). **You get:** the timer as three resistors, two comparators, a latch and a transistor; its two thresholds; a Schmitt trigger made from it; and the effect of the control pin.

## The circuit

The chip is a block diagram we already know how to build: a voltage divider, two comparators, a latch and a switch.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{CC}$ | supply | 9 V |
| $V_H,\ V_L$ | upper and lower threshold, from the divider | |
| $v_{thr}$ | voltage on the THRESHOLD pin, the input of the upper comparator | |
| $v_{trg}$ | voltage on the TRIGGER pin, the input of the lower comparator | |
| $v_{ctl}$ | voltage forced on the CONTROL pin; with the pin open it is $\tfrac23 V_{CC}$ | |
| $Q$ | the latch, and the output | |

The block diagram is the idealised one of the textbooks. A real part has offsets, delays and input currents, and its datasheet is the authority on them: this lesson does not quote one.

```python
from circuits import schematic

schematic([
    'terminal -1,8 @left V_{CC}',
    'wire -1,8 0,8',
    'resistor 0,8 0,5.5 R',
    'resistor 0,5.5 0,3 R',
    'resistor 0,3 0,0.5 R',
    'ground 0,0.5',
    'wire 0,5.5 1,5.5',
    'wire 1,5.5 1,7',
    'wire 1,7 3.5,7',
    'opamp 5,6.5',
    'terminal 2,6 @left THR',
    'wire 2,6 3.5,6',
    'wire 0,3 1,3',
    'wire 1,3 1,2.5',
    'wire 1,2.5 3.5,2.5',
    'opamp 5,3',
    'terminal 2,3.5 @left TRG',
    'wire 2,3.5 3.5,3.5',
    'wire 6.5,6.5 8.5,6.5',
    'wire 6.5,3 8.5,3',
    'wire 8.5,2.5 10.5,2.5',
    'wire 10.5,2.5 10.5,7',
    'wire 10.5,7 8.5,7',
    'wire 8.5,7 8.5,2.5',
    'text 9.1,6.5 R',
    'text 9.1,3 S',
    'text 9.7,4.75 latch',
    'wire 10.5,4.75 12,4.75',
    'terminal 12,4.75 @right Q',
], 'The 555: divider, two comparators and a latch')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Three equal resistors divide $V_{CC}$ into thirds. The upper comparator compares THRESHOLD with the upper tap, the lower comparator compares TRIGGER with the lower tap:

$$V_H = \tfrac23\,V_{CC}, \qquad V_L = \tfrac13\,V_{CC} \tag{1}$$

The CONTROL pin is the upper tap. Forcing a voltage $v_{ctl}$ on it moves both thresholds, because the divider below it still halves what it is given:

$$V_H = v_{ctl}, \qquad V_L = \tfrac12\,v_{ctl} \tag{2}$$

The two comparators drive the latch:

$$v_{trg} < V_L \;\Rightarrow\; Q = 1 \quad (\text{set}), \qquad v_{thr} > V_H \;\Rightarrow\; Q = 0 \quad (\text{reset}) \tag{3}$$

Between the two thresholds neither comparator speaks, and $Q$ **keeps its value**: memory (chapter 12.4). If both speak at once, the model lets the set win. When $Q = 0$ the transistor at the bottom conducts and discharges whatever capacitor is on its collector; when $Q = 1$ it is off. The next chapters use exactly that.

**A Schmitt trigger.** Tie THRESHOLD and TRIGGER together. The input rising above $V_H$ resets the latch, the input falling below $V_L$ sets it, and between them nothing happens: hysteresis of width $V_H - V_L$ (chapter 10.8) with no external feedback. The output is inverted: high for a low input.

## Compute

The latch as a function of its two inputs and its previous value, with the thresholds as arguments.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
```

```python
Vcc = 9

def latch(q, thr, trg, vh, vl):
    if trg < vl:
        return 1
    if thr > vh:
        return 0
    return q
```

### The two thresholds, measured

Drive the tied inputs with a slow ramp up and back down, for three voltages on the CONTROL pin: the open one ($\tfrac23 V_{CC} = 6$ V), 3 V and 8 V. The input values where the output switches are the thresholds.

```python
vctl = [3, 6, 8]
up = np.linspace(0, Vcc, 1801)
sweep = np.concatenate([up, up[::-1]])
Q, measuredH, measuredL = [], [], []
for v in vctl:
    vh, vl, q = v, v/2, 0
    row = []
    for x in sweep:
        q = latch(q, x, x, vh, vl)
        row.append(q)
    row = np.array(row)
    Q.append(row)
    measuredH.append(sweep[np.where(np.diff(row) < 0)[0][0] + 1])
    measuredL.append(sweep[np.where(np.diff(row) > 0)[0][-1] + 1])
thresholds = np.column_stack([vctl, measuredH, np.array(vctl)/2, measuredL])
print(np.round(thresholds, 4))
plt.figure()
plt.plot(up, Q[1][:1801], color=BLUE, linewidth=2)
plt.plot(up[::-1], Q[1][1801:] - 0.04, color=ORANGE, linewidth=2)
plt.xlabel('input voltage (V)'); plt.ylabel('output Q'); plt.title('The output follows a different path up and down')
plt.legend(['input rising', 'input falling'])
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
[[3.    3.005 1.5   1.495]
 [6.    6.005 3.    2.995]
 [8.    8.005 4.    3.995]]
```

### Against a single threshold

A slow sine of 3.2 V amplitude around 4.5 V with a fast ripple of 0.6 V on top, for two seconds. A plain comparator with its threshold at 4.5 V and the 555 as a Schmitt trigger look at the same signal.

```python
t = np.linspace(0, 2, 8001)
v = 4.5 + 3.2*np.sin(2*np.pi*t) + 0.6*np.sin(2*np.pi*200*t)
single = (v > 4.5).astype(int)
q = 0
trigger = np.zeros(len(t), dtype=int)
for n in range(len(t)):
    q = latch(q, v[n], v[n], 2/3*Vcc, 1/3*Vcc)
    trigger[n] = q
edges = np.array([np.sum(np.abs(np.diff(single))), np.sum(np.abs(np.diff(trigger)))])
print('edges =', edges)
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(t, v, color=GRAY); plt.plot([0, 2], [6, 6], color=ORANGE); plt.plot([0, 2], [3, 3], color=ORANGE); plt.plot([0, 2], [4.5, 4.5], color=BLUE)
plt.ylabel('input (V)'); plt.title('A noisy input and the thresholds')
plt.subplot(2, 1, 2); plt.plot(t, single + 1.2, color=BLUE, linewidth=1); plt.plot(t, trigger, color=ORANGE, linewidth=2)
plt.yticks([0, 1, 1.2, 2.2], ['0', '1', '0', '1']); plt.xlabel('time (s)'); plt.title('Plain comparator (upper) and 555 (lower)')
plt.show()
```

![Figure 3](lesson.py_images/cell-010-1.png)

```text
edges = [97  3]
```

## Check

The measured thresholds are (2) for each control voltage, and the noise that makes the plain comparator chatter leaves the 555 with one edge for each crossing of the whole band.

```python
assert np.max(np.abs(np.array(measuredH) - vctl)) < 0.01, '(2), upper'
assert np.max(np.abs(np.array(measuredL) - np.array(vctl)/2)) < 0.01, '(2), lower'
assert edges[0] > 10, 'the plain comparator chatters'
assert edges[1] == 3, 'one clean edge for each crossing'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The timer is a divider that fixes two thresholds at one third and two thirds of the supply, two comparators that watch them and a latch that remembers which one was crossed last. Everything that follows (a pulse, a clock) is that loop plus a capacitor.

## Limits

- The comparators are **ideal**: no offset, no delay, no input current. Chapter 12.12 gives them some.
- The priority when both comparators speak at once is an assumption of the model. Parts differ; the datasheet decides.
- The RESET pin, which forces the output low whatever the comparators say, is not modelled.
- The supply is constant. The thresholds follow it, as (1) says, and that will be useful.

## Exercises

1. With $V_{CC} = 12$ V and the CONTROL pin open, what are the thresholds?
2. The CONTROL pin is held at 5 V. What are they now, and how wide is the hysteresis?
3. What is the largest peak ripple, on a slow signal, that the 555 as a Schmitt trigger ignores at $V_{CC} = 9$ V?

### Solutions

```python
print(f'1.  {2/3*12:.0f} V and {1/3*12:.0f} V')
print(f'2.  {5:.1f} V and {5/2:.1f} V, hysteresis {5/2:.1f} V')
print(f'3.  half the hysteresis, {(2/3 - 1/3)*Vcc/2:.1f} V')
```

```text
1.  8 V and 4 V
2.  5.0 V and 2.5 V, hysteresis 2.5 V
3.  half the hysteresis, 1.5 V
```

## Summary

- The 555 is a divider (thresholds at $\tfrac13$ and $\tfrac23$ of the supply), two comparators, a latch and a discharge transistor.
- With the two inputs tied it is a Schmitt trigger; the CONTROL pin moves both thresholds together.

**Next:** [chapter 12.10](../10-the-monostable/lesson.m.md).
