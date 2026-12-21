# 14.2 From Fourier to the FFT

**Question.** How can a computation that needs a million operations be done with five thousand?

**You need:** [chapter 14.1](../01-sound-as-a-signal/lesson.m.md). **You get:** the DFT as a matrix, and its fast factorisation written out.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | number of samples | a power of 2 |

## Equations

The **discrete Fourier transform** is a matrix product:

$$X_k = \sum_{n=0}^{N-1} x_n W^{kn}, \qquad W = e^{-j2\pi/N} \tag{1}$$

It needs about $N^2$ operations. Split the sum into even and odd samples, each a transform of length $N/2$, $E_k$ and $O_k$:

$$X_k = E_k + W^kO_k, \qquad X_{k+N/2} = E_k - W^kO_k \tag{2}$$

Applying this again and again gives the **fast Fourier transform**, about $\frac N2\log_2N$ multiplications.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
N = 8
n, k = np.meshgrid(np.arange(N), np.arange(N))
W = np.exp(-2j*np.pi/N*(k*n))
x = np.array([1, 2, 3, 4, 0, 0, 0, 0])
X1 = W @ x
X2 = np.fft.fft(x)
largest = np.max(np.abs(X1 - X2))
print(f'largest = {largest:.4e}')
orthogonal = np.max(np.abs(np.conj(W).T @ W - N*np.eye(N)))
print(f'orthogonal = {orthogonal:.4e}')
```

```text
largest = 4.3963e-15
orthogonal = 5.6610e-15
```

```python
def myfft(x):
    N = len(x)
    if N == 1:
        return x
    E, O = myfft(x[::2]), myfft(x[1::2])
    t = np.exp(-2j*np.pi*np.arange(N//2)/N)*O
    return np.concatenate([E + t, E - t])

np.random.seed(1)
y = np.random.randn(1024)
difference = np.max(np.abs(myfft(y) - np.fft.fft(y)))
print(f'difference = {difference:.4e}')
```

```text
difference = 4.2780e-14
```

```python
sizes = 2.0**np.arange(3, 17)
plt.figure()
plt.loglog(sizes, sizes**2, color=ORANGE, linewidth=2, label='direct')
plt.loglog(sizes, sizes/2*np.log2(sizes), color=BLUE, linewidth=2, label='FFT')
plt.legend(loc='upper left'); plt.xlabel('N'); plt.ylabel('complex multiplications'); plt.title('Operations')
plt.show()
gain = 1024**2/(512*10)
print(f'gain = {gain:.4f}')
```

![Figure 1](lesson.py_images/cell-007-1.png)

```text
gain = 204.8000
```

## Check

The matrix product, the recursive function and `fft` agree.

```python
assert largest < 1e-12 and difference < 1e-9, 'same result'
assert orthogonal < 1e-12, "the columns are orthogonal: the inverse is W'/N"
print('all checks passed')
```

```text
all checks passed
```

### Answer

By reusing the two half-length transforms: (2) costs one multiplication for two outputs, at every level of the recursion.

## Limits

- **Other lengths** have their own factorisations; libraries handle them.
- The recursive version is for reading; fast codes work in place.

## Exercises

1. Multiplications for $N = 65536$?
2. What is $X_0$?
3. How is the inverse computed with the same routine?

### Solutions

```python
print(f'1.  {32768*16:d}')
print('2.  the sum of the samples')
print('3.  conjugate, transform, conjugate, divide by N')
```

```text
1.  524288
2.  the sum of the samples
3.  conjugate, transform, conjugate, divide by N
```

## Summary

- DFT: an orthogonal matrix. FFT: its factorisation.

**Next:** [chapter 14.3](../03-reading-a-spectrum/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
