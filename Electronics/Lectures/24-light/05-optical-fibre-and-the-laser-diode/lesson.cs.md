# 24.5 Optical fibre and the laser diode

**Question.** Light is guided in a glass thread by total internal reflection: what angle of light does it accept, how far can a link go before the signal is too weak, and how fast can it carry bits before the pulses of a step-index fibre smear into each other? What does the laser diode that feeds it do with temperature, and how is its power held constant?

**You need:** [chapter 24.2](../02-driving-leds/lesson.m.md) (driving an LED) and [chapter 24.3](../03-photoresistors-photodiodes-and-the-transimpedance-amplifier/lesson.m.md) (the receiver). **You get:** the numerical aperture and the acceptance angle, the power budget of a link in decibels, the modal dispersion of a step-index and of a graded-index fibre with the bandwidth it allows, and the light–current curve of a laser diode with its threshold, slope and temperature drift.

## The circuit

A transmitter (LED or laser), a length of fibre with two connectors, and a receiver (a photodiode and the amplifier of chapter 24.3).

| Symbol | Meaning | Glass (multimode) | Plastic (POF) |
|---|---|---|---|
| $n_1$, $n_2$ | core and cladding index | 1.48, 1.46 | 1.49, 1.40 |
| $\alpha$ | attenuation | 3 dB/km | 0.2 dB/m |
| $P_s$ | power coupled into the fibre | −15 dBm | −10 dBm |
| $P_r$ | receiver sensitivity | −32 dBm | −30 dBm |
| connectors, margin | two connectors, ageing and temperature | 2 × 0.5 dB, 3 dB | 2 × 0.5 dB, 3 dB |

Laser diode: $I_{th}$ = 10 mA at 25 °C, slope 0.4 W/A, characteristic temperature $T_0$ = 60 K. All the values are **chosen for the lesson**, near those of a short-range multimode link.

