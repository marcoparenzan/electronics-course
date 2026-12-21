# 15.8 The averaged model

**Question.** Why does the output of a boost first go down when we ask for more?

**You need:** [chapter 4.9](../../04-poles-zeros-and-frequency-response/09-phase-delay-and-right-half-plane-zeros/lesson.m.md) and [chapter 15.4](../04-boost-and-buck-boost/lesson.m.md). **You get:** the averaged model, its small-signal transfer function and the right-half-plane zero.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 12 V |
| $L, C, R$ | | 1 mH, 100 µF, 10 Ω |
| $D$ | | 0.5, then 0.55 |
| $f$ | | 100 kHz |

## Equations

If the circuit moves slowly compared with the switching period, average the two configurations:

$$\dot{\bar x} = \big(dA_{on} + (1-d)A_{off}\big)\bar x + b \tag{1}$$

For the boost, with $d' = 1-d$: $L\dot i = V_{in} - d'v$, $C\dot v = d'i - v/R$. Linearising around an operating point,

$$\frac{\hat v(s)}{\hat d(s)} = \frac{V_o}{d'}\;\frac{1 - \dfrac{sL}{d'^2R}}{1 + \dfrac{sL}{d'^2R} + \dfrac{s^2LC}{d'^2}} \tag{2}$$

The numerator has a zero in the **right half plane**, at $\omega_z = d'^2R/L$: more duty means less time feeding the output, so it dips before it rises.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// x' = A x + b as one matrix, with the input as a last column
double[,] Augmented(double[,] A, double[] b)
{
    var n = b.Length;
    var Z = new double[n + 1, n + 1];
    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < n; j++) Z[i, j] = A[i, j];
        Z[i, n] = b[i];
    }
    return Z;
}

double[,] Advance(double[,] Z, double h)
{
    var m = (double[,])Z.Clone();
    for (int i = 0; i < m.GetLength(0); i++)
        for (int j = 0; j < m.GetLength(1); j++) m[i, j] *= h;
    return Expm(m);
}

// exact solution of a circuit that alternates between x' = A1 x + b1 (fraction D of the period) and x' = A2 x + b2
(double[] T, double[][] X) Switched(double[,] A1, double[] b1, double[,] A2, double[] b2, double D, double T, int periods, int steps, double[] x0)
{
    var n = x0.Length;
    var n1 = Max(1, (int)Math.Round(D*steps));
    var n2 = Max(1, steps - n1);
    double h1 = D*T/n1, h2 = (1 - D)*T/n2;
    var one = Advance(Augmented(A1, b1), h1);
    var two = Advance(Augmented(A2, b2), h2);
    var x = Enumerable.Range(0, n).Select(_ => new double[periods*(n1 + n2) + 1]).ToArray();
    var t = new double[periods*(n1 + n2) + 1];
    var now = Concat(x0, new[] { 1.0 });
    for (int i = 0; i < n; i++) x[i][0] = x0[i];
    var k = 0;
    for (int p = 0; p < periods; p++)
        for (int j = 0; j < n1 + n2; j++)
        {
            now = Multiply(j < n1 ? one : two, now);
            for (int i = 0; i < n; i++) x[i][k + 1] = now[i];
            t[k + 1] = t[k] + (j < n1 ? h1 : h2);
            k++;
        }
    return (t, x);
}

// periodic state at the start of the period: x = Phi x + psi
double[] Periodic(double[,] A1, double[] b1, double[,] A2, double[] b2, double D, double T)
{
    var M = Multiply(Advance(Augmented(A2, b2), (1 - D)*T), Advance(Augmented(A1, b1), D*T));
    return Solve(Matrix([1 - M[0, 0], -M[0, 1]], [-M[1, 0], 1 - M[1, 1]]), new[] { M[0, 2], M[1, 2] });
}
```

```ndsharp
double Vin = 12, L = 1e-3, C = 100e-6, R = 10, T = 10e-6, D1 = 0.5, D2 = 0.55;
var Aon = Matrix([0, 0], [0, -1/(R*C)]);
var Aoff = Matrix([0, -1/L], [1/C, -1/(R*C)]);
double[] b = [Vin/L, 0];
double[] x0 = [Vin/(Pow(1 - D1, 2)*R), Vin/(1 - D1)];
var (t1, x1) = Switched(Aon, b, Aoff, b, D1, T, 300, 20, x0);
var (t2, x2) = Switched(Aon, b, Aoff, b, D2, T, 900, 20, x1.Map(row => row[^1]));
var t = Concat(t1, t2[1..].Map(v => t1[^1] + v));
var x = new[] { Concat(x1[0], x2[0][1..]), Concat(x1[1], x2[1][1..]) };
```

```ndsharp
double[] Rhs(double tt, double[] z)
{
    var off = 1 - D1 - 0.05*(tt > 3e-3 ? 1 : 0);
    return new[] { (Vin - off*z[1])/L, (off*z[0] - z[1]/R)/C };
}

