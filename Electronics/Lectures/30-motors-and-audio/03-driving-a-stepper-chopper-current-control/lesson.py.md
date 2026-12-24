# 30.3 Driving a stepper: supply voltage, chopper and back EMF

**Question.** The winding of a stepper is an inductance with a resistance: how fast does its current reach the rated value when the supply is much higher than the rated voltage, and how does a chopper hold it there? At what frequency does the chopper run with slow and with fast decay? What fraction of the rated current is reached in a step as the speed grows and the back EMF takes its part of the voltage, with a supply of 12 V and of 24 V?

**You need:** [chapter 30.2](../02-kinds-of-stepper-motors/lesson.m.md) (kinds of stepper motors) and [chapter 2.4](../../02-circuits-with-memory/04-rl-and-the-voltage-kick/lesson.m.md) (RL and the voltage kick). **You get:** the rise time of the current with 4.2 V, 12 V and 24 V, a simulation of the chopper with a hysteresis band, its frequency with slow and fast decay, and the fraction of the current reached in half a step against the step rate.

## The circuit

One winding fed by a bridge that switches the supply on and off to keep the current in a band around the rated value; the decay is through a diode and the switch (slow) or through the supply (fast).

| Symbol | Meaning | Value |
|---|---|---|
| $R$, $L$ | winding | 1.5 Ω, 3 mH |
| $I_n$ | rated current | 2.8 A (so the rated voltage is 4.2 V) |
| $V_s$ | supply | 4.2, 12 and 24 V |
| band | chopper hysteresis | ±0.14 A (±5 %) |
| $k_e$ | back EMF constant | 0.143 V·s/rad (holding torque / current) |
| steps | per revolution | 200 |

The values are **chosen for the lesson**; the data sheet of the motor and of the driver give the real ones.

## Equations

**Rise.** With a supply $V_s$ the current is $i(t) = (V_s/R)(1 - e^{-t/\tau})$, $\tau = L/R = 2$ ms, and the time to reach $I_n$ is

$$t_r = -\tau\ln\!\left(1 - \frac{I_nR}{V_s}\right) \tag{1}$$

which falls from 4.6 ms (for 90 % at the rated voltage) to a fraction of a millisecond when $V_s \gg I_nR$.

**Chopper.** With the supply on, $di/dt = (V_s - iR)/L$; with slow decay off, $di/dt = -iR/L$; with fast decay, $di/dt = -(V_s + iR)/L$. The chopper frequency for a band $\Delta i$ is $1/(t_{on} + t_{off})$ with $t = \Delta i/|di/dt|$.

**Back EMF.** At $f$ steps per second the rotor turns at $\omega = 2\pi f/S$ and the winding sees $e = k_e\omega$ against the supply. In half a step ($T/2 = 1/2f$) the current reaches

$$i = \frac{V_s - e}{R}\left(1 - e^{-T/2\tau}\right) \tag{2}$$

and the torque follows the current.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

R = 1.5; L = 3e-3; In = 2.8; tau = L/R
print('Vs (V)   time to reach 2.8 A (ms)')
for vs in (12, 24):
    print(f'{vs:6.0f}   {-tau*np.log(1 - In*R/vs)*1e3:12.3f}')
print(f'at the rated voltage 4.2 V: 90 % in {tau*np.log(10)*1e3:.2f} ms')

vs = 24; dt = 1e-6; lo = 0.95*In; hi = 1.05*In
for mode, name in ((1, 'slow'), (2, 'fast')):
    i = 0.0; on = True; edges = 0; tfirst = 0
    for k in range(1, 6001):
        if on:
            i += (vs - i*R)/L*dt
            if i >= hi: on = False
        else:
            if mode == 1: i -= i*R/L*dt
            else: i -= (vs + i*R)/L*dt
            if i <= lo:
                on = True
                if k*dt > 3e-3: edges += 1
        if tfirst == 0 and i >= lo: tfirst = k*dt
    print(f'{name} decay: reaches the band at {tfirst*1e3:.2f} ms, chopper {edges/3e-3/1e3:.1f} kHz')
print()
print('steps/s   emf (V)   current at 12 V (A)   at 24 V (A)')
ke = 0.143; S = 200
for f in (500, 1000, 2000, 3000):
    e = ke*2*np.pi*f/S
    i12 = min(max((12 - e)/R, 0)*(1 - np.exp(-1/(2*f)/tau)), In)
    i24 = min(max((24 - e)/R, 0)*(1 - np.exp(-1/(2*f)/tau)), In)
    print(f'{f:7d}   {e:7.1f}   {i12:19.2f}   {i24:11.2f}')
