# 22.4 Grounds and returns

**Question.** A 2 A power stage, a 0.5 A motor driver and a sensor of 10 mA with 100 mV full scale share one return conductor of 10 mΩ per section. How much does the sensor see of the other two? Why is a "ground" never at zero volt, and how does a second connection to ground, through the shield of a cable, bring a hum of 50 Hz in the signal?

**You need:** [chapter 22.2](../02-wires-gauge-resistance-and-ampacity/lesson.m.md), [chapter 19.4](../../19-lines-coupling-and-decoupling/04-coupling-between-circuits/lesson.m.md) and [chapter 19.5](../../19-lines-coupling-and-decoupling/05-decoupling-and-ground-bounce/lesson.m.md). **You get:** the potential of every point of a return conductor shared by several loads (common-impedance coupling), the star connection that removes it, the current of a ground loop and the hum it makes, the rejection of a differential input and of an isolator, and the magnetic pickup $2\pi f B A$ of a loop and what twisting does to it.

## The circuit

A supply with three loads whose currents return in one conductor; and, separately, two instruments tied to the mains ground whose cable shield closes a loop.

| Symbol | Meaning | Value |
|---|---|---|
| $I_1, I_2, I_3$ | power stage, motor driver, sensor | 2 A, 0.5 A, 10 mA |
| $R$ | resistance of each section of the return | 10 mΩ |
| $V_g$ | difference of potential between the two mains grounds | 50 mV at 50 Hz |
| $R_s$, $R_e$ | shield of the cable, earth path of the loop | 0.1 Ω, 0.4 Ω |
| CMRR | differential input | 80 dB |
| $B$, $A$ | field of a mains wire at 50 Hz, area of the loop | 1 µT, 0.05 m² |
| twists | half-twists of a pair, 0.5 m long | 20 |

The sections, the voltage between grounds, the field and the number of twists are **chosen for the lesson** (a bench with long leads); they are of the order of real ones and vary much from one place to another.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,7 V',
    'wire 0,7 9,7',
    'resistor 3,7 3,3 power',
    'resistor 6,7 6,3 motor',
    'resistor 9,7 9,3 sensor',
    'resistor 0,3 3,3 R1',
    'resistor 3,3 6,3 R2',
    'resistor 6,3 9,3 R3',
    'ground 0,3',
], 'The return is shared: every load sees the drop of the others')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Shared return (daisy chain).** If section $k$ is the $k$-th from the supply and the loads sit at its ends, the section $k$ carries the sum of the currents of all the loads beyond it, and the potential of the node $k$ above the supply ground is

$$V_k = R\sum_{m=1}^{k}\ \sum_{j\ge m} I_j \tag{1}$$

The loads at the far end see the largest shift, and the shift contains the **currents of the others**.

**Star.** If every load has its own return to a single point (the supply), the potential of a load is only its own current by its own conductor:

$$V_k = R\,I_k \tag{2}$$

**Ground loop.** A cable whose shield is tied to ground at both ends closes a loop with the earth. A difference of potential $V_g$ between the two grounds drives

$$I_{loop} = \frac{V_g}{R_s + R_e},\qquad V_{hum} = I_{loop}R_s \tag{3}$$

in the shield; if the shield is also the signal return, that voltage is added to the signal. A differential input divides it by the CMRR; an isolator (transformer or optocoupler) opens the loop.

**Magnetic pickup.** A loop of area $A$ in a field $B$ of frequency $f$ has an electromotive force

$$\mathcal{E} = 2\pi f\,B\,A \tag{4}$$

Twisting the pair cancels the flux of adjacent half-twists: the residual is that of **one** half-twist, $1/N$ of the area.

## Compute

