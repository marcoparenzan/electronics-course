# 31.1 Reading a data sheet: limits, derating and the spread of a specification

**Question.** A data sheet has three kinds of numbers: absolute maximum ratings, recommended operating conditions and electrical characteristics (minimum, typical, maximum). Which of them is a design allowed to rely on? How much current can a linear regulator deliver as the ambient temperature rises, from the thermal resistance and the junction limit? How accurate is its output once the line, load and temperature terms are added, as a sum and as a root of the sum of squares?

**You need:** [chapter 15.16](../../15-power-electronics/16-heat/lesson.m.md) (heat) and [chapter 18.4](../../18-sensors-measurement-and-tolerances/04-tolerances-the-worst-case/lesson.m.md) (tolerances, the worst case). **You get:** the maximum current of a regulator against ambient temperature, the temperature at which it cannot deliver the load, the margins to the absolute limits, and the error of its output by worst case and by root sum of squares.

## The circuit

A linear regulator of 3.3 V from a supply of 5 V, in a small package with a thermal resistance from junction to ambient.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$, $V_{out}$ | input, output | 5.0 V, 3.3 V |
| $I_{out}$ | load wanted | 0.5 A |
| $\theta_{JA}$ | junction to ambient | 60 K/W |
| $T_{J,max}$ | junction limit | 125 °C |
| absolute max, recommended | $V_{in}$ | 16 V, 4.5 to 14 V |
| output error terms | initial, line, load, temperature | ±1.0 %, ±0.2 %, ±0.3 %, 50 ppm/K over 60 K |

The values are **chosen for the lesson**, typical of a small regulator; they are not those of a part.

## Equations

**Dissipation and temperature.** A linear regulator dissipates $P = (V_{in} - V_{out})I_{out}$ (plus a small quiescent term), and the junction is at

$$T_J = T_A + \theta_{JA}P \tag{1}$$

so for $T_J \le T_{J,max}$ the maximum current at an ambient $T_A$ is

$$I_{max}(T_A) = \frac{T_{J,max} - T_A}{\theta_{JA}(V_{in} - V_{out})} \tag{2}$$

(the *derating* of the data sheet: a straight line down to zero at $T_{J,max}$).

**Margin.** The margin to an absolute limit is $1 - V/V_{abs}$; a design stays inside the recommended range, never at the absolute one.

**Output accuracy.** For independent terms $\epsilon_k$ the worst case is the sum $\sum|\epsilon_k|$ and the root sum of squares is $\sqrt{\sum\epsilon_k^2}$ (valid if the terms are independent and none is likely to be at its limit together with the others).

## Compute

```ndsharp
double vin = 5, vout = 3.3, iout = 0.5, th = 60, tj = 125;
double p = (vin - vout)*iout;
Console.WriteLine($"dissipation {p:0.00} W, junction {25 + th*p:0.0} C at 25 C and {60 + th*p:0.0} C at 60 C");
Console.WriteLine();
Console.WriteLine("Ta (C)   Imax (A)   load 0.5 A ok");
foreach (var ta in new[] { 25.0, 60, 70, 85 })
{
    var im = (tj - ta)/(th*(vin - vout));
    Console.WriteLine($"{ta,6:0}   {im,8:0.000}   {(im >= iout ? 1 : 0)}");
}
double tamax = tj - th*p;
Console.WriteLine($"highest ambient for 0.5 A: {tamax:0.0} C");
Console.WriteLine($"a supply of 9 V: {25 + th*(9 - vout)*iout:0.0} C at 25 C, so the regulator needs a different part");
Console.WriteLine($"margin of 5 V to the absolute maximum 16 V: {100*(1 - 5.0/16):0} %; inside recommended 4.5 to 14 V: {(vin >= 4.5 && vin <= 14 ? 1 : 0)}");

double[] e = { 1.0, 0.2, 0.3, 50e-6*60*100 };
double wc = e.Sum(Math.Abs), rss = Math.Sqrt(e.Sum(x => x*x));
Console.WriteLine("terms: [" + string.Join(" ", e.Select(x => x.ToString("0.###"))) + "] %");
Console.WriteLine($"worst case {wc:0.00} % = {wc/100*vout*1e3:0} mV; RSS {rss:0.00} % = {rss/100*vout*1e3:0} mV");
var tav = Arange(0, 121.0, 5);
var imv = tav.Map(t => (tj - t)/(th*(vin - vout)));
NewFigure();
Plot(tav, imv, "#2a78d6", 2, label: "Imax");
Plot(tav, tav.Map(t => iout), "#8c8c8c", 1, label: "load");
XLabel("ambient temperature (C)"); YLabel("maximum current (A)");
Title("Derating of the regulator");
ShowFigure();
```

