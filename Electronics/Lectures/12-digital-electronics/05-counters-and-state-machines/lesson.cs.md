# 12.5 Counters and state machines

**Question.** How does a chip produce an adjustable average voltage with only two output levels?

**You need:** [chapter 12.4](../04-latches-and-flip-flops/lesson.m.md) and [chapter 4.1](../../04-poles-zeros-and-frequency-response/01-complex-frequency-s/lesson.m.md). **You get:** state tables, a counter and a comparator as a PWM generator, its filtered output.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | counter bits | 6 |
| $f_{clk}$ | clock | 1 MHz |
| $V$ | output high level | 3.3 V |
| $R, C$ | output filter | 10 kΩ, 100 nF |

```ndsharp
Schematic("Digital PWM",
    "box 1,2 3,2 counter",
    "box 4,2 7,2 x<D",
    "wire 3,2 4,2",
    "terminal 3.5,0.5 @right clock",
    "wire 3.5,0.5 1.5,0.5",
    "wire 1.5,0.5 1.5,1.6",
    "terminal 5.5,4 @above D",
    "wire 5.5,4 5.5,2.4",
    "resistor 7,2 9,2 R",
    "capacitor 9,2 9,0 C",
    "ground 9,0",
    "terminal 10,2 @right v_o",
    "wire 9,2 10,2");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

A **state machine** is a register plus logic: $x_{k+1} = f(x_k, u_k)$, $y_k = g(x_k)$. A counter is the simplest: $x_{k+1} = (x_k + 1) \bmod 2^N$.

Comparing the count with a number $D$ gives a square wave with **duty cycle** $D/2^N$, at frequency $f_{clk}/2^N$. Its average is

$$\bar v = V\frac{D}{2^N} \tag{1}$$

The low-pass filter keeps the average. For $T \ll RC$ the peak-to-peak ripple is

$$\Delta v \approx V\,\delta(1-\delta)\frac{T}{RC}, \qquad \delta = D/2^N \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
int N = 6;
double fclk = 1e6, V = 3.3, R = 1e4, C = 1e-7;
var levels = 1 << N;
var T = levels/fclk;
var D = 16;
var delta = (double)D/levels;
Console.WriteLine($"delta = {delta:F4}");
var x = 0;
var count = Zeros(3*levels);
var output = Zeros(3*levels);
for (int k = 0; k < output.Length; k++)
{
    count[k] = x;
    output[k] = x < D ? 1 : 0;
    x = (x + 1) % levels;
}
var cycles = Arange(output.Length);
NewFigure(6.2, 4.6);
Subplot(2, 1, 1); Plot(cycles, count, Blue); YLabel("count"); Title("Counter and comparator");
Subplot(2, 1, 2); Plot(cycles, output.Map(v => V*v), Orange, 2); YLabel("output (V)"); XLabel("clock cycles");
ShowFigure();
```

```text
delta = 0.2500
```

![Figure 2](lesson.cs_images/cell-006-1.png)

### Through the filter

```ndsharp
var t = CircuitTran(new[] { $"V1 i 0 pulse(0,3.3,0,{delta*T:G9},{T:G9})", "R1 i o 10k", "C1 o 0 100n" }, 0.25e-6, 12e-3);
var o = t.NodeVoltages["o"];
NewFigure();
Plot(t.Time.Map(v => 1e3*v), o, Blue);
Plot(new double[] { 0, 12 }, new[] { V*delta, V*delta }, Orange, style: "--");
XLabel("time (ms)"); YLabel("V"); Title("The filter recovers the average");
ShowFigure();
var tail = o.At(Find(t.Time, v => v > 12e-3 - 4*T));
var average = tail.Average();
Console.WriteLine($"average = {average:F4}");
var ripple = tail.Max() - tail.Min();
Console.WriteLine($"ripple = {ripple:F4}");
var predicted = V*delta*(1 - delta)*T/(R*C);
Console.WriteLine($"predicted = {predicted:F4}");
```

![Figure 3](lesson.cs_images/cell-008-1.png)

```text
average = 0.8258
ripple = 0.0401
predicted = 0.0396
```

### A three-state machine

```ndsharp
// traffic light: red 3 ticks, green 3, yellow 1
int[] following = { 2, 3, 1 };
int[] length = { 3, 3, 1 };
int state = 1, timer = 0;
var seq = new List<int>();
for (int k = 0; k < 14; k++)
{
    seq.Add(state);
    timer += 1;
    if (timer == length[state - 1]) { state = following[state - 1]; timer = 0; }
}
Console.WriteLine($"seq = [{string.Join(", ", seq)}]");
```

```text
seq = [1, 1, 1, 2, 2, 2, 3, 1, 1, 1, 2, 2, 2, 3]
```

## Check

The average is (1), the ripple (2), and the machine has a period of 7.

```ndsharp
Console.WriteLine($"ripple {ripple:G6} predicted {predicted:G6} average {average:G6}");
Check(output.Average() == delta, "duty");
Check(Abs(average/(V*delta) - 1) < 0.01, "(1)");
Check(Abs(ripple/predicted - 1) < 0.05, "(2)");
Check(seq.Take(7).SequenceEqual(seq.Skip(7).Take(7)), "period");
Console.WriteLine("all checks passed");
```

```text
ripple 0.0401488 predicted 0.0396 average 0.825797
all checks passed
```

### Answer

By switching quickly and letting a filter average: the duty cycle sets the voltage, in $2^N$ steps.

## Limits

- **Resolution against frequency**: one more bit halves the PWM frequency for the same clock.
- The filter settles with $RC$: a slow output.

## Exercises

1. PWM frequency with 10 bits and 16 MHz?
2. Voltage step of our 6-bit PWM?
3. Duty cycle of worst ripple?

### Solutions

```ndsharp
Console.WriteLine($"1.  {16e6/1024/1e3:F1} kHz");
Console.WriteLine($"2.  {1e3*V/levels:F1} mV");
Console.WriteLine("3.  one half");
```

```text
1.  15.6 kHz
2.  51.6 mV
3.  one half
```

## Summary

- State, next-state logic, output logic.
- Counter + comparator = PWM.

**Next:** [chapter 12.6](../06-digital-to-analogue/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
