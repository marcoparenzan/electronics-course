# 10.7 Speed limits

**Question.** An op-amp with 1 MHz of bandwidth distorts a 50 kHz sine of 10 V. Why?

**You need:** [chapter 9.3](../../09-feedback-and-stability/03-feedback-bandwidth-and-distortion/lesson.m.md) and [chapter 10.4](../04-inside-the-op-amp/lesson.m.md). **You get:** gain-bandwidth product against slew rate, small signals against large.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $GBW$ | | 1 MHz |
| $SR$ | slew rate | 0.5 V/µs |
| $G$ | closed-loop gain | 2 |

## Equations

**Small signals**: a first-order system of bandwidth $GBW/G$:

$$\tau\,\dot v_o + v_o = G v_{in}, \qquad \tau = \frac{G}{2\pi\,GBW} \tag{1}$$

**Large signals**: the output cannot move faster than the slew rate,

$$\dot v_o = \mathrm{clip}\!\left(\frac{G v_{in} - v_o}{\tau},\; -SR,\; SR\right) \tag{2}$$

A sine of amplitude $V_p$ has a largest slope $2\pi f V_p$, so it passes undistorted only up to the **full-power bandwidth**

$$f_{FP} = \frac{SR}{2\pi V_p} \tag{3}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double GBW = 1e6, SR = 0.5e6, G = 2;
var tau = G/(2*PI*GBW);

double[] Rhs(double t, double[] v, Func<double, double> u) => new[] { Max(-SR, Min(SR, (G*u(t) - v[0])/tau)) };

var first = Ode((t, v) => Rhs(t, v, x => 0.05), 0, 3e-6, new[] { 0.0 }, rtol: 1e-7, maxStep: 1e-7);
var second = Ode((t, v) => Rhs(t, v, x => 5), 0, 30e-6, new[] { 0.0 }, rtol: 1e-7, maxStep: 1e-7);
var t1 = first.T;
var s = first.Y[0];
var t2 = second.T;
var l = second.Y[0];
NewFigure(6.2, 5.6);
Subplot(2, 1, 1); Plot(t1.Map(x => 1e6*x), s.Map(x => 1e3*x), Blue, 2); YLabel("mV"); Title("Small step: exponential. Large step: a ramp");
Subplot(2, 1, 2); Plot(t2.Map(x => 1e6*x), l, Orange, 2); YLabel("V"); XLabel("time (us)");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-005-1.png)

```ndsharp
double Vp = 10;
var fFP = SR/(2*PI*Vp);
Console.WriteLine($"full-power bandwidth for 10 V: {fFP/1e3:F1} kHz;  small-signal bandwidth: {GBW/G/1e3:F0} kHz");
double[] fr = { 5e3, 50e3 };
var amp = new List<double>();
NewFigure(6.2, 5.6);
for (int k = 0; k < 2; k++)
{
    var f0 = fr[k];
    var sol = Ode((t, v) => Rhs(t, v, x => 5*Sin(2*PI*f0*x)), 0, 4/f0, new[] { 0.0 }, rtol: 1e-7, maxStep: 0.002/f0);
    var tk = sol.T;
    var v = sol.Y[0];
    Subplot(2, 1, k + 1); Plot(tk.Map(x => 1e6*x), v, Blue, 2);
    Plot(tk.Map(x => 1e6*x), tk.Map(x => 10*Sin(2*PI*f0*x)), "#8c8c8c", style: ":"); YLabel($"{f0/1e3:G6} kHz (V)");
    var late = v.At(Find(tk, x => x > 3/f0));
    amp.Add((late.Max() - late.Min())/2);
}
XLabel("time (us)");
ShowFigure();
Console.WriteLine($"amp = [{amp[0]:F4} {amp[1]:F4}]");
```

```text
full-power bandwidth for 10 V: 8.0 kHz;  small-signal bandwidth: 500 kHz
```

![Figure 2](lesson.cs_images/cell-006-1.png)

```text
amp = [9.9995 2.5206]
```

## Check

The small step follows the exponential of (1); the large one the slope $SR$; the 50 kHz output is a triangle of amplitude $SR/4f$.

```ndsharp
Check(Abs(s.Map(t1, (v, x) => v - 0.1*(1 - Exp(-x/tau)))).Max() < 1e-4, "(1)");
var ka = Find(l, x => x > 2)[0];
var m = Find(l, x => x > 6)[0];
Check(Abs((l[m] - l[ka])/(t2[m] - t2[ka])/SR - 1) < 0.01, "slew");
Check(Abs(amp[1]/(SR/(4*50e3)) - 1) < 0.03, "triangle");
Check(amp[0] > 9.9, "5 kHz passes");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Because 50 kHz at 10 V needs 3 V/µs and the amplifier has 0.5: bandwidth is a small-signal figure.

## Limits

- **The clip model is simple**: real slewing may differ for rising and falling edges.
- **Settling time** to 0.01% depends on the whole response.

## Exercises

1. SR needed for 10 V at 20 kHz?
2. Rise time of a small step, 10% to 90%?
3. Below what step height is the response purely exponential?

### Solutions

```ndsharp
Console.WriteLine($"1.  {2*PI*20e3*10/1e6:F2} V/us");
Console.WriteLine($"2.  {1e6*2.2*tau:F2} us");
Console.WriteLine($"3.  about SR tau = {SR*tau:F2} V at the output");
```

```text
1.  1.26 V/us
2.  0.70 us
3.  about SR tau = 0.16 V at the output
```

## Summary

- Small signals: $GBW/G$. Large: $SR/2\pi V_p$.

**Next:** [chapter 10.8](../08-comparators-and-the-schmitt-trigger/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
