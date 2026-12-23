# 12.8 The clock

**Question.** A chip needs a steady square wave to pace it. What must that wave guarantee, and what does a square wave do to the rest of the circuit?

**You need:** [chapter 12.4](../04-latches-and-flip-flops/lesson.m.md), [chapter 12.5](../05-counters-and-state-machines/lesson.m.md) and [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md). **You get:** period, frequency and duty cycle, the speed limit set by the delays between two flip-flops, and the spectrum of a square wave with real edges.

## The circuit

Two flip-flops with logic between them, paced by one clock.

| Symbol | Meaning | Value |
|---|---|---|
| $T,\ f$ | period, frequency | $f = 1/T$ |
| $D$ | duty cycle, the fraction of the period spent high | |
| $t_{cq}$ | clock to output delay of a flip-flop | 20 ns |
| $t_{logic}$ | delay of the logic between the two flip-flops | 25 ns |
| $t_{su}$ | setup time (chapter 12.4) | 15 ns |
| $t_{skew}$ | the clock reaches the two flip-flops at slightly different times | 2 ns |
| $t_w$ | shortest high or low pulse the flip-flop accepts | 12 ns |
| $t_r$ | rise and fall time of the clock | |

The delays are of the order of size of a slow CMOS family. They are chosen for this lesson and are not those of a datasheet.

```python
from circuits import schematic

schematic([
    'terminal -1,3 @left D',
    'wire -1,3 0,3',
    'box 0,3 2,3 flip-flop A',
    'wire 2,3 4,3',
    'box 4,3 6,3 logic',
    'wire 6,3 8,3',
    'box 8,3 10,3 flip-flop B',
    'wire 10,3 11,3',
    'terminal 11,3 @right Q',
    'terminal 0,0.5 @left clock',
    'wire 0,0.5 1,0.5',
    'wire 1,0.5 9,0.5',
    'wire 1,0.5 1,2.6',
    'wire 9,0.5 9,2.6',
], 'Data leaves A at one clock edge and must reach B before the next')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

A clock is a periodic square wave. Its three numbers are

$$f = \frac{1}{T}, \qquad D = \frac{t_{high}}{T} \tag{1}$$

**Speed limit.** Data leaves flip-flop A at one edge, crosses the logic and must be stable at B one setup time before the next edge. The period must hold the whole trip:

$$T \;\ge\; t_{cq} + t_{logic} + t_{su} + t_{skew} \tag{2}$$

**Pulse width.** A flip-flop also needs the clock to stay high, and to stay low, for at least $t_w$:

$$\min(D,\,1-D)\;T \;\ge\; t_w \tag{3}$$

**Spectrum.** A square wave of amplitude $A$ and duty cycle $D$ is the sum of its average and of harmonics of the clock frequency:

$$v(t) = AD + \sum_{k\ge 1}\frac{2A}{\pi k}\,\sin(\pi k D)\,\cos(2\pi k f t) \tag{4}$$

At $D = 1/2$ the even harmonics vanish, because $\sin(\pi k/2) = 0$ for even $k$. A real edge takes a time $t_r$. A rise and a fall of that duration multiply the $k$-th harmonic by a second sinc:

$$c_k = 2AD\;\mathrm{sinc}(kD)\;\mathrm{sinc}\!\left(\frac{k\,t_r}{T}\right), \qquad \mathrm{sinc}(x) = \frac{\sin\pi x}{\pi x} \tag{5}$$

Up to about $k \approx T/(\pi t_r)$ the harmonics fall as $1/k$; above it, as $1/k^2$. A slower edge puts less energy at high frequency, and so does less harm to the neighbours of the clock wire.

## Compute

The delays first: the limit (2), and the duty cycles that (3) allows at four clock frequencies.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
```

```python
tcq, tlogic, tsu, tskew, tw = 20e-9, 25e-9, 15e-9, 2e-9, 12e-9
Tmin = tcq + tlogic + tsu + tskew
fmax = 1/Tmin
print(f'fmax = {fmax:.5g}')
f = np.array([1e6, 10e6, 16e6, 40e6])
T = 1/f
slack_ns = 1e9*(T - Tmin)
print('slack_ns =', np.round(slack_ns, 2))
Dmin = tw/T
print('allowed duty cycle, lowest =', np.round(Dmin, 3), ' highest =', np.round(1 - Dmin, 3))
```

```text
fmax = 1.6129e+07
slack_ns = [ 9.38e+02  3.80e+01  5.00e-01 -3.70e+01]
allowed duty cycle, lowest = [0.012 0.12  0.192 0.48 ]  highest = [0.988 0.88  0.808 0.52 ]
```

Now the spectrum, from the samples of one period. The Fourier transform of those samples gives the harmonics directly, and (4) predicts them.

### Two duty cycles

