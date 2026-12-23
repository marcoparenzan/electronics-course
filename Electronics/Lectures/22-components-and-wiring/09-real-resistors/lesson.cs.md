# 22.9 Real resistors

**Question.** You need a divider from 3.3 V to 2.5 V. With the resistors of the E12, E24 or E96 series, how close can you get? A divider of two equal resistors is heated by 50 K: how much does its output move with carbon-film and with metal-film resistors? What power can a resistor take at 100 °C? What noise does a resistor make, and above what frequency is it no longer a resistor?

**You need:** [chapter 1.2](../../01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.m.md), [chapter 22.1](../01-conduction-from-electrons-to-ohms-law/lesson.m.md) and [chapter 22.3](../03-cables-and-connectors/lesson.m.md). **You get:** the preferred-value series and the best pair for a ratio, the temperature coefficient and the drift of a divider, the self-heating and the derating of the power, the Johnson noise $\sqrt{4kTRB}$, and the impedance of a resistor with its lead inductance and its stray capacitance.

## The circuit

A divider of two resistors from a supply, and the model of one real resistor: the resistance in series with the inductance of the leads, in parallel with the capacitance of the body.

| Symbol | Meaning | Value |
|---|---|---|
| target | ratio of the divider 2.5 V / 3.3 V | 0.7576 |
| TC | carbon film, metal film | ±100 ppm/K, ±25 ppm/K |
| $P_n$, $T_n$, $T_{max}$ | rating, ambient of the rating, maximum body temperature | 0.25 W, 70 °C, 155 °C |
| $L$, $C$ | lead inductance, body capacitance | 10 nH, 0.15 pF |
| $B$, $T$ | noise bandwidth, temperature | 20 kHz, 300 K |

The temperature coefficients, the rating and the parasitic elements are **chosen for the lesson** (typical of a small axial or chip part; a datasheet gives the values of the part you use).

