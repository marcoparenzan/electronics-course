# 12.13 A clock at work

**Question.** The astable gives a square wave. What do I do with it? How does one clock become a slow chaser of lights, a ladder of octaves, and a tone I can hear?

**You need:** [chapter 12.5](../05-counters-and-state-machines/lesson.m.md), [chapter 12.8](../08-the-clock/lesson.m.md) and [chapter 12.11](../11-the-astable/lesson.m.md). **You get:** a binary counter clocked by the astable, with its divide-by-2, 4, 8 and 16 outputs; a one-hot decoder that runs a light along eight LEDs; the reason a divided clock is always at 50 % duty; and a 440 Hz tone, with its spectrum.

## The circuit

The astable of chapter 12.11 drives the clock input of a 4-bit binary counter (chapter 12.5). The counter state is the number of rising edges since the start, and the output $Q_i$ is bit $i$ of that number.

| Symbol | Meaning | Value |
|---|---|---|
| $R_1,\ R_2,\ C$ | astable timing parts | 1 kΩ, 10 kΩ, chosen below |
| $f_{clk},\ T,\ D$ | clock frequency, period, duty cycle | 3520 Hz |
| $n$ | number of rising edges so far | |
| $Q_0 \dots Q_3$ | outputs of the counter | |

```python
from circuits import schematic

schematic([
    'terminal 0,6 @left V_{CC}',
    'wire 0,6 2,6',
    'wire 2,6 4.5,6',
    'wire 4.5,6 4.5,5.5',
    'resistor 2,6 2,3.6 R_1',
    'resistor 2,3.6 2,1.2 R_2',
    'capacitor 2,1.2 2,0 C',
    'ground 2,0',
    'dot 2,3.6',
    'dot 2,1.2',
    'wire 2,3.6 3.5,3.6',
    'wire 2,1.2 3.5,1.2',
    'wire 3.5,0.5 5.5,0.5',
    'wire 5.5,0.5 5.5,5.5',
    'wire 5.5,5.5 3.5,5.5',
    'wire 3.5,5.5 3.5,0.5',
    'text 4.5,3 555',
    'wire 4.5,0.5 4.5,0',
    'ground 4.5,0',
    'wire 5.5,3 7,3',
    'wire 7,0.5 9.5,0.5',
    'wire 9.5,0.5 9.5,5.5',
    'wire 9.5,5.5 7,5.5',
    'wire 7,5.5 7,0.5',
    'text 8.25,3 counter',
    'wire 9.5,4.5 11,4.5',
    'wire 9.5,3.5 11,3.5',
    'wire 9.5,2.5 11,2.5',
    'wire 9.5,1.5 11,1.5',
    'terminal 11,4.5 @right Q_3',
    'terminal 11,3.5 @right Q_2',
    'terminal 11,2.5 @right Q_1',
    'terminal 11,1.5 @right Q_0',
], 'A 555 clock and a counter')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The clock from (1)–(3) of chapter 12.11, with $t_H = \ln 2\,(R_1+R_2)\,C$ and $T = \ln 2\,(R_1+2R_2)\,C$:

$$\text{clk}(t) = \begin{cases}1 & (t \bmod T) < t_H\\ 0 & \text{otherwise}\end{cases}, \qquad n(t) = \lfloor t/T \rfloor \tag{1}$$

The counter output $Q_i$ is bit $i$ of $n$. It changes every $2^i$ clock periods, so it has the period $2^{i+1}T$:

$$Q_i(t) = \left\lfloor \frac{n(t)}{2^i} \right\rfloor \bmod 2, \qquad f_{Q_i} = \frac{f_{clk}}{2^{\,i+1}} \tag{2}$$

and, whatever the duty cycle $D$ of the clock, it is high for exactly half of its period. A one-hot decoder lights the LED $j$ when the three low bits of $n$ equal $j$:

$$\text{LED}_j = \big[\, n \bmod 8 = j \,\big] \tag{3}$$

A square wave of amplitude $A$ and duty cycle $D$ has the harmonics (chapter 12.8)

$$c_k = \frac{2A}{k\pi}\,\big|\sin(k\pi D)\big| \tag{4}$$

so at $D = \tfrac12$ the even harmonics vanish.

## Compute

$C$ is chosen so that the clock runs at 3520 Hz. Eight times slower, the counter's third bit is 440 Hz, the A above middle C.

```python
import numpy as np
import matplotlib.pyplot as plt
from IPython.display import Audio, display

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
R1, R2, fclk = 1e3, 10e3, 3520
C = 1/(np.log(2)*(R1 + 2*R2)*fclk)
tH = np.log(2)*(R1 + R2)*C
T = 1/fclk
D = tH/T
print(f'C = {C*1e9:.2f} nF,  t_H = {tH*1e6:.1f} us,  T = {T*1e6:.1f} us,  D = {D:.3f}')
```

```text
C = 19.52 nF,  t_H = 148.8 us,  T = 284.1 us,  D = 0.524
```

### The counter

Twenty clock periods at 50 samples each, and the four outputs stacked. The edges of each trace are counted over 32 periods.

```python
dt = T/50
t = (np.arange(32*50) + 0.5)*dt
clk = (np.mod(t, T) < tH).astype(float)
n = np.floor(t/T)
Q = np.array([np.mod(np.floor(n/2**i), 2) for i in range(4)])
rises = np.array([np.sum(np.diff(Q[i]) > 0) for i in range(4)])
print(rises)
m = t < 20*T
plt.figure(figsize=(6.2, 5.2))
plt.plot(t[m]*1e3, clk[m], color=ORANGE, linewidth=1.5)
for i in range(4):
    plt.plot(t[m]*1e3, Q[i][m] + 1.5*(i + 1), color=BLUE, linewidth=1.5)