```python
N = 4096
k = np.arange(1, 13)
def harm(x): return np.abs(np.fft.fft(x))*2/len(x)
def square(D): return (np.mod(np.arange(N)/N, 1) < D).astype(float)
def analytic(D): return 2*np.abs(np.sin(np.pi*k*D))/(np.pi*k)
H50, H25 = harm(square(0.5)), harm(square(0.25))
h50, h25 = H50[k], H25[k]
a50, a25 = analytic(0.5), analytic(0.25)
table = np.column_stack([k, h50, a50, h25, a25])
print(np.round(table, 5))
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.stem(k, h50); plt.ylabel('amplitude'); plt.title('Duty cycle 50 %: only the odd harmonics')
plt.subplot(2, 1, 2); plt.stem(k, h25); plt.ylabel('amplitude'); plt.xlabel('harmonic number'); plt.title('Duty cycle 25 %: the even ones appear, but not every fourth')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
[[ 1.       0.63662  0.63662  0.45016  0.45016]
 [ 2.       0.       0.       0.31831  0.31831]
 [ 3.       0.21221  0.21221  0.15005  0.15005]
 [ 4.       0.       0.       0.       0.     ]
 [ 5.       0.12732  0.12732  0.09003  0.09003]
 [ 6.       0.       0.       0.1061   0.1061 ]
 [ 7.       0.09095  0.09095  0.06431  0.06431]
 [ 8.       0.       0.       0.       0.     ]
 [ 9.       0.07074  0.07074  0.05002  0.05002]
 [10.       0.       0.       0.06366  0.06366]
 [11.       0.05788  0.05787  0.04092  0.04092]
 [12.       0.       0.       0.       0.     ]]
```

### An edge that takes time

A clock with edges of $0.02\,T$, $0.1\,T$ and $0.2\,T$. The edge is a ramp, so the wave is a trapezoid. The odd harmonics follow (5); the amplitudes are in dB, with a floor at $-120$ dB where a harmonic vanishes.

```python
k = np.arange(1, 100, 2)
t = np.arange(N)/N
def edge(u, tr): return np.clip((u + tr/2)/tr, 0, 1)
def trap(D, tr): return edge(t - 0.25, tr) - edge(t - 0.25 - D, tr)
def sinc(x): return np.sin(np.pi*x)/(np.pi*x)
tr = [0.02, 0.1, 0.2]
H, err = [], []
for r in tr:
    h = harm(trap(0.5, r))[k]
    c = 2*0.5*np.abs(sinc(k*0.5)*sinc(k*r))
    err.append(np.max(np.abs(h - c)))
    H.append(h)
ideal = 2/(np.pi*k)
print('errors =', np.array(err))
plt.figure()
plt.semilogx(k, 20*np.log10(ideal), color=GRAY, linewidth=2, label='ideal edge')
for h, r, colour in zip(H, tr, (BLUE, ORANGE, 'k')):
    plt.semilogx(k, 20*np.log10(np.maximum(h, 1e-6)), color=colour, linewidth=2, label=f'edge {r} T')
plt.xlabel('harmonic number'); plt.ylabel('amplitude (dB)'); plt.title('Slower edges remove the high harmonics')
plt.legend()
plt.show()
```

![Figure 3](lesson.py_images/cell-010-1.png)

```text
errors = [1.53031522e-06 1.93388979e-08 8.41234297e-08]
```

## Check

The sampled spectrum agrees with (4), the even harmonics vanish at 50 %, the trapezoid agrees with (5), and (2) and (3) fix the working range.

```python
assert np.max(np.abs(h50 - a50)) < 1e-3, '(4), 50 %'
assert np.max(np.abs(h25 - a25)) < 1e-3, '(4), 25 %'
assert np.max(H50[2:13:2]) < 1e-9, 'even harmonics'
assert np.max(err) < 2e-3, '(5)'
assert np.all(slack_ns[:3] > 0) and slack_ns[3] < 0, '(2)'
assert abs(fmax - 1/62e-9) < 1, 'fmax'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The clock has to be periodic, with high and low pulses that are long enough, and slow enough that data crosses the logic between two edges: with these delays at most 16 MHz. A square wave is a comb of odd harmonics, and the edges decide how far the comb extends.

## Limits

- **Skew** is a single number here. In a real board it depends on the wires and differs from pair to pair.
- The clock is **ideal in time**: no jitter, no drift. Chapter 12.12 gives it both.
- Delays depend on supply voltage, temperature and the individual chip; a design uses the worst case, not the typical one.
- The trapezoid has equal rise and fall; real edges are different and not straight.

## Exercises

1. At 10 MHz the duty cycle is 10 %. Does (3) hold?
2. What is the amplitude of the third harmonic relative to the fundamental at $D = 1/2$?
3. The clock has an edge of 5 ns at 10 MHz. Above which harmonic number does the spectrum fall as $1/k^2$?

### Solutions

```python
print(f'1.  the high pulse is {0.1*1e9/10e6:.0f} ns against {1e9*tw:.0f} ns needed: it is too short')
print(f'2.  {h50[2]/h50[0]:.3f}, which is 1/3')
print(f'3.  above k = T/(pi tr) = {1/10e6/(np.pi*5e-9):.1f}')
```

```text
1.  the high pulse is 10 ns against 12 ns needed: it is too short
2.  0.333, which is 1/3
3.  above k = T/(pi tr) = 6.4
```

## Summary

- A clock is a period, a duty cycle and an edge; the delays between flip-flops set the shortest period, the setup of the flip-flop the shortest pulse.
- A square wave at 50 % has only odd harmonics, falling as $1/k$; the edge time sets where they start to fall faster.

**Next:** [chapter 12.9](../09-inside-the-555/lesson.m.md).
