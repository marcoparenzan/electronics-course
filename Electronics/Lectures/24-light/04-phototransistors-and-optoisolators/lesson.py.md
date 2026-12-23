# 24.4 Phototransistors and optoisolators

**Question.** A phototransistor with a gain of 200 receives 10 µW at 850 nm: what current and what voltage does it give with a pull-up of 10 kΩ? An optoisolator (an LED and a phototransistor in one package) passes a logic signal across an insulation barrier: with a drive of 5 mA, a current transfer ratio that varies from part to part and falls with age, what pull-up still saturates the output after ten years? How long are the delay and the edges, and why does a heavy overdrive make the turn-off slow? What does the capacitance of the barrier do to a fast common-mode edge?

**You need:** [chapter 24.2](../02-driving-leds/lesson.m.md), [chapter 24.3](../03-photoresistors-photodiodes-and-the-transimpedance-amplifier/lesson.m.md) and [chapter 6.3](../../06-transistors/03-the-transistor-as-a-switch/lesson.m.md). **You get:** the phototransistor as a photodiode followed by the current gain of the transistor, the current transfer ratio (CTR) of an optoisolator as a function of the drive current, with the worst case of tolerance and ageing, the design of the input resistor and of the output pull-up, a time simulation of the output with the storage delay of a saturated transistor, and the common-mode current through the capacitance of the barrier.

## The circuit

On the input side: a supply, a resistor and the LED of the optoisolator. On the output side: the phototransistor with the pull-up $R_L$ to the logic supply and the load capacitance.

| Symbol | Meaning | Value |
|---|---|---|
| phototransistor | $S$ of the base-collector diode, gain $\beta$ | 0.55 A/W, 200 |
| $V_F$, $V_{in}$ | LED of the isolator, supply of the input | 1.2 V, 5 V |
| $I_F$ | drive | 5 mA |
| CTR | typical: $\mathrm{CTR}_{max}\,x\,e^{1-x}$, $x = I_F/I_p$ | 100 % at $I_p$ = 10 mA |
| tolerance, ageing | worst part, after 10 years | 0.5 of typical, 0.7 of the new value |
| $V_{cc}$, $V_{sat}$ | output supply, saturation | 5 V, 0.4 V |
| $\tau_{pt}$, $C_L$ | time constant of the phototransistor, load | 5 µs, 15 pF |
| $C_{iso}$, $dv/dt$ | capacitance of the barrier, common-mode edge | 0.5 pF, 10 kV/µs |

The shape of the CTR curve, the tolerance, the ageing, the time constant and the capacitances are **chosen for the lesson**; the datasheet of the isolator gives them (and a guaranteed minimum CTR, often 50 %).

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 5 V',
    'resistor 0,8 3,8 R_F',
    'diode 3,8 3,3 LED',
    'wire 0,3 3,3',
    'vsource 8,3 8,8 Vcc',
    'resistor 8,8 11,8 R_L',
    'resistor 11,8 11,3 phototransistor',
    'wire 8,3 11,3',
    'ground 0,3',
], 'The optoisolator: the light crosses the barrier, the two sides share no wire')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Phototransistor.** The light on the base-collector junction makes a photocurrent $I_{ph} = SP$, which the transistor multiplies: $I_C = (\beta + 1)\,I_{ph}$. The output is $V = V_{cc} - I_CR_L$, limited to $[V_{sat}, V_{cc}]$.

**Optoisolator.** The current transfer ratio is $\mathrm{CTR} = I_C/I_F$. It is not constant: it grows with the LED current at first and falls above a peak (the efficiency of the LED and the gain of the transistor both change); here

$$\mathrm{CTR}(I_F) = \mathrm{CTR}_{max}\,x\,e^{1-x},\qquad x = I_F/I_p \tag{1}$$

**Design.** The input resistor is $R_F = (V_{in} - V_F)/I_F$; the output saturates if the *worst* CTR still gives $I_C \ge (V_{cc} - V_{sat})/R_L$:

$$R_L \ge \frac{V_{cc} - V_{sat}}{\mathrm{CTR}_{worst}\,I_F},\qquad \mathrm{CTR}_{worst} = \mathrm{CTR}(I_F)\times k_{tol}\times k_{age} \tag{2}$$

