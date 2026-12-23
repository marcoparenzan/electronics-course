# 22.8 Fuses and breakers

**Question.** A copper wire of 0.32 mm is chosen as a fuse. At what current does it melt, and how fast at 2, 4 and 40 times its rating? Why does the fast curve go with $I^2t$ and the slow curve with the heat lost to the air? Does it protect an 18 AWG wire, and a 24 AWG one? And how does a thermal-magnetic breaker differ?

**You need:** [chapter 22.2](../02-wires-gauge-resistance-and-ampacity/lesson.m.md), [chapter 22.1](../01-conduction-from-electrons-to-ohms-law/lesson.m.md) and [chapter 15.16](../../15-power-electronics/16-heat/lesson.m.md). **You get:** the energy to melt a wire without time to lose heat (the $I^2t$ of the fuse), the heat balance that gives the minimum fusing current, the time-current curve from the integration of the heat equation, the choice of a rating from the wire to be protected, and the inverse-time and instantaneous curve of a breaker.

## The circuit

A supply, the fuse, a wire and a load. The fault is a short circuit or an overload in the load.

| Symbol | Meaning | Value |
|---|---|---|
| $d$ | diameter of the fuse wire (copper) | 0.32 mm |
| $\gamma$, $c$ | density, specific heat of copper | 8960 kg/m³, 385 J/kg K |
| $\rho_{20}$, $\alpha_T$ | resistivity of copper and its coefficient | 1.72×10⁻⁸ Ω m, 0.39 %/K |
| $T_m$, $T_a$ | melting point, ambient | 1083 °C, 20 °C |
| $h$ | loss to the air at the temperatures of a fuse (convection and radiation) | 60 W/m² K |
| rating | fraction of the minimum fusing current | 65 % |
| breaker | rating, thermal time constant, instantaneous at | 16 A, 60 s, 5 × rating |

The heat transfer coefficient, the rating fraction and the thermal time constant of the breaker are **chosen for the lesson**. The latent heat of melting is neglected: the time to melt computed here is the time to reach the melting temperature.

```ndsharp
Schematic("The fuse in series: it must open before the wire is damaged",
    "vsource 0,3 0,7 V",
    "resistor 0,7 3,7 fuse",
    "resistor 3,7 6,7 R_wire",
    "resistor 6,7 6,3 load",
    "wire 0,3 6,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Heat balance of the wire** (per unit length, section $A = \pi d^2/4$, resistance per length $R'(T) = \rho_{20}[1 + \alpha_T(T - 20)]/A$):

$$\gamma c A\,\frac{dT}{dt} = I^2R'(T) - h\,\pi d\,(T - T_a) \tag{1}$$

**Fast fault** (the loss to the air is negligible): the wire has not time to lose heat, and (1) integrated from $T_a$ to $T_m$ gives a constant for the wire:

$$\int I^2\,dt = \frac{\gamma c\,A^2}{\rho_{20}\alpha_T}\ln\bigl[1 + \alpha_T(T_m - T_a)\bigr] = K^2A^2 \tag{2}$$

so that the melting time is $t = K^2A^2/I^2$: at ten times the current, a hundredth of the time. $K^2A^2$ is the **$I^2t$** of the fuse (and of every wire: it is the energy a wire can take in a short fault).

**Slow fault.** The time of melting follows by integrating (1) as a function of $T$: $t = \int_{T_a}^{T_m} dT\,/\,\dot T(T)$. If $\dot T \le 0$ somewhere on the way, the wire reaches an equilibrium below $T_m$ and never melts: this is the **minimum fusing current**, and the **rating** is a fraction of it.

**Breaker.** The bimetal of the thermal part heats with the square of the current; with the rating $I_n$ and a time constant $\tau$:

$$t = \tau\ln\frac{m^2}{m^2 - m_0^2},\qquad m = \frac{I}{I_n},\ m_0 = 1.13 \tag{3}$$

(a trip for $m > m_0$ only), and the magnetic part trips at once above $m = 5$.

## Compute

The melting time as a function of the current, the $I^2t$ of the fuse and of two wires, and the curve of the breaker.

```ndsharp
double g = 8960, c = 385, rho0 = 1.72e-8, aT = 0.0039, Tm = 1083, Ta = 20, h = 60;
double Tmelt(double I, double d)
{
    double A = Math.PI*d*d/4, t = 0, T = Ta;
    while (T < Tm)
    {
        double R = rho0*(1 + aT*(T - 20))/A;
        double rate = (I*I*R - h*Math.PI*d*(T - Ta))/(g*c*A);
        if (rate <= 0) return 1e9;
        t += 1/rate; T += 1;
    }
    return t;
}
double K2A2(double dd) => g*c*Math.Pow(Math.PI*dd*dd/4, 2)/(rho0*aT)*Math.Log(1 + aT*(Tm - Ta));
double d = 0.32e-3, lo = 5, hi = 15;
for (int k = 0; k < 40; k++)
{
    double mid = (lo + hi)/2;
    if (Tmelt(mid, d) >= 1e9) lo = mid; else hi = mid;
}
double Imin = hi, In = 0.65*Imin;
Console.WriteLine($"fuse wire {d*1e3:F2} mm: I2t = {K2A2(d):F0} A2s, minimum fusing current {Imin:F2} A, rating {In:F2} A");
foreach (double m in new[] { 1, 1.5, 2, 4, 10, 40, 100 })
{
    double t = Tmelt(m*In, d);
    if (t >= 1e9) Console.WriteLine($"{m,5:F1} x rating ({m*In,6:F2} A): does not melt");
    else Console.WriteLine($"{m,5:F1} x rating ({m*In,6:F2} A): melts in {t,9:F4} s, I2t = {Math.Pow(m*In, 2)*t,7:F0} A2s");
}
double d18 = 1.024e-3, d24 = 0.511e-3;
Console.WriteLine($"I2t of the wires: 18 AWG {K2A2(d18):F0} A2s, 24 AWG {K2A2(d24):F0} A2s; of the fuse {K2A2(d):F0} A2s (ampacity 7.8 A and 2.75 A from chapter 22.2, rating {In:F2} A)");
double tau = 60, m0 = 1.13;
double Thermal(double m) => tau*Math.Log(m*m/(m*m - m0*m0));
foreach (double m in new[] { 1.2, 1.45, 2, 3, 4.9 })
    Console.WriteLine($"breaker at {m:F2} x: trips in {Thermal(m):F1} s");
