# 9.3 Feedback, bandwidth and distortion

**Question.** Feedback costs gain. What else does it buy?

**You need:** [chapter 9.1](../01-negative-feedback/lesson.m.md) and [chapter 7.7](../../07-one-transistor-amplifiers/07-distortion/lesson.m.md). **You get:** wider bandwidth and less distortion, both by $1+T$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A_0, f_p$ | open-loop gain and pole | 1000, 1 kHz |
| $\beta$ | | 0 to 0.1 |

## Equations

With a one-pole amplifier $A(s) = A_0/(1 + s/\omega_p)$, equation (1) of chapter 9.1 gives

$$A_f(s) = \frac{A_0/(1+A_0\beta)}{1 + s/[\omega_p (1 + A_0\beta)]} \tag{1}$$

Gain divided by $1+T$, bandwidth multiplied by it: the **product stays** $A_0 f_p$.

For a curved amplifier $y = g(x)$, with feedback the output solves

$$y = g(u - \beta y) \tag{2}$$

The distortion of the amplifier is divided by about $1+T$, at the same output level. It does nothing once the amplifier saturates: there the loop gain is zero.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.optimize import brentq

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
A0, fp = 1000, 1e3
betas = [0, 0.009, 0.099]
f = np.logspace(1, 7, 400)
bw, g0 = np.zeros(3), np.zeros(3)
plt.figure()
for k, b in enumerate(betas):
    H = A0 / (1 + 1j*f/fp)
    Hf = H / (1 + H*b)
    plt.semilogx(f, 20*np.log10(np.abs(Hf)), color=BLUE, linewidth=2)
    bw[k] = f[np.abs(Hf) < abs(Hf[0])/np.sqrt(2)][0]
    g0[k] = abs(Hf[0])
plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)'); plt.title('Less gain, more bandwidth')
plt.show()
for gain, width in zip(g0, bw):
    print(f'gain {gain:6.0f}   bandwidth {width:7.0f} Hz   product {gain*width/1e6:.2f} MHz')
```

![Figure 1](lesson.py_images/cell-005-1.png)

```text
gain   1000   bandwidth    1035 Hz   product 1.04 MHz
gain    100   bandwidth   10175 Hz   product 1.02 MHz
gain     10   bandwidth  103523 Hz   product 1.04 MHz
```

### Distortion

An amplifier of gain 100 that compresses, $g(x) = \tanh(100x + 0.15) - \tanh 0.15$, driven for the same output of 0.5.

```python
def g(x):
    return np.tanh(100*x + 0.15) - np.tanh(0.15)

N = 256
th = 2*np.pi*np.arange(N)/N
# open loop: find the input for an output amplitude of 0.5
x = np.arctanh(0.5*np.sin(th) + np.tanh(0.15)) - 0.15      # exact inverse
x = x / 100
X = np.abs(np.fft.fft(x))
x1 = (2*X[1]/N) * np.sin(th)                               # the same input without its distortion
y1 = g(x1)

def closed(u, beta, g):
    return np.array([brentq(lambda v: v - g(un - beta*v), -2, 2) for un in u])

beta = 0.09
T = 100*(1 - np.tanh(0.15)**2)*beta
u = x1*(1 + T)
y2 = closed(u, beta, g)

def thd(y):
    Y = np.abs(np.fft.fft(y - np.mean(y)))
    return np.linalg.norm(Y[2:8]) / Y[1]

print(f'open loop THD {100*thd(y1):.2f}%;  closed loop {100*thd(y2):.3f}%;  1 + T = {1 + T:.1f}')
```

```text
open loop THD 4.29%;  closed loop 0.669%;  1 + T = 9.8
```

```python
def residue(y, th):
    X = np.fft.fft(y) * 2 / len(y)
    return y - np.real(X[0])/2 - np.real(X[1]*np.exp(1j*th))        # what is left without mean and fundamental

plt.figure()
plt.plot(th/(2*np.pi), residue(y1, th), color=ORANGE, linewidth=2, label='open loop')
plt.plot(th/(2*np.pi), residue(y2, th), color=BLUE, linewidth=2, label='with feedback')
plt.legend(); plt.xlabel('periods'); plt.ylabel('distortion'); plt.title('What is left after removing the sine')
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

## Check

The constant product from (1), and the distortion improved by about $1+T$.

```python
assert np.max(np.abs(g0*bw/(A0*fp) - 1)) < 0.05, '(1)'
ratio = thd(y1) / thd(y2)
print(f'ratio = {ratio:.4f}')
assert ratio > 0.6*(1+T) and ratio < 1.6*(1+T), 'distortion'
print('all checks passed')
```

```text
ratio = 6.4187
all checks passed
```

### Answer

Bandwidth and linearity. The bandwidth grows by exactly the factor lost in gain; the distortion falls by a factor of the same order, here somewhat less than $1+T$ because the loop gain changes over the wave.

## Limits

- **Two or more poles** make the closed loop peak or oscillate (9.4).
- **Noise at the input is not reduced** by feedback.
- **Saturation and slew rate** are not cured.

## Exercises

1. Bandwidth at a closed gain of 100 with $GBW = 1$ MHz?
2. Why feed back around the output stage in particular?
3. Distortion 2% open loop, $T = 99$: closed loop?

### Solutions

```python
print(f'1.  10 kHz\n2.  it distorts most, and feedback divides what happens inside the loop\n3.  about {2/100:.2f}%')
```

```text
1.  10 kHz
2.  it distorts most, and feedback divides what happens inside the loop
3.  about 0.02%
```

## Summary

- Gain × bandwidth constant.
- Distortion divided by $1+T$ while the amplifier is linear enough.

**Next:** [chapter 9.4](../04-loop-gain-when-feedback-oscillates/lesson.m.md): the danger.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
