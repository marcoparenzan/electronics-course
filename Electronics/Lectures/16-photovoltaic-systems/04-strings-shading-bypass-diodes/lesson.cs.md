# 16.4 Strings, shading, bypass diodes

**Question.** Why can one shaded group of cells cost so much?

**You need:** [chapter 16.3](../03-from-cell-to-module/lesson.m.md) and [chapter 5.5](../../05-diodes/05-zener-clippers-clamps-leds/lesson.m.md). **You get:** mismatch in series and power curves with two peaks.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| module | three groups of 20 cells | |
| $G$ | two groups | 1000 W/m² |
| $G_{sh}$ | shaded group | 300 W/m² |
| $V_D$ | bypass diode drop | 0.6 V |

```ndsharp
Schematic("Three groups, three bypass diodes",
    "box 0,0 0,2 G1",
    "box 0,2 0,4 G2",
    "box 0,4 0,6 G3",
    "wire 0,0 2,0",
    "wire 0,2 2,2",
    "wire 0,4 2,4",
    "wire 0,6 2,6",
    "diode 2,0 2,2 D1",
    "diode 2,2 2,4 D2",
    "diode 2,4 2,6 D3",
    "terminal 0,6 +",
    "terminal 0,0 -");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

In series every group carries the **same current**, and voltages add. A shaded group cannot supply more than its own short-circuit current. Without protection it limits the whole string, or it is driven backwards and heats up. A **bypass diode** lets the excess current go around it:

$$V = \sum_k \max\big(V_k(I),\,-V_D\big) \tag{1}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// single-diode model written in the diode voltage vd, so that nothing has to be solved: ns cells, irradiance G (W/m2), cell temperature Tc (C)
(double[] V, double[] I) PvCurve(double G, double Tc, double ns)
{
    var Isc = 9.5 + 0.0047*(Tc - 25);
    var Voc = ns*(0.645 - 0.0021*(Tc - 25));
    double Rs = ns*0.004, Rsh = ns*5;
    var a = 1.2*ns*1.380649e-23*(Tc + 273.15)/1.602176634e-19;
    var I0 = (Isc - Voc/Rsh)/(Exp(Voc/a) - 1);
    var Iph = Isc*G/1000;
    var vd = Linspace(-1, Voc + 1, 4000);
    var i = vd.Map(x => Iph - I0*(Exp(x/a) - 1) - x/Rsh);
    return (vd.Map(i, (x, c) => x - c*Rs), i);
}
```

```ndsharp
var (v1, i1) = PvCurve(1000, 25, 20);
var (vs, ish) = PvCurve(300, 25, 20);
var i = Linspace(0, 9.45, 2000);
var Vsun = Interp(i, i1.Reverse().ToArray(), v1.Reverse().ToArray(), left: double.NaN, right: double.NaN);
var Vsh = Interp(i, ish.Reverse().ToArray(), vs.Reverse().ToArray(), left: double.NaN, right: double.NaN);
Vsh = Vsh.Map(v => double.IsNaN(v) ? -100 : v);                  // more current than the shaded group can make
var withD = Vsun.Map(Vsh, (a, b) => 2*a + Max(b, -0.6));
var without = Vsun.Map(Vsh, (a, b) => 2*a + b);
var pD = withD.Map(i, (v, c) => v < 0 ? 0 : v*c);
var pN = without.Map(i, (v, c) => v < 0 ? 0 : v*c);
```

```ndsharp
NewFigure(6.2, 5.2);
var ok = Find(withD, v => v >= 0);
var okn = Find(without, v => v >= 0);
Subplot(2, 1, 1); Plot(withD.At(ok), i.At(ok), Blue, 2, label: "with bypass diodes"); Plot(without.At(okn), i.At(okn), "#8c8c8c", style: "--", label: "without"); YLabel("A"); Title("One group at 300 W/m^2"); Legend();
Subplot(2, 1, 2); Plot(withD.At(ok), pD.At(ok), Orange, 2); Plot(without.At(okn), pN.At(okn), "#8c8c8c", style: "--"); YLabel("W"); XLabel("module voltage (V)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```ndsharp
var (fullv, fulli) = PvCurve(1000, 25, 60);
var unshaded = fullv.Map(fulli, (a, b) => a*b).Max();
var bypass = pD.Max();
var bare = pN.Max();
var turn = Diff(Diff(pD).Map(v => (double)Sign(v)));
var peaks = Find(turn.Length, m => turn[m] < 0 && pD[m + 1] > 50).Map(m => i[m + 1]);
var peakPowers = Interp(peaks, i, pD);
Console.WriteLine($"unshaded = {unshaded:F4}");
Console.WriteLine($"bypass = {bypass:F4}");
Console.WriteLine($"bare = {bare:F4}");
Console.WriteLine($"peaks = {Show(peaks)}");
Console.WriteLine($"peakPowers = {Show(peakPowers)}");
```

```text
unshaded = 276.9413
bypass = 179.3309
bare = 93.0175
peaks = [2.7088 8.8213]
peakPowers = [93.0175 179.3309]
```

## Check

With bypass diodes the curve has two maxima and the best is larger than without them.

```ndsharp
Check(peakPowers.Length == 2, "two peaks");
Check(bare < bypass && bypass < unshaded, "order");
Check(Abs(1 - bypass/unshaded - 1.0/3) < 0.08, "about one group lost");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Because current is common. With bypass diodes the loss is about the shaded group; without them it is much larger.

## Limits

- Shade on single cells and reverse breakdown are not modelled.
- Two peaks can trap the tracker of chapter 16.5 on the lower one.

## Exercises

1. Power lost in a conducting bypass diode at 9 A?
2. Voltage of the module with one group bypassed, at open circuit?
3. Why blocking diodes on parallel strings?

### Solutions

```ndsharp
Console.WriteLine($"1.  {0.6*9:F1} W");
Console.WriteLine("2.  all three groups conduct at zero current: the diodes do nothing");
Console.WriteLine("3.  to stop current flowing back into a weak string");
```

```text
1.  5.4 W
2.  all three groups conduct at zero current: the diodes do nothing
3.  to stop current flowing back into a weak string
```

## Summary

- Series: same current. The weakest decides, unless bypassed.

**Next:** [chapter 16.5](../05-maximum-power-point-tracking/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
