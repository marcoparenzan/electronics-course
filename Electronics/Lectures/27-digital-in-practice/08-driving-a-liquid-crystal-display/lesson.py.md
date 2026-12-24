# 27.8 Driving a liquid crystal display

**Question.** A liquid crystal display draws microamperes, which is why calculators and thermostats run for years on a cell. But the crystal must never see DC, and a display with many digits cannot have a wire per segment. How is it driven with AC, what happens to the contrast when several rows share the same segment lines (multiplexing), and why can a passive matrix not have hundreds of rows?

**You need:** [lesson 27.7](../07-multiplexed-led-displays/lesson.m.md) (multiplexed LED displays) and [lesson 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) (rms values). **You get:** the rms voltage on a lit and an unlit segment for 1 to 64 multiplexed rows, the best bias for each, the ratio between them, the drive voltage that keeps unlit segments dark, and the time each row is selected.

## The circuit

A segment is a capacitor: the liquid crystal between a segment electrode and a common (backplane) electrode. It turns dark when the **rms** voltage across it exceeds a threshold, whatever the sign. In a **static** display each segment has its own line and the backplane gets a square wave; a lit segment gets the inverted square wave, an unlit one the same wave, so they see $V$ or 0, with no DC. In a **multiplexed** display with $N$ backplanes (duty $1/N$), each segment line serves $N$ segments; the drivers use voltage levels at fractions $1/a$ of $V$ (the "bias") so that a selected segment sees the full $V$ during its row's slot and only $V/a$ in the others.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{th}$ | rms threshold of the crystal | 1.5 V |
| $N$ | multiplexed rows | 1, 2, 3, 4, 8, 16, 64 |
| frame rate | complete refresh | 64 Hz |

The values are **chosen for the lesson**.

## Equations

With $N$ rows and bias $1/a$, a lit segment sees $V$ during its slot and $V/a$ in the other $N-1$; an unlit one sees $V(a-2)/a$ during its slot and $V/a$ elsewhere:

$$V_{on} = \frac{V}{a}\sqrt{\frac{a^2 + N - 1}{N}}, \qquad V_{off} = \frac{V}{a}\sqrt{\frac{(a-2)^2 + N - 1}{N}} \tag{1}$$

The ratio $V_{on}/V_{off}$ is largest for $a = \sqrt N + 1$, where it becomes

$$\frac{V_{on}}{V_{off}} = \sqrt{\frac{\sqrt N + 1}{\sqrt N - 1}} \tag{2}$$

which tends to 1 as $N$ grows: lit and unlit segments see almost the same voltage. The drive voltage is chosen so that unlit segments sit just at the threshold, $V_{off} = V_{th}$. Each row is selected for $1/(N f_{frame})$, and the polarity is inverted every frame so the average is zero.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

Vth = 1.5; ff = 64
print('rows  bias 1/a  Von/Voff  drive V (V)  Von (V rms)  row time (ms)')
for N in (1, 2, 3, 4, 8, 16, 64):
    if N == 1:
        print(f'{N:<4d}  {"static":<8s}  {"inf":<8s}  {Vth*1.5:<11.2f}  {Vth*1.5:<11.2f}  {1e3/ff:.2f}')
    else:
        a = np.sqrt(N) + 1
        von = np.sqrt((a**2 + N - 1)/N)/a; voff = np.sqrt(((a - 2)**2 + N - 1)/N)/a
        V = Vth/voff
        print(f'{N:<4d}  {1/a:<8.3f}  {von/voff:<8.3f}  {V:<11.2f}  {V*von:<11.2f}  {1e3/(N*ff):.3f}')
