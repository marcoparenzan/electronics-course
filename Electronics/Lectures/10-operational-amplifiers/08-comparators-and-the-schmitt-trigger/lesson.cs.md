# 10.8 Comparators and the Schmitt trigger

**Question.** A slow, noisy signal crosses a threshold. How do we get one clean edge instead of dozens?

**You need:** [chapter 10.1](../01-the-ideal-op-amp/lesson.m.md). **You get:** positive feedback and hysteresis.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\pm V_{sat}$ | output levels | ±12 V |
| $R_1, R_2$ | divider to the plus input | 1 kΩ, 11 kΩ |
| $\beta = R_1/(R_1+R_2)$ | | 1/12 |

```ndsharp
Schematic("Inverting Schmitt trigger: feedback to the PLUS input",
    "vsource 0,2.5 0,-1 @left v_{in}",
    "wire 0,2.5 2.5,2.5",
    "opamp 4,2",
    "wire 2.5,1.5 2,1.5",
    "wire 2,1.5 2,0.5",
    "resistor 2,0.5 2,-1 @left R_1",
    "resistor 2,0.5 5.5,0.5 R_2",
    "wire 5.5,0.5 5.5,2",
    "wire 5.5,2 6.5,2",
    "wire 0,-1 3,-1");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Without feedback an op-amp is a **comparator**: $v_o = \pm V_{sat}$ according to the sign of $v_+ - v_-$.

Feeding a fraction of the output to the plus input makes the threshold move when the output switches. For the inverting circuit:

$$v_{th} = \pm\beta V_{sat} \tag{1}$$

Rising input switches at $+\beta V_{sat}$, falling at $-\beta V_{sat}$: a **hysteresis** of $2\beta V_{sat}$. Noise smaller than that cannot switch back. Positive feedback also makes the edge fast: once started, it pushes itself on.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Vs = 12, beta = 1.0/12;
var t = Linspace(0, 1, 20000);
Seed(4);
var noise = Randn(t.Length);
var u = t.Map(noise, (x, n) => 3*Sin(2*PI*2*x) + 0.25*n);

double[] Compare(double[] u, double th, double Vs)
{
    var y = Zeros(u.Length);
    var state = Vs;
    for (int k = 0; k < u.Length; k++)
    {
        if (state > 0 && u[k] > th) state = -Vs;
        else if (state < 0 && u[k] < -th) state = Vs;
        y[k] = state;
    }
    return y;
}

var plain = Compare(u, 0, Vs);
var schmitt = Compare(u, beta*Vs, Vs);

int Edges(double[] y) => Diff(y).Count(x => Abs(x) > 0);

Console.WriteLine($"edges: plain comparator {Edges(plain)}, Schmitt trigger {Edges(schmitt)}, expected 4");
```

```text
edges: plain comparator 597, Schmitt trigger 4, expected 4
```

```ndsharp
NewFigure(6.2, 7);
Subplot(3, 1, 1); Plot(t, u, "#8c8c8c"); YLabel("input (V)"); Title("A noisy signal");
Subplot(3, 1, 2); Plot(t, plain, Orange); YLabel("plain");
Subplot(3, 1, 3); Plot(t, schmitt, Blue, 2); YLabel("Schmitt"); XLabel("time (s)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```ndsharp
NewFigure();
Plot(u, schmitt, Blue, style: "o", markerSize: 2);
XLabel("input (V)"); YLabel("output (V)"); Title("The hysteresis loop");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-008-1.png)

## Check

One edge per crossing, and switching only beyond the thresholds.

```ndsharp
Check(Edges(schmitt) == 4, "edges");
Check(Edges(plain) > 20, "chatter");
var steps = Diff(schmitt);
Check(Find(steps, x => x < 0).All(k => u[k + 1] > beta*Vs), "(1) rising");
Check(Find(steps, x => x > 0).All(k => u[k + 1] < -beta*Vs), "(1) falling");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

With hysteresis wider than the noise: the plain comparator chatters, the Schmitt trigger gives exactly one edge per crossing.

## Limits

- **Use a real comparator** for speed: op-amps recover slowly from saturation.
- **Hysteresis shifts the switching instant**: a trade against noise immunity.

## Exercises

1. Thresholds with $\beta = 0.5$?
2. Minimum hysteresis for noise of 0.25 V rms?
3. How to move the centre of the hysteresis?

### Solutions

```ndsharp
Console.WriteLine($"1.  +6 and -6 V\n2.  several standard deviations peak to peak: about {6*0.25:F1} V or more\n3.  connect R1 to a reference voltage instead of ground");
```

```text
1.  +6 and -6 V
2.  several standard deviations peak to peak: about 1.5 V or more
3.  connect R1 to a reference voltage instead of ground
```

## Summary

- Positive feedback: two states and memory.
- Hysteresis $2\beta V_{sat}$.

**Next:** [chapter 10.9](../09-oscillators/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
