# 26.1 Electrical safety and the body

**Question.** How much current does the body carry at 12 V, at 50 V and at 230 V, dry and wet? For how long can that current last before it is dangerous? What do a fuse, an earth electrode and a residual-current device add, and how long does a capacitor bank stay dangerous after the power is off?

**You need:** [chapter 22.4](../../22-components-and-wiring/04-grounds-and-returns/lesson.m.md) (grounds and returns) and [chapter 22.8](../../22-components-and-wiring/08-fuses-and-breakers/lesson.m.md) (fuses and breakers). **You get:** a model of the body as a resistor, the time a current can last, the touch voltage of a faulty appliance with and without protection, and the bleeder resistor of a charged capacitor.

## The circuit

A source and the body in series: two contacts of skin and the inside of the body.

| Symbol | Meaning | Value |
|---|---|---|
| $R_b$ | body between hand and hand | dry 100 kΩ, damp 10 kΩ, wet 2 kΩ |
| $I(t)$ | current that risks fibrillation for a time $t$ | $116\ \mathrm{mA}/\sqrt{t}$ ($t$ in s) |
| $I_{\Delta n}$, $t_\Delta$ | residual-current device | 30 mA, 40 ms |
| $R_E$ | earth electrode of a house (TT system) | 20 Ω |
| $R_N$ | earth of the supply | 10 Ω |
| $R_{loop}$ | fault loop in a TN system | 0.8 Ω, of which 0.4 Ω in the protective wire |
| breaker | B16: trips within 0.1 s above | 80 A |
| $C$, $V_0$ | capacitor bank | 1000 µF, 400 V |

The resistances of the body are orders of magnitude, **chosen for the lesson** (they vary by a factor of ten with the contact, the area and the frequency); the time law is the one of Dalziel's tests.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 230 V',
    'wire 0,8 4,8',
    'resistor 4,8 4,3 Rbody 2 kohm',
    'wire 0,3 4,3',
    'ground 0,3',
], 'The body as a resistor in the circuit')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Current.** $I = V/R_b$: the current is set by the *resistance*, not by the voltage alone, and the resistance falls when the skin is wet.

**Time.** A current $I$ is dangerous after the time

$$t_{safe} = \left(\frac{116\ \mathrm{mA}}{I}\right)^2 \tag{1}$$

(the heart tolerates a large current for a short time, and a small one for longer). Above about 10 mA the muscles of the hand do not let go, so the exposure is not stopped by the person.

**Touch voltage.** A live wire touching an earthed case sends a current through the fault loop; the voltage on the case is that current times the resistance of the earth path of the case:

$$V_{touch} = I_f\,R_{PE},\qquad I_f = \frac{V}{R_{loop}} \tag{2}$$

**Capacitor.** The energy is $\tfrac12CV_0^2$; a bleeder resistor $R$ brings the voltage to $V_1$ in $t = RC\ln(V_0/V_1)$.

## Compute

The current of each case, the time it may last, the touch voltage with a TT and a TN system, and the bleeder of the capacitor.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
tsafe = lambda I: (0.116/I)**2
Rb = [100e3, 10e3, 2e3]; nm = ['dry', 'damp', 'wet']
for V in (12, 50, 230):
    for k in range(3):
        I = V/Rb[k]
        print(f'{V:3d} V, {nm[k]:<4} skin ({Rb[k]*1e-3:3.0f} kohm): {I*1e3:7.2f} mA, may last {tsafe(I):9.2f} s')
