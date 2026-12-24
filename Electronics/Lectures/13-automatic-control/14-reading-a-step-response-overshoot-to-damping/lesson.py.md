# 13.14 Reading a step response: from overshoot and peak time to damping and frequency

**Question.** A loop answers a step with a ring and a settle. Without a model, from the trace alone, how do you read the overshoot, the peak time, the rise time and the settling time, and turn them into the damping ratio and the natural frequency of an equivalent second-order system?

**You need:** [lesson 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md) (second-order systems) and [lesson 13.3](../03-step-response-and-steady-state-error/lesson.m.md) (step response). **You get:** the four figures of merit measured on a computed step response, the damping ratio and natural frequency recovered from them, the error of the recovery, and the table of overshoot against damping.

## The circuit

A closed loop whose step response is that of a second-order system with damping ratio $\zeta$ and natural frequency $\omega_n$ (unknown to the reader of the trace); the response is sampled at 10 kHz.

| Symbol | Meaning | Value |
|---|---|---|
| $\zeta$ | damping ratio (to be found) | 0.3 |
| $f_n$ | natural frequency (to be found) | 5 Hz |
| sampling | of the trace | 10 kHz, 2 s |
| tolerance | settling band | ±2 % |

The values are **chosen for the lesson**.

## Equations

For $\zeta < 1$ the unit step response is

$$y(t) = 1 - \frac{e^{-\zeta\omega_n t}}{\sqrt{1 - \zeta^2}}\sin\!\left(\omega_d t + \arccos\zeta\right), \qquad \omega_d = \omega_n\sqrt{1 - \zeta^2} \tag{1}$$

**Overshoot and peak time:**

$$M_p = e^{-\pi\zeta/\sqrt{1-\zeta^2}}, \qquad t_p = \frac{\pi}{\omega_d} \tag{2}$$

**Inverting them** from a measured trace:

$$\zeta = \frac{-\ln M_p}{\sqrt{\pi^2 + \ln^2 M_p}}, \qquad \omega_n = \frac{\pi}{t_p\sqrt{1 - \zeta^2}} \tag{3}$$

**Settling** within 2 %: about $4/(\zeta\omega_n)$. **Rise time** (10–90 %): about $1.8/\omega_n$ for moderate damping.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

z = 0.3; wn = 2*np.pi*5; wd = wn*np.sqrt(1 - z**2)
t = np.arange(0, 2.00001, 1e-4)
y = 1 - np.exp(-z*wn*t)/np.sqrt(1 - z**2)*np.sin(wd*t + np.arccos(z))
ip = int(np.argmax(y)); ym = y[ip]
Mp = ym - 1; tp = t[ip]
i10 = int(np.argmax(y >= 0.1)); i90 = int(np.argmax(y >= 0.9))
tr = t[i90] - t[i10]
out = np.nonzero(np.abs(y - 1) > 0.02)[0]
ts = t[out[-1] + 1]
print(f'measured: overshoot {100*Mp:.1f} %, peak time {tp*1e3:.1f} ms, rise time {tr*1e3:.1f} ms, settling (2 %) {ts*1e3:.0f} ms')
ze = -np.log(Mp)/np.sqrt(np.pi**2 + np.log(Mp)**2)
we = np.pi/(tp*np.sqrt(1 - ze**2))
print(f'recovered: zeta = {ze:.4f}, fn = {we/(2*np.pi):.4f} Hz (true 0.3 and 5)')
print(f'rules: settling 4/(zeta wn) = {4/(z*wn)*1e3:.0f} ms, rise 1.8/wn = {1.8/wn*1e3:.1f} ms')
print()
print('zeta   overshoot (%)   extremes beyond 2 %')
for zz in (0.1, 0.2, 0.3, 0.5, 0.7, 0.9):
    m = np.exp(-np.pi*zz/np.sqrt(1 - zz**2))
    n_p = 0; mm = m
    while mm > 0.02:
        n_p += 1; mm *= m
    print(f'{zz:<5g}  {100*m:<14.1f}  {n_p}')
