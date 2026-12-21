# 17.3 A linear regulator is a control loop

**Question.** Why does the datasheet of a regulator care about the output capacitor?

**You need:** [chapter 5.7](../../05-diodes/07-workshop-a-linear-power-supply/lesson.m.md) and [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md). **You get:** reference, error amplifier and pass transistor seen as a loop, with its load steps.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{ref}$ | reference | 5 V |
| $\beta$ | divider | 5/12, output 12 V |
| $A_0, f_a$ | error amplifier | 1000, 10 kHz |
| $g_m$ | pass transistor | 5 A/V |
| $C, r_e$ | output capacitor and its series resistance | 10 µF, 0 or 0.3 Ω |

```python
from circuits import schematic

schematic([
    'terminal 0,2 V_{in}',
    'wire 0,2 1,2',
    'box 1,2 3,2 pass',
    'wire 3,2 5,2',
    'resistor 5,2 5,0.5 R1',
    'resistor 5,0.5 5,-1.5 R2',
    'wire 5,2 7,2',
    'capacitor 7,2 7,0 C',
    'resistor 7,0 7,-1.5 r_e',
    'wire 7,2 8.5,2',
    'resistor 8.5,2 8.5,-1.5 load',
    'box 2,0.5 3.6,0.5 A',
    'wire 3.6,0.5 5,0.5',
    'wire 2.8,0.85 2.8,1.6',
    'terminal 1,0.5 V_{ref}',
    'wire 1,0.5 2,0.5',
    'wire 0,-1.5 8.5,-1.5',
    'ground 5,-1.5',
], 'Series regulator')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The amplifier compares a fraction $\beta$ of the output with the reference and drives the pass transistor, which behaves as a follower: $i = g_m(v_g - v_o)$. The loop gain is

$$L(s) = \frac{A_0\beta}{1 + s/\omega_a}\cdot\frac{g_mZ(s)}{1 + g_mZ(s)}, \qquad Z = R_L \parallel \left(r_e + \frac1{sC}\right) \tag{1}$$

Two poles (amplifier and output) give a phase that approaches $-180^\circ$: a small margin, hence ringing. The series resistance of the capacitor adds a **zero** at $1/r_eC$ that returns phase.

The static output is

$$V_o = \frac{A_0V_{ref}\,g_mR}{1 + g_mR(1 + A_0\beta)} \tag{2}$$

for an ideal follower driven by $v_g = A_0(V_{ref} - \beta V_o)$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Vref, beta, A0, wa, gm, C = 5, 5/12, 1000, 2*np.pi*10e3, 5, 10e-6
f = np.logspace(2, 8, 600)
s = 2j*np.pi*f

def loopgain(s, R, re, A0, beta, wa, gm, C):
    Z = 1/(1/R + s*C/(1 + s*re*C))
    return A0*beta/(1 + s/wa)*gm*Z/(1 + gm*Z)
```

```python
R = 24
fc, PM, mag, phases = [], [], [], []
for res in [0, 0.3]:
    T = loopgain(s, R, res, A0, beta, wa, gm, C)
    ph = np.cumsum(np.append(np.angle(T[0]), np.angle(T[1:]/T[:-1])))*180/np.pi
    i = np.flatnonzero(np.abs(T) < 1)[0]
    fc.append(f[i])
    PM.append(180 + ph[i])
    mag.append(20*np.log10(np.abs(T)))
    phases.append(ph)
print(f'crossover_kHz = [{fc[0]/1e3:.4f} {fc[1]/1e3:.4f}]')
print(f'PM = [{PM[0]:.4f} {PM[1]:.4f}]')
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.semilogx(f, mag[0], color=ORANGE, linewidth=2, label='no series resistance'); plt.semilogx(f, mag[1], color=BLUE, linewidth=2, label='0.3 ohm'); plt.ylabel('dB'); plt.title('Loop gain'); plt.legend()
plt.subplot(2, 1, 2); plt.semilogx(f, phases[0], color=ORANGE, linewidth=2); plt.semilogx(f, phases[1], color=BLUE, linewidth=2); plt.ylabel('degrees'); plt.xlabel('Hz')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
crossover_kHz = [583.8175 2496.4845]
PM = [8.8071 89.7450]
```

