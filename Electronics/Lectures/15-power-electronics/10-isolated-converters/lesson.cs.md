# 15.10 Isolated converters

**Question.** How does a charger give 5 V from the mains with no electrical connection to it?

**You need:** [chapter 3.9](../../03-complex-numbers-and-alternating-current/09-coupled-inductors-and-transformers/lesson.m.md) and [chapter 15.4](../04-boost-and-buck-boost/lesson.m.md). **You get:** the flyback, which stores energy in the transformer, and the forward, which passes it through.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | rectified mains | 320 V |
| $n$ | turns ratio secondary/primary | 1/20 |
| $L_m$ | magnetising inductance | 1 mH |
| $C, R$ | output | 470 µF, 0.5 Ω |
| $f$ | | 100 kHz |

```ndsharp
Schematic("Flyback: the two windings do not conduct at the same time",
    "vsource 0,3 0,0 @left V_{in}",
    "wire 0,3 2,3",
    "inductor 2,3 2,1.5 L_m",
    "switch 2,1.5 2,0 S",
    "wire 0,0 2,0",
    "inductor 4,1.5 4,3 n",
    "diode 4,3 6,3 D",
    "capacitor 6,3 6,1.5 C",
    "resistor 8,3 8,1.5 R",
    "wire 6,3 8,3",
    "wire 4,1.5 8,1.5");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

**Flyback**: a buck-boost whose inductor has two windings. Switch closed, the primary charges; switch open, the energy leaves through the secondary. Volt-second balance on $L_m$:

$$\frac{V_o}{V_{in}} = n\,\frac{D}{1-D} \tag{1}$$

**Forward**: the transformer transfers energy while the switch is closed, and an $LC$ filter follows: a buck behind a transformer,

$$\frac{V_o}{V_{in}} = nD \tag{2}$$

In a flyback the transformer is the energy store, sized by $\tfrac12L_mI^2$; in a forward it only transforms.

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
double Vin = 320, n = 1.0/20, Lm = 1e-3, C = 470e-6, R = 0.5, T = 10e-6;
double Vo = 5;
var D = Vo/(Vo + n*Vin);
Console.WriteLine($"D = {D:F4}");
// states: magnetising current (primary side) and output voltage
var Aon = Matrix([0, 0], [0, -1/(R*C)]);
var Aoff = Matrix([0, -1/(n*Lm)], [1/(n*C), -1/(R*C)]);
double[] drive = [Vin/Lm, 0], none = [0, 0];
var x0 = Periodic(Aon, drive, Aoff, none, D, T);
var (t, x) = Switched(Aon, drive, Aoff, none, D, T, 3, 200, x0);
```

```text
D = 0.2381
```

```ndsharp
var ip = x[0];
var isec = x[0].Map(v => v/n);
var on = t.Map(v => (v % T) < D*T ? 1.0 : 0.0);
var us = t.Map(v => 1e6*v);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(us, ip.Map(on, (p, q) => p*q), Blue, 2); YLabel("primary (A)"); Title("The current jumps from one winding to the other");
Subplot(2, 1, 2); Plot(us, isec.Map(on, (p, q) => p*(1 - q)), Orange, 2); YLabel("secondary (A)"); XLabel("time (us)");
ShowFigure();
var output = Trapz(x[1], t)/t[^1];
Console.WriteLine($"output = {output:F4}");
var power = Vo*Vo/R;
Console.WriteLine($"power = {power:G6}");
var storedPerPeriod = 0.5*Lm*(Pow(ip.Max(), 2) - Pow(ip.Min(), 2))/T;
Console.WriteLine($"storedPerPeriod = {storedPerPeriod:F4}");
var switchVoltage = Vin + Vo/n;
Console.WriteLine($"switchVoltage = {switchVoltage:G6}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
output = 4.9951
power = 50
storedPerPeriod = 49.9018
switchVoltage = 420
```

### Forward

```ndsharp
var Dfw = Vo/(n*Vin);
Console.WriteLine($"Dfw = {Dfw:F4}");
var ripple = Vo*(1 - Dfw)*T/100e-6;
Console.WriteLine($"ripple = {ripple:F4}");
```

```text
Dfw = 0.3125
ripple = 0.3438
```

## Check

The simulated output is (1), and the power passing through the core's stored energy is the output power.

```ndsharp
Check(Abs(output - 5) < 0.03, "(1)");
Check(Abs(storedPerPeriod/power - 1) < 0.02, "energy");
Check(ip.Min() > 0, "continuous");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The two windings share only the magnetic field: energy crosses it, current does not. The flyback stores it each cycle, the forward transfers it directly.

## Limits

- **Leakage inductance** is neglected: in practice it needs a snubber.
- Real chargers add an isolated feedback path and protections. **Mains circuits are lethal**: these lessons stay in simulation.

## Exercises

1. $D$ for 12 V out, same transformer?
2. Voltage the switch must withstand at 5 V out?
3. Why does the forward need a reset winding?

### Solutions

```ndsharp
Console.WriteLine($"1.  {12/(12 + n*Vin):F3}");
Console.WriteLine($"2.  {switchVoltage:G6} V plus spikes");
Console.WriteLine("3.  the magnetising current must return to zero, or the core saturates");
```

```text
1.  0.429
2.  420 V plus spikes
3.  the magnetising current must return to zero, or the core saturates
```

## Summary

- Flyback: $nD/(1-D)$. Forward: $nD$.

**Next:** [chapter 15.11](../11-half-bridge-and-h-bridge/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
