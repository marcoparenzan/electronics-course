# 23.6 Reverse-polarity protection: diode, Schottky or MOSFET

**Question.** Somebody will connect the battery the wrong way round. A diode in series stops the reverse current, but costs a drop and heat; a Schottky costs less; a P-channel MOSFET almost nothing. How much power and voltage does each one cost at each current, at 12 V and from a single lithium cell, and what does the MOSFET need to be safe?

**You need:** [lesson 5.8](../../05-diodes/08-diode-models-compared/lesson.m.md) (diode models) and [lesson 6.7](../../06-transistors/07-mosfet-switch-and-cmos-inverter/lesson.m.md) (the MOSFET as a switch). **You get:** the drop and the loss of the three solutions for currents from 0.1 A to 5 A, the efficiency they leave from 12 V and from 3.7 V, the temperature rise of the diode, and the gate clamp of the MOSFET.

## The circuit

A supply (a 12 V battery or a 3.7 V lithium cell) feeds a load through a protection element in the positive line: (a) a silicon diode, (b) a Schottky diode, (c) a P-channel MOSFET with its drain to the supply, its source to the load and its gate to ground through a resistor, with a zener between gate and source.

| Symbol | Meaning | Value |
|---|---|---|
| silicon diode | drop | 0.7 V + 0.05 Ω·I |
| Schottky | drop | 0.35 V + 0.04 Ω·I |
| P-MOSFET | on resistance at $V_{GS} = -10$ V | 20 mΩ (60 mΩ at −3.7 V) |
| $R_{\theta}$ | thermal resistance of a small diode package | 60 K/W |
| gate | zener, gate resistor | 12 V, 100 kΩ |
| supply | | 12 V and 3.7 V |

The values are **chosen for the lesson**.

## Equations

**Diode:** a drop $V_F = V_0 + r I$ and a loss $P = V_F I$.

**MOSFET:** with the supply the right way round the body diode conducts first, the gate is pulled to ground, $V_{GS} = -V_{in}$ and the channel turns on, shorting the diode: the loss is

$$P = R_{on} I^2 \tag{1}$$

With the supply reversed, $V_{GS} = +V_{in}$ keeps the P-channel off and the body diode is reversed: no current flows.

**Efficiency** of the protection: $\eta = (V_{in} - V_{drop})/V_{in}$.

**Temperature:** $\Delta T = R_\theta P$.

**Gate clamp.** The gate tolerates about ±20 V: above that, the zener clamps $V_{GS}$ and the resistor limits its current, $I_z = (V_{in} - V_Z)/R_g$.

## Compute

```ndsharp
Console.WriteLine("I (A)   Si drop (V)  loss (W)   Schottky drop (V)  loss (W)   MOSFET drop (mV)  loss (mW)");
foreach (var I in new[] { 0.1, 0.5, 1, 2, 5 })
{
    var vs = 0.7 + 0.05*I; var vk = 0.35 + 0.04*I; var vm = 0.02*I;
    Console.WriteLine($"{I,-6:0.##}  {vs,-11:0.000}  {vs*I,-8:0.000}   {vk,-17:0.000}  {vk*I,-8:0.000}   {vm*1e3,-16:0.0}  {0.02*I*I*1e3:0.0}");
}
Console.WriteLine();
Console.WriteLine("efficiency of the protection at 1 A: from 12 V and from 3.7 V (MOSFET at 60 mohm)");
Console.WriteLine($"silicon  {100*(12 - 0.75)/12:0.0} %   {100*(3.7 - 0.75)/3.7:0.0} %");
Console.WriteLine($"Schottky {100*(12 - 0.39)/12:0.0} %   {100*(3.7 - 0.39)/3.7:0.0} %");
Console.WriteLine($"MOSFET   {100*(12 - 0.02)/12:0.00} %  {100*(3.7 - 0.06)/3.7:0.00} %");
Console.WriteLine();
Console.WriteLine($"temperature rise at 2 A: silicon {60*(0.8*2):0} K, Schottky {60*(0.43*2):0} K, MOSFET {60*0.02*4:0.0} K");
foreach (var Vin in new[] { 12, 24, 48 })
{
    if (Vin > 12) Console.WriteLine($"gate at {Vin} V: zener clamps VGS to -12 V, zener current {(Vin - 12)/100e3*1e3:0.00} mA");
    else Console.WriteLine($"gate at {Vin} V: VGS = -{Vin} V, no clamp needed");
}
var Iv = Linspace(0.05, 5, 100);
NewFigure();
Semilogy(Iv, Iv.Map(i => (0.7 + 0.05*i)*i), "#8c8c8c", 2, label: "silicon");
Semilogy(Iv, Iv.Map(i => (0.35 + 0.04*i)*i), "#eb6834", 2, label: "Schottky");
Semilogy(Iv, Iv.Map(i => 0.02*i*i), "#2a78d6", 2, label: "P-MOSFET");
XLabel("load current (A)"); YLabel("loss (W)");
Title("Loss of the protection: silicon (gray), Schottky (orange), P-MOSFET (blue)");
ShowFigure();
```

