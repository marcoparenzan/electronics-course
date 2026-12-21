# 8.3 The Miller effect

**Question.** Why does a capacitor of 4 pF limit a stage as if it were hundreds of picofarads?

**You need:** [chapter 8.2](../02-high-frequency-response/lesson.m.md) and [chapter 7.5](../../07-one-transistor-amplifiers/05-common-base-and-cascode/lesson.m.md). **You get:** the Miller multiplication, pole splitting, and the cascode as a cure.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_s'$ | resistance driving the base | 600 Ω |
| $R_L$ | collector load | 4.7 kΩ |
| $C_\pi, C_\mu$ | | 60 pF, 4 pF |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left v_s',
    'resistor 0,3 2,3 R_s',
    'capacitor 2,3 2,0 C_{pi}',
    'capacitor 2,3 5,3 C_{mu}',
    'icontrolled 5,3 5,0 g_m v',
    'resistor 7,3 7,0 R_L',
    'wire 5,3 7,3',
    'wire 0,0 7,0',
], 'A capacitor from output to input of an inverting stage')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

$C_\mu$ connects the input to an output that moves $A = g_mR_L$ times more, in the opposite direction. The voltage across it is $(1+A)$ times the input, so it draws $(1+A)$ times the current:

$$C_M = C_\mu (1 + g_m R_L) \tag{1}$$

and the input pole falls to

$$f_H \approx \frac{1}{2\pi (R_s \parallel r_\pi)\,(C_\pi + C_M)} \tag{2}$$

**Gain times bandwidth is bounded**: raising $R_L$ raises the gain and $C_M$ together. A cascode holds the collector of the input transistor still, so $A \approx 1$ there and $C_M \approx 2C_\mu$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
gm = 40e-3
rpi = 150 / gm
Cp, Cm, Rs, RL = 60e-12, 4e-12, 600, 4.7e3
Rp = 1 / (1/Rs + 1/rpi)
CM = Cm * (1 + gm*RL)
fH = 1 / (2*np.pi*Rp*(Cp + CM))
print(f'C_M = {1e12*CM:.0f} pF;  estimate f_H = {fH/1e3:.0f} kHz')
```

```text
C_M = 756 pF;  estimate f_H = 377 kHz
```

```python
f = np.logspace(3, 9, 600)
ce = ['V1 s 0 ac(1,0)', 'R1 s b 600', f'R2 b 0 {rpi:.9g}', 'C1 b 0 60p', 'C2 b c 4p', 'G1 c 0 b 0 40m', 'R3 c 0 4.7k']
cas = ['V1 s 0 ac(1,0)', 'R1 s b 600', f'R2 b 0 {rpi:.9g}', 'C1 b 0 60p', 'C2 b m 4p', 'G1 m 0 b 0 40m',
       f'R4 m 0 {rpi:.9g}', 'C3 m 0 60p', 'G2 c m 0 m 40m', 'C4 c 0 4p', 'R3 c 0 4.7k']
a, b = circuit_ac(ce, f), circuit_ac(cas, f)
A, B = np.abs(a.v['c']), np.abs(b.v['c'])

def corner(G):
    return f[G < G[0]/np.sqrt(2)][0]

print(f'common emitter: gain {A[0]:.0f}, f_H {corner(A)/1e3:.0f} kHz\ncascode:        gain {B[0]:.0f}, f_H {corner(B)/1e3:.0f} kHz')
plt.figure()
plt.semilogx(f, 20*np.log10(A), color=ORANGE, linewidth=2, label='common emitter')
plt.semilogx(f, 20*np.log10(B), color=BLUE, linewidth=2, label='cascode')
plt.ylim(-20, 50)
plt.legend(loc='lower left'); plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)'); plt.title('Same gain, much more bandwidth')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
common emitter: gain 162, f_H 367 kHz
cascode:        gain 161, f_H 3767 kHz
```

## Check

The estimate (2) against the solver, and the improvement from the cascode.

```python
assert abs(corner(A)/fH - 1) < 0.1, '(2)'
assert corner(B) > 3*corner(A), 'cascode'
assert abs(B[0]/A[0] - 1) < 0.02, 'same gain'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Because it sees the whole voltage gain: 4 pF act as about 750 pF. The cascode removes the multiplication and gains several times in bandwidth.

## Limits

- **The approximation (2)** ignores the second pole and the right-half-plane zero.
- **Followers have no Miller effect**, their gain being near 1.

## Exercises

1. $C_M$ with $R_L = 1$ kΩ?
2. $f_H$ with a source of 50 Ω?
3. Why is this useful in op-amp compensation (chapter 9.7)?

### Solutions

```python
print(f'1.  {1e12*Cm*(1 + gm*1e3):.0f} pF')
print(f'2.  about {1/(2*np.pi*1/(1/50 + 1/rpi)*(Cp + CM))/1e6:.1f} MHz')
print('3.  a small capacitor makes a large one, and places a very low dominant pole')
```

```text
1.  164 pF
2.  about 4.0 MHz
3.  a small capacitor makes a large one, and places a very low dominant pole
```

## Summary

- Capacitance between input and inverted output is multiplied by $1 + A$.
- The cascode cures it.

**Next:** [chapter 8.4](../04-open-circuit-time-constants/lesson.m.md): estimating bandwidth by hand.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