**Dynamics.** The collector current follows the drive with the time constant $\tau_{pt}$ towards $\mathrm{CTR}\,I_F$ (it is clipped at $(V_{cc} - V_{sat})/R_L$ by the saturation); the output node charges the load $C_L$ through $R_L$:

$$C_L\frac{dV}{dt} = \frac{V_{cc} - V}{R_L} - I_C \tag{3}$$

When the drive stops, the current has to fall from the overdriven value $\mathrm{CTR}\,I_F$ to the saturation value before the output moves: a **storage delay** of about $\tau_{pt}\ln(\mathrm{CTR}\,I_F R_L/(V_{cc} - V_{sat}))$.

**Common mode.** A fast edge $dv/dt$ across the barrier injects $i = C_{iso}\,dv/dt$ in the input side.

## Compute

The phototransistor, the CTR curve and the design, the switching of the output, the common-mode current.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
S, beta, Vcc, Vsat = 0.55, 200, 5.0, 0.4
for P in (1e-6, 10e-6, 50e-6):
    Ic = (beta + 1)*S*P; Rl10 = 1e4
    print(f'phototransistor: {1e6*P:4.0f} uW -> photocurrent {1e6*S*P:.2f} uA -> collector current {1e3*Ic:.2f} mA -> output with 10 kohm {max(Vsat, Vcc - Ic*Rl10):.2f} V' + (' (saturated)' if Ic*Rl10 > Vcc - Vsat else ''))
Vin, VF, IF = 5.0, 1.2, 5e-3; RF = (Vin - VF)/IF
CTRmax, Ip = 1.0, 10e-3; ctr = lambda i: CTRmax*(np.asarray(i)/Ip)*np.exp(1 - np.asarray(i)/Ip)
ktol, kage = 0.5, 0.7
print(f'input resistor {RF:.0f} ohm (use 750 ohm: IF = {1e3*(Vin - VF)/750:.2f} mA)')
print(f'CTR at 1, 5, 10, 20, 40 mA: {100*ctr(1e-3):.0f}, {100*ctr(5e-3):.0f}, {100*ctr(10e-3):.0f}, {100*ctr(20e-3):.0f}, {100*ctr(40e-3):.0f} %   (the peak is at {1e3*Ip:.0f} mA)')
Cw = ctr(IF)*ktol*kage
print(f'typical CTR at 5 mA {100*ctr(IF):.0f} %, worst part {100*ctr(IF)*ktol:.0f} %, worst part after ten years {100*Cw:.0f} % -> collector current at least {1e3*Cw*IF:.2f} mA')
Rlmin = (Vcc - Vsat)/(Cw*IF)
print(f'smallest pull-up that still saturates: {1e-3*Rlmin:.2f} kohm; chosen 4.7 kohm (overdrive of the worst part {Cw*IF*4.7e3/(Vcc - Vsat):.2f}, of the typical new part {ctr(IF)*IF*4.7e3/(Vcc - Vsat):.1f})')
def swit(RL, drive, tau, CL):
    dt, n, ic, v = 0.05e-6, 2400, 0.0, Vcc; t = np.zeros(n); vv = np.zeros(n)
    for k in range(1, n + 1):
        tk = k*dt; tgt = drive if (tk >= 5e-6 and tk < 60e-6) else 0.0
        ic += dt*(tgt - ic)/tau
        icc = min(ic, (Vcc - Vsat)/RL)
        if v <= Vsat and ic >= (Vcc - Vsat)/RL: v = Vsat
        else:
            v += dt*((Vcc - v)/RL - icc)/CL
            if v < Vsat: v = Vsat
        t[k - 1] = tk; vv[k - 1] = v
    return t, vv
def edges(t, v):
    lv, hv, md = Vsat + 0.1*(Vcc - Vsat), Vsat + 0.9*(Vcc - Vsat), Vsat + 0.5*(Vcc - Vsat)
    first = lambda cond: int(np.argmax(cond))
    kf = first((v < md) & (t > 5e-6)); kr = first((v > md) & (t > 60e-6))
    f10 = first((v < hv) & (t > 5e-6)); f90 = first((v < lv) & (t > 5e-6))
    r10 = first((v > lv) & (t > 60e-6)); r90 = first((v > hv) & (t > 60e-6))
    return t[kf] - 5e-6, t[f90] - t[f10], t[kr] - 60e-6, t[r90] - t[r10]
