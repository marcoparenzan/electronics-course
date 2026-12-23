# 26.6 Printed circuit boards: traces, vias and loops

**Question.** A trace is a strip of copper of 35 µm: how wide must it be to carry an ampere without heating more than ten degrees, how much resistance and drop does it have, and how much more width does an inner layer need? How much inductance has a via, and how small is a decoupling loop on a board with a plane compared with the wires of a breadboard?

**You need:** [chapter 22.2](../../22-components-and-wiring/02-wires-gauge-resistance-and-ampacity/lesson.m.md) (wires, resistance and ampacity) and [chapter 26.4](../04-prototyping-and-its-parasitics/lesson.m.md) (the parasitics of a breadboard). **You get:** the width of a trace for a current and a temperature rise, its resistance and its drop, the resistance of a via, the inductance of a trace over a plane and of a via, and the decoupling loop with its impedance and its resonance with the capacitor.

## The circuit

A trace is a resistor of known geometry; a decoupling loop is the series of two vias, a short trace, and the capacitor, between the supply pin and the ground pin of a chip.

| Symbol | Meaning | Value |
|---|---|---|
| $t$ | copper thickness | 35 µm (1 oz), 70 µm (2 oz) |
| $\rho$ | resistivity of copper | 1.72·10⁻⁸ Ω·m |
| $\Delta T$ | allowed rise of the trace | 10 K |
| $k$ | coefficient of the empirical current formula | 0.048 external, 0.024 internal |
| $h$ | distance of the trace to the plane (4 layers) | 0.2 mm |
| via | length, diameter, plating | 1.6 mm, 0.3 mm, 25 µm |
| $C$ | decoupling capacitor | 100 nF |
| loop | two vias and a trace of 5 mm over the plane, width 1 mm | |

The formula of the current is an empirical fit used for boards (in the form of the IPC-2221 curves); the geometry values are **chosen for the lesson**.

```ndsharp
Schematic("A trace of a few tenths of an ohm in series with the load",
    "vsource 0,3 0,8 5 V",
    "wire 0,8 3,8",
    "resistor 3,8 7,8 R trace 0.164",
    "resistor 7,8 7,3 load",
    "wire 0,3 7,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Width for a current.** The empirical formula $I = k\,\Delta T^{0.44}A^{0.725}$ (with $A$ the area of the section in square mils and $I$ in amperes) gives

$$A = \left(\frac{I}{k\,\Delta T^{0.44}}\right)^{1/0.725},\qquad w = \frac{A}{t} \tag{1}$$

with 1 oz of copper = 1.378 mil = 35 µm, and 1 mil = 25.4 µm. An internal layer, which cannot lose heat to the air, has half of $k$.

**Resistance.** $R = \rho\,\ell/(w\,t)$ for a trace and $R = \rho\,h/(\pi d\,t_p)$ for the plating of a via.

**Inductance.** A trace of width $w$ at a distance $h$ over a plane has $L' \approx \mu_0h/w$ per unit length (for $w > h$), and a via of length $h$ and diameter $d$

$$L_{via} = \frac{\mu_0}{2\pi}\,h\left[\ln\frac{4h}{d} + 1\right] \tag{2}$$

The loop of the decoupling capacitor has an impedance $2\pi fL$ and a resonance with $C$ at $1/(2\pi\sqrt{LC})$.

## Compute

The width of the trace, its resistance, the via, and the loops of a board and of a breadboard.

```ndsharp
double mil = 25.4e-6, dT = 10;
double wid(double I, double k, double tm) => Math.Pow(I/(k*Math.Pow(dT, 0.44)), 1/0.725)/(tm/mil)*mil;
foreach (double I in new[] { 0.5, 1, 2, 3, 5 })
    Console.WriteLine($"{I:F1} A: external 1 oz {wid(I, 0.048, 35e-6)*1e3:F2} mm, internal 1 oz {wid(I, 0.024, 35e-6)*1e3:F2} mm, external 2 oz {wid(I, 0.048, 70e-6)*1e3:F2} mm");
