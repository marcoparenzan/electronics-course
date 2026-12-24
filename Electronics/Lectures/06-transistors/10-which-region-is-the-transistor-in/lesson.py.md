# 6.10 Which region is the transistor in? A method by inspection

**Question.** Before any detailed calculation, a transistor in a circuit is in one of three states: off, amplifying, or fully on. How do you decide which one from the resistors and the supplies, with a guess and a check, for a bipolar transistor and for a MOSFET?

**You need:** [lesson 6.2](../02-characteristic-curves/lesson.m.md) (characteristic curves), [lesson 6.3](../03-the-transistor-as-a-switch/lesson.m.md) (the switch) and [lesson 6.6](../06-the-mosfet/lesson.m.md) (the MOSFET). **You get:** the region of an NPN transistor for six combinations of base drive and collector resistor by the method *assume active, check $V_{CE}$*, the forced gain and the overdrive in saturation, and the region of a MOSFET for five bias points.

## The circuit

An NPN transistor with a base resistor $R_B$ from a drive voltage $V_{BB}$ and a collector resistor $R_C$ to $V_{CC}$; and an N-channel MOSFET with $V_{GS}$ and $V_{DS}$ given.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{CC}$ | supply | 12 V |
| $\beta$ | current gain | 100 |
| $V_{BE}$ | when on | 0.7 V |
| $V_{CE,sat}$ | saturated | 0.2 V |
| $V_{th}$ | MOSFET threshold | 2 V |
| $k$ | MOSFET, $I_D = \tfrac k2 (V_{GS} - V_{th})^2$ | 20 mA/V² |

The values are **chosen for the lesson**.

## Equations

**Bipolar, step 1: on or off?** If $V_{BB} < 0.7$ V, no base current flows: **cutoff**, $I_C = 0$, $V_{CE} = V_{CC}$.

**Step 2: assume active.** $I_B = (V_{BB} - 0.7)/R_B$, $I_C = \beta I_B$, $V_{CE} = V_{CC} - R_CI_C$.

**Step 3: check.** If $V_{CE} > 0.2$ V the assumption holds: **active**. Otherwise the transistor is **saturated**: the collector current is set by the resistor, not by the base,

$$I_{C,sat} = \frac{V_{CC} - 0.2}{R_C}, \qquad \beta_{forced} = \frac{I_{C,sat}}{I_B} < \beta \tag{1}$$

and the overdrive $\beta/\beta_{forced}$ tells how deep the saturation is (a switch is designed for 2 to 10).

**MOSFET:** off if $V_{GS} < V_{th}$; otherwise **saturation** (current source) if $V_{DS} \ge V_{GS} - V_{th}$, **triode** (resistor) if $V_{DS} < V_{GS} - V_{th}$, with $I_D = k[(V_{GS} - V_{th})V_{DS} - V_{DS}^2/2]$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

Vcc = 12; beta = 100
cases = [(0.5, 10e3, 1e3), (2, 100e3, 1e3), (5, 100e3, 1e3), (5, 10e3, 1e3), (5, 10e3, 330), (3.3, 4.7e3, 470)]
print('VBB (V)  RB (ohm)  RC (ohm)  IB (uA)   IC (mA)  VCE (V)  region       forced beta  overdrive')
regs = []
for Vbb, Rb, Rc in cases:
    if Vbb < 0.7:
        ib = 0; ic = 0; vce = Vcc; reg = 'cutoff'; bf = None
    else:
        ib = (Vbb - 0.7)/Rb; ic = beta*ib; vce = Vcc - Rc*ic; reg = 'active'; bf = None
        if vce < 0.2:
            ic = (Vcc - 0.2)/Rc; vce = 0.2; reg = 'saturated'; bf = ic/ib
    regs.append(reg)
    if bf is None:
        print(f'{Vbb:<7g}  {Rb:<8g}  {Rc:<8g}  {ib*1e6:<8.1f}  {ic*1e3:<7.2f}  {vce:<7.2f}  {reg:<12s} -')
    else:
        print(f'{Vbb:<7g}  {Rb:<8g}  {Rc:<8g}  {ib*1e6:<8.1f}  {ic*1e3:<7.2f}  {vce:<7.2f}  {reg:<12s} {bf:<11.1f}  {beta/bf:.1f}')
print()
Vth = 2; k = 20e-3
print('VGS (V)  VDS (V)  VGS-Vth  region      ID (mA)')
for vgs, vds in ((1.5, 5), (4, 10), (4, 1), (6, 3), (10, 0.5)):
    ov = vgs - Vth
    if ov <= 0:
        reg = 'off'; i_d = 0
    elif vds >= ov:
        reg = 'saturation'; i_d = k/2*ov**2
    else:
        reg = 'triode'; i_d = k*(ov*vds - vds**2/2)
    print(f'{vgs:<7g}  {vds:<7g}  {max(ov, 0):<7g}  {reg:<10s}  {i_d*1e3:.2f}')
