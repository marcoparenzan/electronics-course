# 21.3 Matching with an L network

**Question.** A 200 Ω load must be fed from a 50 Ω source at 100 MHz with the most power and no line to cut. What two components do it, in which order, and why does a bigger ratio of resistances give a narrower match and a larger loss in the inductor?

**You need:** [chapter 21.1](../01-the-smith-chart/lesson.m.md) and [chapter 3.6](../../03-complex-numbers-and-alternating-current/06-resonance-and-q/lesson.m.md). **You get:** the series–shunt L network that transforms a resistance into another, its design from the quality factor $Q = \sqrt{R_H/R_L - 1}$, the bandwidth of the match as a function of $Q$, and the loss that comes from the quality factor of the inductor.

## The circuit

From the source (50 Ω, the low resistance) a series inductor, then a shunt capacitor across the load (the high resistance).

| Symbol | Meaning | Value |
|---|---|---|
| $R_L$ | resistance of the source side (the low one) | 50 Ω |
| $R_H$ | load (the high one) | 200 Ω; also 800 Ω and 3200 Ω for the bandwidth |
| $f_0$ | frequency of the match | 100 MHz |
| $Q_L$ | quality factor of the inductor | 50 |

The quality factor of the inductor is **chosen for the lesson**, of the size of an air-core coil at this frequency; it is not that of a particular part.

