# 26.4 Prototyping and its parasitics

**Question.** A circuit that works on paper is wired with jumpers on a breadboard: what do the wires and the contacts add? How much does a jumper of ten centimetres ring when a fast gate drives it, how much series resistor stops it, how much of an edge is picked up by the wire next to it, and how much does the supply of a fast gate bounce when its current comes through the same wire?

**You need:** [chapter 19.5](../../19-lines-coupling-and-decoupling/05-decoupling-and-ground-bounce/lesson.m.md) (decoupling) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md) (RLC oscillation and damping). **You get:** the series RLC of a driver, a wire and a load, with its damping and its overshoot; the crosstalk of an edge into a neighbouring wire of low and of high impedance; the drop of the contacts under current; and the bounce of the supply on a wire of 100 nH.

## The circuit

A driver (a resistance, here a gate), a jumper (an inductance) and the input of the next gate (a capacitance).

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | output resistance of the driver, plus a damping resistor | 25 Ω (+ 0 to 220 Ω) |
| $L$ | jumper of 15 cm, about 1 nH per millimetre | 150 nH |
| $C$ | input of the load, with the strips of the board | 10 pF |
| $C_m$, $C_v$ | mutual capacitance of two parallel jumpers; capacitance of the victim to the ground | 1 pF, 5 pF |
| $t_r$, $V$ | edge of the driver | 5 ns, 5 V |
| $R_c$ | contact of the board | 50 mΩ each, 3 in the path |
| $\Delta I$, $\Delta t$ | switching current of a fast gate | 20 mA in 2 ns |

All the parasitic values are of the order of those of a solderless board, **chosen for the lesson**.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 5 V',
    'wire 0,8 2,8',
    'resistor 2,8 5,8 R 25',
    'inductor 5,8 8,8 L 150 nH',
    'capacitor 8,8 8,3 C 10 pF',
    'wire 0,3 8,3',
    'ground 0,3',
], 'A driver, a jumper and a load: a series RLC')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Series RLC.** The natural frequency and the damping are

$$\omega_0 = \frac{1}{\sqrt{LC}},\qquad \zeta = \frac{R}{2}\sqrt{\frac{C}{L}} \tag{1}$$

and the overshoot of the step is $\exp\!\big(-\pi\zeta/\sqrt{1 - \zeta^2}\big)$ for $\zeta < 1$; the critical resistor is $R = 2\sqrt{L/C}$.

**Crosstalk.** For a ramp of rise time $t_r$ on the aggressor, the victim (a node of resistance $R_v$ to ground, with $C_m$ and $C_v$) rises to

$$V_x = V\,\frac{R_vC_m}{t_r}\left(1 - e^{-t_r/\tau}\right),\qquad \tau = R_v(C_m + C_v) \tag{2}$$

at the end of the ramp: for a low impedance it is $R_vC_m\,dV/dt$, for a high one it tends to the capacitive divider $VC_m/(C_m + C_v)$.

**Contacts and wires.** A current through $n$ contacts of $R_c$ gives $nR_cI$; a change of current through an inductance gives $L\,\Delta I/\Delta t$.

## Compute

The damping and the overshoot, a simulation of the step, the crosstalk, the contacts and the bounce of the supply.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
L, C, Vs = 150e-9, 10e-12, 5
w0 = 1/np.sqrt(L*C); Z0 = np.sqrt(L/C)
print(f'resonance {w0/2/np.pi*1e-6:.0f} MHz (period {2*np.pi/w0*1e9:.2f} ns), characteristic impedance {Z0:.0f} ohm, critical resistor {2*Z0:.0f} ohm')
Rg = [25, 100, 150, 245]
pk = []
for k in range(4):
    zt = Rg[k]/2*np.sqrt(C/L)
    dt, n, i, vc, mx = 1e-11, 8000, 0.0, 0.0, 0.0
    for j in range(n):
        i = i + dt*(Vs - Rg[k]*i - vc)/L
        vc = vc + dt*i/C
        if vc > mx: mx = vc
    pk.append(mx)
    ov = np.exp(-np.pi*zt/np.sqrt(1 - zt**2)) if zt < 1 else 0
    print(f'R = {Rg[k]:3d} ohm: zeta {zt:.2f}, overshoot {100*(mx/Vs - 1):.1f} % (formula {100*ov:.1f} %), peak {mx:.2f} V')
tr, Cm, Cv = 5e-9, 1e-12, 5e-12
for Rv in (1e3, 10e3, 100e3):
    tc = Rv*(Cm + Cv); vx = Vs*Rv*Cm/tr*(1 - np.exp(-tr/tc))
    print(f'victim of {Rv*1e-3:3.0f} kohm: crosstalk {vx:.2f} V (divider limit {Vs*Cm/(Cm + Cv):.2f} V)')
Rc = 0.05
for I in (0.1, 1):
    print(f'{I:.1f} A through 3 contacts: {3*Rc*I*1e3:.0f} mV and {3*Rc*I**2:.2f} W lost')
print(f'supply wire of {100} nH: a gate that switches 20 mA in 2 ns makes a bounce of {100e-9*0.02/2e-9:.2f} V; 8 such gates together {8*100e-9*0.02/2e-9:.1f} V')
t = np.arange(301)*1e-10; y = np.zeros((3, 301))
for q, ix in enumerate((0, 2, 3)):
    R = Rg[ix]; i = 0.0; vc = 0.0
    for j in range(301):
        y[q, j] = vc
        i = i + 1e-10*(Vs - R*i - vc)/L; vc = vc + 1e-10*i/C