```text
dissipation 0.85 W, junction 76.0 C at 25 C and 111.0 C at 60 C

Ta (C)   Imax (A)   load 0.5 A ok
    25      0.980   1
    60      0.637   1
    70      0.539   1
    85      0.392   0
highest ambient for 0.5 A: 74.0 C
a supply of 9 V: 196.0 C at 25 C, so the regulator needs a different part
margin of 5 V to the absolute maximum 16 V: 69 %; inside recommended 4.5 to 14 V: 1
terms: [1 0.2 0.3 0.3] %
worst case 1.80 % = 59 mV; RSS 1.10 % = 36 mV
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The regulator dissipates **0.85 W** and its junction is at 76.0 °C with an ambient of 25 °C and at 111.0 °C with 60 °C. The maximum current is 0.980, 0.637, 0.539 and 0.392 A at 25, 60, 70 and 85 °C: the load of 0.5 A is possible up to **74 °C** and not at 85 °C. From a supply of 9 V the same load would take the junction to **196 °C**. The 5 V input has a margin of 69 % to the absolute maximum and is inside the recommended range. The four error terms (1.0, 0.2, 0.3 and 0.3 %) add to **1.80 %** (59 mV) in the worst case and to **1.10 %** (36 mV) as a root sum of squares.

## Check

```ndsharp
Check(Abs(p - 0.85) < 1e-12 && Abs(25 + th*p - 76) < 1e-9 && Abs(60 + th*p - 111) < 1e-9, "dissipation");
Check(Abs((tj - 85)/(th*(vin - vout)) - 0.392) < 0.001 && Abs((tj - 25)/(th*(vin - vout)) - 0.980) < 0.001 && Abs(tamax - 74) < 1e-9, "derating");
Check(Abs(25 + th*(9 - vout)*iout - 196) < 1e-9 && Abs(100*(1 - 5.0/16) - 68.75) < 1e-9, "9 V and margin");
Check(Abs(wc - 1.8) < 1e-9 && Abs(rss - 1.1045) < 1e-3, "accuracy");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A design relies on the **recommended** range and on the **minimum and maximum** columns of the electrical characteristics, never on the typical ones and never on the absolute maximum, which is the limit of damage and not of operation. A part that works at 25 °C may be out of its rating in the box: the derating line (equation 2) is the same current, the same thermal resistance and a hotter ambient, and a supply of 9 V instead of 5 V would have taken the junction far beyond its limit. The errors of a specification are added by the worst case if one must be sure and by the root of the sum of squares if a statistical statement is enough (1.8 against 1.1 % here); the result is a band, not a number.

## Limits

- The thermal resistance is that of a stated board (copper area, airflow); another layout gives another value, often 30 % or more different, and the data sheet says how it was measured.
- The model has one thermal resistance; the junction-to-case value with a heat sink, the thermal capacity for short pulses and the rise in a closed box are not here (chapter 15.16).
- The terms of the output error are invented and independent; some are correlated (load and temperature through the heating of the part) and the quiescent current and dropout are not included.
- Reading is not enough: the conditions of a specification (the load, the temperature and the input at which it was measured) must be those of the design.
- A minimum or a maximum is guaranteed over the stated conditions only for a tested part; a typical value has no guarantee and may be better or worse on a given lot.

## Exercises

1. What is the maximum current at 100 °C?
2. What thermal resistance allows 0.5 A at 85 °C?
3. How much is the worst-case error if the temperature term is 100 ppm/K over 60 K?

### Solutions

1. $(125 - 100)/(60\cdot1.7) = 0.245$ A.
2. $\theta \le (125 - 85)/0.85 = 47$ K/W.
3. The term is 0.6 %: $1.0 + 0.2 + 0.3 + 0.6 = 2.1$ %.
