# 27.6 The window comparator and the level indicator

**Question.** One comparator says whether a voltage is above a threshold; two say whether it is *inside a band*. How do three resistors set the band, and how wide is the band in the worst case with 1 % resistors and a comparator with an offset? A row of comparators on a resistor ladder is a level indicator: how many LEDs light for a given input, with a linear or a logarithmic scale, and how accurate can the thresholds be?

**You need:** [chapter 10.8](../../10-operational-amplifiers/08-comparators-and-the-schmitt-trigger/lesson.m.md) (comparators and the Schmitt trigger) and [chapter 18.4](../../18-sensors-measurement-and-tolerances/04-tolerances-the-worst-case/lesson.m.md) (the worst case). **You get:** the thresholds of a window comparator and its worst-case band, the thresholds of a ladder of ten comparators, the number of LEDs lit on a linear and on a 3 dB scale, the current of a bar against a dot display, and the worst-case error of the ladder.

## The circuit

Three resistors from the supply to the ground make two reference voltages; one comparator tests the input against the upper one, a second against the lower one, and the output is high between them.

| Symbol | Meaning | Value |
|---|---|---|
| $R_t$, $R_m$, $R_b$ | top, middle and bottom resistor | 1.5 kΩ, 2.0 kΩ, 1.5 kΩ |
| $V_{CC}$ | supply of the references | 5 V |
| tol | resistor tolerance | 1 % |
| $V_{os}$ | offset of each comparator | ±5 mV |
| $N$ | comparators of the indicator | 10, ladder of 10 equal resistors, $V_{fs}$ = 5 V |
| $I_{LED}$ | current of one LED | 10 mA |

The values are **chosen for the lesson**.

