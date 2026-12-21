# 13.13 Digital control

**Question.** How slow may a microcontroller run its PID before it differs from the analogue one?

**You need:** [chapter 13.8](../08-a-controller-made-of-op-amps/lesson.m.md) and [chapter 13.12](../12-frequency-response-of-discrete-systems/lesson.m.md). **You get:** the PID as a difference equation, against the continuous one.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s+1)^3$ |
| $K_p, K_i, K_d, N$ | gains | 3, 1.5, 2, 20 |
| $T$ | sampling period | 0.05 to 0.5 s |

```python
from circuits import schematic

schematic([
    'terminal 0,2 @left r',
    'box 0,2 2,2 r-y',
    'box 2,2 4,2 PID(z)',
    'box 4,2 6,2 G(s)',
    'wire 6,2 8,2',
    'terminal 8,2 @right y',
    'wire 7,2 7,0.5',
    'wire 7,0.5 1,0.5',
    'wire 1,0.5 1,1.62',
], 'The controller is a program, run every T')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

The integral by Tustin, the filtered derivative by backward Euler:

$$I_k = I_{k-1} + K_i T\,\frac{e_k + e_{k-1}}{2} \tag{1}$$

$$D_k = \frac{D_{k-1} + K_dN\,(e_k - e_{k-1})}{1 + NT} \tag{2}$$

$$u_k = K_pe_k + I_k + D_k$$

The plant, driven through a zero-order hold, is discretised exactly with $e^{AT}$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.linalg import expm

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
# exact response of b(s)/a(s) to a unit step on the time grid t
def tfstep(b, a, t):
    a = np.array(a, dtype=float)
    b = np.atleast_1d(np.array(b, dtype=float))/a[0]
    a = a/a[0]
    n = len(a) - 1
    b = np.concatenate([np.zeros(n + 1 - len(b)), b])
    M = np.zeros((n + 1, n + 1))             # state matrix, with the input as a last column
    for i in range(n - 1):
        M[i, i + 1] = 1
    for j in range(n):
        M[n - 1, j] = -a[n - j]
    M[n - 1, n] = 1
    C = (b[1:] - b[0]*a[1:])[::-1]
    Md = expm(M*(t[1] - t[0]))
    Ad, Bd = Md[:n, :n], Md[:n, n]
    x = np.zeros(n)
    y = np.zeros(len(t))
    for k in range(len(t)):
        y[k] = C @ x + b[0]
        x = Ad @ x + Bd
    return y

# sum of two polynomials of different length
def padd(p, q):
    m = max(len(p), len(q))
    return np.concatenate([np.zeros(m - len(p)), p]) + np.concatenate([np.zeros(m - len(q)), q])
```

```python
Kp, Ki, Kd, N = 3, 1.5, 2, 20
A = np.array([[-1, 0, 0], [1, -1, 0], [0, 1, -1]])
B = np.array([1, 0, 0])

def digital(T, A, B, Kp, Ki, Kd, N):
    Z = np.zeros((4, 4))
    Z[:3, :3] = A
    Z[:3, 3] = B
    M = expm(Z*T)
    Ad, Bd = M[:3, :3], M[:3, 3]
    t = np.arange(int(np.floor(15/T + 1e-9)) + 1)*T
    x = np.zeros(3)
    I, D, e1 = 0.0, 0.0, 0.0
    y, u = np.zeros(len(t)), np.zeros(len(t))
    for k in range(len(t)):
        y[k] = x[2]
        e = 1 - y[k]
        I = I + Ki*T*(e + e1)/2
        D = (D + Kd*N*(e - e1))/(1 + N*T)
        u[k] = Kp*e + I + D
        e1 = e
        x = Ad @ x + Bd*u[k]
    return t, y, u
```

```python
cn = [Kp/N + Kd, Kp + Ki/N, Ki]
cd = [1/N, 1, 0]
tc = np.arange(1501)*0.01
yc = tfstep(cn, padd(np.convolve(cd, [1, 3, 3, 1]), cn), tc)
Ts = [0.05, 0.2, 0.5]
col = [BLUE, ORANGE, 'k']
difference, final = [], []
plt.figure()
plt.plot(tc, yc, color=GRAY, linewidth=4, label='analogue')
for T, c, name in zip(Ts, col, ['50 ms', '200 ms', '500 ms']):
    t, y, _ = digital(T, A, B, Kp, Ki, Kd, N)
    plt.plot(t, y, color=c, linewidth=1.5, label=name)
    difference.append(np.max(np.abs(y - np.interp(t, tc, yc))))
    final.append(y[-1])
plt.legend(); plt.xlabel('time (s)'); plt.ylabel('output'); plt.title('The same PID, three sampling periods')
plt.show()
print('difference = [' + ' '.join(f'{x:.4f}' for x in difference) + ']')
```

![Figure 2](lesson.py_images/cell-008-1.png)

```text
difference = [0.0304 0.1332 0.3786]
```

## Check

The difference from the analogue loop grows with $T$; the integral action still removes the error.

```python
assert difference[0] < 0.07, 'fast sampling'
assert difference[0] < difference[1] and difference[1] < difference[2], 'grows with T'
assert max(abs(final[0] - 1), abs(final[1] - 1)) < 0.02, 'no error'
print('all checks passed')
```

```text
all checks passed
```

### Answer

At 50 ms, a twentieth of the plant's time constant, it is nearly indistinguishable; at 500 ms it is a different loop.

## Limits

- **Not included**: quantisation of the converters, computation delay, jitter.
- Anti-windup (chapter 13.6) is needed here too.

## Exercises

1. Operations per sample?
2. Sampling rate for a bandwidth of 100 Hz?
3. Why keep the filter on D?

### Solutions

```python
print('1.  about a dozen: any microcontroller can do it')
print('2.  1 to 2 kHz')
print('3.  without it the gain Kd/T multiplies the noise of the converter')
```

```text
1.  about a dozen: any microcontroller can do it
2.  1 to 2 kHz
3.  without it the gain Kd/T multiplies the noise of the converter
```

## Summary

- Three lines of code; the sampling period is a design choice.

**Next:** part 14, sound, spectrum and equalisation.

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
