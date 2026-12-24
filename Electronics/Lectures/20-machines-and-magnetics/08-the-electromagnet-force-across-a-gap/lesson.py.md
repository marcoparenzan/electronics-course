# 20.8 The electromagnet: force across a gap

**Question.** A relay, a solenoid valve and a door latch all pull a piece of iron across a gap with a coil. Why does a relay need several times more current to pull in than to stay closed, why does the force rise so sharply as the gap closes, and how does the coil's inductance change between open and closed?

**You need:** [lesson 20.1](../01-a-core-and-its-saturation/lesson.m.md) (the magnetic circuit) and [lesson 20.3](../03-designing-an-inductor-with-an-air-gap/lesson.m.md) (the air gap). **You get:** the flux density and the force against the gap, the pull-in and drop-out currents and voltages for a given spring, and the inductance open and closed.

## The circuit

A coil of $N$ turns on an iron yoke drives flux through an armature across an air gap $g$. The iron is taken as perfect (no reluctance, no saturation below 1.5 T), so all the magnetomotive force $NI$ falls across the gap. A spring holds the armature open; a thin non-magnetic shim keeps a residual gap when it is closed.

| Symbol | Meaning | Value |
|---|---|---|
| coil | turns, resistance | 2000, 100 Ω |
| supply | nominal | 5 V (50 mA) |
| $A$ | pole face area | 1 cm² |
| $g$ | gap open, gap closed (shim) | 1 mm, 0.1 mm |
| spring | force open, force closed | 0.5 N, 0.8 N |

The values are **chosen for the lesson**.

## Equations

With all of $NI$ across the gap, Ampère's law gives

$$B = \frac{\mu_0 N I}{g} \tag{1}$$

The energy in the gap is $\frac{B^2}{2\mu_0}$ per unit volume; moving the armature by $dg$ changes that energy by $\frac{B^2}{2\mu_0}A\,dg$, so the force is

$$F = \frac{B^2 A}{2\mu_0} = \frac{\mu_0 (NI)^2 A}{2 g^2} \tag{2}$$

It goes as the square of the current and the inverse square of the gap. The armature pulls in when $F$ at the open gap exceeds the spring, and drops out when $F$ at the closed gap falls below it:

$$I_{pull} = \frac{g_{open}}{N}\sqrt{\frac{2 F_{open}}{\mu_0 A}}, \qquad I_{drop} = \frac{g_{closed}}{N}\sqrt{\frac{2 F_{closed}}{\mu_0 A}} \tag{3}$$

The inductance is $L = N^2 \mu_0 A/g$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

mu0 = 4*np.pi*1e-7; N = 2000; Rc = 100; A = 1e-4; I = 5/Rc
print('gap (mm)  B (T)    force (N)')
for g in np.array([0.1, 0.2, 0.5, 1, 2])*1e-3:
    B = mu0*N*I/g
    print(f'{g*1e3:<8.1f}  {B:<7.3f}  {B**2*A/(2*mu0):.3f}')
