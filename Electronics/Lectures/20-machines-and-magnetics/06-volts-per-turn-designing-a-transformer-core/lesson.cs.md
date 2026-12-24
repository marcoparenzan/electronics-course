# 20.6 Volts per turn: the core of a transformer

**Question.** Why does a mains transformer of 50 Hz weigh a kilogram while the transformer of a phone charger at 100 kHz fits on a fingertip? How many turns does a winding need for a given voltage, what limits the flux in the core, and how much current does the primary draw with no load?

**You need:** [lesson 3.9](../../03-complex-numbers-and-alternating-current/09-coupled-inductors-and-transformers/lesson.m.md) (the ideal transformer) and [lesson 20.1](../01-a-core-and-its-saturation/lesson.m.md) (a core and its saturation). **You get:** the transformer equation $V = 4.44\,fNAB$, the turns of a 230 V primary and a 12 V secondary, the magnetising inductance and current from the reluctance of the core, and the core area against the frequency.

## The circuit

A transformer on a laminated iron core, primary on the mains, secondary to a rectifier; for comparison, a ferrite transformer in a switching converter.

| Symbol | Meaning | Value |
|---|---|---|
| $V_1$ | primary | 230 V rms, 50 Hz |
| $V_2$ | secondary | 12 V rms (+6 % for the load drop) |
| $A$ | core section (iron) | 6 cm² |
| $B_{max}$ | peak flux density, iron | 1.3 T |
| $l$ | magnetic path | 15 cm |
| $\mu_r$ | iron | 5 000 |
| ferrite | $B_{max}$, area | 0.2 T, 1 cm² (100 kHz) |

The values are **chosen for the lesson**.

## Equations

A sinusoidal voltage $V$ (rms) across $N$ turns forces a sinusoidal flux; from $v = N\,d\Phi/dt$ with $\Phi = AB_{max}\sin\omega t$:

$$V = \frac{2\pi}{\sqrt2}\,f N A B_{max} = 4.44\,f N A B_{max} \tag{1}$$

so the **volts per turn** $V/N = 4.44\,fAB_{max}$ is fixed by the core and the frequency, and the turns of every winding follow.

**Magnetic circuit.** The core is a "resistor" for the flux, the reluctance

$$\mathcal R = \frac{l}{\mu_0\mu_r A}, \qquad L_m = \frac{N^2}{\mathcal R} \tag{2}$$

and the no-load (magnetising) current is $I_m = V/(2\pi f L_m)$.

**Frequency.** For the same voltage and turns, the area needed is $A = V/(4.44\,fNB_{max})$: ten times the frequency, a tenth of the core.

## Compute

```ndsharp
double mu0 = 4*Math.PI*1e-7;
double V1 = 230, f = 50, A = 6e-4, B = 1.3, l = 0.15, mur = 5000;
double vpt = 4.44*f*A*B;
int N1 = (int)Math.Ceiling(V1/vpt), N2 = (int)Math.Ceiling(12*1.06/vpt);
Console.WriteLine($"volts per turn {vpt:0.0000} V: primary {N1} turns, secondary {N2} turns (ratio {(double)N1/N2:0.0})");
double Rel = l/(mu0*mur*A);
double Lm = (double)N1*N1/Rel;
double Im = V1/(2*Math.PI*f*Lm);
Console.WriteLine($"reluctance {Rel:0} A/Wb, magnetising inductance {Lm:0.0} H, no-load current {Im*1e3:0.0} mA");
Console.WriteLine($"peak magnetising ampere-turns {Math.Sqrt(2)*Im*N1:0.0}, H = {Math.Sqrt(2)*Im*N1/l:0} A/m");
Console.WriteLine();
Console.WriteLine($"on 60 Hz the flux falls to {B*50/60:0.00} T; on 40 Hz it would rise to {B*50/40:0.00} T (saturation)");
Console.WriteLine();
Console.WriteLine("frequency   Bmax (T)   area for 230 V with 100 turns (cm2)");
foreach (var (fq, Bq) in new[] { (50.0, 1.3), (400, 1.3), (20e3, 0.2), (100e3, 0.2) })
    Console.WriteLine($"{fq,-10:0.##}  {Bq,-9:0.0}  {1e4*230/(4.44*fq*100*Bq):0.000}");
var ff = Logspace(Math.Log10(50), 5, 50);
NewFigure();
Loglog(ff, ff.Map(x => 1e4*230/(4.44*x*100*1.3)), "#2a78d6", 2, label: "iron");
Loglog(ff, ff.Map(x => 1e4*230/(4.44*x*100*0.2)), "#eb6834", 2, label: "ferrite");
XLabel("frequency (Hz)"); YLabel("core area (cm^2)");
Title("Core area for 230 V on 100 turns: iron 1.3 T (blue), ferrite 0.2 T (orange)");
ShowFigure();
```

