# 17.5 Photovoltaic plant, part 2

**Question.** Does a model built from the course explain the data of a plant?

**You need:** [chapter 17.4](../04-photovoltaic-plant-part-1/lesson.m.md), [chapter 16.8](../../16-photovoltaic-systems/08-the-grid-connected-inverter/lesson.m.md) and [chapter 16.11](../../16-photovoltaic-systems/11-storage-and-self-consumption/lesson.m.md). **You get:** 56 days of hourly data, the energy model fitted to them, a day with storage, and the three time scales compared.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| plant | | 1 MWp, inverter 600 kW AC |
| data | `plant-hourly.csv` in this folder | **synthetic**, 56 days from 27 July |
| $\gamma$ | power coefficient | −0.4%/K |
| battery | on the DC side | 600 kWh, 95% per passage |
| grid | three phase | 325 V peak per phase |

```ndsharp
Schematic("The plant",
    "box 0,2 1.6,2 array",
    "wire 1.6,2 3,2",
    "box 1.4,0 3,0 battery",
    "wire 2.2,2 2.2,0.35",
    "box 3,2 5,2 inverter",
    "wire 5,2 6,2",
    "box 6,2 7.6,2 grid");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The data come from the suite (MathemaSharp, scenario D) and were **made by a program**, whose true soiling rate, cleaning day and fault are known. They test the method, not a real plant.

The **energy model** of chapter 16.10, with one unknown efficiency $\eta$:

$$P = \min\left(\eta\,P_{STC}\frac{G}{1000}\big(1 + \gamma(T_m - 25)\big),\; 600\,\text{kW}\right) \tag{1}$$

$\eta$ is found by least squares, leaving out night, clipping and faults. Computed day by day, it shows **soiling** as a slow fall and a rain as a jump.

The grid current of a three-phase inverter at unit power factor is

$$\hat I = \frac{2P}{3\hat V} \tag{2}$$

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
// time, G, forecast G, air T, module T, AC kW, inverter state
var rows = System.IO.File.ReadAllLines("plant-hourly.csv").Skip(1).Where(line => line.Length > 0).Select(line => line.Split(',')).ToArray();
double[] Column(int c) => rows.Map(row => double.Parse(row[c], System.Globalization.CultureInfo.InvariantCulture));
double[] G = Column(1), Tm = Column(4), P = Column(5), ok = Column(6);
var days = G.Length/24;
var x = G.Map(Tm, (g, tm) => 1000*g/1000*(1 - 0.004*(tm - 25)));        // kW with eta = 1
var use = Find(G.Length, k => G[k] > 100 && P[k] < 599 && ok[k] == 1);
var eta = use.Sum(k => P[k]*x[k])/use.Sum(k => x[k]*x[k]);
var model = x.Map(v => Min(eta*v, 600));
var on = Find(ok, v => v == 1);
var rmse_kW = Sqrt(on.Average(k => (model[k] - P[k])*(model[k] - P[k])));
Console.WriteLine($"days = {days}");
Console.WriteLine($"eta = {eta:F4}");
Console.WriteLine($"rmse_kW = {rmse_kW:F4}");
```

```text
days = 56
eta = 0.8426
rmse_kW = 3.1906
```

### Soiling, cleaning, fault

```ndsharp
var daily = Zeros(days);
for (int d = 0; d < days; d++)
{
    var hk = use.Where(k => k/24 == d).ToArray();
    daily[d] = hk.Sum(k => P[k]*x[k])/hk.Sum(k => x[k]*x[k]);
}
var c = PolyFit(Arange(1, 31), daily[..30], 1);
var soiling_per_day = -c[0]/c[1];
var cleaning_day = ArgMax(Diff(daily)) + 1;         // counted from 0
var bad = Find(G.Length, k => G[k] > 100 && P[k] < 0.5*model[k]);
var fault_day = bad[0]/24;
var fault_hours = bad.Length;
Console.WriteLine($"soiling_per_day = {soiling_per_day:G4}");
Console.WriteLine($"cleaning_day = {cleaning_day}");
Console.WriteLine($"fault_day = {fault_day}");
Console.WriteLine($"fault_hours = {fault_hours}");
NewFigure();
Plot(Arange(days), daily, Blue, style: "o-");
XLabel("day"); YLabel("efficiency"); Title("Slow soiling, then rain");
ShowFigure();
```

```text
soiling_per_day = 0.0009153
cleaning_day = 30
fault_day = 38
fault_hours = 5
```

![Figure 2](lesson.cs_images/cell-009-1.png)

### The best day, with storage

