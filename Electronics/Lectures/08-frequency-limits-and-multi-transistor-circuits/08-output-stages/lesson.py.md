# 8.8 Output stages

**Question.** How do we drive a loudspeaker of 8 Ω without wasting most of the power?

**You need:** [chapter 7.4](../../07-one-transistor-amplifiers/04-the-emitter-follower/lesson.m.md) and [chapter 7.7](../../07-one-transistor-amplifiers/07-distortion/lesson.m.md). **You get:** classes A, B and AB, crossover distortion and efficiency.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\pm V_S$ | supplies | ±12 V |
| $R_L$ | load | 8 Ω |
| $\hat V$ | output amplitude | |
| $V_{bias}$ | half of the spread between the bases | 0 or 0.68 V |

```python
from circuits import schematic

schematic([
    'wire 2,4 5,4',
    'npn 3,3',
    'pnp 3,1',
    'wire 2,1 2,3',
    'wire 3,0 5,0',
    'resistor 5,2 5,0.5 R_L',
    'wire 3,2 5,2',
], 'Complementary push-pull follower')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

**Class A**: one transistor always conducting, with a current source. It draws the same power with and without signal; efficiency at most 25%.

**Class B**: an npn pushes, a pnp pulls, each for half a period. The supply gives $I$ only when needed:

$$P_{out} = \frac{\hat V^2}{2R_L}, \qquad P_{supply} = \frac{2 V_S \hat V}{\pi R_L}, \qquad \eta = \frac{\pi \hat V}{4 V_S} \le 78.5\% \tag{1}$$

But neither conducts while $\lvert v\rvert < 0.6$ V: **crossover distortion**.

**Class AB**: the two bases are held apart by about two $v_{BE}$, so that a small current always flows.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_tran

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
def stage(Vb, A):
    return ['V1 p 0 12', 'V2 n 0 -12', f'V3 s 0 sin(0,{A:g},1k)', f'V4 b1 s {Vb:g}', f'V5 s b2 {Vb:g}',
            'Q1 p b1 o npn bf=100', 'Q2 n b2 o pnp bf=100', 'R1 o 0 8']

B = circuit_tran(stage(0.001, 8), 2e-6, 2e-3)
AB = circuit_tran(stage(0.68, 8), 2e-6, 2e-3)
plt.figure()
plt.plot(1e3*B.t, B.v['s'], color=(0.6, 0.6, 0.6), label='input')
plt.plot(1e3*B.t, B.v['o'], color=ORANGE, linewidth=2, label='class B')
plt.plot(1e3*AB.t, AB.v['o'], color=BLUE, linewidth=2, label='class AB')
plt.legend(); plt.xlabel('time (ms)'); plt.ylabel('V'); plt.title('The dead zone around zero')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

```python
def figures(t):
    k = slice(500, 1000)                                   # one period, 500 samples
    o = t.v['o'][k]
    X = np.abs(np.fft.fft(o - np.mean(o)))
    thd = np.linalg.norm(X[2:12]) / X[1]
    i1, i2 = t.current['Q1'][k], t.current['Q2'][k]
    Ps = np.mean(12*i1 - 12*i2)
    eta = np.mean(o**2/8) / Ps
    return thd, eta, Ps

thdB, etaB, _ = figures(B)
thdAB, etaAB, _ = figures(AB)
print(f'class B:  THD {100*thdB:.2f}%, efficiency {100*etaB:.0f}%\nclass AB: THD {100*thdAB:.2f}%, efficiency {100*etaAB:.0f}%')
```

```text
class B:  THD 5.90%, efficiency 47%
class AB: THD 0.72%, efficiency 52%
```

```python
V = np.linspace(0.1, 12, 100)
plt.figure()
plt.plot(V, 100*np.pi*V/(4*12), color=BLUE, linewidth=2, label='class B')
plt.plot(V, 100*(V**2)/(2*12**2)*0.5, color=ORANGE, linewidth=2, label='class A (biased for full swing)')
plt.legend(loc='upper left'); plt.xlabel('output amplitude (V)'); plt.ylabel('efficiency (%)'); plt.title('Ideal efficiencies')
plt.show()
```

![Figure 3](lesson.py_images/cell-008-1.png)

## Check

The efficiency against (1), using the measured output amplitude; AB distorts less than B.

```python
Ah = (np.max(AB.v['o']) - np.min(AB.v['o'])) / 2
assert abs(etaAB/(np.pi*Ah/(4*12)) - 1) < 0.1, '(1)'
assert thdAB < thdB/2, 'crossover'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A complementary pair biased slightly into conduction: little current at rest, up to about 78% efficiency, and small distortion that feedback reduces further.

## Limits

- **Thermal runaway**: the bias must follow the temperature of the output devices.
- **A follower needs a large base current** into 8 Ω: real stages use Darlingtons.
- **Class D** switches instead (part 15).

## Exercises

1. Power in the load at 8 V amplitude?
2. Heat in the two transistors then, class B ideal?
3. At what amplitude is that heat largest?

### Solutions

```python
print(f'1.  {8**2/16:.1f} W')
print(f'2.  {2*12*8/(np.pi*8) - 8**2/16:.1f} W')
print(f'3.  at 2 Vs/pi = {2*12/np.pi:.1f} V')
```

```text
1.  4.0 W
2.  3.6 W
3.  at 2 Vs/pi = 7.6 V
```

## Summary

- A: simple, hot. B: efficient, distorts. AB: the compromise.

**End of part 8.** Part 9 puts feedback to work.

**Next:** part 9, feedback and stability.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
