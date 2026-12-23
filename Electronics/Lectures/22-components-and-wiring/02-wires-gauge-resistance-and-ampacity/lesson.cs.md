# 22.2 Wires: gauge, resistance and ampacity

**Question.** A load of 5 W at 12 V is 3 m from its supply; a heater of 10 Ω is 10 m from the 120 V outlet. Which gauge of wire do they need? What does "current capacity" of a wire mean, and what fixes it?

**You need:** [chapter 22.1](../01-conduction-from-electrons-to-ohms-law/lesson.m.md), [chapter 1.2](../../01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.m.md) and [chapter 15.16](../../15-power-electronics/16-heat/lesson.m.md). **You get:** the American wire gauge as a formula, the resistance per metre of every gauge, the heat balance of a wire in air that gives its ampacity, the voltage drop and the power lost in a run of wire, and the choice of the smallest gauge that satisfies both the heating and the drop.

## The circuit

A supply, two conductors (go and return) of length $\ell$ each, and a load.

| Symbol | Meaning | Value |
|---|---|---|
| $\rho_{20}$, $\alpha_T$ | copper | 1.72×10⁻⁸ Ω m, 0.39 %/K |
| $h$ | heat transfer from the wire to the air (convection and radiation together) | 15 W/m² K |
| $\Delta T_{max}$ | rise of the temperature allowed for the wire | 30 K |
| drop allowed | fraction of the supply voltage lost in the wires | 3 % |
| load 1 | 5 W at 12 V, 3.05 m (10 ft) away | |
| load 2 | 10 Ω heater at 120 V, 10 m away | |

The heat transfer coefficient and the limits are **chosen for the lesson** (a bare wire in still air, an illustration of the method); they are not the values of an electrical code, which also depend on the insulation, the bundling and the ambient temperature.

```ndsharp
Schematic("The two conductors have a resistance each: the load sees less than the supply",
    "vsource 0,3 0,7 V",
    "resistor 0,7 4,7 R_w (go)",
    "wire 4,7 8,7",
    "resistor 8,7 8,3 load",
    "resistor 0,3 4,3 R_w (return)",
    "wire 4,3 8,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Gauge.** The American wire gauge defines the diameter of the wire of number $n$ by 39 geometric steps between 0.127 mm (number 36) and 11.684 mm (number 0000, taken as $-3$):

$$d_n = 0.127\ \mathrm{mm}\times 92^{(36 - n)/39} \tag{1}$$

so that every 6 gauges halve the diameter (almost exactly), every 3 gauges halve the area and double the resistance.

**Resistance per metre** at the temperature $T$:

$$R'(T) = \frac{\rho_{20}[1 + \alpha_T(T - 20)]}{\pi d^2/4} \tag{2}$$

**Ampacity.** The wire dissipates $I^2R'$ per metre and exchanges $h\,\pi d\,\Delta T$ per metre with the air. At equilibrium with the rise $\Delta T$ (and $R'$ taken at the temperature reached):

$$I_{max} = \sqrt{\frac{h\,\pi d\,\Delta T}{R'(T_{amb} + \Delta T)}} \tag{3}$$

The heat generated goes as $d^{-2}$ per unit length and the surface as $d$: **$I_{max} \propto d^{3/2}$**. A wire twice as thick carries 2.8 times more.

**Voltage drop.** A run of length $\ell$ has $2\ell$ of conductor: $\Delta V = I\,R'\cdot2\ell$, and a power $I^2R'\cdot 2\ell$ is lost in the wires. The gauge to choose is the smallest section that satisfies **both** (3) and the drop allowed.

## Compute

The table of gauges, the two loads, and the choice of the gauge for each.

```ndsharp
double rho20 = 1.72e-8, aT = 0.0039, h = 15, dTmax = 30, Tamb = 25;
double Dmm(double n) => 0.127*Math.Pow(92, (36 - n)/39);
double Rp(double n, double T) => rho20*(1 + aT*(T - 20))/(Math.PI*Math.Pow(Dmm(n)*1e-3, 2)/4);
double Imax(double n) => Math.Sqrt(h*Math.PI*(Dmm(n)*1e-3)*dTmax/Rp(n, Tamb + dTmax));
Console.WriteLine("AWG   d (mm)   area (mm2)   R (ohm/1000 ft, 25 C)   ampacity (A)");
foreach (int n in new[] { 4, 8, 12, 18, 22, 24, 28 })
    Console.WriteLine($"{n,3}  {Dmm(n),7:F3}   {Math.PI*Dmm(n)*Dmm(n)/4,8:F3}   {Rp(n, 25)*304.8,10:F3}   {Imax(n),12:F2}");