```ndsharp
Schematic("The transmitter: a source and the resistor that sets the drive",
    "vsource 0,3 0,8 5 V",
    "wire 0,8 3,8",
    "resistor 3,8 3,3 R",
    "wire 0,3 3,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Guiding.** A ray in the core meets the cladding at an angle larger than the critical one, $\theta_c = \arcsin(n_2/n_1)$, and is reflected without loss. The rays that enter within the **acceptance angle** are guided:

$$\mathrm{NA} = \sqrt{n_1^2 - n_2^2} = \sin\theta_{max} \tag{1}$$

**Budget.** In decibels the losses add: $P_r + M = P_s - \alpha L - N_c\,\ell_c$, so the reach is

$$L_{max} = \frac{P_s - P_r - N_c\,\ell_c - M}{\alpha} \tag{2}$$

**Modal dispersion.** In a step-index fibre the axial ray and the steepest guided ray differ in path by the factor $n_1/n_2$, so a pulse spreads over

$$\Delta t = \frac{L\,n_1}{c}\,\frac{n_1 - n_2}{n_2} \tag{3}$$

A graded-index core, whose index falls from the axis to the cladding, equalises the paths: $\Delta t \approx L n_1\Delta^2/(8c)$ with $\Delta = (n_1 - n_2)/n_1$. The bandwidth is about $0.44/\Delta t$ and a bit rate without return to zero up to about $0.7/\Delta t$.

**Laser diode.** Below the threshold only a weak spontaneous light; above it

$$P = \eta_s\,(I - I_{th}), \qquad I_{th}(T) = I_{th0}\,e^{(T - 25)/T_0} \tag{4}$$

The threshold grows with the temperature and the slope stays: at constant current the power falls, until the laser goes out. A monitor photodiode and a feedback loop raise the current to hold the power.

## Compute

The numerical aperture, the reach of the two links, the dispersion, and the laser curves.

```ndsharp
double c = 2.99792458e8;
double[] n1 = { 1.48, 1.49 }, n2 = { 1.46, 1.40 }, Ps = { -15, -10 }, Pr = { -32, -30 }, al = { 3, 200 }, NA = new double[2], Lmax = new double[2];
string[] nm = { "glass", "plastic" };
int Nc = 2; double lc = 0.5, M = 3;
for (int k = 0; k < 2; k++)
{
    NA[k] = Math.Sqrt(n1[k]*n1[k] - n2[k]*n2[k]);
    Lmax[k] = (Ps[k] - Pr[k] - Nc*lc - M)/al[k];
    Console.WriteLine($"{nm[k],-8} NA {NA[k]:F3}, acceptance {Math.Asin(NA[k])*180/Math.PI:F1} deg, critical angle {Math.Asin(n2[k]/n1[k])*180/Math.PI:F1} deg; reach {Lmax[k]:F3} km ({1e3*Lmax[k]:F0} m)");
}
double dts = 1e3*n1[0]/c*(n1[0] - n2[0])/n2[0], Dl = (n1[0] - n2[0])/n1[0], dtg = 1e3*n1[0]*Dl*Dl/(8*c);
Console.WriteLine($"per km: step-index spread {1e9*dts:F1} ns (bandwidth {1e-6*0.44/dts:F1} MHz, NRZ {1e-6*0.7/dts:F1} Mb/s), graded-index {1e12*dtg:F0} ps (bandwidth {1e-9*0.44/dtg:F2} GHz, NRZ {1e-9*0.7/dtg:F2} Gb/s)");
double Ls = 4.333; Console.WriteLine($"a step-index km-link at {Ls:F2} km: spread {1e9*dts*Ls:F0} ns, so at most {1e-6*0.7/(dts*Ls):F1} Mb/s");
double Pmin = Math.Pow(10, Pr[0]/10)*1e-3; Console.WriteLine($"receiver sensitivity {Pr[0]} dBm = {1e6*Pmin:F2} uW, photocurrent {1e6*0.6*Pmin:F2} uA at 0.6 A/W");
double Ith0 = 0.010, eta = 0.4, T0 = 60;
double Ith(double T) => Ith0*Math.Exp((T - 25)/T0);
double Pl(double I, double T) => eta*Math.Max(I - Ith(T), 0);
Console.WriteLine($"threshold {1e3*Ith(25):F1} mA at 25 C, {1e3*Ith(60):F1} mA at 60 C, {1e3*Ith(85):F1} mA at 85 C; doubles every {T0*Math.Log(2):F1} K");
Console.WriteLine($"at 30 mA: {1e3*Pl(0.03, 25):F2} mW at 25 C, {1e3*Pl(0.03, 60):F2} mW at 60 C; to keep 5 mW: {1e3*(Ith(25) + 5e-3/eta):F1} mA at 25 C, {1e3*(Ith(60) + 5e-3/eta):F1} mA at 60 C");
double[] Lk = Arange(0, 101).Map(i => 0.05*i);
NewFigure();
Plot(Lk, Lk.Map(l => Ps[0] - al[0]*l - Nc*lc), Blue, 2, label: "power at the receiver");
Plot(Lk, Lk.Map(l => Pr[0] + M), Orange, 2, label: "sensitivity + margin");
XLabel("length (km)"); YLabel("power (dBm)"); Title("Glass link: power along the fibre against the receiver limit"); Legend();
ShowFigure();
double[] Ia = Arange(0, 101).Map(i => 0.0005*i);
NewFigure();
Plot(Ia.Map(i => 1e3*i), Ia.Map(i => 1e3*Pl(i, 25)), Blue, 2, label: "25 C");
Plot(Ia.Map(i => 1e3*i), Ia.Map(i => 1e3*Pl(i, 60)), Orange, 2, label: "60 C");
Plot(Ia.Map(i => 1e3*i), Ia.Map(i => 1e3*Pl(i, 85)), "#8c8c8c", 2, label: "85 C");
XLabel("current (mA)"); YLabel("optical power (mW)"); Title("Laser diode: the threshold moves with the temperature"); Legend();
ShowFigure();
```

```text
glass    NA 0.242, acceptance 14.0 deg, critical angle 80.6 deg; reach 4.333 km (4333 m)
plastic  NA 0.510, acceptance 30.7 deg, critical angle 70.0 deg; reach 0.080 km (80 m)
per km: step-index spread 67.6 ns (bandwidth 6.5 MHz, NRZ 10.4 Mb/s), graded-index 113 ps (bandwidth 3.90 GHz, NRZ 6.21 Gb/s)
a step-index km-link at 4.33 km: spread 293 ns, so at most 2.4 Mb/s
receiver sensitivity -32 dBm = 0.63 uW, photocurrent 0.38 uA at 0.6 A/W
threshold 10.0 mA at 25 C, 17.9 mA at 60 C, 27.2 mA at 85 C; doubles every 41.6 K
at 30 mA: 8.00 mW at 25 C, 4.83 mW at 60 C; to keep 5 mW: 22.5 mA at 25 C, 30.4 mA at 60 C
```

![Figure 2](lesson.cs_images/cell-004-1.png)

![Figure 3](lesson.cs_images/cell-004-2.png)

The glass fibre has a numerical aperture of 0.242, an acceptance angle of 14.0° and a critical angle of 80.6°; the plastic one 0.510, 30.7° and 70.0°. The budget gives **4.33 km** for the glass (17 dB between the source and the receiver, less 1 dB of connectors and 3 dB of margin, over 3 dB/km) and **80 m** for the plastic. Per kilometre, the step-index fibre spreads a pulse by 67.6 ns (6.5 MHz of bandwidth, about 10 Mb/s) and the graded-index one by 113 ps (3.9 GHz, 6 Gb/s): at the 4.33 km of the budget the step-index link is limited to 2.4 Mb/s, by the dispersion and not by the power. The receiver sees 0.63 µW, a photocurrent of 0.38 µA. The laser threshold is 10.0 mA at 25 °C, 17.9 mA at 60 °C and 27.2 mA at 85 °C; at 30 mA the power drops from 8.00 mW to 4.83 mW, and to keep 5 mW the current goes from 22.5 to 30.4 mA.

## Check

```ndsharp
Check(Abs(NA[0] - 0.2425) < 1e-3 && Abs(Math.Asin(NA[0])*180/Math.PI - 14.0) < 0.1 && Abs(Math.Asin(n2[0]/n1[0])*180/Math.PI - 80.6) < 0.1, "numerical aperture");
Check(Abs(Lmax[0] - 4.333) < 0.01 && Abs(Lmax[1] - 0.08) < 1e-6, "reach of the two links");
Check(Abs(1e9*dts - 67.6) < 0.2 && dts/dtg > 500, "modal dispersion");
Check(Abs(Ith(60)*1e3 - 17.9) < 0.1 && Abs(Pl(0.03, 60)*1e3 - 4.83) < 0.02 && Abs(Pl(0.03, 25)*1e3 - 8) < 1e-9, "laser curve");
Check(Abs(Ith(25 + T0*Math.Log(2))/Ith(25) - 2) < 1e-12 && Pl(0.005, 25) == 0, "threshold doubling and zero power below it");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A fibre guides the light that enters within its acceptance angle (14° for the glass, 31° for the plastic, with their numerical apertures 0.24 and 0.51) and the link is a bookkeeping in decibels: from the power coupled in, subtract the attenuation, the connectors and a margin, and what is left must still be above the sensitivity of the receiver. That gives 4.3 km for the glass and 80 m for the plastic. A second limit is speed: in a step-index fibre the pulses spread by 68 ns per kilometre, which allows about 10 Mb/s over 1 km, and the graded-index core gives back hundreds of times more. The laser diode has a threshold below which it does not emit; the threshold doubles every 42 K and the power at constant current falls, so a monitor photodiode holds the power by changing the current.

