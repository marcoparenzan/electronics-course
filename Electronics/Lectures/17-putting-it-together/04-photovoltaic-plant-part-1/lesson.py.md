# 17.4 Photovoltaic plant, part 1

**Question.** What does the string do when a cloud passes?

**You need:** [chapter 16.4](../../16-photovoltaic-systems/04-strings-shading-bypass-diodes/lesson.m.md), [chapter 16.5](../../16-photovoltaic-systems/05-maximum-power-point-tracking/lesson.m.md) and [chapter 15.7](../../15-power-electronics/07-simulating-switched-circuits/lesson.m.md). **You get:** a module string, its tracker and boost converter, second by second, checked against the switched circuit.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| string | 20 modules of 60 cells in series | about 5.7 kW |
| $V_b$ | DC bus | 800 V |
| $L, C_{in}$ | boost inductor, input capacitor | 3 mH, 100 µF |
| $f_s$ | switching | 20 kHz |
| tracker | perturb and observe, 10 steps a second | |

```python
from circuits import schematic

schematic([
    'box 0,0 0,2 PV',
    'wire 0,2 2,2',
    'capacitor 1,2 1,0 C_in',
    'inductor 2,2 4,2 L',
    'switch 4,2 4,0 S',
    'wire 4,2 5,2',
    'diode 5,2 6.5,2 D',
    'wire 6.5,2 7.5,2',
    'vsource 7.5,2 7.5,0 V_b',
    'wire 0,0 7.5,0',
], 'String, input capacitor and boost on a fixed bus')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Two time scales are used.

**Averaged, second by second.** The converter settles in milliseconds, far faster than the clouds, so the string voltage is

$$v_{pv} = (1 - D)V_b \tag{1}$$

**Switched, microsecond by microsecond.** Near the operating point the string is a source $V_{th}$ with resistance $r = -dV/dI$; then

$$C_{in}\dot v = \frac{V_{th} - v}{r} - i_L, \qquad L\dot i_L = \begin{cases} v & \text{switch on}\\ v - V_b & \text{switch off}\end{cases} \tag{2}$$

Its average must confirm (1).

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.linalg import expm

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
# single-diode model written in the diode voltage vd, so that nothing has to be solved: ns cells, irradiance G (W/m2), cell temperature Tc (C)
def pvcurve(G, Tc, ns):
    Isc = 9.5 + 0.0047*(Tc - 25)
    Voc = ns*(0.645 - 0.0021*(Tc - 25))
    Rs, Rsh = ns*0.004, ns*5
    a = 1.2*ns*1.380649e-23*(Tc + 273.15)/1.602176634e-19
    I0 = (Isc - Voc/Rsh)/(np.exp(Voc/a) - 1)
    Iph = Isc*G/1000
    vd = np.linspace(-1, Voc + 1, 4000)
    i = Iph - I0*(np.exp(vd/a) - 1) - vd/Rsh
    return vd - i*Rs, i
```

```python
# exact solution of a circuit that alternates between x' = A1 x + b1 (fraction D of the period) and x' = A2 x + b2, two states
def switched(A1, b1, A2, b2, D, T, periods, steps, x0):
    n1 = max(1, round(D*steps))
    n2 = max(1, steps - n1)

    def step(A, b, h):
        M = expm(np.array([[A[0, 0], A[0, 1], b[0]], [A[1, 0], A[1, 1], b[1]], [0, 0, 0]])*h)
        return [float(M[r, c]) for r in range(2) for c in range(3)], h

    pieces = [step(A1, b1, D*T/n1)]*n1 + [step(A2, b2, (1 - D)*T/n2)]*n2
    x1, x2 = float(x0[0]), float(x0[1])
    now = 0.0
    t, first, second = [now], [x1], [x2]
    for p in range(periods):
        for (m11, m12, m13, m21, m22, m23), h in pieces:
            x1, x2 = m11*x1 + m12*x2 + m13, m21*x1 + m22*x2 + m23
            now += h
            t.append(now); first.append(x1); second.append(x2)
    return np.array(t), np.array([first, second])
```

```python
Vb, ns = 800, 20*60
# power available against irradiance, at 45 C
levels = np.arange(100, 1001, 50)
Pm, curves = [], []
for level in levels.tolist():
    v, i = pvcurve(level, 45, ns)
    Pm.append(np.max(v*i))
    curves.append((v, i))
```