plt.figure()
for q, col in enumerate((ORANGE, BLUE, GRAY)): plt.plot(t*1e9, y[q], color=col, linewidth=2)
plt.xlabel('time (ns)'); plt.ylabel('voltage at the load (V)'); plt.title('A 5 V step through a 150 nH jumper into 10 pF'); plt.legend(['25 ohm', '150 ohm', '245 ohm'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
resonance 130 MHz (period 7.70 ns), characteristic impedance 122 ohm, critical resistor 245 ohm
R =  25 ohm: zeta 0.10, overshoot 72.4 % (formula 72.4 %), peak 8.62 V
R = 100 ohm: zeta 0.41, overshoot 24.5 % (formula 24.5 %), peak 6.22 V
R = 150 ohm: zeta 0.61, overshoot 8.7 % (formula 8.8 %), peak 5.43 V
R = 245 ohm: zeta 1.00, overshoot -0.0 % (formula 0.0 %), peak 5.00 V
victim of   1 kohm: crosstalk 0.57 V (divider limit 0.83 V)
victim of  10 kohm: crosstalk 0.80 V (divider limit 0.83 V)
victim of 100 kohm: crosstalk 0.83 V (divider limit 0.83 V)
0.1 A through 3 contacts: 15 mV and 0.00 W lost
1.0 A through 3 contacts: 150 mV and 0.15 W lost
supply wire of 100 nH: a gate that switches 20 mA in 2 ns makes a bounce of 1.00 V; 8 such gates together 8.0 V
```

A jumper of 150 nH into 10 pF resonates at **130 MHz** (period 7.7 ns) with a characteristic impedance of 122 Ω, so the critical series resistor is 245 Ω. A driver of 25 Ω gives ζ = 0.10 and an overshoot of **72.4 %** (a peak of 8.62 V from a 5 V step: the simulation and the formula agree); 100 Ω gives 24.5 %, **150 Ω gives 8.7 % (5.43 V)** and 245 Ω none. Next to it, a second jumper with 1 pF of mutual capacitance picks up 0.57 V from the 5 ns edge if the victim is 1 kΩ, 0.80 V at 10 kΩ and 0.83 V at 100 kΩ, which is the capacitive divider $5\cdot1/6$ and cannot be exceeded. Three contacts of 50 mΩ cost 15 mV at 0.1 A and **150 mV (0.15 W) at 1 A**. A supply wire of 100 nH makes a bounce of **1.00 V** when a gate switches 20 mA in 2 ns, and 8.0 V if eight gates do it together.

## Check

```python
assert abs(w0/2/np.pi*1e-6 - 130) < 1 and abs(Z0 - 122.5) < 0.1 and abs(2*Z0 - 245) < 0.2, 'resonance and critical resistor'
assert abs(pk[0] - 8.62) < 0.05 and abs(100*(pk[2]/Vs - 1) - 8.7) < 0.2 and pk[3] < 5.01, 'overshoot'
assert abs(Vs*1e3*1e-12/tr*(1 - np.exp(-tr/(1e3*6e-12))) - 0.57) < 0.01 and abs(Vs*Cm/(Cm + Cv) - 0.833) < 1e-3, 'crosstalk'
assert abs(3*Rc*1*1e3 - 150) < 1e-9 and abs(100e-9*0.02/2e-9 - 1) < 1e-12, 'contacts and bounce'
assert y[0].max() > 8 and y[2].max() < 5.05, 'simulated step'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A wire is an inductance of about 1 nH per millimetre and a strip of the board a few picofarads, and together with the output resistance of a fast gate they make a series RLC that rings at 130 MHz: **72 % overshoot with 25 Ω**, the cure being a series resistor of 100 to 150 Ω (damping ζ near 0.6; critical at 245 Ω), which slows the edge a little and removes the spike. Two parallel jumpers couple by a picofarad: the neighbour sees up to 0.8 V of a 5 V edge, a pulse that a counter or a clock input counts. The contacts of a board are tens of milliohms and not for amperes, and a supply wire of 100 nH bounces by a volt when a single gate switches: the capacitor of decoupling goes at the pins of the chip, with the shortest wires (chapter 19.5), and the ground is a plane or a short thick wire, not a chain.

## Limits

- The jumper is treated as a lump (L and C): when the wire is longer than a tenth of the length of the edge in the wire (about 3 cm for a 1 ns edge), it is a transmission line and the problem is that of chapter 19.2.
- A gate has a non-linear output (it saturates and has a current limit), so the real peak of the first example is lower than the linear 8.6 V and the diodes of the input clamp it; the ringing it makes is real, the amplitude is not.
- The coupling values are of the order of magnitude of a board; a real layout also has a mutual inductance (a crosstalk with the opposite sign) and a common ground impedance.
- The contact resistance changes with age, with oxidation and with the thickness of the lead; it can be several ohms in a worn board.
- A solderless breadboard is not the place for circuits above a few tens of MHz, for precise analogue circuits at a nanoampere, or for high currents or voltages; the next step is a perfboard or a board with a ground plane (chapter 26.6).

## Exercises

1. What series resistor gives ζ = 0.7 for 150 nH and 10 pF?
2. With 2 pF of mutual capacitance, 5 pF of victim, 10 kΩ and an edge of 2 ns at 3.3 V, what is the crosstalk?
3. How many nH may a supply wire have for a bounce of 0.2 V with 20 mA in 2 ns?

### Solutions

1. $R = 2\zeta\sqrt{L/C} = 1.4\cdot122.5 = 171$ Ω.
2. $\tau = 10^4\cdot7\cdot10^{-12} = 70$ ns and $V_x = 3.3\cdot10^4\cdot2\cdot10^{-12}/(2\cdot10^{-9})\,(1 - e^{-2/70}) = 33\cdot0.0282 = 0.93$ V; the divider limit is $3.3\cdot2/7 = 0.94$ V.
3. $L = 0.2\cdot2\cdot10^{-9}/0.02 = 20$ nH.
