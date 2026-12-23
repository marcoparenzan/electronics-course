# 22.3 Cables and connectors

**Question.** A coaxial cable has a core of 0.85 mm inside a shield of 2.95 mm, with polyethylene between. What is its impedance, how fast does a signal travel in it, and how much does it attenuate at 10 MHz, 100 MHz and 1 GHz? What does a connector add? And how do you join a 75 Ω cable to a 50 Ω one without a reflection?

**You need:** [chapter 19.1](../../19-lines-coupling-and-decoupling/01-when-a-wire-is-a-line/lesson.m.md), [chapter 19.3](../../19-lines-coupling-and-decoupling/03-matching-and-standing-waves/lesson.m.md), [chapter 20.2](../../20-machines-and-magnetics/02-losses-in-a-magnetic-part/lesson.m.md) (skin effect) and [chapter 22.2](../02-wires-gauge-resistance-and-ampacity/lesson.m.md). **You get:** the capacitance, inductance and impedance of a coaxial cable from its geometry, the velocity set by the dielectric, the two losses that grow with frequency (conductor and dielectric), the heating of a poor contact, and the resistive pad that matches two impedances.

## The circuit

A source, a length of coaxial cable and a load, with a connector in series, and a pad between two cables of different impedance.

| Symbol | Meaning | Value |
|---|---|---|
| $d$, $D$ | core diameter, inner diameter of the shield | 0.85 mm, 2.95 mm |
| $\varepsilon_r$, $\tan\delta$ | polyethylene | 2.25, 4×10⁻⁴ |
| $\rho$ | copper | 1.72×10⁻⁸ Ω m |
| $R_c$ | contact resistance of a good / a corroded connector | 5 mΩ / 100 mΩ |
| pad | 75 Ω cable to 50 Ω cable | |

The geometry and the loss tangent are **chosen for the lesson** (close to a common 50 Ω cable, not the figures of a catalogue); real cables also have a braided shield, a stranded core and a rougher surface, and lose more.

```ndsharp
Schematic("A cable, a connector and a load: the connector is a resistor in series",
    "vsource 0,3 0,7 V",
    "resistor 0,7 4,7 Z0 (cable)",
    "resistor 4,7 8,7 R_c (connector)",
    "resistor 8,7 8,3 load",
    "wire 0,3 8,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Per unit length** of a coaxial line, from the geometry:

$$C' = \frac{2\pi\varepsilon_0\varepsilon_r}{\ln(D/d)},\qquad L' = \frac{\mu_0}{2\pi}\ln\frac{D}{d} \tag{1}$$

$$Z_0 = \sqrt{\frac{L'}{C'}} = \frac{60}{\sqrt{\varepsilon_r}}\ln\frac{D}{d},\qquad v = \frac{1}{\sqrt{L'C'}} = \frac{c}{\sqrt{\varepsilon_r}} \tag{2}$$

The impedance depends on the *ratio* of the diameters, not on the size; the velocity depends only on the dielectric.

**Attenuation.** The conductor loss uses the skin resistance $R_s=\sqrt{\pi f\mu_0\rho}$ on the core and on the shield:

$$R' = \frac{R_s}{\pi}\left(\frac1d + \frac1D\right),\qquad \alpha_c = \frac{R'}{2Z_0}\ \text{(Np/m)} \tag{3}$$

and the dielectric loss, with the loss tangent $\tan\delta$:

$$\alpha_d = \frac{\pi f\sqrt{\varepsilon_r}\tan\delta}{c} \tag{4}$$

$\alpha_c$ grows as $\sqrt f$, $\alpha_d$ as $f$; in decibels, 8.686 times the sum.

**Contact.** A connector of resistance $R_c$ carrying $I$ dissipates $I^2R_c$ and drops $IR_c$, and a corroded contact grows hotter as it does.

**Pad.** To match $Z_1 > Z_2$ with the least loss, a series resistor $R_A$ and a shunt resistor $R_B$ (the L-pad):

$$R_B = Z_2\sqrt{\frac{Z_1}{Z_1 - Z_2}},\qquad R_A = \sqrt{Z_1(Z_1 - Z_2)} \tag{5}$$

so that $R_A + R_B\parallel Z_2 = Z_1$ and $R_B\parallel(R_A+Z_1) = Z_2$: both sides see their own impedance.

## Compute

The cable, the loss at three frequencies, the contact, and the pad.

```ndsharp
double c0 = 299792458, mu0 = 4e-7*Math.PI, e0 = 8.854e-12;
double d = 0.85e-3, D = 2.95e-3, er = 2.25, tand = 4e-4, rho = 1.72e-8;
double Cp = 2*Math.PI*e0*er/Math.Log(D/d), Lp = mu0/(2*Math.PI)*Math.Log(D/d);
double Z0 = Math.Sqrt(Lp/Cp), Z0f = 60/Math.Sqrt(er)*Math.Log(D/d), v = 1/Math.Sqrt(Lp*Cp);
Console.WriteLine($"C = {Cp*1e12:F1} pF/m, L = {Lp*1e9:F1} nH/m, Z0 = {Z0:F2} ohm (formula {Z0f:F2}), v = {v:E3} m/s = {v/c0:F3} c");
double Ac(double f) => 8.686*Math.Sqrt(Math.PI*f*mu0*rho)/Math.PI*(1/d + 1/D)/(2*Z0)*100;
double Ad(double f) => 8.686*Math.PI*f*Math.Sqrt(er)*tand/c0*100;
foreach (double fr in new[] { 1e7, 1e8, 1e9 })
    Console.WriteLine($"{fr/1e6,6:F0} MHz: conductor {Ac(fr),6:F2} dB/100 m, dielectric {Ad(fr),5:F2} dB/100 m, total {Ac(fr) + Ad(fr),6:F2} dB/100 m");
