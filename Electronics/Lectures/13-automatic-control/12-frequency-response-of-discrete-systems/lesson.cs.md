# 13.12 Frequency response of discrete systems

**Question.** How much phase margin does sampling take away?

**You need:** [chapter 9.5](../../09-feedback-and-stability/05-the-nyquist-criterion/lesson.m.md) and [chapter 13.11](../11-discretisation/lesson.m.md). **You get:** Bode and Nyquist on the unit circle, and the delay of the hold.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(s)$ | continuous loop | $K/s$, $K = 10$ |
| $T$ | sampling period | 10 to 250 ms |

```ndsharp
Schematic("Digital loop: sampler and hold before an integrator",
    "terminal 0,2 @left r",
    "box 0,2 2,2 r-y",
    "box 2,2 4,2 hold",
    "box 4,2 6,2 K/s",
    "wire 6,2 8,2",
    "terminal 8,2 @right y",
    "wire 7,2 7,0.5",
    "wire 7,0.5 1,0.5",
    "wire 1,0.5 1,1.62");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The response of a discrete system is its transfer function on the unit circle, $z = e^{j\omega T}$, periodic with period $2\pi/T$. An integrator with a zero-order hold is $L(z) = KT/(z-1)$, and

$$L(e^{j\omega T}) = \frac{KT}{2\sin(\omega T/2)}\; e^{-j(\pi/2 + \omega T/2)} \tag{1}$$

Compared with $K/(j\omega)$, the phase has an extra $-\omega T/2$: **the hold behaves as a delay of half a period**. The closed-loop pole is $z = 1 - KT$, stable for

$$KT < 2 \tag{2}$$

On the Nyquist plane (1) is a vertical line at $-KT/2$, so (2) says that the line passes to the right of $-1$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var K = 10.0;
double[] Ts = [0.01, 0.05, 0.15, 0.25];
var wc = Ts.Map(T => 2/T*Asin(Min(K*T/2, 1)));
var PM = wc.Map(Ts, (w, T) => 90 - w*T/2*180/PI);
var pole = Ts.Map(T => 1 - K*T);
foreach (var row in new[] { Ts, wc, PM, pole }) Console.WriteLine(Show(row, "F8"));
```

```text
[0.01000000 0.05000000 0.15000000 0.25000000]
[10.00417136 10.10721021 11.30749439 12.56637061]
[87.13401602 75.52248781 41.40962211 0.00000000]
[0.90000000 0.50000000 -0.50000000 -1.50000000]
```

```ndsharp
var j = Complex.ImaginaryOne;
var w = Logspace(0, Log10(300), 500);
var col = new[] { Blue, Orange };
var names2 = new[] { "T = 50 ms", "T = 150 ms" };
NewFigure(6.2, 5.6);
Subplot(2, 1, 1); Semilogx(w, w.Map(v => 20*Log10(Complex.Abs(K/(j*v)))), "#8c8c8c", 2, label: "continuous");
for (int m = 0; m < 2; m++)
{
    var T = Ts[m + 1];
    var v = w.Where(x => x < PI/T).ToArray();
    Semilogx(v, v.Map(x => 20*Log10(Complex.Abs(K*T/(Complex.Exp(j*x*T) - 1)))), col[m], 2, label: names2[m]);
}
YLabel("gain (dB)"); Title("Bode, up to half the sampling frequency"); Legend("lower left");
Subplot(2, 1, 2); Semilogx(w, Full(w.Length, -90), "#8c8c8c", 2);
for (int m = 0; m < 2; m++)
{
    var T = Ts[m + 1];
    var v = w.Where(x => x < PI/T).ToArray();
    Semilogx(v, v.Map(x => -90 - x*T/2*180/PI), col[m], 2);
}
YLabel("phase (deg)"); XLabel("rad/s");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### Nyquist and time

```ndsharp
var th = Linspace(0.15, 2*PI - 0.15, 600);
var names = new[] { "50 ms", "150 ms", "250 ms" };
NewFigure();
for (int m = 1; m < 4; m++)
{
    var H = th.Map(a => K*Ts[m]/(Complex.Exp(j*a) - 1));
    Plot(Real(H), Imag(H), width: 2, label: names[m - 1]);
}
Plot(new double[] { -1 }, new double[] { 0 }, Black, style: "x"); XLim(-2, 0.5); YLim(-3, 3); XLabel("real"); YLabel("imaginary"); Legend(); Title("Nyquist: the point -1");
ShowFigure();
NewFigure();
var seq = new double[15];
for (int m = 1; m < 4; m++)
{
    var y = 0.0;
    seq = new double[15];
    for (int k = 0; k < 15; k++)
    {
        seq[k] = y;
        y = y + K*Ts[m]*(1 - y);
    }
    Plot(Arange(15).Map(k => k*Ts[m]), seq, style: "o-", label: names[m - 1]);
}
Legend(); XLabel("time (s)"); YLabel("output"); YLim(-2, 4);
ShowFigure();
var last = seq[14];
Console.WriteLine($"last = {last:F4}");
```

![Figure 3](lesson.cs_images/cell-009-1.png)

![Figure 4](lesson.cs_images/cell-009-2.png)

```text
last = -290.9293
```

## Check

The formula matches the direct evaluation, and the loop with $KT = 2.5$ diverges.

```ndsharp
double vv = 3.7, Tc = 0.05;
Check(Complex.Abs(K*Tc/(Complex.Exp(j*vv*Tc) - 1) - K*Tc/(2*Sin(vv*Tc/2))*Complex.Exp(-j*(PI/2 + vv*Tc/2))) < 1e-12, "(1)");
Check(PM[..3].All(v => v > 0) && Abs(pole[3]) > 1 && Abs(last) > 10, "(2)");
Check(Abs(PM[0] - 87.13) < 0.1, "margin");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

About $\omega_cT/2$ radians. With crossover at a twentieth of the sampling frequency it is 9°; near half of it nothing is left.

## Limits

- **Computation delay** adds a further $-\omega\tau$, often a whole period.
- Rule of thumb: sample at least 10 to 20 times the bandwidth.

## Exercises

1. Phase lost at $\omega_c = 100$ rad/s with $T$ = 1 ms?
2. Largest $T$ for stability with $K = 10$?
3. $T$ for a deadbeat response?

### Solutions

```ndsharp
Console.WriteLine($"1.  {100*1e-3/2*180/PI:F1} degrees");
Console.WriteLine($"2.  {2/K:F2} s");
Console.WriteLine($"3.  {1/K:F2} s: the pole is at z = 0");
```

```text
1.  2.9 degrees
2.  0.20 s
3.  0.10 s: the pole is at z = 0
```

## Summary

- Unit circle instead of imaginary axis.
- The hold costs phase.

**Next:** [chapter 13.13](../13-digital-control/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
