# 28.14 Debouncing a button: counter and RC

**Question.** A button that bounces for 6 ms gives a microcontroller a dozen edges. How many samples in a row must agree before the firmware accepts a change, what delay does that cost, and when is an RC and a Schmitt trigger on the pin the cheaper answer?

**You need:** [chapter 22.5](../../22-components-and-wiring/05-switches-and-contact-bounce/lesson.m.md) (contact bounce and the RC) and [chapter 28.7](../07-inside-a-microcontroller-cycles-memory-and-peripherals/lesson.m.md) (cycles and interrupts). **You get:** the raw samples of a bouncing press and release, the output of a counter filter for each depth $N$ with its delay, the time constants of the hardware RC, and the cost of taking an interrupt on every edge.

## The circuit

A button to ground with a pull-up (internal, 45 kΩ) on a pin; the firmware samples the pin every millisecond. A press bounces five times, a release four times, with the instants below (in ms, measured by an oscilloscope of the model).

| Symbol | Meaning | Value |
|---|---|---|
| press edges | toggle instants | 10, 10.4, 11.1, 11.5, 13.0, 13.6, 16.2 ms |
| release edges | toggle instants | 100, 100.7, 101.5, 103.2, 106 ms |
| $T_s$ | sampling period | 1 ms |
| $N$ | depth of the counter | 1 … 12 |
| $R, C$ | the hardware filter | 10 kΩ, 100 nF |
| Schmitt | thresholds | 0.3 and 0.7 of the supply |
| ISR | cycles to enter and leave | 60 cycles at 160 MHz |

The instants are **chosen for the lesson**; they are made to look like a real contact (a few bounces in the first 6 ms) but a real button has other values.

## Equations

**Counter filter.** At each sample the counter moves by one toward the raw level, between 0 and $N$; the output goes high when $c = N$ and low when $c = 0$, and otherwise holds:

$$c_k = \mathrm{clamp}\big(c_{k-1} + (2x_k - 1),\ 0,\ N\big) \tag{1}$$

The delay is at least $N\,T_s$ (the time to count up from 0 for a clean input), and the filter rejects any bounce in which the contact stays closed for fewer than about $N\,T_s/2$ in a row.

**RC with a Schmitt trigger.** The capacitor charges from 0 and crosses 0.7 of the supply after

$$t_{0.7} = \tau\ln\frac{1}{1 - 0.7} = 1.204\,\tau \tag{2}$$

and is discharged to 0.3 in the same time; the hysteresis stops the output from chattering as the voltage crosses slowly the threshold.

**Interrupt cost.** Every edge costs $n_{cyc}/f_{clk}$ of the processor time.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

tp = np.array([10, 10.4, 11.1, 11.5, 13.0, 13.6, 16.2])
tr = np.array([100, 100.7, 101.5, 103.2, 106])
tg = np.concatenate([tp, tr])
k = np.arange(150)
raw = np.array([np.sum(tg <= t) % 2 for t in k])
print(f'toggles of the contact: {len(tg)}; edges seen by an ISR: {len(tg)}; raw samples that change: {np.sum(np.abs(np.diff(raw)))}')
print()
print('N   output edges   press delay (ms)   release delay (ms)')
for N in (1, 2, 3, 5, 8, 12):
    c = 0; o = 0; out = np.zeros(len(k))
    for i in range(len(k)):
        c = min(max(c + 2*raw[i] - 1, 0), N)
        if c == N: o = 1
        if c == 0: o = 0
        out[i] = o
    ed = np.nonzero(np.diff(out) != 0)[0] + 1
    if len(ed) == 2:
        print(f'{N:<2d}  {len(ed):<12d}   {ed[0] - 10:<16d}   {ed[1] - 100}')
    else:
        print(f'{N:<2d}  {len(ed):<12d}   {"-":<16s}   -')
    if N == 8: out8 = out.copy()
print()
tau = 10e3*100e-9
print(f'RC: tau = {tau*1e3:.1f} ms, t(0.7) = t(0.3) = {tau*np.log(1/0.3)*1e3:.2f} ms')
print('R (kohm)   C (nF)   tau (ms)   delay (ms)')
for r, c_ in ((1, 100), (10, 100), (10, 470), (47, 100)):
    tt = r*1e3*c_*1e-9
    print(f'{r:<9g}   {c_:<6g}   {tt*1e3:<8.2f}   {tt*np.log(1/0.3)*1e3:.2f}')