The potential of the sensor in the three arrangements; the hum from the loop; the pickup of the loop.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
R = 0.01
daisy = lambda I: R*np.cumsum(np.cumsum(np.asarray(I)[::-1])[::-1])
Ilast = [2, 0.5, 0.01]; Ifirst = [0.01, 0.5, 2]
Vlast = daisy(Ilast); Vfirst = daisy(Ifirst); Vstar = R*np.array(Ilast)
print(f'sensor last in the chain: nodes {1e3*Vlast[0]:.1f} {1e3*Vlast[1]:.1f} {1e3*Vlast[2]:.1f} mV -> sensor sees {1e3*Vlast[2]:.1f} mV ({100*Vlast[2]/0.1:.0f} % of 100 mV)')
print(f'sensor first in the chain: sensor sees {1e3*Vfirst[0]:.1f} mV ({100*Vfirst[0]/0.1:.0f} %)')
print(f'star: nodes {1e3*Vstar[0]:.1f} {1e3*Vstar[1]:.1f} {1e3*Vstar[2]:.2f} mV -> sensor sees {1e3*Vstar[2]:.2f} mV ({100*Vstar[2]/0.1:.1f} %)')
Vg, Rs, Re, cmrr = 0.05, 0.1, 0.4, 1e4
Iloop = Vg/(Rs + Re); Vhum = Iloop*Rs
print(f'ground loop: {1e3*Iloop:.0f} mA in the shield; hum {1e3*Vhum:.1f} mV on the signal ({100*Vhum/0.1:.0f} % of full scale); with a differential input {1e6*Vhum/cmrr:.2f} uV; with an isolator 0')
B, A, N = 1e-6, 0.05, 20
emf = lambda f, A: 2*np.pi*f*B*A
print(f'pickup at 50 Hz: untwisted {1e6*emf(50, A):.2f} uV, twisted {1e6*emf(50, A/N):.3f} uV; at 1 kHz: untwisted {1e6*emf(1000, A):.0f} uV, twisted {1e6*emf(1000, A/N):.1f} uV')
Ar = np.logspace(-4, 0, 50)
plt.figure()
plt.loglog(Ar, 1e6*emf(1000, Ar), color=ORANGE, linewidth=2)
plt.loglog(Ar, 1e6*emf(50, Ar), color=BLUE, linewidth=2)
plt.loglog(Ar, 1e6*emf(50, Ar/N), color=GRAY, linewidth=1.5)
plt.xlabel('area of the loop (m^2)'); plt.ylabel('voltage picked up (uV)'); plt.title('A loop picks up as much as its area: small loops, twisted pairs'); plt.legend(['1 kHz', '50 Hz', '50 Hz, twisted'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
sensor last in the chain: nodes 25.1 30.2 30.3 mV -> sensor sees 30.3 mV (30 % of 100 mV)
sensor first in the chain: sensor sees 25.1 mV (25 %)
star: nodes 20.0 5.0 0.10 mV -> sensor sees 0.10 mV (0.1 %)
ground loop: 100 mA in the shield; hum 10.0 mV on the signal (10 % of full scale); with a differential input 1.00 uV; with an isolator 0
pickup at 50 Hz: untwisted 15.71 uV, twisted 0.785 uV; at 1 kHz: untwisted 314 uV, twisted 15.7 uV
```

With the sensor at the end of the chain the three loads share the return and the sensor finds itself 30.3 mV above the supply ground, 30 % of its full scale, almost all of it caused by the two other loads (the sensor alone would give 0.1 mV). Put first in the chain it still sees 25.1 mV, because the first section carries everyone's current. With the star, each return carries its own current only and the sensor sees 0.1 mV, 0.1 %, 300 times less. The ground loop of 100 mA in the shield puts 10 mV (10 % of full scale) on a signal that uses the shield as return; a differential input with 80 dB of rejection cuts it to 1 µV, an isolator to zero. The loop of 0.05 m² picks up 15.7 µV from 1 µT at 50 Hz, 314 µV at 1 kHz; the twisted pair, with 20 half-twists, one twentieth of that.

## Check

```python
assert abs(1e3*Vlast[2] - 30.3) < 0.05 and abs(1e3*Vfirst[0] - 25.1) < 0.05 and abs(1e3*Vstar[2] - 0.1) < 1e-6, 'potentials'
assert Vstar[2] < Vlast[2]/250 and Vfirst[0] < Vlast[2], 'star is much better, first better than last'
assert abs(Iloop - 0.1) < 1e-12 and abs(Vhum - 0.01) < 1e-12, 'ground loop'
assert abs(1e6*emf(50, A) - 15.708) < 0.01 and abs(emf(1000, A)/emf(50, A) - 20) < 1e-9 and abs(emf(50, A/N)*N/emf(50, A) - 1) < 1e-12, 'pickup'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A return conductor has a resistance, so its points are at different potentials, and each load sees the current of the others multiplied by the resistance they share: with the sensor last in a chain, 30 % of its full scale comes from the other loads. The cure is geometry, not copper: a star where each load has its own return to one point, power returns away from the signal returns. A second ground connection (a shield tied at both ends) closes a loop in which the difference of potential between two grounds drives a current, and if that current flows in the signal return it becomes hum: 10 mV here. Break the loop (isolation), keep it out of the signal (differential input), or tie the shield at one end. And a loop of any kind picks up the magnetic field in proportion to its area and frequency: keep the area small, twist the pair.

## Limits

- The resistance of the return is taken as pure and constant; above a few kHz the inductance of the section (chapter 19.5) dominates and the shift is $L\,dI/dt$, which a star helps against as well.
- A ground plane (a solid copper layer) has so little resistance and inductance that the star is not needed; it is the usual cure on a printed circuit, and the return of a high frequency current follows the path just under its signal.
- The voltage between two mains grounds depends on the building and on the loads on the circuits; 50 mV is a value chosen for the lesson.
- The magnetic pickup is only one of the ways a loop couples: the electric field (capacitive coupling, chapter 19.4) needs a shield, which is not the same as the twist.
- Safety earthing of the mains is a different function: it must never be removed to cure a hum.

## Exercises

1. Three loads of 1 A, 1 A and 1 A hang at the ends of three sections of 10 mΩ in a chain. Which node is highest, and by how much? And in a star?
2. A ground loop has $V_g = 20$ mV and a total resistance of 0.25 Ω. What is the current, and what voltage is added to a signal whose return has 0.05 Ω?
3. A loop of 0.2 m² is in a field of 5 µT at 50 Hz. What emf, and how much with a twisted pair of 10 half-twists?

### Solutions

1. Sections carry 3 A, 2 A, 1 A: the nodes are 30, 50, 60 mV, the last the highest. In the star every load sees $1\ \mathrm A\cdot 10\ \mathrm{m\Omega} = 10$ mV.
2. $I = 20/250 = 80$ mA; added voltage $0.08\cdot0.05 = 4$ mV.
3. $\mathcal E = 2\pi\cdot50\cdot5\cdot10^{-6}\cdot0.2 = 314$ µV; with 10 half-twists, 31.4 µV.
