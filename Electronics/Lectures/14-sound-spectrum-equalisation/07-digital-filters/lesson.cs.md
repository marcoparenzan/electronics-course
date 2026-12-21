# 14.7 Digital filters

**Question.** What is the difference between a filter that remembers its outputs and one that does not?

**You need:** [chapter 13.11](../../13-automatic-control/11-discretisation/lesson.m.md) and [chapter 14.3](../03-reading-a-spectrum/lesson.m.md). **You get:** a FIR filter by the window method, a second-order IIR section from the s plane.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 8000 Hz |
| $f_c$ | cut-off | 1000 Hz |
| FIR | taps | 63 |
| IIR | Butterworth, order 2 | |

## Equations

**FIR**: the output is a weighted sum of past inputs, $y_n = \sum h_k x_{n-k}$. Always stable; symmetric weights give a **linear phase**, a pure delay. The ideal low-pass cut to $M+1$ points and windowed:

$$h_n = \frac{\sin\omega_c(n - M/2)}{\pi (n - M/2)}\, w_n, \qquad \omega_c = 2\pi f_c/f_s \tag{1}$$

**IIR**: past outputs are fed back, $a_0y_n = \sum b_kx_{n-k} - \sum a_ky_{n-k}$. Apply Tustin to $1/(s^2 + \sqrt2 s + 1)$ after **prewarping** the corner, $K = \tan(\omega_c/2)$:

$$b = \frac{K^2}{D}[1,\,2,\,1], \quad a = \left[1,\; \frac{2(K^2-1)}{D},\; \frac{1-\sqrt2K+K^2}{D}\right], \quad D = 1 + \sqrt2K + K^2 \tag{2}$$

The frequency response of either is $B/A$ evaluated on the unit circle.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
int fs = 8000, fc = 1000;
var wc = 2*PI*fc/fs;
var M = 62;
var n = Arange(M + 1).Map(k => k - M/2.0 + 1e-12);
var h = n.Map(Hamming(M + 1), (v, w) => Sin(wc*v)/(PI*v)*w);
var K = Tan(wc/2);
var D = 1 + Sqrt(2)*K + K*K;
double[] b = [K*K/D, 2*K*K/D, K*K/D];
double[] a = [1, 2*(K*K - 1)/D, (1 - Sqrt(2)*K + K*K)/D];
var poles = Abs(Roots(a));
Console.WriteLine($"poles = {Show(poles)}");
```

```text
poles = [0.5774 0.5774]
```

```ndsharp
var j = Complex.ImaginaryOne;
var f = Linspace(1, 3999, 800);
var z = f.Map(v => Complex.Exp(j*2*PI*v/fs));
var Hf = z.Map(q => PolyVal(h, q)/Complex.Pow(q, M));
var Hi = z.Map(q => PolyVal(b, q)/PolyVal(a, q));
NewFigure(6.2, 5.6);
Subplot(2, 1, 1); Plot(f, Db(Hf), Blue, 2, label: "FIR"); Plot(f, Hi.Map(q => 20*Log10(q.Magnitude + 1e-9)), Orange, 2, label: "IIR");
YLim(-80, 5); YLabel("dB"); Title("63 multiplications against 5"); Legend("lower left");

double[] Ph(Complex[] H) => CumSum(Arange(H.Length).Map(k => k == 0 ? H[0].Phase : (H[(int)k]/H[(int)k - 1]).Phase));

double[] pf = Ph(Hf), pr = Ph(Hi);
var p = Find(f, v => v < 900);
Subplot(2, 1, 2); Plot(f.At(p), pf.At(p), Blue, 2); Plot(f.At(p), pr.At(p), Orange, 2); YLabel("phase (rad)"); XLabel("frequency (Hz)");
ShowFigure();
var atCut = new[] { Hf, Hi }.Map(H => 20*Log10(Complex.Abs(new Complex(Interp(fc, f, Real(H)), Interp(fc, f, Imag(H))))));
Console.WriteLine($"atCut = {Show(atCut)}");
```

![Figure 1](lesson.cs_images/cell-006-1.png)

```text
atCut = [-6.0424 -3.0104]
```

### Listen

White noise, then the same noise through each filter.

```ndsharp
Seed(2);
var x = Randn(fs).Map(v => 0.2*v);
Sound(x, fs, normalize: false);
Sound(Filter(h, [1], x), fs, normalize: false);
Sound(Filter(b, a, x), fs, normalize: false);
```

[Listen (WAV)](lesson.cs_images/cell-008-1.wav)

[Listen (WAV)](lesson.cs_images/cell-008-2.wav)

[Listen (WAV)](lesson.cs_images/cell-008-3.wav)

## Check

The IIR has exactly $-3$ dB at the cut-off and stable poles; the FIR has linear phase and attenuates more.

```ndsharp
var zc = Complex.Exp(j*wc);
Check(Abs(20*Log10(Complex.Abs(PolyVal(b, zc)/PolyVal(a, zc))) + 3.0103) < 0.001, "(2)");
Check(poles.All(v => v < 1), "stable");
Check(Abs(Diff(Diff(pf.At(p)))).Max() < 1e-9, "linear phase");
Check(Db(Hf.At(Find(f, v => v > 1300))).Max() < -45 && Abs(atCut[0] + 6) < 0.5, "(1)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Feedback: an IIR gets a sharp response from few numbers, but bends the phase and can be unstable; a FIR pays in length for exactness of phase.

## Limits

- **Finite word length** matters for IIR filters of high order: cascade second-order sections.

## Exercises

1. Delay of the FIR in milliseconds?
2. Multiplications per second of each?
3. Why prewarp?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e3*M/2/fs:F2} ms");
Console.WriteLine($"2.  {63*fs} and {5*fs}");
Console.WriteLine("3.  Tustin compresses the frequency axis: prewarping puts the corner where wanted");
```

```text
1.  3.88 ms
2.  504000 and 40000
3.  Tustin compresses the frequency axis: prewarping puts the corner where wanted
```

## Summary

- FIR: stable, linear phase, long. IIR: short, recursive.

**Next:** [chapter 14.8](../08-the-equaliser/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
