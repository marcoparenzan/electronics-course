# 15.6 Ripple and component sizing

**Question.** Which inductor and capacitor give 1% output ripple?

**You need:** [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** the design equations and the effect of the capacitor's series resistance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}, V_o, I_o$ | | 24 V, 12 V, 2 A |
| $f$ | | 100 kHz |
| $\Delta i_L$ | wanted | 30% of $I_o$ |
| $\Delta v$ | wanted | at most 120 mV |
| ESR | series resistance of $C$ | 50 mΩ |

## Equations

The current ripple fixes $L$:

$$L = \frac{(V_{in}-V_o)D}{f\,\Delta i_L} \tag{1}$$

The capacitor absorbs the alternating part of the current. Its charge ripple is the area of a triangle, and its series resistance adds a voltage in phase with the current:

$$\Delta v_C = \frac{\Delta i_L}{8fC}, \qquad \Delta v_{ESR} = \Delta i_L\,ESR \tag{2}$$

The total is at most their sum. With electrolytic capacitors the second often dominates: choose by ESR, not by capacitance.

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
double Vin = 24, Vo = 12, Io = 2, f = 1e5;
var T = 1/f;
var D = Vo/Vin;
var esr = 0.05;
var di = 0.3*Io;
var L = (Vin - Vo)*D/(f*di);
Console.WriteLine($"L = {L:0.0000e+00}");
var budget = 0.12;
var Cmin = di/(8*f*(budget - di*esr));
Console.WriteLine($"Cmin = {Cmin:0.0000e+00}");
```

```text
L = 1.0000e-04
Cmin = 8.3333e-06
```

```ndsharp
var C = 47e-6;
var R = Vo/Io;

(double Ripple, double[] T, double[] V) Ripple(double r, double l, double c, double load, double vin, double duty, double period)
{
    // output voltage = vC + ESR times the capacitor current
    var k = load/(load + r);
    var A = Matrix([-k*r/l, -k/l], [k/c, -k/(load*c)]);
    double[] b = [vin/l, 0];
    double[] zero = [0, 0];
    var x0 = Periodic(A, b, A, zero, duty, period);
    var (t, x) = Switched(A, b, A, zero, duty, period, 1, 400, x0);
    var v = x[1].Map(x[0], (vc, il) => k*(vc + r*il));
    return (v.Max() - v.Min(), t, v);
}

var (ideal, t, v0) = Ripple(0, L, C, R, Vin, D, T);
var (real, _, v1) = Ripple(esr, L, C, R, Vin, D, T);
var ripples_mV = new[] { ideal, di/(8*f*C), real, di*esr }.Map(x => 1e3*x);
Console.WriteLine($"ripples_mV = {Show(ripples_mV)}");
```

```text
ripples_mV = [15.9658 15.9574 29.9111 30.0000]
```

```ndsharp
var us = t.Map(x => 1e6*x);
var mean0 = v0.Average();
var mean1 = v1.Average();
NewFigure();
Plot(us, v0.Map(x => 1e3*(x - mean0)), Blue, 2, label: "ideal capacitor"); Plot(us, v1.Map(x => 1e3*(x - mean1)), Orange, 2, label: "with ESR");
XLabel("time (us)"); YLabel("ripple (mV)"); Title("One period"); Legend();
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-008-1.png)

## Check

The simulation confirms (2) and the total stays inside the budget.

```ndsharp
Check(Abs(ideal/(di/(8*f*C)) - 1) < 0.02, "(2)");
Check(real <= di/(8*f*C) + di*esr && real >= di*esr*0.95, "ESR");
Check(C > Cmin && real < budget, "design");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

100 µH for 0.6 A of current ripple and 47 µF with 50 mΩ: about 30 mV, well inside the budget.

## Limits

- **The inductor must not saturate** at $I_o + \Delta i/2$.
- Capacitance of ceramic parts drops with DC bias.

## Exercises

1. Peak inductor current?
2. $L$ at 500 kHz?
3. ESR allowed for 30 mV from ESR alone?

### Solutions

```ndsharp
Console.WriteLine($"1.  {Io + di/2:F1} A");
Console.WriteLine($"2.  {1e6*L/5:F0} uH");
Console.WriteLine($"3.  {1e3*0.03/di:F0} mohm");
```

```text
1.  2.3 A
2.  20 uH
3.  50 mohm
```

## Summary

- $L$ from current ripple, $C$ and ESR from voltage ripple.

**Next:** [chapter 15.7](../07-simulating-switched-circuits/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
