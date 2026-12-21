# 3.10 Fourier: every periodic signal is a sum of sines

**Question.** A square wave of 1 kHz goes through a RC low-pass with corner at 2 kHz. What comes out?

**You need:** [chapter 3.4](../04-ac-analysis/lesson.m.md), [chapter 3.2](../02-eulers-formula-and-phasors/lesson.m.md) and [chapter 2.7](../../02-circuits-with-memory/07-companion-models/lesson.m.md). **You get:** the Fourier series, the line spectrum, and a second way to solve a circuit driven by any periodic source.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $T$ | period | 1 ms |
| $f_1 = 1/T$ | fundamental frequency | 1 kHz |
| $b_n$ | amplitude of the $n$-th harmonic | |
| $R, C$ | the filter | 1 kΩ, 80 nF |

```ndsharp
Schematic("A square wave into a low-pass",
    "vsource 0,3 0,0 @left square",
    "resistor 0,3 3,3 R",
    "capacitor 3,3 3,0 C",
    "wire 3,0 0,0",
    "voltage 4.5,2.6 4.5,0.4 v_{out}");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### The series

A periodic signal of period $T$ with angular frequency $\omega_1 = 2\pi/T$ can be written as

$$x(t) = a_0 + \sum_{n=1}^{\infty} \big[a_n\cos n\omega_1 t + b_n \sin n\omega_1 t\big] \tag{1}$$

### Finding the coefficients

Over a whole period, sines and cosines of different $n$ are **orthogonal**: the average of their product is zero. Multiply (1) by $\sin m\omega_1 t$ and average; only one term survives:

$$a_n = \frac{2}{T}\int_0^T x\cos n\omega_1 t\,dt, \qquad b_n = \frac2T\int_0^T x\sin n\omega_1 t\,dt \tag{2}$$

### The square wave

Value $+1$ for half a period, $-1$ for the other. The integrals give $a_n = 0$ and

$$b_n = \frac{4}{\pi n}\ \text{ for odd } n, \qquad 0 \text{ for even } n \tag{3}$$

### Through the circuit

Linearity (chapter 1.6): filter each harmonic separately, with $H(j n\omega_1) = 1/(1 + j n\omega_1 RC)$, then add them.

$$y(t) = \sum_n b_n\,\lvert H_n\rvert\,\sin(n\omega_1 t + \arg H_n) \tag{4}$$

## Compute

### Building a square wave

```ndsharp
var T = 1e-3;
var w1 = 2 * PI / T;
var t = Linspace(0, 2 * T, 2001);

double[] SquareSum(double[] t, double w1, int N)
{
    var y = Zeros(t.Length);
    for (int n = 1; n <= N; n += 2)
        y = y.Map(t, (a, x) => a + 4 / (PI * n) * Sin(n * w1 * x));         // (3)
    return y;
}

var square = t.Map(x => (double)Sign(Sin(w1 * x)));
var ms = t.Map(x => 1000 * x);
NewFigure(6.2, 6.2);
Subplot(2, 1, 1);
Plot(ms, square, Black, style: ":", label: "square");
Plot(ms, SquareSum(t, w1, 1), Orange, label: "up to n=1");
Plot(ms, SquareSum(t, w1, 5), Blue, label: "n=5");
Plot(ms, SquareSum(t, w1, 49), Black, 1, label: "n=49");
Legend(); YLim(-1.5, 1.9); Title("Adding odd harmonics");
Subplot(2, 1, 2);
var harmonics = Arange(1, 16);
var b = harmonics.Map(n => n % 2 * 4 / (PI * n));
Stem(harmonics, b);
XLabel("harmonic number"); YLabel("amplitude"); Title("Line spectrum");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-005-1.png)

The bumps next to the jumps do not disappear with more terms: they get narrower. This is Gibbs' phenomenon, about 9% of the jump.

### Through the filter

