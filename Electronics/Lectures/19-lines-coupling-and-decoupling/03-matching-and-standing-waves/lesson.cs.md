# 19.3 Matching and standing waves

**Question.** A load of 100 Ω hangs on a 50 Ω line and cannot be changed. How much power is lost to the mismatch, what does the source see at the other end of the line, and can a piece of line of a different impedance make the load look like 50 Ω?

**You need:** [chapter 19.2](../02-reflections-and-terminations/lesson.m.md) and [chapter 3.3](../../03-complex-numbers-and-alternating-current/03-impedance/lesson.m.md) (complex impedance). **You get:** the impedance seen through a line of any length, the standing-wave ratio, the power lost to a mismatch, and the quarter-wave transformer with its bandwidth.

## The circuit

A sine wave instead of a step: in the steady state the forward wave and the reflected wave add up to a **standing wave** along the line, with fixed maxima and minima.

| Symbol | Meaning | Value |
|---|---|---|
| $Z_0$, $u$ | line | 50 Ω, $2\times10^8$ m/s |
| $R_L$ | load | 100 Ω |
| $\ell$ | length of the line to the load | 0.3 m |
| $Z_T$ | the transformer section, if any | from (5) |

The load of 100 Ω is **chosen for the lesson**.

```ndsharp
Schematic("Source, transformer section Z_T (drawn as a block) and load",
    "terminal 0,6 @left V_s",
    "resistor 0,6 2,6 R_s",
    "dot 2,6",
    "wire 2,6 4,6",
    "inductor 4,6 6,6 Z_T",
    "wire 6,6 8,6",
    "resistor 8,6 8,3 R_L",
    "ground 8,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

With the reflection coefficient of the load, $\Gamma_L = (R_L - Z_0)/(R_L + Z_0)$, a distance $d$ before the load the reflection coefficient seen looking towards the load is $\Gamma(d) = \Gamma_L\,e^{-2j\beta d}$, with $\beta = \omega/u$: **its magnitude is the same everywhere** (the line is lossless), only the phase turns. The impedance is

$$Z_{in}(d) = Z_0\,\frac{R_L + jZ_0\tan\beta d}{Z_0 + jR_L\tan\beta d} \tag{1}$$

The voltage along the line goes between a minimum and a maximum whose ratio is the **standing wave ratio**

$$\mathrm{VSWR} = \frac{1 + |\Gamma_L|}{1 - |\Gamma_L|} \tag{2}$$

and the impedance is bounded: $|Z_{in}|$ goes from $Z_0/\mathrm{VSWR}$ to $Z_0\,\mathrm{VSWR}$. Of the power reaching the load only a fraction is absorbed:

$$\frac{P_L}{P_{inc}} = 1 - |\Gamma_L|^2 \tag{3}$$

For $d = \lambda/4$ ($\beta d = \pi/2$, $\tan \to \infty$) (1) becomes

$$Z_{in} = \frac{Z_0^2}{R_L} \tag{4}$$

A quarter-wave section of impedance $Z_T$ between a line $Z_0$ and a load $R_L$ therefore presents $Z_T^2/R_L$ to the line. It equals $Z_0$ when

$$Z_T = \sqrt{Z_0\,R_L} \tag{5}$$

At any other frequency the section is not a quarter wave and (1), with $Z_T$ instead of $Z_0$, gives a residual reflection: the match is **narrow-band**.

## Compute

First the load alone: $\Gamma_L$, the standing-wave ratio, the power lost, and the impedance at the end of a 0.3 m line over frequency. Then the transformer section of $Z_T = \sqrt{50\cdot100} = 70.7$ Ω, a quarter wave at $f_0 = 500$ MHz (0.1 m), and the reflection it leaves around $f_0$.

```ndsharp
using System.Numerics;
double Z0 = 50, RL = 100, u = 2e8, len = 0.3;
double GL = (RL - Z0)/(RL + Z0), vswr = (1 + Abs(GL))/(1 - Abs(GL));
Console.WriteLine($"Gamma_L = {GL:F4}, VSWR = {vswr:F3}, return loss {-20*Math.Log10(Abs(GL)):F2} dB, power absorbed {1 - GL*GL:F4} ({10*Math.Log10(1 - GL*GL):F3} dB)");
Complex Zline(double z, double load, double th) => z*(load + Complex.ImaginaryOne*z*th)/(z + Complex.ImaginaryOne*load*th);
double[] f = Linspace(1e6, 1e9, 2000);
var Zin = f.Select(x => Zline(Z0, RL, Math.Tan(2*Math.PI*x/u*len))).ToArray();
var Gin = Zin.Select(z => ((z - Z0)/(z + Z0)).Magnitude).ToArray();
var Zabs = Zin.Select(z => z.Magnitude).ToArray();
Console.WriteLine($"|Zin| from {Zabs.Min():F2} to {Zabs.Max():F2} ohm; |Gamma| along the line from {Gin.Min():F4} to {Gin.Max():F4}");
NewFigure();
Plot(f.Map(x => x/1e6), Zabs, Blue, 2, label: "|Zin|");
Plot(new[] { 0.0, 1000 }, new[] { Z0/vswr, Z0/vswr }, "#8c8c8c", 1.5, label: "Z0/VSWR");
Plot(new[] { 0.0, 1000 }, new[] { Z0*vswr, Z0*vswr }, "#8c8c8c", 1.5, label: "Z0*VSWR");
XLabel("frequency (MHz)"); YLabel("|Zin| (ohm)"); Title("The impedance at the input swings between Z0/VSWR and Z0*VSWR"); Legend();
ShowFigure();
double ZT = Sqrt(Z0*RL);
double[] xr = Linspace(0.2, 1.8, 1600);
var Gq = xr.Select(x => { var z = Zline(ZT, RL, Math.Tan(Math.PI/2*x)); return ((z - Z0)/(z + Z0)).Magnitude; }).ToArray();
var good = xr.Where((x, k) => Gq[k] < 0.1).ToArray();
Console.WriteLine($"ZT = {ZT:F2} ohm; |Gamma| at f0: {Gq.Min():E2}; below 0.1 (return loss > 20 dB) for f/f0 from {good.Min():F3} to {good.Max():F3}");
NewFigure();
Plot(xr.Map(x => x*500), xr.Map(x => Abs(GL)), "#8c8c8c", 1.5, label: "load alone");
Plot(xr.Map(x => x*500), Gq, Orange, 2, label: "with the section");
XLabel("frequency (MHz)"); YLabel("|reflection|"); Title("A quarter-wave section matches one frequency"); Legend();
ShowFigure();
```

```text
Gamma_L = 0.3333, VSWR = 2.000, return loss 9.54 dB, power absorbed 0.8889 (-0.512 dB)
|Zin| from 25.00 to 100.00 ohm; |Gamma| along the line from 0.3333 to 0.3333
```

![Figure 2](lesson.cs_images/cell-004-1.png)

```text
ZT = 70.71 ohm; |Gamma| at f0: 2.78E-004; below 0.1 (return loss > 20 dB) for f/f0 from 0.817 to 1.183
```

![Figure 3](lesson.cs_images/cell-004-2.png)

The load alone reflects $1/3$ of the voltage wave, gives a standing-wave ratio of 2 and absorbs 89 % of the incident power (a loss of 0.51 dB, a return loss of 9.5 dB). At the input of the 0.3 m line the impedance swings between 25 Ω (at 167 MHz and 500 MHz, where the line is a quarter wave long or three) and 100 Ω (at 333 MHz and 1 GHz, at half a wave), but the reflection coefficient has the same magnitude everywhere: moving along a lossless line changes the phase, not the mismatch.

The quarter-wave section brings the reflection to zero at $f_0$. Around it, it stays below 0.1 (a return loss of 20 dB, 1 % of the power reflected) between $0.82\,f_0$ and $1.18\,f_0$: a bandwidth of 37 % of $f_0$ for a load that is only a factor two off. A larger ratio, or a tighter limit, narrows the band; a cascade of sections widens it, which is the subject of filter design rather than of this chapter.

## Check

```ndsharp
Check(Abs(vswr - 2) < 1e-9 && Abs(GL - 1.0/3) < 1e-12, "(2)");
Check(Abs(Zabs.Min() - Z0/vswr) < 0.1 && Abs(Zabs.Max() - Z0*vswr) < 0.1, "bounds of the impedance");
Check(Gin.Max() - Gin.Min() < 1e-9, "|Gamma| is the same along the line");
Check(Abs(1 - GL*GL - 8.0/9) < 1e-12, "(3)");
Check(Gq.Min() < 1e-3, "the section matches f0");
Check(Abs(good.Min() - 0.8166) < 0.01 && Abs(good.Max() - 1.1834) < 0.01, "bandwidth");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A 100 Ω load on a 50 Ω line has $|\Gamma| = 1/3$, a standing-wave ratio of 2, and absorbs 8/9 of the power (−0.51 dB). The line moves the impedance between $Z_0/2 = 25$ Ω and $2Z_0 = 100$ Ω but never changes $|\Gamma|$. A quarter-wave section of $\sqrt{50\cdot100} = 70.7$ Ω removes the reflection at its design frequency and keeps it below 0.1 over ±18 %.

