# 15.3 The buck converter

**Question.** What is the output of the buck converter, and why?

**You need:** [chapter 2.2](../../02-circuits-with-memory/02-the-inductor/lesson.m.md) and [chapter 15.1](../01-why-switch/lesson.m.md). **You get:** volt-second and charge balance, confirmed by an exact switched simulation.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 24 V |
| $D$ | duty cycle | 0.5 |
| $L, C, R$ | | 100 µH, 100 µF, 6 Ω |
| $f$ | | 100 kHz |

```ndsharp
Schematic("Buck converter",
    "vsource 0,2 0,0 @left V_{in}",
    "switch 0,2 2,2 S",
    "diode 2,0 2,2 D",
    "inductor 2,2 4,2 L",
    "capacitor 4,2 4,0 C",
    "wire 4,2 6,2",
    "resistor 6,2 6,0 R",
    "wire 0,0 6,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

In periodic steady state the current of the inductor and the voltage of the capacitor return to where they started. Therefore the **average voltage across $L$ is zero** and the **average current into $C$ is zero**:

$$D(V_{in} - V_o) + (1-D)(-V_o) = 0 \;\Rightarrow\; V_o = DV_{in}, \qquad I_L = \frac{V_o}{R} \tag{1}$$

The state $x = [i_L, v_C]^T$ obeys $\dot x = Ax + b$, the same $A$ in both states, $b = [V_{in}/L, 0]$ with the switch closed and zero with the diode conducting.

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
double Vin = 24, D = 0.5, L = 100e-6, C = 100e-6, R = 6, T = 10e-6;
var A = Matrix([0, -1/L], [1/C, -1/(R*C)]);
double[] b = [Vin/L, 0];
var (t, x) = Switched(A, b, A, new double[2], D, T, 1500, 40, new double[2]);
```

```ndsharp
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(t.Map(v => 1e3*v), x[1], Blue, 2); YLabel("output (V)"); Title("Start-up and steady state");
var tk = t[^121..];
Subplot(2, 1, 2); Plot(tk.Map(v => 1e6*(v - tk[0])), x[0][^121..], Orange, 2); YLabel("inductor current (A)"); XLabel("time (us), last three periods");
ShowFigure();
var Vo = Trapz(x[1][^41..], t[^41..])/T;
Console.WriteLine($"Vo = {Vo:F4}");
var IL = Trapz(x[0][^41..], t[^41..])/T;
Console.WriteLine($"IL = {IL:F4}");
var ripple = x[0][^41..].Max() - x[0][^41..].Min();
Console.WriteLine($"ripple = {ripple:F4}");
var predicted = (Vin - D*Vin)*D*T/L;
Console.WriteLine($"predicted = {predicted:F4}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
Vo = 12.0000
IL = 2.0000
ripple = 0.6001
predicted = 0.6000
```

## Check

The averages are those of (1) and the current ripple is the slope times the on-time.

```ndsharp
Check(Abs(Vo - D*Vin) < 1e-3 && Abs(IL - D*Vin/R) < 1e-3, "(1)");
Check(Abs(ripple/predicted - 1) < 0.01, "ripple");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

$V_o = DV_{in}$: the inductor cannot hold a DC voltage, so the output must equal the average of the switch node.

## Limits

- **Continuous conduction** assumed: the current never reaches zero (chapter 15.5).
- Ideal switch and diode.

## Exercises

1. $D$ for 5 V from 24 V?
2. Ripple with 47 µH?
3. Why does the start-up overshoot?

### Solutions

```ndsharp
Console.WriteLine($"1.  {5.0/24:F3}");
Console.WriteLine($"2.  {predicted*100/47:F2} A");
Console.WriteLine($"3.  L and C form a lightly damped resonance, Q = {R*Sqrt(C/L):F1}");
```

```text
1.  0.208
2.  1.28 A
3.  L and C form a lightly damped resonance, Q = 6.0
```

## Summary

- Balance of volt-seconds and of charge.

**Next:** [chapter 15.4](../04-boost-and-buck-boost/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
