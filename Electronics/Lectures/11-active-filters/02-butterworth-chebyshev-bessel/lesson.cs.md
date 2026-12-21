# 11.2 Butterworth, Chebyshev, Bessel

**Question.** Three filters of the same order: what does a sharper cut cost?

**You need:** [chapter 11.1](../01-filter-specifications/lesson.m.md). **You get:** the three families, their poles, delay and step response.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $n$ | order | 4 |
| ripple | Chebyshev passband | 1 dB |
| all | corner normalised to | 1 rad/s |

## Equations

**Butterworth**: as flat as possible at DC; poles on a circle.

**Chebyshev**: equal ripple in the passband; with $\epsilon^2 = 10^{A_p/10}-1$, $a = \mathrm{asinh}(1/\epsilon)/n$ and $\theta_k = (2k-1)\pi/2n$, the poles lie on an ellipse:

$$p_k = -\sinh a\,\sin\theta_k + j \cosh a\,\cos\theta_k \tag{1}$$

**Bessel**: as constant a delay as possible. For $n=4$ the denominator is

$$D(s) = s^4 + 10s^3 + 45s^2 + 105s + 105 \tag{2}$$

The **group delay** $\tau(\omega) = -d\angle H/d\omega$ tells how late each frequency arrives. Where it varies, the shape of a pulse is altered.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var j = Complex.ImaginaryOne;
var n = 4;
var e2 = Pow(10, 0.1) - 1;
var k = Arange(1, n + 1);
var th = k.Map(x => (2*x - 1)*PI/(2*n));
var pB = k.Map(x => Complex.Exp(j*PI*(2*x + n - 1)/(2*n)));
var a = Asinh(1/Sqrt(e2))/n;
var pC = th.Map(t => -Sinh(a)*Sin(t) + j*Cosh(a)*Cos(t));
double[] dbes = { 1, 10, 45, 105, 105 };
var w3 = FindRoot(w => (105/PolyVal(dbes, j*w)).Magnitude - 1/Sqrt(2), 1, 4);
Console.WriteLine($"w3 = {w3:F4}");
var pL = Roots(dbes).Map(z => z/w3);
double[] dB = Poly(pB), dC = Poly(pC), dL = Poly(pL);
```

```text
w3 = 2.1139
```

```ndsharp
NewFigure();
Plot(Real(pB), Imag(pB), Blue, style: "o", label: "Butterworth");
Plot(Real(pC), Imag(pC), Orange, style: "x", label: "Chebyshev");
Plot(Real(pL), Imag(pL), "#8c8c8c", style: "s", label: "Bessel");
AxisEqual(); Grid(); Legend(); Title("Poles: circle, ellipse, and farther out");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

```ndsharp
var w = Logspace(-1, 1, 500);
var HB = w.Map(x => dB[^1]/PolyVal(dB, j*x));
var HC = w.Map(x => dC[^1]/PolyVal(dC, j*x)/Sqrt(1 + e2));
var HL = w.Map(x => dL[^1]/PolyVal(dL, j*x));
var curves = new[] { (H: HB, c: Blue, name: "Butterworth"), (H: HC, c: Orange, name: "Chebyshev"), (H: HL, c: "#8c8c8c", name: "Bessel") };
NewFigure(6.2, 5.6);
Subplot(2, 1, 1);
foreach (var (H, c, name) in curves)
    Semilogx(w, Db(H), c, 2, label: name);
YLim(-60, 5); YLabel("gain (dB)"); Title("Gain and group delay"); Legend("lower left");

double[] Gd(Complex[] H) => Diff(UnwrappedPhase(H)).Map(Diff(w), (a, b) => -a/b);

var wm = Arange(w.Length - 1).Map(i => (w[(int)i] + w[(int)i + 1])/2);
double[] tB = Gd(HB), tC = Gd(HC), tL = Gd(HL);
Subplot(2, 1, 2); Semilogx(wm, tB, Blue, 2);
Semilogx(wm, tC, Orange, 2); Semilogx(wm, tL, "#8c8c8c", 2);
YLabel("delay (s)"); XLabel("frequency (rad/s)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### The step response

```ndsharp
// x' = companion form of the denominator; output = d0 x1
(double[] t, double[] y) Step4(double[] d)
{
    var sol = Ode((t, x) => new[] { x[1], x[2], x[3], 1 - d[4]*x[0] - d[3]*x[1] - d[2]*x[2] - d[1]*x[3] },
                  0, 20, new[] { 0.0, 0, 0, 0 }, rtol: 1e-8, maxStep: 0.05);
    return (sol.T, sol.Y[0].Map(v => d[^1]*v));
}

var (t1, yB) = Step4(dB);
var (t2, yC) = Step4(dC);
var (t3, yL) = Step4(dL);
NewFigure();
Plot(t1, yB, Blue, 2, label: "Butterworth");
Plot(t2, yC, Orange, 2, label: "Chebyshev");
Plot(t3, yL, "#8c8c8c", 2, label: "Bessel");
Legend("lower right"); XLabel("time (s)"); YLabel("output"); Title("Step response");
ShowFigure();
var overshoot = new[] { yB, yC, yL }.Map(y => 100*(y.Max() - 1));
Console.WriteLine("overshoot = [" + string.Join(" ", overshoot.Map(x => $"{x:F4}")) + "]");
var atten = new[] { HB, HC, HL }.Map(H => -20*Log10(Interp(5, w, Abs(H))));
Console.WriteLine("atten = [" + string.Join(" ", atten.Map(x => $"{x:F4}")) + "]");
```

![Figure 3](lesson.cs_images/cell-009-1.png)

```text
overshoot = [10.8273 21.8564 0.8353]
atten = [55.9169 67.7576 41.9202]
```

## Check

Chebyshev cuts hardest and overshoots most; Bessel barely overshoots and cuts least.

```ndsharp
Check(atten[1] > atten[0] && atten[0] > atten[2], "selectivity");
Check(overshoot[2] < 2 && overshoot[0] > 5 && overshoot[1] > overshoot[0], "overshoot");
var flat = tL.At(Find(wm, x => x < 1));
Check((flat.Max() - flat.Min())/flat[0] < 0.05, "constant delay");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A sharper cut costs ripple, uneven delay and ringing. Choose Chebyshev for rejection, Bessel for pulse shape, Butterworth in between.

## Limits

- **Same order, same parts count**: the difference is only in the values.
- Elliptic filters go further by adding zeros; not treated here.

## Exercises

1. Which pole sets the ringing of the Chebyshev filter?
2. DC gain of an even-order Chebyshev?
3. Which family for an oscilloscope front end?

### Solutions

```ndsharp
var q = pC.Map(z => z.Magnitude/(-2*z.Real));
Console.WriteLine($"1.  the pair with Q = {q.Max():F2}, closest to the imaginary axis");
Console.WriteLine($"2.  {1/Sqrt(1 + e2):F3}, that is -1 dB");
Console.WriteLine("3.  Bessel: the pulse shape matters");
```

```text
1.  the pair with Q = 3.56, closest to the imaginary axis
2.  0.891, that is -1 dB
3.  Bessel: the pulse shape matters
```

## Summary

- Butterworth: flat. Chebyshev: steep. Bessel: constant delay.
- Sharpness in frequency is paid in time.

**Next:** [chapter 11.3](../03-sallen-key/lesson.m.md) builds them.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
