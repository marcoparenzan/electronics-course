# 21.2 S-parameters

**Question.** At radio frequencies one cannot short or open a port to measure it, and voltages and currents are not what an instrument reads: it sends a wave into a 50 Ω port and measures the waves that come back. What are the four numbers that describe a two-port in this way, how are they computed from a circuit, and what do they say about a cascade?

**You need:** [chapter 21.1](../01-the-smith-chart/lesson.m.md) and [chapter 3.7](../../03-complex-numbers-and-alternating-current/07-decibels-and-logarithmic-scales/lesson.m.md). **You get:** $S_{11}$, $S_{21}$, $S_{12}$, $S_{22}$ as ratios of waves, the computation from the ABCD matrices of series and shunt elements, a third-order low-pass filter and a resistive attenuator as examples, the check by conservation of power, and the effect of an attenuator on the input match.

## The circuit

A low-pass filter of three elements between a source and a load of 50 Ω, with and without a 6 dB attenuator in front of it.

| Symbol | Meaning | Value |
|---|---|---|
| $Z_0$ | reference impedance of the ports | 50 Ω |
| $f_c$ | cut-off of the filter | 100 MHz |
| $C_1$, $L_2$, $C_3$ | Butterworth, third order | 31.8 pF, 159 nH, 31.8 pF |
| attenuator | T of resistors, 6 dB | 16.6 Ω, 66.9 Ω, 16.6 Ω |

The filter is the maximally flat (Butterworth) one of third order for 50 Ω; the attenuator is computed in the lesson. Both are **ideal**: no losses in the inductor and the capacitors.

```ndsharp
Schematic("The filter between port 1 and port 2",
    "terminal 0,6 @left port 1",
    "inductor 0,6 4,6 L_2",
    "dot 0,6",
    "capacitor 0,6 0,3 C_1",
    "ground 0,3",
    "dot 4,6",
    "capacitor 4,6 4,3 C_3",
    "ground 4,3",
    "terminal 4,6 @right port 2");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

With the incident waves $a_1$, $a_2$ and the reflected ones $b_1$, $b_2$ (normalised so that $|a|^2$ is the power) a two-port is

$$\begin{pmatrix} b_1 \\ b_2 \end{pmatrix} = \begin{pmatrix} S_{11} & S_{12} \\ S_{21} & S_{22} \end{pmatrix}\begin{pmatrix} a_1 \\ a_2 \end{pmatrix}, \qquad S_{11} = \left.\frac{b_1}{a_1}\right|_{a_2 = 0} \tag{1}$$

with $a_2 = 0$ meaning that port 2 is closed on $Z_0$ (not short or open). $S_{11}$ is the reflection coefficient of chapter 21.1 seen at port 1; $S_{21}$ is the transmission, and $-20\log_{10}|S_{21}|$ the insertion loss.

Series and shunt elements have simple ABCD matrices, $\begin{pmatrix}1 & Z\\0 & 1\end{pmatrix}$ and $\begin{pmatrix}1 & 0\\Y & 1\end{pmatrix}$, and a cascade is their product. From the product,

$$S_{11} = \frac{A + B/Z_0 - CZ_0 - D}{\Delta},\quad S_{21} = \frac{2}{\Delta},\quad S_{12} = \frac{2(AD - BC)}{\Delta},\quad S_{22} = \frac{-A + B/Z_0 - CZ_0 + D}{\Delta} \tag{2}$$

with $\Delta = A + B/Z_0 + CZ_0 + D$. For a passive reciprocal circuit $AD - BC = 1$ and $S_{12} = S_{21}$. If it has **no loss**, the power that does not go back goes through:

$$|S_{11}|^2 + |S_{21}|^2 = 1 \tag{3}$$

**Butterworth filter.** For the order 3 and the cut-off $\omega_c$: $C_1 = C_3 = 1/(Z_0\omega_c)$, $L_2 = 2Z_0/\omega_c$, and $|S_{21}|^2 = 1/(1 + (f/f_c)^6)$.

**Attenuator.** A T of two series resistors $R_s = Z_0\frac{K-1}{K+1}$ and a shunt one $R_p = \frac{2Z_0K}{K^2 - 1}$, with $K = 10^{\mathrm{dB}/20}$, has $S_{11} = 0$ and $S_{21} = 1/K$. In front of a mismatched circuit it reduces the reflection seen at the input by $1/K^2$: $|S_{11}'| \approx |S_{11}|/K^2$.

## Compute

The matrices are carried as four arrays $A, B, C, D$ over the frequency, and multiplied element by element.

```ndsharp
using System.Numerics;
double Z0 = 50, fc = 100e6, wc = 2*Math.PI*fc;
double C1 = 1/(Z0*wc), L2 = 2*Z0/wc, C3 = C1;
double K = Math.Pow(10, 6.0/20), Rs = Z0*(K - 1)/(K + 1), Rp = 2*Z0*K/(K*K - 1);
Complex J = Complex.ImaginaryOne;
Console.WriteLine($"C1 = C3 = {C1*1e12:F2} pF, L2 = {L2*1e9:F1} nH; attenuator K = {K:F4}, Rs = {Rs:F2} ohm, Rp = {Rp:F2} ohm");
(Complex A, Complex B, Complex C, Complex D) Casc((Complex A, Complex B, Complex C, Complex D) m1, (Complex A, Complex B, Complex C, Complex D) m2) =>
    (m1.A*m2.A + m1.B*m2.C, m1.A*m2.B + m1.B*m2.D, m1.C*m2.A + m1.D*m2.C, m1.C*m2.B + m1.D*m2.D);
