# 27.1 Logic levels, noise margins and level shifting

**Question.** A logic output is "high" if it is above a level and the next input reads it as high if it is above another: do the two levels leave room for noise? Can a 5 V part drive a 3.3 V part, and the other way round? What does a slow or half-way input cost in current, and how large must a pull-up be?

**You need:** [chapter 12.2](../../12-digital-electronics/02-gates-from-transistors/lesson.m.md) (gates from transistors) and [chapter 1.4](../../01-circuits-constant-in-time/04-series-parallel-voltage-divider/lesson.m.md) (the voltage divider). **You get:** the noise margins of a pair of families, which pairs work, the resistive divider that brings 5 V to 3.3 V and what it costs in speed, the shoot-through current of an input held between the levels, and the pull-up of a switch input.

## The circuit

An output driving an input: the output has a worst-case low and high level, the input a threshold below and above which it is guaranteed to read low or high.

| Family | $V_{OL}$ max | $V_{OH}$ min | $V_{IL}$ max | $V_{IH}$ min | supply |
|---|---|---|---|---|---|
| HC | 0.33 V | 4.18 V | 1.5 V | 3.5 V | 5 V |
| HCT | 0.33 V | 4.18 V | 0.8 V | 2.0 V | 5 V |
| LS (TTL) | 0.5 V | 2.7 V | 0.8 V | 2.0 V | 5 V |
| LVTTL | 0.4 V | 2.4 V | 0.8 V | 2.0 V | 3.3 V |
| LVCMOS | 0.4 V | 2.9 V | 0.99 V | 2.31 V | 3.3 V |

The levels are of the kind a datasheet gives (outputs at a load of 4 mA), **chosen for the lesson**. The input of a CMOS gate is a pair of transistors with $V_{tn}$ = 1 V, $V_{tp}$ = −1 V and a transconductance of 1 mA/V².

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 5 V',
    'wire 0,8 4,8',
    'resistor 4,8 4,5 R1 1.8 kohm',
    'resistor 4,5 4,3 R2 3.3 kohm',
    'wire 0,3 4,3',
    'ground 0,3',
], 'A divider from 5 V to 3.3 V for a logic line')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Noise margins.** For an output of one family driving an input of another:

$$NM_L = V_{IL} - V_{OL},\qquad NM_H = V_{OH} - V_{IH} \tag{1}$$

Both must be positive for the pair to work; the smaller one is the noise that a line can stand.

**Level shift by a divider.** $V = V_{in}R_2/(R_1 + R_2)$; with the input capacitance $C$ of the receiver and the wire, the line is a low-pass of time constant $\tau = (R_1\parallel R_2)\,C$, a rise time of $2.2\tau$ between 10 % and 90 %.

**Shoot-through.** An input between the thresholds turns both transistors on; with $V_{DD}$, $V_{tn}$, $V_{tp}$ and $k$ the current is limited by the weaker one:

$$I(V_{in}) = k\,\min\!\big[(V_{in} - V_{tn})^2,\ (V_{DD} - V_{in} - |V_{tp}|)^2\big] \tag{2}$$

and zero outside $V_{tn} < V_{in} < V_{DD} - |V_{tp}|$.

**Pull-up.** A switch to ground with a resistor $R$ to the supply draws $V_{DD}/R$ when closed, and a leakage $I_{leak}$ of the input shifts the open level by $RI_{leak}$.

## Compute

The margins of each pair, the divider, the current of a slow edge and the pull-up.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
nm = ['HC', 'HCT', 'LS', 'LVTTL', 'LVCMOS']
VOL = [0.33, 0.33, 0.5, 0.4, 0.4]; VOH = [4.18, 4.18, 2.7, 2.4, 2.9]
VIL = [1.5, 0.8, 0.8, 0.8, 0.99]; VIH = [3.5, 2.0, 2.0, 2.0, 2.31]
pairs = [(0, 0), (2, 0), (2, 1), (1, 0), (3, 4), (4, 1), (0, 4)]
for a, b in pairs:
    nl = VIL[b] - VOL[a]; nh = VOH[a] - VIH[b]
    st = 'works' if nl > 0 and nh > 0 else 'FAILS'
    print(f'{nm[a]:<6} -> {nm[b]:<6}: NML {nl:+.2f} V, NMH {nh:+.2f} V  {st}')