```ndsharp
Schematic("The divider: its ratio depends on the values, the tolerances and the temperature",
    "vsource 0,3 0,8 3.3 V",
    "resistor 0,8 5,8 Ra",
    "resistor 5,8 5,3 Rb",
    "wire 0,3 5,3",
    "wire 5,8 8,8",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Preferred values.** The series $E_n$ divides a decade in $n$ steps of ratio $10^{1/n}$, rounded to two (E6 to E24) or three (E48 to E192) digits: the tolerance of the series (20, 10, 5, 2, 1, 0.5 %) is about half the step, so the values touch. The largest error of a value to the nearest one of the series is about $\tfrac12(10^{1/n} - 1)$.

**Temperature.** $R(T) = R_{20}[1 + \mathrm{TC}\,(T - 20)\cdot10^{-6}]$, and in a divider of $R_a$, $R_b$ with the coefficients $\mathrm{TC}_a$ and $\mathrm{TC}_b$ the ratio $R_b/(R_a+R_b)$ moves with the *difference*: for equal resistors, $\Delta r/r \approx \tfrac12(\mathrm{TC}_b - \mathrm{TC}_a)\,\Delta T\cdot10^{-6}$.

**Power.** The body is heated by $P\,\theta$ above the air; with the rating $P_n$ at $T_n$ and a maximum body temperature $T_{max}$, $\theta = (T_{max} - T_n)/P_n$, and the power allowed at the ambient $T_a > T_n$ falls linearly:

$$P(T_a) = P_n\,\frac{T_{max} - T_a}{T_{max} - T_n} \tag{1}$$

**Noise.** Any resistor at the temperature $T$ has a noise voltage in the bandwidth $B$, whatever the current, of

$$v_n = \sqrt{4kTRB} \tag{2}$$

**High frequency.** The resistor is $R + j\omega L$ in parallel with $1/j\omega C$:

$$Z(\omega) = \frac{R + j\omega L}{1 + j\omega C\,(R + j\omega L)} \tag{3}$$

For a high resistor the capacitance bends it at $f \approx 1/2\pi RC$, for a low one the inductance at $f \approx R/2\pi L$.

## Compute

The best pair for the divider in each series; the drift with the temperature; the power; the noise; the impedance.

```ndsharp
using System.Numerics;
double[] E12 = { 1.0, 1.2, 1.5, 1.8, 2.2, 2.7, 3.3, 3.9, 4.7, 5.6, 6.8, 8.2 };
double[] E24 = { 1.0, 1.1, 1.2, 1.3, 1.5, 1.6, 1.8, 2.0, 2.2, 2.4, 2.7, 3.0, 3.3, 3.6, 3.9, 4.3, 4.7, 5.1, 5.6, 6.2, 6.8, 7.5, 8.2, 9.1 };
double[] E96 = Arange(0, 96).Map(k => Math.Round(100*Math.Pow(10, k/96.0))/100);
(double, double, double) BestPair(double[] E, double target)
{
    double best = 1e9, ra = 0, rb = 0;
    foreach (double a in E) foreach (double b in E) foreach (int dj in new[] { 0, 1 })
    {
        double A = a*1e3, B = b*1e3*Math.Pow(10, dj);
        double e = Math.Abs(B/(A + B)/target - 1);
        if (e < best) { best = e; ra = A; rb = B; }
    }
    return (best, ra, rb);
}
double target = 2.5/3.3;
string[] names = { "E12", "E24", "E96" }; double[][] Es = { E12, E24, E96 };
double[] tols = { 0.10, 0.05, 0.01 };
for (int k = 0; k < 3; k++)
{
    var (e, A, B) = BestPair(Es[k], target); double rr = B/(A + B), wc = e + (1 - rr)*2*tols[k];
    Console.WriteLine($"{names[k],-3} ({Es[k].Length,2} values, +-{100*tols[k],2:F0} %): Ra = {A,6:F0}, Rb = {B,6:F0}: ratio {rr:F5}, error {100*e:F3} % -> {3.3*rr:F4} V; worst case with the tolerances +-{100*wc:F2} % (+-{1e3*3.3*rr*wc:F0} mV)");
}
double MaxStep(double[] E) { double m = 0; for (int i = 1; i < E.Length; i++) m = Math.Max(m, E[i]/E[i - 1]); return m; }
Console.WriteLine($"largest step of the series: E12 {100*(MaxStep(E12) - 1):F1} %, E24 {100*(MaxStep(E24) - 1):F1} %, E96 {100*(MaxStep(E96) - 1):F2} %");
double dT = 50, r0 = 0.5;
foreach (double tc in new[] { 100.0, 25.0 })
{
    double Ra = 1e4*(1 + tc*1e-6*dT), Rb = 1e4*(1 - tc*1e-6*dT);
    Console.WriteLine($"TC +-{tc,3:F0} ppm/K, opposite signs, +{dT:F0} K: ratio {Rb/(Ra + Rb):F5} ({100*(Rb/(Ra + Rb)/r0 - 1):F3} %), output of 5 V: {1e3*5*(Rb/(Ra + Rb) - r0):F2} mV change");
}
double Pn = 0.25, Tn = 70, Tmax = 155, theta = (Tmax - Tn)/Pn;
double Pa(double Ta) => Pn*(Tmax - Ta)/(Tmax - Tn);
Console.WriteLine($"theta = {theta:F0} K/W; allowed power: {Pa(70):F3} W at 70 C, {Pa(100):F3} W at 100 C, {Pa(125):F3} W at 125 C; 10 mW heats by {0.01*theta:F1} K, 0.25 W by {Pn*theta:F0} K ({100*100e-6*Pn*theta:F2} % of R for 100 ppm/K)");
double kB = 1.380649e-23, B = 20e3, T = 300;
double Vn(double R) => Math.Sqrt(4*kB*T*R*B);
Console.WriteLine($"noise in 20 kHz: 1 kohm {1e6*Vn(1e3):F3} uV, 100 kohm {1e6*Vn(1e5):F2} uV, 1 Mohm {1e6*Vn(1e6):F2} uV (ratio of the last two {Vn(1e6)/Vn(1e5):F2})");
double L = 10e-9, Cb = 0.15e-12;
double Zf(double R, double fr)
{
    var w = 2*Math.PI*fr; var zs = new Complex(R, w*L);
    return Complex.Abs(zs/(1 + new Complex(0, w*Cb)*zs));
}
foreach (double R in new[] { 100.0, 1e4, 1e6 })
    Console.WriteLine($"{R,8:F0} ohm: corner by C {1e-6/(2*Math.PI*R*Cb):F1} MHz, by L {1e-6*R/(2*Math.PI*L):F1} MHz, |Z| at 1 GHz = {Zf(R, 1e9):F1} ohm");