double rho = 1.72e-8, t = 35e-6, w = 0.3e-3, len = 0.1, Rt = rho*len/(w*t);
Console.WriteLine($"trace of {len*100:F0} cm x {w*1e3:F1} mm x 1 oz: {len/w:F0} squares, {Rt:F3} ohm ({rho/t*1e3:F2} mohm per square); at 1 A: {Rt*1e3:F0} mV and {Rt*1e3:F0} mW");
double Rv = rho*1.6e-3/(Math.PI*0.3e-3*25e-6);
Console.WriteLine($"via of 0.3 mm through 1.6 mm: {Rv*1e3:F2} mohm; three of them in parallel for 3 A: {Rv/3*1e3:F2} mohm, {3*Rv/3*1e3:F1} mV");
double mu0 = 4e-7*Math.PI, h = 0.2e-3, wp = 1e-3, Lp = mu0*h/wp, Lv = mu0/(2*Math.PI)*1.6e-3*(Math.Log(4*1.6e-3/0.3e-3) + 1), Lloop = 2*Lv + Lp*5e-3*1;
Console.WriteLine($"trace over a plane: {Lp*1e6:F2} nH per mm; via: {Lv*1e9:F2} nH; loop (two vias and 5 mm): {Lloop*1e9:F2} nH");
double C = 100e-9;
foreach (var (L, nmq) in new[] { (Lloop, "board with a plane"), (100e-9, "breadboard wire, 100 nH") })
    Console.WriteLine($"{nmq,-24}: {L*1e9:F2} nH, impedance at 100 MHz {2*Math.PI*1e8*L:F2} ohm, resonance with 100 nF {1/(2*Math.PI*Math.Sqrt(L*C))*1e-6:F1} MHz, bounce for 20 mA in 2 ns {L*0.02/2e-9*1e3:F0} mV");
double[] Ia = Logspace(Math.Log10(0.3), Math.Log10(6), 40);
NewFigure();
Loglog(Ia, Ia.Map(i => wid(i, 0.048, 35e-6)*1e3), Blue, 2, label: "external, 1 oz");
Loglog(Ia, Ia.Map(i => wid(i, 0.024, 35e-6)*1e3), Orange, 2, label: "internal, 1 oz");
Loglog(Ia, Ia.Map(i => wid(i, 0.048, 70e-6)*1e3), "#8c8c8c", 2, label: "external, 2 oz");
XLabel("current (A)"); YLabel("trace width (mm)"); Title("Width for a rise of 10 K"); Legend();
ShowFigure();
```

```text
0.5 A: external 1 oz 0.12 mm, internal 1 oz 0.30 mm, external 2 oz 0.06 mm
1.0 A: external 1 oz 0.30 mm, internal 1 oz 0.78 mm, external 2 oz 0.15 mm
2.0 A: external 1 oz 0.78 mm, internal 1 oz 2.03 mm, external 2 oz 0.39 mm
3.0 A: external 1 oz 1.37 mm, internal 1 oz 3.56 mm, external 2 oz 0.68 mm
5.0 A: external 1 oz 2.77 mm, internal 1 oz 7.19 mm, external 2 oz 1.38 mm
trace of 10 cm x 0.3 mm x 1 oz: 333 squares, 0.164 ohm (0.49 mohm per square); at 1 A: 164 mV and 164 mW
via of 0.3 mm through 1.6 mm: 1.17 mohm; three of them in parallel for 3 A: 0.39 mohm, 1.2 mV
trace over a plane: 0.25 nH per mm; via: 1.30 nH; loop (two vias and 5 mm): 3.86 nH
board with a plane      : 3.86 nH, impedance at 100 MHz 2.42 ohm, resonance with 100 nF 8.1 MHz, bounce for 20 mA in 2 ns 39 mV
breadboard wire, 100 nH : 100.00 nH, impedance at 100 MHz 62.83 ohm, resonance with 100 nF 1.6 MHz, bounce for 20 mA in 2 ns 1000 mV
```

![Figure 2](lesson.cs_images/cell-004-1.png)

For a rise of 10 K, 1 A needs **0.30 mm** of external 1 oz copper, 2 A 0.78 mm, 3 A 1.37 mm and 5 A 2.77 mm; an *internal* layer needs 2.6 times more (3 A: 3.56 mm) and 2 oz of copper half the width (3 A: 0.68 mm). A trace of 10 cm and 0.3 mm is 333 squares of 0.49 mΩ, **0.164 Ω**: 164 mV and 164 mW at 1 A. A via of 0.3 mm through 1.6 mm has 1.17 mΩ of plating (three in parallel: 0.39 mΩ, 1.2 mV at 3 A). Over a plane at 0.2 mm a trace of 1 mm has 0.25 nH/mm, a via **1.30 nH**, and the decoupling loop of two vias and 5 mm of trace **3.86 nH**: 2.42 Ω at 100 MHz, a resonance with 100 nF at 8.1 MHz and a bounce of **39 mV** for 20 mA in 2 ns. The wire of a breadboard with 100 nH has 63 Ω at 100 MHz, resonates at 1.6 MHz and bounces by **1000 mV**.

## Check

```ndsharp
Check(Abs(wid(1, 0.048, 35e-6)*1e3 - 0.30) < 0.01 && Abs(wid(3, 0.048, 35e-6)*1e3 - 1.37) < 0.01 && Abs(wid(3, 0.048, 70e-6)*1e3 - 0.68) < 0.01, "widths");
Check(Abs(wid(3, 0.024, 35e-6)/wid(3, 0.048, 35e-6) - Math.Pow(2, 1/0.725)) < 1e-9 && Abs(wid(1, 0.048, 70e-6)*2/wid(1, 0.048, 35e-6) - 1) < 1e-9, "internal and thick copper");
Check(Abs(Rt - 0.1637) < 0.001 && Abs(Rv*1e3 - 1.17) < 0.01, "resistances");
Check(Abs(Lv*1e9 - 1.30) < 0.01 && Abs(Lloop*1e9 - 3.86) < 0.01 && Abs(Lp*1e6 - 0.2513) < 0.001, "inductances");
Check(Abs(1/(2*Math.PI*Math.Sqrt(Lloop*C))*1e-6 - 8.1) < 0.05 && Abs(Lloop*0.02/2e-9 - 0.0386) < 0.001, "loop");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The width of a trace follows the current and the heating that is accepted: a third of a millimetre for an ampere, about 1.4 mm for three, 2.6 times more in an internal layer and half with the copper of 70 µm; the resistance is a fraction of an ohm per ten centimetres (0.49 mΩ per square), so a long thin trace is a resistor that drops tenths of a volt and has to be counted. The inductance matters more than the resistance for fast signals: a trace over a plane has a quarter of a nanohenry per millimetre, a via 1.3 nH, and a decoupling loop of 4 nH is a factor of 26 below the 100 nH of a breadboard wire, which is why the same gate bounces its supply by 39 mV on the board and by a volt on the breadboard. The rules of layout (capacitor at the pin, short vias, a plane unbroken under the signals) are this arithmetic.