R1, R2 = 1.8e3, 3.3e3; Vd = 5*R2/(R1 + R2); tau = R1*R2/(R1 + R2)*20e-12
print(f'divider 1.8k/3.3k: {Vd:.2f} V from 5 V (a 5.25 V high gives {5.25*R2/(R1 + R2):.2f} V); tau {tau*1e9:.1f} ns, rise time {2.2*tau*1e9:.0f} ns, corner {1/(2*np.pi*tau)*1e-6:.1f} MHz; load on the driver {5/(R1 + R2)*1e3:.2f} mA')
VDD, Vtn, Vtp, k = 5, 1, 1, 1e-3
Ish = lambda V: k*np.minimum((V - Vtn)**2, (VDD - V - Vtp)**2)*(V > Vtn)*(V < VDD - Vtp)
for V in (0.5, 1.5, 2.5, 3.5, 4.5):
    print(f'input at {V:.1f} V: shoot-through {Ish(V)*1e3:.2f} mA')
v = np.arange(0, 5.0001, 0.01); im = Ish(v)
print(f'slow ramp: mean current over the ramp {np.mean(im)*1e3:.3f} mA; charge per edge over a ramp of 1 ms: {np.mean(im)*1e-3*1e9:.0f} nC; fast edge of 10 ns: {np.mean(im)*10e-9*1e12:.1f} pC')
for Rp in (1e3, 10e3, 100e3, 1e6):
    print(f'pull-up {Rp:7.0f} ohm: switch closed draws {5/Rp*1e3:.2f} mA; leakage of 1 uA shifts the open level by {Rp*1e-6*1e3:.1f} mV')