Ip = 1e-3/N*np.sqrt(2*0.5/(mu0*A)); Id = 0.1e-3/N*np.sqrt(2*0.8/(mu0*A))
print(f'pull-in: {Ip*1e3:.1f} mA ({Ip*Rc:.2f} V); drop-out: {Id*1e3:.2f} mA ({Id*Rc:.2f} V); ratio {Ip/Id:.1f}')
print(f'inductance: open {N**2*mu0*A/1e-3:.3f} H, closed {N**2*mu0*A/0.1e-3:.2f} H')
print(f'coil power at 5 V: {5**2/Rc*1e3:.0f} mW; held at twice the drop-out current: {(2*Id)**2*Rc*1e3:.1f} mW')
g = np.linspace(0.1e-3, 2e-3, 300)
plt.figure()
plt.semilogy(g*1e3, mu0*(N*I)**2*A/(2*g**2), color=(0.165, 0.471, 0.839), lw=2)
plt.semilogy(g*1e3, mu0*(N*Ip)**2*A/(2*g**2), color=(0.922, 0.408, 0.204), lw=2)
plt.semilogy(g*1e3, 0.8 - 0.3*(g - 0.1e-3)/0.9e-3, color=(0.55, 0.55, 0.55), lw=2)
plt.xlabel('gap (mm)'); plt.ylabel('force (N)')
plt.title('Electromagnet: force at 50 mA (blue), at pull-in (orange), spring (gray)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
gap (mm)  B (T)    force (N)
0.1       1.257    62.832
0.2       0.628    15.708
0.5       0.251    2.513
1.0       0.126    0.628
2.0       0.063    0.157
pull-in: 44.6 mA (4.46 V); drop-out: 5.64 mA (0.56 V); ratio 7.9
inductance: open 0.503 H, closed 5.03 H
coil power at 5 V: 250 mW; held at twice the drop-out current: 12.7 mW
```

With 50 mA in 2000 turns, the gap flux density goes from 0.063 T at 2 mm to **1.26 T** at 0.1 mm, and the force from 0.157 N to **62.8 N**: a factor of 400 for a gap twenty times smaller. Against a spring of 0.5 N at the open gap the armature pulls in at **44.6 mA (4.46 V)**; against 0.8 N at the closed gap it drops out only at **5.64 mA (0.56 V)**, almost eight times less. The inductance is 0.503 H open and 5.03 H closed. The coil takes 250 mW at 5 V, while twice the drop-out current would hold the armature with 12.7 mW.

## Check

```python
import numpy as np
mu0 = 4*np.pi*1e-7; A = 1e-4; NI = 2000*0.05
F = lambda g: mu0*NI**2*A/(2*g**2)
assert abs(F(0.1e-3) - 62.83) < 0.01 and abs(F(1e-3)/F(2e-3) - 4) < 1e-12, 'force'
Ip = 1e-3/2000*np.sqrt(1/(mu0*A)); Id = 0.1e-3/2000*np.sqrt(1.6/(mu0*A))
assert abs(Ip - 44.6e-3) < 0.1e-3 and abs(Id - 5.64e-3) < 0.01e-3, 'pull-in and drop-out'
assert abs(2000**2*mu0*A/1e-3 - 0.503) < 0.001, 'inductance'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The force of an electromagnet is the magnetic pressure $B^2/2\mu_0$ times the pole area, and across an air gap $B$ is inversely proportional to the gap: the force goes as $1/g^2$. Pulling the armature in from the open position is the hard part; once it is closed the same current gives a force sixty times larger. That is why a relay pulls in at most of its rated voltage but stays closed down to a tenth of it, and why the snap action is so decisive: as the gap closes the force grows faster than the spring. It is also why solenoid valves and contactors are driven with a short full-voltage pulse followed by a PWM "hold" current (an economiser), saving most of the coil's heat. The inductance changes tenfold between open and closed, so the current at switch-on rises fast, then dips as the armature moves: the dip is the signature drivers use to detect that the armature has actually moved.

## Limits

- The iron is taken as perfect; its reluctance adds to the gap's and limits the force at small gaps, and at 1.5–2 T it saturates.
- Fringing at the edges of the gap makes the effective area larger than the pole face at large gaps.
- The coil is taken at its cold resistance; warm copper has 20–30 % more resistance, so less current at the same voltage, which is why pull-in voltages are specified hot.
- The spring is linear and the armature moves without friction; the dynamics (the time to close, the bounce) are not modelled.
- A relay with two gaps in series (yoke and armature) has the magnetomotive force split between them.

## Exercises

1. What force does the coil give at 0.3 mm with 50 mA?
2. What voltage is needed to pull in from a 2 mm gap against 0.5 N?
3. The coil is rewound with half the turns of the same wire. At 5 V, what happens to the force and to the power?

### Solutions

1. $B$ = 0.419 T, $F$ = 6.98 N.
2. $I = \frac{2\,\mathrm{mm}}{2000}\sqrt{\frac{1}{\mu_0\cdot10^{-4}}} = 89.2$ mA, so 8.9 V.
3. Half the wire has half the resistance: the current doubles and $NI$ is unchanged, so the force is the same, but the power doubles to 500 mW.
