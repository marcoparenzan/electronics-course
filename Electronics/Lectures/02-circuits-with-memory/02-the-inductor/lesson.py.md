# 2.2 The inductor

**Question.** An ignition coil of 5 mH carries 4 A. A switch cuts the current in 10 µs. What voltage appears?

**You need:** [chapter 2.1](../01-the-capacitor/lesson.m.md) (derivative, integral, stored energy). **You get:** the second component with a memory, and the symmetry that links it to the first.

## The circuit

| Symbol | Meaning | Unit |
|---|---|---|
| $\Phi$ | magnetic flux through one turn | weber, Wb = V s |
| $N$ | number of turns | |
| $L$ | inductance | henry, H = V s/A |
| $i,\ v$ | current into the + end, voltage | A, V |
| $A,\ \ell$ | section and length of the coil | m², m |
| $\mu_0,\ \mu_r$ | permeability of vacuum, factor of the core | H/m, none |

```python
from circuits import schematic

schematic([
    'battery 0,3 0,0 @left E',
    'switch 0,3 2,3',
    'current 2,3 4,3 i',
    'inductor 4,3 4,0 L',
    'wire 4,0 0,0',
    'voltage 5.4,2.6 5.4,0.4 v',
], 'A battery, a switch and a coil')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### Flux and voltage

A current makes a magnetic field around it. A coil concentrates it: the flux $\Phi$ through each turn is proportional to the current. Faraday found that a **change** of flux produces a voltage in every turn:

$$v = N\,\frac{d\Phi}{dt} \tag{1}$$

With $N\Phi = L\,i$, where $L$ depends only on shape and core:

$$v = L\,\frac{di}{dt} \tag{2}$$

This is the law of the inductor:

- a constant current gives no voltage: for DC an inductor is a wire;
- the current cannot jump, because a jump would need an infinite voltage.

For a long coil the flux is $\mu_0 \mu_r N i A / \ell$, so

$$L = \mu_0\,\mu_r\,\frac{N^2 A}{\ell} \tag{3}$$

Twice the turns give four times the inductance.

### Integral and energy

$$i(t) = i(0) + \frac1L \int_0^t v\,d\tau \tag{4}$$

The power is $p = v i = L\,i\,di/dt$, and as for the capacitor, adding the thin strips gives

$$w = \tfrac12\,L\,i^2 \tag{5}$$

The energy is in the magnetic field.

### Duality

| Capacitor | Inductor |
|---|---|
| $i = C\,dv/dt$ | $v = L\,di/dt$ |
| stores $\tfrac12 C v^2$ | stores $\tfrac12 L i^2$ |
| $v$ cannot jump | $i$ cannot jump |
| open for DC | short for DC |
| parallel: capacitances add | series: inductances add |

Exchange $v$ with $i$, $C$ with $L$, series with parallel: every statement stays true. We shall get results for free this way.

## Compute

The switch cuts 4 A in 10 µs. If the current falls in a straight line, (2) gives:

```python
import numpy as np
import matplotlib.pyplot as plt

L, I, T = 5e-3, 4, 10e-6
v = L * I / T                   # (2), volt
w = L * I**2 / 2                # (5), joule
print(f'v = {v:g} V, w = {w:g} J')
```

```text
v = 2000 V, w = 0.04 J
```

2000 V from a 12 V battery. This is how a petrol engine makes its spark (a second winding multiplies it further, chapter 3.9).

The sign: the current falls, so $v$ is negative. The coil pushes to keep the current going.

### Current into a coil

Close the switch on an ideal coil: the voltage is constant and (4) gives a ramp.

```python
from scipy.integrate import cumulative_trapezoid

E = 12
t = np.linspace(0, 3e-3, 601)
i = cumulative_trapezoid(E * np.ones(len(t)), t, initial=0) / L         # (4)

plt.figure()
plt.plot(1000 * t, i, color=(0.165, 0.471, 0.839), linewidth=2)
plt.xlabel('time (ms)'); plt.ylabel('current (A)'); plt.title('12 V on an ideal 5 mH coil')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

The ramp never stops. A real coil has the resistance of its wire, which sets a limit (chapter 2.4).

## Check

**First check:** (3) has the right units and size. A coil of 100 turns, 1 cm in diameter and 3 cm long, in air. **Second:** the ramp against $Et/L$. **Third:** the energy delivered by the battery equals (5).

```python
mu0 = 4 * np.pi * 1e-7
L_coil = mu0 * 100**2 * (np.pi * 0.005**2) / 0.03                       # (3), henry
print(f'L_coil = {L_coil:.5g} H')

assert np.max(np.abs(i - E * t / L)) < 1e-9, 'the ramp'
energy = np.trapz(E * i, t)
assert abs(energy - L * i[-1]**2 / 2) < 1e-6 * energy, 'energy'
print('all checks passed')
```

```text
L_coil = 3.2899e-05 H
all checks passed
```

About 33 µH. For millihenries we need many turns or a core of iron or ferrite, with $\mu_r$ of thousands.

### Answer

2000 V, and 40 mJ of energy that must go somewhere: here into the spark.

## Limits

- **A real coil has resistance**, often a large fraction of an ohm per millihenry in small parts, and capacitance between its turns (chapter 3.8).
- **A core saturates.** Above a certain current the iron cannot take more flux, $L$ falls, and the current rises much faster than (2) says.
- **Formula (3) is for long coils.** For short ones the field escapes and $L$ is smaller.
- **Opening a coil without a path for its current destroys switches.** Chapter 2.4 gives the remedy.

## Exercises

1. How long must 12 V act on 100 µH to reach 2 A?
2. Two coils of 1 mH and 3 mH, far from each other, are connected in parallel. What is the total?
3. At what current does a 10 mH coil store as much energy as 1000 µF at 10 V?

### Solutions

```python
print(f'1.  {1e6*100e-6*2/12:.1f} us')
print(f'2.  {1e3/(1/1e-3 + 1/3e-3):.2f} mH')
print(f'3.  {np.sqrt(1000e-6*10**2/10e-3):.2f} A')
```

```text
1.  16.7 us
2.  0.75 mH
3.  3.16 A
```

## Summary

- $v = L\,di/dt$: the voltage follows the slope of the current.
- The current is the integral of the voltage: it cannot jump.
- Stored energy $\tfrac12 L i^2$. Capacitor and inductor are dual.

**Next:** [chapter 2.3](../03-rc-time-constant/lesson.m.md) puts a resistor next to the capacitor, and time appears in the answer.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The ignition values are round numbers chosen for this lesson.