Console.WriteLine($"every 6 gauges: diameter x{Dmm(12)/Dmm(18):F4}; every 3 gauges: resistance x{Rp(15, 20)/Rp(12, 20):F3}; ampacity ratio of 12 AWG to 18 AWG: {Imax(12)/Imax(18):F2} (d^1.5: {Math.Pow(Dmm(12)/Dmm(18), 1.5):F2})");
int Choose(double I, double V, double L, double dropmax)
{
    int n = -1;
    for (int g = 4; g <= 40; g += 2)
        if (I <= Imax(g) && I*Rp(g, 55)*2*L/V <= dropmax) n = g;
    return n;
}
double I1 = 5.0/12; int n1 = Choose(I1, 12, 3.05, 0.03);
double I2 = 120.0/10; int n2 = Choose(I2, 120, 10, 0.03);
Console.WriteLine($"load 1: {I1:F3} A: smallest even gauge {n1} (ampacity {Imax(n1):F2} A, drop {100*I1*Rp(n1, 55)*2*3.05/12:F2} %, loss {I1*I1*Rp(n1, 55)*2*3.05:F3} W)");
Console.WriteLine($"load 2: {I2:F1} A: smallest even gauge {n2} (ampacity {Imax(n2):F2} A, drop {100*I2*Rp(n2, 55)*2*10/120:F2} %, loss {I2*I2*Rp(n2, 55)*2*10:F3} W)");
int n3 = 22; double dT3 = 25*Rp(n3, 100)/(h*Math.PI*Dmm(n3)*1e-3);
Console.WriteLine($"22 AWG with 5 A: ampacity {Imax(n3):F2} A; the temperature rise would be {dT3:F0} K (and the resistance rises with it)");
double[] g = Arange(0, 41);
NewFigure();
Semilogy(g, g.Map(Imax), Blue, 2, label: "ampacity");
Semilogy(g, g.Map(x => Rp(x, 25)), Orange, 2, label: "resistance per metre");
XLabel("AWG number"); YLabel("A (blue), ohm per metre (orange)"); Title("Ampacity falls as d^1.5, resistance rises as d^-2"); Legend();
ShowFigure();
```

```text
AWG   d (mm)   area (mm2)   R (ohm/1000 ft, 25 C)   ampacity (A)
  4    5.189     21.151        0.253          89.09
  8    3.264      8.366        0.639          44.44
 12    2.053      3.309        1.615          22.16
 18    1.024      0.823        6.494           7.81
 22    0.644      0.326       16.419           3.89
 24    0.511      0.205       26.106           2.75
 28    0.321      0.081       66.005           1.37
every 6 gauges: diameter x2.0050; every 3 gauges: resistance x2.005; ampacity ratio of 12 AWG to 18 AWG: 2.84 (d^1.5: 2.84)
load 1: 0.417 A: smallest even gauge 24 (ampacity 2.75 A, drop 2.02 %, loss 0.101 W)
load 2: 12.0 A: smallest even gauge 14 (ampacity 15.65 A, drop 1.88 %, loss 27.054 W)
22 AWG with 5 A: ampacity 3.89 A; the temperature rise would be 57 K (and the resistance rises with it)
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The diameter of 12 AWG is 2.053 mm and its resistance 1.6 Ω per 1000 ft, the figure of the handbooks within 2 %. Its ampacity in free air at 30 K of rise is 22 A with these assumptions, and every step of 6 gauges changes it by $2^{1.5} = 2.8$. The 5 W load at 12 V (0.42 A over 3 m) needs 24 AWG, and heating is not the problem (the wire could carry 2.75 A): the *drop* is, 2 % of 12 V on 6.1 m of conductor, and a finer wire would pass 3 %. The heater, at 12 A, is chosen by the heating: 14 AWG (15.7 A) is the smallest gauge that carries it, and it loses 27 W over the 20 m of conductor, 1.9 % of the 1440 W. A 22 AWG wire with 5 A, beyond its ampacity of 3.9 A, would reach a rise of 57 K, almost twice the allowed one, and the rise grows faster than the current because the resistance rises with the temperature.