double[] mm = Logspace(Math.Log10(1.2), 2, 60);
double[] tf = mm.Map(m => Tmelt(m*In, d));
var okm = new List<double>(); var okt = new List<double>();
for (int k = 0; k < 60; k++) if (tf[k] < 1e9) { okm.Add(mm[k]); okt.Add(tf[k]); }
double[] mt = Logspace(Math.Log10(1.2), Math.Log10(4.99), 30);
NewFigure();
Loglog(okm.ToArray(), okt.ToArray(), Orange, 2, label: "fuse");
Loglog(mt, mt.Map(Thermal), Blue, 2, label: "breaker thermal");
Loglog(new double[] { 5, 100 }, new double[] { 0.01, 0.01 }, Blue, 2, label: "breaker magnetic");
XLabel("current / rating"); YLabel("time to open (s)"); Title("Time-current curves: the fuse and the breaker"); Legend();
ShowFigure();
```

```text
fuse wire 0.32 mm: I2t = 545 A2s, minimum fusing current 7.63 A, rating 4.96 A
  1.0 x rating (  4.96 A): does not melt
  1.5 x rating (  7.44 A): does not melt
  2.0 x rating (  9.92 A): melts in    9.4501 s, I2t =     930 A2s
  4.0 x rating ( 19.84 A): melts in    1.5306 s, I2t =     603 A2s
 10.0 x rating ( 49.61 A): melts in    0.2250 s, I2t =     554 A2s
 40.0 x rating (198.44 A): melts in    0.0139 s, I2t =     546 A2s
