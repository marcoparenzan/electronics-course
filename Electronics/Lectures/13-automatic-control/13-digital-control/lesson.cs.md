# 13.13 Digital control

**Question.** How slow may a microcontroller run its PID before it differs from the analogue one?

**You need:** [chapter 13.8](../08-a-controller-made-of-op-amps/lesson.m.md) and [chapter 13.12](../12-frequency-response-of-discrete-systems/lesson.m.md). **You get:** the PID as a difference equation, against the continuous one.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s+1)^3$ |
| $K_p, K_i, K_d, N$ | gains | 3, 1.5, 2, 20 |
| $T$ | sampling period | 0.05 to 0.5 s |

```ndsharp
Schematic("The controller is a program, run every T",
    "terminal 0,2 @left r",
    "box 0,2 2,2 r-y",
    "box 2,2 4,2 PID(z)",
    "box 4,2 6,2 G(s)",
    "wire 6,2 8,2",
    "terminal 8,2 @right y",
    "wire 7,2 7,0.5",
    "wire 7,0.5 1,0.5",
    "wire 1,0.5 1,1.62");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The integral by Tustin, the filtered derivative by backward Euler:

$$I_k = I_{k-1} + K_i T\,\frac{e_k + e_{k-1}}{2} \tag{1}$$

$$D_k = \frac{D_{k-1} + K_dN\,(e_k - e_{k-1})}{1 + NT} \tag{2}$$

$$u_k = K_pe_k + I_k + D_k$$

The plant, driven through a zero-order hold, is discretised exactly with $e^{AT}$.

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
double Kp = 3, Ki = 1.5, Kd = 2, N = 20;
var A = Matrix([-1, 0, 0], [1, -1, 0], [0, 1, -1]);
double[] B = [1, 0, 0];

(double[] T, double[] Y, double[] U) Digital(double T, double[,] a, double[] b, double kp, double ki, double kd, double n)
{
    var Z = new double[4, 4];
    for (int i = 0; i < 3; i++)
    {
        for (int q = 0; q < 3; q++) Z[i, q] = a[i, q]*T;
        Z[i, 3] = b[i]*T;
    }
    var M = Expm(Z);
    var time = Arange((int)Floor(15/T + 1e-9) + 1).Map(k => k*T);
    var x = new double[3];
    double I = 0, D = 0, e1 = 0;
    double[] y = Zeros(time.Length), u = Zeros(time.Length);
    for (int k = 0; k < time.Length; k++)
    {
        y[k] = x[2];
        var e = 1 - y[k];
        I = I + ki*T*(e + e1)/2;
        D = (D + kd*n*(e - e1))/(1 + n*T);
        u[k] = kp*e + I + D;
        e1 = e;
        var next = new double[3];
        for (int i = 0; i < 3; i++)
            next[i] = M[i, 0]*x[0] + M[i, 1]*x[1] + M[i, 2]*x[2] + M[i, 3]*u[k];
        x = next;
    }
    return (time, y, u);
}
```

```ndsharp
double[] cn = [Kp/N + Kd, Kp + Ki/N, Ki];
double[] cd = [1/N, 1, 0];
var tc = Arange(1501).Map(k => k*0.01);
var yc = TfStep(cn, PolyAdd(Convolve(cd, [1, 3, 3, 1]), cn), tc);
double[] Ts = [0.05, 0.2, 0.5];
var col = new[] { Blue, Orange, Black };
var names = new[] { "50 ms", "200 ms", "500 ms" };
double[] difference = Zeros(3), final = Zeros(3);
NewFigure();
Plot(tc, yc, "#8c8c8c", 4, label: "analogue");
for (int m = 0; m < 3; m++)
{
    var (t, y, _) = Digital(Ts[m], A, B, Kp, Ki, Kd, N);
    Plot(t, y, col[m], label: names[m]);
    difference[m] = y.Map(Interp(t, tc, yc), (p, q) => Abs(p - q)).Max();
    final[m] = y[^1];
}
Legend(); XLabel("time (s)"); YLabel("output"); Title("The same PID, three sampling periods");
ShowFigure();
Console.WriteLine($"difference = {Show(difference)}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
difference = [0.0304 0.1332 0.3786]
```

## Check

The difference from the analogue loop grows with $T$; the integral action still removes the error.

```ndsharp
Check(difference[0] < 0.07, "fast sampling");
Check(difference[0] < difference[1] && difference[1] < difference[2], "grows with T");
Check(Max(Abs(final[0] - 1), Abs(final[1] - 1)) < 0.02, "no error");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

At 50 ms, a twentieth of the plant's time constant, it is nearly indistinguishable; at 500 ms it is a different loop.

## Limits

- **Not included**: quantisation of the converters, computation delay, jitter.
- Anti-windup (chapter 13.6) is needed here too.

## Exercises

1. Operations per sample?
2. Sampling rate for a bandwidth of 100 Hz?
3. Why keep the filter on D?

### Solutions

```ndsharp
Console.WriteLine("1.  about a dozen: any microcontroller can do it");
Console.WriteLine("2.  1 to 2 kHz");
Console.WriteLine("3.  without it the gain Kd/T multiplies the noise of the converter");
```

```text
1.  about a dozen: any microcontroller can do it
2.  1 to 2 kHz
3.  without it the gain Kd/T multiplies the noise of the converter
```

## Summary

- Three lines of code; the sampling period is a design choice.

**Next:** part 14, sound, spectrum and equalisation.

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
