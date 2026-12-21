# 15.14 Three-phase systems and the three-phase inverter

**Question.** Why is industrial power delivered on three wires 120 degrees apart?

**You need:** [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) and [chapter 15.12](../12-pulse-width-modulation/lesson.m.md). **You get:** balanced phases, constant power, line voltages and the three-leg inverter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | phase amplitude | 325 V |
| $I, \varphi$ | current and its lag | 10 A, 30° |
| $V_{dc}$ | inverter supply | 650 V |
| $f_c$ | carrier | 5 kHz |

## Equations

$$v_k = V\cos\!\left(\omega t - k\tfrac{2\pi}{3}\right), \quad k = 0,1,2 \tag{1}$$

For a balanced system the three voltages sum to zero, so no return wire is needed, and the instantaneous power is **constant**:

$$p(t) = \sum_k v_ki_k = \tfrac32 VI\cos\varphi \tag{2}$$

The **line** voltage between two phases is $\sqrt3$ times larger than the phase voltage.

A three-leg inverter with sinusoidal PWM gives a line fundamental of $\frac{\sqrt3}{2}mV_{dc}$. Adding to all references the same third harmonic, or $-\tfrac12(\max+\min)$, cancels between lines and allows $m$ up to $2/\sqrt3$: 15% more.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
V, I, phi, f, N = 325, 10, np.pi/6, 50, 2**15
t = np.arange(N)/N*0.02
w = 2*np.pi*f
v = np.array([V*np.cos(w*t - k*2*np.pi/3) for k in range(3)])
i = np.array([I*np.cos(w*t - k*2*np.pi/3 - phi) for k in range(3)])
p = np.sum(v*i, axis=0)
total = np.sum(v, axis=0)
```

```python
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(1e3*t, v[0], color=BLUE, linewidth=2); plt.plot(1e3*t, v[1], color=ORANGE, linewidth=2); plt.plot(1e3*t, v[2], color=GRAY, linewidth=2); plt.ylabel('V'); plt.title('Three phases and their power')
plt.subplot(2, 1, 2); plt.plot(1e3*t, v[0]*i[0], color=BLUE, label='one phase'); plt.plot(1e3*t, p, color='k', linewidth=2, label='sum'); plt.ylabel('W'); plt.xlabel('time (ms)'); plt.legend()
plt.show()
line_ = v[0] - v[1]
ratio = np.max(line_)/V
print(f'ratio = {ratio:.4f}')
```

![Figure 1](lesson.py_images/cell-006-1.png)

```text
ratio = 1.7321
```

### The inverter

```python
Vdc = 650
tri = 4*np.abs(np.mod(t*5000, 1) - 0.5) - 1

def lineFund(m, inject, t, tri, Vdc):
    r = np.array([m*np.cos(2*np.pi*50*t - k*2*np.pi/3) for k in range(3)])
    if inject:
        z = -0.5*(np.max(r, axis=0) + np.min(r, axis=0))
        r = np.array([r[k] + z for k in range(3)])
    sat = np.max(np.abs(r))
    leg = [Vdc/2*(2*(r[k] > tri).astype(float) - 1) for k in range(2)]
    X = np.abs(np.fft.fft(leg[0] - leg[1]))*2/len(t)
    return X[1], sat

plain, s1 = lineFund(1, False, t, tri, Vdc)
boosted, s2 = lineFund(2/np.sqrt(3), True, t, tri, Vdc)
result = np.array([[plain, np.sqrt(3)/2*Vdc], [boosted, Vdc]])
print(result)
peakReference = [s1, s2]
print(f'peakReference = [{s1:.4f} {s2:.4f}]')
```

```text
[[563.13928681 562.91651246]
 [650.48492195 650.        ]]
peakReference = [1.0000 1.0000]
```

## Check

Power is constant, the line voltage is $\sqrt3$ times the phase one, and injection gives 15% more without saturating.

```python
assert np.max(np.abs(total)) < 1e-9, 'sum'
assert np.max(np.abs(p - 1.5*V*I*np.cos(phi))) < 1e-6, '(2)'
assert abs(ratio - np.sqrt(3)) < 1e-4, 'line'
assert abs(plain/(np.sqrt(3)/2*Vdc) - 1) < 0.01 and abs(boosted/Vdc - 1) < 0.01 and s2 < 1 + 1e-9, 'inverter'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Constant power means constant torque in motors and no pulsation to store; three wires carry what would need six.

## Limits

- **Balanced** was assumed; unbalance brings back a ripple at 100 Hz and a neutral current.

## Exercises

1. Line rms for 230 V phase rms?
2. Total power in our load?
3. DC voltage needed for 400 V rms line, with injection?

### Solutions

```python
print(f'1.  {230*np.sqrt(3):.0f} V')
print(f'2.  {1.5*V*I*np.cos(phi)/1e3:.2f} kW')
print(f'3.  {400*np.sqrt(2):.0f} V')
```

```text
1.  398 V
2.  4.22 kW
3.  566 V
```

## Summary

- Three phases: constant power, $\sqrt3$ between lines.

**Next:** [chapter 15.15](../15-clarke-park-and-space-vectors/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
