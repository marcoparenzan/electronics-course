# 12.8 The clock

**Question.** A chip needs a steady square wave to pace it. What must that wave guarantee, and what does a square wave do to the rest of the circuit?

**You need:** [chapter 12.4](../04-latches-and-flip-flops/lesson.m.md), [chapter 12.5](../05-counters-and-state-machines/lesson.m.md) and [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md). **You get:** period, frequency and duty cycle, the speed limit set by the delays between two flip-flops, and the spectrum of a square wave with real edges.

## The circuit

Two flip-flops with logic between them, paced by one clock.

| Symbol | Meaning | Value |
|---|---|---|
| $T,\ f$ | period, frequency | $f = 1/T$ |
| $D$ | duty cycle, the fraction of the period spent high | |
| $t_{cq}$ | clock to output delay of a flip-flop | 20 ns |
| $t_{logic}$ | delay of the logic between the two flip-flops | 25 ns |
| $t_{su}$ | setup time (chapter 12.4) | 15 ns |
| $t_{skew}$ | the clock reaches the two flip-flops at slightly different times | 2 ns |
| $t_w$ | shortest high or low pulse the flip-flop accepts | 12 ns |
| $t_r$ | rise and fall time of the clock | |

The delays are of the order of size of a slow CMOS family. They are chosen for this lesson and are not those of a datasheet.

```ndsharp
Schematic("Data leaves A at one clock edge and must reach B before the next",
    "terminal -1,3 @left D",
    "wire -1,3 0,3",
    "box 0,3 2,3 flip-flop A",
    "wire 2,3 4,3",
    "box 4,3 6,3 logic",
    "wire 6,3 8,3",
    "box 8,3 10,3 flip-flop B",
    "wire 10,3 11,3",
    "terminal 11,3 @right Q",
    "terminal 0,0.5 @left clock",
    "wire 0,0.5 1,0.5",
    "wire 1,0.5 9,0.5",
    "wire 1,0.5 1,2.6",
    "wire 9,0.5 9,2.6");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

A clock is a periodic square wave. Its three numbers are

$$f = \frac{1}{T}, \qquad D = \frac{t_{high}}{T} \tag{1}$$

**Speed limit.** Data leaves flip-flop A at one edge, crosses the logic and must be stable at B one setup time before the next edge. The period must hold the whole trip:

$$T \;\ge\; t_{cq} + t_{logic} + t_{su} + t_{skew} \tag{2}$$

**Pulse width.** A flip-flop also needs the clock to stay high, and to stay low, for at least $t_w$:

$$\min(D,\,1-D)\;T \;\ge\; t_w \tag{3}$$

**Spectrum.** A square wave of amplitude $A$ and duty cycle $D$ is the sum of its average and of harmonics of the clock frequency:

$$v(t) = AD + \sum_{k\ge 1}\frac{2A}{\pi k}\,\sin(\pi k D)\,\cos(2\pi k f t) \tag{4}$$

At $D = 1/2$ the even harmonics vanish, because $\sin(\pi k/2) = 0$ for even $k$. A real edge takes a time $t_r$. A rise and a fall of that duration multiply the $k$-th harmonic by a second sinc:

$$c_k = 2AD\;\mathrm{sinc}(kD)\;\mathrm{sinc}\!\left(\frac{k\,t_r}{T}\right), \qquad \mathrm{sinc}(x) = \frac{\sin\pi x}{\pi x} \tag{5}$$

Up to about $k \approx T/(\pi t_r)$ the harmonics fall as $1/k$; above it, as $1/k^2$. A slower edge puts less energy at high frequency, and so does less harm to the neighbours of the clock wire.

## Compute

The delays first: the limit (2), and the duty cycles that (3) allows at four clock frequencies.

```ndsharp
double tcq = 20e-9, tlogic = 25e-9, tsu = 15e-9, tskew = 2e-9, tw = 12e-9;
var Tmin = tcq + tlogic + tsu + tskew;
var fmax = 1/Tmin;
Console.WriteLine($"fmax = {fmax:G5}");
var f = new[] { 1e6, 10e6, 16e6, 40e6 };
var T = f.Map(x => 1/x);
var slack_ns = T.Map(x => 1e9*(x - Tmin));
Console.WriteLine("slack_ns = " + Show(slack_ns, "F2"));
var Dmin = T.Map(x => tw/x);
Console.WriteLine("allowed duty cycle, lowest = " + Show(Dmin, "F3") + "  highest = " + Show(Dmin.Map(x => 1 - x), "F3"));
```

```text
fmax = 1.6129E+07
slack_ns = [938.00 38.00 0.50 -37.00]
allowed duty cycle, lowest = [0.012 0.120 0.192 0.480]  highest = [0.988 0.880 0.808 0.520]
```

Now the spectrum, from the samples of one period. The Fourier transform of those samples gives the harmonics directly, and (4) predicts them.

### Two duty cycles

```ndsharp
int N = 4096;
var k = Arange(1, 13);
double[] Harm(double[] x) => Abs(Spectrum(x)).Map(v => v*2/x.Length);
double[] Square(double D) => Arange(N).Map(i => (i/N) % 1 < D ? 1.0 : 0.0);
double[] Analytic(double D) => k.Map(v => 2*Abs(Sin(PI*v*D))/(PI*v));
var H50 = Harm(Square(0.5));
var H25 = Harm(Square(0.25));
var h50 = H50[1..13];
var h25 = H25[1..13];
var a50 = Analytic(0.5);
var a25 = Analytic(0.25);
for (int i = 0; i < 12; i++)
    Console.WriteLine($"{k[i],3:F0}  {h50[i]:F5}  {a50[i]:F5}  {h25[i]:F5}  {a25[i]:F5}");
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Stem(k, h50, Blue); YLabel("amplitude"); Title("Duty cycle 50 %: only the odd harmonics");
Subplot(2, 1, 2); Stem(k, h25, Blue); YLabel("amplitude"); XLabel("harmonic number"); Title("Duty cycle 25 %: the even ones appear, but not every fourth");
ShowFigure();
```

```text
  1  0.63662  0.63662  0.45016  0.45016
  2  0.00000  0.00000  0.31831  0.31831
  3  0.21221  0.21221  0.15005  0.15005
  4  0.00000  0.00000  0.00000  0.00000
  5  0.12732  0.12732  0.09003  0.09003
  6  0.00000  0.00000  0.10610  0.10610
  7  0.09095  0.09095  0.06431  0.06431
  8  0.00000  0.00000  0.00000  0.00000
  9  0.07074  0.07074  0.05002  0.05002
 10  0.00000  0.00000  0.06366  0.06366
 11  0.05788  0.05787  0.04092  0.04092
 12  0.00000  0.00000  0.00000  0.00000
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### An edge that takes time