```text
volts per turn 0.1732 V: primary 1329 turns, secondary 74 turns (ratio 18.0)
reluctance 39789 A/Wb, magnetising inductance 44.4 H, no-load current 16.5 mA
peak magnetising ampere-turns 31.0, H = 207 A/m

on 60 Hz the flux falls to 1.08 T; on 40 Hz it would rise to 1.63 T (saturation)

frequency   Bmax (T)   area for 230 V with 100 turns (cm2)
50          1.3        79.695
400         1.3        9.962
20000       0.2        1.295
100000      0.2        0.259
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The core of 6 cm² at 1.3 T and 50 Hz gives **0.1732 V per turn**: the primary needs 1 329 turns and the secondary 74 turns (a ratio of 18.0, with 6 % more turns than 230/12 for the drop under load). The core has a reluctance of 39 789 A/Wb, so the primary has a magnetising inductance of **44.4 H** and draws **16.5 mA** with no load (31 ampere-turns at the peak, 207 A/m in the iron). On 60 Hz the flux falls to 1.08 T; on 40 Hz it would rise to 1.62 T, into saturation. For 230 V on 100 turns the core needs 79.7 cm² of iron at 50 Hz, 9.96 cm² at 400 Hz, and 1.30 cm² or **0.26 cm²** of ferrite at 20 kHz or 100 kHz.

## Check

```ndsharp
Check(Abs(vpt - 0.17316) < 1e-4 && N1 == 1329 && N2 == 74, "turns");
Check(Abs(Rel - 39789) < 1 && Abs(Lm - 44.4) < 0.05 && Abs(Im*1e3 - 16.5) < 0.05, "magnetising");
Check(Abs(1.3*50/40 - 1.625) < 1e-9, "flux and frequency");
Check(Abs(1e4*230/(4.44*100e3*100*0.2) - 0.259) < 0.001, "ferrite area");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The voltage of a winding is set by how fast the flux changes, and the flux is limited by the core material (1.3 T for iron, 0.2–0.3 T for ferrite): so the core and the frequency fix the volts per turn, and the windings are counted from it. At 50 Hz a modest core gives only 0.17 V per turn, so the primary needs over a thousand turns of thin wire and the core must be large; at 100 kHz the same voltage needs three hundred times less core area even with the lower flux of ferrite, which is the reason the switching power supply (part 15) replaced the mains transformer. The core also sets the no-load current through its reluctance: a good core (high $\mu_r$, no gap) draws a few milliamperes, but the same equation shows the danger of a lower frequency, where the flux rises and the core saturates.

## Limits

- The core loss (hysteresis and eddy currents, lesson 20.2) also draws a no-load current, in phase with the voltage; it is often comparable to the magnetising current.
- The window area, the wire gauge and the temperature rise decide the power of a transformer; this lesson computes only the turns and the core section.
- The load drop (resistance of the windings, leakage inductance) is a fixed 6 % here; a small transformer can drop 10–20 % from no load to full load.
- The iron's $\mu_r$ falls near saturation, so the magnetising current grows faster than linearly; the inrush when switched on at the zero of the voltage can reach many times the rated current.
- A transformer for square waves (a converter) uses $V = 4fNAB$ for a symmetrical square wave, not 4.44.

## Exercises

1. How many volts per turn does a core of 10 cm² at 1.2 T give at 50 Hz?
2. How many turns does a 24 V secondary need on the core of the lesson?
3. What is the no-load current at 60 Hz with the same core and windings?

### Solutions

1. $4.44\cdot50\cdot10^{-3}\cdot1.2 = 0.266$ V per turn.
2. $24\cdot1.06/0.1732 = 146.9$, so 147 turns.
3. The reactance grows by 6/5, so $16.5/1.2 = 13.8$ mA.
