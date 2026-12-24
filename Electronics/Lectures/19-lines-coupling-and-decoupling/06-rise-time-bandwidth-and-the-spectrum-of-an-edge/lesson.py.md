# 19.6 Rise time, bandwidth and the spectrum of an edge

**Question.** A clock of only 10 MHz can disturb a radio at 300 MHz and needs a careful board: why? How is the rise time of an edge tied to a bandwidth, what does a 100 MHz oscilloscope show of a 2 ns edge, and how long may a trace be before the edge sees it as a line?

**You need:** [lesson 19.1](../01-when-a-wire-is-a-line/lesson.m.md) (a wire as a line) and [lesson 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md) (Fourier series). **You get:** the rule $t_r\cdot BW = 0.35$ from an RC step, the rise time of stages in cascade and of an oscilloscope measurement, the harmonics of a 10 MHz clock with fast and slow edges, and the critical length of a trace.

## The circuit

A clock of 10 MHz with a duty of 50 % and edges of 1 ns or 5 ns drives a trace on a board; a probe and an oscilloscope look at it.

| Symbol | Meaning | Value |
|---|---|---|
| $f$ | clock | 10 MHz, duty 50 % |
| $t_r$ | edge, 10–90 % | 1 ns and 5 ns |
| scope | bandwidth | 100 MHz |
| edge under test | | 2 ns |
| $v$ | speed on the board | 15 cm/ns |
| $A$ | amplitude | 3.3 V |

The values are **chosen for the lesson**.

## Equations

**RC step.** The output of an RC low-pass rises as $1 - e^{-t/RC}$; from 10 % to 90 % it takes $t_r = RC\ln 9 = 2.197\,RC$, and with $BW = 1/(2\pi RC)$:

$$t_r\cdot BW = \frac{\ln 9}{2\pi} = 0.35 \tag{1}$$

**Cascade.** The rise times of stages in series add roughly in quadrature (exact for Gaussian responses):

$$t_{r,tot} \approx \sqrt{t_{r1}^2 + t_{r2}^2 + \dots} \tag{2}$$

**Spectrum of a trapezoid** of period $T$, duty $d$ and edge $t_r$: the harmonic $n$ has the amplitude

$$c_n = 2Ad\,\left|\frac{\sin(n\pi d)}{n\pi d}\right|\,\left|\frac{\sin(n\pi t_r/T)}{n\pi t_r/T}\right| \tag{3}$$

which falls as $1/n$ (−20 dB/decade) up to $f = 1/(\pi t_r)$ and as $1/n^2$ (−40 dB/decade) above: the *edge*, not the clock, sets the high-frequency content.

**Critical length.** An edge occupies $l = v\,t_r$ on the trace; a trace longer than about $l/6$ behaves as a line.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

print(f'RC step: t_r * BW = ln 9 / (2 pi) = {np.log(9)/(2*np.pi):.4f}')
print()
print('stages of 1 ns   total rise (ns)')
for n in (1, 2, 4, 9):
    print(f'{n:<15d}  {np.sqrt(n)*1:.2f}')
trs = 0.35/100e6
print(f'scope of 100 MHz: own rise {trs*1e9:.1f} ns; a 2 ns edge shows as {np.sqrt(2**2 + (trs*1e9)**2):.2f} ns')
print()
T = 100e-9; d = 0.5; A = 3.3
print('harmonic  f (MHz)  tr = 1 ns (dBV)  tr = 5 ns (dBV)')
for n in (1, 3, 9, 15, 31, 63):
    x1 = n*np.pi*d; s1 = abs(np.sin(x1)/x1)
    y1 = n*np.pi*1e-9/T; y5 = n*np.pi*5e-9/T
    c1 = 2*A*d*s1*abs(np.sin(y1)/y1); c5 = 2*A*d*s1*abs(np.sin(y5)/y5)
    print(f'{n:<8d}  {n*10:<7.0f}  {20*np.log10(c1/np.sqrt(2)):<15.1f}  {20*np.log10(c5/np.sqrt(2)):.1f}')
print(f'corner of the edge: 1/(pi tr) = {1/(np.pi*1e-9)/1e6:.0f} MHz (1 ns) and {1/(np.pi*5e-9)/1e6:.0f} MHz (5 ns)')
print()
for tr in (1e-9, 5e-9):
    print(f'edge {tr*1e9:.0f} ns: occupies {15*tr*1e9:.0f} cm, critical length {15*tr*1e9/6:.1f} cm')