a = 3; N = 4
print(f'common choice 1/4 duty, 1/3 bias: ratio {np.sqrt((a**2 + N - 1)/N)/np.sqrt(((a - 2)**2 + N - 1)/N):.3f}')
Nv = np.logspace(0.31, 2.5, 200)
plt.figure()
plt.semilogx(Nv, np.sqrt((np.sqrt(Nv) + 1)/(np.sqrt(Nv) - 1)), color=(0.165, 0.471, 0.839), lw=2)
plt.semilogx([2, 316], [1, 1], '--', color=(0.55, 0.55, 0.55), lw=1)
plt.xlabel('multiplexed rows N'); plt.ylabel('Von / Voff')
plt.title('Passive LCD: best selection ratio (blue) against the number of rows; 1 = no contrast (gray)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
rows  bias 1/a  Von/Voff  drive V (V)  Von (V rms)  row time (ms)
1     static    inf       2.25         2.25         15.62
2     0.414     2.414     4.73         3.62         7.812
3     0.366     1.932     4.46         2.90         5.208
4     0.333     1.732     4.50         2.60         3.906
8     0.261     1.447     5.05         2.17         1.953
16    0.200     1.291     6.12         1.94         0.977
64    0.111     1.134     10.21        1.70         0.244
common choice 1/4 duty, 1/3 bias: ratio 1.732
```

A static display gives a lit segment the full drive (here 2.25 V rms, 1.5 times the threshold) and an unlit one zero: unlimited contrast. Multiplexed, the unlit segments are no longer at zero. With 4 rows and the best bias, 1/3, a lit segment gets **1.73 times** the rms voltage of an unlit one; driving at 4.50 V puts the unlit segments exactly at the 1.5 V threshold and the lit ones at 2.60 V. With 16 rows the ratio falls to 1.29, with 64 rows to **1.13**: the lit segments get only 13 % more than the dark ones, and each row is selected for only 0.24 ms per frame. The common 1/4 duty, 1/3 bias drive of small displays is exactly the optimum.

## Check

```python
import numpy as np
N = 4; a = np.sqrt(N) + 1
assert abs(a - 3) < 1e-12, 'best bias for 4 rows'
von = np.sqrt((a**2 + N - 1)/N)/a; voff = np.sqrt(((a - 2)**2 + N - 1)/N)/a
assert abs(von/voff - np.sqrt(3)) < 1e-12 and abs(1.5/voff - 4.5) < 1e-9, 'ratio and drive'
assert abs(np.sqrt(9/7) - 1.134) < 0.001, 'ratio for 64 rows'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A liquid crystal responds to the rms voltage and is damaged by DC, so it is driven with square waves of opposite phase on its two electrodes, inverted every frame; it draws only the current that charges its capacitance, microamperes. Multiplexing lets $N$ rows share the segment lines, but each segment then receives some voltage even when it should be off, because the waveforms meant for the other rows pass through it. The best the drive can do is a ratio of $\sqrt{(\sqrt N + 1)/(\sqrt N - 1)}$ between on and off, and that ratio approaches 1 as rows are added: the crystal's response is not sharp enough to tell 1.13 from 1, so contrast and viewing angle collapse. This is why passive displays stop at a few dozen rows (with special "supertwisted" crystals with a steeper response, a few hundred), and why large screens put a transistor at every pixel (active matrix), which holds the voltage for the whole frame.

## Limits

- The crystal is a threshold on the rms voltage; its real response is a smooth curve that also depends on temperature, so the drive voltage is usually adjusted with temperature (a contrast setting).
- The rms voltages assume ideal square waves; the resistance of the transparent electrodes rounds the edges and lowers the voltage at the far end of a row.
- The frame rate must stay above about 30 Hz to avoid flicker and well below the crystal's response limits.
- The static drive voltage of 1.5 times the threshold is a choice for the lesson.
- Backlights, reflective and transflective types, and colour filters are not treated.

## Exercises

1. What are the best bias and the ratio with 9 rows?
2. With 4 rows and a bias of 1/2 instead of 1/3, what is the ratio?
3. How long is each row selected with 8 rows at 64 Hz?

### Solutions

1. $a = 4$, bias 1/4, ratio $\sqrt{4/2} = 1.414$.
2. $V_{on} = \tfrac V2\sqrt{7/4}$, $V_{off} = \tfrac V2\sqrt{3/4}$, ratio 1.528, worse than 1.732.
3. $1/(8\cdot64) = 1.95$ ms.
