# 13.4 Root locus

**Question.** Where do the closed-loop poles go as the gain grows?

**You need:** [chapter 9.4](../../09-feedback-and-stability/04-loop-gain-when-feedback-oscillates/lesson.m.md). **You get:** the locus computed, and the rules that predict it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(s)$ | loop | $K/(s(s+2)(s+5))$ |
| $K$ | gain | 0 to 200 |

```ndsharp
Schematic("The closed-loop poles solve 1 + K G(s) = 0",
    "terminal 0,2 @left r",
    "box 0,2 2,2 r-y",
    "box 2,2 4,2 K",
    "box 4,2 6,2 G(s)",
    "wire 6,2 8,2",
    "terminal 8,2 @right y",
    "wire 7,2 7,0.5",
    "wire 7,0.5 1,0.5",
    "wire 1,0.5 1,1.62");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The closed-loop poles are the roots of

$$s(s+2)(s+5) + K = 0 \tag{1}$$

Rules that predict the picture:

- it starts ($K=0$) at the open-loop poles;
- with 3 poles and no zeros, three branches leave along asymptotes at $60°, 180°, 300°$ from the centroid $\sigma = (0-2-5)/3$;
- two branches leave the real axis where $dK/ds = 0$: $3s^2 + 14s + 10 = 0$;
- they cross the imaginary axis where (1) has roots $\pm j\omega$: $K = 70$, $\omega = \sqrt{10}$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// exact response of b(s)/a(s) to a unit step on the time grid t
double[] TfStep(double[] b, double[] a, double[] t)
{
    var a0 = a[0];
    var an = a.Map(v => v/a0);
    int n = an.Length - 1;
    var bn = Concat(Zeros(n + 1 - b.Length), b.Map(v => v/a0));
    var h = t[1] - t[0];
    var M = new double[n + 1, n + 1];                // state matrix times the step, input as a last column
    for (int i = 0; i < n - 1; i++) M[i, i + 1] = h;
    for (int j = 0; j < n; j++) M[n - 1, j] = -an[n - j]*h;
    M[n - 1, n] = h;
    var C = new double[n];
    for (int i = 0; i < n; i++) C[i] = bn[n - i] - bn[0]*an[n - i];
    var Md = Expm(M);
    var x = new double[n];
    var y = new double[t.Length];
    for (int k = 0; k < t.Length; k++)
    {
        var next = new double[n];
        y[k] = bn[0];
        for (int i = 0; i < n; i++)
        {
            y[k] += C[i]*x[i];
            next[i] = Md[i, n];
            for (int j = 0; j < n; j++) next[i] += Md[i, j]*x[j];
        }
        x = next;
    }
    return y;
}
```

```ndsharp
var K = Linspace(0, 200, 4001);
var P = K.Map(k => Roots(1, 7, 10, k));                    // the three poles for every gain
var sb = Real(Roots(3, 14, 10)).Max();
Console.WriteLine($"sb = {sb:F4}");
var Kb = -PolyVal(new double[] { 1, 7, 10, 0 }, sb);
Console.WriteLine($"Kb = {Kb:F4}");
```

```text
sb = -0.8804
Kb = 4.0607
```

```ndsharp
var all = P.SelectMany(p => p).ToArray();
NewFigure();
Plot(Real(all), Imag(all), Blue, style: "o", markerSize: 2);
Plot(new double[] { 0, -2, -5 }, new double[] { 0, 0, 0 }, Orange, style: "x"); Plot(new double[] { 0, 0 }, new[] { Sqrt(10), -Sqrt(10) }, Orange, style: "o");
Grid(); XLim(-9, 3); YLim(-6, 6); XLabel("real"); YLabel("imaginary"); Title("Root locus");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

### What it looks like in time

```ndsharp
var t = Arange(1201).Map(k => k*0.01);
var gains = new[] { Kb, 10, 40, 70 };
var col = new[] { "#8c8c8c", Blue, Orange, Black };
var names = new[] { "breakaway", "K = 10", "K = 40", "K = 70" };
NewFigure();
for (int m = 0; m < 4; m++)
    Plot(t, TfStep(new[] { gains[m] }, new[] { 1, 7, 10, gains[m] }, t), col[m], label: names[m]);
Legend(); XLabel("time (s)"); YLabel("output"); Title("From slow to oscillating");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-010-1.png)

```ndsharp
var worst = P.Map(p => Real(p).Max());
var Kcrit = K[Find(worst, v => v > 0)[0]];
Console.WriteLine($"Kcrit = {Kcrit:F4}");
```

```text
Kcrit = 70.0500
```

## Check

The computed locus confirms the crossing and the breakaway.

```ndsharp
Check(Abs(Kcrit - 70) < 0.1, "crossing");
Check(Abs(Real(Roots(1, 7, 10, 70)).Max()) < 1e-9, "roots at 70");
Check(Complex.Abs(P[99][0] + P[99][1] + P[99][2] + 7) < 1e-9, "sum of the poles is constant");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

They start at the open-loop poles, two of them meet at $-0.88$, turn complex and reach the imaginary axis at $K = 70$: beyond, the loop is unstable.

## Limits

- **The locus shows one parameter**; for two, plot families.
- Zeros of $L$ attract branches: the idea behind the PD and lead controllers.

## Exercises

1. Centroid of the asymptotes?
2. $K$ at the breakaway?
3. Sum of the three poles for any $K$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {-7.0/3:F3}");
Console.WriteLine($"2.  {Kb:F2}");
Console.WriteLine("3.  -7: when two go right, the third goes left");
```

```text
1.  -2.333
2.  4.06
3.  -7: when two go right, the third goes left
```

## Summary

- Closed-loop poles move with the gain.
- Too much gain: instability.

**Next:** [chapter 13.5](../05-the-pid-controller/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
