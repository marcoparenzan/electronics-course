# 15.11 Half bridge and H bridge

**Question.** How do four switches drive a motor forwards and backwards, and what is dead time for?

**You need:** [chapter 13.2](../../13-automatic-control/02-modelling-a-dc-motor/lesson.m.md) and [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** bipolar PWM on a DC motor, and the voltage error caused by dead time.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply | 24 V |
| motor | $R, L, K, J, b$ | 1 Ω, 2 mH, 0.05, 2·10⁻⁴, 10⁻⁴ |
| $f$ | PWM frequency | 20 kHz |
| $t_d$ | dead time | 1 µs |

```ndsharp
Schematic("H bridge",
    "wire 1,6 7,6",
    "text 0.5,6 +V",
    "nmos 2,4.5",
    "nmos 6,4.5 @mirror",
    "nmos 2,1.5",
    "nmos 6,1.5 @mirror",
    "wire 2,5.5 2,6",
    "wire 6,5.5 6,6",
    "wire 2,3.5 2,2.5",
    "wire 6,3.5 6,2.5",
    "box 2,3 6,3 motor",
    "wire 2,0.5 2,0",
    "wire 6,0.5 6,0",
    "wire 2,0 6,0",
    "ground 4,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Each leg is a **half bridge**: its output is $+V$ or 0, never floating on purpose. With diagonal pairs driven alternately (**bipolar PWM**) the motor sees $\pm V$, with average

$$\bar v = (2D - 1)V \tag{1}$$

Both switches of a leg closed would short the supply, so there is a **dead time** $t_d$ with both off. The current then flows in the diodes, which fixes the voltage according to its sign. The average error is

$$\Delta v = -\,\frac{2t_d}{T}\,V\,\mathrm{sign}(i) \tag{2}$$

A distortion that matters near the zero crossings of a sinusoidal current.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double V = 24, R = 1, L = 2e-3, K = 0.05, J = 2e-4, b = 1e-4, T = 50e-6, td = 1e-6;

// averaged over the PWM period, with and without dead time
(double[] T, double[][] X) Run(Func<double, double> duty, double dead)
{
    double[] F(double t, double[] x)
    {
        var applied = (2*duty(t) - 1)*V - dead*2*td/T*V*Tanh(x[0]/0.05);
        return new[] { (applied - R*x[0] - K*x[1])/L, (K*x[0] - b*x[1])/J };
    }
    var sol = Ode(F, 0, 1.2, new double[] { 0, 0 }, rtol: 1e-6, maxStep: 2e-3);
    return (sol.T, sol.Y);
}

double D(double t) => 0.75 - 0.5*(t > 0.6 ? 1 : 0);

var (t, x) = Run(D, 0);
var (t2, x2) = Run(D, 1);
```

```ndsharp
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(t, x[1], Blue, 2, label: "no dead time"); Plot(t2, x2[1], Orange, 2, label: "with dead time"); YLabel("speed (rad/s)"); Title("Forward, then reverse at 0.6 s"); Legend();
Subplot(2, 1, 2); Plot(t, x[0], "#8c8c8c", 2); YLabel("current (A)"); XLabel("time (s)");
ShowFigure();
var speeds = new[] { x[1][Find(t, v => v > 0.55)[0]], x[1][^1] };
Console.WriteLine($"speeds = {Show(speeds)}");
var predicted = 0.5*V*K/(R*b + K*K);
Console.WriteLine($"predicted = {predicted:F4}");
var errorVolts = 2*td/T*V;
Console.WriteLine($"errorVolts = {errorVolts:F4}");
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```text
speeds = [230.6159 -230.6110]
predicted = 230.7692
errorVolts = 0.9600
```

### Current ripple at 20 kHz

```ndsharp
double Ripple(double v) => 2*V*v*(1 - v)*T/L;

var d = Linspace(0, 1, 101);
NewFigure();
Plot(d, d.Map(Ripple), Blue, 2); XLabel("duty cycle"); YLabel("peak-to-peak current (A)"); Title("Ripple is largest at zero average voltage");
ShowFigure();
var worst = d.Map(Ripple).Max();
Console.WriteLine($"worst = {worst:F4}");
```

![Figure 3](lesson.cs_images/cell-009-1.png)

```text
worst = 0.3000
```

## Check

The speeds are those of (1), symmetric in the two directions, and dead time reduces them.

```ndsharp
Check(Abs(speeds[0]/predicted - 1) < 0.01 && Abs(speeds[1]/(-predicted) - 1) < 0.01, "(1)");
Check(Abs(x2[1][^1]) < Abs(x[1][^1]), "(2)");
Check(x[0].Min() < -5, "braking current");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The duty cycle chooses the average voltage, positive or negative; dead time prevents a short circuit at the price of a small voltage error.

## Limits

- **Reversing at full speed** drives a large current and returns energy to the supply, which must be able to take it.
- Unipolar PWM halves the ripple at the same switching frequency.

## Exercises

1. $D$ for zero average voltage?
2. Stall current at $D = 0.75$?
3. Dead-time error at 100 kHz?

### Solutions

```ndsharp
Console.WriteLine("1.  0.5");
Console.WriteLine($"2.  {0.5*V/R:G6} A");
Console.WriteLine($"3.  {2*td*100e3*V:F1} V");
```

```text
1.  0.5
2.  12 A
3.  4.8 V
```

## Summary

- H bridge: $(2D-1)V$; dead time costs $2t_dV/T$.

**Next:** [chapter 15.12](../12-pulse-width-modulation/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
