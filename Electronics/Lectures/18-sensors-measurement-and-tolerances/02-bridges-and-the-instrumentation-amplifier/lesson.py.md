# 18.2 Bridges and the instrumentation amplifier

**Question.** A strain gauge changes its resistance by one part in a thousand, and it sits in a circuit whose two output wires carry 2.5 V of common voltage and a volt of mains hum. How do I turn the gauge into a signal a converter can read, and how much of the common voltage reaches the output?

**You need:** [chapter 10.2](../../10-operational-amplifiers/02-sum-difference-instrumentation/lesson.m.md) and [chapter 1.4](../../01-circuits-constant-in-time/04-series-parallel-voltage-divider/lesson.m.md). **You get:** the output of the Wheatstone bridge for one, two and four active elements, its nonlinearity, the common-mode gain of a difference stage built with resistors of finite tolerance, and why the first stage of an instrumentation amplifier improves the rejection by its gain.

## The circuit

Four resistors form two dividers fed by the same excitation voltage; the signal is the difference between the two midpoints, and **both midpoints sit near half the excitation**: that is the common voltage. In the *quarter bridge* one arm is the sensor, $R(1+x)$.

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | nominal arm | 350 Ω |
| $x$ | relative change of the sensor, $\Delta R/R$ | $10^{-3}$ (a gauge factor of 2 at 500 µstrain) |
| $V_{ex}$ | excitation | 5 V |
| $G$ | gain of the first stage of the amplifier | to be chosen |
| $\varepsilon$ | tolerance of the resistors of the difference stage | 0.1 % |

```python
from circuits import schematic

schematic([
    'terminal 0,7 @left V_{ex}',
    'wire 0,7 2,7',
    'wire 2,7 6,7',
    'resistor 2,7 2,5 R',
    'resistor 6,7 6,5 R',
    'dot 2,5',
    'dot 6,5',
    'resistor 2,5 2,2.5 R',
    'resistor 6,5 6,2.5 R(1+x)',
    'wire 2,2.5 2,1.5',
    'wire 6,2.5 6,1.5',
    'wire 2,1.5 6,1.5',
    'ground 4,1.5',
    'wire 2,5 0.5,5',
    'terminal 0.5,5 @left V_A',
    'wire 6,5 7.5,5',
    'terminal 7.5,5 @right V_B',
], 'The quarter bridge')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The left midpoint is $V_A = V_{ex}/2$. With the sensor on the **lower** arm of the right divider, $V_B = V_{ex}\,\dfrac{R(1+x)}{R + R(1+x)} = V_{ex}\,\dfrac{1+x}{2+x}$. The signal is

$$V_d = V_B - V_A = V_{ex}\,\frac{x}{2\,(2 + x)} \;\approx\; \frac{V_{ex}\,x}{4} \tag{1}$$

The approximation is the exact result multiplied by $1 + x/2$: for small $x$ the bridge is linear, for large $x$ (a platinum resistance sensor over a wide range) it is not. With **two active arms of opposite sign** in the same divider, or four in a full bridge, the output is linear, and larger:

$$V_d^{half} = \frac{V_{ex}\,x}{2}, \qquad V_d^{full} = V_{ex}\,x \tag{2}$$

The amplifier takes $V_A$ and $V_B$. Its output is $V_o = A_d V_d + A_c V_c$, with the difference $V_d = V_B - V_A$ and the common voltage $V_c = (V_A + V_B)/2$, which is 2.5 V here. A difference stage with resistors $R_1$ (input) and $R_2$ (feedback) on one side, $R_3$ and $R_4$ on the other, has

$$K_+ = \frac{R_4}{R_3 + R_4}\,\frac{R_1 + R_2}{R_1}, \quad K_- = \frac{R_2}{R_1}, \quad A_d = \frac{K_+ + K_-}{2}, \quad A_c = K_+ - K_- \tag{3}$$

With perfectly matched resistors $A_c = 0$. With a tolerance $\varepsilon$ the worst case of $A_c$ has $|A_c| \approx 2\varepsilon$ for unity gain, and the rejection is

$$\mathrm{CMRR} = 20\log_{10}\left|\frac{A_d}{A_c}\right| \tag{4}$$

In an instrumentation amplifier a first stage of gain $G$ for the difference and **1 for the common voltage** precedes the difference stage. The first stage multiplies $A_d$ by $G$ and leaves $A_c$ alone, so the total rejection is $G$ times larger: $+20\log_{10}G$ dB.

## Compute

The gains (3) and, for a given tolerance, the worst of the sixteen combinations of $\pm\varepsilon$ on the four resistors.

```python
import itertools
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vex = 5

