# 10.5 Build an op-amp from transistors

**Question.** Does the three-stage design of chapter 10.4 work when every transistor is in the simulator?

**You need:** [chapter 10.4](../04-inside-the-op-amp/lesson.m.md). **You get:** a complete op-amp of six transistors: offset, open-loop response, phase margin, step response.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| supplies | | ±10 V |
| $I_1, I_2, I_3$ | tail, second stage, output | 200 µA, 1 mA, 2 mA |
| $C_c$ | | 30 pF |

```python
from circuits import schematic

schematic([
    'wire 0,7 10,7',
    'pnp 2,5.5 @mirror',
    'pnp 4,5.5',
    'wire 2,6.5 2,7',
    'wire 4,6.5 4,7',
    'wire 2,4.5 3,4.5',
    'wire 3,4.5 3,5.5',
    'npn 2,3',
    'npn 4,3 @mirror',
    'wire 2,4 2,4.5',
    'wire 4,4 4,4.5',
    'wire 2,2 4,2',
    'isource 3,2 3,0 I_1',
    'wire 4,4.5 6.5,4.5',
    'wire 6,4.5 6,3',
    'capacitor 6,3 7.5,3 C_c',
    'pnp 7.5,4.5',
    'wire 7.5,5.5 7.5,7',
    'wire 7.5,3.5 7.5,2.5',
    'isource 7.5,2.5 7.5,0 I_2',
    'wire 7.5,3 8.5,3',
    'npn 9.5,3',
    'wire 9.5,4 9.5,7',
    'isource 9.5,2 9.5,0 I_3',
    'wire 9.5,2 10.5,2',
    'wire 0,0 10,0',
], 'Left to right: mirror Q3 Q4 over pair Q1 Q2, gain stage Q5, follower Q6')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The input on Q2 is the non-inverting one, that on Q1 the inverting one. Transistor capacitances are added as parts, since the model has none: 2 pF across each collector junction of the signal path, and $C_c$ from the output of the first stage to that of the second.

**Measuring the open loop.** A DC open loop drifts into a rail. The trick: feed back through a huge inductor and drive the inverting input through a huge capacitor. At DC the loop is closed; at any signal frequency it is open:

$$A(j\omega) = -\frac{v_o}{v_s} \tag{1}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc, circuit_ac, circuit_tran

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
core = ['V1 p 0 10', 'V2 n 0 -10', 'Q1 m inv e npn bf=150 va=80', 'Q2 x ninv e npn bf=150 va=80', 'I1 e n 200u',
        'Q3 m m p pnp bf=150 va=80', 'Q4 x m p pnp bf=150 va=80', 'Q5 y x p pnp bf=150 va=80', 'I2 y n 1m',
        'Q6 p y o npn bf=150 va=80', 'I3 o n 2m', 'C1 x y 30p', 'C2 x 0 2p', 'C3 y 0 2p', 'R9 o 0 10k']
follower = core + ['V3 ninv 0 0', 'V4 inv o 0']
d = circuit_dc(follower)
offset = d.v['o']
print(f'offset = {offset:.4f}')
print(f"currents: Q2 {1e6*d.current['Q2']:.1f} uA, Q5 {-1e3*d.current['Q5']:.3f} mA")
```

```text
offset = -0.0013
currents: Q2 101.8 uA, Q5 1.012 mA
```

### Open loop

```python
f = np.logspace(-1, 8, 500)
a = circuit_ac(core + ['V3 ninv 0 0', 'L1 o inv 1000000', 'C9 inv s 1000', 'V5 s 0 ac(1,0)'], f)
A = -a.v['o']
ph = np.cumsum(np.append(np.angle(A[0]), np.angle(A[1:]/A[:-1])))*180/np.pi
k = np.flatnonzero(np.abs(A) < 1)[0]
A0 = abs(A[0])
fu = f[k]
PM = 180 + ph[k]
print(f'DC gain {A0:.0f} ({20*np.log10(A0):.0f} dB), unity gain at {fu/1e6:.2f} MHz, phase margin {PM:.0f} degrees')
```

```text
DC gain 51699 (94 dB), unity gain at 20.64 MHz, phase margin 84 degrees
```

```python
plt.figure(figsize=(6.2, 6))
plt.subplot(2, 1, 1); plt.semilogx(f, 20*np.log10(np.abs(A)), color=BLUE, linewidth=2); plt.ylabel('gain (dB)'); plt.title('Measured open loop')
plt.subplot(2, 1, 2); plt.semilogx(f, ph, color=BLUE, linewidth=2); plt.ylabel('phase (degrees)'); plt.xlabel('frequency (Hz)')
plt.show()
```

![Figure 2](lesson.py_images/cell-009-1.png)

### A large step, as a follower

The capacitors start empty, so the circuit is given 3 µs to settle before the step.

```python
t = circuit_tran(core + ['V3 ninv 0 step(-2,2,3u)', 'V4 inv o 0'], 5e-9, 6e-6)
o = t.v['o']
plt.figure()
plt.plot(1e6*t.t, o, color=BLUE, linewidth=2)
plt.xlabel('time (us)'); plt.ylabel('output (V)'); plt.title('Slewing, then settling')
plt.show()
ja = np.flatnonzero((t.t > 3e-6) & (o > -1))[0]
jb = np.flatnonzero((t.t > 3e-6) & (o > 1))[0]
SR = 2/(t.t[jb] - t.t[ja])/1e6
print(f'SR = {SR:.4f}')
```

![Figure 3](lesson.py_images/cell-011-1.png)

```text
SR = 6.4516
```

## Check

The measured values against the estimates of chapter 10.4.

```python
gm1 = 100e-6/Vt
assert abs(offset) < 0.05, 'offset'
assert A0 > 1e4, 'gain'
assert abs(fu/(gm1/(2*np.pi*32e-12)) - 1) < 0.25, 'GBW'
assert SR > 3 and SR < 9, 'slew rate'
assert PM > 45, 'stable'
print('all checks passed')
```

```text
all checks passed
```

### Answer

It works: large DC gain, a unity-gain frequency near $g_{m1}/2\pi C_c$, a comfortable phase margin, and a slew rate near $I_1/C_c$.

## Limits

- **The current sources are ideal**: a real chip makes them with mirrors.
- **No temperature or mismatch**, so the offset is far smaller than in reality.
- **The output cannot sink more than $I_3$.**

## Exercises

1. What limits the positive swing?
2. Effect of doubling $C_c$?
3. Input current at the inverting input?

### Solutions

```python
print(f'1.  the saturation of Q5 and the base-emitter drop of Q6: about {10 - 0.2 - 0.7:.1f} V')
print('2.  half the bandwidth and half the slew rate, more phase margin')
print(f'3.  about {1e9*100e-6/150:.0f} nA')
```

```text
1.  the saturation of Q5 and the base-emitter drop of Q6: about 9.1 V
2.  half the bandwidth and half the slew rate, more phase margin
3.  about 667 nA
```

## Summary

- Six transistors and three current sources make an op-amp.
- The simulator confirms the estimates.

**Next:** [chapter 10.6](../06-dc-errors/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
