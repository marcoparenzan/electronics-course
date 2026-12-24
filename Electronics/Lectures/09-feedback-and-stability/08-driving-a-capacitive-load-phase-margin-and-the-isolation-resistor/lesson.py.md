# 9.8 Driving a capacitive load: phase margin and the isolation resistor

**Question.** An op-amp follower that is perfectly stable on a resistor rings, or oscillates, when it drives a cable or a large decoupling capacitor. Its own output resistance and the load capacitance add a pole inside the loop. How much phase margin is left for each load capacitance, and how does a small resistor in series with the load bring it back?

**You need:** [lesson 9.6](../06-gain-margin-and-phase-margin/lesson.m.md) (phase margin) and [lesson 9.7](../07-compensation/lesson.m.md) (compensation). **You get:** the crossover frequency and the phase margin of a follower for loads from 0 to 100 nF, the margin with an isolation resistor of 0 to 100 Ω on a 10 nF load, and the loop gain curves.

## The circuit

An op-amp with a single-pole open-loop gain and an open-loop output resistance $R_o$ is wired as a voltage follower. The load is a capacitor $C_L$. In the second circuit a resistor $R_{iso}$ sits between the op-amp output and the load, and the feedback is taken *at the load*, so the DC accuracy at the load is kept.

| Symbol | Meaning | Value |
|---|---|---|
| $A_0$ | DC open-loop gain | $10^5$ |
| GBW | gain-bandwidth product | 10 MHz |
| $R_o$ | open-loop output resistance | 50 Ω |
| $C_L$ | load | 0, 100 pF, 1 nF, 10 nF, 100 nF |
| $R_{iso}$ | isolation resistor (with 10 nF) | 0, 10, 22, 50, 100 Ω |

The values are **chosen for the lesson**.

## Equations

The open-loop gain has one pole at $f_a = \mathrm{GBW}/A_0$ = 100 Hz. Seen from the feedback point, $R_o$ (plus $R_{iso}$) and $C_L$ form a low-pass divider; with the feedback at the load and $R_{iso}$ in series it also has a zero:

$$T(f) = \frac{A_0}{1 + jf/f_a}\cdot\frac{1 + jf/f_z}{1 + jf/f_p}, \qquad f_p = \frac{1}{2\pi(R_o + R_{iso})C_L}, \quad f_z = \frac{1}{2\pi R_{iso} C_L} \tag{1}$$

Without $R_{iso}$ there is no zero. The crossover frequency $f_c$ is where $|T| = 1$, found by bisection, and the phase margin is

$$\varphi_m = 180° + \angle T(f_c) = 180° - \arctan\frac{f_c}{f_a} - \arctan\frac{f_c}{f_p} + \arctan\frac{f_c}{f_z} \tag{2}$$

A margin of 45° gives a step response with about 25 % overshoot; below 30° the ringing is severe.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

def tmag(f, A0, fa, Ro, Ri, CL):
    return A0/np.sqrt(1 + (f/fa)**2)*np.sqrt(1 + (2*np.pi*f*Ri*CL)**2)/np.sqrt(1 + (2*np.pi*f*(Ro + Ri)*CL)**2)

def margin1(A0, fa, Ro, Ri, CL):
    lo, hi = 1, 1e9
    for it in range(100):
        fc = np.sqrt(lo*hi)
        if tmag(fc, A0, fa, Ro, Ri, CL) > 1: lo = fc
        else: hi = fc
    pm = 180 - np.degrees(np.arctan(fc/fa)) - np.degrees(np.arctan(2*np.pi*fc*(Ro + Ri)*CL)) + np.degrees(np.arctan(2*np.pi*fc*Ri*CL))
    return fc, pm

A0 = 1e5; fa = 100; Ro = 50
print('CL (nF)  pole (MHz)  crossover (MHz)  phase margin (deg)')
for CL in (0, 0.1e-9, 1e-9, 10e-9, 100e-9):
    fc, pm = margin1(A0, fa, Ro, 0, CL)
    fp = np.inf if CL == 0 else 1/(2*np.pi*Ro*CL)
    print(f'{CL*1e9:<7g}  {fp/1e6:<10.3f}  {fc/1e6:<15.3f}  {pm:.1f}')
print('with 10 nF and feedback at the load')
print('Riso (ohm)  pole (kHz)  zero (kHz)  crossover (MHz)  phase margin (deg)')
for Ri in (0, 10, 22, 50, 100):
    fc, pm = margin1(A0, fa, Ro, Ri, 10e-9)
    fz = np.inf if Ri == 0 else 1/(2*np.pi*Ri*10e-9)
    print(f'{Ri:<10g}  {1/(2*np.pi*(Ro + Ri)*10e-9)/1e3:<10.1f}  {fz/1e3:<10.1f}  {fc/1e6:<15.3f}  {pm:.1f}')