(Complex s11, Complex s21, Complex s12, Complex s22) SParams((Complex A, Complex B, Complex C, Complex D) m)
{
    var dl = m.A + m.B/Z0 + m.C*Z0 + m.D;
    return ((m.A + m.B/Z0 - m.C*Z0 - m.D)/dl, 2/dl, 2*(m.A*m.D - m.B*m.C)/dl, (-m.A + m.B/Z0 - m.C*Z0 + m.D)/dl);
}
(Complex, Complex, Complex, Complex) LowPass(double fr)
{
    double w = 2*Math.PI*fr;
    var m = Casc((1, 0, J*w*C1, 1), (1, J*w*L2, 0, 1));
    return Casc(m, (1, 0, J*w*C3, 1));
}
(Complex, Complex, Complex, Complex) Pad()
{
    var m = Casc((1, Rs, 0, 1), (1, 0, 1/Rp, 1));
    return Casc(m, (1, Rs, 0, 1));
}
double[] f = Logspace(6, 9, 300);
var S = f.Select(x => SParams(LowPass(x))).ToArray();
double Db(Complex c) => 20*Math.Log10(c.Magnitude);
var t21 = SParams(LowPass(fc)).s21; var u21 = SParams(LowPass(10*fc)).s21;
double maxPow = S.Max(s => Math.Abs(s.s11.Magnitude*s.s11.Magnitude + s.s21.Magnitude*s.s21.Magnitude - 1));
double maxRec = S.Max(s => (s.s12 - s.s21).Magnitude);
Console.WriteLine($"filter: S21 at fc = {Db(t21):F3} dB, at 10 fc = {Db(u21):F2} dB; S21 at 1 MHz = {Db(S[0].s21):F4} dB; max | |S11|^2 + |S21|^2 - 1 | = {maxPow:E2}; max |S12 - S21| = {maxRec:E2}");
var P = SParams(Pad());
Console.WriteLine($"attenuator: max |S11| = {P.s11.Magnitude:E2}, S21 = {Db(P.s21):F3} dB");
var Sc = f.Select(x => SParams(Casc(Pad(), LowPass(x)))).ToArray();
int k3 = Array.FindIndex(f, x => x >= 300e6);
Console.WriteLine($"at {f[k3]/1e6:F0} MHz: filter |S11| = {S[k3].s11.Magnitude:F3} ({Db(S[k3].s11):F2} dB), with the attenuator in front {Sc[k3].s11.Magnitude:F3} ({Db(Sc[k3].s11):F2} dB); ratio {Sc[k3].s11.Magnitude/S[k3].s11.Magnitude:F3}, 1/K^2 = {1/(K*K):F3}");
NewFigure();
Semilogx(f.Map(x => x/1e6), S.Select(s => Db(s.s21)).ToArray(), Blue, 2, label: "S21");
Semilogx(f.Map(x => x/1e6), S.Select(s => Db(s.s11)).ToArray(), Orange, 2, label: "S11");
Semilogx(f.Map(x => x/1e6), Sc.Select(s => Db(s.s11)).ToArray(), "#8c8c8c", 2, label: "S11 with the attenuator");
XLabel("frequency (MHz)"); YLabel("dB"); Title("S-parameters of the filter, and S11 with a 6 dB attenuator in front"); Legend();
ShowFigure();
```

```text
C1 = C3 = 31.83 pF, L2 = 159.2 nH; attenuator K = 1.9953, Rs = 16.61 ohm, Rp = 66.93 ohm
filter: S21 at fc = -3.010 dB, at 10 fc = -60.00 dB; S21 at 1 MHz = -0.0000 dB; max | |S11|^2 + |S21|^2 - 1 | = 7.77E-016; max |S12 - S21| = 7.80E-015
attenuator: max |S11| = 5.56E-017, S21 = -6.000 dB
at 301 MHz: filter |S11| = 0.999 (-0.01 dB), with the attenuator in front 0.251 (-12.01 dB); ratio 0.251, 1/K^2 = 0.251
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The filter gives $-3.01$ dB at 100 MHz and $-60$ dB at 1 GHz; below the cut-off it is transparent ($S_{21} = 0$ dB) and matched. Above it, $S_{11}$ approaches 0 dB: the filter is a reflector, not an absorber, and the power that does not go through comes back to the source (the sum of $|S_{11}|^2$ and $|S_{21}|^2$ is 1 to rounding). The attenuator of 6 dB is matched at every frequency by itself; with it in front, the reflection seen by the source at 300 MHz drops by $1/K^2 = 1/4$, that is 12 dB, at the cost of 6 dB of signal.