plt.xlabel('time (ms)'); plt.ylabel('clk, Q_0 ... Q_3 (stacked)'); plt.title('Each output runs at half the rate of the one before')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
[16  8  4  2]
```

### A light that runs

Decode the three low bits (3). With a clock of about 8 Hz (a slower $C$) the light runs along the eight LEDs in one second. The table shows which one is on at each clock period.

```python
for k in range(12):
    s = ['.']*8
    s[k % 8] = '#'
    print(f'{k:2d}   ' + ''.join(s))
k = np.arange(64)
led = np.array([(k % 8 == j).astype(float) for j in range(8)])
```

```text
 0   #.......
 1   .#......
 2   ..#.....
 3   ...#....
 4   ....#...
 5   .....#..
 6   ......#.
 7   .......#
 8   #.......
 9   .#......
10   ..#.....
11   ...#....
```

### Halving makes a square wave

The clock has $D = 52.4\,\%$. Sampled over 0.1 s at 100 samples per clock period, each trace is measured, for the clock and $Q_0 \dots Q_3$.

```python
fs = 100*fclk
N = round(0.1*fs)
t = (np.arange(N) + 0.5)/fs
clk = (np.mod(t, T) < tH).astype(float)
n = np.floor(t/T)
duty = np.array([clk.mean()] + [np.mod(np.floor(n/2**i), 2).mean() for i in range(4)])
print('duty of clk, Q0..Q3: ' + ' '.join(f'{d:.4f}' for d in duty))
```

```text
duty of clk, Q0..Q3: 0.5200 0.5000 0.5000 0.5000 0.5000
```

### The spectrum, and the tone

The harmonics of the clock and of $Q_2$ (440 Hz) at the multiples of 440 Hz, by a direct projection on a sine and a cosine, against (4). The clock's harmonics differ from (4) by a few percent, because with 100 samples per period the edges are rounded to the sampling grid.

```python
def harm(x, t, f):
    w = 2*np.pi*f*t
    return 2/len(x)*np.hypot(np.sum(x*np.cos(w)), np.sum(x*np.sin(w)))

