# 8.2 High-frequency response

**Question.** At what frequency does a transistor stop amplifying?

**You need:** [chapter 6.8](../../06-transistors/08-small-signal-models/lesson.m.md) and [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md). **You get:** the internal capacitances and the transition frequency $f_T$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_\pi$ | base-emitter capacitance | 60 pF |
| $C_\mu$ | base-collector capacitance | 4 pF |
| $g_m, \beta$ | | 40 mA/V, 150 |

```python
from circuits import schematic

schematic([
    'isource 0,0 0,3 @left i_b',
    'wire 0,3 4,3',
    'resistor 2,3 2,0 r_{pi}',
    'capacitor 4,3 4,0 C_{pi}',
    'capacitor 4,3 6,3 C_{mu}',
    'icontrolled 6,3 6,0 g_m v',
    'wire 6,3 8,3',
    'wire 8,3 8,0',
    'wire 0,0 8,0',
], 'Current gain with the output shorted')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The junctions store charge: capacitances $C_\pi$ (large, forward biased) and $C_\mu$ (small). With the collector shorted to ground for the signal, both are in parallel at the base and

$$\beta(j\omega) = \frac{g_m - j\omega C_\mu}{1/r_\pi + j\omega (C_\pi + C_\mu)} \tag{1}$$

A pole at $f_\beta = \dfrac{1}{2\pi r_\pi (C_\pi + C_\mu)}$, and the gain falls to 1 at about

$$f_T = \frac{g_m}{2\pi (C_\pi + C_\mu)} = \beta f_\beta \tag{2}$$

$f_T$ is the figure of merit in data sheets. $C_\pi \approx g_m \tau_F + C_{je}$, so $f_T$ first rises with current and then saturates at $1/(2\pi\tau_F)$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
gm, b0 = 40e-3, 150
rpi = b0 / gm
Cp, Cm = 60e-12, 4e-12
fb = 1 / (2*np.pi*rpi*(Cp + Cm))
fT = gm / (2*np.pi*(Cp + Cm))
print(f'f_beta = {fb/1e3:.0f} kHz, f_T = {fT/1e6:.0f} MHz')
```

```text
f_beta = 663 kHz, f_T = 99 MHz
```

```python
f = np.logspace(4, 9, 500)
net = ['I1 0 b ac(1,0)', f'R1 b 0 {rpi:.9g}', f'C1 b 0 {Cp:.9g}', f'C2 b c {Cm:.9g}', 'G1 c 0 b 0 40m', 'V1 c 0 0']
a = circuit_ac(net, f)
ic = np.abs(a.current['V1'])
fu = f[ic < 1][0]
print(f'current gain is 1 at {fu/1e6:.0f} MHz')
plt.figure()
plt.loglog(f, ic, color=BLUE, linewidth=2, label='current gain')
plt.loglog(f, fT/f, '--', color=ORANGE, label='f_T / f')
plt.ylim(0.1, 300)
plt.legend(loc='lower left'); plt.xlabel('frequency (Hz)'); plt.ylabel('|beta|'); plt.title('Gain-bandwidth of one transistor')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
current gain is 1 at 102 MHz
```

```python
tau, Cje = 400e-12, 8e-12
I = np.logspace(-5, -2, 200)
ft = (I/Vt) / (2*np.pi*(I/Vt*tau + Cje + Cm))
plt.figure()
plt.semilogx(1e3*I, ft/1e6, color=BLUE, linewidth=2)
plt.xlabel('collector current (mA)'); plt.ylabel('f_T (MHz)'); plt.title('f_T depends on the bias')
plt.show()
```

![Figure 3](lesson.py_images/cell-008-1.png)

## Check

The solver against (1), and the unity-gain frequency against (2).

```python
w = 2*np.pi*f
H = (gm - 1j*w*Cm) / (1/rpi + 1j*w*(Cp + Cm))
err = np.max(np.abs(ic - np.abs(H)) / np.abs(H))
print(f'err = {err:.4e}')
assert err < 1e-4, '(1)'
assert abs(fu/fT - 1) < 0.03, '(2)'
print('all checks passed')
```

```text
err = 6.3042e-16
all checks passed
```

### Answer

At $f_T$, here about 100 MHz, the current gain is 1. Already at $f_\beta$, below 1 MHz, it starts to fall.

## Limits

- **Base resistance and package inductance** matter at high frequency.
- **A circuit is usually much slower than its transistors**, because of chapter 8.3.

## Exercises

1. Current gain at 10 MHz?
2. $f_T$ if the current is such that $g_m = 4$ mA/V, same capacitances?
3. Why is $\beta(\infty)$ in (1) negative?

### Solutions

```python
print(f'1.  about {fT/10e6:.1f}')
print(f'2.  {4e-3/(2*np.pi*(Cp + Cm))/1e6:.0f} MHz')
print('3.  the signal passes straight through C_mu, in the other direction: the right-half-plane zero of chapter 4.9')
```

```text
1.  about 9.9
2.  10 MHz
3.  the signal passes straight through C_mu, in the other direction: the right-half-plane zero of chapter 4.9
```

## Summary

- Two capacitances give a pole in the current gain.
- $f_T = g_m/2\pi(C_\pi + C_\mu)$.

**Next:** [chapter 8.3](../03-the-miller-effect/lesson.m.md): why 4 pF can matter more than 60.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
