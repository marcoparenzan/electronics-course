# 13.5 The PID controller

**Question.** What does each of the three terms of a PID do?

**You need:** [chapter 13.3](../03-step-response-and-steady-state-error/lesson.m.md). **You get:** P, PI, PD and PID on the same plant.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s+1)^3$ |
| $K_p, K_i, K_d$ | gains | 3, 1.5, 2 |
| $N$ | derivative filter | 20 rad/s |

```ndsharp
Schematic("PID in a unity loop",
    "terminal 0,2 @left r",
    "box 0,2 2,2 r-y",
    "box 2,2 4,2 PID",
    "box 4,2 6,2 G(s)",
    "wire 6,2 8,2",
    "terminal 8,2 @right y",
    "wire 7,2 7,0.5",
    "wire 7,0.5 1,0.5",
    "wire 1,0.5 1,1.62");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

$$u = K_pe + K_i\int e\,dt + K_d\frac{de}{dt} \quad\Longleftrightarrow\quad C(s) = K_p + \frac{K_i}{s} + \frac{K_ds}{1 + s/N} \tag{1}$$

- **P**: acts on the present error; alone it leaves $e_\infty = 1/(1+K_p)$.
- **I**: acts on the past; the error must go to zero, at the price of phase.
- **D**: acts on the trend; adds phase lead and damping, amplifies noise, hence the filter.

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

// sum of two polynomials of different length
double[] PolyAdd(double[] p, double[] q)
{
    var m = Max(p.Length, q.Length);
    return Concat(Zeros(m - p.Length), p).Map(Concat(Zeros(m - q.Length), q), (u, v) => u + v);
}
```

```ndsharp
double[] G_num = [1], G_den = [1, 3, 3, 1];
var N = 20.0;

(double[] Num, double[] Den) Closed(double Kp, double Ki, double Kd, double n, double[] Gn, double[] Gd)
{
    double[] cn, cd;
    if (Ki == 0) { cn = [Kp/n + Kd, Kp]; cd = [1/n, 1]; }
    else { cn = [Kp/n + Kd, Kp + Ki/n, Ki]; cd = [1/n, 1, 0]; }
    var num = Convolve(cn, Gn);
    return (num, PolyAdd(Convolve(cd, Gd), num));
}
```

```ndsharp
var gains = new (double Kp, double Ki, double Kd)[] { (3, 0, 0), (3, 1.5, 0), (3, 0, 2), (3, 1.5, 2) };
var t = Arange(4001).Map(k => k*0.01);
var col = new[] { "#8c8c8c", Orange, Black, Blue };
var names = new[] { "P", "PI", "PD", "PID" };
var over = new double[4];
var err = new double[4];
NewFigure();
for (int m = 0; m < 4; m++)
{
    var (num, den) = Closed(gains[m].Kp, gains[m].Ki, gains[m].Kd, N, G_num, G_den);
    var y = TfStep(num, den, t);
    Plot(t, y, col[m], 2, label: names[m]);
    over[m] = y.Max() - y[^1];
    err[m] = 1 - y[^1];
}
Legend(); XLabel("time (s)"); YLabel("output"); Title("Same plant, four controllers");
ShowFigure();
Console.WriteLine($"overshoot = {Show(over)}");
Console.WriteLine($"steadyError = {Show(err)}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
overshoot = [0.3233 0.6430 0.1540 0.1726]
steadyError = [0.2500 -0.0030 0.2500 -0.0000]
```

## Check

P and PD leave the error $1/(1+K_p)$; PI and PID remove it; D lowers the overshoot.

```ndsharp
Check(Max(Abs(err[0] - 0.25), Abs(err[2] - 0.25)) < 1e-3, "P error");
Check(Max(Abs(err[1]), Abs(err[3])) < 0.01, "I removes it");
Check(over[2] < over[0] && over[3] < over[1], "D damps");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

P sets the strength of the reaction, I removes the residual error, D damps. Together they give a fast, exact and calm response.

## Limits

- **Ideal derivative is not realisable** and would amplify noise without bound.
- Gains here were chosen by hand; chapter 13.6 gives a method.

## Exercises

1. Proportional error with $K_p = 9$?
2. Largest $K_p$ for P control of this plant?
3. High-frequency gain of our D term?

### Solutions

```ndsharp
Console.WriteLine($"1.  {100.0/(1 + 9):F0}%");
Console.WriteLine("2.  8 (see chapter 13.6)");
Console.WriteLine($"3.  Kd N = {(int)(2*N)}");
```

```text
1.  10%
2.  8 (see chapter 13.6)
3.  Kd N = 40
```

## Summary

- P: present, I: past, D: trend.

**Next:** [chapter 13.6](../06-tuning-a-pid/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
