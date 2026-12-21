# 15.5 Discontinuous conduction

**Question.** Why does the output of a buck rise when the load is light?

**You need:** [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** the boundary between the two modes and the ratio beyond it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 24 V |
| $D$ | | 0.4 |
| $L, f$ | | 20 µH, 100 kHz |
| $R$ | load | 2 to 200 Ω |

## Equations

The diode cannot carry negative current. If the ripple exceeds twice the average, the current **stops at zero** for part of the period. With

$$K = \frac{2L}{RT} \tag{1}$$

the buck is in continuous conduction when $K > 1 - D$, and then $M = V_o/V_{in} = D$. Below that, balancing volt-seconds and charge with a triangular current gives

$$M = \frac{2}{1 + \sqrt{1 + 4K/D^2}} \tag{2}$$

which depends on the load and tends to 1 for no load.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Vin = 24, D = 0.4, L = 20e-6, T = 10e-6;

(double[] T, double[] I, double[] V) Buck(double R, double vin, double duty, double l, double C, double period, int periods)
{
    var n = 100;
    var h = period/n;
    var on = Expm(Matrix([0, -h/l, vin/l*h], [h/C, -h/(R*C), 0], [0, 0, 0]));
    var off = Expm(Matrix([0, -h/l, 0], [h/C, -h/(R*C), 0], [0, 0, 0]));
    double[] x = [0, duty*vin, 1.0];
    var t = Arange(1, periods*n + 1).Map(k => k*h);
    var i = Zeros(periods*n);
    var v = Zeros(periods*n);
    var closed = (int)Math.Round(duty*n);
    var decay = Exp(-h/(R*C));
    for (int k = 0; k < periods*n; k++)
    {
        if (k % n < closed)
            x = Multiply(on, x);
        else if (x[0] == 0)
            x[1] = x[1]*decay;          // diode off: the capacitor alone feeds the load
        else
        {
            x = Multiply(off, x);
            if (x[0] < 0) x[0] = 0;
        }
        i[k] = x[0];
        v[k] = x[1];
    }
    return (t, i, v);
}
```

```ndsharp
double[] R = [2, 5, 10, 20, 50, 100, 200];
var C = 20e-6;
var M = Zeros(R.Length);
for (int m = 0; m < R.Length; m++)
{
    C = Min(20e-6, 5e-4/R[m]);
    var periods = 100 + (int)Math.Round(12*R[m]*C/T);
    var (_, _, v) = Buck(R[m], Vin, D, L, C, T, periods);
    M[m] = v[^100..].Average()/Vin;
}
var K = R.Map(r => 2*L/(r*T));
var model = K.Map(k => k < 1 - D ? 2/(1 + Sqrt(1 + 4*k/(D*D))) : D);
foreach (var row in new[] { R, K, M, model }) Console.WriteLine(Show(row, "F8"));
```

```text
[2.00000000 5.00000000 10.00000000 20.00000000 50.00000000 100.00000000 200.00000000]
[2.00000000 0.80000000 0.40000000 0.20000000 0.08000000 0.04000000 0.02000000]
[0.40000000 0.39999976 0.46423985 0.58082064 0.73366791 0.83058965 0.90179697]
[0.40000000 0.40000000 0.46332496 0.57979590 0.73205081 0.82842712 0.89897949]
```

```ndsharp
NewFigure();
Semilogx(R, M, Orange, style: "o", label: "simulated"); Semilogx(R, model, Blue, 2, label: "formula");
XLabel("load resistance (ohm)"); YLabel("Vo / Vin"); Title("The ratio rises in discontinuous mode"); Legend("upper left");
ShowFigure();
var boundary = 2*L/((1 - D)*T);
Console.WriteLine($"boundary = {boundary:F4}");
var (t, i, _) = Buck(50, Vin, D, L, C, T, 500);
NewFigure();
Plot(t[^300..].Map(v => 1e6*(v - t[^300])), i[^300..], Blue, 2); XLabel("time (us)"); YLabel("inductor current (A)"); Title("50 ohm: the current rests at zero");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-007-1.png)

```text
boundary = 6.6667
```

![Figure 2](lesson.cs_images/cell-007-2.png)

## Check

The simulation agrees with $D$ above the boundary and with (2) below it.

```ndsharp
Check(M.Map(model, (p, q) => Abs(p - q)/q).Max() < 0.02, "(2)");
Check(i[^300..].Min() == 0, "the current stops");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Because the current cannot go negative, the diode disconnects the inductor: the output is no longer the average of a two-level wave.

## Limits

- **The control law changes** between the modes; a loop must cope with both.
- A synchronous rectifier can let the current reverse and stay continuous.

## Exercises

1. Boundary load with $L = 100$ µH?
2. $M$ at no load?
3. Why is the ripple independent of the load in continuous mode?

### Solutions

```ndsharp
Console.WriteLine($"1.  {2*100e-6/((1 - D)*T):F0} ohm");
Console.WriteLine("2.  1");
Console.WriteLine("3.  it is set by voltages, L and the on-time only");
```

```text
1.  33 ohm
2.  1
3.  it is set by voltages, L and the on-time only
```

## Summary

- $K = 2L/RT$ against $1-D$.

**Next:** [chapter 15.6](../06-ripple-and-component-sizing/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
