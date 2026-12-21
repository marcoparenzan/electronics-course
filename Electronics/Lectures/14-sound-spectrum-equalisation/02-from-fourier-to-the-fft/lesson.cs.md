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

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var N = 8;
var j = Complex.ImaginaryOne;
var W = new Complex[N, N];
for (int k = 0; k < N; k++)
    for (int n = 0; n < N; n++)
        W[k, n] = Complex.Exp(-2*PI*j/N*(k*n));
double[] x = [1, 2, 3, 4, 0, 0, 0, 0];
var X1 = Multiply(W, x.Map(v => (Complex)v));
var X2 = Spectrum(x);
var largest = X1.Map(X2, (p, q) => Complex.Abs(p - q)).Max();
Console.WriteLine($"largest = {largest:0.0000e+00}");
var orthogonal = 0.0;
for (int a = 0; a < N; a++)
    for (int b = 0; b < N; b++)
    {
        var sum = Complex.Zero;
        for (int k = 0; k < N; k++) sum += Complex.Conjugate(W[k, a])*W[k, b];
        orthogonal = Max(orthogonal, Complex.Abs(sum - (a == b ? N : 0)));
    }
Console.WriteLine($"orthogonal = {orthogonal:0.0000e+00}");
```

```text
largest = 4.3963e-15
orthogonal = 5.6610e-15
```

```ndsharp
Complex[] MyFft(Complex[] v)
{
    var n = v.Length;
    if (n == 1) return v;
    var E = MyFft(Enumerable.Range(0, n/2).Select(k => v[2*k]).ToArray());
    var O = MyFft(Enumerable.Range(0, n/2).Select(k => v[2*k + 1]).ToArray());
    var tw = O.Select((o, k) => Complex.Exp(-2*PI*Complex.ImaginaryOne*k/n)*o).ToArray();
    return Concat(E.Map(tw, (p, q) => p + q), E.Map(tw, (p, q) => p - q));
}

Seed(1);
var y = Randn(1024);
var difference = MyFft(y.Map(v => (Complex)v)).Map(Spectrum(y), (p, q) => Complex.Abs(p - q)).Max();
Console.WriteLine($"difference = {difference:0.0000e+00}");
```

```text
difference = 4.8322e-14
```

```ndsharp
var sizes = Arange(3, 17).Map(k => Pow(2, k));
NewFigure();
Loglog(sizes, sizes.Map(v => v*v), Orange, 2, label: "direct");
Loglog(sizes, sizes.Map(v => v/2*Log2(v)), Blue, 2, label: "FFT");
Legend("upper left"); XLabel("N"); YLabel("complex multiplications"); Title("Operations");
ShowFigure();
var gain = 1024.0*1024/(512*10);
Console.WriteLine($"gain = {gain:F4}");
```

![Figure 1](lesson.cs_images/cell-007-1.png)

```text
gain = 204.8000
```

## Check

The matrix product, the recursive function and `fft` agree.

```ndsharp
Check(largest < 1e-12 && difference < 1e-9, "same result");
Check(orthogonal < 1e-12, "the columns are orthogonal: the inverse is W'/N");
Console.WriteLine("all checks passed");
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

```ndsharp
Console.WriteLine($"1.  {32768*16}");
Console.WriteLine("2.  the sum of the samples");
Console.WriteLine("3.  conjugate, transform, conjugate, divide by N");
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
