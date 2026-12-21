# 10.9 Oscillators

**Question.** An amplifier with no input delivers a sine, or a square wave. How is the frequency set?

**You need:** [chapter 9.4](../../09-feedback-and-stability/04-loop-gain-when-feedback-oscillates/lesson.m.md) and [chapter 10.8](../08-comparators-and-the-schmitt-trigger/lesson.m.md). **You get:** the Wien bridge oscillator and the relaxation oscillator.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R, C$ | Wien network | 10 kΩ, 16 nF |
| $K$ | amplifier gain | about 3 |
| $\beta$ | relaxation: hysteresis fraction | 0.5 |

```ndsharp
Schematic("The Wien network, between the output (left) and the plus input (right)",
    "capacitor 0,3 2,3 C",
    "resistor 2,3 4,3 R",
    "resistor 4,3 4,0 @left R",
    "capacitor 5.5,3 5.5,0 C",
    "wire 4,3 5.5,3",
    "wire 4,0 5.5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

**Wien bridge.** The network passes to the input a fraction $H(s) = \dfrac{sRC}{(sRC)^2 + 3sRC + 1}$ of the output. Closing the loop with gain $K$:

$$(sRC)^2 + (3 - K)\,sRC + 1 = 0 \tag{1}$$

At $K = 3$ the poles are exactly on the axis: a sine at $f_0 = 1/2\pi RC$. Below 3 it dies, above 3 it grows. So the gain is made to **fall with amplitude**: it starts above 3 and settles where it is 3 on average. With $K(v) = 3.2 - 0.2v^2$ and $v = a\sin\omega t$, the gain of the fundamental is $3.2 - 0.15a^2$, so the amplitude is $a = 2/\sqrt3$.

**Relaxation oscillator.** A Schmitt trigger whose input is its own output through an $RC$. The capacitor travels between $\pm\beta V_{sat}$:

$$T = 2RC\,\ln\frac{1+\beta}{1-\beta} \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double R = 1e4, C = 16e-9;
var tau = R*C;
var f0 = 1/(2*PI*tau);
Console.WriteLine($"f0 = {f0:F1} Hz");

// states: v1 = voltage on the series capacitor, v2 = on the parallel one (the plus input)
double K(double v) => 3.2 - 0.2*v*v;                        // gain falls with amplitude

double[] Wien(double t, double[] x)
{
    double v1 = x[0], v2 = x[1];
    var vo = K(v2)*v2;
    var i = (vo - v1 - v2)/1e4;                             // through the series branch
    return new[] { i/16e-9, (i - v2/1e4)/16e-9 };
}

var sol = Ode(Wien, 0, 25e-3, new[] { 0, 1e-3 }, rtol: 1e-8, maxStep: 1e-5);
var t = sol.T;
var vout = sol.Y[1].Map(v => K(v)*v);
NewFigure();
Plot(t.Map(x => 1e3*x), vout, Blue);
XLabel("time (ms)"); YLabel("output (V)"); Title("The oscillation builds up and settles");
ShowFigure();
```

```text
f0 = 994.7 Hz
```

![Figure 2](lesson.cs_images/cell-006-1.png)

```ndsharp
var late = Find(t, x => x > 20e-3);
var up = Find(late.Length - 1, k => vout[late[k]] < 0 && vout[late[k + 1]] >= 0).Map(k => t[late[k]]);
var measured = 1/Diff(up).Average();
Console.WriteLine($"measured = {measured:F4}");
var X = vout.At(late);
var peak = X.Max();
Console.WriteLine($"peak = {peak:F4}");
```

```text
measured = 992.5558
peak = 3.3876
```

### The relaxation oscillator

```ndsharp
double beta = 0.5, Vs = 12, dt = tau/2000;
var N = 30000;
double[] v = Zeros(N), y = Zeros(N);
double state = Vs, vc = 0.0;
var step = 1 - Exp(-dt/tau);
for (int k = 0; k < N; k++)
{
    vc = vc + (state - vc)*step;
    if (state > 0 && vc > beta*state) state = -Vs;
    else if (state < 0 && vc < beta*state) state = Vs;
    v[k] = vc;
    y[k] = state;
}
var tt = Arange(1, N + 1).Map(n => n*dt);
NewFigure();
Plot(tt.Map(x => 1e3*x), y, Orange, label: "output");
Plot(tt.Map(x => 1e3*x), v, Blue, 2, label: "capacitor");
XLabel("time (ms)"); YLabel("V"); Legend(); Title("Square wave and exponential ramps");
ShowFigure();
var flips = Find(Diff(y), x => x > 0);
var T = Diff(tt.At(flips)).Average();
Console.WriteLine($"T = {T:0.0000e+00}");
```

![Figure 3](lesson.cs_images/cell-009-1.png)

```text
T = 3.5168e-04
```

## Check

Frequency of the Wien oscillator against $f_0$; period of the relaxation oscillator against (2); amplitude where the average gain is 3.

```ndsharp
Check(Abs(measured/f0 - 1) < 0.01, "Wien frequency");
Check(Abs(sol.Y[1].At(late).Max()/(2/Sqrt(3)) - 1) < 0.05, "amplitude");
Check(Abs(T/(2*tau*Log((1+beta)/(1-beta))) - 1) < 0.01, "(2)");
Check(Roots(tau*tau, 0, 1).Max(z => z.Magnitude*tau) - 1 < 1e-9, "(1)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

By the network: $1/2\pi RC$ for the sine, $RC$ and the thresholds for the square wave.

## Limits

- **Amplitude control** distorts a little: a slow control (lamp, FET) is cleaner.
- **RC oscillators drift**; crystals are used for accuracy.

## Exercises

1. $RC$ product for 1 kHz?
2. What happens with $K = 2.9$?
3. Relaxation period with $\beta = 0.5$ in units of $RC$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e6/(2*PI*1e3):F0} us");
Console.WriteLine("2.  the poles move left: the oscillation dies");
Console.WriteLine($"3.  {2*Log(3):F3} RC");
```

```text
1.  159 us
2.  the poles move left: the oscillation dies
3.  2.197 RC
```

## Summary

- Sine: poles on the axis, gain controlled.
- Square: a capacitor between two thresholds.

**End of part 10.** Part 11 is active filters.

**Next:** part 11, active filters.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
