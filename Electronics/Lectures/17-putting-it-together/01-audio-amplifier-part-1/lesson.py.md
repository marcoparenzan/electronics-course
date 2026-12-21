# 17.1 Audio amplifier, part 1

**Question.** What does it take to put 10 watts into 8 ohms?

**You need:** parts 7, 8 and 10, especially [chapter 8.7](../../08-frequency-limits-and-multi-transistor-circuits/07-the-differential-pair/lesson.m.md) and [chapter 8.8](../../08-frequency-limits-and-multi-transistor-circuits/08-output-stages/lesson.m.md). **You get:** specification, architecture and operating point of a complete amplifier.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $P$ | output power, sine | 10 W |
| $R_L$ | loudspeaker, as a resistor | 8 Ω |
| $V_{CC}$ | supplies | ±18 V |
| $A_v$ | voltage gain | 23 |
| $I_{tail}, I_{VAS}$ | stage currents | 2 mA, 20 mA |

```python
from circuits import schematic

schematic([
    'terminal 0,2 in',
    'box 0,2 2,2 pair',
    'box 2.8,2 4.8,2 VAS',
    'box 5.6,2 7.6,2 output',
    'wire 2,2 2.8,2',
    'wire 4.8,2 5.6,2',
    'wire 7.6,2 9.8,2',
    'resistor 9.8,2 9.8,0 R_L',
    'resistor 8,2 8,0.5 R2',
    'resistor 8,0.5 8,-1 R1',
    'wire 8,0.5 1,0.5',
    'wire 1,0.5 1,1.6',
    'wire 8,-1 9.8,-1',
    'wire 9.8,-1 9.8,0',
    'ground 9.8,-1',
], 'Three stages inside a feedback loop')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

**Specification.** A sine of power $P$ on $R_L$ has

$$\hat v = \sqrt{2PR_L}, \qquad \hat\imath = \hat v/R_L \tag{1}$$

The supplies must exceed $\hat v$ by the voltage lost in the output stage.

**Architecture.** Three stages with a job each: a **differential pair** with current mirror (chapters 8.6, 8.7) compares input and feedback; a **voltage amplification stage** gives the swing; a **push-pull follower** (8.8) gives the current. Global feedback fixes the gain:

$$A = 1 + \frac{R_2}{R_1} \tag{2}$$

**Operating point.** A voltage $V_B$ between the output bases sets the quiescent current. Too little gives crossover distortion, too much gives heat.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc, circuit_tran
from scipy.optimize import brentq

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
# the whole amplifier as a netlist: signal source src, spread of bias voltage vb
def amp(src, vb):
    return ['V1 p 0 18', 'V2 m 0 -18', 'V3 in 0 ' + src,
            'I1 p t 2m', 'Q1 c1 fb t pnp bf=200', 'Q2 c2 in t pnp bf=200',
            'Q3 c1 c1 m npn bf=200', 'Q4 c2 c1 m npn bf=200',
            'Q5 b c2 m npn bf=200', 'I2 p a 20m', f'V4 a b {vb:.9g}',
            'Q6 p a e1 npn bf=150', 'Q7 m b e2 pnp bf=150', 'R3 e1 out 0.33', 'R4 out e2 0.33',
            'R5 out 0 8', 'R2 out fb 22k', 'R1 fb 0 1k', 'C1 c2 b 470p']
```

```python
P, RL = 10, 8
vpk = np.sqrt(2*P*RL)
ipk = vpk/RL
basePeak = ipk/150                       # must be less than the 20 mA of the VAS
gain = 1 + 22/1
print(f'vpk = {vpk:.4f}')
print(f'ipk = {ipk:.4f}')
print(f'basePeak = {basePeak:.4f}')
print(f'gain = {gain:g}')
```

```text
vpk = 12.6491
ipk = 1.5811
basePeak = 0.0105
gain = 23
```

### Setting the quiescent current

```python
def Iq(vb):
    op = circuit_dc(amp('0', vb))
    return (op.v['e1'] - op.v['out'])/0.33

vb = brentq(lambda v: Iq(v) - 0.08, 1.0, 1.8)
op = circuit_dc(amp('0', vb))
offset_mV = 1e3*op.v['out']
quiescent_mA = 1e3*Iq(vb)
print(f'vb = {vb:.4f}')
print(f'offset_mV = {offset_mV:.4f}')
print(f'quiescent_mA = {quiescent_mA:.4f}')
for name in ['in', 'fb', 't', 'c1', 'c2', 'a', 'b', 'e1', 'e2', 'out']:
    print(f'{name:<4s} {op.v[name]:8.3f} V')
```

```text
vb = 1.5926
offset_mV = -50.1578
quiescent_mA = 80.0000
in      0.000 V
fb      0.002 V
t       0.656 V
c1    -17.347 V
c2    -17.268 V
a       0.744 V
b      -0.848 V
e1     -0.024 V
e2     -0.079 V
out    -0.050 V
```

### Full power

```python
in_pk = vpk/gain
print(f'in_pk = {in_pk:.4f}')
r = circuit_tran(amp(f'sin(0,{in_pk:.6g},1k)', vb), 2e-6, 3e-3)
w = r.t >= 1e-3                                  # after the capacitor has charged
u, y = r.v['in'], r.v['out']
plt.figure()
plt.plot(1e3*r.t[w], y[w], color=BLUE, linewidth=3, label='output')
plt.plot(1e3*r.t[w], 23*u[w], '--', color=ORANGE, label='23 x input')
plt.xlabel('time (ms)'); plt.ylabel('V'); plt.title('Output at full power and 23 times the input'); plt.legend()
plt.show()
outPeak = np.max(y[r.t > 1e-3])
print(f'outPeak = {outPeak:.4f}')
```

![Figure 2](lesson.py_images/cell-011-1.png)

```text
in_pk = 0.5500
outPeak = 12.5646
```

## Check

The quiescent current is as chosen, the offset small, and the output reaches the specified peak with the gain of (2).

```python
assert abs(quiescent_mA - 80) < 0.1, 'bias'
assert abs(offset_mV) < 150, 'offset'
assert abs(outPeak/vpk - 1) < 0.02, 'swing and gain'
assert basePeak < 0.020, 'drive'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Supplies above the peak voltage, a stage able to deliver 1.6 A, enough drive for its bases, and feedback to fix the gain.

## Limits

- Transistors are Ebers-Moll with constant $\beta$ and **no capacitances**; $R_L$ is not a real loudspeaker.
- A fixed $V_B$ lets the current drift with temperature: real amplifiers mount a transistor on the heat sink to make it.
- No current limit: a shorted output would destroy it.

## Exercises

1. Peak voltage for 20 W into 8 Ω?
2. Base current peak if the output transistors had $\beta = 40$?
3. What would you use to reach that?

### Solutions

```python
print(f'1.  {np.sqrt(2*20*8):.1f} V')
print(f'2.  {1e3*ipk/40:.0f} mA, more than the VAS gives')
print('3.  a Darlington output stage (chapter 6)')
```

```text
1.  17.9 V
2.  40 mA, more than the VAS gives
3.  a Darlington output stage (chapter 6)
```

## Summary

- Specify, split into stages, set the operating point, check at full power.

**Next:** [chapter 17.2](../02-audio-amplifier-part-2/lesson.m.md).

**Further reading** (not consulted while writing this lesson). B. Cordell, *Designing Audio Power Amplifiers*, McGraw-Hill, 2011.
