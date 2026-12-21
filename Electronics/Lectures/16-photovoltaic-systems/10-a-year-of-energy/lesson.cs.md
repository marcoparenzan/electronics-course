# 16.10 A year of energy

**Question.** How many kilowatt-hours does a 3 kWp roof give?

**You need:** [chapter 16.1](../01-the-sun-as-a-source/lesson.m.md) and [chapter 16.3](../03-from-cell-to-module/lesson.m.md). **You get:** hourly yield, losses and performance ratio.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $P_{STC}$ | installed | 3 kWp, tilt 35°, latitude 45° |
| sky | monthly factor on clear sky | 0.40 to 0.72, invented |
| $\gamma$ | power coefficient | −0.4%/K |
| losses | wiring and mismatch, inverter | 4%, 3% |
| inverter | AC limit | 2.5 kW |

## Equations

This is the **energy** time scale: one value per hour, converters reduced to efficiencies.

$$P = P_{STC}\frac{G}{1000}\big(1 + \gamma(T_c - 25)\big)\,\eta_{wires}\,\eta_{inv}, \qquad P \le P_{max} \tag{1}$$

The **performance ratio** compares the energy with that of a system with no losses receiving the same sun:

$$PR = \frac{E}{P_{STC}\,H/1000} \tag{2}$$

where $H$ is the yearly irradiation on the plane (Wh/m²).

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// clear sky on a plane facing south, hour by hour: latitude, tilt (degrees), day of the year, solar hour
double ClearSky(double lat, double tilt, double day, double hour)
{
    var d = Radians(23.45*Sin(Radians(360*(284 + day)/365)));
    var w = Radians(15*(hour - 12));
    double la = Radians(lat), ti = Radians(tilt);
    var cz = Sin(la)*Sin(d) + Cos(la)*Cos(d)*Cos(w);
    var ct = Sin(la - ti)*Sin(d) + Cos(la - ti)*Cos(d)*Cos(w);
    var am = 1/Max(cz, 0.02);
    var dni = cz > 0.02 ? 1361*Pow(0.7, Pow(am, 0.678)) : 0;
    var dhi = 0.1*dni;
    return dni*Max(ct, 0) + dhi*(1 + Cos(ti))/2;
}
```

```ndsharp
// hourly AC power (W) of a 3 kWp roof for one year, 24 values per day; k = sky factor of each day (1 = clear)
(double[] P, double[] G, double[] Ta, double[] Tc) RoofYear(double[] k)
{
    var n = 365*24;
    var g = Arange(n).Map(x => ClearSky(45, 35, (int)x/24 + 1, (int)x % 24 + 0.5)*k[(int)x/24]);
    var Ta = Arange(n).Map(x => 13 - 11*Cos(2*PI*((int)x/24 + 1 - 20)/365) + 5*Cos(2*PI*((int)x % 24 + 0.5 - 15)/24));
    var Tc = Ta.Map(g, (a, b) => a + (45 - 20)/800.0*b);
    var pdc = g.Map(Tc, (b, c) => 3000*b/1000*(1 - 0.004*(c - 25))*0.96);
    return (pdc.Map(x => Min(x*0.97, 2500)), g, Ta, Tc);
}
```

```ndsharp
int[] length = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
double[] sky = [0.45, 0.50, 0.55, 0.58, 0.62, 0.68, 0.72, 0.70, 0.63, 0.52, 0.43, 0.40];
var kday = sky.Select((k, m) => Full(length[m], k)).SelectMany(x => x).ToArray();
```

```ndsharp
var (p, g, Ta, Tc) = RoofYear(kday);
var E = p.Sum()/1000;
var H = g.Sum()/1000;
var PR = E/(3*H);
Console.WriteLine($"E = {E:F4}");
Console.WriteLine($"H = {H:F4}");
Console.WriteLine($"PR = {PR:F4}");
```

```text
E = 3562.3177
H = 1314.6113
PR = 0.9033
```

```ndsharp
var first = 0;
var monthly = new List<double>();
foreach (var days in length)
{
    monthly.Add(p[(24*first)..(24*(first + days))].Sum()/1000);
    first = first + days;
}
NewFigure();
Bar(Arange(1, 13), monthly.ToArray());
XLabel("month"); YLabel("kWh"); Title("Energy by month");
ShowFigure();
NewFigure();
var hours = Arange(0.5, 24, 1);
Plot(hours, p[(24*171)..(24*172)], Orange, 2, label: "21 June");
Plot(hours, p[(24*354)..(24*355)], Blue, 2, label: "21 December");
XLabel("hour"); YLabel("W"); Legend(); Title("Two days");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-009-1.png)

![Figure 2](lesson.cs_images/cell-009-2.png)

### Where the energy goes

```ndsharp
var ideal = g.Map(x => 3000*x/1000);
var afterT = ideal.Map(Tc, (a, c) => a*(1 - 0.004*(c - 25)));
var afterW = afterT.Map(x => x*0.96);
var afterI = afterW.Map(x => x*0.97);
var lossT = (ideal.Sum() - afterT.Sum())/1000;
var lossW = (afterT.Sum() - afterW.Sum())/1000;
var lossI = (afterW.Sum() - afterI.Sum())/1000;
var lossClip = (afterI.Sum() - p.Sum())/1000;
Console.WriteLine($"lossT = {lossT:F4}");
Console.WriteLine($"lossW = {lossW:F4}");
Console.WriteLine($"lossI = {lossI:F4}");
Console.WriteLine($"lossClip = {lossClip:F4}");
```

```text
lossT = 118.3208
lossW = 153.0205
lossI = 110.1748
lossClip = 0.0000
```

## Check

The losses add up to the difference between the ideal and the delivered energy, and $PR$ is in the usual range.

```ndsharp
Check(Abs(3*H - E - (lossT + lossW + lossI + lossClip)) < 1e-6, "balance");
Check(0.75 < PR && PR < 0.95, "PR");
Check(monthly[6] > 2*monthly[11], "season");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

About 3560 kWh with these assumptions, roughly 1190 per installed kWp, and more than twice as much in July as in December.

## Limits

- The weather is a fixed factor per month: a real study uses measured years.
- Soiling, shading, ageing and downtime are not included and lower $PR$.

## Exercises

1. Specific yield in kWh per kWp?
2. Capacity factor?
3. Why is $PR$ higher in winter?

### Solutions

```ndsharp
Console.WriteLine($"1.  {E/3:F0}");
Console.WriteLine($"2.  {100*E/(3*8760):F1} %");
Console.WriteLine("3.  colder cells");
```

```text
1.  1187
2.  13.6 %
3.  colder cells
```

## Summary

- Sum hours, account for every loss.

**Next:** [chapter 16.11](../11-storage-and-self-consumption/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
