# 14.9 The room

**Question.** Can we measure what a room does to a sound, and undo it?

**You need:** [chapter 14.2](../02-from-fourier-to-the-fft/lesson.m.md) and [chapter 14.8](../08-the-equaliser/lesson.m.md). **You get:** impulse response from a sweep, reverberation time, convolution and the limits of correction.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 8000 Hz |
| $RT_{60}$ | reverberation time of the model room | 0.4 s |
| sweep | exponential, 50 to 3800 Hz | 1 s |

## Equations

A linear room is described by its **impulse response** $h$: the output is $y = x * h$, and in frequency $Y = XH$. Playing a sweep $x$ that covers the band and recording $y$,

$$h = \mathcal F^{-1}\!\left\{\frac{Y X^*}{|X|^2 + \epsilon}\right\} \tag{1}$$

The **reverberation time** $RT_{60}$ is the time for the level to fall 60 dB; a decaying tail $e^{-t/\tau}$ in pressure has $RT_{60} = 3\ln(10)\,\tau$. It is read on Schroeder's backward integral $E(t) = \int_t^\infty h^2$.

The model room here is invented: a direct sound, two echoes and a random tail.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from IPython.display import Audio, display

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
fs, RT = 8000, 0.4
tau = RT/(3*np.log(10))
np.random.seed(3)
t = np.arange(fs//2)/fs
h = 0.08*np.random.randn(len(t))*np.exp(-t/tau)
h[:40] = 0
h[0] = 1
h[96] = h[96] + 0.6
h[240] = h[240] - 0.4
T = 1
ts = np.arange(T*fs)/fs
f1, f2 = 50, 3800
k = np.log(f2/f1)
x = np.sin(2*np.pi*f1*T/k*(np.exp(ts*k/T) - 1))
y = np.convolve(x, h)
```

```python
N = 2**14
X = np.fft.fft(np.concatenate([x, np.zeros(N - len(x))]))
Y = np.fft.fft(np.concatenate([y, np.zeros(N - len(y))]))
he = np.real(np.fft.ifft(Y*np.conj(X)/(np.abs(X)**2 + 1e-3)))
he = he[:len(h)]
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(1e3*t, h, color=GRAY); plt.ylabel('true'); plt.title('Impulse response, true and measured')
plt.subplot(2, 1, 2); plt.plot(1e3*t, he, color=BLUE); plt.ylabel('from the sweep'); plt.xlabel('time (ms)')
plt.show()
match = np.sum(h*he)/np.sqrt(np.sum(h**2)*np.sum(he**2))
print(f'match = {match:.4f}')
```

![Figure 1](lesson.py_images/cell-006-1.png)

```text
match = 1.0000
```

### Reverberation time

```python
E = np.cumsum((h[399:]**2)[::-1])[::-1]
L = 10*np.log10(E/E[0])
tl = np.arange(len(L))/fs
i = np.flatnonzero(L < -5)[0]
j = np.flatnonzero(L < -25)[0]
RT60 = 60*(tl[j] - tl[i])/(L[i] - L[j])
print(f'RT60 = {RT60:.4f}')
plt.figure()
plt.plot(tl, L, color=BLUE, linewidth=2); plt.xlabel('time (s)'); plt.ylabel('dB'); plt.title('Energy decay'); plt.ylim(-50, 0)
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
RT60 = 0.3980
```

### Listen

Three short notes, dry and then in the room.

```python
n = np.arange(fs//8)/fs
env = np.exp(-n/0.02)
gap = np.zeros(fs//4)
dry = np.concatenate([np.sin(2*np.pi*440*n)*env, gap, np.sin(2*np.pi*554*n)*env, gap, np.sin(2*np.pi*659*n)*env, gap])
wet = np.convolve(dry, h)
display(Audio(dry, rate=fs))
display(Audio(wet, rate=fs))
```

[Listen (WAV)](lesson.py_images/cell-010-1.wav)

[Listen (WAV)](lesson.py_images/cell-010-2.wav)

### Trying to undo it

```python
H = np.fft.fft(np.concatenate([h, np.zeros(N - len(h))]))
range_dB = 20*np.log10(np.max(np.abs(H))/np.min(np.abs(H)))
print(f'range_dB = {range_dB:.4f}')
```

```text
range_dB = 44.0703
```

## Check

The sweep recovers the response; the reverberation time is the one built into the model.

```python
assert match > 0.95, '(1)'
assert abs(RT60/RT - 1) < 0.2, 'RT60'
assert range_dB > 20, 'deep holes'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Measure: yes, within the band of the sweep. Undo: only in part. The response has deep notches, and inverting them would need enormous gain that is right at one spot in the room only.

## Limits

- **Correction is local**: moving the head changes the response.
- Equalise broad features below a few hundred hertz; treat the rest with absorbers.

## Exercises

1. $\tau$ for $RT_{60} = 0.4$ s?
2. Delay of an echo from a wall 2 m farther?
3. Why a sweep and not a click?

### Solutions

```python
print(f'1.  {1e3*tau:.1f} ms')
print(f'2.  {1e3*2/343:.1f} ms')
print('3.  the sweep puts much more energy into the room: better signal to noise')
```

```text
1.  57.9 ms
2.  5.8 ms
3.  the sweep puts much more energy into the room: better signal to noise
```

## Summary

- $y = x * h$; measure $h$, understand before correcting.

**Next:** part 15, power electronics.

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