100.0 x rating (496.11 A): melts in    0.0022 s, I2t =     545 A2s
I2t of the wires: 18 AWG 57136 A2s, 24 AWG 3543 A2s; of the fuse 545 A2s (ampacity 7.8 A and 2.75 A from chapter 22.2, rating 4.96 A)
breaker at 1.20 x: trips in 130.7 s
breaker at 1.45 x: trips in 56.1 s
breaker at 2.00 x: trips in 23.1 s
breaker at 3.00 x: trips in 9.2 s
breaker at 4.90 x: trips in 3.3 s
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The fuse wire of 0.32 mm has an $I^2t$ of 545 A²s: at 100 times its rating it melts in 2.2 ms, at 40 times in 14 ms, at 10 times in 0.23 s, and the product $I^2t$ stays at 545 to 554 A²s as the equation (2) says. At slower faults the heat lost to the air counts: at 4 times the rating the product is 603 A²s, at twice 930 A²s (9.5 s), and below **7.63 A** the wire reaches a temperature below the melting point and never opens. The rating is 65 % of it, 4.96 A: at 1.5 times the rating (7.4 A) the fuse of the lesson does not melt; this is why a real fuse is guaranteed to blow only at about twice its rating, and why it protects a wire against a short circuit much better than against a small overload. The 18 AWG wire (ampacity 7.8 A, $I^2t$ = 57 000 A²s) is well protected: the fuse opens above 7.63 A and in a short circuit takes 545 A²s, a hundredth of what the wire can bear. The 24 AWG wire (ampacity 2.75 A, 3500 A²s) is protected against the short circuit (545 against 3500) but **not** against an overload: between 2.75 and 7.6 A the wire is hot and the fuse does not open. The thermal part of the 16 A breaker acts on any current above 1.13 times the rating, in 131 s at 1.2 times, 56 s at 1.45 times, 23 s at twice, and the magnetic part opens in about 10 ms above 5 times.

## Check

```ndsharp
double t100 = Tmelt(100*In, d), t40 = Tmelt(40*In, d), t2 = Tmelt(2*In, d);
Check(Abs(K2A2(d) - 545) < 2 && Abs(Imin - 7.63) < 0.02 && Abs(In - 4.96) < 0.02, "fuse");
Check(Abs(Math.Pow(100*In, 2)*t100/K2A2(d) - 1) < 0.01 && Abs(Math.Pow(40*In, 2)*t40/K2A2(d) - 1) < 0.01, "I2t constant at large currents");
Check(t2*Math.Pow(2*In, 2) > 1.5*K2A2(d) && t2 < 30 && Tmelt(1.5*In, d) >= 1e9, "slow curve");
Check(K2A2(d) < K2A2(d24)/5 && K2A2(d) < K2A2(d18)/100, "short circuit is cleared before the wires melt");
Check(Abs(Thermal(1.45) - 56.1) < 0.2 && Abs(Thermal(2) - 23.1) < 0.2 && Thermal(1.2) > Thermal(2) && Thermal(2) > Thermal(4.9), "breaker");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A fuse is a wire designed to melt. For a fast fault it opens when a fixed energy $\int I^2dt$ has gone into it (545 A²s here, proportional to the square of the section): the larger the current, the shorter the time, as $1/I^2$. For a slow fault the heat lost to the air decides, and below the minimum fusing current (7.6 A) it never opens; the rating is a fraction of that (65 %: 5 A). A fuse protects a wire when its $I^2t$ is smaller than the wire's and its rating is below the ampacity of the wire; a fine wire with a large fuse is protected from the short circuit only. A breaker does the same job with a bimetal (inverse-time, for overloads) and a coil (instantaneous, for short circuits), and can be reset.

## Limits

- A real fuse has a body, a filler (sand) and a cap, which change the heat loss and quench the arc; the formulas give the shape of the curve, not the values of a datasheet. The breaking capacity (the highest short-circuit current the fuse can open without an explosion) and the voltage rating are as important as the rating in amperes.
- The latent heat of melting and the time of the arc are neglected: they add a few per cent to the $I^2t$ of a fast fuse.
- The ampacity of a wire (chapter 22.2) depends on its insulation and bundle; the code table is the reference for mains wiring.
- The thermal curve of a breaker depends on the ambient temperature and on the previous load (a hot bimetal trips sooner); the instantaneous threshold has a band, not a value (for example 3 to 5 times for a type B, 5 to 10 for a type C).
- A fuse for a DC circuit must also be rated for DC: the arc does not go out at a zero of the current.

## Exercises

1. A fuse wire has $I^2t$ = 545 A²s. In a short circuit of 800 A how long does it take to open?
2. By what factor does the $I^2t$ change if the diameter of the fuse wire is doubled?
3. A breaker of 10 A carries 15 A (1.5 times) with the time constant of the lesson. How long does it take to trip?

### Solutions

1. $t = 545/800^2 = 0.85$ ms (the arc adds some more).
2. The section is 4 times larger and $I^2t \propto A^2$: 16 times larger. The minimum fusing current rises as $d^{3/2}$, 2.8 times.
3. $m = 1.5$: $t = 60\ln\frac{2.25}{2.25 - 1.277} = 60\ln 2.31 = 50$ s.
