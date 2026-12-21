# 16.8 The grid-connected inverter

**Question.** How is the current into the grid controlled?

**You need:** [chapter 16.7](../07-synchronising-with-the-grid/lesson.m.md), [chapter 15.15](../../15-power-electronics/15-clarke-park-and-space-vectors/lesson.m.md) and [chapter 13.5](../../13-automatic-control/05-the-pid-controller/lesson.m.md). **You get:** the LCL filter with its resonance, and current control in the rotating frame.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L_1, L_2$ | inverter and grid side | 3 mH, 1 mH |
| $C, R_d$ | filter capacitor, damping | 5 µF, 4 Ω |
| $R$ | total winding resistance | 0.1 Ω |
| $E$ | grid amplitude | 325 V |
| $f_{bw}$ | current loop | 500 Hz |

```python
from circuits import schematic

schematic([
    'box 0,2 1.6,2 bridge',
    'inductor 1.6,2 3.6,2 L1',
    'capacitor 3.6,2 3.6,1 C',
    'resistor 3.6,1 3.6,-0.5 R_d',
    'inductor 3.6,2 5.6,2 L2',
    'wire 5.6,2 6.6,2',
    'vsource 6.6,2 6.6,-0.5 e',
    'wire 0,-0.5 6.6,-0.5',
], 'LCL filter between inverter and grid')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Seen from the inverter voltage, with the grid as a short circuit,

$$\frac{I_2}{V} = \frac{1 + sR_dC}{s^3L_1L_2C + s^2(L_1+L_2)R_dC + s(L_1+L_2)} \tag{1}$$

It attenuates switching ripple much more than one inductor, but resonates at

$$\omega_r = \sqrt{\frac{L_1+L_2}{L_1L_2C}} \tag{2}$$

Well below resonance it is just $L = L_1+L_2$, and in the $dq$ frame, with $i = i_d + ji_q$,

$$L\dot i = v - e - (R + j\omega L)\,i \tag{3}$$

Choose $v = PI(i^* - i) + e + j\omega Li$: the grid voltage and the coupling between axes cancel, and with $k_p = L\omega_{bw}$, $k_i = R\omega_{bw}$ the loop is first order.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
L1, L2, C, Rd, R = 3e-3, 1e-3, 5e-6, 4, 0.1
L = L1 + L2
fres = np.sqrt(L/(L1*L2*C))/(2*np.pi)
print(f'fres = {fres:.4f}')
f = np.logspace(1, 5, 2000)
s = 2j*np.pi*f

def H(r):
    return (1 + s*r*C)/(s**3*L1*L2*C + s**2*L*r*C + s*L)

Hl = 1/(s*L)
```

```text
fres = 2598.9893
```

```python
plt.figure()
plt.semilogx(f, 20*np.log10(np.abs(H(0.001))), color=GRAY, label='LCL, undamped')
plt.semilogx(f, 20*np.log10(np.abs(H(Rd))), color=BLUE, linewidth=2, label='LCL, damped')
plt.semilogx(f, 20*np.log10(np.abs(Hl)), '--', color=ORANGE, label='one inductor')
plt.xlabel('Hz'); plt.ylabel('dB (A per V)'); plt.title('Inverter voltage to grid current'); plt.legend()
plt.show()

def at_20k(h):
    return abs(np.interp(20e3, f, np.real(h)) + 1j*np.interp(20e3, f, np.imag(h)))

extra_dB = 20*np.log10(at_20k(Hl)/at_20k(H(Rd)))
print(f'extra_dB = {extra_dB:.4f}')
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
extra_dB = 26.6660
```

### The current loop

```python
w, E, wbw = 2*np.pi*50, 325, 2*np.pi*500
kp, ki = L*wbw, R*wbw
dt, N = 1e-5, 4000
t = np.arange(N)*dt
ref = 10*(t >= 0.005) - 5j*(t >= 0.025)
i, z = 0j, 0j
out = np.zeros(N, dtype=complex)
for k in range(N):
    e = complex(ref[k]) - i
    v = kp*e + z + E + 1j*w*L*i
    z = z + ki*e*dt
    out[k] = i
    i = i + dt*(v - E - (R + 1j*w*L)*i)/L
plt.figure()
plt.plot(1e3*t, np.real(ref), '--', color=GRAY, label='id reference')
plt.plot(1e3*t, np.real(out), color=BLUE, linewidth=2, label='id')
plt.plot(1e3*t, np.imag(out), color=ORANGE, linewidth=2, label='iq')
plt.xlabel('time (ms)'); plt.ylabel('A'); plt.title('Steps of id and iq'); plt.legend()
plt.show()
P_W = 1.5*E*np.real(out[-1])
Q_var = -1.5*E*np.imag(out[-1])
print(f'P_W = {P_W:.4f}')
print(f'Q_var = {Q_var:.4f}')
```

![Figure 3](lesson.py_images/cell-009-1.png)

```text
P_W = 4875.0000
Q_var = 2437.5000
```

### Does the resonance make it unstable?

```python
# states i1, vc, i2 with proportional feedback of the inverter current
A = np.array([[-(Rd + kp)/L1, -1/L1, Rd/L1], [1/C, 0, -1/C], [Rd/L2, 1/L2, -Rd/L2]])
p = np.linalg.eigvals(A)
print('p =', p)
```

```text
p = [-3169.85575889+15912.20499535j -3182.41202034    +0.j
 -3169.85575889-15912.20499535j]
```

## Check

The step response is that of a first-order system, the two axes do not disturb each other, and all poles of the filter with feedback are in the left half plane.

```python
tau = 1/wbw
k0 = np.flatnonzero(t >= 0.005)[0]
assert abs(np.real(out[k0 + int(round(tau/dt))])/10 - 0.63) < 0.03, 'first order'
assert abs(out[-1] - ref[-1]) < 0.01, 'reference reached'
assert np.max(np.abs(np.imag(out[k0:k0+2001]))) < 0.01, 'decoupled'
assert np.all(np.real(p) < 0) and extra_dB > 20, 'filter'
print('all checks passed')
```

```text
all checks passed
```

### Answer

By controlling $i_d$ for the active and $i_q$ for the reactive power, with the grid voltage fed forward.

## Limits

- The loop uses the averaged model and ignores computing and PWM delay, which limit the bandwidth and can destabilise the resonance.
- The grid has its own inductance, which moves (2).

## Exercises

1. Resonance without $L_2$ resistance, in Hz?
2. Current $i_d$ to inject 3 kW?
3. Why keep resonance between 500 Hz and the switching frequency?

### Solutions

```python
print(f'1.  {fres:.0f} Hz')
print(f'2.  {3000/(1.5*E):.2f} A')
print('3.  above the control band and below the ripple to be removed')
```

```text
1.  2599 Hz
2.  6.15 A
3.  above the control band and below the ripple to be removed
```

## Summary

- LCL filter; $dq$ current control with feed-forward.

**Next:** [chapter 16.9](../09-power-quality-and-protection/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