## Check

```ndsharp
Check(Abs(Db(t21) + 3.0103) < 1e-3 && Abs(Db(u21) + 10*Math.Log10(1 + 1e6)) < 1e-3, "Butterworth: -3.01 dB at fc, 10 log(1 + (f/fc)^6) at 10 fc");
Check(maxPow < 1e-12 && maxRec < 1e-12, "(3) and reciprocity");
Check(P.s11.Magnitude < 1e-12 && Abs(P.s21.Magnitude - 1/K) < 1e-12, "attenuator");
Check(Abs(Sc[k3].s11.Magnitude/S[k3].s11.Magnitude/(1/(K*K)) - 1) < 0.1 && Abs(Sc[k3].s21.Magnitude - S[k3].s21.Magnitude/K) < 1e-12, "cascade");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

S-parameters are the four ratios of waves at two ports closed on $Z_0$. They follow from the ABCD matrices of the elements by (2), and for a circuit without loss $|S_{11}|^2 + |S_{21}|^2 = 1$. The third-order Butterworth filter of 100 MHz has $S_{21} = -3.01$ dB at the cut-off and $-60$ dB at 1 GHz, and reflects what it does not pass; a 6 dB attenuator in front of it is itself matched, costs 6 dB and improves the return loss seen by the source by 12 dB.

## Limits

- The filter is ideal. Real inductors and capacitors have loss ($Q$ of a few tens to hundreds) and the cut-off is rounded; with loss $|S_{11}|^2 + |S_{21}|^2 < 1$ and the difference is the power absorbed.
- The matrices are for lumped elements. At the frequencies where an element is a sizable fraction of a wavelength (chapters 19.1 and 19.3) it has to be a piece of line, with its ABCD matrix.
- The attenuator is exact only if it is matched at both ports; in front of the filter, the reflected wave that goes back through the pad is 12 dB lower, but it is still reflected again by the source if it is mismatched.
- The reference impedance is the same at the two ports: other choices change the numbers (not the physics).

## Exercises

1. A two-port has $S_{21} = 0.1$. What is the insertion loss in dB and the power ratio?
2. A 10 dB T attenuator: $K$, $R_s$ and $R_p$.
3. Two filters with $S_{21} = -3$ dB at their cut-off are cascaded through a matched pad. What is the total at that frequency?

### Solutions

1. $-20\log_{10}0.1 = 20$ dB of insertion loss; the power ratio is $|S_{21}|^2 = 0.01$.
2. $K = 10^{0.5} = 3.162$; $R_s = 50\cdot2.162/4.162 = 25.97$ Ω; $R_p = 100\cdot3.162/(10 - 1) = 35.14$ Ω.
3. The dB add: $-3 - 3 = -6$ dB (the losses of a matched cascade add up; with a mismatch the two reflections interact and it is not so simple).