def dgain(R1, R2, R3, R4):
    Kp = R4*(R1 + R2)/((R3 + R4)*R1)
    Km = R2/R1
    return (Kp + Km)/2, Kp - Km

def worst(tol):
    R, best = 10e3, -1
    for s in itertools.product([-1, 1], repeat=4):
        ad, ac = dgain(*[R*(1 + tol*v) for v in s])
        if abs(ac) > best:
            best, Ad, Ac = abs(ac), ad, ac
    return Ad, Ac
```

### One, two or four active arms

The output (1)-(2) for three sizes of $x$, with the excess of the linear approximation $V_{ex}x/4$ over the exact quarter-bridge output, and the two curves.

```python
xs = [1e-3, 1e-2, 1e-1]
for x in xs:
    print(f'x = {x:5.3f}: quarter {1000*Vex*x/(2*(2 + x)):8.3f} mV (linear {1000*Vex*x/4:8.3f} mV, excess {100*(x/2):.2f} %), half {1000*Vex*x/2:8.3f} mV, full {1000*Vex*x:8.3f} mV')
x = np.linspace(0, 0.5, 100)
plt.figure()
plt.plot(x, 1000*Vex*x/(2*(2 + x)), color=BLUE, linewidth=2)
plt.plot(x, 1000*Vex*x/4, color=GRAY, linewidth=1.5)
plt.xlabel('x = ΔR / R'); plt.ylabel('bridge output (mV)'); plt.title('A quarter bridge is linear only for small changes'); plt.legend(['exact (1)', 'linear Vex x / 4'])
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
x = 0.001: quarter    1.249 mV (linear    1.250 mV, excess 0.05 %), half    2.500 mV, full    5.000 mV
x = 0.010: quarter   12.438 mV (linear   12.500 mV, excess 0.50 %), half   25.000 mV, full   50.000 mV
x = 0.100: quarter  119.048 mV (linear  125.000 mV, excess 5.00 %), half  250.000 mV, full  500.000 mV
```

### Rejection against tolerance and gain

The common-mode rejection (4) for three resistor tolerances and for a first stage of gain 1, 10, 100 and 1000.

```python
tols, Gs = [1e-2, 1e-3, 1e-4], np.array([1, 10, 100, 1000])
cmrr = np.zeros((3, 4))
for i, tol in enumerate(tols):
    Ad, Ac = worst(tol)
    cmrr[i] = 20*np.log10(Gs*Ad/abs(Ac))
    print(f'tolerance {100*tol:5.2f} %: |Ac| = {abs(Ac):.5f}, CMRR (dB) for G = 1, 10, 100, 1000: ' + ' '.join(f'{c:6.1f}' for c in cmrr[i]))
