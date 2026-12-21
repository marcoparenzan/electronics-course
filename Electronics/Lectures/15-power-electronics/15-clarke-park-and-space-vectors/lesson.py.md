# 15.15 Clarke, Park and space vectors

**Question.** Can three sinusoids be controlled as two constants?

**You need:** [chapter 15.14](../14-three-phase-systems/lesson.m.md) and [chapter 3.1](../../03-complex-numbers-and-alternating-current/01-complex-numbers-as-rotations/lesson.m.md). **You get:** the two transforms and the eight states of the inverter as vectors.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I$ | current amplitude | 10 A |
| $\varphi$ | lag | 30° |
| $V_{dc}$ | | 650 V |

## Equations

Three quantities summing to zero have only two degrees of freedom. **Clarke** projects them on two orthogonal axes, here keeping amplitudes:

$$\begin{bmatrix}\alpha\\\beta\end{bmatrix} = \frac23\begin{bmatrix}1 & -\tfrac12 & -\tfrac12\\ 0 & \tfrac{\sqrt3}{2} & -\tfrac{\sqrt3}{2}\end{bmatrix}\begin{bmatrix}a\\b\\c\end{bmatrix} \tag{1}$$

As a complex number, $\alpha + j\beta$ is a **space vector** that rotates at $\omega$. **Park** looks at it from axes rotating with it:

$$d + jq = (\alpha + j\beta)\,e^{-j\theta} \tag{2}$$

A balanced sinusoidal set becomes two constants, which a PI controller can hold without steady error. The inverter's $2^3$ states are six vectors of length $\frac23V_{dc}$ and two null ones.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
I, phi, N = 10, np.pi/6, 1000
t = np.arange(N)/N*0.02
th = 2*np.pi*50*t
abc = I*np.array([np.cos(th - phi), np.cos(th - 2*np.pi/3 - phi), np.cos(th + 2*np.pi/3 - phi)])
T = 2/3*np.array([[1, -1/2, -1/2], [0, np.sqrt(3)/2, -np.sqrt(3)/2]])
ab = T @ abc
s = ab[0] + 1j*ab[1]
dq = s*np.exp(-1j*th)
```

```python
plt.figure(figsize=(6.2, 5.6))
plt.subplot(2, 1, 1); plt.plot(1e3*t, abc[0], color=BLUE); plt.plot(1e3*t, abc[1], color=ORANGE); plt.plot(1e3*t, abc[2], color=GRAY); plt.ylabel('a b c'); plt.title('Three sinusoids, two constants')
plt.subplot(2, 1, 2); plt.plot(1e3*t, np.real(dq), color=BLUE, linewidth=2); plt.plot(1e3*t, np.imag(dq), color=ORANGE, linewidth=2); plt.ylabel('d q'); plt.ylim(-12, 12); plt.xlabel('time (ms)')
plt.show()
values = [np.mean(np.real(dq)), np.mean(np.imag(dq))]
print(f'values = [{values[0]:.4f} {values[1]:.4f}]')
```

![Figure 1](lesson.py_images/cell-006-1.png)

```text
values = [8.6603 -5.0000]
```

### The eight states

```python
Vdc = 650
a = np.exp(2j*np.pi/3)
vec = np.array([2/3*Vdc*((k//4) + a*((k//2) % 2) + a**2*(k % 2)) for k in range(8)])
plt.figure()
plt.plot(np.real(vec), np.imag(vec), 'o', color=BLUE)
corners = Vdc*2/3*np.exp(1j*np.pi/3*np.arange(7))
plt.plot(np.real(corners), np.imag(corners), color=GRAY)
circle = Vdc/np.sqrt(3)*np.exp(1j*np.linspace(0, 2*np.pi, 200))
plt.plot(np.real(circle), np.imag(circle), color=ORANGE, linewidth=2)
plt.axis('equal'); plt.grid(True); plt.xlabel('alpha (V)'); plt.ylabel('beta (V)'); plt.title('Hexagon of the inverter and the largest circle inside it')
plt.show()
radius = Vdc/np.sqrt(3)
print(f'radius = {radius:.4f}')
lengths = np.abs(vec)
print('lengths = [' + ' '.join(f'{x:.4f}' for x in lengths) + ']')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
radius = 375.2777
lengths = [0.0000 433.3333 433.3333 433.3333 433.3333 433.3333 433.3333 0.0000]
```

## Check

The $dq$ components are constant and equal to $I\cos\varphi$ and $-I\sin\varphi$.

```python
assert np.max(np.abs(dq - I*np.exp(-1j*phi))) < 1e-9, '(2)'
assert np.sum(lengths < 1e-9) == 2 and np.max(np.abs(lengths[1:7] - 2*Vdc/3)) < 1e-9, 'states'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, with a rotation that follows the grid or the rotor. Control is then the control of two DC quantities.

## Limits

- **The angle must be known**: a sensor, or a phase-locked loop (chapter 16.7).
- Space-vector modulation gives the same voltage limit as third-harmonic injection, $V_{dc}/\sqrt3$.

## Exercises

1. $d, q$ for current in phase with voltage?
2. Active power in $dq$ with this scaling?
3. Speed of the space vector at 50 Hz?

### Solutions

```python
print(f'1.  d = {I:d}, q = 0')
print('2.  P = 3/2 (vd id + vq iq)')
print('3.  50 turns per second')
```

```text
1.  d = 10, q = 0
2.  P = 3/2 (vd id + vq iq)
3.  50 turns per second
```

## Summary

- Clarke: two axes. Park: rotating axes.

**Next:** [chapter 15.16](../16-heat/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