```ndsharp
var j = Complex.ImaginaryOne;
double R = 1e3, C = 80e-9;
int N = 199;
var y = Zeros(t.Length);
for (int n = 1; n <= N; n += 2)
{
    var H = 1 / (1 + j * n * w1 * R * C);
    y = y.Map(t, (a, x) => a + 4 / (PI * n) * H.Magnitude * Sin(n * w1 * x + H.Phase));     // (4)
}
```

## Check

**First:** the coefficients (2) computed numerically against (3). **Second:** the filtered signal against simulator v2, which knows nothing of Fourier. The simulation is taken after the transient has died. **Third:** Parseval: the mean square of the wave equals the sum of $b_n^2/2$.

```ndsharp
var tk = Linspace(0, T, 200001);
for (int n = 1; n < 6; n++)
{
    var bn = 2 / T * Trapz(tk.Map(x => Sign(Sin(w1 * x)) * Sin(n * w1 * x)), tk);
    Check(Abs(bn - (n % 2) * 4 / (PI * n)) < 1e-4, "coefficients");
}

var sim = CircuitTran(new[] { "V1 a 0 pulse(-1,1,0,0.5m,1m)", "R1 a b 1k", "C1 b 0 80n" }, 1e-6, 10e-3);
var vout = sim.NodeVoltages["b"];
var last = Find(sim.Time, x => x >= 8e-3);
var expect = Interp(sim.Time.At(last).Map(x => x % T), t, y);
var middle = Find(last.Length, k => Abs(sim.Time[last[k]] % (T / 2) - T / 4) < 0.15e-3);
var err = middle.Map(k => Abs(vout[last[k]] - expect[k])).Max();
Console.WriteLine($"err = {err:G5}");
Check(err < 0.02, "simulation");

var odd = Arange(1, 100002, 2);
Check(Abs(odd.Sum(n => Pow(4 / (PI * n), 2) / 2) - 1) < 1e-5, "Parseval");
Console.WriteLine("all checks passed");
```

```text
err = 0.0035878
all checks passed
```

```ndsharp
NewFigure();
Plot(ms, square, Black, style: ":", label: "input");
Plot(ms, y, Blue, 2, label: "Fourier, steady state");
var start = Find(sim.Time, x => x <= 2e-3);
Plot(sim.Time.At(start).Map(x => 1000 * x), vout.At(start), Orange, label: "simulation from rest");
Legend();
XLabel("time (ms)"); YLabel("voltage (V)"); Title("The same output, two ways");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-010-1.png)

The two curves differ only at the start: the simulation begins with an empty capacitor, the series describes the steady state.

### Answer

A rounded square wave: each edge becomes an exponential with time constant 80 µs, short against the half period of 500 µs. The third harmonic is reduced to 55% and shifted, the higher ones more.

## Limits

- **Only periodic signals.** Others need the Fourier transform (chapter 4.2 and 14.2).
- **Only linear circuits** allow the harmonics to be treated one by one.
- **Real edges are not instantaneous**, so real high harmonics are smaller.
- **Truncating the series leaves Gibbs' bumps.**

## Exercises

1. The average of a signal that is 5 V for 30% of the period and 0 V otherwise?
2. What fraction of the power of the square wave is in the fundamental?
3. What is $\lvert H\rvert$ at the fifth harmonic in our filter?

### Solutions

```ndsharp
Console.WriteLine($"1.  {0.3*5:F2} V");
Console.WriteLine($"2.  {100*Pow(4/PI, 2)/2:F1}%");
Console.WriteLine($"3.  {(1/(1 + Complex.ImaginaryOne*5*2*PI*1000*1e3*80e-9)).Magnitude:F3}");
```

```text
1.  1.50 V
2.  81.1%
3.  0.370
```

## Summary

- A periodic signal is a sum of sines at multiples of $f_1$.
- Coefficients come from averages of products.
- In a linear circuit each harmonic goes its own way.

**End of part 3.** Part 4 asks the same circuit about every complex frequency, and finds its poles and zeros.

**Further reading** (not consulted while writing this lesson). Standard Fourier analysis; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2.
