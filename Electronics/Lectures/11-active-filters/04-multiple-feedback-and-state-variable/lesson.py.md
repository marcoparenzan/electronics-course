# 11.4 Multiple feedback and state-variable filters

**Question.** Can one circuit give low-pass, band-pass and high-pass at once, with frequency and Q set separately?

**You need:** [chapter 11.3](../03-sallen-key/lesson.m.md) and [chapter 10.3](../../10-operational-amplifiers/03-integrator-and-differentiator/lesson.m.md). **You get:** the multiple-feedback section and the state-variable filter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_0$ | natural frequency | 1 kHz |
| $Q$ | quality factor | 5 |
| $R$ | | 10 kΩ |

```python
from circuits import schematic

schematic([
    'vsource 0,2.5 0,0 @left v_{in}',
    'resistor 0,2.5 1.8,2.5 R_1',
    'wire 1.8,2.5 2,2.5',
    'capacitor 2,2.5 2,0 C_1',
    'resistor 2,2.5 3.8,2.5 R_3',
    'wire 3.8,2.5 4,2.5',
    'opamp 5.5,2',
    'wire 4,1.5 4,0',
    'wire 4,2.5 4,3.8',
    'capacitor 4,3.8 7,3.8 C_2',
    'wire 7,3.8 7,2',
    'wire 2,2.5 2,5',
    'resistor 2,5 7.6,5 R_2',
    'wire 7.6,5 7.6,2',
    'wire 7,2 8.5,2',
    'wire 0,0 8.5,0',
], 'Multiple-feedback low-pass')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

**Multiple feedback** (inverting). With all resistors equal,

$$H = \frac{-1}{1 + 3sRC_2 + s^2R^2C_1C_2}, \qquad \omega_0 = \frac{1}{R\sqrt{C_1C_2}}, \qquad Q = \frac13\sqrt{\frac{C_1}{C_2}} \tag{1}$$

**State variable.** Solve the second-order equation with two integrators, exactly as an analogue computer does:

$$v_{hp} = v_{in} + \frac{v_{bp}}{Q} - v_{lp}, \qquad v_{bp} = -\frac{\omega_0}{s}v_{hp}, \qquad v_{lp} = -\frac{\omega_0}{s}v_{bp} \tag{2}$$

Eliminating, with $D = s^2 + s\,\omega_0/Q + \omega_0^2$:

$$H_{hp} = \frac{s^2}{D}, \quad H_{bp} = \frac{-s\,\omega_0}{D}, \quad H_{lp} = \frac{\omega_0^2}{D}, \quad H_{notch} = H_{hp}+H_{lp} \tag{3}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
f0, Q, R = 1e3, 5, 1e4
w0 = 2*np.pi*f0
C1, C2 = 3*Q/(w0*R), 1/(3*Q*w0*R)
print(f'multiple feedback: C1 = {1e9*C1:.1f} nF, C2 = {1e9*C2:.2f} nF, ratio {int(round(C1/C2)):d}')
f = np.logspace(2, 4, 801)
m = circuit_ac(['V1 i 0 ac(1,0)', 'R1 i x 10k', f'C1 x 0 {C1:.9g}', 'R2 x o 10k', 'R3 x m 10k', f'C2 m o {C2:.9g}', 'E1 o 0 0 m 1e6'], f)
Hm = m.v['o']
```

```text
multiple feedback: C1 = 238.7 nF, C2 = 1.06 nF, ratio 225
```

```python
C = 1/(w0*R)
# the summer is drawn as sources in series: they add their voltages
sv = circuit_ac(['V1 i 0 ac(1,0)', 'E2 a 0 i 0 1', 'E3 b a bp 0 0.2', 'E4 hp b 0 lp 1',
                 'R1 hp m1 10k', f'C1 m1 bp {C:.9g}', 'E5 bp 0 0 m1 1e6',
                 'R2 bp m2 10k', f'C2 m2 lp {C:.9g}', 'E6 lp 0 0 m2 1e6',
                 'E7 c 0 hp 0 1', 'E8 notch c lp 0 1'], f)

def g(name):
    return sv.v[name]

def db(h):
    return 20*np.log10(np.abs(h) + 1e-6)
```

```python
plt.figure()
plt.semilogx(f, db(g('lp')), color=BLUE, linewidth=2, label='low-pass')
plt.semilogx(f, db(g('bp')), color=ORANGE, linewidth=2, label='band-pass')
plt.semilogx(f, db(g('hp')), color=GRAY, linewidth=2, label='high-pass')
plt.semilogx(f, db(g('notch')), 'k', label='notch')
plt.ylim(-50, 20); plt.legend(loc='lower left')
plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)'); plt.title('One circuit, four responses')
plt.show()
band = np.abs(g('bp'))
k = np.argmax(band)
pk = band[k]
above = f[band >= pk/np.sqrt(2)]
measured = [f[k], pk, f[k]/(above[-1] - above[0])]
print(f'measured = [{measured[0]:.4f} {measured[1]:.4f} {measured[2]:.4f}]')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
measured = [1000.0000 5.0000 5.1012]
```

## Check

Both circuits match (1) and (3); the band-pass has bandwidth $f_0/Q$.

```python
s = 1j*2*np.pi*f
D = s**2 + s*w0/Q + w0**2
err1 = np.max(np.abs(Hm + 1/(1 + 3*s*R*C2 + s**2*R**2*C1*C2)))
print(f'err1 = {err1:.4e}')
assert err1 < 1e-3, '(1)'
assert np.max(np.abs(g('lp') - w0**2/D)) < 1e-3 and np.max(np.abs(g('bp') + s*w0/D)) < 1e-3 and np.max(np.abs(g('hp') - s**2/D)) < 1e-3, '(3)'
assert abs(measured[2]/Q - 1) < 0.05, 'Q'
print('all checks passed')
```

```text
err1 = 3.8174e-04
all checks passed
```

### Answer

Yes. Two integrators and a summer give all the responses; $R$ and $C$ set $f_0$, the summer's feedback gain sets $Q$.

## Limits

- **Three op-amps** against one: the price of independent adjustment.
- The multiple-feedback circuit needs a capacitor ratio of $9Q^2$: impractical for high Q.

## Exercises

1. Capacitor ratio of the MFB section for $Q = 0.707$?
2. Peak gain of the band-pass?
3. Where is the notch zero?

### Solutions

```python
print(f'1.  {9*0.5:.1f}')
print(f'2.  Q = {Q:d}')
print('3.  at s = +- j w0: the low-pass and high-pass cancel')
```

```text
1.  4.5
2.  Q = 5
3.  at s = +- j w0: the low-pass and high-pass cancel
```

## Summary

- MFB: one op-amp, moderate Q.
- State variable: integrators solve the differential equation.

**Next:** [chapter 11.5](../05-sensitivity/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
