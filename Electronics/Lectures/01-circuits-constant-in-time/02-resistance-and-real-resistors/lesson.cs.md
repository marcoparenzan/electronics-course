# 1.2 Resistance and real resistors

**Question.** A sensor needs 2 mA, within 5%, from a 5 V supply. Which resistor do we buy, and how many boards out of a thousand will work?

**You need:** [chapter 1.1](../01-charge-current-voltage-power/lesson.m.md) (current, voltage, power, signs). **You get:** Ohm's law, the values that exist in shops, and a way to compute with parts that are never exact.

## The circuit

| Symbol | Meaning | Unit |
|---|---|---|
| $V$ | supply voltage | volt, V |
| $R$ | resistance | ohm, Ω = V/A |
| $G$ | conductance, $1/R$ | siemens, S = A/V |
| $\rho$ | resistivity of a material | Ω m |
| $\ell,\ A$ | length and section of a wire | m, m² |
| $a,\ b$ | relative tolerance of the supply and of the resistor | none |

The current enters the resistor at its $+$ mark: the passive sign convention of chapter 1.1.

```ndsharp
Schematic("One supply, one resistor",
    "vsource 0,3 0,0 @left V",
    "current 0,3 4,3 i",
    "resistor 4,3 4,0 @left R",
    "wire 4,0 0,0",
    "voltage 5,2.6 5,0.4 v");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Why current follows voltage

Chapter 1.1 found the current carried by $N$ free electrons per cubic metre that drift at the speed $u$ in a wire of section $A$:

$$i = N e A\,u \tag{1}$$

What sets $u$? The voltage pushes the electrons, and the atoms of the metal keep stopping them. In most materials the average speed is proportional to the voltage per metre. The constant $\mu$ is called mobility:

$$u = \mu\,\frac{v}{\ell} \tag{2}$$

Put (2) in (1):

$$i = \frac{N e \mu A}{\ell}\,v$$

Everything in front of $v$ is fixed by the material and the shape. Its inverse is the **resistance**:

$$v = R\,i, \qquad R = \rho\,\frac{\ell}{A}, \qquad \rho = \frac{1}{N e \mu} \tag{3}$$

This is **Ohm's law**. A longer wire resists more, a thicker one less.

### A resistor always absorbs

From chapter 1.1, $p = v\,i$. Replace $v$, or $i$, with (3):

$$p = R\,i^2 = \frac{v^2}{R} \tag{4}$$

A square is never negative. With the passive convention this means that a resistor always absorbs power, whichever way the current flows. The energy becomes heat.

## Compute

### The wires of chapter 1.1

There we called the wires ideal. With (3) we can check: copper, section 1.5 mm², 5 m to the lamp and 5 m back, carrying 1.75 A.

```ndsharp
var rho = 1.68e-8;              // resistivity of copper at 20 C, ohm m
var A = 1.5e-6;                 // m^2
double length = 2 * 5;          // there and back, m
var i = 1.75;                   // A

