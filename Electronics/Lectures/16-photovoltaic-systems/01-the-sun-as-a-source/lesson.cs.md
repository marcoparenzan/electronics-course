# 16.1 The sun as a source

**Question.** How much should a panel be tilted?

**You need:** [chapter 1.1](../../01-circuits-constant-in-time/01-charge-current-voltage-power/lesson.m.md) for power and energy. **You get:** the position of the sun and the irradiance on a tilted plane.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\varphi$ | latitude | 45° |
| $\beta$ | tilt of the panel | to be chosen |
| $n$ | day of the year | 1 to 365 |
| $\omega$ | hour angle | 15° per hour from noon |

## Equations

The axis of the Earth is inclined, so the **declination** of the sun swings during the year:

$$\delta = 23.45^\circ \sin\frac{360(284+n)}{365} \tag{1}$$

The angle $\theta$ between the sun and the normal to a plane facing south, tilted by $\beta$, satisfies

$$\cos\theta = \sin(\varphi-\beta)\sin\delta + \cos(\varphi-\beta)\cos\delta\cos\omega \tag{2}$$

and with $\beta = 0$ it gives the zenith angle $\theta_z$. The longer the path through the atmosphere, the weaker the beam. A common clear-sky approximation, with air mass $AM = 1/\cos\theta_z$:

$$G_{beam} = 1361\cdot 0.7^{AM^{0.678}} \tag{3}$$

plus a diffuse part, here taken as 10% of the beam.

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
var lat = 45.0;
var hour = Arange(4, 20.01, 0.25);
NewFigure();
foreach (var (day, colour, label) in new[] { (355, "#8c8c8c", "21 December"), (80, Blue, "21 March"), (172, Orange, "21 June") })
    Plot(hour, hour.Map(h => ClearSky(lat, 35, day, h)), colour, 2, label: label);
XLabel("solar time (h)"); YLabel("W/m^2"); Title("Clear days on a plane tilted 35 degrees"); Legend();
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

### A whole year for every tilt

```ndsharp
var tilts = Arange(0, 91, 5);
var year = tilts.Map(tilt =>
{
    var sum = 0.0;
    for (int day = 1; day <= 365; day++)
        for (int h = 0; h < 24; h++) sum += ClearSky(lat, tilt, day, h + 0.5);
    return sum/1000;                                                      // kWh/m2
});
var kb = ArgMax(year);
var best = year[kb];
var bestTilt = (int)tilts[kb];
var gain = best/year[0] - 1;
Console.WriteLine($"bestTilt = {bestTilt}");
Console.WriteLine($"gain = {gain:F4}");
NewFigure();
Plot(tilts, year, Orange, 2);
XLabel("tilt (degrees)"); YLabel("kWh/m^2 per year"); Title("Clear-sky energy against tilt");
ShowFigure();
```

```text
bestTilt = 35
gain = 0.2093
```

![Figure 2](lesson.cs_images/cell-008-1.png)

## Check

The declination is $\pm23.45^\circ$ at the solstices, and the best tilt is a little below the latitude.

```ndsharp
double Declination(double n) => 23.45*Sin(Radians(360*(284 + n)/365));

Check(Abs(Declination(172) - 23.45) < 0.01 && Abs(Declination(355) + 23.45) < 0.01, "(1)");
Check(25 <= bestTilt && bestTilt <= 45, "tilt");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A tilt somewhat below the latitude, and the maximum is flat: a roof a few degrees off loses very little.

## Limits

- **Clear sky only.** Clouds add diffuse light and lower the best tilt.
- Solar time differs from clock time by longitude and by the equation of time.

## Exercises

1. Height of the sun at noon on 21 June at 45°?
2. Why is winter weaker, besides the short day?
3. Loss with the panel flat?

### Solutions

```ndsharp
Console.WriteLine($"1.  {90 - 45 + 23.45:F2} degrees");
Console.WriteLine("2.  low sun: longer air path and large angle on the ground");
Console.WriteLine($"3.  {100*(1 - year[0]/best):F1} % less than the best tilt");
```

```text
1.  68.45 degrees
2.  low sun: longer air path and large angle on the ground
3.  17.3 % less than the best tilt
```

## Summary

- Geometry gives the angle, the atmosphere the strength.

**Next:** [chapter 16.2](../02-the-solar-cell/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