A clock with edges of $0.02\,T$, $0.1\,T$ and $0.2\,T$. The edge is a ramp, so the wave is a trapezoid. The odd harmonics follow (5); the amplitudes are in dB, with a floor at $-120$ dB where a harmonic vanishes.

```ndsharp
var kk = Arange(1, 100, 2);
var t = Arange(N).Map(i => i/N);
double Edge(double u, double tr) => Min(Max((u + tr/2)/tr, 0), 1);
double[] Trap(double D, double tr) => t.Map(x => Edge(x - 0.25, tr) - Edge(x - 0.25 - D, tr));
double Sinc(double x) => Sin(PI*x)/(PI*x);
var tr = new[] { 0.02, 0.1, 0.2 };
var H = new double[3][];
var err = new double[3];
for (int m = 0; m < 3; m++)
{
    H[m] = Harm(Trap(0.5, tr[m])).At(kk.Map(v => (int)v));
    var c = kk.Map(v => 2*0.5*Abs(Sinc(v*0.5)*Sinc(v*tr[m])));
    err[m] = Abs(H[m].Map(c, (a, b) => a - b)).Max();
}
var ideal = kk.Map(v => 2/(PI*v));
Console.WriteLine("errors = " + Show(err, "G4"));
NewFigure();
Semilogx(kk, ideal.Map(v => 20*Log10(v)), "#8c8c8c", 2, label: "ideal edge");
Semilogx(kk, H[0].Map(v => 20*Log10(Max(v, 1e-6))), Blue, 2, label: "edge 0.02 T");
Semilogx(kk, H[1].Map(v => 20*Log10(Max(v, 1e-6))), Orange, 2, label: "edge 0.1 T");
Semilogx(kk, H[2].Map(v => 20*Log10(Max(v, 1e-6))), "#000000", 1.5, label: "edge 0.2 T");
XLabel("harmonic number"); YLabel("amplitude (dB)"); Title("Slower edges remove the high harmonics");
Legend();
ShowFigure();
```

```text
errors = [1.53E-06 1.934E-08 8.412E-08]
```

![Figure 3](lesson.cs_images/cell-009-1.png)

## Check

The sampled spectrum agrees with (4), the even harmonics vanish at 50 %, the trapezoid agrees with (5), and (2) and (3) fix the working range.

```ndsharp
Check(Abs(h50.Map(a50, (a, b) => a - b)).Max() < 1e-3, "(4), 50 %");
Check(Abs(h25.Map(a25, (a, b) => a - b)).Max() < 1e-3, "(4), 25 %");
Check(Enumerable.Range(1, 6).Max(i => H50[2*i]) < 1e-9, "even harmonics");
Check(err.Max() < 2e-3, "(5)");
Check(slack_ns[0] > 0 && slack_ns[1] > 0 && slack_ns[2] > 0 && slack_ns[3] < 0, "(2)");
Check(Abs(fmax - 1/62e-9) < 1, "fmax");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The clock has to be periodic, with high and low pulses that are long enough, and slow enough that data crosses the logic between two edges: with these delays at most 16 MHz. A square wave is a comb of odd harmonics, and the edges decide how far the comb extends.

## Limits

- **Skew** is a single number here. In a real board it depends on the wires and differs from pair to pair.
- The clock is **ideal in time**: no jitter, no drift. Chapter 12.12 gives it both.
- Delays depend on supply voltage, temperature and the individual chip; a design uses the worst case, not the typical one.
- The trapezoid has equal rise and fall; real edges are different and not straight.

## Exercises

1. At 10 MHz the duty cycle is 10 %. Does (3) hold?
2. What is the amplitude of the third harmonic relative to the fundamental at $D = 1/2$?
3. The clock has an edge of 5 ns at 10 MHz. Above which harmonic number does the spectrum fall as $1/k^2$?

### Solutions

```ndsharp
Console.WriteLine($"1.  the high pulse is {0.1*1e9/10e6:F0} ns against {1e9*tw:F0} ns needed: it is too short");
Console.WriteLine($"2.  {h50[2]/h50[0]:F3}, which is 1/3");
Console.WriteLine($"3.  above k = T/(pi tr) = {1/10e6/(PI*5e-9):F1}");
```

```text
1.  the high pulse is 10 ns against 12 ns needed: it is too short
2.  0.333, which is 1/3
3.  above k = T/(pi tr) = 6.4
```

## Summary

- A clock is a period, a duty cycle and an edge; the delays between flip-flops set the shortest period, the setup of the flip-flop the shortest pulse.
- A square wave at 50 % has only odd harmonics, falling as $1/k$; the edge time sets where they start to fall faster.

**Next:** [chapter 12.9](../09-inside-the-555/lesson.m.md).