Vn, RE, RN = 230, 20, 10
If = Vn/(RE + RN); Vt = If*RE
print(f'TT, fault to the case: {If:.2f} A, case at {Vt:.0f} V; the breaker (80 A) does not trip; a wet hand (2 kohm) carries {Vt/2e3*1e3:.1f} mA, safe for {tsafe(Vt/2e3):.2f} s; with the 30 mA device the fault lasts 0.04 s')
Rl, Rpe = 0.8, 0.4; If2 = Vn/Rl; Vt2 = If2*Rpe
print(f'TN, fault to the case: {If2:.1f} A (above 80 A: trips in 0.1 s), case at {Vt2:.0f} V; a wet hand carries {Vt2/2e3*1e3:.1f} mA, safe for {tsafe(Vt2/2e3):.2f} s')
print(f'margin of the 30 mA device on a wet hand at 230 V: safe time {tsafe(230/2e3):.2f} s against a trip in 0.04 s = x{tsafe(230/2e3)/0.04:.0f}')
C, V0 = 1e-3, 400; E = 0.5*C*V0**2
print(f'capacitor: {E:.0f} J, {V0/2e3*1e3:.0f} mA at the start through 2 kohm (time constant {2e3*C:.1f} s)')
Rbl = 60/(C*np.log(V0/50))
print(f'bleeder to reach 50 V in 60 s: {Rbl*1e-3:.1f} kohm (use 27 kohm: {27e3*C*np.log(V0/50):.1f} s), dissipation at 400 V: {V0**2/27e3:.2f} W')
I = np.logspace(-3, 0, 60)
plt.figure()
plt.loglog(I*1e3, tsafe(I), color=BLUE, linewidth=2)
Ir = np.logspace(np.log10(0.03), 0, 20)
plt.loglog(Ir*1e3, 0.04 + 0*Ir, color=ORANGE, linewidth=2)
plt.xlabel('body current (mA)'); plt.ylabel('time (s)'); plt.title('How long a current may last, and the trip time of a 30 mA device'); plt.legend(['time before the danger of fibrillation', 'device 30 mA, 40 ms'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
 12 V, dry  skin (100 kohm):    0.12 mA, may last 934444.44 s
 12 V, damp skin ( 10 kohm):    1.20 mA, may last   9344.44 s
 12 V, wet  skin (  2 kohm):    6.00 mA, may last    373.78 s
 50 V, dry  skin (100 kohm):    0.50 mA, may last  53824.00 s
 50 V, damp skin ( 10 kohm):    5.00 mA, may last    538.24 s
 50 V, wet  skin (  2 kohm):   25.00 mA, may last     21.53 s
230 V, dry  skin (100 kohm):    2.30 mA, may last   2543.67 s
230 V, damp skin ( 10 kohm):   23.00 mA, may last     25.44 s
230 V, wet  skin (  2 kohm):  115.00 mA, may last      1.02 s
TT, fault to the case: 7.67 A, case at 153 V; the breaker (80 A) does not trip; a wet hand (2 kohm) carries 76.7 mA, safe for 2.29 s; with the 30 mA device the fault lasts 0.04 s
TN, fault to the case: 287.5 A (above 80 A: trips in 0.1 s), case at 115 V; a wet hand carries 57.5 mA, safe for 4.07 s
margin of the 30 mA device on a wet hand at 230 V: safe time 1.02 s against a trip in 0.04 s = x25
capacitor: 80 J, 200 mA at the start through 2 kohm (time constant 2.0 s)
bleeder to reach 50 V in 60 s: 28.9 kohm (use 27 kohm: 56.1 s), dissipation at 400 V: 5.93 W
```

At 12 V the body carries 0.12 mA dry and 6 mA wet; at 50 V, 0.5 to 25 mA; at 230 V, **2.3 mA dry, 23 mA damp and 115 mA wet**. The time law gives 1.02 s for 115 mA and 25 s for 23 mA (below some milliamperes the formula only says "not dangerous in time": it is not a statement about comfort, and the muscles do not let go above about 10 mA). In a TT installation a fault to the case sends 7.67 A through the two earths, the case sits at **153 V** and the breaker, which needs 80 A, never trips: a wet hand carries 76.7 mA and may last 2.29 s, but the fault stays. A residual-current device of 30 mA sees 7.67 A of imbalance and opens in 0.04 s, a factor **25** shorter than the danger for the worst wet contact at 230 V. In a TN installation the fault current is 287.5 A, the breaker opens within 0.1 s and the case has 115 V for that time (a wet hand: 57.5 mA, safe for 4.07 s). The capacitor bank holds 80 J and gives 200 mA through 2 kΩ (time constant 2.0 s); a bleeder of 27 kΩ brings it to 50 V in **56.1 s** and dissipates 5.93 W at 400 V.

## Check

```python
assert abs(230/Rb[2]*1e3 - 115) < 1e-9 and abs(tsafe(0.115) - 1.017) < 0.005 and abs(tsafe(0.023) - 25.44) < 0.05, 'currents and times'
assert abs(If - 7.667) < 0.01 and abs(Vt - 153.3) < 0.1 and abs(If2 - 287.5) < 1e-9 and If2 > 80 and If < 80, 'TT and TN faults'
assert abs(tsafe(Vt/2e3) - 2.29) < 0.01 and abs(tsafe(Vt2/2e3) - 4.07) < 0.01, 'times with the touch voltage'
assert abs(tsafe(0.115)/0.04 - 25.4) < 0.1 and abs(E - 80) < 1e-9, 'device margin and energy'
assert abs(Rbl - 28.86e3) < 20 and abs(27e3*C*np.log(V0/50) - 56.1) < 0.05 and abs(V0**2/27e3 - 5.93) < 0.01, 'bleeder'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The body is a resistor of 100 kΩ dry and a few kΩ wet, so the same 230 V gives 2 mA or 115 mA: the dangerous case is the wet one and the current has to be stopped in a time, not just limited. A breaker protects the wire, not the person: in a TT installation a fault to the case leaves 153 V on it and the breaker never trips; a residual-current device of 30 mA does, in 40 ms, a margin of 25 against the worst wet contact; in a TN installation the fault current is large enough that the breaker itself opens within a tenth of a second. The energy of a capacitor stays after the power is off: a bleeder of a few tens of kΩ takes a minute to bring 400 V to 50 V, and the habit before touching is to measure.

## Limits

- The numbers are an illustration and **not** a safety design. The body resistance varies with the path, the area, the pressure and the frequency (it falls at high frequency and with a high voltage that breaks the skin), and the effects of direct and alternating current are different (direct current has a higher let-go threshold, alternating at 50 Hz is among the worst).
- The law $116/\sqrt{t}$ is for a short exposure and a 0.5 % probability of fibrillation; it does not describe burns, muscle contraction, falls, or a long exposure to small currents.
- The earth resistances and the loops are chosen; in a real installation they are measured, and the standards fix the maximum touch voltage and the trip time for each system.
- A residual-current device does not protect from a contact between the two live wires (the current returns by the neutral and there is no imbalance), and it has a type for the direct component of a modern load.
- Radiofrequency, lasers, batteries (short-circuit energy), and stored mechanical or thermal energy are other hazards that the lesson does not treat.

## Exercises

1. What current does a damp hand (10 kΩ) carry at 120 V, and for how long may it last by the law of the lesson?
2. What bleeder brings 400 V to 50 V in 30 s for 1000 µF?
3. In a TT system with $R_E$ = 5 Ω and $R_N$ = 10 Ω, what is the touch voltage of the case?

### Solutions

1. $I = 12$ mA and $t = (116/12)^2 = 93$ s; but at 12 mA the hand does not let go, so the time is not in the person's hands.
2. $R = 30/(10^{-3}\ln8) = 14.4$ kΩ.
3. $I_f = 230/15 = 15.3$ A and $V = 15.3\cdot5 = 76.7$ V.