```python
# a cloud: 900 W/m2, down to 250 in 4 s, stays 25 s, clears in 6 s
T, dt = 90, 0.1
t = np.arange(round(T/dt))*dt
G = np.interp(t, [0, 20, 24, 49, 55, 90], [900, 900, 250, 250, 900, 900])
D, direction, Pold, step_ = 1 - 640/Vb, 1, 0, 0.004
P, vs_, avail = np.zeros(len(t)), np.zeros(len(t)), np.zeros(len(t))
for k in range(len(t)):
    n = np.argmin(np.abs(levels - G[k]))
    cv, ci = curves[n]
    v = (1 - D)*Vb
    i = np.interp(v, cv, ci)
    P[k], vs_[k], avail[k] = v*i, v, Pm[n]
    if P[k] < Pold:
        direction = -direction
    Pold = P[k]
    D = D + direction*step_
efficiency = np.sum(P)/np.sum(avail)
energy_Wh = np.sum(P)*dt/3600
print(f'efficiency = {efficiency:.4f}')
print(f'energy_Wh = {energy_Wh:.4f}')
```

```text
efficiency = 0.9985
energy_Wh = 85.9690
```

```python
plt.figure(figsize=(6.2, 5.6))
plt.subplot(3, 1, 1); plt.plot(t, G, color=GRAY, linewidth=2); plt.ylabel('W/m^2'); plt.title('A cloud passes')
plt.subplot(3, 1, 2); plt.plot(t, avail/1000, '--', color=GRAY); plt.plot(t, P/1000, color=ORANGE, linewidth=2); plt.ylabel('kW')
plt.subplot(3, 1, 3); plt.plot(t, vs_, color=BLUE, linewidth=2); plt.ylabel('string V'); plt.xlabel('time (s)')
plt.show()
```

![Figure 2](lesson.py_images/cell-010-1.png)

### The same operating point, switched

```python
cv, ci = curves[-3]                                  # 900 W/m2
j = np.argmax(cv*ci)
Vop, Iop = cv[j], ci[j]
r = -(cv[j+2] - cv[j-2])/(ci[j+2] - ci[j-2])
Vth = Vop + r*Iop
L, Cin, Ts = 3e-3, 100e-6, 1/20e3
D = 1 - Vop/Vb
print(f'r = {r:.4f}')
print(f'D = {D:.4f}')
A = np.array([[-1/(r*Cin), -1/Cin], [1/L, 0]])
ts, x = switched(A, [Vth/(r*Cin), 0], A, [Vth/(r*Cin), -Vb/L], D, Ts, 600, 100, [Vop, Iop - Vop*D*Ts/(2*L)])     # start at the bottom of the ripple
last = np.arange(len(ts) - 2001, len(ts) - 1)
point = [Vop, Iop]
switched_V = np.mean(x[0, last])
switched_I = np.mean(x[1, last])
one = last[-100:]                                    # one period
rippleI = np.max(x[1, one]) - np.min(x[1, one])
print(f'point = [{point[0]:.4f} {point[1]:.4f}]')
print(f'switched_V = {switched_V:.4f}')
print(f'switched_I = {switched_I:.4f}')
print(f'rippleI = {rippleI:.4f}')
plt.figure()
plt.plot(1e6*(ts[last[:400]] - ts[last[0]]), x[1, last[:400]], color=ORANGE, linewidth=2)
plt.xlabel('time (us)'); plt.ylabel('inductor current (A)'); plt.title('Switching ripple that the averaged model leaves out')
plt.show()
```

![Figure 3](lesson.py_images/cell-012-1.png)

```text
r = 72.3289
D = 0.2812
point = [575.0116 7.9544]
switched_V = 575.0165
switched_I = 7.9547
rippleI = 2.6956
```

## Check

The tracker loses little even with the cloud, and the switched circuit averages to the point the averaged model uses.

```python
assert efficiency > 0.98, 'tracking'
assert abs(switched_V/Vop - 1) < 0.005 and abs(switched_I/Iop - 1) < 0.01, '(1) against (2)'
assert abs(rippleI/(Vop*D*Ts/L) - 1) < 0.02, 'ripple'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Power follows the light almost instantly, while the best voltage barely moves: that is why the tracker copes. The switched circuit confirms the averaged one.

## Limits

- The irradiance of the curves is rounded to 50 W/m², and the whole string sees the same cloud: a shadow edge would give several peaks (chapter 16.4).
- Temperature is held at 45 °C.

## Exercises

1. String voltage at open circuit at −10 °C?
2. Duty cycle at 620 V?
3. Why an input capacitor?

### Solutions

```python
print(f'1.  {ns*(0.645 + 0.0021*35):.0f} V, above an 800 V bus: the design must allow for it')
print(f'2.  {1 - 620/Vb:.3f}')
print('3.  to keep the string current steady while the inductor current ripples')
```

```text
1.  862 V, above an 800 V bus: the design must allow for it
2.  0.225
3.  to keep the string current steady while the inductor current ripples
```

## Summary

- Check the fast model, then trust the slow one.

**Next:** [chapter 17.5](../05-photovoltaic-plant-part-2/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
