# 16.12 Sizing an off-grid system: loads, panel, battery and controller

**Question.** A mountain hut has lights, a router, a small fridge and a phone charger, and no grid. How many watt-hours a day does it need, how large must the panel be to cover December, how large the battery for three cloudy days, and which charge controller current does it need?

**You need:** [lesson 16.1](../01-the-sun-as-a-source/lesson.m.md) (the sun as a source), [lesson 16.5](../05-maximum-power-point-tracking/lesson.m.md) (MPPT) and [lesson 16.6](../06-batteries/lesson.m.md) (batteries). **You get:** the daily energy of the loads, the panel peak power from the worst month's peak sun hours and the losses, the battery capacity for the autonomy with lead-acid and with lithium iron phosphate, the controller current, and the monthly balance of energy.

## The circuit

A panel, an MPPT charge controller, a 12 V battery and an inverter-free DC distribution to the loads.

| Load | Power | Hours per day |
|---|---|---|
| LED lights | 12 W | 5 h |
| router | 6 W | 24 h |
| fridge (average) | 15 W | 24 h |
| phone charging | 10 W | 2 h |

| Symbol | Meaning | Value |
|---|---|---|
| PSH | peak sun hours on the panel | 1.6 h (Dec) to 6.0 h (Jul) |
| $\eta$ | system losses (wiring, controller, battery round trip, heat) | 0.70 |
| autonomy | days without sun | 3 |
| DoD | usable depth of discharge | 50 % lead-acid, 80 % LiFePO₄ |
| battery | voltage | 12 V |

The values are **chosen for the lesson**; the monthly peak sun hours are a plausible profile for a site in the Alps, not measured data.

## Equations

**Daily energy:** $E = \sum P_i h_i$.

**Panel:** the energy produced per day is $P_{pk}\cdot\mathrm{PSH}\cdot\eta$, so to cover the worst month

$$P_{pk} = \frac{E}{\mathrm{PSH}_{min}\,\eta} \tag{1}$$

**Battery:** the capacity must cover the autonomy days within the usable depth of discharge:

$$C = \frac{E\cdot N_{days}}{V\cdot\mathrm{DoD}} \tag{2}$$

**Controller:** the output current at the battery voltage, with a margin of 25 % for cold, clear days: $I = 1.25\,P_{pk}/V$.

**Balance:** each month, production $P_{pk}\,\mathrm{PSH}\,\eta$ against the demand $E$.

## Compute

```ndsharp
var P = new[] { 12.0, 6, 15, 10 }; var h = new[] { 5.0, 24, 24, 2 };
double E = P.Zip(h, (a, b) => a*b).Sum();
Console.WriteLine($"daily energy: {E:0} Wh (lights {P[0]*h[0]}, router {P[1]*h[1]}, fridge {P[2]*h[2]}, phone {P[3]*h[3]})");
var psh = new[] { 1.6, 2.4, 3.6, 4.6, 5.3, 5.8, 6.0, 5.4, 4.2, 3.0, 1.8, 1.6 };
double eta = 0.70;
double Ppk = E/(psh.Min()*eta);
Console.WriteLine($"panel for the worst month (PSH {psh.Min():0.0} h): {Ppk:0} Wp");
double Cl = E*3/(12*0.5), Cf = E*3/(12*0.8);
Console.WriteLine($"battery for 3 days: lead-acid {Cl:0} Ah, LiFePO4 {Cf:0} Ah ({Cl*12/1e3:0.0} kWh and {Cf*12/1e3:0.0} kWh nominal)");
Console.WriteLine($"controller: {1.25*Ppk/12:0.0} A at 12 V");
Console.WriteLine();
var mn = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
Console.WriteLine("month  PSH (h)  production (Wh/day)  surplus (Wh/day)");
for (int m = 0; m < 12; m++)
{
    var pr = Ppk*psh[m]*eta;
    Console.WriteLine($"{mn[m],-5}  {psh[m],-7:0.0}  {pr,-19:0}  {pr - E:+0;-0}");
}
Console.WriteLine($"fridge share of the demand: {100*P[2]*h[2]/E:0} %");
var mo = Arange(1.0, 13.0, 1.0);
NewFigure();
Plot(mo, psh.Select(p => Ppk*p*eta).ToArray(), "#2a78d6", 2, label: "production");
Plot(mo, mo.Map(x => E), "#eb6834", 2, label: "demand");
XLabel("month"); YLabel("Wh per day");
Title("Production (blue) against demand (orange): sized for December");
ShowFigure();
```