double[] f = Logspace(5, 10, 100);
NewFigure();
Loglog(f, f.Map(x => Zf(100, x)), Blue, 2, label: "100 ohm");
Loglog(f, f.Map(x => Zf(1e4, x)), Orange, 2, label: "10 kohm");
Loglog(f, f.Map(x => Zf(1e6, x)), "#8c8c8c", 2, label: "1 Mohm");
XLabel("frequency (Hz)"); YLabel("|Z| (ohm)"); Title("A resistor is a resistor up to a corner: C for high values, L for low values"); Legend();
ShowFigure();
```

```text
E12 (12 values, +-10 %): Ra =   1500, Rb =   4700: ratio 0.75806, error 0.065 % -> 2.5016 V; worst case with the tolerances +-4.90 % (+-123 mV)
E24 (24 values, +- 5 %): Ra =   2400, Rb =   7500: ratio 0.75758, error 0.000 % -> 2.5000 V; worst case with the tolerances +-2.42 % (+-61 mV)
E96 (96 values, +- 1 %): Ra =   1150, Rb =   3570: ratio 0.75636, error 0.161 % -> 2.4960 V; worst case with the tolerances +-0.65 % (+-16 mV)
largest step of the series: E12 25.0 %, E24 15.4 %, E96 3.01 %
TC +-100 ppm/K, opposite signs, +50 K: ratio 0.49750 (-0.500 %), output of 5 V: -12.50 mV change
TC +- 25 ppm/K, opposite signs, +50 K: ratio 0.49938 (-0.125 %), output of 5 V: -3.12 mV change
theta = 340 K/W; allowed power: 0.250 W at 70 C, 0.162 W at 100 C, 0.088 W at 125 C; 10 mW heats by 3.4 K, 0.25 W by 85 K (0.85 % of R for 100 ppm/K)
noise in 20 kHz: 1 kohm 0.576 uV, 100 kohm 5.76 uV, 1 Mohm 18.20 uV (ratio of the last two 3.16)
     100 ohm: corner by C 10610.3 MHz, by L 1591.5 MHz, |Z| at 1 GHz = 124.9 ohm
   10000 ohm: corner by C 106.1 MHz, by L 159154.9 MHz, |Z| at 1 GHz = 1055.8 ohm
 1000000 ohm: corner by C 1.1 MHz, by L 15915494.3 MHz, |Z| at 1 GHz = 1061.0 ohm
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The three series reach the divider with the pairs 1.5k/4.7k (E12, error 0.065 %), 2.4k/7.5k (E24, exact: 2.5000 V) and 1.15k/3.57k (E96, error 0.16 %). The finest series is not the best *match*: the values of the E96 are all steps of $10^{1/96}$ of each other, so the ratio of two of them is itself a multiple of that step (2.4 %), and the target happens to fall half way; the E24 pair lands on it by chance. What decides is the tolerance: with the tolerances of the series, the worst case of the ratio is ±4.9 % (E12, 10 %), ±2.4 % (E24, 5 %) and ±0.65 % (E96, 1 %), that is ±123 mV, ±61 mV and ±16 mV on the 2.5 V. The temperature does the same: two 10 kΩ resistors with opposite coefficients of ±100 ppm/K, heated by 50 K, move the ratio by −0.5 % (−12.5 mV on 5 V); with metal film (±25 ppm/K), −0.125 %. A resistor of 0.25 W at 100 °C can take only 0.16 W, at 125 °C 0.09 W; it heats by 340 K/W, so 10 mW gives 3.4 K and 0.25 W gives 85 K (0.85 % of the resistance for 100 ppm/K). The noise of 100 kΩ in 20 kHz is 5.8 µV, 18 µV for 1 MΩ (the ratio $\sqrt{10}$). With 10 nH of lead and 0.15 pF of body, 1 MΩ is a capacitor from 1 MHz, 10 kΩ from 106 MHz, and at 1 GHz both have an impedance of about 1 kΩ (1/ωC): 100 Ω is an inductor of 125 Ω.