plt.figure()
plt.plot(t*1e3, y, color=(0.165, 0.471, 0.839), lw=2)
plt.plot(t*1e3, 1.02 + 0*t, color=(0.55, 0.55, 0.55))
plt.plot(t*1e3, 0.98 + 0*t, color=(0.55, 0.55, 0.55))
plt.plot(tp*1e3, ym, 'o', color=(0.922, 0.408, 0.204))
plt.xlim(0, 800)
plt.xlabel('time (ms)'); plt.ylabel('output')
plt.title('Step response: the peak (orange) and the 2 % band (gray)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
measured: overshoot 37.2 %, peak time 104.8 ms, rise time 42.1 ms, settling (2 %) 358 ms
recovered: zeta = 0.3000, fn = 5.0014 Hz (true 0.3 and 5)
rules: settling 4/(zeta wn) = 424 ms, rise 1.8/wn = 57.3 ms

zeta   overshoot (%)   extremes beyond 2 %
0.1    72.9            12
0.2    52.7            6
0.3    37.2            3
0.5    16.3            2
0.7    4.6             1
0.9    0.2             0
```

The trace overshoots by **37.2 %**, peaks at **104.8 ms**, rises from 10 % to 90 % in 42.1 ms and stays within ±2 % from 358 ms. From the overshoot and the peak time alone, equations (3) give back $\zeta = 0.3000$ and $f_n = 5.0014$ Hz, within 0.03 % of the true values (the error is the sampling of the peak). The rules of thumb are rougher: $4/(\zeta\omega_n)$ predicts 424 ms of settling (it follows the envelope, and the response happens to enter the band earlier), and $1.8/\omega_n$ predicts 57.3 ms of rise, made for a damping of about 0.5. The table gives the overshoot for each damping: 72.9 % and twelve extremes beyond 2 % at $\zeta = 0.1$, 16.3 % at 0.5, 4.6 % and a single overshoot at 0.7, 0.2 % at 0.9.

## Check

```python
assert abs(Mp - np.exp(-np.pi*0.3/np.sqrt(1 - 0.09))) < 1e-4, 'overshoot'
assert abs(tp - np.pi/wd) < 1e-4, 'peak time'
assert abs(ze - 0.3) < 1e-3 and abs(we/(2*np.pi) - 5) < 0.01, 'recovered parameters'
assert abs(ts - 0.358) < 0.002, 'settling time'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A step response is a fingerprint of the loop. Two readings on the oscilloscope — how far the first peak goes over the final value, and when it happens — are enough to give the damping ratio and the natural frequency of the dominant pair of poles, and from them the phase margin (roughly $100\zeta$ degrees for moderate damping) and the bandwidth. The overshoot depends on the damping only: 37 % means 0.3 (too lively for most loops), 5 % means 0.7 (the usual target), and a response with several visible rings has a damping below 0.3. The settling and rise times scale with $1/\omega_n$ for a given damping, which is how a loop is made faster without changing its shape. The rules of thumb are good for a first estimate; the equations, applied to a measured overshoot, are exact for a true second-order system.

## Limits

- The method assumes the response is dominated by one pair of complex poles; an extra real pole or a zero changes the overshoot and the timing (lesson 4.9).
- A noisy trace makes the peak and the final value uncertain; fit the whole curve, or average several steps.
- A large step may saturate the actuator, and a saturated loop responds slowly and without the linear overshoot (integrator windup, lesson 13.5).
- The settling time measured on the sampled trace is quantised by the ring crossings; the band of 2 % (or 5 %) must be stated.
- A steady-state error (type 0 loop) means the final value is not 1; the overshoot is then measured relative to the final value.

## Exercises

1. A trace overshoots by 10 %: what is the damping ratio?
2. With that damping, the peak is at 20 ms: what is the natural frequency?
3. Roughly how long does that loop take to settle within 2 %?

### Solutions

1. $\zeta = -\ln0.1/\sqrt{\pi^2 + \ln^2 0.1} = 2.303/3.8 = 0.591$.
2. $\omega_n = \pi/(0.02\sqrt{1 - 0.349}) = 194.7$ rad/s, $f_n = 31.0$ Hz.
3. $4/(0.591\cdot194.7) = 35$ ms.