## Check

```ndsharp
Check(Abs(Dmm(12) - 2.053) < 0.002 && Abs(Dmm(36) - 0.127) < 1e-12 && Abs(Dmm(24) - 0.511) < 0.002, "(1)");
Check(Abs(Dmm(12)/Dmm(18) - 2) < 0.02 && Abs(Rp(15, 20)/Rp(12, 20) - 2) < 0.03, "six gauges halve d, three double R");
Check(Abs(Rp(12, 25)*304.8/1.588 - 1) < 0.03 && Abs(Rp(24, 25)*304.8/25.67 - 1) < 0.03, "against the handbook");
Check(Abs(Imax(12)/Imax(18) - Math.Pow(Dmm(12)/Dmm(18), 1.5)) < 0.2, "ampacity goes as d^1.5");
Check(I1*Rp(n1, 55)*2*3.05/12 <= 0.03 && I1 <= Imax(n1) && I2*Rp(n2, 55)*2*10/120 <= 0.03 && I2 <= Imax(n2), "both choices satisfy both limits");
Check(n1 > n2 && dT3 > 1.5*dTmax, "the heater needs the larger wire; 22 AWG overheats at 5 A");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The gauge number is a logarithmic scale of the diameter: 6 gauges halve it, 3 halve the area and double the resistance. The current a bare wire can carry in air is fixed by the balance of the $I^2R$ heat against the surface: it grows as $d^{3/2}$ (22 A for 12 AWG at 30 K of rise under the assumptions of the lesson), while the voltage drop depends on the resistance, that is on $d^{-2}$, and on the length. For short runs at high voltage the heating decides; for long runs at low voltage the drop does, and the gauge is the smaller number of the two.

## Limits

- The ampacity (3) holds for a bare or lightly insulated wire alone in still air. A wire in a bundle or in a conduit, or with thick insulation, cools much less and its safe current is a fraction of it; the values of an electrical code are lower and are the ones to use for mains wiring.
- The coefficient $h$ combines convection and radiation and depends on $\Delta T$ and on the diameter; 15 W/m² K is an average for the range of the lesson.
- The drop is for direct current or mains frequency; at higher frequency the skin effect (chapter 20.2) and the inductance of the loop (chapter 19.5) matter.
- Stranded wire has the area of the copper only: a "22 AWG" stranded wire has a little more resistance than the solid one.

## Exercises

1. What is the resistance per metre of 18 AWG at 20 °C and the drop for 2 A over 5 m (go and return)?
2. By how much does the ampacity change if the allowed rise is raised from 30 K to 60 K?
3. A wire of 1 mm diameter replaces one of 2 mm in the same run. By what factor do the heat generated and the voltage drop change?

### Solutions

1. $d = 1.024$ mm, $A = 0.823$ mm², $R' = 1.72\cdot10^{-8}/0.823\cdot10^{-6} = 0.0209$ Ω/m; the drop is $2\cdot0.0209\cdot10 = 0.42$ V ($2\ \mathrm{A}\times 0.0209\ \Omega/\mathrm{m}\times 10\ \mathrm m$).
2. $I_{max} \propto \sqrt{\Delta T/R'(T)}$: the rise doubles under the root, but $R'$ at 85 °C is 1.25 times that at 55 °C: $I$ rises by $\sqrt{2/1.10} \approx 1.35$ (roughly 35 % more).
3. The section is 4 times smaller: the resistance, the drop and the power lost are 4 times larger; with the same current the heat per unit length is 4 times larger, and the surface half, so the temperature rise is 8 times larger.
