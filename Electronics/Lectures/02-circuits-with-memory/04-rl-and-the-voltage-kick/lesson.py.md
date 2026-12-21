# 2.4 RL and the voltage kick

**Question.** A relay coil of 100 mH and 120 Ω works on 12 V. A transistor switches it off. What voltage does the transistor see, and how do we keep it alive?

**You need:** [chapter 2.2](../02-the-inductor/lesson.m.md) (the inductor) and [chapter 2.3](../03-rc-time-constant/lesson.m.md) (exponentials). **You get:** the RL time constant, and why every relay has a diode next to it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply | 12 V |
| $L,\ R$ | the coil and the resistance of its wire | 100 mH, 120 Ω |
| $R_p$ | resistance that the current finds when the switch opens | varies |
| $D$ | diode: lets current through one way only | |
| $i$ | coil current | unknown |

```python
from circuits import schematic

schematic([
    'vsource 0,4 0,0 @left V',
    'wire 0,4 6,4',
    'current 3,4 3,3.5 @left i',
    'inductor 3,3.5 3,2.25 @left L',
    'resistor 3,2.25 3,1 @left R',
    'switch 3,1 3,0',
    'diode 6,1 6,4 D',
    'wire 3,1 6,1',
    'wire 0,0 3,0',
], 'A relay coil with its diode')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### Switching on

With the switch closed, $V = R i + L\,di/dt$, that is

$$\frac{L}{R}\,\frac{di}{dt} + i = \frac{V}{R} \tag{1}$$

This is the equation of chapter 2.3 with other names, so we know the solution at once:

$$i(t) = \frac{V}{R}\left(1 - e^{-t/\tau}\right), \qquad \tau = \frac{L}{R} \tag{2}$$

Note that a **larger** resistance makes the circuit **faster**, the opposite of RC.

### Switching off

The switch opens, but the current cannot jump. It must flow somewhere at the first instant with the same value $I_0 = V/R$. Suppose it finds a path of resistance $R_p$. The coil now drives the loop alone:

$$i(t) = I_0\,e^{-t/\tau_p}, \qquad \tau_p = \frac{L}{R + R_p} \tag{3}$$

and the voltage across the path is

$$v_p(0) = R_p I_0 = V\,\frac{R_p}{R} \tag{4}$$

A large $R_p$, such as an open switch with its air gap, gives a huge voltage. That spark eats contacts and kills transistors.

### The diode

A diode in parallel with the coil, turned so that it blocks the supply, carries nothing while the switch is closed. When the switch opens, the coil current turns into it. An ideal diode has no voltage, so $R_p = 0$: the switch sees only $V$, and the current fades with $\tau = L/R$. The price: the relay releases **slowly**.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

V, L, R = 12, 0.1, 120
I0 = V / R                              # ampere
tau = L / R                             # second
print(f'I0 = {I0:g} A, tau = {tau:.5g} s')

for Rp in [0, 1e3, 100e3, 10e6]:
    print(f'Rp = {Rp:8g} ohm:  switch sees {V + Rp*I0:9.1f} V,  current gone (1%) after {1000*L/(R + Rp)*np.log(100):8.3f} ms')
```

```text
I0 = 0.1 A, tau = 0.00083333 s
Rp =        0 ohm:  switch sees      12.0 V,  current gone (1%) after    3.838 ms
Rp =     1000 ohm:  switch sees     112.0 V,  current gone (1%) after    0.411 ms
Rp =   100000 ohm:  switch sees   10012.0 V,  current gone (1%) after    0.005 ms
Rp =    1e+07 ohm:  switch sees 1000012.0 V,  current gone (1%) after    0.000 ms
```

With nothing to help, an air gap of megohms would mean a million volts: in reality an arc starts first, at a few hundred. A compromise between speed and voltage is to put a resistor, or a Zener diode (chapter 5.5), in series with the diode.

### The whole cycle

Switch on at $t=0$, off at 5 ms, with the diode and with 1 kΩ in series with it.

```python
t = np.linspace(0, 10e-3, 2001)
T = 5e-3
on = I0 * (1 - np.exp(-t / tau))                                # (2)
start = I0 * (1 - np.exp(-T / tau))
slow, fast = on.copy(), on.copy()
after = t > T
slow[after] = start * np.exp(-(t[after] - T) / tau)             # (3), Rp = 0
fast[after] = start * np.exp(-(t[after] - T) * (R + 1e3) / L)   # (3), Rp = 1k

BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
plt.plot(1000 * t, 1000 * slow, color=BLUE, linewidth=2, label='diode alone')
plt.plot(1000 * t, 1000 * fast, color=ORANGE, linewidth=2, label='diode and 1 kohm')
plt.legend()
plt.xlabel('time (ms)'); plt.ylabel('coil current (mA)'); plt.title('Switch on, then off at 5 ms')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

## Check

**First check:** the closed-switch phase with the simulator. **Second: energy.** After switching off, all of $\tfrac12 L I^2$ must end as heat in $R + R_p$. **Third:** the open-switch phase from the initial current, simulated with `ic=`.

```python
from circuits import circuit_tran

sim = circuit_tran(['V1 a 0 step(0,12,0)', 'R1 a b 120', 'L1 b 0 100m'], 1e-6, 5e-3)
i_sim = sim.current['L1']
assert np.max(np.abs(i_sim - I0 * (1 - np.exp(-sim.t / tau)))) < 1e-7, 'switching on'

Rp = 1e3
tk = np.linspace(0, 20 * L / (R + Rp), 20001)
ik = start * np.exp(-tk * (R + Rp) / L)
heat = np.trapz((R + Rp) * ik**2, tk)
assert abs(heat - L * start**2 / 2) < 1e-6 * heat, 'energy'

off = circuit_tran(['L1 a 0 100m ic=0.1', 'R1 a 0 1120'], 1e-7, 1e-3)
i_off = off.current['L1']
assert np.max(np.abs(i_off - 0.1 * np.exp(-off.t * 1120 / L))) < 1e-6, 'switching off'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Without protection, as much voltage as is needed to keep 100 mA flowing: hundreds of volts. With a diode across the coil, 12 V plus the 0.7 V of the diode.

## Limits

- **A real diode has about 0.7 V** across it, which slightly speeds the decay (chapter 5.2).
- **The relay releases when the current falls below some fraction**, not when it reaches zero. Data sheets give release times with and without diode.
- **The inductance changes** when the relay's iron moves, so (3) is an approximation.
- The same circuit with a fast switch and a diode is the heart of switching power supplies (chapter 15.3).

## Exercises

1. A coil of 1 H and 10 Ω is switched to 5 V. When does the current reach 90% of its final value?
2. What $R_p$ limits the switch of our relay to 50 V total?
3. How much energy does the relay coil hold?

### Solutions

```python
print(f'1.  {1000*0.1*np.log(10):.0f} ms')
print(f'2.  {(50 - 12)/0.1:.0f} ohm')
print(f'3.  {1000*0.1*0.1**2/2:.1f} mJ')
```

```text
1.  230 ms
2.  380 ohm
3.  0.5 mJ
```

## Summary

- $i = (V/R)(1 - e^{-tR/L})$: the RL circuit is the dual of RC.
- A coil keeps its current at any cost in voltage.
- A diode gives the current a way out; extra resistance trades voltage for speed.

**Next:** [chapter 2.5](../05-rlc-oscillation-and-damping/lesson.m.md) puts both memories in one circuit, and the response starts to swing.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The relay values are typical, chosen for this lesson.