n = np.arange(1, 200, 2)
x = n*np.pi*d
e1 = 2*A*d*np.abs(np.sin(x)/x)*np.abs(np.sin(n*np.pi*1e-9/T)/(n*np.pi*1e-9/T))
e5 = 2*A*d*np.abs(np.sin(x)/x)*np.abs(np.sin(n*np.pi*5e-9/T)/(n*np.pi*5e-9/T))
plt.figure()
plt.semilogx(n*10, 20*np.log10(e1/np.sqrt(2)), 'o', color=(0.165, 0.471, 0.839))
plt.semilogx(n*10, 20*np.log10(e5/np.sqrt(2) + 1e-9), 'o', color=(0.922, 0.408, 0.204))
plt.xlabel('frequency (MHz)'); plt.ylabel('harmonic (dBV)')
plt.title('10 MHz clock: edges of 1 ns (blue) and 5 ns (orange)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
RC step: t_r * BW = ln 9 / (2 pi) = 0.3497

stages of 1 ns   total rise (ns)
1                1.00
2                1.41
4                2.00
9                3.00
scope of 100 MHz: own rise 3.5 ns; a 2 ns edge shows as 4.03 ns

harmonic  f (MHz)  tr = 1 ns (dBV)  tr = 5 ns (dBV)
1         10       3.4              3.4
3         30       -6.1             -6.4
9         90       -15.8            -18.8
15        150      -20.4            -30.5
31        310      -27.8            -40.2
63        630      -39.2            -59.3
corner of the edge: 1/(pi tr) = 318 MHz (1 ns) and 64 MHz (5 ns)

edge 1 ns: occupies 15 cm, critical length 2.5 cm
edge 5 ns: occupies 75 cm, critical length 12.5 cm
```

An RC step gives $t_r\cdot BW = 0.3497$, the rule of 0.35. Four stages of 1 ns make an edge of about 2.00 ns, nine stages 3.00 ns. A 100 MHz oscilloscope has a rise time of its own of 3.5 ns, so a 2 ns edge appears as **4.03 ns**: the instrument is slower than the signal. The 10 MHz clock has the same fundamental (3.4 dBV) whatever the edge, but at 310 MHz the harmonic is −27.8 dBV with 1 ns edges and −40.2 dBV with 5 ns edges, **12.4 dB less**; at 630 MHz the difference is 20.1 dB. The spectrum bends down at 318 MHz for the 1 ns edge and at 64 MHz for the 5 ns edge. An edge of 1 ns occupies 15 cm of trace, so a trace longer than **2.5 cm** behaves as a line; with 5 ns the limit is 12.5 cm.

## Check

```python
assert abs(np.log(9)/(2*np.pi) - 0.3497) < 1e-4, 'rule of 0.35'
assert abs(np.sqrt(4 + 3.5**2) - 4.03) < 0.005, 'scope'
n = 31; x = n*np.pi*d
c1 = 2*A*d*abs(np.sin(x)/x)*abs(np.sin(n*np.pi*1e-9/T)/(n*np.pi*1e-9/T))
c5 = 2*A*d*abs(np.sin(x)/x)*abs(np.sin(n*np.pi*5e-9/T)/(n*np.pi*5e-9/T))
assert abs(20*np.log10(c1/c5) - 12.4) < 0.05, 'edge and harmonics'
assert abs(15*1/6 - 2.5) < 1e-9, 'critical length'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The speed of a digital signal is in its *edges*, not in its clock: an edge of $t_r$ carries frequencies up to about $0.35/t_r$ (the bandwidth that a circuit needs to pass it) and its spectrum falls only at 20 dB per decade up to $1/(\pi t_r)$. So a clock of 10 MHz with edges of 1 ns has strong harmonics at hundreds of megahertz, and slowing the edges to 5 ns, when the timing allows it, removes 12 dB at 300 MHz for free (a series resistor or a slow-slew output setting). The same edge decides when a trace is a line ($l = vt_r/6$, 2.5 cm for 1 ns) and what an instrument can show: an oscilloscope must be three to five times faster than the edge it measures, otherwise it shows its own rise time.

## Limits

- The rule 0.35 is exact for a first-order system; a system with overshoot has a product between 0.35 and 0.45.
- The quadrature sum is exact only for Gaussian responses; it is a good estimate for cascades of similar stages.
- The spectrum is that of an ideal trapezoid; real edges are rounded (which lowers the high harmonics more) and the rise and fall can differ (which adds even harmonics).
- The critical length $l/6$ is a rule of thumb; the tolerated reflection depends on the logic family and the margins.
- The emission depends on the current loops and the cables (lesson 21.9), not only on the spectrum of the voltage.

## Exercises

1. What bandwidth does an amplifier need to pass an edge of 10 ns?
2. A 200 MHz scope with a 200 MHz probe measures an edge of 3 ns: what does it show?
3. What is the critical length of a trace for an edge of 0.3 ns?

### Solutions

1. $0.35/10\,\mathrm{ns} = 35$ MHz.
2. Each has $0.35/200\,\mathrm{MHz} = 1.75$ ns: $\sqrt{3^2 + 1.75^2 + 1.75^2} = 3.88$ ns.
3. $15\cdot0.3/6 = 0.75$ cm: on a fast board every trace is a line.
