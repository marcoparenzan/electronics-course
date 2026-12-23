# 21.5 The phase-locked loop

**Question.** A receiver or a clock generator needs an oscillator that follows a reference in phase, by itself. How do a phase detector, a filter and a voltage-controlled oscillator, closed in a loop, do it? How fast does the loop answer, and what happens when the reference moves too far or too fast for it?

**You need:** [chapter 13.5](../../13-automatic-control/05-the-pid-controller/lesson.m.md) and [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** the loop as a control system whose plant is an integrator (the oscillator turns frequency into phase), the second-order model with $\omega_n$ and $\zeta$ for a PI filter, the step response of the small loop, and the nonlinear effects of the sinusoidal phase detector: the **cycle slip** and the limit of lock.

## The circuit

Reference phase $\theta_i$; phase detector with gain $K_d$; PI loop filter ($R_1$, $C$ and $R_2$ in series with $C$ in the feedback of an amplifier); oscillator whose frequency is proportional to the control voltage, $K_v$.

| Symbol | Meaning | Value |
|---|---|---|
| $K_d$ | phase detector, $v = K_d\sin(\theta_i - \theta_o)$ | 0.5 V/rad |
| $K_v$ | oscillator, $d\theta_o/dt = K_v u$ | $2\pi\cdot10^6$ rad/s per V (1 MHz/V) |
| $\omega_n$, $\zeta$ | wanted natural frequency and damping | $2\pi\cdot10$ kHz, 0.707 |
| $u_{max}$ | range of the control voltage | ±5 V |
| $C$ | capacitor of the filter | 10 nF |

All the values are **chosen for the lesson**; $\tau_1$ and $\tau_2$ and the resistors follow from them.

```python
from circuits import schematic

schematic([
    'terminal 0,6 @left reference',
    'resistor 0,6 3,6 R_1',
    'dot 3,6',
    'resistor 3,6 6,6 R_2',
    'capacitor 6,6 9,6 C',
    'dot 9,6',
    'wire 9,6 11,6',
    'resistor 11,6 11,3 VCO (Kv)',
    'ground 11,3',
], 'The loop filter is a PI network between the phase detector and the oscillator')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

Call $\theta_e = \theta_i - \theta_o$ the phase error. The three blocks are

$$v = K_d\sin\theta_e, \qquad u = \frac{1}{\tau_1}\int v\,dt + \frac{\tau_2}{\tau_1}\,v, \qquad \frac{d\theta_o}{dt} = K_v\,u \tag{1}$$

The oscillator is an integrator from the control voltage to the phase, and the filter has another: the loop has **two integrators** (type 2). For small errors, $\sin\theta_e \approx \theta_e$, and the closed loop is

$$\frac{\theta_o}{\theta_i}(s) = \frac{2\zeta\omega_n s + \omega_n^2}{s^2 + 2\zeta\omega_n s + \omega_n^2}, \qquad \omega_n = \sqrt{\frac{K_dK_v}{\tau_1}}, \quad \zeta = \frac{\omega_n\tau_2}{2} \tag{2}$$

The step response in phase is $y(t) = 1 - e^{-\zeta\omega_n t}\left[\cos\omega_d t - \frac{\zeta\omega_n}{\omega_d}\sin\omega_d t\right]$ with $\omega_d = \omega_n\sqrt{1 - \zeta^2}$. The zero of (2) makes the overshoot larger than that of the second-order system of chapter 4.8: 21 % at $\zeta = 0.707$. With two integrators the error is zero for a phase step *and* for a frequency step (a ramp of phase): the oscillator ends at exactly the reference frequency.

Given $\omega_n$ and $\zeta$: $\tau_1 = K_dK_v/\omega_n^2$, $\tau_2 = 2\zeta/\omega_n$.

**Nonlinear.** The detector $\sin\theta_e$ has the stable points $\theta_e = 2\pi m$. A phase step of less than $\pi$ goes back to the same point; one of more than $\pi$ is pulled by the other, and the oscillator loses a whole cycle (*cycle slip*). A frequency step within the **lock-in range**, of the order of $2\zeta\omega_n$, locks at once; beyond it, the loop slips cycles until it has reached the right frequency (*pull-in*); beyond the range of the control voltage, $K_v u_{max}$, it never locks.

## Compute

The design and the small-signal step response (formula and simulation of (1) with $0.2$ µs steps), then the large steps: phase steps of $0.9\pi$ and $1.1\pi$, and frequency steps of 5, 20, 50, 100 kHz and 10 MHz (more than $K_vu_{max}$ = 5 MHz).

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Kd, Kv, wn, z, umax, C = 0.5, 2*np.pi*1e6, 2*np.pi*1e4, 1/np.sqrt(2), 5.0, 10e-9
t1, t2 = Kd*Kv/wn**2, 2*z/wn
print(f'tau1 = {t1*1e3:.4f} ms (R1 = {t1/C/1e3:.1f} kohm), tau2 = {t2*1e6:.2f} us (R2 = {t2/C/1e3:.3f} kohm)')
w = np.logspace(3, 6, 20000)*2*np.pi
s = 1j*w
H = (2*z*wn*s + wn**2)/(s**2 + 2*z*wn*s + wn**2)
k3 = np.argmax(abs(H) < 2**-0.5)
print(f'closed loop: -3 dB at {w[k3]/2/np.pi/1e3:.2f} kHz ({w[k3]/wn:.2f} fn), peaking {20*np.log10(abs(H).max()):.2f} dB')
def pll(dphi, dw, n):
    dt = 0.2e-6
    tho = vi = 0.0
    e = np.zeros(n)
    for k in range(n):
        thi = dphi + dw*k*dt
        e[k] = thi - tho
        v = Kd*np.sin(e[k])
        vi = vi + dt*v/t1
        u = min(max(vi + t2/t1*v, -umax), umax)
        tho = tho + dt*Kv*u
    return e
n = 4000
t = np.arange(n)*0.2e-6
wd = wn*np.sqrt(1 - z**2)
yth = 1 - np.exp(-z*wn*t)*(np.cos(wd*t) - (z*wn/wd)*np.sin(wd*t))
ysm = 1 - pll(0.05, 0, n)/0.05
ovth, ovsm = (yth.max() - 1)*100, (ysm.max() - 1)*100
print(f'overshoot of the phase step: formula {ovth:.2f} % at {t[yth.argmax()]*1e6:.1f} us, simulation {ovsm:.2f} %')
e1, e2 = pll(0.9*np.pi, 0, 8000), pll(1.1*np.pi, 0, 8000)
print(f'phase step 0.9 pi: final error {e1[-1]:.4f} rad ({round(e1[-1]/(2*np.pi))} cycles slipped); 1.1 pi: final error {e2[-1]:.4f} rad ({round(e2[-1]/(2*np.pi))} cycles slipped)')
dfs = [5e3, 20e3, 50e3, 100e3, 10e6]
slips, tail = [], []
for df in dfs:
    e = pll(0, 2*np.pi*df, 40000)
    slips.append(int(round(e[-1]/(2*np.pi))))
    tail.append(abs(e[-4000:] - e[-1]).max())
    print(f'frequency step {df:8.0f} Hz: cycles slipped {slips[-1]}, peak error {abs(e).max():.2f} rad, error still moving in the last 0.8 ms: {tail[-1] > 1e-3}')
plt.figure()
plt.plot(t*1e6, ysm, color=BLUE, linewidth=2)
plt.plot(t*1e6, yth, color=GRAY, linewidth=1.5, linestyle='--')
plt.xlabel('time (us)'); plt.ylabel('output phase / input step'); plt.title('Small phase step: simulation and formula (2)'); plt.legend(['simulation', 'formula'])
plt.show()
plt.figure()
plt.plot(np.arange(8000)*0.2, e1/np.pi, color=BLUE, linewidth=2)
plt.plot(np.arange(8000)*0.2, e2/np.pi, color=ORANGE, linewidth=2)
plt.xlabel('time (us)'); plt.ylabel('phase error / pi'); plt.title('A step of 0.9 pi recovers, a step of 1.1 pi slips one cycle'); plt.legend(['0.9 pi', '1.1 pi'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

![Figure 3](lesson.py_images/cell-004-2.png)

```text
tau1 = 0.7958 ms (R1 = 79.6 kohm), tau2 = 22.51 us (R2 = 2.251 kohm)
closed loop: -3 dB at 20.59 kHz (2.06 fn), peaking 2.09 dB
overshoot of the phase step: formula 20.79 % at 35.4 us, simulation 20.87 %
phase step 0.9 pi: final error 0.0000 rad (0 cycles slipped); 1.1 pi: final error 6.2832 rad (1 cycles slipped)
frequency step     5000 Hz: cycles slipped 0, peak error 0.23 rad, error still moving in the last 0.8 ms: False
frequency step    20000 Hz: cycles slipped 0, peak error 1.01 rad, error still moving in the last 0.8 ms: False
frequency step    50000 Hz: cycles slipped 7, peak error 44.97 rad, error still moving in the last 0.8 ms: False
frequency step   100000 Hz: cycles slipped 69, peak error 435.74 rad, error still moving in the last 0.8 ms: False
frequency step 10000000 Hz: cycles slipped 79998, peak error 502642.26 rad, error still moving in the last 0.8 ms: True
```

With $\tau_1 = 0.796$ ms and $\tau_2 = 22.5$ µs (79.6 kΩ and 2.25 kΩ with 10 nF) the loop has a natural frequency of 10 kHz and a closed-loop bandwidth of 20.6 kHz, with 2.1 dB of peaking. A small phase step overshoots by 21 % at 35 µs; the simulation of the sine detector agrees with (2). A step of 0.9π returns to zero error; one of 1.1π ends at an error of exactly $2\pi$: the output has gained one full turn (one cycle slip). A frequency step of 5 kHz or 20 kHz locks with no slip; one of 50 kHz slips seven cycles, 100 kHz sixty-nine, before it pulls in; 10 MHz exceeds the 5 MHz that the control voltage can command, and the error never stops moving.

## Check

```python
assert abs(t1 - 0.7958e-3) < 1e-7 and abs(t2 - 22.51e-6) < 1e-8, 'design'
assert abs(w[k3]/wn - 2.06) < 0.02 and abs(20*np.log10(abs(H).max()) - 2.09) < 0.05, 'closed-loop bandwidth and peaking'
assert abs(ovth - 20.79) < 0.05 and abs(ovsm/ovth - 1) < 0.03, 'overshoot (2) and simulation'
assert round(e1[-1]/(2*np.pi)) == 0 and abs(e1[-1]) < 1e-6 and round(e2[-1]/(2*np.pi)) == 1 and abs(e2[-1] - 2*np.pi) < 1e-6, 'cycle slip'
assert slips[0] == 0 and slips[1] == 0 and slips[2] >= 1 and slips[3] > slips[2] and tail[0] < 1e-6 and tail[3] < 1e-6 and tail[4] > 1, 'frequency steps'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A phase-locked loop is a control system whose plant is an integrator: with a PI filter the loop is of type 2 and follows a phase step or a frequency step with zero error. Its small-signal response is that of (2): natural frequency $\sqrt{K_dK_v/\tau_1}$, damping $\omega_n\tau_2/2$, an overshoot of 21 % and a bandwidth of 2.06 $f_n$ for $\zeta = 0.707$. The sine detector makes it nonlinear: more than $\pi$ of phase error slips a cycle, and frequency steps beyond $2\zeta\omega_n$ are acquired only after a number of slips that grows quickly with the step.

## Limits

- The phase detector is an ideal sine, with no ripple at twice the reference frequency; a real one (a multiplier or a charge pump with its dead zone) puts a ripple on the control voltage that modulates the oscillator, the *reference spur*, and a second pole in the filter must remove it.
- The oscillator is linear and noiseless. Its phase noise, shaped by the loop, is the main figure of merit of a synthesiser; this lesson does not treat noise.
- The simulation is Euler with a 0.2 µs step against 100 µs of period of $f_n$: accurate to a fraction of a per cent, enough for the numbers above.
- A dividing counter in the feedback (a frequency synthesiser) divides $K_v$ by the ratio $N$; $\omega_n$ and $\zeta$ follow from the same formulas with $K_dK_v/N$.

## Exercises

1. A divide-by-10 counter is put in the feedback. How do $\omega_n$ and $\zeta$ change, with the same filter?
2. What $\tau_2$ gives $\zeta = 1$ for the same $\omega_n$?
3. The VCO is changed to 2 MHz/V. What happens to $\omega_n$ with the same filter?

### Solutions

1. $K_dK_v \to K_dK_v/10$, so $\omega_n$ falls by $\sqrt{10}$ to $3.16$ kHz-equivalent ($2\pi\cdot3.16$ kHz) and $\zeta = \omega_n\tau_2/2$ falls by the same factor: 0.224, a loop that rings much more. $\tau_2$ must be increased by $\sqrt{10}$ to restore $\zeta$.
2. $\tau_2 = 2\zeta/\omega_n = 2/(2\pi\cdot10^4) = 31.8$ µs.
3. $\omega_n \propto \sqrt{K_v}$ rises by $\sqrt2$ to 14.1 kHz, and $\zeta$ too, to 1.0.
