# 3.6 Resonance and Q

**Question.** A radio must pick one station at 1 MHz out of many spaced 9 kHz apart. Can a coil and a capacitor do it, and how good must they be?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md). **You get:** resonance, bandwidth and the quality factor.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L$ | coil | 250 µH |
| $C$ | tuning capacitor | chosen for 1 MHz |
| $R$ | losses of the coil, in series | chosen by $Q$ |
| $\omega_0$ | resonance frequency | $1/\sqrt{LC}$ |
| $Q$ | quality factor | $\omega_0 L/R$ |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left V',
    'resistor 0,3 2.5,3 R',
    'inductor 2.5,3 5,3 L',
    'capacitor 5,3 5,0 C',
    'wire 5,0 0,0',
    'voltage 6.5,2.6 6.5,0.4 v_C',
], 'A series resonant circuit')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### The impedance

$$Z(\omega) = R + j\left(\omega L - \frac{1}{\omega C}\right) \tag{1}$$

The two reactances are opposite. They cancel at

$$\omega_0 = \frac{1}{\sqrt{LC}} \tag{2}$$

where $Z = R$, the smallest value: the current is largest.

### Sharpness

Put $\omega = \omega_0(1 + \delta)$ with small $\delta$. Then $\omega L - 1/(\omega C) \approx 2\omega_0 L\,\delta$, so

$$\frac{I(\omega)}{I(\omega_0)} = \frac{1}{1 + j\,2Q\delta}, \qquad Q = \frac{\omega_0 L}{R} = \frac{1}{\omega_0 C R} \tag{3}$$

The current falls by $\sqrt2$ (half power) when $2Q\delta = \pm1$. The width between those two points is

$$\Delta f = \frac{f_0}{Q} \tag{4}$$

### The voltages inside

At resonance the capacitor voltage is $I_0/(\omega_0 C) = Q V$: it is $Q$ times larger than the source. The coil's voltage is equal and opposite.

### The parallel circuit

A coil and capacitor side by side do the dual: at resonance the impedance is **largest**, and the current from the source smallest, while a current $Q$ times larger circulates between them.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

L, f0 = 250e-6, 1e6
w0 = 2 * np.pi * f0
C = 1 / (w0**2 * L)                     # from (2)
df = 9e3                                # station spacing
print(f'C = {C:.5g} F')
```

```text
C = 1.0132e-10 F
```

```python
f = np.linspace(0.94e6, 1.06e6, 1201)
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
Qs = [20, 100, 300]
plt.figure()
for Q, color in zip(Qs, [BLUE, ORANGE, (0, 0, 0)]):
    R = w0 * L / Q
    Z = R + 1j * (2 * np.pi * f * L - 1 / (2 * np.pi * f * C))
    plt.plot(f / 1e6, R / np.abs(Z), color=color, linewidth=2, label=f'Q = {Q}')
plt.plot(np.array([1, 1]) + df / 1e6, [0, 1], 'k:', label='the neighbours')
plt.plot(np.array([1, 1]) - df / 1e6, [0, 1], 'k:')
plt.legend(loc='upper right')
plt.xlabel('frequency (MHz)'); plt.ylabel('current, relative to the peak'); plt.title('Sharper with higher Q')
plt.show()
```

![Figure 2](lesson.py_images/cell-006-1.png)

```python
for Q in Qs:
    R = w0 * L / Q
    other = R / abs(R + 1j * (2 * np.pi * (f0 + df) * L - 1 / (2 * np.pi * (f0 + df) * C)))
    print(f'Q = {Q:3d}: bandwidth {f0/Q/1000:.1f} kHz, neighbour station reduced to {100*other:.1f}%')
```

```text
Q =  20: bandwidth 50.0 kHz, neighbour station reduced to 94.1%
Q = 100: bandwidth 10.0 kHz, neighbour station reduced to 48.7%
Q = 300: bandwidth 3.3 kHz, neighbour station reduced to 18.3%
```

## Check

**First:** bandwidth (4) against the exact half-power points found numerically. **Second:** the circuit solver and $v_C = QV$ at resonance. **Third:** simulate in time and watch the amplitude grow.

```python
from scipy.optimize import brentq
from circuits import circuit_ac, circuit_tran

Q = 100
R = w0 * L / Q

def half(f):
    return R / abs(R + 1j * (2 * np.pi * f * L - 1 / (2 * np.pi * f * C))) - 1 / np.sqrt(2)

low = brentq(half, 0.97e6, f0)
high = brentq(half, f0, 1.03e6)
assert abs((high - low) / (f0 / Q) - 1) < 1e-3, 'bandwidth'

lib = circuit_ac(['V1 a 0 1', f'R1 a b {R:.12g}', f'L1 b c {L:.12g}', f'C1 c 0 {C:.12g}'], f0)
vc = lib.v['c'][0]
assert abs(abs(vc) - Q) < 1e-6, 'voltage multiplies by Q'

sim = circuit_tran(['V1 a 0 sin(0,1,1meg)', f'R1 a b {R:.12g}', f'L1 b c {L:.12g}', f'C1 c 0 {C:.12g}'], 5e-9, 300e-6)
out = sim.v['c']
print(f'amplitude after {300} cycles: {np.max(out[-401:]):.1f} V, steady value {Q} V')
assert abs(np.max(out[-401:]) - Q) / Q < 0.02, 'simulation'
print('all checks passed')
```

```text
amplitude after 300 cycles: 100.0 V, steady value 100 V
all checks passed
```

```python
plt.figure()
plt.plot(sim.t[::12] * 1e6, out[::12], color=BLUE)
plt.xlabel('time (us)'); plt.ylabel('capacitor voltage (V)'); plt.title('Q = 100: it takes about Q cycles to build up')
plt.show()
```

![Figure 3](lesson.py_images/cell-010-1.png)

### Answer

One tuned circuit with $Q$ = 100 lets the neighbour station through at 49%: not enough. $Q$ = 300 reduces it to 18%. Radios use several tuned circuits, or move all stations to one fixed frequency and filter there.

## Limits

- **Coil losses rise with frequency**, so $Q$ is not constant; real air or ferrite coils give 50 to 300.
- **The load across the circuit lowers $Q$** (chapter 1.4 in another form).
- **High $Q$ also means slow**: the circuit needs about $Q$ cycles to follow a change.
- Formula (3) is an approximation near resonance.

## Exercises

1. A circuit resonates at 10 kHz with $L$ = 10 mH. Which $C$?
2. With $R$ = 20 Ω, what is its $Q$ and bandwidth?
3. With 1 V in, what is the capacitor voltage at resonance?

### Solutions

```python
Cx = 1 / ((2 * np.pi * 1e4)**2 * 10e-3)
print(f'1.  {1e9*Cx:.1f} nF')
Qx = 2 * np.pi * 1e4 * 10e-3 / 20
print(f'2.  Q = {Qx:.1f}, {1e4/Qx:.0f} Hz')
print(f'3.  {Qx:.1f} V')
```

```text
1.  25.3 nF
2.  Q = 31.4, 318 Hz
3.  31.4 V
```

## Summary

- $\omega_0 = 1/\sqrt{LC}$.
- $Q = \omega_0 L/R$; bandwidth $f_0/Q$.
- At resonance the voltages on L and C are $Q$ times the source.

**Next:** [chapter 3.7](../07-decibels-and-logarithmic-scales/lesson.m.md) gives a scale on which such curves become readable.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The radio numbers are made up for this lesson.