```ndsharp
Schematic("The references of a window comparator: VH between Rt and Rm, VL between Rm and Rb",
    "vsource 0,3 0,10 5 V",
    "wire 0,10 4,10",
    "resistor 4,10 4,7 Rt 1.5 kohm",
    "resistor 4,7 4,5 Rm 2 kohm",
    "resistor 4,5 4,3 Rb 1.5 kohm",
    "wire 0,3 4,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Window.** With the three resistors,

$$V_H = V_{CC}\,\frac{R_m + R_b}{R_t + R_m + R_b},\qquad V_L = V_{CC}\,\frac{R_b}{R_t + R_m + R_b} \tag{1}$$

and the output is high for $V_L < V_{in} < V_H$. The worst case moves each threshold by the tolerance of the resistors and by the offset of the comparator.

**Ladder.** $N$ equal resistors from the reference $V_{fs}$ to ground make $N$ thresholds $V_k = kV_{fs}/N$ (linear); a logarithmic scale of $s$ dB per step has $V_k = V_{fs}\,10^{-s(N-k)/20}$.

**Bar and dot.** In *bar* mode all the LEDs up to the level are lit, $N_{lit}\,I_{LED}$; in *dot* mode only one, $I_{LED}$.

**Worst case of the ladder.** The threshold $k$ is $V_{fs}\sum_{i\le k}R_i/\sum R_i$: it is largest when the first $k$ resistors are high and the others low.

## Compute

The thresholds, the worst-case band, the two scales and the currents.

```ndsharp
double Rt = 1.5e3, Rm = 2e3, Rb = 1.5e3, Vcc = 5, tol = 0.01, Vos = 5e-3;
double VH = Vcc*(Rm + Rb)/(Rt + Rm + Rb), VL = Vcc*Rb/(Rt + Rm + Rb);
Console.WriteLine($"window: VL = {VL:F3} V, VH = {VH:F3} V, width {VH - VL:F3} V, centre {(VH + VL)/2:F3} V; current in the divider {Vcc/(Rt + Rm + Rb)*1e3:F2} mA");
double Hmax = 0, Hmin = 9, Lmax = 0, Lmin = 9;
foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) foreach (int c in new[] { -1, 1 })
{
    double r1 = Rt*(1 + a*tol), r2 = Rm*(1 + b*tol), r3 = Rb*(1 + c*tol), h = Vcc*(r2 + r3)/(r1 + r2 + r3), l = Vcc*r3/(r1 + r2 + r3);
    Hmax = Math.Max(Hmax, h); Hmin = Math.Min(Hmin, h); Lmax = Math.Max(Lmax, l); Lmin = Math.Min(Lmin, l);
}
Console.WriteLine($"worst case with 1 % resistors: VH from {Hmin:F3} to {Hmax:F3} V, VL from {Lmin:F3} to {Lmax:F3} V; adding the offset of {Vos*1e3:F0} mV: VH {Hmin - Vos:F3}..{Hmax + Vos:F3}, VL {Lmin - Vos:F3}..{Lmax + Vos:F3}");
Console.WriteLine($"narrowest window {Hmin - Vos - (Lmax + Vos):F3} V, widest {Hmax + Vos - (Lmin - Vos):F3} V (nominal {VH - VL:F3} V)");
int N = 10; double Vfs = 5;
double[] Vlin = Enumerable.Range(1, N).Select(k => k*Vfs/N).ToArray(), Vlog = Enumerable.Range(1, N).Select(k => Vfs*Math.Pow(10, -3.0*(N - k)/20)).ToArray();
Console.WriteLine("linear thresholds (V): [" + string.Join(" ", Vlin.Select(v => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture))) + "]");
Console.WriteLine("3 dB thresholds (V): [" + string.Join(" ", Vlog.Select(v => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture))) + "]");
foreach (double Vin in new[] { 0.1, 0.5, 1, 2.2, 3.7, 4.9 })
{
    int nl = Vlin.Count(v => Vin >= v);
    Console.WriteLine($"input {Vin:F1} V: linear lights {nl,2} LEDs ({10*nl,3} mA as a bar, {(nl > 0 ? 10 : 0)} mA as a dot), 3 dB scale lights {Vlog.Count(v => Vin >= v),2} LEDs");
}
Console.WriteLine($"range of the 3 dB scale: from {Vlog[0]*1e3:F0} mV to {Vfs:F0} V, {20*Math.Log10(Vfs/Vlog[0]):F0} dB; the linear scale has the first step at {Vlin[0]*1e3:F0} mV");
int kk = 5; double sumk = 0, sumall = 0;
for (int i = 0; i < N; i++) { double r = i < kk ? 1 + tol : 1 - tol; sumall += r; if (i < kk) sumk += r; }
double ve = Vfs*sumk/sumall;
Console.WriteLine($"ladder, threshold {kk} of {N}: nominal {Vfs*kk/N:F3} V, worst case {ve:F3} V: +{(ve - Vfs*kk/N)*1e3:F0} mV = {100*(ve - Vfs*kk/N)/(Vfs/N):F1} % of a step of {Vfs/N:F1} V");
double[] vv = Arange(0, 501).Map(i => 0.01*i);
NewFigure();
Plot(vv, vv.Map(v => (v > Lmin - Vos && v < Hmax + Vos) ? 5.0 : 0.0), "#8c8c8c", 1, label: "widest");
Plot(vv, vv.Map(v => (v > VL && v < VH) ? 5.0 : 0.0), Blue, 2, label: "nominal");
Plot(vv, vv.Map(v => (v > Lmax + Vos && v < Hmin - Vos) ? 5.0 : 0.0), Orange, 1, label: "narrowest");
XLabel("input (V)"); YLabel("output (V)"); Title("Window comparator: nominal and worst-case windows"); Legend();
ShowFigure();
```

```text
window: VL = 1.500 V, VH = 3.500 V, width 2.000 V, centre 2.500 V; current in the divider 1.00 mA
worst case with 1 % resistors: VH from 3.479 to 3.521 V, VL from 1.479 to 1.521 V; adding the offset of 5 mV: VH 3.474..3.526, VL 1.474..1.526
narrowest window 1.948 V, widest 2.052 V (nominal 2.000 V)
linear thresholds (V): [0.5 1 1.5 2 2.5 3 3.5 4 4.5 5]
3 dB thresholds (V): [0.223 0.315 0.446 0.629 0.889 1.256 1.774 2.506 3.54 5]
input 0.1 V: linear lights  0 LEDs (  0 mA as a bar, 0 mA as a dot), 3 dB scale lights  0 LEDs
input 0.5 V: linear lights  1 LEDs ( 10 mA as a bar, 10 mA as a dot), 3 dB scale lights  3 LEDs
input 1.0 V: linear lights  2 LEDs ( 20 mA as a bar, 10 mA as a dot), 3 dB scale lights  5 LEDs
input 2.2 V: linear lights  4 LEDs ( 40 mA as a bar, 10 mA as a dot), 3 dB scale lights  7 LEDs
input 3.7 V: linear lights  7 LEDs ( 70 mA as a bar, 10 mA as a dot), 3 dB scale lights  9 LEDs
input 4.9 V: linear lights  9 LEDs ( 90 mA as a bar, 10 mA as a dot), 3 dB scale lights  9 LEDs
range of the 3 dB scale: from 223 mV to 5 V, 27 dB; the linear scale has the first step at 500 mV
ladder, threshold 5 of 10: nominal 2.500 V, worst case 2.525 V: +25 mV = 5.0 % of a step of 0.5 V
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The three resistors give $V_L$ = **1.500 V** and $V_H$ = **3.500 V** (a window 2.000 V wide, centred at 2.500 V, with 1.00 mA in the divider). With resistors of 1 % the upper threshold goes from 3.479 to 3.521 V and the lower from 1.479 to 1.521 V; with the offset of 5 mV the window is between **1.948 V and 2.052 V** wide. The ladder of ten comparators on a 5 V reference has linear thresholds from 0.5 to 5 V and 3 dB thresholds from **0.223 V to 5 V** (27 dB of range). An input of 2.2 V lights 4 LEDs on the linear scale and **7** on the 3 dB one; 0.5 V lights 1 and 3; as a bar the 7 LEDs take 70 mA, as a dot 10 mA. In the worst case the threshold in the middle of the linear ladder is off by **25 mV, 5 % of a step**.