```

```text
tolerance  1.00 %: |Ac| = 0.02020, CMRR (dB) for G = 1, 10, 100, 1000:   34.0   54.0   74.0   94.0
tolerance  0.10 %: |Ac| = 0.00200, CMRR (dB) for G = 1, 10, 100, 1000:   54.0   74.0   94.0  114.0
tolerance  0.01 %: |Ac| = 0.00020, CMRR (dB) for G = 1, 10, 100, 1000:   74.0   94.0  114.0  134.0
```

### A strain gauge in the mains

The gauge of the table, $x = 10^{-3}\sin(2\pi t)$, a quarter bridge and an amplifier with first-stage gain $G = 500$. The common voltage is 2.5 V plus 0.5 V of hum at 50 Hz. The output is $V_o = G\,A_d V_d + A_c V_c$ for two tolerances of the difference stage; the plot shows what the output differs by from the ideal $G V_d$.

```python
t = np.arange(0, 2.0005, 0.0005)
G = 500
xt = 1e-3*np.sin(2*np.pi*t)
Vd = Vex*xt/(2*(2 + xt))
Vc = 2.5 + 0.5*np.sin(2*np.pi*50*t)
ideal = G*Vd
Ad1, Ac1 = worst(1e-2)
Ad2, Ac2 = worst(1e-4)
e1 = G*(Ad1 - 1)*Vd + Ac1*Vc
e2 = G*(Ad2 - 1)*Vd + Ac2*Vc
print(f'signal {1000*ideal.max():.1f} mV peak, error at 1%: {1000*np.abs(e1).max():.2f} mV peak, at 0.01%: {1000*np.abs(e2).max():.3f} mV peak (50 Hz part {500*abs(Ac2):.3f} mV)')
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(t, ideal, color=BLUE, linewidth=2)
plt.ylabel('output (V)'); plt.title('The signal after the amplifier')
plt.subplot(2, 1, 2); plt.plot(t, 1000*e1, color=ORANGE, linewidth=1); plt.plot(t, 1000*e2, color=BLUE, linewidth=1)
plt.xlabel('time (s)'); plt.ylabel('error (mV)'); plt.legend(['tolerance 1 %', 'tolerance 0.01 %'])
plt.show()
```

![Figure 3](lesson.py_images/cell-011-1.png)

```text
signal 624.7 mV peak, error at 1%: 66.92 mV peak, at 0.01%: 0.663 mV peak (50 Hz part 0.100 mV)
```

The error has two parts: a slow one, $G(A_d - 1)V_d$, a gain error of the order of the tolerance times the signal; and the one from the common voltage, $A_c V_c$, a constant offset from the 2.5 V and a 50 Hz ripple from the hum. At 1 % tolerance the offset alone is tens of millivolts; at 0.01 % it is under a millivolt, and the hum is 0.1 mV against a signal of 625 mV.

## Check

```python
assert abs(Vex*1e-3/(2*(2 + 1e-3)) - 1.2494e-3) < 1e-7, '(1)'
assert abs(cmrr[1, 0] - 53.98) < 0.05, 'unity gain, 0.1 %'
assert abs(cmrr[1, 2] - cmrr[1, 0] - 40) < 0.01, 'the first stage adds 20 log G'
assert cmrr[2, 0] - cmrr[0, 0] > 39.9, 'a hundred times better resistors: 40 dB'
assert np.abs(e2).max() < 0.01, 'error at 0.01 %'
assert np.abs(e1).max() > 10*np.abs(e2).max(), 'a hundred times better resistors, a hundred times less error'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A quarter bridge at $x = 10^{-3}$ and 5 V gives 1.25 mV, linear to 0.05 %. An instrumentation amplifier with first-stage gain 500 brings it to 625 mV and keeps the 2.5 V of common voltage down to a few millivolts: the rejection of its difference stage, 54 dB at 0.1 % resistors, is multiplied by the gain of the first stage, and is what the tolerance of those four resistors buys.

## Limits

- The excitation is ideal and the bridge is balanced: no initial imbalance, no offset or drift of the amplifier, and no noise (chapter 18.3 treats averaging).
- The **worst case** of the tolerance is used; real resistors are rarely all at their limits, which is what chapter 18.5 shows with random values.
- The amplifier is a set of ideal op-amps: the common-mode rejection of the op-amps themselves, which is finite and falls with frequency, is not included.
- The sensor is the only unbalanced part: a bridge with resistance of 350 Ω drives the amplifier through almost no source resistance. A difference stage alone, without the first stage, would load the bridge with its own input resistance.
- The 50 Hz hum is treated as pure common voltage.

## Exercises

1. By what percentage does the linear formula $V_{ex}x/4$ exceed the exact quarter-bridge output at $x = 0.05$?
2. Which tolerance gives 80 dB of rejection with unity gain? And with $G = 100$?
3. Two active arms of opposite sign in the same divider: what is $V_d$ for $x = 10^{-3}$, $V_{ex} = 5$ V, and by how much does the gain error of the amplifier matter then?

### Solutions

1. The ratio linear/exact is $(2 + x)/2 = 1 + x/2$: at $x = 0.05$ the linear formula is 2.5 % larger than the exact output.
2. The worst case $|A_c| \approx 2\varepsilon$ and $A_d = 1$ give CMRR $\approx 1/(2\varepsilon)$: 80 dB is a ratio of 10 000, so $\varepsilon = 0.005$ %. With $G = 100$ the ratio needed from the stage is 100 times smaller: $\varepsilon = 0.5$ %.
3. From (2), $V_d = V_{ex}x/2 = 2.5$ mV, twice the quarter bridge and exactly linear; a gain error of the amplifier (0.1 %) moves it by 2.5 µV.
