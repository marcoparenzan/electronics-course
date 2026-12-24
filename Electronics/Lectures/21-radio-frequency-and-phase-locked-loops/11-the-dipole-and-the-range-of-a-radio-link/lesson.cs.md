# 21.11 The dipole and the range of a radio link

**Question.** A radio module comes with a short wire or a printed antenna; a gateway has a whip on top. How long is a half-wave dipole or a quarter-wave whip at 433 MHz, 868 MHz and 2.45 GHz, how well does each match a 50 Ω radio, and how far can a 10 mW link reach in free space and with a realistic margin?

**You need:** [lesson 21.3](../03-matching-with-an-l-network/lesson.m.md) (matching), [lesson 19.3](../../19-lines-coupling-and-decoupling/03-matching-and-standing-waves/lesson.m.md) (reflection and standing waves) and [lesson 28.16](../../28-microcontrollers/16-wi-fi-link-budget-airtime-and-battery-life/lesson.m.md) (a link budget). **You get:** the physical lengths of the two antennas at three frequencies, their reflection coefficient, VSWR and mismatch loss on 50 Ω, the free-space path loss against distance, and the range of a link with and without a fade margin.

## The circuit

A transmitter of 10 dBm (10 mW) feeds an antenna through a 50 Ω line; the receiver has the same antenna and a sensitivity of −110 dBm. A half-wave dipole is two wires, each a quarter wavelength, fed in the middle; it has an impedance of about 73 Ω and a gain of 2.15 dBi. A quarter-wave whip over a ground plane is half a dipole, with the plane acting as a mirror: about 36.5 Ω, and twice the gain in the half-space above the plane.

| Symbol | Meaning | Value |
|---|---|---|
| frequencies | | 433, 868, 2450 MHz |
| shortening | of a thin wire for resonance | 0.95 |
| dipole | impedance, gain | 73 Ω, 2.15 dBi |
| whip on a plane | impedance, gain | 36.5 Ω, 5.15 dBi |
| link | transmitter, sensitivity | 10 dBm, −110 dBm |
| margin | for fading, walls, bodies | 20 dB |

The values are **chosen for the lesson**.

## Equations

**Lengths.** $\lambda = c/f$; a resonant thin dipole is a little shorter than $\lambda/2$: $L \approx 0.95\,\lambda/2$, and the whip $0.95\,\lambda/4$.

**Mismatch.** On a line of $Z_0$ = 50 Ω, a load $Z$ reflects $\Gamma = (Z - Z_0)/(Z + Z_0)$; $\mathrm{VSWR} = (1 + |\Gamma|)/(1 - |\Gamma|)$; the power lost by reflection is $-10\log_{10}(1 - |\Gamma|^2)$ dB.

**Free-space path loss** between isotropic antennas at distance $d$:

$$L_{fs} = 20\log_{10}\frac{4\pi d}{\lambda}\ \text{dB} \tag{1}$$

**Range.** The link closes while $P_t + G_t + G_r - L_{fs} - M \ge S$, so

$$d_{max} = \frac{\lambda}{4\pi}\,10^{(P_t + G_t + G_r - M - S)/20} \tag{2}$$

Every 6 dB more in the budget doubles the free-space range.

## Compute

```ndsharp
double c = 299792458;
Console.WriteLine("f (MHz)  wavelength (cm)  dipole (cm)  whip (cm)");
foreach (var f in new[] { 433e6, 868e6, 2450e6 })
{
    var l = c/f;
    Console.WriteLine($"{f/1e6,-7:0}  {l*100,-15:0.0}  {0.95*l/2*100,-11:0.0}  {0.95*l/4*100:0.0}");
}
Console.WriteLine("antenna  Z (ohm)  Gamma    VSWR   mismatch loss (dB)");
foreach (var (name, Z) in new[] { ("dipole", 73.0), ("whip", 36.5) })
{
    var G = (Z - 50)/(Z + 50);
    Console.WriteLine($"{name,-7}  {Z,-7:0.0}  {G,-7:0.000}  {(1 + Math.Abs(G))/(1 - Math.Abs(G)),-5:0.00}  {-10*Math.Log10(1 - G*G):0.000}");
}
Console.WriteLine("f (MHz)  loss at 1 km (dB)  range, dipoles (km)  with 20 dB margin (km)");
foreach (var f in new[] { 433e6, 868e6, 2450e6 })
{
    var l = c/f; var bud = 10 + 2.15 + 2.15 + 110;
    Console.WriteLine($"{f/1e6,-7:0}  {20*Math.Log10(4*Math.PI*1e3/l),-17:0.0}  {l/(4*Math.PI)*Math.Pow(10, bud/20)/1e3,-19:0.0}  {l/(4*Math.PI)*Math.Pow(10, (bud - 20)/20)/1e3:0.00}");
}
var d = Logspace(0, 5, 300);
NewFigure();
Semilogx(d, d.Map(x => 20*Math.Log10(4*Math.PI*x/(c/433e6))), "#2a78d6", 2, label: "433 MHz");
Semilogx(d, d.Map(x => 20*Math.Log10(4*Math.PI*x/(c/868e6))), "#eb6834", 2, label: "868 MHz");
Semilogx(d, d.Map(x => 20*Math.Log10(4*Math.PI*x/(c/2450e6))), "#8c8c8c", 2, label: "2.45 GHz");
XLabel("distance (m)"); YLabel("free-space path loss (dB)");
Title("Path loss: 433 MHz (blue), 868 MHz (orange), 2.45 GHz (gray)");
ShowFigure();
```

