# 9.4 Loop gain: when feedback oscillates

**Question.** The more loop gain, the better. Why not take as much as possible?

**You need:** [chapter 4.4](../../04-poles-zeros-and-frequency-response/04-poles-and-zeros/lesson.m.md) and [chapter 9.3](../03-feedback-bandwidth-and-distortion/lesson.m.md). **You get:** closed-loop poles moving with the gain, and the limit of stability.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(s)$ | loop gain | $K/(1+s\tau)^3$ |
| $\tau$ | each stage | 1 (time unit) |

## Equations

The closed loop $H = A/(1+L)$ has its poles where $1 + L(s) = 0$. For three equal stages:

$$(1 + s\tau)^3 + K = 0 \tag{1}$$

whose roots are $s\tau = -1 + \sqrt[3]{K}\,e^{\pm j\pi/3}$ and $-1 - \sqrt[3]{K}$. The complex pair reaches the imaginary axis when

$$\sqrt[3]{K}\cos 60^\circ = 1 \;\Rightarrow\; K = 8, \qquad \omega_{osc} = \frac{\sqrt3}{\tau} \tag{2}$$

At that gain the phase of $L$ is $-180°$ and its magnitude 1: the fed-back signal arrives in step and as large as it left.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var K = Linspace(0, 20, 201);
var P = K.SelectMany(k => Roots(1, 3, 3, 1 + k)).ToArray();
NewFigure();
Plot(Real(P), Imag(P), Blue, style: "o", markerSize: 3);
Plot(new double[] { 0, 0 }, new[] { -2.6, 2.6 }, Black);
Plot(new double[] { -1 }, new double[] { 0 }, Orange, style: "x", markerSize: 12);
XLim(-4, 1); XLabel("real part"); YLabel("imaginary part"); Title("Closed-loop poles as K goes from 0 to 20");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-005-1.png)

### In time

The step response for three values of $K$: three first-order stages with feedback, by `Ode`.

```ndsharp
NewFigure(6.2, 7);
int[] Ks = { 2, 6, 10 };
var last = new List<double[]>();
var tt = new List<double[]>();
for (int k = 0; k < 3; k++)
{
    var K3 = Ks[k];
    var sol = Ode((t, x) => new[] { K3*(1 - x[2]) - x[0], x[0] - x[1], x[1] - x[2] }, 0, 30, new[] { 0.0, 0, 0 }, rtol: 1e-8);
    Subplot(3, 1, k + 1); Plot(sol.T, sol.Y[2], Blue, 2); YLabel($"K = {K3}");
    if (k == 0) Title("Step response");
    last.Add(sol.Y[2]);
    tt.Add(sol.T);
}
XLabel("time / tau");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

## Check

The roots against (2); growth or decay as predicted; the period of the oscillation at the limit.

```ndsharp
Check(Abs(Real(Roots(1, 3, 3, 9)).Max()) < 1e-6, "(2)");
Check(Abs(Abs(Imag(Roots(1, 3, 3, 9))).Max() - Sqrt(3)) < 1e-6, "frequency");

double Amp(int k, double a, double b) => Find(tt[k], x => x > a && x < b).Max(i => Abs(last[k][i] - Ks[k]/(1.0 + Ks[k])));

Check(Amp(0, 20, 30) < Amp(0, 0, 10) && Amp(2, 20, 30) > Amp(2, 0, 10), "decay and growth");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Because the poles of the closed loop move with the gain: with three lags, above a loop gain of 8 the circuit oscillates and grows.

## Limits

- **Real oscillations stop growing** when the amplifier saturates.
- **Delays** add phase without limit and lower the safe gain further.

## Exercises

1. Can two poles become unstable?
2. Maximum $K$ for four equal poles?
3. Steady-state error of the step with $K = 6$?

### Solutions

```ndsharp
Console.WriteLine("1.  no: their phase only approaches 180 degrees");
Console.WriteLine($"2.  {1/Pow(Cos(PI/4), 4):F0}");
Console.WriteLine($"3.  1/7 = {1.0/7:F3} of the final value");
```

```text
1.  no: their phase only approaches 180 degrees
2.  4
3.  1/7 = 0.143 of the final value
```

## Summary

- Closed-loop poles: $1 + L(s) = 0$.
- Phase $-180°$ with $\lvert L\rvert \ge 1$: instability.

**Next:** [chapter 9.5](../05-the-nyquist-criterion/lesson.m.md): deciding it from a drawing.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
