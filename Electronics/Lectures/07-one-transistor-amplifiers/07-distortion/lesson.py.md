# 7.7 Distortion

**Question.** A sine goes into the amplifier. What else comes out, and how much?

**You need:** [chapter 5.6](../../05-diodes/06-small-signals/lesson.m.md), [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md) and [chapter 7.3](../03-emitter-degeneration/lesson.m.md). **You get:** harmonics, total harmonic distortion measured with the FFT, and what degeneration does to it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A$ | input amplitude | 1 to 10 mV |
| $H_k$ | amplitude of harmonic $k$ | |
| $R_e$ | unbypassed emitter resistance | 0 or 100 Ω |

```python
from circuits import schematic

schematic([
    'wire 0,4.5 3,4.5',
    'resistor 3,4.5 3,3 R_C',
    'npn 3,2',
    'wire 0,2 2,2',
    'resistor 3,1 3,-0.5 R_e',
], 'The stage under test')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

$$\mathrm{THD} = \frac{\sqrt{H_2^2 + H_3^2 + \dots}}{H_1} \tag{1}$$

For the exponential characteristic, $H_2/H_1 \approx A/(4V_t)$. Degeneration reduces the part of the signal across the junction by $1+g_mR_e$ **and** the curvature by the same feedback, so roughly

$$\frac{H_2}{H_1} \approx \frac{A}{4V_t\,(1+g_mR_e)^2} \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc, circuit_tran

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
def measure(re, A):
    net = ['V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', f'R4 e m {re:g}', f'R7 m 0 {1000 - re:g}', 'Q1 c b e npn bf=150']
    d = circuit_dc(net)
    ac = net + [f"C3 m 0 1000u ic={d.v['m']:.9g}", f'V2 s 0 sin(0,{A:.9g},1k)', f"C1 s b 100u ic={-d.v['b']:.9g}"]
    t = circuit_tran(ac, 1e-6, 3e-3)
    o = t.v['c'][2001:3001]          # the third period, 1000 samples
    X = np.abs(np.fft.fft(o - np.mean(o)))
    return X[1:6] / X[1], o

h0, o0 = measure(0.001, 5e-3)
h1, o1 = measure(100, 5e-3)
print(f'5 mV, no degeneration: H2 {100*h0[1]:.2f}%, H3 {100*h0[2]:.3f}%, THD {100*np.linalg.norm(h0[1:]):.2f}%')
print(f'5 mV, Re = 100 ohm:    H2 {100*h1[1]:.3f}%, THD {100*np.linalg.norm(h1[1:]):.3f}%')
```

```text
5 mV, no degeneration: H2 4.83%, H3 0.135%, THD 4.83%
5 mV, Re = 100 ohm:    H2 0.122%, THD 0.122%
```

```python
n = np.arange(2, 6)
plt.figure()
plt.semilogy(n, 100*h0[1:5], 'o-', color=ORANGE, linewidth=2, label='Re = 0')
plt.semilogy(n, 100*h1[1:5], 's-', color=BLUE, linewidth=2, label='Re = 100 ohm')
plt.xlabel('harmonic number'); plt.legend(); plt.ylabel('per cent of the fundamental'); plt.title('Harmonics 2 to 5 at 5 mV')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```python
amps = np.array([1, 2, 5, 10]) * 1e-3
thd = np.array([100*np.linalg.norm(measure(0.001, a)[0][1:]) for a in amps])
plt.figure()
plt.plot(1e3*amps, thd, 'o-', color=BLUE, linewidth=2, label='simulation')
plt.plot(1e3*amps, 100*amps/(4*Vt), '--', color=ORANGE, label='A/(4 Vt)')
plt.legend(loc='upper left'); plt.xlabel('input amplitude (mV)'); plt.ylabel('THD (%)'); plt.title('Distortion grows with the signal')
plt.show()
```

![Figure 3](lesson.py_images/cell-008-1.png)

## Check

The rule $A/4V_t$ for small amplitude; degeneration must improve THD by much more than it reduces gain alone.

```python
assert abs(thd[0]/100/(amps[0]/(4*Vt)) - 1) < 0.1, 'rule'
bias = circuit_dc(['V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', 'R4 e 0 1k', 'Q1 c b e npn bf=150'])
F = 1 + bias.current['Q1']/Vt*100
ratio = h0[1] / h1[1]
print(f'ratio = {ratio:.4f}')
assert ratio > 0.6*F**2 and ratio < 1.6*F**2, '(2)'
print('all checks passed')
```

```text
ratio = 39.5108
all checks passed
```

### Answer

Harmonics, mainly the second: about 5% of the signal at 5 mV without degeneration, and dozens of times less with 100 Ω in the emitter.

## Limits

- **THD says nothing about intermodulation**, which the ear notices more.
- **The numerical method adds its own error**: keep the time step small and use whole periods (chapter 3.10).

## Exercises

1. Predicted $H_2/H_1$ at 3 mV?
2. THD if $H_2 = 3$%, $H_3 = 4$%?
3. Why does a differential pair have almost no second harmonic? (chapter 8.7)

### Solutions

```python
print(f'1.  {100*3e-3/(4*Vt):.1f}%')
print(f'2.  {np.linalg.norm([3, 4]):.0f}%')
print('3.  its characteristic is symmetric, so even terms cancel')
```

```text
1.  2.9%
2.  5%
3.  its characteristic is symmetric, so even terms cancel
```

## Summary

- Curvature makes harmonics.
- Measure with the FFT over whole periods.
- Feedback reduces them.

**Next:** [chapter 7.8](../08-noise/lesson.m.md): what comes out with no signal at all.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