```text
f (MHz)  wavelength (cm)  dipole (cm)  whip (cm)
433      69.2             32.9         16.4
868      34.5             16.4         8.2
2450     12.2             5.8          2.9
antenna  Z (ohm)  Gamma    VSWR   mismatch loss (dB)
dipole   73.0     0.187    1.46   0.155
whip     36.5     -0.156   1.37   0.107
f (MHz)  loss at 1 km (dB)  range, dipoles (km)  with 20 dB margin (km)
433      85.2               90.4                 9.04
868      91.2               45.1                 4.51
2450     100.2              16.0                 1.60
```

![Figure 1](lesson.cs_images/cell-002-1.png)

A half-wave dipole is **32.9 cm** long at 433 MHz, 16.4 cm at 868 MHz and 5.8 cm at 2.45 GHz; a quarter-wave whip is half that (16.4, 8.2 and 2.9 cm). On a 50 Ω line the dipole's 73 Ω reflects $\Gamma$ = 0.187 (VSWR 1.46) and loses **0.155 dB**; the whip's 36.5 Ω reflects −0.156 (VSWR 1.37) and loses 0.107 dB: both are perfectly usable without a matching network. One kilometre of free space costs 85.2 dB at 433 MHz, 91.2 dB at 868 MHz and 100.2 dB at 2.45 GHz. With 10 dBm, two dipoles and a −110 dBm receiver the link closes in free space at **45 km** at 868 MHz (90 km at 433 MHz, 16 km at 2.45 GHz); with a 20 dB margin for fading and obstacles, at **4.5 km**.

## Check

```ndsharp
{
    Check(Abs(0.95*c/868e6/2 - 0.164) < 0.001, "dipole length at 868 MHz");
    var G = 23.0/123;
    Check(Abs(-10*Math.Log10(1 - G*G) - 0.155) < 0.001 && Abs((1 + G)/(1 - G) - 1.46) < 0.005, "mismatch");
    var l = c/868e6;
    Check(Abs(l/(4*Math.PI)*Math.Pow(10, 104.3/20) - 4510) < 10 && Abs(20*Math.Log10(2.0) - 6.02) < 0.01, "range and doubling");
    Console.WriteLine("all checks passed");
}
```

```text
all checks passed
```

### Answer

A resonant antenna is about half a wavelength long (a dipole) or a quarter wavelength over a ground plane (a whip), slightly shortened because the wire has a finite thickness; at the frequencies of small radio modules that is a few centimetres to a few decimetres. Its impedance is close enough to 50 Ω that the mismatch costs a fraction of a decibel. The range is then set by the link budget: free space loses 6 dB for every doubling of distance and more at higher frequencies, because an antenna of the same gain is smaller and captures less power. On paper a 10 mW link reaches tens of kilometres; in practice walls, bodies, the ground and multipath fading take 20 dB or more, and the range falls tenfold. That is why low-power networks use the lower frequencies and why every decibel of antenna gain, of transmitter power or of receiver sensitivity matters: 6 dB doubles the range.

## Limits

- The impedances and gains are those of thin antennas in free space; a nearby hand, a case or a small ground plane detunes them and lowers the gain.
- A whip needs a ground plane of at least a quarter wavelength in radius to behave as described; on a small board it is worse.
- Free-space loss holds with a clear line of sight and the first Fresnel zone free; close to the ground the loss grows faster with distance.
- The receiver sensitivity is a single number; it depends on the data rate and the modulation.
- Regulatory limits on power and duty cycle are not considered.

## Exercises

1. How long is a half-wave dipole at 169 MHz?
2. With 14 dBm instead of 10 dBm, what range does the 868 MHz link have with the 20 dB margin?
3. Each wall costs 10 dB. How much does one wall shorten the range?

### Solutions

1. $0.95\cdot1.774/2 = 0.84$ m.
2. 4 dB more multiplies the range by $10^{4/20} = 1.58$: 7.1 km.
3. By $10^{10/20} = 3.16$ times.
