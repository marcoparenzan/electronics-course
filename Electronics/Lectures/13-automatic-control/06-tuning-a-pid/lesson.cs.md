# 13.6 Tuning a PID

**Question.** How do we find the gains, and what happens when the actuator saturates?

**You need:** [chapter 13.5](../05-the-pid-controller/lesson.m.md). **You get:** Ziegler-Nichols, its limits, windup and anti-windup.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s+1)^3$ |
| $K_u, T_u$ | ultimate gain and period | computed |
| $u_{max}$ | actuator limit | ±1.5 |

```ndsharp
Schematic("PID with a limited actuator",
    "terminal 0,2 @left r",
    "box 0,2 2,2 r-y",
    "box 2,2 4,2 PID+sat",
    "box 4,2 6,2 G(s)",
    "wire 6,2 8,2",
    "terminal 8,2 @right y",
    "wire 7,2 7,0.5",
    "wire 7,0.5 1,0.5",
    "wire 1,0.5 1,1.62");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

**Ziegler-Nichols, closed-loop method.** Raise a pure proportional gain until the loop oscillates steadily: that gain is $K_u$, the period $T_u$. Then

$$K_p = 0.6K_u, \quad T_i = T_u/2, \quad T_d = T_u/8, \qquad K_i = K_p/T_i,\ K_d = K_pT_d \tag{1}$$

For $1/(s+1)^3$ the denominator $(s+1)^3 + K$ has roots on the axis when $K_u = 8$, $\omega_u = \sqrt3$.

**Windup.** While $u$ is clipped the integral keeps growing and must later be paid back with a large overshoot. **Clamping**: stop integrating when the output is saturated and the error would push further.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string Z(Complex z) => $"{z.Real:F4}{z.Imaginary:+0.0000;-0.0000}j";
double Ku = 8, Tu = 2*PI/Sqrt(3);
Console.WriteLine($"Tu = {Tu:F4}");
var poles_at_Ku = Roots(1, 3, 3, 1 + Ku);
Console.WriteLine($"poles_at_Ku = [{string.Join(" ", poles_at_Ku.Select(Z))}]");
var Kp = 0.6*Ku;
var Ki = Kp/(Tu/2);
var Kd = Kp*Tu/8;
Console.WriteLine($"Kp = {Kp:F2}  Ki = {Ki:F2}  Kd = {Kd:F2}");
```

```text
Tu = 3.6276
poles_at_Ku = [-3.0000+0.0000j 0.0000+1.7321j 0.0000-1.7321j]
Kp = 4.80  Ki = 2.65  Kd = 2.18
```

```ndsharp
// three lags in series; derivative on the measurement
(double[] T, double[] Y, double[] U) Simulate(double kp, double ki, double kd, double umax, bool clamp, double r)
{
    var dt = 0.002;
    var time = Arange(15001).Map(k => k*dt);
    double x1 = 0, x2 = 0, x3 = 0, I = 0, N = 20, f = 0;
    double[] y = Zeros(time.Length), u = Zeros(time.Length);
    for (int k = 0; k < time.Length; k++)
    {
        y[k] = x3;
        var D = N*(kd*x3 - f);
        f = f + dt*D;
        var e = r - x3;
        var v = kp*e + I - D;
        var uk = Max(-umax, Min(umax, v));
        u[k] = uk;
        if (!(clamp && uk != v && e*v > 0))
            I = I + ki*e*dt;
        (x1, x2, x3) = (x1 + dt*(uk - x1), x2 + dt*(x1 - x2), x3 + dt*(x2 - x3));
    }
    return (time, y, u);
}

var (t, y1, _) = Simulate(Kp, Ki, Kd, 1e9, false, 1);
var (_, y2, u2) = Simulate(Kp, Ki, Kd, 1.5, false, 1);
var (_, y3, u3) = Simulate(Kp, Ki, Kd, 1.5, true, 1);
```

```ndsharp
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(t, y1, "#8c8c8c", label: "no limit"); Plot(t, y2, Orange, 2, label: "windup"); Plot(t, y3, Blue, 2, label: "clamping");
YLabel("output"); Title("Windup and anti-windup"); Legend();
Subplot(2, 1, 2); Plot(t, u2, Orange, 2); Plot(t, u3, Blue, 2); YLabel("actuator"); XLabel("time (s)");
ShowFigure();
var overshoot = new[] { y1, y2, y3 }.Map(y => 100*(y.Max() - 1));
Console.WriteLine($"overshoot = {Show(overshoot)}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
overshoot = [52.4351 43.7519 1.6567]
```

## Check

At $K_u$ two poles are at $\pm j\sqrt3$; Ziegler-Nichols gives a large overshoot; clamping reduces the one caused by saturation.

```ndsharp
Check(poles_at_Ku.Min(p => Complex.Abs(p - Complex.ImaginaryOne*Sqrt(3))) < 1e-9, "Ku");
Check(overshoot[0] > 25, "ZN is aggressive");
Check(overshoot[2] < overshoot[1] - 5, "anti-windup");
Check(Abs(y3[^1] - 1) < 0.01, "no error");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Ziegler-Nichols gives a starting point, not a final tuning: expect a large overshoot and reduce. With a limited actuator add anti-windup, always.

## Limits

- **Making a real plant oscillate** may be unacceptable; relay methods or a model are alternatives.
- The simulation uses Euler steps small compared with the plant.

## Exercises

1. ZN proportional-only gain?
2. Integral time here?
3. Why derivative on the measurement?

### Solutions

```ndsharp
Console.WriteLine($"1.  {0.5*Ku:F1}");
Console.WriteLine($"2.  {Tu/2:F2} s");
Console.WriteLine("3.  a step of the reference would otherwise give an impulse at the actuator");
```

```text
1.  4.0
2.  1.81 s
3.  a step of the reference would otherwise give an impulse at the actuator
```

## Summary

- $K_u$, $T_u$, table (1), then refine.
- Saturation and integrators do not mix without care.

**Next:** [chapter 13.7](../07-lead-and-lag-design/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
