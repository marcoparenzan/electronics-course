# 16.3 From cell to module

**Question.** What does a module give on a hot afternoon?

**You need:** [chapter 16.2](../02-the-solar-cell/lesson.m.md). **You get:** a 60-cell module, with irradiance and temperature.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N_s$ | cells in series | 60 |
| $G$ | irradiance | 200 to 1000 W/m² |
| $T_c$ | cell temperature | 25 to 65 °C |
| $k_I, k_V$ | coefficients per kelvin | +0.05%, −0.33% |

## Equations

$N_s$ cells in series multiply voltages and resistances. Irradiance sets the photocurrent, temperature mostly the voltage:

$$I_{ph} \approx I_{sc}\frac{G}{1000}, \qquad V_{oc}(T) = V_{oc} + N_sk_V(T - 25) \tag{1}$$

In sunlight the cells are hotter than the air. With the **NOCT** (cell temperature at 800 W/m² and 20 °C air, here 45 °C):

$$T_c = T_a + \frac{NOCT - 20}{800}G \tag{2}$$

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
(double[] V, double[] I) Useful(double G, double Tc)
{
    var (v, i) = PvCurve(G, Tc, 60);
    var use = Find(v.Length, m => v[m] >= 0 && i[m] >= 0);
    return (v.At(use), i.At(use));
}

NewFigure();
foreach (var G in new double[] { 200, 400, 600, 800, 1000 })
{
    var (v, i) = Useful(G, 25);
    Plot(v, i, Blue);
}
XLabel("voltage (V)"); YLabel("A"); Title("Irradiance from 200 to 1000 W/m^2 at 25 C");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

```ndsharp
NewFigure();
var Pmp = new List<double>();
foreach (var (temp, colour) in new[] { (25, Blue), (45, "#8c8c8c"), (65, Orange) })
{
    var (v, i) = Useful(1000, temp);
    var p = v.Map(i, (a, b) => a*b);
    Plot(v, p, colour, 2, label: $"{temp} C");
    Pmp.Add(p.Max());
}
XLabel("voltage (V)"); YLabel("W"); Title("Power at 25, 45 and 65 C"); Legend();
ShowFigure();
var gamma = (Pmp[2] - Pmp[0])/Pmp[0]/40;
Console.WriteLine($"Pmp = {Show(Pmp)}");
Console.WriteLine($"gamma = {gamma:F4}");
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```text
Pmp = [276.9413 254.3511 231.6519]
gamma = -0.0041
```

### A hot afternoon

```ndsharp
double Ta = 35, Gs = 900;
var Tc = Ta + (45 - 20)/800.0*Gs;
var (vh, ih) = PvCurve(Gs, Tc, 60);
var Phot = vh.Map(ih, (a, b) => a*b).Max();
var share = Phot/Pmp[0];
Console.WriteLine($"Tc = {Tc:F4}");
Console.WriteLine($"Phot = {Phot:F4}");
Console.WriteLine($"share = {share:F4}");
```

```text
Tc = 63.1250
Phot = 210.1274
share = 0.7587
```

## Check

The rated power is about 290 W, it falls roughly 0.4% per kelvin, and current follows irradiance.

```ndsharp
var (v1, i1) = PvCurve(1000, 25, 60);
var (v2, i2) = PvCurve(500, 25, 60);
Check(270 < Pmp[0] && Pmp[0] < 310, "rating");
Check(-0.006 < gamma && gamma < -0.003, "temperature coefficient");
Check(Abs(Interp(0, v2, i2)/Interp(0, v1, i1) - 0.5) < 0.01, "(1)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Much less than the label: both the lower irradiance and the hot cells reduce it.

## Limits

- Parameters are invented but typical; a real design reads them from a datasheet.
- Wind cools the module and is not in (2).

## Exercises

1. $V_{oc}$ of the module at −10 °C?
2. Why does that matter for the inverter?
3. Cell temperature at 1000 W/m², 30 °C air?

### Solutions

```ndsharp
Console.WriteLine($"1.  {60*(0.645 + 0.0021*35):F1} V");
Console.WriteLine("2.  the cold open-circuit voltage of the string must stay below its input limit");
Console.WriteLine($"3.  {30 + 25.0/800*1000:F1} C");
```

```text
1.  43.1 V
2.  the cold open-circuit voltage of the string must stay below its input limit
3.  61.2 C
```

## Summary

- Current from light, voltage from temperature.

**Next:** [chapter 16.4](../04-strings-shading-bypass-diodes/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