### Load steps

```python
# load 24 ohm (0.5 A), then 12 ohm (1 A), then back
def regulator(re, Vref, beta, A0, wa, gm, C):
    dt, N = 20e-9, 40000
    t = np.arange(N)*dt
    vc, v = 12.0, 12.0
    vg = 12 + 0.5/gm
    vo = []
    for tk in t.tolist():
        R = 12 if 1e-4 < tk < 4e-4 else 24
        v = (vc + re*gm*vg)/(1 + re/R + re*gm)       # follower current and capacitor branch solved together
        if vg < v:
            v = vc/(1 + re/R)                        # the follower cannot take current back
        ip = max(gm*(vg - v), 0)
        vc = vc + dt*(ip - v/R)/C
        vg = vg + dt*wa*(min(max(A0*(Vref - beta*v), 0), 18) - vg)
        vo.append(v)
    return t, np.array(vo)

t, v0 = regulator(0, Vref, beta, A0, wa, gm, C)
t, v3 = regulator(0.3, Vref, beta, A0, wa, gm, C)
plt.figure()
plt.plot(1e6*t, v0, color=ORANGE, label='no series resistance')
plt.plot(1e6*t, v3, color=BLUE, linewidth=2, label='0.3 ohm')
plt.xlabel('time (us)'); plt.ylabel('V'); plt.title('Load from 0.5 A to 1 A and back'); plt.legend()
plt.show()
dip = [np.min(v0), np.min(v3)]
print(f'dip = [{dip[0]:.4f} {dip[1]:.4f}]')
```

![Figure 3](lesson.py_images/cell-009-1.png)

```text
dip = [11.9408 11.9118]
```

```python
Vo24 = v3[3999]
Vo12 = v3[17999]

def formula(R):
    return A0*Vref*gm*R/(1 + gm*R*(1 + A0*beta))

static_ = np.array([formula(24), formula(12)])
load_regulation_percent = 100*(static_[0] - static_[1])/static_[0]
print(f'Vo24 = {Vo24:.4f}')
print(f'Vo12 = {Vo12:.4f}')
print(f'static_ = [{static_[0]:.4f} {static_[1]:.4f}]')
print(f'load_regulation_percent = {load_regulation_percent:.4f}')
```

```text
Vo24 = 11.9710
Vo12 = 11.9708
static_ = [11.9710 11.9708]
load_regulation_percent = 0.0020
```

## Check

The series resistance improves the margin, and the simulation settles on the static values of (2).

```python
assert PM[1] > PM[0] + 20, '(1)'
assert np.max(np.abs(np.array([Vo24, Vo12]) - static_)) < 0.003, '(2)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Because the capacitor is part of the loop: its value places a pole and its series resistance a zero. The same circuit can ring with one capacitor and behave with another. The resistance is not free: at a load step the output also jumps by about $r_e\,\Delta I$, visible in the plot.

## Limits

- Ideal follower and one-pole amplifier; no current limit, no input ripple.
- Real low-dropout regulators have a different pass stage and are even more sensitive.

## Exercises

1. Frequency of the zero with 0.3 Ω and 10 µF?
2. Dissipation at 1 A from 18 V?
3. Efficiency?

### Solutions

```python
print(f'1.  {1/(2*np.pi*0.3*C)/1e3:.0f} kHz')
print(f'2.  {(18 - 12)*1} W')
print(f'3.  {100*12/18:.0f} %')
```

```text
1.  53 kHz
2.  6 W
3.  67 %
```

## Summary

- A regulator is a feedback loop: judge it by its margin.

**Next:** [chapter 17.4](../04-photovoltaic-plant-part-1/lesson.m.md).

**Further reading** (not consulted while writing this lesson). B. Cordell, *Designing Audio Power Amplifiers*, McGraw-Hill, 2011.
