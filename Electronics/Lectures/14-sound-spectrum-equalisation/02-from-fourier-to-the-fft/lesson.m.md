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

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
N = 8;  [n, k] = meshgrid(0:N-1, 0:N-1);
W = exp(-2j*pi/N).^(k.*n);
x = [1 2 3 4 0 0 0 0];
X1 = (W*x.').';  X2 = fft(x);
largest = max(abs(X1 - X2))
orthogonal = max(max(abs(W'*W - N*eye(N))))
```

```text
largest = 1.2017e-14
orthogonal = 4.2633e-14
```

```matlab
function X = myfft(x)
  N = numel(x);
  if N == 1, X = x; return, end
  E = myfft(x(1:2:end));  O = myfft(x(2:2:end));
  t = exp(-2j*pi*(0:N/2-1)/N).*O;
  X = [E + t, E - t];
end
randn('seed', 1);  y = randn(1, 1024);
difference = max(abs(myfft(y) - fft(y)))
```

```text
difference = 5.0243e-14
```

```matlab
sizes = 2.^(3:16);
figure; loglog(sizes, sizes.^2, 'Color', orange, 'LineWidth', 2); hold on; loglog(sizes, sizes/2.*log2(sizes), 'Color', blue, 'LineWidth', 2)
legend('direct', 'FFT', 'Location', 'northwest'); xlabel('N'); ylabel('complex multiplications'); title('Operations')
gain = 1024^2/(512*10)
```

```text
gain = 204.8000
```

![Figure 1](lesson.m_images/cell-007-1.png)

## Check

The matrix product, the recursive function and `fft` agree.

```matlab
assert(largest < 1e-12 && difference < 1e-9, 'same result')
assert(orthogonal < 1e-12, 'the columns are orthogonal: the inverse is W''/N')
disp('all checks passed')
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

```matlab
printf('1.  %d\n', 32768*16)
printf('2.  the sum of the samples\n')
printf('3.  conjugate, transform, conjugate, divide by N\n')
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
