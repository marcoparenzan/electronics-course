# 12.7 Analogue to digital

**Question.** How much information is lost when a voltage becomes a number?

**You need:** [chapter 12.6](../06-digital-to-analogue/lesson.m.md). **You get:** quantisation noise, the successive-approximation converter, the flash converter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | bits | 4 to 12 |
| $V_{FS}$ | full scale | 2.56 V |

```python
from circuits import schematic

schematic([
    'terminal 0,3 @left v_{in}',
    'wire 0,3 2.5,3',
    'opamp 4,2.5',
    'wire 5.5,2.5 6.5,2.5',
    'box 6.5,2.5 9.5,2.5 logic',
    'box 3,0 6,0 DAC',
    'wire 8,2.1 8,0',
    'wire 8,0 6,0',
    'wire 3,0 1.5,0',
    'wire 1.5,0 1.5,2',
    'wire 1.5,2 2.5,2',
    'terminal 10.5,2.5 @right code',
    'wire 9.5,2.5 10.5,2.5',
], 'Successive approximation: comparator, logic, DAC')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Rounding to the nearest step $\Delta = V_{FS}/2^N$ leaves an error between $\pm\Delta/2$, roughly uniform, with mean square $\Delta^2/12$. For a full-scale sine

$$SNR = 10\log_{10}\frac{(V_{FS}/2)^2/2}{\Delta^2/12} \approx 6.02\,N + 1.76\ \text{dB} \tag{1}$$

Each bit is worth **6 dB**.

A **successive-approximation** converter finds the code one bit at a time, from the most significant, asking the comparator $N$ times. A **flash** converter asks $2^N - 1$ comparators at once.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
VFS = 2.56

def sar(v, N, VFS):
    code = 0
    for k in range(N - 1, -1, -1):
        trial = code + 2**k
        if v >= trial*VFS/2**N:
            code = trial
    return code

v = 1.7
code = sar(v, 8, VFS)
print(f'code = {code}')
reconstructed = code*VFS/256
print(f'reconstructed = {reconstructed:.4f}')
```

```text
code = 170
reconstructed = 1.7000
```

### The noise

```python
t = np.arange(20000)/20000
x = (VFS/2)*(1 + 0.999*np.sin(2*np.pi*137.31*t))
bits = np.arange(4, 13)
snr = np.zeros(len(bits))
for m, b in enumerate(bits):
    D = VFS/2**int(b)
    e = np.minimum(np.floor(x/D), 2**int(b) - 1)*D + D/2 - x
    snr[m] = 10*np.log10(np.var(x)/np.mean(e**2))
for b, measured in zip(bits, snr):
    print(f'{b:3d} bits   {measured:7.4f} dB   (1) {6.02*b + 1.76:7.4f} dB')
D = VFS/16
e = np.floor(x/D)*D + D/2 - x
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(t[:400], x[:400], color=GRAY); plt.plot(t[:400], x[:400] + e[:400], color=BLUE, linewidth=2); plt.ylabel('V'); plt.title('4 bits: signal, steps and error')
plt.subplot(2, 1, 2); plt.plot(t[:400], 1e3*e[:400], color=ORANGE); plt.ylabel('error (mV)'); plt.xlabel('time (s)')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
  4 bits   25.3542 dB   (1) 25.8400 dB
  5 bits   31.5451 dB   (1) 31.8600 dB
  6 bits   37.7037 dB   (1) 37.8800 dB
  7 bits   43.8391 dB   (1) 43.9000 dB
  8 bits   49.9524 dB   (1) 49.9200 dB
  9 bits   56.0234 dB   (1) 55.9400 dB
 10 bits   62.0069 dB   (1) 61.9600 dB
 11 bits   67.9527 dB   (1) 67.9800 dB
 12 bits   73.9827 dB   (1) 74.0000 dB
```

### The flash converter

```python
levels = np.arange(1, 8)*VFS/8
therm = (1.7 > levels).astype(int)
print(f'therm = {therm}')
flashCode = int(np.sum(therm))
print(f'flashCode = {flashCode}')
```

```text
therm = [1 1 1 1 1 0 0]
flashCode = 5
```

## Check

The measured signal-to-noise ratio follows (1), and both converters give the truncated value of the input.

```python
assert code == int(np.floor(v/VFS*256)) and flashCode == int(np.floor(v/VFS*8)), 'codes'
assert np.max(np.abs(snr - (6.02*bits + 1.76))) < 0.5, '(1)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

An error of at most half a step, which behaves as noise of power $\Delta^2/12$: 6 dB of signal-to-noise per bit.

## Limits

- **A real converter has less** than its nominal bits (effective number of bits).
- Sampling in time is the other half: chapter 13.10.

## Exercises

1. SNR of an ideal 16-bit converter?
2. Comparators in an 8-bit flash?
3. Effective bits if the measured SNR is 62 dB?

### Solutions

```python
print(f'1.  {6.02*16 + 1.76:.0f} dB')
print(f'2.  {2**8 - 1:d}')
print(f'3.  {(62 - 1.76)/6.02:.1f}')
```

```text
1.  98 dB
2.  255
3.  10.0
```

## Summary

- 6 dB per bit.
- SAR: $N$ steps; flash: $2^N-1$ comparators.

**Next:** part 13, automatic control.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
