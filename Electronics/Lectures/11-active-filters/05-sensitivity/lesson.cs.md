# 11.5 Sensitivity

**Question.** With real tolerances and a real op-amp, how far is the built filter from the designed one?

**You need:** [chapter 11.3](../03-sallen-key/lesson.m.md) and [chapter 10.7](../../10-operational-amplifiers/07-speed-limits/lesson.m.md). **You get:** sensitivity functions, Monte Carlo and the effect of the op-amp.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R$ tolerance | uniform | ±1% |
| $C$ tolerance | uniform | ±5% |
| $GBW, r_o$ | op-amp | 1 MHz, 100 Ω |

## Equations

The **sensitivity** of a quantity $y$ to a component $x$ is the relative change per relative change:

$$S^y_x = \frac{\partial y}{\partial x}\frac{x}{y} \tag{1}$$

For the unity-gain Sallen-Key with equal resistors,

$$S^{\omega_0}_{R,C} = -\tfrac12, \qquad S^Q_{C_1} = \tfrac12, \quad S^Q_{C_2} = -\tfrac12, \quad S^Q_R = 0 \tag{2}$$

All small. Another popular design uses equal $R$ and $C$ and an amplifier of gain $K$; then $Q = 1/(3-K)$ and

$$S^Q_K = \frac{K}{3-K} = 3Q - 1 \tag{3}$$

which grows with $Q$: the same topology can be robust or fragile.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double wp = 2*PI*1e3, ws = 2*PI*5e3, Ap = 1, As = 40;
var e2 = Pow(10, Ap/10) - 1;
var n = 4;
var wc = wp * Pow(e2, -1.0/(2*n));
var p = Arange(1, n + 1).Map(k => wc * Complex.Exp(Complex.ImaginaryOne*PI*(2*k + n - 1)/(2*n)));
var R = 1e4;
var Q = p[..2].Map(z => z.Magnitude / (-2*z.Real));
var C1 = Q.Map(v => 2*v/(wc*R));
var C2 = Q.Map(v => 1/(2*v*wc*R));
// sensitivities by finite differences
double Qf(double[] v) => Sqrt(v[0]*v[1]*v[2]*v[3])/(v[3]*(v[0] + v[1]));

var h = 1e-6;
double[] x = { R, R, C1[1], C2[1] };
var S = Zeros(4);
for (int k = 0; k < 4; k++)
{
    var y = (double[])x.Clone();
    y[k] = y[k]*(1 + h);
    S[k] = (Qf(y)/Qf(x) - 1)/h;
}
Console.WriteLine("S = [" + string.Join(" ", S.Map(v => $"{v:F4}")) + "]");
```

```text
S = [-0.0000 -0.0000 0.5000 -0.5000]
```

### Monte Carlo

```ndsharp
Seed(1);
var f = Logspace(2, 4.3, 200);
var s = f.Map(v => Complex.ImaginaryOne*2*PI*v);
var N = 300;

double Tol(double v, double t) => v*(1 + t*(2*Rand() - 1));