double Rc1 = 0.005, Rc2 = 0.1, I = 10;
Console.WriteLine($"contact at {I:G} A: good {I*I*Rc1:F2} W ({1e3*I*Rc1:F0} mV), corroded {I*I*Rc2:F1} W ({1e3*I*Rc2:F0} mV): ratio {Rc2/Rc1:F0}");
double Z1 = 75, Z2 = 50;
double RB = Z2*Math.Sqrt(Z1/(Z1 - Z2)), RA = Math.Sqrt(Z1*(Z1 - Z2));
double Zin1 = RA + RB*Z2/(RB + Z2), Zin2 = RB*(RA + Z1)/(RB + RA + Z1);
double Vs = 2, Ipad = Vs/(Z1 + Zin1);
double Pload = Math.Pow(Ipad*RB*Z2/(RB + Z2), 2)/Z2, Pav = Vs*Vs/(4*Z1);
double loss = 10*Math.Log10(Pav/Pload);
double G = (Z1 - Z2)/(Z1 + Z2);
Console.WriteLine($"pad {Z1:G} -> {Z2:G} ohm: RA = {RA:F2}, RB = {RB:F2}; from the 75 side {Zin1:F2} ohm, from the 50 side {Zin2:F2} ohm; loss {loss:F2} dB");
Console.WriteLine($"without the pad: |Gamma| = {G:F3} (VSWR {(1 + G)/(1 - G):F2}), return loss {-20*Math.Log10(G):F1} dB");
double[] f = Logspace(6, 10, 100);
NewFigure();
Loglog(f, f.Map(Ac), Blue, 2, label: "conductor");
Loglog(f, f.Map(Ad), Orange, 2, label: "dielectric");
Loglog(f, f.Map(x => Ac(x) + Ad(x)), "#8c8c8c", 1.5, label: "total");
XLabel("frequency (Hz)"); YLabel("attenuation (dB / 100 m)"); Title("The conductor loss goes as sqrt(f), the dielectric as f"); Legend();
ShowFigure();
```

```text
C = 100.6 pF/m, L = 248.9 nH/m, Z0 = 49.74 ohm (formula 49.77), v = 1.999E+008 m/s = 0.667 c
    10 MHz: conductor   3.47 dB/100 m, dielectric  0.05 dB/100 m, total   3.53 dB/100 m
   100 MHz: conductor  10.98 dB/100 m, dielectric  0.55 dB/100 m, total  11.52 dB/100 m
  1000 MHz: conductor  34.71 dB/100 m, dielectric  5.46 dB/100 m, total  40.17 dB/100 m