var Rw = rho * length / A;      // (3)
Console.WriteLine($"wire: {Rw:F3} ohm, loses {Rw*i:F2} V and {Rw*i*i:F2} W");
```

```text
wire: 0.112 ohm, loses 0.20 V and 0.34 W
```

About 0.2 V out of 12: "ideal" was a fair approximation, not the truth.

### The resistor we would like

From (3), $R = V/i$.

```ndsharp
double V = 5, target = 2e-3;
var R = V / target;             // ohm
var p = V*V / R;                // (4), watt
Console.WriteLine($"R = {R:G6} ohm, p = {p:G6} W");
```

```text
R = 2500 ohm, p = 0.01 W
```

A 2500 Ω resistor that can stand 10 mW. Power is no problem: even the small ones stand 100 mW or more. But nobody sells 2500 Ω.

### The values that exist

A factory cannot make every value. It makes a few per decade, spaced by a constant **ratio**, because what matters is the relative error. With $n$ values per decade:

$$R_k = 10^{\,k/n}, \qquad k = 0, 1, \dots, n-1 \tag{5}$$

How many are needed? A part marked $R$ with tolerance $b$ lies between $R(1-b)$ and $R(1+b)$. There are no gaps if the top of each interval touches the bottom of the next. With $r = 10^{1/n}$ as the ratio between neighbours:

$$R(1+b) = r\,R(1-b) \quad\Rightarrow\quad b = \frac{r-1}{r+1} \tag{6}$$

```ndsharp
foreach (var n in new[] { 12, 24, 96 })
{
    var r = Pow(10, 1.0 / n);
    Console.WriteLine($"E{n,-3} ratio {r:F4}   tolerance without gaps {100*(r-1)/(r+1):F1}%");
}
```

```text
E12  ratio 1.2115   tolerance without gaps 9.6%
E24  ratio 1.1007   tolerance without gaps 4.8%
E96  ratio 1.0243   tolerance without gaps 1.2%
```

So the series E12, E24 and E96 were born with 10%, 5% and 1% parts. The E96 values are (5) rounded to three digits. The E12 and E24 values are older and follow (5) only roughly, so we list them.

The closest value is the one with the smallest **ratio** to the target, that is the smallest distance between logarithms.

```ndsharp
var E12 = new double[] { 10, 12, 15, 18, 22, 27, 33, 39, 47, 56, 68, 82 }.Map(x => x / 10);
var E24 = new double[] { 10, 11, 12, 13, 15, 16, 18, 20, 22, 24, 27, 30, 33, 36, 39, 43, 47, 51, 56, 62, 68, 75, 82, 91 }.Map(x => x / 10);
var E96 = Arange(96).Map(k => Round(100 * Pow(10, k / 96)) / 100);           // (5)

double Nearest(double[] series, double wanted)
{
    var decade = Pow(10, Floor(Log10(wanted)));
    var values = series.Append(10).Select(x => x * decade).ToArray();        // 10 is the first of the next decade
    return values[ArgMin(values.Map(x => Abs(Log(x / wanted))))];
}

double[] chosen = { Nearest(E12, R), Nearest(E24, R), Nearest(E96, R) };
double[] tolerance = { 0.10, 0.05, 0.01 };
string[] names = { "E12", "E24", "E96" };
for (int k = 0; k < 3; k++)
    Console.WriteLine($"{names[k]}  {chosen[k],4:G6} ohm  {100*tolerance[k],3:G6}%   nominal current {1000*V/chosen[k]:F3} mA");
```

```text
E12  2700 ohm   10%   nominal current 1.852 mA
E24  2400 ohm    5%   nominal current 2.083 mA
E96  2490 ohm    1%   nominal current 2.008 mA
```

The limits are 1.9 mA and 2.1 mA. The E12 part misses them even when it is perfect. The E24 part looks fine. Is it?

### The worst case

The supply is not exact either: suppose $a = 2\%$. The current is largest when the voltage is highest and the resistance lowest:

$$i_{max} = \frac{V(1+a)}{R(1-b)}, \qquad i_{min} = \frac{V(1-a)}{R(1+b)} \tag{7}$$

For small tolerances, $\frac{1+a}{1-b} \approx 1 + a + b$. In words: when quantities are multiplied or divided, their relative errors add up.

```ndsharp
double a = 0.02, low = 1.9e-3, high = 2.1e-3;
var imax = chosen.Map(tolerance, (c, tol) => V * (1 + a) / (c * (1 - tol)));      // (7)
var imin = chosen.Map(tolerance, (c, tol) => V * (1 - a) / (c * (1 + tol)));
for (int k = 0; k < 3; k++)
{
    var verdict = imin[k] >= low && imax[k] <= high ? "always good" : "some boards fail";
    Console.WriteLine($"{names[k]}  from {1000*imin[k]:F3} to {1000*imax[k]:F3} mA   {verdict}");
}
```

```text
E12  from 1.650 to 2.099 mA   some boards fail
E24  from 1.944 to 2.237 mA   some boards fail
E96  from 1.948 to 2.069 mA   always good
```

The E96 part is safe. The E24 part can fail, but the worst case does not say how **often**.

### Building a hundred thousand boards

We let chance choose each part inside its tolerance, compute the current, and count. This is the **Monte Carlo** method. We assume that every value inside the tolerance is equally likely.

$$i = \frac{V(1+x)}{R(1+y)}, \qquad x \in [-a, a], \quad y \in [-b, b] \tag{8}$$

```ndsharp
Seed(1);                                                // same random numbers at every run
var boards = 100000;
var x = Rand(boards).Map(u => a * (2 * u - 1));         // the same supplies for the three series
var y = Rand(boards).Map(u => 2 * u - 1);
var current = Arange(3).Map(k => x.Map(y, (xs, ys) => V * (1 + xs) / (chosen[(int)k] * (1 + tolerance[(int)k] * ys))));     // (8)
var good = current.Map(c => c.Count(s => s >= low && s <= high) / (double)boards);
for (int k = 0; k < 3; k++)
    Console.WriteLine($"{names[k]}  {100*good[k],5:F1}% of the boards are good");
