# 11.1 Filter specifications

**Question.** Pass 1 kHz within 1 dB, attenuate 5 kHz by at least 40 dB. What order is needed?

**You need:** [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md) and [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** from four numbers to an order, poles and second-order sections.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_p, A_p$ | passband edge, allowed loss | 1 kHz, 1 dB |
| $f_s, A_s$ | stopband edge, required attenuation | 5 kHz, 40 dB |

## Equations

A low-pass specification is a mask: the gain must stay above $-A_p$ up to $f_p$ and below $-A_s$ from $f_s$.

A **Butterworth** filter of order $n$ and corner $\omega_c$ has

$$|H(j\omega)|^2 = \frac{1}{1 + (\omega/\omega_c)^{2n}} \tag{1}$$

Imposing the two corners of the mask and eliminating $\omega_c$:

$$n \ge \frac{\log\dfrac{10^{A_s/10}-1}{10^{A_p/10}-1}}{2\log(f_s/f_p)} \tag{2}$$

A **Chebyshev** filter accepts ripple in the passband and needs only

$$n \ge \frac{\mathrm{acosh}\sqrt{\dfrac{10^{A_s/10}-1}{10^{A_p/10}-1}}}{\mathrm{acosh}(f_s/f_p)} \tag{3}$$

The poles of (1) lie equally spaced on a circle of radius $\omega_c$, in the left half plane:

$$p_k = \omega_c\, e^{j\pi(2k+n-1)/2n}, \qquad k = 1 \dots n \tag{4}$$

Each conjugate pair is a **second-order section** with natural frequency $\omega_0 = |p|$ and $Q = |p|/(-2\,\mathrm{Re}\,p)$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double wp = 2*PI*1e3, ws = 2*PI*5e3, Ap = 1, As = 40;
var ratio = (Pow(10, As/10) - 1) / (Pow(10, Ap/10) - 1);
var nB = Log10(ratio) / (2*Log10(ws/wp));
Console.WriteLine($"nB = {nB:F4}");
var nC = Acosh(Sqrt(ratio)) / Acosh(ws/wp);
Console.WriteLine($"nC = {nC:F4}");
Console.WriteLine($"Butterworth needs order {(int)Ceiling(nB)}, Chebyshev order {(int)Ceiling(nC)}");
```

```text
nB = 3.2811
nC = 2.6059
Butterworth needs order 4, Chebyshev order 3
```

```ndsharp
var j = Complex.ImaginaryOne;
var e2 = Pow(10, Ap/10) - 1;
var n = 4;
var wc = wp * Pow(e2, -1.0/(2*n));
var p = Arange(1, n + 1).Map(k => wc * Complex.Exp(j*PI*(2*k + n - 1)/(2*n)));
var w0 = p[..2].Map(z => z.Magnitude/(2*PI));
Console.WriteLine($"w0 = [{w0[0]:F4} {w0[1]:F4}]");
var Q = p[..2].Map(z => z.Magnitude / (-2*z.Real));
Console.WriteLine($"Q = [{Q[0]:F4} {Q[1]:F4}]");
```

```text
w0 = [1184.0040 1184.0040]
Q = [1.3066 0.5412]
```

```ndsharp
var f = Logspace(2, 4.3, 400);
var s = f.Map(x => j*2*PI*x);
var H = Full(s.Length, 1).Map(x => (Complex)x);
for (int k = 0; k < 2; k++)
{
    var w = p[k].Magnitude;
    var q = w / (-2*p[k].Real);
    H = H.Map(s, (h, z) => h * (w*w / (z*z + z*w/q + w*w)));
}
NewFigure();
Semilogx(f, Db(H), Blue, 2);
Semilogx(new double[] { 100, 1000, 1000 }, new[] { -Ap, -Ap, -60 }, Orange, style: "--");
Semilogx(new double[] { 5000, 5000, 20000 }, new[] { 0, -As, -As }, Orange, style: "--");
XLabel("frequency (Hz)"); YLabel("gain (dB)"); Title("The response stays inside the mask");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-007-1.png)

## Check

The product of the two sections equals (1), and meets both corners of the mask.

```ndsharp
Check(H.Map(f, (h, x) => Abs(h.Magnitude - 1/Sqrt(1 + Pow(2*PI*x/wc, 2*n)))).Max() < 1e-9, "(1)");

double G(double w) => -10*Log10(1 + Pow(w/wc, 2*n));

double[] atEdges = { G(wp), G(ws) };
Console.WriteLine($"atEdges = [{atEdges[0]:F4} {atEdges[1]:F4}]");
Check(Abs(G(wp) + Ap) < 1e-9 && G(ws) <= -As, "mask");
Console.WriteLine("all checks passed");
```

```text
atEdges = [-1.0000 -50.0494]
all checks passed
```

### Answer

Order 4 with a Butterworth response, order 3 if 1 dB of passband ripple is acceptable.

## Limits

- **The mask says nothing about phase** or step response: chapter 11.2.
- Component tolerances eat the margin: keep some (chapter 11.5).

## Exercises

1. Butterworth order for $A_s = 60$ dB?
2. And if $f_s = 2$ kHz at 40 dB?
3. Why is an odd order built with one first-order section?

### Solutions

```ndsharp
double R(double As, double k) => Log10((Pow(10, As/10) - 1)/(Pow(10, Ap/10) - 1))/(2*Log10(k));

Console.WriteLine($"1.  n = {(int)Ceiling(R(60, 5))}");
Console.WriteLine($"2.  n = {(int)Ceiling(R(40, 2))}");
Console.WriteLine("3.  poles come in conjugate pairs, so one of them is left alone, on the real axis");
```

```text
1.  n = 5
2.  n = 8
3.  poles come in conjugate pairs, so one of them is left alone, on the real axis
```

## Summary

- The mask gives the order, the order gives the poles.
- Build as a chain of second-order sections.

**Next:** [chapter 11.2](../02-butterworth-chebyshev-bessel/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
