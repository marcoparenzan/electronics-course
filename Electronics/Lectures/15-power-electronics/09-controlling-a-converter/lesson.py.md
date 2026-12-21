# 15.9 Controlling a converter

**Question.** How do we keep the output at 12 V when the load doubles?

**You need:** [chapter 13.6](../../13-automatic-control/06-tuning-a-pid/lesson.m.md) and [chapter 15.8](../08-the-averaged-model/lesson.m.md). **You get:** a current loop inside a voltage loop, designed pole by pole, under load steps.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}, V_r$ | | 24 V, 12 V |
| $L, C$ | | 100 µH, 220 µF |
| load | | 6 Ω, then 3 Ω |
| bandwidths | current, voltage | 15 kHz, 3 kHz |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left V_r',
    'box 0,2 2,2 PI_v',
    'box 2,2 4,2 P_i',
    'box 4,2 6,2 buck',
    'terminal 7,2 @right v_o',
    'wire 6,2 7,2',
], 'Cascade: the voltage loop sets the current reference')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Averaged buck: $L\dot i = dV_{in} - v$, $C\dot v = i - v/R$.

**Inner loop** (current), proportional, with the output voltage fed forward:

$$d = \frac{v + L\omega_i(i_r - i)}{V_{in}} \;\Rightarrow\; \dot i = \omega_i(i_r - i) \tag{1}$$

The inductor has become a current source. **Outer loop** (voltage), PI, sees only the capacitor:

$$i_r = C\omega_v (V_r - v) + C\omega_v\frac{\omega_v}{4}\int (V_r - v)\,dt \tag{2}$$

Keep $\omega_i$ ten times $\omega_v$, and $\omega_i$ well below the switching frequency. Limiting $i_r$ protects the switch for free.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
Vin, Vr, L, C = 24, 12, 100e-6, 220e-6
wi, wv, imax = 2*np.pi*15e3, 2*np.pi*3e3, 6
```

```python
def run(Vin, Vr, L, C, wi, wv, imax, closed):
    h, n = 1e-6, 10000
    i, v, d = np.zeros(n), np.zeros(n), np.zeros(n)
    t = np.arange(n)*h
    x, y, I = 2.0, 12.0, 2.0
    for k in range(n):
        now = k*h
        R = 3 if now > 3e-3 and now < 7e-3 else 6
        if closed:
            e = Vr - y
            ir = C*wv*e + I
            if abs(ir) < imax:
                I = I + C*wv*wv/4*e*h
            ir = max(-imax, min(imax, ir))
            u = max(0, min(1, (y + L*wi*(ir - x))/Vin))
        else:
            u = 0.5
        i[k], v[k], d[k] = x, y, u
        x = x + h*(u*Vin - y)/L
        y = y + h*(x - y/R)/C
    return t, v, i, d

t, v, i, d = run(Vin, Vr, L, C, wi, wv, imax, True)
_, vo, _, _ = run(Vin, Vr, L, C, wi, wv, imax, False)
```

```python
plt.figure(figsize=(6.2, 5.6))
plt.subplot(3, 1, 1); plt.plot(1e3*t, vo, color=GRAY, label='fixed duty'); plt.plot(1e3*t, v, color=BLUE, linewidth=2, label='controlled'); plt.ylabel('output (V)'); plt.title('Load doubles at 3 ms, returns at 7 ms'); plt.legend()
plt.subplot(3, 1, 2); plt.plot(1e3*t, i, color=ORANGE, linewidth=2); plt.ylabel('current (A)')
plt.subplot(3, 1, 3); plt.plot(1e3*t, d, color=GRAY); plt.ylabel('duty'); plt.xlabel('time (ms)')
plt.show()
deviation = [np.max(np.abs(vo - 12)), np.max(np.abs(v - 12))]
print(f'deviation = [{deviation[0]:.4f} {deviation[1]:.4f}]')
peakCurrent = np.max(i)
print(f'peakCurrent = {peakCurrent:.4f}')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
deviation = [1.2394 0.3746]
peakCurrent = 4.1963
```

## Check

The controlled output stays close to 12 V, returns to it exactly, and the current respects its limit.

```python
assert deviation[1] < deviation[0]/2, 'better than open loop'
assert abs(v[6899] - 12) < 0.01 and abs(v[-1] - 12) < 0.01, 'no error'
assert peakCurrent < imax*1.05, 'current limit'
print('all checks passed')
```

```text
all checks passed
```

### Answer

With two nested loops: a fast one that makes the inductor obey, a slower one that asks it for the current the load needs.

## Limits

- **Averaged plant**: sampling and PWM delay reduce the usable bandwidth.
- For a boost, $\omega_v$ must also stay well below the right-half-plane zero.

## Exercises

1. Proportional gain of the voltage loop in A/V?
2. Gain of the current loop in duty per ampere?
3. What happens with a short circuit?

### Solutions

```python
print(f'1.  {C*wv:.2f}')
print(f'2.  {L*wi/Vin:.3f}')
print(f'3.  the current stops at {imax:d} A, the voltage collapses, nothing burns')
```

```text
1.  4.15
2.  0.393
3.  the current stops at 6 A, the voltage collapses, nothing burns
```

## Summary

- Cascade control: inside fast, outside slow.

**Next:** [chapter 15.10](../10-isolated-converters/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
