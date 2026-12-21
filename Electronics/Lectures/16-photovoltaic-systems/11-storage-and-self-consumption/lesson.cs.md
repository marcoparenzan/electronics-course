# 16.11 Storage and self-consumption

**Question.** How large a battery is worth having?

**You need:** [chapter 16.6](../06-batteries/lesson.m.md) and [chapter 16.10](../10-a-year-of-energy/lesson.m.md). **You get:** the energy balance of a house with roof and battery, hour by hour.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| roof | chapter 16.10, with cloudy and clear days | 3 kWp |
| load | daily profile, invented | 3500 kWh a year |
| $B$ | usable capacity | 0 to 15 kWh |
| $\eta_c, \eta_d$ | charge, discharge | 95% each |
| $P_b$ | battery power limit | 2.5 kW |

## Equations

Each hour the surplus $P_{pv} - P_{load}$ charges the battery, then goes to the grid; a deficit is taken from the battery, then from the grid. The stored energy obeys

$$E_{k+1} = E_k + \eta_c P_{ch}\Delta t - \frac{P_{dis}\Delta t}{\eta_d}, \qquad 0 \le E \le B \tag{1}$$

Two measures:

$$\text{self-consumption} = 1 - \frac{\text{export}}{\text{production}}, \qquad \text{self-sufficiency} = 1 - \frac{\text{import}}{\text{load}} \tag{2}$$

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
Seed(7);
var kd = kday.Map(Randn(365), (k, r) => Min(Max(k*(1 + 0.45*r), 0.12), 1));      // days differ
var p = RoofYear(kd).P;
double[] shape = [0.20, 0.17, 0.16, 0.16, 0.17, 0.22, 0.45, 0.60, 0.45, 0.35, 0.33, 0.40, 0.55, 0.45, 0.33, 0.32, 0.38, 0.55, 0.85, 1.00, 0.90, 0.70, 0.45, 0.28];
var load = Arange(365*24).Map(k => shape[(int)k % 24]);
var loadSum = load.Sum();
load = load.Map(x => x*3500e3/loadSum);
var pv = p;
var ld = load;
```

```ndsharp
(double Imp, double Ex, double Chg, double Dis, double[] Soc) House(double[] made, double[] used, double B)
{
    var soc = new double[made.Length];
    double e = 0, imp = 0, ex = 0, chg = 0, dis = 0;
    for (int k = 0; k < made.Length; k++)
    {
        var d = made[k] - used[k];
        if (d > 0)
        {
            var c = Min(d, Min(2500, (B - e)/0.95));
            e = e + 0.95*c;
            chg += c;
            ex += d - c;
        }
        else
        {
            var u = Min(-d, Min(2500, e*0.95));
            e = e - u/0.95;
            dis += u;
            imp += -d - u;
        }
        soc[k] = e;
    }
    return (imp, ex, chg, dis, soc);
}

double[] sizes = [0, 2500, 5000, 7500, 10000, 15000];
var results = sizes.Map(B => House(pv, ld, B));
var imp = results.Map(r => r.Imp);
var ex = results.Map(r => r.Ex);
var chg = results.Map(r => r.Chg);
var dis = results.Map(r => r.Dis);
var last = results.Map(r => r.Soc[^1]);
var pvSum = pv.Sum();
var ldSum = ld.Sum();
var selfUse = ex.Map(x => 1 - x/pvSum);
var selfSuff = imp.Map(x => 1 - x/ldSum);
Console.WriteLine($"selfUse = {Show(selfUse)}");
Console.WriteLine($"selfSuff = {Show(selfSuff)}");
```

```text
selfUse = [0.3809 0.6084 0.7780 0.8271 0.8452 0.8618]
selfSuff = [0.3786 0.5827 0.7348 0.7788 0.7951 0.8099]
```

```ndsharp
var kWh = sizes.Map(x => x/1000);
NewFigure();
Plot(kWh, selfUse.Map(x => 100*x), Blue, 2, "o-", "self-consumption");
Plot(kWh, selfSuff.Map(x => 100*x), Orange, 2, "o-", "self-sufficiency");
XLabel("battery (kWh)"); YLabel("%"); Legend("lower right"); Title("Each further kilowatt-hour adds less");
ShowFigure();
var (i5, e5, c5, d5, s5) = House(pv, ld, 5000);
int from = 24*150, to = from + 96;
var hour = Arange(1, 97);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(hour, pv[from..to], Orange, 2, label: "roof"); Plot(hour, ld[from..to], "#8c8c8c", 2, label: "house"); YLabel("W"); Legend(); Title("Four days with 5 kWh");
Subplot(2, 1, 2); Plot(hour, s5[from..to].Map(x => x/1000), Blue, 2); YLabel("kWh stored"); XLabel("hour");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-010-1.png)

![Figure 2](lesson.cs_images/cell-010-2.png)

### Worth it?

```ndsharp
double price = 0.25, feed = 0.08, cost = 500;                  // EUR/kWh bought, sold, per kWh of battery: invented
var saving = imp.Map(ex, (a, b) => ((imp[0] - a)*price - (ex[0] - b)*feed)/1000);
var payback = sizes[1..].Map(saving[1..], (size, save) => cost*size/1000/save);
Console.WriteLine($"payback = {Show(payback)}");
```

```text
payback = [10.8457 12.4264 16.5891 21.2561 30.7881]
```

## Check

Energy is conserved, both measures rise with capacity, and each step adds less than the one before.

```ndsharp
Check(Enumerable.Range(0, sizes.Length).All(k => Abs((pvSum + imp[k] + dis[k]) - (ldSum + ex[k] + chg[k])) < 1), "balance");
Check(Enumerable.Range(0, sizes.Length).All(k => Abs(0.95*chg[k] - dis[k]/0.95 - last[k]) < 1), "(1)");
Check(Diff(selfSuff).All(x => x > 0) && selfSuff[1] - selfSuff[0] > selfSuff[^1] - selfSuff[^2], "diminishing");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A few kWh take most of the daily surplus; beyond that the battery is rarely full or rarely empty. Compare the payback printed with the life of a battery.

## Limits

- Hourly averages hide short peaks and overstate self-consumption.
- Prices and load are invented; the conclusion depends on them.

## Exercises

1. Why cannot a battery cover December?
2. Effect of moving the washing machine to noon?
3. Equivalent full cycles per year at 5 kWh?

### Solutions

```ndsharp
Console.WriteLine("1.  there is no surplus to store");
Console.WriteLine("2.  more self-consumption without any battery");
Console.WriteLine($"3.  {d5/0.95/5000:F0}");
```

```text
1.  there is no surplus to store
2.  more self-consumption without any battery
3.  262
```

## Summary

- Storage shifts energy within a day, not across seasons.

**Next:** part 17, putting it together.

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