```text
I (A)   Si drop (V)  loss (W)   Schottky drop (V)  loss (W)   MOSFET drop (mV)  loss (mW)
0.1     0.705        0.071      0.354              0.035      2.0               0.2
0.5     0.725        0.363      0.370              0.185      10.0              5.0
1       0.750        0.750      0.390              0.390      20.0              20.0
2       0.800        1.600      0.430              0.860      40.0              80.0
5       0.950        4.750      0.550              2.750      100.0             500.0

efficiency of the protection at 1 A: from 12 V and from 3.7 V (MOSFET at 60 mohm)
silicon  93.8 %   79.7 %
Schottky 96.8 %   89.5 %
MOSFET   99.83 %  98.38 %

temperature rise at 2 A: silicon 96 K, Schottky 52 K, MOSFET 4.8 K
gate at 12 V: VGS = -12 V, no clamp needed
gate at 24 V: zener clamps VGS to -12 V, zener current 0.12 mA
gate at 48 V: zener clamps VGS to -12 V, zener current 0.36 mA
```

![Figure 1](lesson.cs_images/cell-002-1.png)

At 1 A the silicon diode drops 0.750 V and burns **0.750 W**, the Schottky 0.390 V and 0.390 W, the MOSFET 20 mV and **20 mW**; at 5 A the figures are 4.75 W, 2.75 W and 0.5 W. From 12 V the protection costs 6.2 % with silicon, 3.2 % with a Schottky and 0.17 % with the MOSFET; from a 3.7 V cell the silicon diode takes **20.3 %** of the voltage (79.7 % left), the Schottky 10.5 % and the MOSFET 1.6 % even with its higher resistance at low gate voltage. At 2 A a small diode package would rise 96 K (silicon) or 52 K (Schottky), the MOSFET 4.8 K. From 24 V or 48 V the zener clamps the gate at −12 V with 0.12 mA or 0.36 mA.

## Check

```ndsharp
Check(Abs((0.7 + 0.05*1)*1 - 0.75) < 1e-12 && Abs(0.02*25 - 0.5) < 1e-12, "losses");
Check(Abs(100*(3.7 - 0.75)/3.7 - 79.7) < 0.05 && Abs(100*(3.7 - 0.06)/3.7 - 98.38) < 0.005, "efficiency");
Check(Abs(60*0.8*2 - 96) < 1e-9, "temperature");
Check(Abs((48 - 12)/100e3 - 0.36e-3) < 1e-12, "zener current");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A series diode is the simplest protection and is fine for small currents and high supply voltages (0.1 A from 12 V costs 70 mW); it becomes expensive as the current grows (the loss grows with the current and the drop) and unacceptable from a single cell, where 0.7 V is a fifth of the voltage. A Schottky halves the drop but leaks more when hot. A P-channel MOSFET placed "backwards" (its body diode in the direction of the current) turns itself on with the right polarity and off with the wrong one, and costs only $R_{on}I^2$: a tenth of the Schottky's loss at 2 A. It needs a gate clamp when the supply exceeds the rating of the gate, and at low voltage a part specified for a low $V_{GS}$. A fuse with a reverse diode across the supply (a crowbar that blows the fuse) is the other classic solution: no loss in normal use, but a fuse to replace.

## Limits

- The diodes are a drop plus a resistance; the real drop falls 2 mV/K as the diode warms, and the Schottky's reverse leakage doubles about every 10 K.
- The MOSFET's $R_{on}$ rises with the temperature (about +50 % at 100 °C) and depends strongly on $V_{GS}$ near the threshold.
- The MOSFET protection does not stop a current flowing *back* from a charged load capacitor into a falling supply; an "ideal diode" controller does.
- The temperature rise assumes a steady state in still air on a small pad; the copper of the board changes the thermal resistance a lot (lesson 15.16).
- Transients on a car supply (load dump, tens of volts) need a TVS as well (lesson 23.4).

## Exercises

1. What loss does a Schottky protection cause at 3 A?
2. Which on resistance keeps the MOSFET loss below 50 mW at 3 A?
3. What zener current flows at 36 V with a 47 kΩ gate resistor?

### Solutions

1. $(0.35 + 0.12)\cdot3 = 1.41$ W.
2. $R_{on} < 0.05/9 = 5.6$ mΩ.
3. $(36 - 12)/47\,\mathrm{k}\Omega = 0.51$ mA.