plt.figure()
plt.plot(v, 1e3*im, color=BLUE, linewidth=2)
plt.plot([1.5, 1.5], [0, 2.5], color=GRAY, linewidth=1)
plt.plot([3.5, 3.5], [0, 2.5], color=GRAY, linewidth=1)
plt.xlabel('input voltage (V)'); plt.ylabel('supply current (mA)'); plt.title('Shoot-through current of a CMOS input between the levels'); plt.legend(['current', 'HC low threshold', 'HC high threshold'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
HC     -> HC    : NML +1.17 V, NMH +0.68 V  works
LS     -> HC    : NML +1.00 V, NMH -0.80 V  FAILS
LS     -> HCT   : NML +0.30 V, NMH +0.70 V  works
HCT    -> HC    : NML +1.17 V, NMH +0.68 V  works
LVTTL  -> LVCMOS: NML +0.59 V, NMH +0.09 V  works
LVCMOS -> HCT   : NML +0.40 V, NMH +0.90 V  works
HC     -> LVCMOS: NML +0.66 V, NMH +1.87 V  works
divider 1.8k/3.3k: 3.24 V from 5 V (a 5.25 V high gives 3.40 V); tau 23.3 ns, rise time 51 ns, corner 6.8 MHz; load on the driver 0.98 mA
input at 0.5 V: shoot-through 0.00 mA
input at 1.5 V: shoot-through 0.25 mA
input at 2.5 V: shoot-through 2.25 mA
input at 3.5 V: shoot-through 0.25 mA
input at 4.5 V: shoot-through 0.00 mA
slow ramp: mean current over the ramp 0.449 mA; charge per edge over a ramp of 1 ms: 449 nC; fast edge of 10 ns: 4.5 pC
pull-up    1000 ohm: switch closed draws 5.00 mA; leakage of 1 uA shifts the open level by 1.0 mV
pull-up   10000 ohm: switch closed draws 0.50 mA; leakage of 1 uA shifts the open level by 10.0 mV
pull-up  100000 ohm: switch closed draws 0.05 mA; leakage of 1 uA shifts the open level by 100.0 mV
pull-up 1000000 ohm: switch closed draws 0.01 mA; leakage of 1 uA shifts the open level by 1000.0 mV
```

HC to HC has margins of **1.17 V** (low) and **0.68 V** (high); a TTL output (2.7 V) into an HC input (3.5 V) fails by **0.80 V** at the high level, and the same output into an HCT input works with 0.30 V and 0.70 V: that is what the "T" is for. A 3.3 V LVTTL output into a 3.3 V LVCMOS input has only **0.09 V** of high margin. An HC output into a 3.3 V input has margins of 0.66 and 1.87 V *on paper*, but the 4.18 V it gives is above the supply of the receiver by more than the 0.3 V that its input protection tolerates, so it needs a shift. The divider 1.8 kΩ/3.3 kΩ gives 3.24 V from 5 V (3.40 V from 5.25 V), but with 20 pF it has a time constant of 23 ns, a rise time of **51 ns** and a corner of 6.8 MHz. An input at 2.5 V draws **2.25 mA** from the supply; a slow ramp of 1 ms costs a mean of 0.449 mA, **449 nC** per edge, against 4.5 pC for an edge of 10 ns. A pull-up of 10 kΩ draws 0.5 mA when the switch is closed and a leakage of 1 µA shifts the open level by 10 mV; 1 MΩ shifts it by a volt.

## Check

```python
assert abs((VIL[0] - VOL[0]) - 1.17) < 1e-9 and abs((VOH[0] - VIH[0]) - 0.68) < 1e-9 and abs((VOH[2] - VIH[0]) + 0.8) < 1e-9, 'HC and TTL margins'
assert (VOH[2] - VIH[1]) > 0 and abs((VOH[3] - VIH[4]) - 0.09) < 1e-9, 'HCT and LVTTL margins'
assert abs(Vd - 3.2353) < 1e-3 and abs(2.2*tau*1e9 - 51) < 1 and abs(1/(2*np.pi*tau)*1e-6 - 6.8) < 0.05, 'divider'
assert abs(Ish(2.5)*1e3 - 2.25) < 1e-9 and Ish(0.5) == 0 and Ish(4.5) == 0 and abs(np.mean(im)*1e3 - 0.449) < 0.002, 'shoot-through'
assert abs(5/10e3*1e3 - 0.5) < 1e-12 and abs(10e3*1e-6*1e3 - 10) < 1e-9, 'pull-up'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Two families work together when the high output exceeds the high input threshold and the low output stays under the low one, with a margin; the margins are of the order of a volt for 5 V CMOS and a few tenths for 3.3 V logic, and a "TTL-compatible" input (HCT) exists because a TTL high is not high enough for a CMOS input. A 5 V output must not be connected to a 3.3 V input that is not 5 V-tolerant: a divider (or a shifter) does it, at the price of a rise time of 50 ns with 20 pF. An input must not stay between the thresholds: both transistors conduct (2 mA at half the supply), and a slow edge draws that current for a long time, so a signal that is slow or noisy goes through a Schmitt trigger (chapter 10.8) and a floating pin is tied with a pull-up of a few kΩ to a few tens of kΩ.

## Limits

- The levels are those of a typical datasheet for a given load; they change with the supply, the temperature and the current, and the thresholds of a real gate are not a sharp line but a spread between the minimum and the maximum.
- The shoot-through model is of two matched square-law transistors; a real gate has a shorter overlap in a fast edge, and the "dynamic" current of the load capacitance (chapter 27.2) is usually larger than the crowbar current.
- The divider is a poor shifter for a bidirectional line or for a high speed: dedicated translators (with a supply on each side), a transistor shifter, or a 5 V-tolerant 3.3 V part do the job properly.
- The pull-up is also a noise path: a high value is sensitive to coupling (chapter 25.3 is the same arithmetic), and a long wire to a switch needs a lower one.
- The tolerance of the supplies (±5 %, ±10 %) is not in the numbers; the margins must be computed at the worst corner.

## Exercises

1. Does an LVCMOS output drive an HC input? (Use the table.)
2. What divider ratio gives 3.3 V from 5.25 V maximum with $R_2$ = 2.2 kΩ?
3. How large is the shoot-through current at 2 V and at 3 V with the transistors of the lesson?

### Solutions

1. $V_{OH}$ = 2.9 V against $V_{IH}$ = 3.5 V: the margin is −0.6 V, so **no**; an HCT input or a translator is needed.
2. $R_1 = R_2\,(5.25/3.3 - 1) = 2.2\,\mathrm{k}\Omega\cdot0.591 = 1.30$ kΩ (1.3 kΩ).
3. At 2 V: $\min[(1)^2, (2)^2] = 1$ so 1.0 mA; at 3 V: $\min[(2)^2, (1)^2] = 1$ so 1.0 mA.
