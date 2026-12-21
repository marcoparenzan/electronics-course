# 17.4 Photovoltaic plant, part 1

**Question.** What does the string do when a cloud passes?

**You need:** [chapter 16.4](../../16-photovoltaic-systems/04-strings-shading-bypass-diodes/lesson.m.md), [chapter 16.5](../../16-photovoltaic-systems/05-maximum-power-point-tracking/lesson.m.md) and [chapter 15.7](../../15-power-electronics/07-simulating-switched-circuits/lesson.m.md). **You get:** a module string, its tracker and boost converter, second by second, checked against the switched circuit.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| string | 20 modules of 60 cells in series | about 5.7 kW |
| $V_b$ | DC bus | 800 V |
| $L, C_{in}$ | boost inductor, input capacitor | 3 mH, 100 µF |
| $f_s$ | switching | 20 kHz |
| tracker | perturb and observe, 10 steps a second | |

```ndsharp
Schematic("String, input capacitor and boost on a fixed bus",
    "box 0,0 0,2 PV",
    "wire 0,2 2,2",
    "capacitor 1,2 1,0 C_in",
    "inductor 2,2 4,2 L",
    "switch 4,2 4,0 S",
    "wire 4,2 5,2",
    "diode 5,2 6.5,2 D",
    "wire 6.5,2 7.5,2",
    "vsource 7.5,2 7.5,0 V_b",
    "wire 0,0 7.5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Two time scales are used.

**Averaged, second by second.** The converter settles in milliseconds, far faster than the clouds, so the string voltage is

$$v_{pv} = (1 - D)V_b \tag{1}$$

**Switched, microsecond by microsecond.** Near the operating point the string is a source $V_{th}$ with resistance $r = -dV/dI$; then

$$C_{in}\dot v = \frac{V_{th} - v}{r} - i_L, \qquad L\dot i_L = \begin{cases} v & \text{switch on}\\ v - V_b & \text{switch off}\end{cases} \tag{2}$$

Its average must confirm (1).

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// single-diode model written in the diode voltage vd, so that nothing has to be solved: ns cells, irradiance G (W/m2), cell temperature Tc (C)
(double[] V, double[] I) PvCurve(double G, double Tc, double ns)
{
    var Isc = 9.5 + 0.0047*(Tc - 25);
    var Voc = ns*(0.645 - 0.0021*(Tc - 25));
    double Rs = ns*0.004, Rsh = ns*5;
    var a = 1.2*ns*1.380649e-23*(Tc + 273.15)/1.602176634e-19;
    var I0 = (Isc - Voc/Rsh)/(Exp(Voc/a) - 1);
    var Iph = Isc*G/1000;
    var vd = Linspace(-1, Voc + 1, 4000);
    var i = vd.Map(x => Iph - I0*(Exp(x/a) - 1) - x/Rsh);
    return (vd.Map(i, (x, c) => x - c*Rs), i);
}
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
double Vb = 800, ns = 20*60;
// power available against irradiance, at 45 C
var levels = Arange(100, 1001, 50);
var curves = levels.Map(level => PvCurve(level, 45, ns));
var Pm = curves.Map(c => c.V.Map(c.I, (a, b) => a*b).Max());
```

```ndsharp
// a cloud: 900 W/m2, down to 250 in 4 s, stays 25 s, clears in 6 s
double T = 90, dt = 0.1;
var t = Arange((int)Math.Round(T/dt)).Map(k => k*dt);
var G = Interp(t, [0, 20, 24, 49, 55, 90], [900, 900, 250, 250, 900, 900]);
double D = 1 - 640/Vb, direction = 1, Pold = 0, step_ = 0.004;
double[] P = Zeros(t.Length), vs_ = Zeros(t.Length), avail = Zeros(t.Length);
for (int k = 0; k < t.Length; k++)
{
    var n = ArgMin(levels.Map(level => Abs(level - G[k])));
    var (cv1, ci1) = curves[n];
    var v = (1 - D)*Vb;
    var i = Interp(v, cv1, ci1);
    P[k] = v*i; vs_[k] = v; avail[k] = Pm[n];
    if (P[k] < Pold) direction = -direction;
    Pold = P[k];
    D = D + direction*step_;
}
var efficiency = P.Sum()/avail.Sum();
var energy_Wh = P.Sum()*dt/3600;
Console.WriteLine($"efficiency = {efficiency:F4}");
Console.WriteLine($"energy_Wh = {energy_Wh:F4}");
```

