# 14.8 The equaliser

**Question.** How does an equaliser move one band without touching the others?

**You need:** [chapter 14.7](../07-digital-filters/lesson.m.md). **You get:** peaking sections, their sum on a Bode plot, applied to a sound.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 8000 Hz |
| bands | centres | 125, 500, 2000 Hz |
| gains | | +9, −12, +6 dB |
| $Q$ | | 1.4 |

## Equations

A **peaking section** has unit gain far from its centre and $A^2 = 10^{G/20}$ at the centre:

$$H(s) = \frac{s^2 + s\,A/Q + 1}{s^2 + s/(AQ) + 1}, \qquad A = 10^{G/40} \tag{1}$$

Cutting by $G$ is the exact inverse of boosting by $G$. With Tustin and prewarping, $\omega_0 = 2\pi f_0/f_s$ and $\alpha = \sin\omega_0/2Q$:

$$b = [1+\alpha A,\; -2\cos\omega_0,\; 1-\alpha A], \qquad a = [1+\alpha/A,\; -2\cos\omega_0,\; 1-\alpha/A] \tag{2}$$

Sections in cascade multiply: their responses **add in decibels**. A *graphic* equaliser fixes $f_0$ and $Q$; a *parametric* one lets you move them.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var fs = 8000;
double[] f0 = [125, 500, 2000];
double[] G = [9, -12, 6];
var Q = 1.4;

(double[] B, double[] A) Peak(double fc, double g, double q, double rate)
{
    var A = Pow(10, g/40);
    var w = 2*PI*fc/rate;
    var al = Sin(w)/(2*q);
    return ([1 + al*A, -2*Cos(w), 1 - al*A], [1 + al/A, -2*Cos(w), 1 - al/A]);
}

var j = Complex.ImaginaryOne;
var f = Logspace(Log10(20), Log10(3900), 500);
var z = f.Map(v => Complex.Exp(j*2*PI*v/fs));
var total = f.Map(v => Complex.One);
```

```ndsharp
NewFigure();
Semilogx(f, Zeros(f.Length), "#8c8c8c");
var centre = Zeros(3);
for (int k = 0; k < 3; k++)
{
    var (b, a) = Peak(f0[k], G[k], Q, fs);
    var H = z.Map(q => PolyVal(b, q)/PolyVal(a, q));
    total = total.Map(H, (p, q) => p*q);
    Semilogx(f, Db(H), "#8c8c8c", style: "--");
    var zc = Complex.Exp(j*2*PI*f0[k]/fs);
    centre[k] = 20*Log10(Complex.Abs(PolyVal(b, zc)/PolyVal(a, zc)));
}
Semilogx(f, Db(total), Blue, 2);
XLabel("frequency (Hz)"); YLabel("dB"); Title("Three bands and their sum");
ShowFigure();
Console.WriteLine($"centre = {Show(centre)}");
```

![Figure 1](lesson.cs_images/cell-006-1.png)

```text
centre = [9.0000 -12.0000 6.0000]
```

### Listen

A chord of the three centre frequencies, before and after.

```ndsharp
var t = Arange(fs).Map(k => k/fs);
var x = t.Map(v => 0.15*(Sin(2*PI*125*v) + Sin(2*PI*500*v) + Sin(2*PI*2000*v)));
var y = x;
for (int k = 0; k < 3; k++)
{
    var (b, a) = Peak(f0[k], G[k], Q, fs);
    y = Filter(b, a, y);
}
Sound(x, fs, normalize: false);
Sound(y, fs, normalize: false);
double[] X = Abs(Spectrum(x[1600..8000])), Y = Abs(Spectrum(y[1600..8000]));
var bins = f0.Map(v => (int)Math.Round(0.8*v));
var changed = bins.Map(i => 20*Log10(Y[i]/X[i]));
Console.WriteLine($"changed = {Show(changed)}");
```

[Listen (WAV)](lesson.cs_images/cell-008-1.wav)

[Listen (WAV)](lesson.cs_images/cell-008-2.wav)

```text
changed = [8.4753 -11.5040 5.6742]
```

## Check

Each section gives its gain at its centre; the tones change by the value of the total curve.

```ndsharp
Check(centre.Map(G, (p, q) => Abs(p - q)).Max() < 1e-9, "(1), (2)");
var (b1, a1) = Peak(500, 12, Q, fs);
var (b2, a2) = Peak(500, -12, Q, fs);
Check(z.Max(q => Complex.Abs(PolyVal(b1, q)/PolyVal(a1, q)*PolyVal(b2, q)/PolyVal(a2, q) - 1)) < 1e-9, "inverse");
var want = f0.Map(v => 20*Log10(Complex.Abs(new Complex(Interp(v, f, Real(total)), Interp(v, f, Imag(total))))));
Check(changed.Map(want, (p, q) => Abs(p - q)).Max() < 0.1, "applied");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Its poles and zeros sit close together: away from the centre they cancel, near it they do not.

## Limits

- **Neighbouring bands interact**: the total is not exactly the slider positions.
- Boosting can clip: leave headroom.

## Exercises

1. $A$ for +12 dB?
2. What does a larger $Q$ do?
3. Gain of the total far above the last band?

### Solutions

```ndsharp
Console.WriteLine($"1.  {Pow(10, 12.0/40):F3}");
Console.WriteLine("2.  narrower peak");
Console.WriteLine("3.  0 dB");
```

```text
1.  1.995
2.  narrower peak
3.  0 dB
```

## Summary

- Peaking biquads in cascade.

**Next:** [chapter 14.9](../09-the-room/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
