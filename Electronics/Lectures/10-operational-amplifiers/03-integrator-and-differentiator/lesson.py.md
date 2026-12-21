# 10.3 Integrator and differentiator

**Question.** Can an op-amp integrate and differentiate, and why does the differentiator misbehave?

**You need:** [chapter 10.1](../01-the-ideal-op-amp/lesson.m.md) and [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md). **You get:** both circuits, their real forms and their frequency responses.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R, C$ | | 10 kΩ, 100 nF |
| $R_p$ | across $C$ | 1 MΩ |
| $R_s$ | in series with the input $C$ | 1 kΩ |
| $GBW$ | op-amp | 1 MHz |

```python
from circuits import schematic

schematic([
    'vsource 0,2.5 0,0 @left v_{in}',
    'resistor 0,2.5 1.8,2.5 R',
    'wire 1.8,2.5 2.5,2.5',
    'wire 1.8,2.5 1.8,4',
    'capacitor 1.8,4 5.5,4 C',
    'wire 5.5,4 5.5,2',
    'opamp 4,2',
    'wire 2.5,1.5 2.5,0',
    'wire 5.5,2 6.5,2',
    'wire 0,0 6.5,0',
], 'Integrator: the feedback element is a capacitor')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

With impedances, the inverting amplifier is $-Z_2/Z_1$:

$$H_{int} = -\frac{1}{sRC}, \qquad H_{diff} = -sRC \tag{1}$$

**Real integrator.** Any offset is integrated forever, so a large $R_p$ across $C$ limits the DC gain: $-\dfrac{R_p/R}{1+sR_pC}$; it integrates above $1/(2\pi R_pC)$.

**Real differentiator.** Its gain rises with frequency, amplifying noise; worse, with the op-amp's own pole the loop has nearly 180° of phase and the circuit rings. A small $R_s$ in series with $C$ stops the rise: $-\dfrac{sRC}{1 + sR_sC}$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_ac, circuit_tran

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
R, C, A0, GBW = 1e4, 1e-7, 1e5, 1e6

# one-pole op-amp: controlled current into R || C, then an ideal buffer
def op(plus, minus):
    return [f'G1 0 z {plus} {minus} 0.1', 'R9 z 0 1meg', f'C9 z 0 {1/(2*np.pi*1e6*GBW/A0):.9g}', 'E9 o 0 z 0 1']

f = np.logspace(0, 6, 600)
i1 = circuit_ac(['V1 i 0 ac(1,0)', 'R1 i m 10k', 'C1 m o 100n', 'R2 m o 1meg'] + op('0', 'm'), f)
d1 = circuit_ac(['V1 i 0 ac(1,0)', 'C1 i m 100n', 'R2 m o 10k'] + op('0', 'm'), f)
d2 = circuit_ac(['V1 i 0 ac(1,0)', 'R1 i x 1k', 'C1 x m 100n', 'R2 m o 10k'] + op('0', 'm'), f)

def g(a):
    return 20*np.log10(np.abs(a.v['o']))
```

```python
plt.figure()
plt.semilogx(f, g(i1), color=BLUE, linewidth=2, label='integrator')
plt.semilogx(f, g(d1), color=ORANGE, linewidth=2, label='differentiator')
plt.semilogx(f, g(d2), color=GRAY, linewidth=2, label='with series R')
plt.legend(loc='lower left'); plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)'); plt.title('Ideal slopes, real limits')
plt.show()
j = np.argmax(g(d1))
pk = g(d1)[j]
print(f'plain differentiator: peak {pk:.0f} dB at {f[j]/1e3:.1f} kHz;  with series resistor: peak {np.max(g(d2)):.1f} dB')
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
plain differentiator: peak 71 dB at 12.5 kHz;  with series resistor: peak 20.0 dB
```

### A square wave into the integrator

```python
t = circuit_tran(['V1 i 0 pulse(-1,1,0,0.5m,1m)', 'R1 i m 10k', 'C1 m o 100n', 'R2 m o 1meg'] + op('0', 'm'), 1e-6, 5e-3)
o = t.v['o']
plt.figure()
plt.plot(1e3*t.t, o, color=BLUE, linewidth=2)
plt.xlabel('time (ms)'); plt.ylabel('output (V)'); plt.title('A square in, a triangle out')
plt.show()
```

![Figure 3](lesson.py_images/cell-009-1.png)

## Check

The integrator follows (1) in its band; the slope of the triangle equals $-v_{in}/RC$.

```python
k = np.flatnonzero(f >= 1000)[0]
assert abs(10**(g(i1)[k]/20)*2*np.pi*f[k]*R*C - 1) < 0.02, 'integrator'
a = np.flatnonzero(t.t >= 4.1e-3)[0]
b = np.flatnonzero(t.t >= 4.4e-3)[0]
slope = (o[b] - o[a]) / (t.t[b] - t.t[a])
print(f'slope = {slope:.4e}')
assert abs(abs(slope)*R*C - 1) < 0.05, 'slope'
assert np.max(g(d2)) < pk - 10, 'taming'
print('all checks passed')
```

```text
slope = -9.9742e+02
all checks passed
```

### Answer

Yes, within a band. The differentiator peaks sharply where its rising gain meets the op-amp's falling gain; one small resistor removes the peak.

## Limits

- **The integrator needs a DC path** or a reset switch.
- **Above GBW** neither circuit does its job.

## Exercises

1. Gain of our integrator at 1 kHz?
2. Lowest useful frequency with $R_p = 1$ MΩ?
3. Corner of the tamed differentiator?

### Solutions

```python
print(f'1.  {1/(2*np.pi*1e3*R*C):.3f}')
print(f'2.  well above {1/(2*np.pi*1e6*C):.1f} Hz')
print(f'3.  {1/(2*np.pi*1e3*C):.0f} Hz')
```

```text
1.  0.159
2.  well above 1.6 Hz
3.  1592 Hz
```

## Summary

- $-1/sRC$ and $-sRC$.
- $R_p$ for the integrator, $R_s$ for the differentiator.

**Next:** [chapter 10.4](../04-inside-the-op-amp/lesson.m.md) opens the box.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