## Limits

- Attenuation depends on the wavelength: the numbers are for 850 nm glass and 650 nm plastic; at 1300 and 1550 nm glass is better than 1 dB/km and 0.2 dB/km.
- The rule $0.44/\Delta t$ and the simple formulas for the spread are first-order; real multimode fibre has mode mixing, a bandwidth–length product that is *less* than linear in length, and a chromatic dispersion that adds. A single-mode fibre has no modal dispersion at all.
- The coupled power depends on the source: an LED fills the numerical aperture and couples a fraction of a percent, a laser couples much more but is not for free (eye safety, class 1 to 3).
- Numbers for the laser are chosen: a real diode has a kink in the curve, a slope that falls with the temperature too, and a mode that hops.
- The receiver must also have the bandwidth and the noise: the transimpedance of chapter 24.3 sets both, and at the sensitivity limit the photocurrent is below a microampere.

## Exercises

1. A fibre with $n_1$ = 1.46 and $n_2$ = 1.45 has what numerical aperture and acceptance angle?
2. A link has 0 dBm in, 5 dB of connectors and margin, 0.35 dB/km and a receiver of −28 dBm. How long can it be?
3. At what temperature does the laser threshold become 20 mA?

### Solutions

1. $\mathrm{NA} = \sqrt{1.46^2 - 1.45^2} = 0.170$, $\theta_{max} = 9.8^\circ$.
2. $L = (0 + 28 - 5)/0.35 = 65.7$ km.
3. $T = 25 + 60\ln 2 = 66.6$ °C.