Rb = 10e3; Rc = 1e3
vbb = np.linspace(0, 5, 200)
ib = np.maximum(0, (vbb - 0.7)/Rb)
ic = np.minimum(beta*ib, (Vcc - 0.2)/Rc)
plt.figure()
plt.plot(vbb, Vcc - Rc*ic, color=(0.165, 0.471, 0.839), lw=2)
plt.xlabel('V_BB (V)'); plt.ylabel('V_CE (V)')
plt.title('RB = 10 kohm, RC = 1 kohm: cutoff, active, then saturated')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
VBB (V)  RB (ohm)  RC (ohm)  IB (uA)   IC (mA)  VCE (V)  region       forced beta  overdrive
0.5      10000     1000      0.0       0.00     12.00    cutoff       -
2        100000    1000      13.0      1.30     10.70    active       -
5        100000    1000      43.0      4.30     7.70     active       -
5        10000     1000      430.0     11.80    0.20     saturated    27.4         3.6
5        10000     330       430.0     35.76    0.20     saturated    83.2         1.2
3.3      4700      470       553.2     25.11    0.20     saturated    45.4         2.2

VGS (V)  VDS (V)  VGS-Vth  region      ID (mA)
1.5      5        0        off         0.00
4        10       2        saturation  40.00
4        1        2        triode      30.00
6        3        4        triode      150.00
10       0.5      8        triode      77.50
```

With $V_{BB} = 0.5$ V the transistor is in **cutoff** and the collector sits at 12 V. With 2 V through 100 kΩ the base takes 13.0 µA, the collector 1.30 mA, $V_{CE} = 10.70$ V: **active**; 5 V through 100 kΩ gives 4.30 mA and 7.70 V, still active. With 5 V through 10 kΩ the assumption would ask for 43 mA, which 1 kΩ cannot pass from 12 V: the transistor is **saturated** at 11.80 mA, the forced gain is 27.4 and the overdrive 3.6, a good switch. With $R_C = 330\ \Omega$ the overdrive is only **1.2** (barely saturated); a 3.3 V logic output through 4.7 kΩ with 470 Ω saturates with an overdrive of 2.2. The MOSFET is off at $V_{GS} = 1.5$ V, a **current source** of 40 mA at 4 V and 10 V, and a **resistor** (triode) at 4 V and 1 V (30 mA), at 6 V and 3 V (150 mA) and at 10 V and 0.5 V (77.5 mA).

## Check

```python
assert regs[0] == 'cutoff' and regs[1] == 'active' and regs[3] == 'saturated', 'bipolar regions'
assert abs((Vcc - 0.2)/1e3/((5 - 0.7)/10e3) - 27.44) < 0.01, 'forced beta'
assert abs(beta/((Vcc - 0.2)/330/((5 - 0.7)/10e3)) - 1.2) < 0.05, 'shallow saturation'
assert abs(k/2*2**2 - 0.04) < 1e-12 and abs(k*(8*0.5 - 0.125) - 0.0775) < 1e-12, 'MOSFET currents'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Guess and check. For a bipolar transistor: if the base cannot reach 0.7 V it is off; otherwise assume it amplifies ($I_C = \beta I_B$), compute $V_{CE}$, and if the answer is impossible (below 0.2 V, or negative) it is saturated and the collector resistor, not the base, sets the current. An amplifier is designed to sit in the middle of the active region ($V_{CE}$ around half the supply); a switch is designed to be deeply saturated, with a base current two to ten times what $\beta$ would need, so that a transistor with a lower gain still saturates. For a MOSFET the same check compares $V_{DS}$ with the overdrive $V_{GS} - V_{th}$: above it the device is a current source (an amplifier or a current mirror), below it a resistor (a switch, whose $R_{on}$ falls as the gate voltage rises).

## Limits

- The constant $V_{BE} = 0.7$ V and $V_{CE,sat} = 0.2$ V are approximations (lesson 5.8); $\beta$ varies from part to part by a factor of 3 and with the current.
- The boundary between active and saturated is gradual; near $V_{CE} \approx 0.3$ V the transistor is partly saturated.
- The MOSFET model is the square law; real power MOSFETs and short-channel devices follow other laws, and the threshold spreads by ±0.5 V.
- Saturation stores charge in the base, which slows the turn-off of a switch (a reason for a speed-up capacitor or a Schottky clamp).
- Note the name clash: *saturation* means "fully on" for a bipolar and "current source" for a MOSFET.

## Exercises

1. With $V_{BB} = 5$ V and $R_C = 1$ kΩ, which $R_B$ gives an overdrive of exactly 1 (the edge of saturation)?
2. Is a MOSFET with $V_{GS} = 3$ V and $V_{DS} = 2$ V in triode or in saturation?
3. What $R_{on}$ does the MOSFET of the lesson have at $V_{GS} = 10$ V for small $V_{DS}$?

### Solutions

1. $I_B = 11.8\,\mathrm{mA}/100 = 118\ \mu$A, so $R_B = 4.3/118\,\mu\mathrm{A} = 36.4$ kΩ.
2. Overdrive 1 V, $V_{DS} = 2 > 1$: saturation, $I_D = 10$ mA.
3. $R_{on} \approx 1/(k(V_{GS} - V_{th})) = 1/(0.02\cdot8) = 6.25\ \Omega$.