tisr = 60/160e6
print(f'ISR on each of the {len(tg)} edges: {len(tg)*tisr*1e6:.2f} us, {100*len(tg)*tisr/20e-3:.4f} % of a 20 ms window')
plt.figure()
plt.plot(k, raw, color=(0.55, 0.55, 0.55))
plt.plot(k, out8*0.9, color=(0.165, 0.471, 0.839), lw=2)
plt.xlim(0, 20)
plt.xlabel('time (ms)'); plt.ylabel('level')
plt.title('Raw samples (gray) and the filtered output (blue), N = 8')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
toggles of the contact: 12; edges seen by an ISR: 12; raw samples that change: 10

N   output edges   press delay (ms)   release delay (ms)
1   10             -                  -
2   4              -                  -
3   2              9                  8
5   2              11                 10
8   2              14                 13
12  2              18                 17

RC: tau = 1.0 ms, t(0.7) = t(0.3) = 1.20 ms
R (kohm)   C (nF)   tau (ms)   delay (ms)
1           100      0.10       0.12
10          100      1.00       1.20
10          470      4.70       5.66
47          100      4.70       5.66
ISR on each of the 12 edges: 4.50 us, 0.0225 % of a 20 ms window
```

The contact toggles 12 times (7 on the press, 5 on the release) and the sampled pin changes **10** times; an interrupt on every edge would be called 12 times (4.5 µs, a negligible 0.02 % of 20 ms, but 12 *events* for the program, which must not count them as 12 presses). The counter filter with $N=1$ is no filter (10 output edges); with $N=2$ it still lets 4 edges through; from $N=3$ it gives **exactly 2 edges**, one for the press and one for the release, with a delay of 9 ms and 8 ms; with $N=5$ the delay is 11 ms, with $N=8$ 14 ms and with $N=12$ 18 ms. The RC of 10 kΩ and 100 nF (τ = 1.0 ms) gives only 1.2 ms of delay and does not hide a bounce of 6 ms; 10 kΩ with 470 nF (τ = 4.7 ms) delays the edge by 5.7 ms.

## Check

```python
assert len(tg) == 12 and np.sum(np.abs(np.diff(raw))) == 10, 'raw'
cc = 0; o = 0; n3 = 0; prev = 0
for i in range(len(k)):
    cc = min(max(cc + 2*raw[i] - 1, 0), 3)
    if cc == 3: o = 1
    if cc == 0: o = 0
    if o != prev: n3 += 1
    prev = o
assert n3 == 2, 'N = 3 gives two edges'
assert np.sum(np.abs(np.diff(out8))) == 2, 'N = 8 gives two edges'
assert abs(tau*np.log(1/0.3)*1e3 - 1.204) < 0.001, 'RC'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Debouncing is a decision about *time*: the contact is accepted when it has stayed in a state longer than the bounce lasts. The counter does it in firmware with one byte and one comparison per sample, the delay is the price (about $N\,T_s$), and the depth is chosen from the longest bounce measured on the actual button (here 6 ms, so $N\ge3$ at 1 kHz, with margin 5 to 8). The hardware RC with a Schmitt trigger does the same with a resistor and a capacitor, uses no CPU and no timer, and is the right answer for an *interrupt* or a wake-up pin: a button that wakes a sleeping processor cannot wait for a sampling loop, but must not wake it twelve times. A filter on a pin without hysteresis (a plain input) is not enough, because the slow edge sits in the dead zone and the input chatters.

## Limits

- The bounce pattern is one example; a worn or cheap contact has longer and less regular bounces, and the depth must be set from measurements.
- The sampling of 1 kHz is assumed to be free of aliasing with the bounce (bounces of 100 µs can be missed or caught at random); the filter works because it needs a long steady level, not because it sees all edges.
- Only a button is considered; a rotary encoder (two channels) needs a state machine, not a counter.
- The internal pull-up of 45 kΩ is a weak source: with the RC it makes a slow charge and a noise-sensitive line, and the leakage of the pin is neglected.
- The electrostatic discharge on a button the user touches (series resistor and protection) is not discussed (chapter 22).

## Exercises

1. With $T_s = 5$ ms, how many samples are needed to reject the 6 ms bounce, and what is the delay?
2. Which capacitance with 10 kΩ gives a delay of 10 ms?
3. How many interrupts does a press-and-release produce with a counter filter implemented in the ISR (one per bouncing edge)?

### Solutions

1. The bounce spans 1 or 2 samples, so $N = 3$ is enough for this pattern, with a delay of about 15 ms; but the bounce is under-sampled and the margin is poor.
2. $\tau = 10\,\mathrm{ms}/1.204 = 8.3$ ms, $C = 830$ nF (take 1 µF for a delay of 12 ms).
3. 12, one per edge of the contact: the filter in the ISR saves nothing in the number of interrupts; it only removes the false presses. For fewer interrupts use the RC, or switch the interrupt off and let a timer sample.
