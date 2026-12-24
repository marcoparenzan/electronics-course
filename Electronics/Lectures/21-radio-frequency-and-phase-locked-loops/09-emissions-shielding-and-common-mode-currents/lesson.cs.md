# 21.9 Electromagnetic compatibility: emissions, common-mode currents and shielding

**Question.** A digital board with a clock of tens of megahertz radiates: how strong is the field of a small current loop, and how strong is the field of a cable that carries a tiny common-mode current? Which one decides if the product passes the limit? How much does a shield with a hole attenuate, and what does a ferrite on the cable do?

**You need:** [chapter 19.4](../../19-lines-coupling-and-decoupling/04-coupling-between-circuits/lesson.m.md) (coupling between circuits) and [chapter 22.4](../../22-components-and-wiring/04-grounds-and-returns/lesson.m.md) (grounds and returns). **You get:** the field of a differential-mode loop and of a common-mode cable at 30 to 200 MHz against a limit, the shielding effectiveness of a metal sheet (absorption) and of a slot, and the effect of a common-mode choke.

## The circuit

A board with a loop of signal and return current and a cable attached to it; the field is measured at 3 m.

| Symbol | Meaning | Value |
|---|---|---|
| $A$, $I_{dm}$ | loop area, differential current | 10 cm², 20 mA |
| $L$, $I_{cm}$ | cable length, common-mode current | 1 m, 1 µA and 10 µA |
| $r$ | distance | 3 m |
| limit | radiated emission, 30 to 230 MHz | 40 dBµV/m at 3 m |
| shield | copper, thickness; slot | 0.1 mm; 30 mm |

The limit is **chosen for the lesson** as a round number of the order of those of the standards (the real limit depends on the standard, the class and the distance); the currents are chosen to show the orders of magnitude.

## Equations

**Small loop (differential mode).** For a loop of area $A$ (m²) with a current $I$ (A) at $f$ (Hz), the maximum field at a distance $r$ (m) is

$$E_{dm} = 1.316\cdot10^{-14}\,\frac{f^2AI}{r}\quad[\mathrm{V/m}] \tag{1}$$

**Short cable (common mode).** A cable of length $L \ll \lambda$ with a common-mode current $I_{cm}$ radiates

$$E_{cm} = 1.26\cdot10^{-6}\,\frac{f\,L\,I_{cm}}{r}\quad[\mathrm{V/m}] \tag{2}$$

and the field in dB µV/m is $20\log_{10}(E\cdot10^6)$.

**Shielding.** Absorption in a sheet of thickness $t$ with the skin depth $\delta = 66\,\mu\mathrm{m}/\sqrt{f_{\mathrm{MHz}}}$ (copper) is $A_{dB} = 8.69\,t/\delta$; a slot of length $l$ limits the shield to $SE = 20\log_{10}(\lambda/2l)$.

**Choke.** A common-mode impedance $Z_c$ in series with the cable current loop of impedance $Z_0$ reduces the current by $20\log_{10}|1 + Z_c/Z_0|$.

## Compute

```ndsharp
double A = 10e-4, idm = 20e-3, L = 1, r = 3; int lim = 40;
Func<double, double> dbuv = e => 20*Math.Log10(e*1e6);
Console.WriteLine("f (MHz)   E_dm (dBuV/m)   E_cm 1 uA   E_cm 10 uA   limit");
foreach (var fm in new[] { 30.0, 60, 100, 200 })
{
    var f = fm*1e6;
    var edm = 1.316e-14*f*f*A*idm/r;
    var e1 = 1.26e-6*f*L*1e-6/r; var e10 = 1.26e-6*f*L*10e-6/r;
    Console.WriteLine($"{fm,8:0}   {dbuv(edm),13:0.0}   {dbuv(e1),9:0.0}   {dbuv(e10),10:0.0}   {lim,5}");
}
double f0 = 100e6, edm0 = 1.316e-14*f0*f0*A*idm/r;
Console.WriteLine($"half the loop area: {dbuv(edm0) - dbuv(edm0/2):0.0} dB less");
Console.WriteLine();
foreach (var fm in new[] { 1.0, 10, 100, 1000 })
{
    var d = 66/Math.Sqrt(fm)*1e-6;
    Console.WriteLine($"copper 0.1 mm at {fm,4:0} MHz: skin depth {d*1e6:0.00} um, absorption {8.69*0.1e-3/d:0} dB");
}
double lam = 3e8/100e6;
foreach (var sl in new[] { 0.01, 0.03, 0.1, 0.5 })
    Console.WriteLine($"slot {sl*1e3:0} mm at 100 MHz: SE = {20*Math.Log10(lam/(2*sl)):0.0} dB");
double zc = 500, z0 = 150;
Console.WriteLine($"common-mode choke of {zc:0} ohm in {z0:0} ohm: {20*Math.Log10(Math.Abs(1 + zc/z0)):0.0} dB less current");
var fv = Arange(30, 231.0, 5);
NewFigure();
Plot(fv, fv.Map(x => dbuv(1.316e-14*x*1e6*x*1e6*A*idm/r)), "#2a78d6", 2, label: "loop");
Plot(fv, fv.Map(x => dbuv(1.26e-6*x*1e6*L*10e-6/r)), "#eb6834", 2, label: "cable 10 uA");
Plot(fv, fv.Map(x => (double)lim), "#8c8c8c", 1, label: "limit");
XLabel("frequency (MHz)"); YLabel("field at 3 m (dBuV/m)");
Title("Loop and cable emissions against the limit");
ShowFigure();
```