```

```text
E12   37.3% of the boards are good
E24   58.1% of the boards are good
E96  100.0% of the boards are good
```

```ndsharp
var edges = Linspace(1.595, 2.405, 82);                 // bins of 0.01 mA
double[] Histogram(double[] values)
{
    var counts = new double[edges.Length - 1];
    foreach (var value in values)
    {
        var bin = (int)Floor((value - edges[0]) / (edges[1] - edges[0]));
        if (bin >= 0 && bin < counts.Length) counts[bin]++;
    }
    return counts;
}

var stairsX = edges.SelectMany(s => new[] { s, s }).ToArray();
NewFigure(6.2, 6.2);
for (int k = 0; k < 3; k++)
{
    Subplot(3, 1, k + 1);
    var counts = Histogram(current[k].Map(s => 1000 * s));
    var top = 1.15 * counts.Max();
    FillBetween(new[] { 1.9, 2.1 }, Zeros(2), new[] { top, top }, "#ededea", 1);
    var stairsY = counts.SelectMany(s => new[] { s, s }).Prepend(0).Append(0).ToArray();
    FillBetween(stairsX, Zeros(stairsX.Length), stairsY, Blue, 1);
    XLim(1.6, 2.6); YLim(0, top);
    YLabel("boards");
    Text(2.27, 0.80 * top, $"{names[k]}: {chosen[k]:G6} ohm, {100*tolerance[k]:G6}%");
    Text(2.27, 0.60 * top, $"{100*good[k]:F1}% good");
    if (k == 0) Title("Current of 100000 boards");
}
XLabel("current (mA); the grey band is the accepted range");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-016-1.png)

## Check

### The same number by geometry

The Monte Carlo result for E24 can be found without chance. Every board is a point $(y, x)$ inside a rectangle of sides $2b$ and $2a$, and all points are equally likely. From (8), the current is below $i_{high}$ when

$$x \le c\,(1+y) - 1, \qquad c = \frac{i_{high}\,R}{V} \tag{9}$$

That is a straight line. The good fraction is the part of the rectangle below the line. The lower limit plays no role here, because (7) gave a smallest current above 1.9 mA.

The line enters the rectangle at the bottom, $x=-a$, and leaves it at the top, $x=a$. Call the two points $y_1$ and $y_2$:

$$y_1 = \frac{1-a}{c} - 1, \qquad y_2 = \frac{1+a}{c} - 1$$

Right of $y_2$ the whole height is good. Between $y_1$ and $y_2$ half of it is, on average. Left of $y_1$ nothing is:

$$P = \frac{(b - y_2) + \tfrac12 (y_2 - y_1)}{2b} \tag{10}$$

### How precise is a count?

With $n$ boards and a true fraction $P$, the count fluctuates around $P$ by about

$$\sigma = \sqrt{\frac{P(1-P)}{n}} \tag{11}$$

A difference of more than $4\sigma$ would almost surely be an error, not bad luck.

```ndsharp
double b = tolerance[1], R24 = chosen[1];
var c = high * R24 / V;                                 // (9)
var y1 = (1 - a) / c - 1;
var y2 = (1 + a) / c - 1;
Check(-b < y1 && y2 < b && imin[1] > low, "the line must cross bottom and top");

var P = ((b - y2) + (y2 - y1) / 2) / (2 * b);           // (10)
var sigma = Sqrt(P * (1 - P) / boards);                 // (11)
var distance = (good[1] - P) / sigma;                   // in units of sigma
Console.WriteLine($"P = {P:F5}, distance = {distance:F3} sigma");

Check(Abs(distance) < 4, "Monte Carlo and geometry disagree");
Check(good[2] == 1, "the worst case says that E96 never fails");
```

```text
P = 0.57937, distance = 0.990 sigma
```