```ndsharp
var clip = Arange(days).Map(d => x[(24*(int)d)..(24*(int)d + 24)].Sum(v => Max(eta*v - 600, 0)));
var best = ArgMax(clip);
var free = x[(24*best)..(24*best + 24)].Map(v => eta*v);                      // kW the array could deliver
double soc = 0.0, B = 600;
double[] output = Zeros(24), store = Zeros(24), charged = Zeros(24), drawn = Zeros(24);
for (int h = 0; h < 24; h++)
{
    var hour = h + 1;
    var direct = Min(free[h], 600);
    var charge = Min((free[h] - direct)/0.97, (B - soc)/0.95);
    soc = soc + 0.95*charge;
    var discharge = 0.0;
    if (hour >= 19)
        discharge = Min(150, Min(soc*0.95, 600 - direct));
    soc = soc - discharge/0.95;
    output[h] = direct + 0.97*discharge; store[h] = soc; charged[h] = charge; drawn[h] = discharge;
}
var clipped_kWh = free.Sum(v => Max(v - 600, 0));
var recovered_kWh = 0.97*drawn.Sum();
var peakCurrent_A = 2*output.Max()*1e3/(3*325);
Console.WriteLine($"clipped_kWh = {clipped_kWh:F4}");
Console.WriteLine($"recovered_kWh = {recovered_kWh:F4}");
Console.WriteLine($"peakCurrent_A = {peakCurrent_A:F4}");
```

```text
clipped_kWh = 127.0962
recovered_kWh = 114.7043
peakCurrent_A = 1230.7692
```

```ndsharp
NewFigure(6.2, 5.2);
var hours = Arange(24);
Subplot(2, 1, 1); Plot(hours, free, "#8c8c8c", 2, "--", "array"); Plot(hours, output, Orange, 2, label: "to the grid, with battery"); Plot(hours, P[(24*best)..(24*best + 24)], Blue, style: "o", label: "data, without"); YLabel("kW"); Title("One day"); Legend();
Subplot(2, 1, 2); Plot(hours, store, Blue, 2); YLabel("kWh stored"); XLabel("hour");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-012-1.png)

### Three time scales

```ndsharp
// the hour around the cloud of chapter 17.4: second by second against one value for the hour
double ns = 20*60;
var levels = Arange(100, 1001, 50);
var Pm = levels.Map(level =>
{
    var (v, i) = PvCurve(level, 45, ns);
    return v.Map(i, (a, b) => a*b).Max();
});
var t = Arange(3600);
var Gs = Interp(t, [0, 1220, 1224, 1249, 1255, 3599], [900, 900, 250, 250, 900, 900]);
var second_by_second = Interp(Gs, levels, Pm).Average();
var one_value = Interp(Gs.Average(), levels, Pm);
var difference = Abs(one_value/second_by_second - 1);
Console.WriteLine($"second_by_second = {second_by_second:F4}");
Console.WriteLine($"one_value = {one_value:F4}");
Console.WriteLine($"difference = {difference:G4}");
```

```text
second_by_second = 4545.6143
one_value = 4545.9043
difference = 6.38E-05
```

## Check

The model fitted to the data finds the soiling rate, the cleaning day and the fault that the generator put in.

```ndsharp
Check(Abs(soiling_per_day - 0.0009) < 0.0003, "soiling");
Check(cleaning_day == 30 || cleaning_day == 29, "cleaning");
Check(fault_day == 38 && fault_hours == 5, "fault");
Check(rmse_kW < 10, "model");
Check(output.All(v => v <= 600 + 1e-9) && Abs(0.95*charged.Sum() - drawn.Sum()/0.95 - soc) < 1e-6, "storage");
Check(difference < 0.005, "time scales");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes, for these data: one efficiency and the temperature coefficient explain them to a few kilowatts, and what is left over is the soiling and the fault. An hourly value is enough for energy.

## Limits

- **Synthetic data**: the generator uses almost the same equation as the model, so the agreement says nothing about real plants. Measured data would be the real test.
- The battery rule is fixed; a market would choose the hours by price, and forecasts would matter.

## Exercises

1. Why fit $\eta$ instead of taking it from datasheets?
2. Three-phase peak current at 600 kW?
3. Where did the course models come from?

### Solutions

```ndsharp
Console.WriteLine("1.  it includes wiring, mismatch and dirt, known only from the plant");
Console.WriteLine($"2.  {2*600e3/(3*325):F0} A");
Console.WriteLine("3.  diode, converter, loop and Fourier: the threads of the whole course");
```

```text
1.  it includes wiring, mismatch and dirt, known only from the plant
2.  1231 A
3.  diode, converter, loop and Fourier: the threads of the whole course
```

## Summary

- Each model is checked against a finer one, and the coarsest against data.

**End of the course.** Back to the [plan of the course](../../../PLAN.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