```text
f (MHz)   E_dm (dBuV/m)   E_cm 1 uA   E_cm 10 uA   limit
      30            37.9        22.0         42.0      40
      60            50.0        28.0         48.0      40
     100            58.9        32.5         52.5      40
     200            70.9        38.5         58.5      40
half the loop area: 6.0 dB less

copper 0.1 mm at    1 MHz: skin depth 66.00 um, absorption 13 dB
copper 0.1 mm at   10 MHz: skin depth 20.87 um, absorption 42 dB
copper 0.1 mm at  100 MHz: skin depth 6.60 um, absorption 132 dB
copper 0.1 mm at 1000 MHz: skin depth 2.09 um, absorption 416 dB
slot 10 mm at 100 MHz: SE = 43.5 dB
slot 30 mm at 100 MHz: SE = 34.0 dB
slot 100 mm at 100 MHz: SE = 23.5 dB
slot 500 mm at 100 MHz: SE = 9.5 dB
common-mode choke of 500 ohm in 150 ohm: 12.7 dB less current
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The loop of 10 cm² with 20 mA gives 37.9 dBµV/m at 30 MHz (under the limit of 40), then 50.0, 58.9 and **70.9 dBµV/m** at 60, 100 and 200 MHz: the field grows as $f^2$ (40 dB per decade), and half the area gives 6.0 dB less. A common-mode current of **1 µA** on a cable of 1 m gives 22.0 to 38.5 dBµV/m (it passes) and **10 µA** gives 42.0 to 58.5 (it fails in the whole band): a current a thousand times smaller than the signal current is enough. A copper sheet of 0.1 mm absorbs 13, 42 and 132 dB at 1, 10 and 100 MHz (the skin depth is 66, 20.9 and 6.6 µm), and a slot of 30 mm limits the shield at 100 MHz to **34.0 dB** (43.5, 23.5 and 9.5 dB for 10, 100 and 500 mm). A common-mode choke of 500 Ω in a loop of 150 Ω lowers the cable current by **12.7 dB**.

## Check

```ndsharp
double ff = 100e6;
Check(Abs(dbuv(1.316e-14*ff*ff*A*idm/r) - 58.9) < 0.05 && Abs(dbuv(1.316e-14*60e6*60e6*A*idm/r) - 50.0) < 0.05, "loop");
Check(Abs(dbuv(1.26e-6*ff*L*1e-6/r) - 32.5) < 0.05 && Abs(dbuv(1.26e-6*30e6*L*1e-6/r) - 22.0) < 0.05 && dbuv(1.26e-6*30e6*L*10e-6/r) > lim, "cable");
Check(Abs(8.69*0.1e-3/(66/Math.Sqrt(100)*1e-6) - 131.7) < 0.2 && Abs(20*Math.Log10(lam/(2*0.03)) - 34.0) < 0.05, "shield");
Check(Abs(20*Math.Log10(1 + zc/z0) - 12.7) < 0.05 && Abs(dbuv(edm0) - dbuv(edm0/2) - 6.02) < 0.01, "choke and area");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Radiation is dominated by what the designer does not see: the differential loop radiates with $f^2A$ and is cured by reducing the area (6 dB for each halving, a ground plane under the signal), but the cable carries a tiny **common-mode current** that the schematic has no name for, 1 to 10 µA, and radiates like an antenna: a factor ten in that current is 20 dB and the difference between a pass and a fail. The cure is to stop the current from leaving the board (a filter or a choke at the connector, a continuous ground, a shield bonded 360° to the chassis) more than to shield the board itself. A shield is as good as its worst opening: 132 dB of absorption at 100 MHz is irrelevant when a slot of 30 mm gives 34 dB.

## Limits

- The two formulas are far-field estimates for electrically small structures, the maximum over the angle and the ground reflection; the real value depends on the geometry and the test site, and measurements are the reference.
- The same current at all frequencies is not realistic: the spectrum of a clock falls with the harmonic number (20 or 40 dB per decade above the corner), which lowers the loop field at the high frequencies.
- The limit and the distance are chosen; the real standards also limit the conducted emissions on the mains and require immunity to fields, ESD and surges (chapter 23.5).
- The absorption is the loss in the sheet only; the reflection loss, the thickness of real foils, the seams, the cable holes and the resonances of the box are where shields fail.
- The choke has a given impedance at one frequency; it saturates with a large current and its value falls at high frequency.

## Exercises

1. What loop area gives 40 dBµV/m at 100 MHz with the same current at 3 m?
2. What common-mode current gives 40 dBµV/m at 100 MHz for the cable of 1 m?
3. What choke impedance gives 20 dB with a loop impedance of 150 Ω?

### Solutions

1. $A \propto E$: 58.9 − 40 = 18.9 dB less, so $A = 10\,\mathrm{cm}^2/8.8 = 1.1\,\mathrm{cm}^2$.
2. 32.5 dBµV/m for 1 µA, so $10^{(40 - 32.5)/20}\cdot1\,\mu\mathrm{A} = 2.4\,\mu$A.
3. $1 + Z_c/150 = 10$, so $Z_c = 1\,350$ Ω.