contact at 10 A: good 0.50 W (50 mV), corroded 10.0 W (1000 mV): ratio 20
pad 75 -> 50 ohm: RA = 43.30, RB = 86.60; from the 75 side 75.00 ohm, from the 50 side 50.00 ohm; loss 5.72 dB
without the pad: |Gamma| = 0.200 (VSWR 1.50), return loss 14.0 dB
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The cable has $Z_0 = 49.7$ Ω (the handbook "50 Ω"), 100.6 pF and 249 nH per metre, and carries the signal at 0.667 of the speed of light, 20 cm per nanosecond. It loses 3.5 dB per 100 m at 10 MHz, 11.5 dB at 100 MHz and 40 dB at 1 GHz: at 10 MHz almost all of it is the conductor (3.47 against 0.05), at 1 GHz the dielectric is 5.5 dB and the conductor 35 dB, and the line of the dielectric climbs faster and would pass the conductor only near 40 GHz. A good contact carrying 10 A dissipates 0.5 W and drops 50 mV; a corroded one, 20 times worse, dissipates 10 W and drops a full volt, and is the point where a connector burns. The pad from 75 to 50 Ω has $R_A = 43.3$ Ω and $R_B = 86.6$ Ω, each side sees its own impedance, and it costs 5.7 dB: the price of removing a reflection of 20 % (|Γ| = 0.2, VSWR 1.5) that would otherwise return to the source.

## Check

```ndsharp
Check(Abs(Z0/Z0f - 1) < 1e-3 && Abs(Z0 - 49.77) < 0.1, "Z0");
Check(Abs(v/c0*Math.Sqrt(er) - 1) < 1e-3, "velocity");
Check(Abs(Ac(4e8)/Ac(1e8) - 2) < 1e-9 && Abs(Ad(4e8)/Ad(1e8) - 4) < 1e-9, "sqrt(f) and f");
Check(Abs(Ac(1e8) + Ad(1e8) - 11.5) < 0.1 && Ad(1e11) > Ac(1e11), "sum and crossing");
Check(Abs(Zin1 - Z1) < 1e-9 && Abs(Zin2 - Z2) < 1e-9, "the pad is matched on both sides");
Check(Abs(loss - 5.72) < 0.02 && Abs(RA - 43.30) < 0.01 && Abs(RB - 86.60) < 0.01, "minimum-loss pad");
Check(Abs(I*I*Rc2/(I*I*Rc1) - 20) < 1e-9, "contact heating");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A coaxial cable is a line whose impedance depends on the ratio of its diameters and whose speed depends on its dielectric: 49.7 Ω and 0.667 c for this one. Its loss has two parts that grow with frequency, the conductor as $\sqrt f$ (skin effect) and the dielectric as $f$; at 1 GHz it loses 40 dB per 100 m. The connector is a resistance in series: negligible when good, a heater when corroded. Two cables of different impedance are joined without reflection by an L-pad, at the price of its attenuation (5.7 dB from 75 to 50 Ω); a quarter-wave section or a transformer (chapter 19.3) does it without the loss, but only over a band.

## Limits

- The formulas hold for a smooth solid core and shield. Braided shields and stranded cores have a longer current path and lose 20 to 50 % more at high frequency.
- The dielectric constant and the loss tangent change with frequency and temperature; the values of the lesson are those of a good polyethylene at room temperature.
- Above a limit frequency (a few GHz for this size) the cable carries higher modes and is no longer a simple line.
- The contact values are illustrations; a real contact's resistance depends on force, plating and age, and rises with each cycle of use.
- A twisted pair, a flat cable and a coaxial cable are three geometries of the same idea: a conductor and its return, close, with the field between them; the pair has a lower $f$ limit and a worse screening.

## Exercises

1. What is $Z_0$ of a cable with $D/d = 3.5$ and $\varepsilon_r = 2.25$? And with air ($\varepsilon_r = 1$)?
2. How long, in nanoseconds, is the delay of 10 m of this cable? How long is a quarter of a wavelength at 100 MHz?
3. A pad has to match 200 Ω to 50 Ω. What are $R_A$, $R_B$ and the loss?

### Solutions

1. $Z_0 = 60/1.5\cdot\ln 3.5 = 50.1$ Ω; in air $Z_0 = 60\ln 3.5 = 75.2$ Ω: the dielectric lowers the impedance by $\sqrt{\varepsilon_r}$.
2. $v = 2.0\cdot10^8$ m/s: 10 m take 50 ns; $\lambda = v/f = 2$ m, a quarter is 0.5 m.
3. $R_B = 50\sqrt{200/150} = 57.7$ Ω, $R_A = \sqrt{200\cdot150} = 173.2$ Ω; the loss is 11.4 dB.
