# 13.8 A controller made of op-amps

**Question.** Which resistors and capacitors give the gains of chapter 13.6?

**You need:** [chapter 10.3](../../10-operational-amplifiers/03-integrator-and-differentiator/lesson.m.md) and [chapter 13.6](../06-tuning-a-pid/lesson.m.md). **You get:** a PID as three op-amp stages and a summer.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $K_p, K_i, K_d$ | from chapter 13.6 | 4.8, 2.65, 2.18 |
| $C$ | both capacitors | 1 µF |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left e',
    'wire 0,2 1,2',
    'wire 1,4 1,0',
    'wire 1,4 2,4',
    'wire 1,0 2,0',
    'wire 1,2 2,2',
    'box 2,4 4,4 -Kp',
    'box 2,2 4,2 -Ki/s',
    'box 2,0 4,0 -Kd s',
    'wire 4,4 5,4',
    'wire 4,0 5,0',
    'wire 4,2 5,2',
    'wire 5,4 5,0',
    'box 5,2 7,2 -sum',
    'terminal 7,2 @right u',
], 'Three inverting stages and an inverting summer')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Each term is an inverting amplifier with impedances:

$$P:\ -\frac{R_2}{R_1}, \qquad I:\ -\frac{1}{sR_iC}, \qquad D:\ -sR_dC \tag{1}$$

The inverting summer of equal resistors changes the sign once more:

$$\frac{U}{E} = \frac{R_2}{R_1} + \frac{1}{sR_iC} + sR_dC \tag{2}$$

so $K_p = R_2/R_1$, $K_i = 1/(R_iC)$, $K_d = R_dC$. A resistor $R_s = R_d/20$ in series with the differentiator's capacitor limits its high-frequency gain, the filter of chapter 13.5.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Kp = 4.8
Ki, Kd = Kp/1.814, Kp*0.4534
C = 1e-6
R2, Ri, Rd = 10e3*Kp, 1/(Ki*C), Kd/C
print(f'R2 = {R2/1e3:.1f} k, Ri = {Ri/1e3:.0f} k, Rd = {Rd/1e6:.2f} M')
```

```text
R2 = 48.0 k, Ri = 378 k, Rd = 2.18 M
```

```python
def net(Rs):
    return ['V1 e 0 ac(1,0)',
            'R1 e a 10k', f'R2 a p {10e3*Kp:.9g}', 'E1 p 0 0 a 1e7',
            f'R3 e b {Ri:.9g}', 'C1 b i 1u', 'E2 i 0 0 b 1e7',
            f'R4 e x {Rs:.9g}', 'C2 x c 1u', f'R5 c d {Rd:.9g}', 'E3 d 0 0 c 1e7',
            'R6 p s 10k', 'R7 i s 10k', 'R8 d s 10k', 'R9 s u 10k', 'E4 u 0 0 s 1e7']

f = np.logspace(-3, 2, 400)
s = 1j*2*np.pi*f
a, b = circuit_ac(net(1), f), circuit_ac(net(Rd/20), f)
Ha, Hb = a.v['u'], b.v['u']
ideal = Kp + Ki/s + Kd*s
```

```python
plt.figure()
plt.loglog(f, np.abs(ideal), color=GRAY, linewidth=4, label='formula')
plt.loglog(f, np.abs(Ha), color=BLUE, label='circuit')
plt.loglog(f, np.abs(Hb), color=ORANGE, linewidth=2, label='with Rs')
plt.legend(loc='upper center'); plt.xlabel('frequency (Hz)'); plt.ylabel('gain'); plt.title('The V shape of a PID')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

## Check

The circuit follows (2); with $R_s$ it departs only at high frequency, where the derivative gain stops growing.

```python
assert np.max(np.abs(Ha - ideal)/np.abs(ideal)) < 0.01, '(2)'
low = f < 0.3
assert np.max(np.abs(Hb[low] - ideal[low])/np.abs(ideal[low])) < 0.15, 'low frequency'
assert abs(Hb[-1]) < 0.2*abs(ideal[-1]), 'limited'
print('all checks passed')
```

```text
all checks passed
```

### Answer

48 kΩ over 10 kΩ for P, 377 kΩ with 1 µF for I, 2.2 MΩ with 1 µF for D.

## Limits

- **Offsets integrate**: a real integrator needs a reset or a large resistor across $C$.
- Large resistors make bias currents matter: use a FET-input op-amp.

## Exercises

1. Change $K_i$ without touching $K_p$?
2. Same gains with 10 µF?
3. High-frequency gain of the D stage with $R_s$?

### Solutions

```python
print('1.  change Ri only')
print(f'2.  Ri = {Ri/1e4:.0f} k, Rd = {Rd/1e4:.0f} k')
print('3.  Rd/Rs = 20')
```

```text
1.  change Ri only
2.  Ri = 38 k, Rd = 218 k
3.  Rd/Rs = 20
```

## Summary

- One stage per term, one component per gain.

**Next:** [chapter 13.9](../09-state-space/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