## Check

```ndsharp
var p12 = BestPair(E12, target); var p24 = BestPair(E24, target); var p96 = BestPair(E96, target);
Check(p12.Item1 < 0.001 && p24.Item1 < 1e-4 && p96.Item1 < 0.002, "best pairs");
double W((double, double, double) p, double tl) => p.Item1 + (1 - p.Item3/(p.Item2 + p.Item3))*2*tl;
Check(W(p96, 0.01) < W(p24, 0.05) && W(p24, 0.05) < W(p12, 0.10) && W(p96, 0.01) < 0.007, "the tolerance decides");
Check(Abs(MaxStep(E12) - 1.25) < 1e-9 && MaxStep(E96) < 1.031, "steps");
double RaT = 1e4*(1 + 100e-6*dT), RbT = 1e4*(1 - 100e-6*dT);
Check(Abs(RbT/(RaT + RbT) - 0.4975) < 1e-5, "drift of the divider");
Check(Abs(Pa(100) - 0.1618) < 1e-3 && Abs(theta - 340) < 1e-9, "derating");
Check(Abs(Vn(1e6)/Vn(1e5) - Math.Sqrt(10)) < 1e-12 && Abs(1e6*Vn(1e5) - 5.76) < 0.02, "noise");
Check(Abs(Zf(1e6, 1e9) - 1/(2*Math.PI*1e9*Cb)) < 0.03*1061 && Zf(100, 1e9) > 1.2*100 && Abs(Zf(1e4, 1e5)/1e4 - 1) < 1e-3, "high frequency");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The preferred values are a geometric series, and a tolerance equal to half the step makes the series cover every value; a divider from them has the error of the pair (0.07 % to 0.16 % here) **plus** the tolerance of the resistors, which dominates: a 1 % pair is 4 to 8 times better in the worst case than a 5 % one. The temperature coefficient moves a divider only through the *difference* of the coefficients of its two resistors, so two of the same kind at the same temperature track each other. The power is limited by the heating of the body and falls linearly above the temperature of the rating; every resistor makes a noise of $\sqrt{4kTRB}$, and above a corner at $1/2\pi RC$ (high values) or $R/2\pi L$ (low values) it is a capacitor or an inductor.

## Limits

- The preferred values of the E12 and E24 are tabulated (they are not exactly the rounded powers of $10^{1/n}$ for a few values), those of the E48 and above are the rounded powers.
- The temperature coefficient is not linear on a wide range, and the resistance also changes with ageing (a fraction of a per cent a year for a good film) and with the voltage across a very high resistor.
- The model of the high frequency is a first order one: a real part has a distributed structure (the film, the caps), and a wire-wound resistor is mostly an inductor.
- Low-frequency noise is added to the thermal one in carbon and thick-film parts ("excess" noise, proportional to the current), which does not appear in (2).
- The rating of a resistor on a board depends on the copper that cools it; the derating curve of the datasheet is for a stated mounting.

## Exercises

1. What resistor of the E24 is nearest to 3.17 kΩ, and what is the error?
2. A resistor of 47 kΩ is across a 300 K environment, measured in 10 kHz. What is its noise voltage?
3. At what frequency is a 10 kΩ resistor with 0.2 pF of stray capacitance 3 dB lower (for the capacitance only)?

### Solutions

1. The E24 has 3.0 and 3.3: the nearest to 3.17 is 3.3 kΩ (+4.1 %); 3.0 is −5.4 %. (The error of the series is up to 5 %: a precision part from the E96, 3.16 kΩ, is 0.3 % away.)
2. $v_n = \sqrt{4\cdot1.38\cdot10^{-23}\cdot300\cdot47\,000\cdot10\,000} = 2.79$ µV.
3. $f = 1/(2\pi RC) = 1/(2\pi\cdot10^4\cdot2\cdot10^{-13}) = 79.6$ MHz.
