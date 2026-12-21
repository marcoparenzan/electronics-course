# 13.3 Step response and steady-state error

**Question.** Which numbers say whether a loop is good?

**You need:** [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** overshoot, peak and settling time from the poles; steady error from the system type.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\zeta$ | damping | 0.2 to 0.8 |
| $\omega_n$ | natural frequency | 10 rad/s |
| $K$ | loop gain | 10 |

```ndsharp
Schematic("Unity feedback",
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

For $\dfrac{\omega_n^2}{s^2 + 2\zeta\omega_n s + \omega_n^2}$ with $\zeta < 1$:

$$M_p = e^{-\pi\zeta/\sqrt{1-\zeta^2}}, \quad t_p = \frac{\pi}{\omega_n\sqrt{1-\zeta^2}}, \quad t_s \approx \frac{4}{\zeta\omega_n}\ (2\%) \tag{1}$$

With unity feedback the error is $E = R/(1+L)$, and by the final value theorem

$$e_\infty = \lim_{s\to0} \frac{sR(s)}{1 + L(s)} \tag{2}$$

The **type** is the number of integrators in $L$. Type 0: step error $1/(1+K)$. Type 1: no step error, ramp error $1/K_v$ with $K_v = \lim sL(s)$.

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
var wn = 10.0;
var zeta = new[] { 0.2, 0.5, 0.8 };
var t = Arange(3001).Map(k => k*0.001);
var col = new[] { Blue, Orange, "#8c8c8c" };
double[] Mp = Zeros(3), tp = Zeros(3), ts = Zeros(3);
NewFigure();
for (int k = 0; k < 3; k++)
{
    var z = zeta[k];
    var y = TfStep(new[] { wn*wn }, new[] { 1, 2*z*wn, wn*wn }, t);
    Plot(t, y, col[k], 2, label: $"{z:G6}");
    var top = ArgMax(y);
    Mp[k] = y[top] - 1;
    tp[k] = t[top];
    ts[k] = t[Find(y, v => Abs(v - 1) > 0.02)[^1]];
}
Legend(); XLabel("time (s)"); YLabel("output"); Title("Damping sets the overshoot");
ShowFigure();
foreach (var row in new[] { zeta, Mp, tp, ts }) Console.WriteLine(Show(row, "F8"));
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```text
[0.20000000 0.50000000 0.80000000]
[0.52661714 0.16303307 0.01516450]
[0.32100000 0.36300000 0.52400000]
[1.96000000 0.80700000 0.37500000]
```

### Error: type 0 and type 1

```ndsharp
var K = 10.0;
var tl = Arange(15001).Map(k => k*0.002);
var y0 = TfStep(new[] { K }, new[] { 1, 1 + K }, tl);                 // L = K/(s+1)
var y1 = TfStep(new[] { K }, new[] { 1, 1, K }, tl);                  // L = K/(s(s+1))
var ramp1 = TfStep(new[] { K }, new[] { 1, 1, K, 0 }, tl);            // ramp response of the type 1 loop
var err = new[] { 1 - y0[^1], 1 - y1[^1], tl[^1] - ramp1[^1] };
Console.WriteLine($"err = {Show(err)}");
```

```text
err = [0.0909 0.0000 0.1000]
```

## Check

The measured values agree with (1) and (2).

```ndsharp
Check(Enumerable.Range(0, 3).All(k => Abs(Mp[k] - Exp(-PI*zeta[k]/Sqrt(1 - zeta[k]*zeta[k]))) < 0.002), "Mp");
Check(Enumerable.Range(0, 3).All(k => Abs(tp[k] - PI/(wn*Sqrt(1 - zeta[k]*zeta[k]))) < 0.002), "tp");
Check(Enumerable.Range(0, 3).All(k => ts[k]/(4/(zeta[k]*wn)) < 1.2), "ts");
var expected = new[] { 1/(1 + K), 0, 1/K };
Check(Enumerable.Range(0, 3).All(k => Abs(err[k] - expected[k]) < 0.002), "(2)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Overshoot, settling time and steady error. The first two come from the dominant poles, the last from the gain and the integrators at zero frequency.

## Limits

- **Formulas (1) are for two poles and no zeros**; use them as estimates elsewhere.

## Exercises

1. $\zeta$ for 5% overshoot?
2. Gain for 1% step error, type 0?
3. Ramp error of a type 0 loop?

### Solutions

```ndsharp
Console.WriteLine($"1.  {-Log(0.05)/Sqrt(PI*PI + Pow(Log(0.05), 2)):F2}");
Console.WriteLine($"2.  {99}");
Console.WriteLine("3.  grows without bound");
```

```text
1.  0.69
2.  99
3.  grows without bound
```

## Summary

- Poles give speed and ringing.
- Integrators remove steady error.

**Next:** [chapter 13.4](../04-root-locus/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