q2 = np.mod(np.floor(n/4), 2)
hc = np.array([harm(clk, t, 440*k) for k in range(1, 25)])
hq = np.array([harm(q2, t, 440*k) for k in range(1, 25)])
kc = (3520*np.arange(1, 4)/440).astype(int)
pc = 2*np.abs(np.sin(np.arange(1, 4)*np.pi*D))/(np.arange(1, 4)*np.pi)
print('clock:', np.round(hc[kc - 1], 4), ' formula', np.round(pc, 4))
print('Q2:    k = 1, 2, 3, 5: ', np.round(hq[[0, 1, 2, 4]], 4))
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.stem(440*np.arange(1, 25), hc, linefmt=ORANGE, markerfmt='o', basefmt=' '); plt.ylabel('amplitude'); plt.title('The clock, 3520 Hz, D = 52.4 %')
plt.subplot(2, 1, 2); plt.stem(440*np.arange(1, 25), hq, linefmt=BLUE, markerfmt='o', basefmt=' '); plt.xlabel('frequency (Hz)'); plt.ylabel('amplitude'); plt.title('Q_2, 440 Hz: odd harmonics only')
plt.show()
```

![Figure 3](lesson.py_images/cell-013-1.png)

```text
clock: [0.6355 0.0399 0.2088]  formula [0.6348 0.0474 0.2069]
Q2:    k = 1, 2, 3, 5:  [0.6366 0.     0.2122 0.1273]
```

Listen to $Q_2$: one second at 44.1 kHz, at low level.

```python
fa = 44100
ta = (np.arange(fa) + 0.5)/fa
tone = 0.2*(np.mod(np.floor(np.floor(ta/T)/4), 2) - 0.5)*2
display(Audio(tone, rate=fa, normalize=False))
```

[Listen (WAV)](lesson.py_images/cell-015-1.wav)

## Check

```python
assert np.array_equal(rises, [16, 8, 4, 2]), 'divide by 2, 4, 8, 16'
assert np.all(led.sum(axis=0) == 1) and np.all(led.sum(axis=1) == 8), 'one LED at a time, each one eighth'
assert abs(duty[0] - D) < 0.01, 'clock duty'
assert np.max(np.abs(duty[1:] - 0.5)) < 0.005, 'a divided clock is at 50 %'
assert np.max(np.abs(hc[kc - 1] - pc)) < 0.01, '(4)'
assert hq[1] < 0.01 and abs(hq[2]/hq[0] - 1/3) < 0.01 and abs(hq[0] - 2/np.pi) < 0.02, '(4) at 50 %'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The astable is the clock; a counter turns it into a family of slower square waves, each exactly at 50 % duty, and a decoder turns the count into a position. From 3520 Hz the third bit gives 440 Hz and has only odd harmonics, a clean square tone.

## Limits

- The counter is ideal: its outputs change at the clock edges with no delay and no glitch. Chapter 12.5 discusses the ripple of a real chain, and chapter 12.12 the limits of the clock itself.
- The decoder is shown as a mathematical rule, without its gates: a real decoder can glitch at the changes of state.
- The sound is what the numbers say; a loudspeaker and the room colour it.
- The tone is a square wave of amplitude 0.2; at full scale it would be very loud.

## Exercises

1. Which counter output gives 55 Hz, from the same 3520 Hz clock?
2. At what clock frequency does the chaser go round eight LEDs in one second?
3. What duty cycle does $Q_0$ have if the clock has $D = 0.9$?

### Solutions

```python
b = int(np.log2(3520/55)) - 1
print(f'1.  bit {b}: 3520/{2**(b + 1)} = {3520/2**(b + 1):.0f} Hz')
print(f'2.  {8:.0f} Hz')
print(f'3.  {50:.0f} %, whatever D is')
```

```text
1.  bit 5: 3520/64 = 55 Hz
2.  8 Hz
3.  50 %, whatever D is
```

## Summary

- A counter divides a clock by 2, 4, 8, 16, and each output is a square wave at 50 % duty, whatever the duty cycle of the clock.
- A decoder turns the count into one-hot outputs, a running light.
- The divided square wave has only odd harmonics; the third bit of a 3520 Hz clock is the note A at 440 Hz.

**Next:** [chapter 12.14](../14-pwm-and-crystals/lesson.m.md).