## Limits

- The formula of the current is a fit for a rise of the trace in free air, for long traces; short traces, a ground plane near, thermal relief, and the copper of the pads change it a lot, and the current of a fuse-like failure is much larger than that of a safe heating.
- The clearance between traces for a voltage (creepage and clearance) is a separate design rule, set by the working voltage, the pollution and the standard, not by the current; it is the one that sets the width of the slot between the mains and the low voltage.
- The inductance of a trace over a plane is the formula of a parallel strip, valid only for a trace wider than the distance to the plane; the loop of a real capacitor adds its own mounting (the pads, the ESL of the part, chapter 22.10).
- Resistivity rises with temperature (0.39 % per kelvin), so the drop at a hot trace is larger than the number here.
- A plane is not a short circuit: the return current of a fast signal follows under the trace, and a slot or a gap in the plane forces it around (a larger loop, more radiation).

## Exercises

1. What width does 4 A need on an external 1 oz layer for a rise of 20 K?
2. What is the resistance of 5 cm of a trace 0.5 mm wide, 1 oz?
3. What is the inductance of a via of 1.0 mm length and 0.25 mm diameter?

### Solutions

1. $A = (4/(0.048\cdot20^{0.44}))^{1.379} = (4/0.1795)^{1.379} = 22.3^{1.379} = 72$ mil² (the arithmetic of the code gives the same), and $w = 72/1.378 = 52$ mil $= 1.3$ mm.
2. $1.72\cdot10^{-8}\cdot0.05/(0.5\cdot10^{-3}\cdot35\cdot10^{-6}) = 49$ mΩ.
3. $L = 2\cdot10^{-7}\cdot10^{-3}[\ln(16) + 1] = 0.75$ nH.