var runs = new double[N][];
for (int m = 0; m < N; m++)
{
    var H = s.Map(z => Complex.One);
    for (int k = 0; k < 2; k++)
    {
        double r1 = Tol(R, 0.01), r2 = Tol(R, 0.01);
        double c1 = Tol(C1[k], 0.05), c2 = Tol(C2[k], 0.05);
        H = H.Map(s, (a, z) => a / (1 + z*c2*(r1 + r2) + z*z*r1*r2*c1*c2));
    }
    runs[m] = Db(H);
}
var nom = f.Map(v => -10*Log10(1 + Pow(2*PI*v/wc, 2*n)));
var upper = Arange(f.Length).Map(i => runs.Max(run => run[(int)i]));
var lower = Arange(f.Length).Map(i => runs.Min(run => run[(int)i]));
NewFigure(6.2, 5.6);
Subplot(2, 1, 1); Semilogx(f, nom, Blue, 2);
Semilogx(f, upper, Orange, style: "--"); Semilogx(f, lower, Orange, style: "--"); YLabel("gain (dB)"); Title("300 circuits: envelope and deviation");
Subplot(2, 1, 2); Semilogx(f, upper.Map(nom, (a, b) => a - b), Orange); Semilogx(f, lower.Map(nom, (a, b) => a - b), Orange); YLabel("dB"); XLabel("frequency (Hz)");
ShowFigure();
var low = Find(f, v => v <= 1000);
var dev = runs.Max(run => low.Max(i => Abs(run[i] - nom[i])));
Console.WriteLine($"dev = {dev:F4}");
```

![Figure 1](lesson.cs_images/cell-007-1.png)

```text
dev = 0.6106
```

### A real op-amp

```ndsharp
// one-pole amplifier with output resistance
string[] Amp(string inp, string outp, int k) => new[] { $"G{k} 0 z{k} {inp} {outp} 0.1", $"R{k}8 z{k} 0 1meg",
    $"C{k}8 z{k} 0 {0.1/(2*PI*1e6):G9}", $"E{k} y{k} 0 z{k} 0 1", $"R{k}9 y{k} {outp} 100" };

var g = Logspace(2, 6.5, 400);
var net = new[] { "V1 i 0 ac(1,0)", "R1 i a 10k", "R2 a b 10k", $"C1 a m {C1[0]:G9}", $"C2 b 0 {C2[0]:G9}",
                  "R3 m c 10k", "R4 c d 10k", $"C3 c o {C1[1]:G9}", $"C4 d 0 {C2[1]:G9}" }.Concat(Amp("b", "m", 1)).Concat(Amp("d", "o", 2)).ToArray();
var a = CircuitAc(net, g);
var Ha = a.NodeVoltages["o"];
var ideal = g.Map(v => -10*Log10(1 + Pow(2*PI*v/wc, 2*n)));
var real = Db(Ha);
NewFigure();
Semilogx(g, ideal, "#8c8c8c", style: "--", label: "ideal");
Semilogx(g, real, Blue, 2, label: "real op-amps");
YLim(-160, 10); XLabel("frequency (Hz)"); YLabel("gain (dB)"); Title("The stopband stops improving"); Legend("lower left");
ShowFigure();
var floorDb = real[^1];
Console.WriteLine($"floor_dB = {floorDb:F4}");
```

![Figure 2](lesson.cs_images/cell-009-1.png)

```text
floor_dB = -81.2212
```

## Check

The sensitivities are those of (2), and at high frequency the real circuit is far above the ideal one.

```ndsharp
Check(Abs(S.Map(new[] { 0, 0, 0.5, -0.5 }, (a, b) => a - b)).Max() < 1e-4, "(2)");
Check(dev < 1.5, "passband");
Check(real[^1] > ideal[^1] + 40, "feedthrough");
Check(Find(g, v => v <= 1000).Max(i => Abs(real[i] - ideal[i])) < 0.3, "passband with real op-amp");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

In the passband, within about a decibel, mostly because of the capacitors. Far in the stopband the op-amp sets the limit, not the design.

## Limits

- **Uniform tolerances** are an assumption; real parts have other distributions and drift with temperature.
- Add an $RC$ section at the output if the high-frequency floor matters.

## Exercises

1. $S^Q_K$ for $Q = 5$ in the gain-$K$ design?
2. Change of $Q$ for a 1% gain error there?
3. Which parts would you buy at 1%?

### Solutions

```ndsharp
Console.WriteLine($"1.  {3*5 - 1}");
Console.WriteLine($"2.  about {3*5 - 1}%");
Console.WriteLine("3.  the capacitors: they dominate the spread");
```

```text
1.  14
2.  about 14%
3.  the capacitors: they dominate the spread
```

## Summary

- Check sensitivity before choosing a topology.
- Monte Carlo shows the spread; a simulation with a real amplifier shows the limits.

**Next:** part 12, digital electronics.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
