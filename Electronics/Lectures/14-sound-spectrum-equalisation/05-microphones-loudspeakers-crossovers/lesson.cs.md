# 14.5 Microphones, loudspeakers, crossovers

**Question.** An 8 ohm loudspeaker measures 30 ohms at 50 Hz. Why?

**You need:** [chapter 13.2](../../13-automatic-control/02-modelling-a-dc-motor/lesson.m.md) and [chapter 11.2](../../11-active-filters/02-butterworth-chebyshev-bessel/lesson.m.md). **You get:** the loudspeaker as a circuit, its impedance curve, and a two-way crossover.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_e, L_e$ | voice coil | 6 Ω, 0.5 mH |
| $Bl$ | force factor | 5 Tm |
| $M, C_m, R_m$ | mass, compliance, losses | 10 g, 1 mm/N, 1 Ns/m |
| $f_c$ | crossover | 2500 Hz |

```ndsharp
Schematic("The moving part seen from the terminals (values scaled by Bl)",
    "vsource 0,2 0,0 @left v",
    "resistor 0,2 2,2 R_e",
    "inductor 2,2 4,2 L_e",
    "wire 4,2 8,2",
    "capacitor 4,2 4,0 M",
    "inductor 6,2 6,0 C_m",
    "resistor 8,2 8,0 R_m",
    "wire 0,0 8,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

A moving coil is a motor (chapter 13.2): the force is $Bl\,i$, the back-EMF $Bl\,v$. The mechanics appear at the terminals as a **parallel resonant circuit**:

$$Z(s) = R_e + sL_e + \frac{(Bl)^2}{sM + R_m + \dfrac{1}{sC_m}} \tag{1}$$

with $C = M/(Bl)^2$, $L = C_m (Bl)^2$, $R = (Bl)^2/R_m$. The resonance is at $f_s = 1/(2\pi\sqrt{MC_m})$. A **dynamic microphone** is the same machine used backwards.

A **crossover** sends low frequencies to the woofer and high ones to the tweeter. The Linkwitz-Riley pair of order 2 is two cascaded first-order filters; with one polarity reversed the two add to a flat magnitude:

$$H_L = \frac{1}{(1+s/\omega_c)^2}, \quad H_H = \frac{(s/\omega_c)^2}{(1+s/\omega_c)^2}, \quad |H_L - H_H| = 1 \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Re = 6, Le = 0.5e-3, Bl = 5, M = 0.01, Cm = 1e-3, Rm = 1;
double C = M/(Bl*Bl), L = Cm*Bl*Bl, R = Bl*Bl/Rm;
var f = Logspace(1, Log10(20000), 600);
var s = f.Map(v => Complex.ImaginaryOne*2*PI*v);
var Z = s.Map(p => Re + p*Le + Bl*Bl/(p*M + Rm + 1/(p*Cm)));
var c = CircuitAc(new[] { "I1 0 a ac(1,0)", "R1 a b 6", "L1 b c 0.5m", $"C2 c 0 {C:G9}", $"L2 c 0 {L:G9}", $"R2 c 0 {R:G9}" }, f);
var Zc = c.NodeVoltages["a"];
```

```ndsharp
NewFigure();
Loglog(f, Abs(Z), Blue, 2); XLabel("frequency (Hz)"); YLabel("impedance (ohm)"); Title("Impedance of the loudspeaker");
ShowFigure();
var low = Find(f, v => v < 200);
var best = low[ArgMax(Abs(Z).At(low))];
var resonance = new[] { f[best], Complex.Abs(Z[best]) };
Console.WriteLine($"resonance = {Show(resonance)}");
var predicted = 1/(2*PI*Sqrt(M*Cm));
Console.WriteLine($"predicted = {predicted:F4}");
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```text
resonance = [50.1054 30.9921]
predicted = 50.3292
```

### The crossover

```ndsharp
var wc = 2*PI*2500;
var HL = s.Map(p => 1/((1 + p/wc)*(1 + p/wc)));
var HH = s.Map(p => (p/wc)*(p/wc)/((1 + p/wc)*(1 + p/wc)));
var diff = HL.Map(HH, (p, q) => p - q);
var sum = HL.Map(HH, (p, q) => p + q);
NewFigure();
Semilogx(f, Db(HL), Blue, 2, label: "woofer");
Semilogx(f, Db(HH), Orange, 2, label: "tweeter");
Semilogx(f, Db(diff), Black, label: "difference");
Semilogx(f, sum.Map(h => 20*Log10(h.Magnitude + 1e-6)), "#8c8c8c", style: "--", label: "sum");
YLim(-40, 5); Legend("lower left"); XLabel("frequency (Hz)"); YLabel("dB"); Title("Linkwitz-Riley, order 2");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-009-1.png)

## Check

The circuit and formula (1) agree; the peak is at $f_s$; with inverted polarity the crossover sums flat, without it it has a hole.

```ndsharp
Check(Zc.Map(Z, (p, q) => Complex.Abs(p - q)/Complex.Abs(q)).Max() < 1e-6, "(1)");
Check(Abs(resonance[0]/predicted - 1) < 0.02, "resonance");
Check(diff.Max(h => Abs(h.Magnitude - 1)) < 1e-12, "(2)");
Check(sum.Min(h => h.Magnitude) < 0.01, "hole");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

At resonance the cone moves most, generates the largest back-EMF and draws little current. The nominal 8 Ω is a label, not a constant.

## Limits

- **A passive crossover** designed for 8 Ω resistive is disturbed by this curve.
- The enclosure changes the resonance; not modelled here.

## Exercises

1. Impedance at DC?
2. Effect of doubling the moving mass on $f_s$?
3. Power into 6 Ω with 10 V rms?

### Solutions

```ndsharp
Console.WriteLine($"1.  {Re:F0} ohm");
Console.WriteLine($"2.  down to {predicted/Sqrt(2):F1} Hz");
Console.WriteLine($"3.  {100.0/6:F1} W");
```

```text
1.  6 ohm
2.  down to 35.6 Hz
3.  16.7 W
```

## Summary

- Mechanics shows up as a resonant circuit.

**Next:** [chapter 14.6](../06-tone-controls/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