## Check

```ndsharp
Check(Abs(VH - 3.5) < 1e-12 && Abs(VL - 1.5) < 1e-12 && Abs(Vcc/(Rt + Rm + Rb)*1e3 - 1) < 1e-12, "thresholds");
Check(Abs(Hmin - 3.4790) < 0.001 && Abs(Hmax - 3.5210) < 0.001 && Abs(Hmin - Vos - (Lmax + Vos) - 1.948) < 0.001, "worst-case window");
Check(Abs(Vlog[0] - 0.2227) < 1e-3 && Abs(Vlog[N-1] - 5) < 1e-12 && Vlin.Count(v => 2.2 >= v) == 4 && Vlog.Count(v => 2.2 >= v) == 7, "scales");
Check(Abs((ve - 2.5)*1e3 - 25) < 0.5 && Abs(100*(ve - 2.5)/0.5 - 5) < 0.1, "ladder worst case");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Two comparators and three resistors make a window: the thresholds are $V_{CC}$ times two ratios, here 1.5 and 3.5 V, and the output tells whether a voltage (a battery, a sensor, a supply) is inside the band; with 1 % resistors and 5 mV of offset the band is 1.95 to 2.05 V wide, a width that a design must accept or that needs a trimmer. A row of comparators on an equal ladder is a level indicator: with a linear scale 7 LEDs of 10 light only at 3.5 V and the first one at 0.5 V, so the low end is invisible; a scale of 3 dB per step covers 27 dB and lights 7 LEDs at 2.2 V, which is how loudness is seen. A bar costs the current of all the LEDs (70 mA here) and a dot that of one; the error of the thresholds is that of the resistors, 5 % of a step in the worst case, always less than the step itself.

## Limits

- The comparators were treated as ideal with an offset; a real one has a hysteresis (needed to stop the flicker when the input is on a threshold), a delay, an input bias current and an output that is open-collector or rail to rail.
- The references are loaded by the inputs of the comparators (a few nA, negligible with kΩ); the divider current of 1 mA must be stable against the supply, so a reference (a shunt regulator) replaces the supply when the thresholds must be accurate.
- The 3 dB steps are a scale of the lesson; a real level meter has a standard dynamic response (a rise and a fall time), a peak or an RMS detector in front, and a fixed reference.
- A bar display of ten LEDs at 10 mA is 100 mA: the supply and the common resistor have to be sized for the worst case; the multiplexed display of chapter 27.7 is the other solution.
- The window used as a supervisor (power good) is also a part with the two limits trimmed and a delay on the output; the circuit in the lesson is the principle of it.

## Exercises

1. What resistors (with $R_t$ = 1 kΩ) give a window of 2.0 to 3.0 V from 5 V?
2. How many LEDs light at 1 V on a scale of 6 dB per step (ten LEDs, 5 V full scale)?
3. What is the worst-case error of the threshold 3 of 10 for 1 % resistors, 5 V?

### Solutions

1. $V_L = 2$ V needs $R_b/(R_t + R_m + R_b) = 0.4$ and $V_H$ = 3 V needs $(R_m + R_b)/R = 0.6$: $R_m/R = 0.2$, $R_t/R = 0.4$; with $R_t$ = 1 kΩ: $R_m = 0.5$ kΩ, $R_b = 1$ kΩ.
2. The thresholds are $5\cdot10^{-6(10-k)/20}$: 5 V for $k$ = 10, 2.51 V for 9, 1.26 V for 8 and 0.629 V for 7, so 1 V lights the LEDs 1 to 7: **7 LEDs** (the first thresholds are tens of millivolts).
3. $V = 5\cdot3(1.01)/(3(1.01) + 7(0.99)) = 1.521$ V against 1.5 V: **+21 mV** = 4.2 % of a step of 0.5 V.