```text
daily energy: 584 Wh (lights 60, router 144, fridge 360, phone 20)
panel for the worst month (PSH 1.6 h): 521 Wp
battery for 3 days: lead-acid 292 Ah, LiFePO4 183 Ah (3.5 kWh and 2.2 kWh nominal)
controller: 54.3 A at 12 V

month  PSH (h)  production (Wh/day)  surplus (Wh/day)
Jan    1.6      584                  +0
Feb    2.4      876                  +292
Mar    3.6      1314                 +730
Apr    4.6      1679                 +1095
May    5.3      1935                 +1351
Jun    5.8      2117                 +1533
Jul    6.0      2190                 +1606
Aug    5.4      1971                 +1387
Sep    4.2      1533                 +949
Oct    3.0      1095                 +511
Nov    1.8      657                  +73
Dec    1.6      584                  +0
fridge share of the demand: 62 %
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The loads need **584 Wh a day**, and the fridge alone takes 62 % of it (360 Wh), the router 144 Wh, the lights 60 Wh. To cover December and January, with 1.6 peak sun hours and 70 % of the energy reaching the loads, the panel must be **521 Wp**. Three days of autonomy need a 12 V battery of 292 Ah in lead-acid (half usable, 3.5 kWh nominal) or **182 Ah** in LiFePO₄ (80 % usable, 2.2 kWh). The controller must deliver 54.3 A at 12 V. The same panel produces 2 190 Wh a day in July, a surplus of 1 606 Wh: an off-grid system sized for winter wastes most of its summer energy.

## Check

```ndsharp
Check(E == 584, "daily energy");
Check(Abs(Ppk - 521.4) < 0.1, "panel");
Check(Abs(Cl - 292) < 1e-9 && Abs(Cf - 182.5) < 1e-9, "battery");
Check(Abs(1.25*Ppk/12 - 54.3) < 0.05, "controller");
Check(Abs(Ppk*6.0*eta - E - 1606) < 1, "summer surplus");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Size an off-grid system from the loads, in watt-hours per day, and from the *worst* month, not the average: the panel is the demand divided by the winter peak sun hours and by the losses, and the battery is the demand times the days of autonomy divided by the usable fraction of its capacity. Two practical consequences follow. First, the cheapest kilowatt-hour is the one not consumed: the fridge is two thirds of the demand, and a more efficient fridge (or a smaller one) shrinks the panel, the battery and the controller in proportion. Second, a winter-sized system has a large summer surplus, which can be accepted, used (a water heater as a dump load) or avoided with a backup generator for the few darkest weeks, which allows a much smaller panel. The lithium battery is smaller and lighter for the same autonomy because more of it is usable.

## Limits

- The peak sun hours are a profile chosen for the lesson; a real design uses the irradiation data of the site on the tilted plane (lesson 16.10), including snow and shading.
- The single factor of 0.70 lumps many losses; the battery efficiency depends on its chemistry and temperature, and a lead-acid battery loses capacity in the cold.
- The autonomy of three days is a choice; the risk of longer bad spells and the cost of running out decide it.
- The controller current also depends on the panel configuration (an MPPT controller converts a high panel voltage to the battery voltage) and on the limit of its input voltage in the cold.
- Inverter loads (230 V), surge currents of motors, and the cable sizing at 12 V (high currents, voltage drop, lesson 22.2) are not computed.

## Exercises

1. With a fridge of 8 W average instead of 15 W, what panel is needed?
2. What LiFePO₄ capacity gives five days of autonomy for the original loads?
3. With a generator for December and January only, what panel covers the other months?

### Solutions

1. $E = 416$ Wh, $P_{pk} = 416/(1.6\cdot0.7) = 371$ Wp.
2. $584\cdot5/(12\cdot0.8) = 304$ Ah.
3. The worst remaining month is November (1.8 h): $584/(1.8\cdot0.7) = 463$ Wp; February (2.4 h) would need only 348 Wp if November were also covered by the generator.
