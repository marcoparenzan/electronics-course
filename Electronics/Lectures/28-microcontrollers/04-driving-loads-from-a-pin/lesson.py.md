# 28.4 Driving loads from a pin: base resistor, gate drive and the relay

**Question.** A pin gives 20 mA and the load wants more: what current can a pin and a package give, how large is the base resistor that makes a transistor saturate for a 100 mA load, and what does a gate resistor do to a MOSFET (peak current of the pin, switching time, switching loss)? What does the coil of a relay do at the turn-off, and how much does the clamp across it slow the release?

**You need:** [chapter 6.3](../../06-transistors/03-the-transistor-as-a-switch/lesson.m.md) (the transistor as a switch), [chapter 5.5](../../05-diodes/05-zener-clippers-clamps-leds/lesson.m.md) (zener, clamps) and [chapter 2.4](../../02-circuits-with-memory/04-rl-and-the-voltage-kick/lesson.m.md) (RL and the voltage kick). **You get:** the resistance and the limits of a pin, the base resistor for a forced gain, the gate resistor and the switching loss of a MOSFET with and without a driver, and the release time of a relay with a diode and with a diode and a zener.

## The circuit

A pin drives a switch to ground that feeds a relay coil with a freewheeling diode (and, in the second case, a zener in series with it).

| Symbol | Meaning | Value |
|---|---|---|
| $I_{pin}$, $I_{pkg}$ | limit of a pin, of the package | 20 mA, 200 mA |
| $V_{OL}$, $V_{OH}$ | pin at 20 mA | 0.5 V low, 4.2 V high (5 V supply) |
| load, $\beta_{forced}$ | bipolar switch | 100 mA, 10 |
| $C_{iss}$, $Q_g$, $Q_{gd}$ | MOSFET | 1 nF, 10 nC, 3 nC |
| $V_{pl}$ | gate plateau | 3 V |
| relay | coil | 5 V, 71 Ω, 0.3 H, release at 14 mA |

All the values are **chosen for the lesson**; the datasheet of the part gives the real ones.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 5 V',
    'wire 0,8 3,8',
    'inductor 3,8 8,8 L 300 mH',
    'wire 3,8 3,6',
    'wire 8,8 8,6',
    'diode 8,6 3,6',
    'wire 8,8 11,8',
    'switch 11,8 11,3 Q',
    'wire 0,3 11,3',
    'ground 0,3',
], 'A relay coil, its freewheeling diode and the switch')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Pin.** The pin is a source of resistance $R_{OH} = (V_{CC} - V_{OH})/I$ or a sink of $R_{OL} = V_{OL}/I$ at its rated current, and the package has a total limit: $N_{max} = \lfloor I_{pkg}/I_{pin}\rfloor$ pins at full current.

**Base.** For a load $I_C$ and a forced gain $\beta_f$ the base current is $I_B = I_C/\beta_f$ and

$$R_B = \frac{V_{OH} - V_{BE}}{I_B} \tag{1}$$

**Gate.** At the turn-on the pin charges the gate through $R_{pin} + R_g$: the peak current is $V_{CC}/(R_{pin}+R_g)$ and, on the plateau, $I_g = (V_{CC} - V_{pl})/(R_{pin}+R_g)$, so the voltage of the drain moves in $t_{sw} = Q_{gd}/I_g$. The loss of one transition is $\tfrac12 V I t_{sw}$ and, with turn-on and turn-off,

$$P_{sw} = V\,I\,t_{sw}\,f \tag{2}$$

**Relay.** At the turn-off the current $I_0 = V_{CC}/R$ of the coil must go somewhere: the energy $\tfrac12LI_0^2$. With a diode the current decays with $\tau = L/R$; with a clamp of voltage $V_c$ (diode and zener) it is

$$i(t) = \left(I_0 + \frac{V_c}{R}\right)e^{-t/\tau} - \frac{V_c}{R} \tag{3}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

vcc = 5; ipin = 20e-3; ipkg = 200e-3; vol = 0.5; voh = 4.2
print(f'pin: Ron low {vol/ipin:.0f} ohm, Ron high {(vcc-voh)/ipin:.0f} ohm, {int(ipkg/ipin)} pins at full current')

# base resistor
ic = 100e-3; bf = 10; vbe = 0.7; voh2 = 4.6
ib = ic/bf; rb = (voh2 - vbe)/ib
print(f'base: Ib {ib*1e3:.0f} mA, Rb {rb:.0f} ohm, base drive {(voh2-vbe)*ib*1e3:.1f} mW')

# MOSFET gate
rpin = (vcc-voh)/ipin; qg = 10e-9; qgd = 3e-9; vpl = 3; vl = 12; il = 2; f = 100e3
print()
print('Rg (ohm)  peak (mA)  plateau (mA)  t_sw (ns)  Psw (W)')
for rg in (0, 100, 250, 470):
    pk = vcc/(rpin+rg); ig = (vcc-vpl)/(rpin+rg); tsw = qgd/ig
    print(f'{rg:8.0f}  {pk*1e3:9.1f}  {ig*1e3:12.1f}  {tsw*1e9:9.0f}  {vl*il*tsw*f:7.2f}')
rgmin = vcc/ipin - rpin
print(f'minimum Rg for a peak of {ipin*1e3:.0f} mA: {rgmin:.0f} ohm')
tdrv = qgd/1
print(f'with a 1 A driver: t_sw {tdrv*1e9:.0f} ns, Psw {vl*il*tdrv*f:.3f} W; average gate current {qg*f*1e3:.1f} mA')