```ndsharp
var shown = Find(1500, k => true);
var isGood = shown.Where(k => current[1][k] <= high).ToArray();
var isBad = shown.Where(k => current[1][k] > high).ToArray();
var px = y.Map(s => 100 * b * s);
var py = x.Map(s => 100 * s);
NewFigure();
Plot(px.At(isGood), py.At(isGood), Blue, style: "o", markerSize: 3, label: "good");
Plot(px.At(isBad), py.At(isBad), Orange, style: "x", markerSize: 4, label: "current too high");
Plot(new[] { 100 * y1, 100 * y2 }, new[] { -100 * a, 100 * a }, Black, 2, label: "limit, equation (9)");
Legend();
XLim(-5, 5); YLim(-2, 3.6);
XLabel("error of the resistor (%)"); YLabel("error of the supply (%)");
Title("1500 boards with the E24 resistor");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-019-1.png)

### Answer

Buy the 2490 Ω, 1% resistor of the E96 series: all the boards work. With the 2400 Ω, 5% part about 420 boards out of a thousand would fail, although its nominal current is correct. **A design is not a value; it is a value with its tolerance.**

## Limits

- **Not everything obeys Ohm's law.** It needs a constant $\mu$ in (2). The lamp of chapter 1.1 does not have it: the filament heats up, and $v/i$ grows with the voltage. Diodes and transistors will be even further away.

```ndsharp
foreach (var vLamp in new[] { 3, 6, 12 })
{
    var iLamp = 1.75 * Pow(vLamp / 12.0, 0.55);         // the law of chapter 1.1
    Console.WriteLine($"lamp at {vLamp,4:F1} V:  v/i = {vLamp/iLamp:F2} ohm");
}
```

```text
lamp at  3.0 V:  v/i = 3.67 ohm
lamp at  6.0 V:  v/i = 5.02 ohm
lamp at 12.0 V:  v/i = 6.86 ohm
```

- **Temperature moves the value.** A common part changes by up to 100 millionths per degree: over 50 degrees that is 0.5%, half of the tolerance of a 1% part.
- **Power heats it.** Above its rated power a resistor drifts and then burns. Good practice stays below half of the rating.
- **Equal likelihood is an assumption.** Real batches cluster around some value, often not the marked one. The worst case (7) does not depend on this assumption; the percentages do.
- **At high frequency** a resistor is also a small capacitor and a small inductor (chapter 3.8).

## Exercises

1. An electric heater is marked 230 V, 2000 W. Find its current and its resistance.
2. A 12 V device draws 5 A through copper wires of 2.5 mm². How far can it be, if the wires may lose at most 3% of the voltage?
3. You need 1 mA from 3.3 V. Choose the E24 value. With 1% on both the supply and the resistor, between which limits does the current lie?

### Solutions

```ndsharp
// 1: current from p = v i, then Ohm's law
var i1 = 2000.0 / 230;
var R1 = 230 / i1;
Console.WriteLine($"1.  {i1:F2} A, {R1:F1} ohm");

// 2: largest resistance from Ohm's law, length from (3); half of it, for there and back
var Rmax = 0.03 * 12 / 5;
Console.WriteLine($"2.  {Rmax * 2.5e-6 / rho / 2:F1} m");

// 3
var R3 = Nearest(E24, 3.3 / 1e-3);
Console.WriteLine($"3.  {R3:G6} ohm, from {3300*0.99/(R3*1.01):F3} to {3300*1.01/(R3*0.99):F3} mA");
```

```text
1.  8.70 A, 26.5 ohm
2.  5.4 m
3.  3300 ohm, from 0.980 to 1.020 mA
```

## Summary

- $v = R\,i$, with $R = \rho\,\ell/A$. A resistor always absorbs, $p = R\,i^2$.
- Commercial values are spaced by a constant ratio, matched to the tolerance.
- In products and quotients the relative errors add up. The worst case gives the limits, Monte Carlo gives the frequency.

**Next:** [chapter 1.3](../03-kirchhoffs-two-laws/lesson.m.md) connects more than two components, and needs two laws to keep track of them.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapters 2 and 3, for the subject. The E series are those of the standard IEC 60063. The resistivity of copper is the usual handbook value at 20 °C. The sensor, its limits and the tolerances of the supply are made up for this lesson.