```ndsharp
Schematic("The L network: series L, shunt C across the high resistance",
    "terminal 0,6 @left 50 ohm side",
    "inductor 0,6 4,6 L",
    "dot 4,6",
    "capacitor 4,6 4,3 C",
    "ground 4,3",
    "wire 4,6 7,6",
    "resistor 7,6 7,3 R_H",
    "ground 7,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

A resistor $R_H$ in parallel with a capacitor of reactance $X_p$ is equivalent, at one frequency, to a resistor $R_L$ in series with a reactance $X_s$, when

$$Q = \frac{R_H}{X_p} = \frac{X_s}{R_L}, \qquad R_L = \frac{R_H}{1 + Q^2} \tag{1}$$

so the series inductor, of reactance $X_s = Q R_L$, cancels the series reactance of the capacitor and leaves the resistance $R_L$. The design is

$$Q = \sqrt{\frac{R_H}{R_L} - 1}, \qquad L = \frac{Q R_L}{\omega_0}, \qquad C = \frac{Q}{\omega_0 R_H} \tag{2}$$

This is exact at $\omega_0$ only. Away from it the impedance seen from the source is $Z_{in} = j\omega L + 1/(j\omega C + 1/R_H)$ and the reflection coefficient is $\Gamma = (Z_{in} - R_L)/(Z_{in} + R_L)$. Near $\omega_0$ it grows with a slope proportional to $Q$: the fractional bandwidth for $|\Gamma| < \Gamma_{max}$ is

$$\frac{\Delta f}{f_0} \approx \frac{2\,\Gamma_{max}}{Q} \tag{3}$$

**Loss.** If the inductor has a quality factor $Q_L$ it has a series resistance $X_s/Q_L$. The input resistance is then $R_L + X_s/Q_L$ and only the fraction $R_L/(R_L + X_s/Q_L)$ of the power reaches the load: the loss is approximately

$$1 - \eta \approx \frac{X_s}{Q_L R_L} = \frac{Q}{Q_L} \tag{4}$$

A larger transformation ratio means a larger $Q$: a narrower band and more loss.

## Compute

The design for 200 Ω and the sweep of $|\Gamma|$ from $0.2f_0$ to $3f_0$, for the three ratios; then the loss with the inductor of $Q_L = 50$.

```ndsharp
using System.Numerics;
double RL = 50, f0 = 100e6, w0 = 2*Math.PI*f0, QL = 50;
double[] f = Linspace(0.2, 3, 28001).Map(x => x*f0);
double[] RHs = { 200, 800, 3200 }; string[] cols = { Blue, Orange, "#8c8c8c" };
var Qs = new double[3]; var bws = new double[3]; var Ls = new double[3]; var Cs = new double[3];
NewFigure();
for (int j = 0; j < 3; j++)
{
    double RH = RHs[j], Q = Math.Sqrt(RH/RL - 1), L = Q*RL/w0, C = Q/(w0*RH);
    var g = f.Select(x => { double w = 2*Math.PI*x; Complex Zin = Complex.ImaginaryOne*w*L + 1/(Complex.ImaginaryOne*w*C + 1/RH); return ((Zin - RL)/(Zin + RL)).Magnitude; }).ToArray();
    var ok = f.Where((x, k) => g[k] < 0.1).Select(x => x/f0).ToArray();
    double bw = ok.Max() - ok.Min();
    Console.WriteLine($"RH = {RH,4:F0}: Q = {Q:F3}, L = {L*1e9:F1} nH, C = {C*1e12:F2} pF, min |Gamma| = {g.Min():E1}, |Gamma| < 0.1 from {ok.Min():F4} to {ok.Max():F4} f0 (bandwidth {bw:F4}, bandwidth*Q = {bw*Q:F3})");
    Qs[j] = Q; bws[j] = bw; Ls[j] = L; Cs[j] = C;
    Semilogx(f.Map(x => x/f0), g.Map(x => 20*Math.Log10(x + 1e-6)), cols[j], 2, label: $"{RH:F0} ohm (Q = {Q:F1})");
}
XLabel("frequency / f0"); YLabel("|Gamma| (dB)"); Title("A larger ratio gives a narrower match"); Legend();
ShowFigure();
double Xs = Qs[0]*RL, r = Xs/QL;
Complex Zp = 1/(Complex.ImaginaryOne*w0*Cs[0] + 1.0/200);
Complex Zi = r + Complex.ImaginaryOne*w0*Ls[0] + Zp;
double eta = (Zp.Magnitude*Zp.Magnitude/200)/Zi.Real;
Console.WriteLine($"inductor Q = {QL:F0}: series resistance {r:F2} ohm, efficiency {eta:F4} ({10*Math.Log10(eta):F3} dB), loss {1 - eta:F4} against Q/QL = {Qs[0]/QL:F4}");
```

```text
RH =  200: Q = 1.732, L = 137.8 nH, C = 13.78 pF, min |Gamma| = 2.0E-016, |Gamma| < 0.1 from 0.9306 to 1.0648 f0 (bandwidth 0.1342, bandwidth*Q = 0.232)
RH =  800: Q = 3.873, L = 308.2 nH, C = 7.71 pF, min |Gamma| = 7.1E-017, |Gamma| < 0.1 from 0.9729 to 1.0264 f0 (bandwidth 0.0535, bandwidth*Q = 0.207)
RH = 3200: Q = 7.937, L = 631.6 nH, C = 3.95 pF, min |Gamma| = 7.1E-017, |Gamma| < 0.1 from 0.9872 to 1.0126 f0 (bandwidth 0.0254, bandwidth*Q = 0.202)
```

![Figure 2](lesson.cs_images/cell-004-1.png)

```text
inductor Q = 50: series resistance 1.73 ohm, efficiency 0.9665 (-0.148 dB), loss 0.0335 against Q/QL = 0.0346
```

For 200 Ω the network is a series inductor of 137.8 nH and a shunt capacitor of 13.8 pF ($Q = 1.73$): at $f_0$ the reflection is zero, and it stays under 0.1 (20 dB of return loss) over 13 % of $f_0$. For 800 Ω ($Q = 3.9$) the band is 5.4 %, for 3200 Ω ($Q = 7.9$) 2.6 %: the product of band and $Q$ is about 0.2, as (3) says. With an inductor of $Q_L = 50$ the loss at $f_0$ is 3.3 % (0.15 dB) for 200 Ω; it would be four times as much at $Q = 7.9$.

## Check

```ndsharp
Check(Abs(Qs[0] - Sqrt(3)) < 1e-12 && Abs(Ls[0]*1e9 - 137.83) < 0.01 && Abs(Cs[0]*1e12 - 13.78) < 0.01, "(2)");
Check(Enumerable.Range(0, 3).All(j => bws[j]*Qs[j] > 0.19 && bws[j]*Qs[j] < 0.25), "(3): bandwidth * Q is about 2 * 0.1");
Check(bws[0] > bws[1] && bws[1] > bws[2], "a larger ratio is narrower");
Check(Abs((1 - eta)/(Qs[0]/QL) - 1) < 0.05, "(4)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

To match 200 Ω to 50 Ω at 100 MHz: a series inductor of 137.8 nH on the 50 Ω side and a shunt capacitor of 13.8 pF on the 200 Ω side, from $Q = \sqrt{R_H/R_L - 1}$. The match is perfect at $f_0$ only, wide about $0.2/Q$ of $f_0$ for a return loss of 20 dB, and loses about $Q/Q_L$ of the power in the inductor.

## Limits

- The network is a *narrow-band* match by construction: the larger the ratio, the narrower. A wider band needs more sections, as with the chain of quarter-wave sections of chapter 19.3.
- Only the inductor has loss; the capacitor has a quality factor of hundreds and is neglected, and so are the parasitic capacitance of the coil and the inductance of the leads, which at 100 MHz move the values by a few per cent.
- The design is for real resistances; a load with a reactance is first brought to a resistance by absorbing its reactance in $L$ or $C$.
- The same transformation can be done with a series capacitor and a shunt inductor (a high-pass); the two differ in what they pass outside the band (a DC path for the second).

## Exercises

1. Design the network for 50 Ω to 100 Ω at 50 MHz.
2. How much does the loss become for $R_H = 3200$ Ω and $Q_L = 50$?
3. What is the bandwidth for $|\Gamma| < 0.2$ of the 800 Ω match?

### Solutions

1. $Q = 1$; $L = QR_L/\omega_0 = 50/(2\pi\,50\cdot10^6) = 159$ nH; $C = Q/(\omega_0 R_H) = 1/(2\pi\,50\cdot10^6\cdot100) = 31.8$ pF.
2. $Q/Q_L = 7.94/50 = 16$ % (to first order), about 0.75 dB; the approximation (4) is less accurate when the loss is not small.
3. From (3), $2\cdot0.2/3.87 \approx 10$ % of $f_0$.