# relay
r = 71; L = 0.3; irel = 14e-3; vc = 12.7
i0 = vcc/r; tau = L/r
t1 = tau*np.log(i0/irel)
t2 = tau*np.log((i0+vc/r)/(irel+vc/r))
print(f'relay: I0 {i0*1e3:.1f} mA, energy {0.5*L*i0**2*1e3:.2f} mJ, tau {tau*1e3:.2f} ms')
print(f'release: diode {t1*1e3:.2f} ms, diode + zener {t2*1e3:.2f} ms')
t = np.linspace(0, 10e-3, 200)
i1 = i0*np.exp(-t/tau)*1e3
i2 = np.maximum(((i0+vc/r)*np.exp(-t/tau) - vc/r)*1e3, 0)
plt.figure()
plt.plot(t*1e3, i1, color=(0.165, 0.471, 0.839), lw=2)
plt.plot(t*1e3, i2, color=(0.922, 0.408, 0.204), lw=2)
plt.plot(t*1e3, irel*1e3*np.ones_like(t), color=(0.55, 0.55, 0.55))
plt.xlabel('time after the turn-off (ms)'); plt.ylabel('coil current (mA)')
plt.title('Release of the relay: diode and diode + zener')
plt.show()
```

![Figure 2](lesson.py_images/cell-003-1.png)

```text
pin: Ron low 25 ohm, Ron high 40 ohm, 10 pins at full current
base: Ib 10 mA, Rb 390 ohm, base drive 39.0 mW

Rg (ohm)  peak (mA)  plateau (mA)  t_sw (ns)  Psw (W)
       0      125.0          50.0         60     0.14
     100       35.7          14.3        210     0.50
     250       17.2           6.9        435     1.04
     470        9.8           3.9        765     1.84
minimum Rg for a peak of 20 mA: 210 ohm
with a 1 A driver: t_sw 3 ns, Psw 0.007 W; average gate current 1.0 mA
relay: I0 70.4 mA, energy 0.74 mJ, tau 4.23 ms
release: diode 6.83 ms, diode + zener 1.08 ms
```

At full current a pin is 25 Ω to ground and 40 Ω to the supply, and the package of 200 mA allows **10** pins. A load of 100 mA with a forced gain of 10 needs 10 mA of base: **390 Ω** and 39 mW from the pin. For the MOSFET the peak at the turn-on is 125 mA with no gate resistor (six times the limit of the pin) and 17.2 mA with 250 Ω; the minimum is **210 Ω**. With 250 Ω the voltage of the drain takes 435 ns and a load of 12 V, 2 A at 100 kHz dissipates **1.04 W** in the switching alone, against 0.007 W with a driver of 1 A (3 ns); the average gate current is only 1.0 mA. The coil of the relay holds 0.74 mJ at 70.4 mA, and with the diode it releases (14 mA) in **6.83 ms**, with the diode and a zener (clamp 12.7 V) in **1.08 ms**.

## Check

```python
assert abs(vol/ipin - 25) < 1e-9 and abs(rpin - 40) < 1e-9 and int(ipkg/ipin) == 10, 'pin'
assert abs(ib - 10e-3) < 1e-12 and abs(rb - 390) < 1e-6, 'base'
assert abs(vcc/(rpin+250)*1e3 - 17.2) < 0.05 and abs(vcc/(rpin+0)*1e3 - 125) < 1e-9 and abs(rgmin - 210) < 1e-9, 'peak and Rg'
assert abs(vl*il*(qgd/((vcc-vpl)/(rpin+250)))*f - 1.04) < 0.005 and abs(vl*il*tdrv*f - 0.0072) < 1e-4 and abs(qg*f - 1e-3) < 1e-12, 'switching loss'
assert abs(i0*1e3 - 70.4) < 0.05 and abs(0.5*L*i0**2*1e3 - 0.74) < 0.005 and abs(t1*1e3 - 6.83) < 0.01 and abs(t2*1e3 - 1.08) < 0.01, 'relay'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A pin is a weak, resistive source (tens of ohms, 20 mA, and a package budget), so every larger load goes through a switch driven by the pin: a base resistor sets the base current at the forced gain (equation 1), and a MOSFET needs a gate resistor so that the *peak* of the charge of the gate stays inside the pin's limit. That resistor makes the transition slow, and the loss of equation (2) grows with it: above a few kilohertz or a few watts the pin is replaced by a gate driver. An inductive load needs a path for its current at the turn-off; a diode gives it, but the coil then releases late (6.8 ms against 1.1 ms with the zener in series), and a faster release costs a higher voltage on the switch (12.7 V plus the supply).

## Limits

- The peak current of the gate is that of a resistor charging a capacitor; the real $C_{iss}$ varies with the drain voltage, and the plateau time is an estimate from $Q_{gd}$.
- The loss formula takes the current and the voltage of the load as constant in the transition and leaves out the reverse recovery of the diode and the energy of $C_{oss}$.
- The coil is a constant inductance; a real relay has an inductance that depends on the position of the armature, and the contact opens at a current different from the nominal one.
- The voltages at the pin (4.2 V, 4.6 V, 0.5 V) are assumptions; at a different current they differ, and the datasheet gives them in a graph.
- A zener across the transistor must withstand the energy and be sized to the rating of the switch; the 12.7 V here is not a design.

## Exercises

1. How many LEDs of 10 mA can a package of 200 mA drive if 40 mA go to the other pins?
2. What base resistor drives 200 mA at a forced gain of 20 with $V_{OH}$ = 4.6 V?
3. What is the release time of the relay with a clamp of 30 V?

### Solutions

1. $(200 - 40)/10 = 16$ LEDs.
2. $I_B = 10$ mA, so $R_B = (4.6 - 0.7)/10\,\mathrm{mA} = 390$ Ω.
3. $\tau\ln\!\big((I_0 + 30/71)/(0.014 + 30/71)\big) = 4.23\,\mathrm{ms}\cdot\ln(0.4930/0.4365) = 0.51$ ms.
