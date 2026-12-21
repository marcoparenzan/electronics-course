# 15.4 Boost and buck-boost

**Question.** Can a converter give any output voltage, however high?

**You need:** [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** the two other basic converters and what losses do at high duty cycle.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 12 V |
| $L, C, R$ | | 100 µH, 220 µF, 20 Ω |
| $r_L$ | inductor resistance | 0.2 Ω |
| $f$ | | 100 kHz |

```ndsharp
Schematic("Boost converter",
    "vsource 0,2 0,0 @left V_{in}",
    "inductor 0,2 2,2 L",
    "switch 2,2 2,0 S",
    "diode 2,2 4,2 D",
    "capacitor 4,2 4,0 C",
    "wire 4,2 6,2",
    "resistor 6,2 6,0 R",
    "wire 0,0 6,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The same two balances give, for the ideal **boost** and **buck-boost** (inverting):

$$\frac{V_o}{V_{in}} = \frac{1}{1-D}, \qquad \frac{V_o}{V_{in}} = -\frac{D}{1-D} \tag{1}$$

In the boost the inductor carries the input current, $I_L = I_o/(1-D)$. With its resistance $r_L$ the volt-second balance becomes

$$\frac{V_o}{V_{in}} = \frac{1}{1-D}\;\frac{1}{1 + \dfrac{r_L}{(1-D)^2R}} \tag{2}$$

which has a **maximum** and falls to zero as $D \to 1$.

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
double Vin = 12, L = 100e-6, C = 220e-6, R = 20, rL = 0.2, T = 10e-6;
var Aon = Matrix([-rL/L, 0], [0, -1/(R*C)]);
var Aoff = Matrix([-rL/L, -1/L], [1/C, -1/(R*C)]);
double[] b = [Vin/L, 0];

double Settle(double[,] A1, double[] b1, double[,] A2, double[] b2, double D, double T)
{
    // periodic steady state directly
    var x0 = Periodic(A1, b1, A2, b2, D, T);
    var (t, x) = Switched(A1, b1, A2, b2, D, T, 1, 200, x0);
    return Trapz(x[1], t)/T;
}

var D = Concat(Arange(1, 9).Map(k => k*0.1), new[] { 0.85, 0.9, 0.93, 0.95 });
var Vo = D.Map(d_ => Settle(Aon, b, Aoff, b, d_, T));
```

```ndsharp
var d = Linspace(0, 0.97, 300);
var with_rL = d.Map(v => 1/(1 - v)/(1 + rL/((1 - v)*(1 - v)*R)));
NewFigure();
Plot(d, d.Map(v => 1/(1 - v)), "#8c8c8c", style: "--", label: "ideal"); Plot(d, with_rL, Blue, 2, label: "with r_L");
Plot(D, Vo.Map(v => v/Vin), Orange, style: "o", label: "simulated"); YLim(0, 8); XLabel("duty cycle"); YLabel("Vo / Vin"); Legend("upper left");
ShowFigure();
var model = D.Map(v => 1/(1 - v)/(1 + rL/((1 - v)*(1 - v)*R)));
var k = ArgMax(with_rL);
var best = new[] { d[k], with_rL[k] };
Console.WriteLine($"best = {Show(best)}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
best = [0.8986 4.9995]
```

### Buck-boost

```ndsharp
// switch closed: L across the source; open: L feeds the output with inverted polarity
var Bon = Matrix([0, 0], [0, -1/(R*C)]);
var Boff = Matrix([0, 1/L], [-1/C, -1/(R*C)]);
var inverted = Settle(Bon, new[] { Vin/L, 0 }, Boff, new double[2], 0.6, T);
Console.WriteLine($"inverted = {inverted:F4}");
```

```text
inverted = -17.9993
```

## Check

The simulated ratios follow (2); the maximum is near $D = 1 - \sqrt{r_L/R}$; the buck-boost gives $-DV_{in}/(1-D)$.

```ndsharp
Check(Vo.Map(model, (v, m) => Abs(v/Vin - m)/m).Max() < 0.01, "(2)");
Check(Abs(best[0] - (1 - Sqrt(rL/R))) < 0.01, "maximum");
Check(Abs(inverted + 0.6/0.4*Vin)/18 < 0.01, "(1)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

No: with any resistance the gain has a maximum, here about 5, and beyond it more duty cycle gives less voltage.

## Limits

- **Never design near the maximum**: efficiency is $1/(1 + r_L/((1-D)^2R))$, 50% there.
- A control loop must limit the duty cycle, or it runs away past the peak.

## Exercises

1. Ideal $D$ for 48 V from 12 V?
2. Efficiency at that point with our $r_L$?
3. $D$ of a buck-boost for $-12$ V from 12 V?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1 - 12.0/48:F2}");
Console.WriteLine($"2.  {100/(1 + rL/(0.25*0.25*R)):F0}%");
Console.WriteLine("3.  0.5");
```

```text
1.  0.75
2.  86%
3.  0.5
```

## Summary

- Boost: $1/(1-D)$; buck-boost: $-D/(1-D)$; losses set the limit.

**Next:** [chapter 15.5](../05-discontinuous-conduction/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