## Limits

- The line is lossless: in a real one $|\Gamma|$ decays towards the source and the standing-wave ratio at the input is smaller than at the load (chapter 19.1 left the losses out; so does this one).
- The transformer needs a line of $Z_T = 70.7$ Ω, which exists only if the board geometry allows it; the other solution is an inductor and a capacitor (an $L$ network), which belongs to the filter chapters.
- The sweep stays below 1 GHz so that the 0.3 m line is a few wavelengths; the Smith chart, which draws $\Gamma$ and $Z$ together, is left to the RF part that this course does not yet have.
- The load is real. A reactive load (a gate capacitance) moves the minimum and the maximum along the line and needs a complex $\Gamma_L$; the formulas keep their form.

## Exercises

1. A standing-wave ratio of 3 is measured on a line. What are $|\Gamma|$ and the fraction of the power reflected?
2. Which transformer impedance matches a 50 Ω line to a load of 200 Ω? How long is the section for $f_0 = 1$ GHz and $u = 2\times10^8$ m/s?
3. In the sweep, why is $|Z_{in}|$ equal to 100 Ω again at 1 GHz?

### Solutions

1. From (2), $|\Gamma| = (\mathrm{VSWR} - 1)/(\mathrm{VSWR} + 1) = 2/4 = 0.5$; the power reflected is $|\Gamma|^2 = 25\ \%$.
2. $Z_T = \sqrt{50\cdot200} = 100$ Ω; the length is $\lambda/4 = u/(4f_0) = 2\times10^8/(4\times10^9) = 50$ mm.
3. At 1 GHz $\lambda = 0.2$ m and the line is $0.3/0.2 = 1.5$ wavelengths long, three half-waves: a multiple of $\lambda/2$ repeats the load (1), so $Z_{in} = R_L = 100$ Ω.