fv = np.linspace(100, 4000, 100)
ev = ke*2*np.pi*fv/S
c12 = np.minimum(np.maximum((12 - ev)/R, 0)*(1 - np.exp(-1/(2*fv)/tau)), In)/In
c24 = np.minimum(np.maximum((24 - ev)/R, 0)*(1 - np.exp(-1/(2*fv)/tau)), In)/In
plt.figure()
plt.plot(fv, c12, color=(0.165, 0.471, 0.839), lw=2)
plt.plot(fv, c24, color=(0.922, 0.408, 0.204), lw=2)
plt.xlabel('step rate (steps/s)'); plt.ylabel('current reached / rated')
plt.title('Current in half a step: 12 V and 24 V')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
Vs (V)   time to reach 2.8 A (ms)
    12          0.862
    24          0.385
at the rated voltage 4.2 V: 90 % in 4.61 ms
slow decay: reaches the band at 0.36 ms, chopper 4.0 kHz
fast decay: reaches the band at 0.36 ms, chopper 13.3 kHz

steps/s   emf (V)   current at 12 V (A)   at 24 V (A)
    500       2.2                  2.56          2.80
   1000       4.5                  1.11          2.80
   2000       9.0                  0.24          1.18
   3000      13.5                  0.00          0.56
```

At the rated voltage the current reaches 90 % in **4.61 ms**; with 12 V it reaches 2.8 A in **0.862 ms** and with 24 V in **0.385 ms**. The simulated chopper at 24 V enters its band after 0.36 ms and runs at **4.0 kHz** with slow decay and at **13.3 kHz** with fast decay. With the back EMF (4.5 V at 1 000 steps/s, 9.0 V at 2 000, 13.5 V at 3 000) and the current limited to the rated value by the chopper, half a step reaches 2.56, 1.11, 0.24 and 0 A with 12 V and 2.80, 2.80, **1.18** and **0.56 A** with 24 V at 500, 1 000, 2 000 and 3 000 steps/s: with 24 V the motor has its full current up to 1 000 steps/s, 42 % at 2 000 and 20 % at 3 000.

## Check

```python
assert abs(-tau*np.log(1 - In*R/12)*1e3 - 0.862) < 0.001 and abs(-tau*np.log(1 - In*R/24)*1e3 - 0.385) < 0.001 and abs(tau*np.log(10)*1e3 - 4.61) < 0.005, 'rise'
assert edges > 0 and abs(tfirst*1e3 - 0.36) < 0.03, 'band reached'
assert abs(ke*2*np.pi*2000/S - 9.0) < 0.05 and abs(min(max((24 - 9.0)/R, 0)*(1 - np.exp(-1/4000/tau)), In) - 1.18) < 0.02, 'back EMF'
assert abs(min(max((12 - ke*2*np.pi*3000/S)/R, 0)*(1 - np.exp(-1/6000/tau)), In)) < 1e-9, 'no current at 3000 with 12 V'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A winding fed at its rated voltage takes 4.6 ms to get its current, and a step of 1 ms would never reach it: the drive uses a supply many times the rated voltage (12 or 24 V for 4.2 V) so that the current rises in a fraction of a millisecond, and a **chopper** switches the bridge to hold the current at the rated value (equation 1 and the band of the simulation). The chopper frequency is a result of the band and of the decay: 4 kHz with slow decay (it is heard) against 13 kHz with fast decay, and the drivers use a fixed off-time or a longer one to keep it above hearing. At speed the back EMF takes its part of the voltage, and the current reached in a step falls (equation 2): a supply of 24 V holds the full torque up to 1 000 steps/s where 12 V holds it to about 500, and this is the shape of the pull-out curve of the previous chapter.

## Limits

- The winding is a constant $R$ and $L$; the inductance of a real motor changes with the position of the rotor and with saturation, and it depends on the current.
- The back EMF is taken as constant during the rise and proportional to the speed, with the constant that follows from the holding torque (a model, not the value of the data sheet).
- The chopper is an ideal hysteresis one; real drivers use a fixed off-time or a fixed frequency, with blanking time and a sense resistor whose drop is not here.
- The current is that of one winding at its peak; with two phases and microstepping the currents follow sine and cosine, and the decay mode is chosen for each part of the wave.
- Heating of the motor and of the driver at the chopped current (and the thermal limit of chapter 15.16) is not computed.

## Exercises

1. What is the time to reach 2.8 A with a supply of 36 V?
2. With fast decay, what is the chopper frequency for a band of ±10 % at 24 V?
3. At what step rate is the back EMF equal to the 24 V supply?

### Solutions

1. $-2\,\mathrm{ms}\cdot\ln(1 - 4.2/36) = 0.248$ ms.
2. The band is 0.56 A: $t_{on} = 0.56/6.6 = 85$ µs and $t_{off} = 0.56/9.4 = 60$ µs, so 6.9 kHz.
3. $e = 0.143\cdot2\pi f/200 = 24$ gives $f = 5\,342$ steps/s.