var sol = Ode(Rhs, 0, 12e-3, x0, rtol: 1e-7, maxStep: 2e-5);
var ta = sol.T;
var za = sol.Y;
var ms = t.Map(v => 1e3*v);
var msa = ta.Map(v => 1e3*v);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(ms, x[1], "#8c8c8c", label: "switched"); Plot(msa, za[1], Blue, 2, label: "averaged"); YLabel("output (V)"); Title("A step of duty cycle at 3 ms"); Legend("lower right");
Subplot(2, 1, 2); Plot(ms, x[0], "#8c8c8c"); Plot(msa, za[0], Orange, 2); YLabel("inductor current (A)"); XLabel("time (ms)");
ShowFigure();
var before = za[1][Find(ta, v => v > 2.9e-3)[0]];
Console.WriteLine($"before = {before:F4}");
var dip = za[1].At(Find(ta, v => v > 3e-3 && v < 3.5e-3)).Min() - before;
Console.WriteLine($"dip = {dip:F4}");
var after = za[1][^1];
Console.WriteLine($"after = {after:F4}");
```

![Figure 1](lesson.cs_images/cell-007-1.png)

```text
before = 24.0000
dip = -0.3909
after = 26.6588
```

### The transfer function

```ndsharp
var d = 1 - D1;
var Vo = Vin/d;
var num = new[] { Vo/d*(-L/(d*d*R)), Vo/d };
double[] den = [L*C/(d*d), L/(d*d*R), 1];
var zero = Roots(num)[0].Real;
Console.WriteLine($"zero = {zero:F4}");
var w = Logspace(1, 5, 500);
var H = w.Map(v => PolyVal(num, Complex.ImaginaryOne*v)/PolyVal(den, Complex.ImaginaryOne*v));
var ph = Degrees(CumSum(Arange(H.Length).Map(k => k == 0 ? H[0].Phase : (H[(int)k]/H[(int)k - 1]).Phase)));
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Semilogx(w, Db(H), Blue, 2); YLabel("dB"); Title("Duty cycle to output");
Subplot(2, 1, 2); Semilogx(w, ph, Orange, 2); YLabel("phase (deg)"); XLabel("rad/s");
ShowFigure();
```

```text
zero = 2500.0000
```

![Figure 2](lesson.cs_images/cell-009-1.png)

## Check

The averaged model follows the switched one, dips first, and settles at the new ratio.

```ndsharp
Check(Interp(ta, t, x[1]).Map(za[1], (p, q) => Abs(p - q)).Max() < 0.8, "(1)");
Check(dip < -0.1 && after > before + 1.5, "initial inverse response");
Check(Abs(zero - Pow(1 - D1, 2)*R/L) < 1e-6 && zero > 0, "RHP zero");
Check(ph[^1] < -240, "phase");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

To raise the output the switch must stay closed longer, and during that time the capacitor gets nothing. The zero adds phase lag while the gain rises: the loop must be slow compared with it.

## Limits

- **Averaging loses the ripple** and is valid well below the switching frequency.
- The zero moves with load and duty cycle: design for the worst case.

## Exercises

1. Zero frequency in hertz?
2. At what load does it get lowest?
3. Why has the buck no such zero?

### Solutions

```ndsharp
Console.WriteLine($"1.  {zero/(2*PI):F0} Hz");
Console.WriteLine("2.  at the heaviest load (smallest R)");
Console.WriteLine("3.  its switch connects the source to the output filter directly");
```

```text
1.  398 Hz
2.  at the heaviest load (smallest R)
3.  its switch connects the source to the output filter directly
```

## Summary

- Average the states; linearise; watch for the RHP zero.

**Next:** [chapter 15.9](../09-controlling-a-converter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