```text
efficiency = 0.9985
energy_Wh = 85.9690
```

```ndsharp
NewFigure(6.2, 5.6);
Subplot(3, 1, 1); Plot(t, G, "#8c8c8c", 2); YLabel("W/m^2"); Title("A cloud passes");
Subplot(3, 1, 2); Plot(t, avail.Map(x => x/1000), "#8c8c8c", style: "--"); Plot(t, P.Map(x => x/1000), Orange, 2); YLabel("kW");
Subplot(3, 1, 3); Plot(t, vs_, Blue, 2); YLabel("string V"); XLabel("time (s)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-010-1.png)

### The same operating point, switched

```ndsharp
var (cv, ci) = curves[^3];                                  // 900 W/m2
var j = ArgMax(cv.Map(ci, (a, b) => a*b));
double Vop = cv[j], Iop = ci[j];
var r = -(cv[j + 2] - cv[j - 2])/(ci[j + 2] - ci[j - 2]);
var Vth = Vop + r*Iop;
double L = 3e-3, Cin = 100e-6, Ts = 1/20e3;
var Dop = 1 - Vop/Vb;
Console.WriteLine($"r = {r:F4}");
Console.WriteLine($"D = {Dop:F4}");
var A = Matrix([-1/(r*Cin), -1/Cin], [1/L, 0]);
var (ts, x) = Switched(A, new[] { Vth/(r*Cin), 0 }, A, new[] { Vth/(r*Cin), -Vb/L }, Dop, Ts, 600, 100, new[] { Vop, Iop - Vop*Dop*Ts/(2*L) });     // start at the bottom of the ripple
int first = ts.Length - 2001, end = ts.Length - 1;
var point = new[] { Vop, Iop };
var switched_V = x[0][first..end].Average();
var switched_I = x[1][first..end].Average();
var one = x[1][(end - 100)..end];                                    // one period
var rippleI = one.Max() - one.Min();
Console.WriteLine($"point = {Show(point)}");
Console.WriteLine($"switched_V = {switched_V:F4}");
Console.WriteLine($"switched_I = {switched_I:F4}");
Console.WriteLine($"rippleI = {rippleI:F4}");
NewFigure();
Plot(ts[first..(first + 400)].Map(v => 1e6*(v - ts[first])), x[1][first..(first + 400)], Orange, 2);
XLabel("time (us)"); YLabel("inductor current (A)"); Title("Switching ripple that the averaged model leaves out");
ShowFigure();
```

```text
r = 72.3289
D = 0.2812
point = [575.0116 7.9544]
switched_V = 575.0165
switched_I = 7.9547
rippleI = 2.6956
```

![Figure 3](lesson.cs_images/cell-012-1.png)

## Check

The tracker loses little even with the cloud, and the switched circuit averages to the point the averaged model uses.

```ndsharp
Check(efficiency > 0.98, "tracking");
Check(Abs(switched_V/Vop - 1) < 0.005 && Abs(switched_I/Iop - 1) < 0.01, "(1) against (2)");
Check(Abs(rippleI/(Vop*Dop*Ts/L) - 1) < 0.02, "ripple");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Power follows the light almost instantly, while the best voltage barely moves: that is why the tracker copes. The switched circuit confirms the averaged one.

## Limits

- The irradiance of the curves is rounded to 50 W/m², and the whole string sees the same cloud: a shadow edge would give several peaks (chapter 16.4).
- Temperature is held at 45 °C.

## Exercises

1. String voltage at open circuit at −10 °C?
2. Duty cycle at 620 V?
3. Why an input capacitor?

### Solutions

```ndsharp
Console.WriteLine($"1.  {ns*(0.645 + 0.0021*35):F0} V, above an 800 V bus: the design must allow for it");
Console.WriteLine($"2.  {1 - 620/Vb:F3}");
Console.WriteLine("3.  to keep the string current steady while the inductor current ripples");
```

```text
1.  862 V, above an 800 V bus: the design must allow for it
2.  0.225
3.  to keep the string current steady while the inductor current ripples
```

## Summary

- Check the fast model, then trust the slow one.

**Next:** [chapter 17.5](../05-photovoltaic-plant-part-2/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