tau, CL = 5e-6, 15e-12; drv = ctr(IF)*IF
for RL in (1e3, 4.7e3, 10e3, 47e3):
    t, v = swit(RL, drv, tau, CL); e = edges(t, v)
    print(f'RL = {RL/1e3:5.1f} kohm: overdrive {drv*RL/(Vcc - Vsat):5.1f}; fall delay {1e6*e[0]:5.2f} us, fall time {1e6*e[1]:5.2f} us; turn-off delay {1e6*e[2]:5.2f} us, rise time {1e6*e[3]:5.2f} us (storage tau ln(od) = {1e6*tau*np.log(max(drv*RL/(Vcc - Vsat), 1)):.2f} us)')
Ciso, dvdt = 0.5e-12, 10e3/1e-6
print(f'common-mode current through the barrier at 10 kV/us: {1e3*Ciso*dvdt:.1f} mA (the drive is {1e3*IF:.1f} mA)')
ii = np.logspace(-4, np.log10(0.05), 80)
plt.figure()
plt.semilogx(1e3*ii, 100*ctr(ii), color=BLUE, linewidth=2)
plt.semilogx(1e3*ii, 100*ctr(ii)*ktol, color=ORANGE, linewidth=2)
plt.semilogx(1e3*ii, 100*ctr(ii)*ktol*kage, color=GRAY, linewidth=2)
plt.xlabel('LED current (mA)'); plt.ylabel('CTR (%)'); plt.title('The current transfer ratio of an optoisolator: typical, worst part, worst part after ten years'); plt.legend(['typical', 'worst part', 'worst, aged'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
phototransistor:    1 uW -> photocurrent 0.55 uA -> collector current 0.11 mA -> output with 10 kohm 3.89 V
phototransistor:   10 uW -> photocurrent 5.50 uA -> collector current 1.11 mA -> output with 10 kohm 0.40 V (saturated)
phototransistor:   50 uW -> photocurrent 27.50 uA -> collector current 5.53 mA -> output with 10 kohm 0.40 V (saturated)
input resistor 760 ohm (use 750 ohm: IF = 5.07 mA)
CTR at 1, 5, 10, 20, 40 mA: 25, 82, 100, 74, 20 %   (the peak is at 10 mA)
typical CTR at 5 mA 82 %, worst part 41 %, worst part after ten years 29 % -> collector current at least 1.44 mA
smallest pull-up that still saturates: 3.19 kohm; chosen 4.7 kohm (overdrive of the worst part 1.47, of the typical new part 4.2)
RL =   1.0 kohm: overdrive   0.9; fall delay  0.35 us, fall time  0.20 us; turn-off delay  0.30 us, rise time  1.00 us (storage tau ln(od) = 0.00 us)
RL =   4.7 kohm: overdrive   4.2; fall delay  0.65 us, fall time  1.10 us; turn-off delay 10.65 us, rise time 10.95 us (storage tau ln(od) = 7.19 us)
RL =  10.0 kohm: overdrive   9.0; fall delay  0.40 us, fall time  0.55 us; turn-off delay 14.50 us, rise time 10.95 us (storage tau ln(od) = 10.96 us)
RL =  47.0 kohm: overdrive  42.1; fall delay  0.55 us, fall time  1.50 us; turn-off delay 22.80 us, rise time 11.10 us (storage tau ln(od) = 18.70 us)
common-mode current through the barrier at 10 kV/us: 5.0 mA (the drive is 5.0 mA)
```

The phototransistor turns 1 µW into 0.55 µA of photocurrent and 0.11 mA of collector current (3.89 V at the output with 10 kΩ), and 10 µW into 1.1 mA, enough to saturate it. The optoisolator is driven with 750 Ω, 5.07 mA. Its transfer ratio is 82 % at 5 mA, with a peak of 100 % at 10 mA and 25 % at 1 mA. The worst part (half of the typical) gives 41 %, after ten years (70 %) 29 %: 1.44 mA of collector current at least, so the pull-up must be **at least 3.2 kΩ**; with 4.7 kΩ the worst part keeps a margin of 1.47. Below that value (1 kΩ) the output does not even saturate for the typical part. In the same 4.7 kΩ a typical new part is overdriven four times, and at the turn-off the output waits: 10.7 µs of delay and 11 µs of rise, against less than 1 µs on the way down; with 47 kΩ the overdrive is 42 and the turn-off delay 23 µs. The storage delay $\tau\ln(\text{overdrive})$ (7.2 µs with 4.7 kΩ) is the part of it that depends on the pull-up. A common-mode edge of 10 kV/µs across 0.5 pF injects **5 mA** at the input side, as much as the signal itself.

## Check

```python
assert abs((beta + 1)*S*10e-6*1e3 - 1.105) < 0.01 and abs(ctr(5e-3) - 0.82) < 0.01 and abs(ctr(10e-3) - 1) < 1e-12, 'phototransistor and CTR'
assert abs(Rlmin*1e-3 - 3.19) < 0.02 and abs(1e3*Cw*IF - 1.44) < 0.02, 'worst-case pull-up'
ex = edges(*swit(4.7e3, drv, tau, CL)); ey = edges(*swit(47e3, drv, tau, CL))
assert ex[0] < 1e-6 and ex[2] > 5*ex[0] and ey[2] > ex[2], 'slow turn-off, longer with a larger pull-up'
assert ex[2] > 0.9*tau*np.log(drv*4.7e3/(Vcc - Vsat)) and ey[2] > 0.9*tau*np.log(drv*47e3/(Vcc - Vsat)), 'storage delay'
assert abs(1e3*Ciso*dvdt - 5) < 1e-9, 'common-mode current'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A phototransistor is a photodiode whose current is multiplied by the gain of the transistor (0.11 mA per microwatt here), at the price of speed and linearity. An optoisolator puts an LED and a phototransistor face to face across an insulating gap: its current transfer ratio is 82 % at 5 mA but is not constant (it peaks, varies from part to part, and falls with age), so the pull-up is chosen on the *worst* CTR: at least 3.2 kΩ for 5 mA of drive after ten years. A saturated phototransistor needs time to come out of saturation: the more overdriven, the later the turn-off (10 to 20 µs), and the edge is as slow as the transistor, not as the RC of the load. The barrier has a capacitance, and a fast common-mode edge crosses it as a current as large as the signal.

## Limits

- The first-order time constant and the clipping are a model; a real phototransistor has a base-collector capacitance multiplied by the gain (Miller), a storage that depends on the base charge, and a speed of 2 to 20 µs, much slower than a photodiode. Fast optoisolators use a photodiode and an amplifier on the chip.
- The CTR depends on the temperature (it falls at high temperature) and on the collector voltage; the datasheet gives the curves and a guaranteed minimum at a stated $I_F$.
- The LED ages faster at high current: a drive near the peak of the CTR gives the best margin, but not at the maximum rating.
- The isolation rating (3750 V RMS for a minute, for example) is for a stated creepage and clearance; for a working voltage the limit is lower and set by the standard (safety isolation, chapter 15.10 for transformers).
- The common-mode transient immunity of real isolators is a specified figure (a few kV/µs for a plain coupler, tens of kV/µs for a shielded one) and the test is part of the datasheet.
- A photo-MOS relay or a phototriac coupler (chapter 23.3) are isolators with another type of output.

## Exercises

1. What input resistor gives 10 mA from 5 V with $V_F$ = 1.2 V, and what is the typical CTR there?
2. For a CTR worst case of 20 % at 10 mA drive, and a 12 V output supply with $V_{sat}$ = 0.4 V, what is the minimum pull-up?
3. How large is the common-mode current for 2 kV/µs and 2 pF?

### Solutions

1. $R = 3.8/0.01 = 380$ Ω (390 Ω); the typical CTR at 10 mA is 100 % (the peak of the curve).
2. $R_L \ge 11.6/(0.2\cdot0.01) = 5.8$ kΩ.
3. $2\cdot10^{-12}\cdot2\cdot10^9 = 4$ mA.