f = np.logspace(4, 8, 400)
plt.figure()
plt.semilogx(f, 20*np.log10(tmag(f, A0, fa, Ro, 0, 0)), color=(0.55, 0.55, 0.55), lw=2)
plt.semilogx(f, 20*np.log10(tmag(f, A0, fa, Ro, 0, 10e-9)), color=(0.922, 0.408, 0.204), lw=2)
plt.semilogx(f, 20*np.log10(tmag(f, A0, fa, Ro, 50, 10e-9)), color=(0.165, 0.471, 0.839), lw=2)
plt.semilogx([1e4, 1e8], [0, 0], '--', color=(0.55, 0.55, 0.55), lw=1)
plt.xlabel('frequency (Hz)'); plt.ylabel('loop gain (dB)')
plt.title('Loop gain: no load (gray), 10 nF (orange), 10 nF with 50 ohm (blue)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
CL (nF)  pole (MHz)  crossover (MHz)  phase margin (deg)
0        inf         10.000           90.0
0.1      31.831      9.576            73.3
1        3.183       5.212            31.4
10       0.318       1.770            10.2
100      0.032       0.564            3.2
with 10 nF and feedback at the load
Riso (ohm)  pole (kHz)  zero (kHz)  crossover (MHz)  phase margin (deg)
0           318.3       inf         1.770            10.2
10          265.3       1591.5      2.081            59.9
22          221.0       723.4       3.128            81.0
50          159.2       318.3       5.008            88.2
100         106.1       159.2       6.668            89.5
```

Unloaded, the follower crosses over at 10 MHz with **90°** of margin. 100 pF puts the output pole at 31.8 MHz and leaves 73.3°; 1 nF puts it at 3.18 MHz, *below* the crossover, and leaves **31.4°**; 10 nF leaves 10.2° and 100 nF only 3.2°: the circuit rings for a long time or oscillates. With 10 nF and the feedback taken at the load, an isolation resistor adds a zero that cancels most of the pole's phase: 10 Ω gives **59.9°**, 22 Ω 81.0°, 50 Ω 88.2°.

## Check

```python
import numpy as np
lo, hi = 1, 1e9
for it in range(100):
    fc = np.sqrt(lo*hi)
    if 1e5/np.sqrt(1 + (fc/100)**2)/np.sqrt(1 + (2*np.pi*fc*50*1e-9)**2) > 1: lo = fc
    else: hi = fc
assert abs(180 - np.degrees(np.arctan(fc/100)) - np.degrees(np.arctan(2*np.pi*fc*50*1e-9)) - 31.4) < 0.1, 'margin with 1 nF'
assert abs(1/(2*np.pi*50*1e-9) - 3.183e6) < 1e3, 'output pole with 1 nF'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The op-amp's output resistance and the load capacitance form a low-pass filter *inside* the feedback loop. As long as its pole lies well above the crossover frequency it costs little; once the load is large enough to bring the pole near or below the crossover, its extra 90° of lag eats the phase margin, and the follower, the most demanding configuration because its loop gain is the largest, rings or oscillates. A resistor of a few tens of ohms in series with the load fixes it: with the feedback taken at the load, it adds a zero that gives the phase back, and the DC accuracy at the load is unchanged. The price is a slower response at the load, which now charges through $R_o + R_{iso}$. Other remedies are op-amps specified for capacitive loads, a lower loop gain (a higher closed-loop gain), or an "in-loop" compensation with a small capacitor from the output to the inverting input.

## Limits

- The op-amp is a single pole and a resistance; real ones have more poles above the GBW, which lower every margin further.
- $R_o$ is taken as constant; in many op-amps it depends on the output current and the frequency.
- A cable is not a lumped capacitor once its delay is comparable with the rise time (lesson 19.1).
- Feedback at the load with $R_{iso}$ makes a second path; with a large $R_{iso}$ and large $C_L$, a small capacitor from the op-amp output to the inverting input is usually added to keep the loop stable at high frequency.
- The phase margin is a single number; the overshoot depends on the whole response.

## Exercises

1. What is the phase margin with a 470 pF load and no isolation resistor?
2. Which isolation resistor gives about 60° on a 1 nF load?
3. With the feedback taken at the op-amp output instead, what DC error does a 50 Ω resistor give at a 1 mA load current?

### Solutions

1. 44.2°, with the crossover at 6.97 MHz.
2. About 22 Ω (58.4°); 33 Ω gives 67.2°.
3. $1\,\mathrm{mA}\cdot50\,\Omega = 50$ mV, outside the loop and not corrected; that is why the feedback is taken at the load.
