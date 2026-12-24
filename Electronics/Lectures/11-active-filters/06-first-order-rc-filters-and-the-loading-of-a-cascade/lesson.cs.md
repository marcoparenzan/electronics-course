# 11.6 First-order RC filters, and why two in a row are not twice one

**Question.** One resistor and one capacitor make a low-pass or a high-pass filter: where is the corner, how much does it attenuate one decade away, how does the phase move? And if one section is not steep enough, why does a second identical section *in a row* give −9.5 dB at the corner and not −6 dB?

**You need:** [lesson 3.3](../../03-complex-numbers-and-alternating-current/03-impedance/lesson.m.md) (impedance) and [lesson 3.7](../../03-complex-numbers-and-alternating-current/07-decibels-and-logarithmic-scales/lesson.m.md) (decibels). **You get:** the corner frequency of an RC section, the gain and phase of the low-pass and high-pass at five frequencies, the response of two sections with and without a buffer between them, and the reason the active filters of this part use op-amps.

## The circuit

A resistor $R$ in series and a capacitor $C$ to ground (low-pass), or the two swapped (high-pass), driven by an ideal source and read by an ideal (infinite-impedance) input.

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | resistor | 10 kΩ |
| $C$ | capacitor | 10 nF |
| $f_c$ | corner $1/(2\pi RC)$ | 1 591.5 Hz |
| cascade | two identical sections | buffered or not |

The values are **chosen for the lesson**.

## Equations

The low-pass is a divider of $R$ and $1/(j\omega C)$:

$$H_{LP} = \frac{1}{1 + j f/f_c}, \qquad H_{HP} = \frac{j f/f_c}{1 + j f/f_c}, \qquad f_c = \frac{1}{2\pi RC} \tag{1}$$

At the corner $|H| = 1/\sqrt2$ (−3.01 dB) and the phase is −45° (low-pass) or +45° (high-pass); far from it the slope is 20 dB per decade.

**Two sections with a buffer** multiply: $H = H_{LP}^2$, so −6.02 dB at $f_c$.

**Two sections without a buffer:** the second loads the first; solving the ladder gives

$$H = \frac{1}{1 + 3\,s\tau + (s\tau)^2}, \qquad s\tau = j f/f_c \tag{2}$$

so at $f_c$ the gain is $1/3$ (−9.54 dB): the corner moves down and the knee is softer.

## Compute

```ndsharp
using System.Numerics;
double R = 10e3, C = 10e-9;
double fc = 1/(2*Math.PI*R*C);
Console.WriteLine($"corner frequency {fc:0.0} Hz, time constant {R*C*1e6:0} us");
Console.WriteLine();
Console.WriteLine("f/fc   low-pass (dB)  phase (deg)   high-pass (dB)  phase (deg)");
var j = Complex.ImaginaryOne;
foreach (var x in new[] { 0.1, 0.5, 1, 2, 10 })
{
    var hl = 1/(1 + j*x); var hh = j*x/(1 + j*x);
    Console.WriteLine($"{x,-5:0.##}  {20*Math.Log10(hl.Magnitude),-13:0.00}  {hl.Phase*180/Math.PI,-12:0.0}  {20*Math.Log10(hh.Magnitude),-14:0.00}  {hh.Phase*180/Math.PI:0.0}");
}
Console.WriteLine();
Console.WriteLine("f/fc   buffered (dB)   unbuffered (dB)");
foreach (var x in new[] { 0.1, 0.5, 1, 2, 10 })
{
    var hb = 1/((1 + j*x)*(1 + j*x)); var hu = 1/(1 + 3*j*x - x*x);
    Console.WriteLine($"{x,-5:0.##}  {20*Math.Log10(hb.Magnitude),-14:0.00}  {20*Math.Log10(hu.Magnitude):0.00}");
}
double xb = Math.Sqrt(Math.Sqrt(2) - 1);
double xu = Math.Sqrt((Math.Sqrt(53) - 7)/2);
Console.WriteLine($"-3 dB point: one section {fc:0} Hz, two buffered {fc*xb:0} Hz, two unbuffered {fc*xu:0} Hz");
var f = Logspace(1, 5, 300);
NewFigure();
Semilogx(f, f.Map(v => 20*Math.Log10((1/(1 + j*v/fc)).Magnitude)), "#8c8c8c", 2, label: "one");
Semilogx(f, f.Map(v => 20*Math.Log10((1/((1 + j*v/fc)*(1 + j*v/fc))).Magnitude)), "#2a78d6", 2, label: "buffered");
Semilogx(f, f.Map(v => 20*Math.Log10((1/(1 + 3*j*v/fc - v*v/(fc*fc))).Magnitude)), "#eb6834", 2, label: "loaded");
XLabel("frequency (Hz)"); YLabel("gain (dB)");
Title("One RC (gray), two buffered (blue), two loaded (orange)");
ShowFigure();
```

```text
corner frequency 1591.5 Hz, time constant 100 us

f/fc   low-pass (dB)  phase (deg)   high-pass (dB)  phase (deg)
0.1    -0.04          -5.7          -20.04          84.3
0.5    -0.97          -26.6         -6.99           63.4
1      -3.01          -45.0         -3.01           45.0
2      -6.99          -63.4         -0.97           26.6
10     -20.04         -84.3         -0.04           5.7

f/fc   buffered (dB)   unbuffered (dB)
0.1    -0.09           -0.29
0.5    -1.94           -4.49
1      -6.02           -9.54
2      -13.98          -16.53
10     -40.09          -40.29
-3 dB point: one section 1592 Hz, two buffered 1024 Hz, two unbuffered 596 Hz
```

![Figure 1](lesson.cs_images/cell-002-1.png)

10 kΩ and 10 nF put the corner at **1 591.5 Hz** (τ = 100 µs). The low-pass loses 0.04 dB a decade below, **−3.01 dB and −45°** at the corner, −20.04 dB and −84.3° a decade above; the high-pass is its mirror. Two sections with a buffer give −6.02 dB at the corner and −40.09 dB a decade above; without the buffer the second section loads the first and the corner gives **−9.54 dB** (one third), and at half the corner frequency −4.49 dB instead of −1.94 dB. The −3 dB point is at 1 592 Hz for one section, 1 024 Hz for two buffered sections and only **596 Hz** for two loaded ones.

## Check

```ndsharp
Check(Abs(fc - 1591.5) < 0.05, "corner");
Check(Abs(20*Math.Log10((1/(1 + j)).Magnitude) + 3.01) < 0.005 && Abs((1/(1 + j)).Phase*180/Math.PI + 45) < 1e-9, "minus three dB");
Check(Abs((1/(1 + 3*j - 1)).Magnitude - 1/3.0) < 1e-12, "one third at the corner");
Check(Abs((1/(1 + 3*j*xu - xu*xu)).Magnitude - 1/Math.Sqrt(2)) < 1e-9 && Abs(fc*xu - 596) < 0.5, "loaded corner");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

An RC section is a frequency-dependent divider: flat on one side of $f_c = 1/(2\pi RC)$, falling at 20 dB per decade on the other, −3 dB and ±45° at the corner. It is the filter of every input, every decoupling and every anti-alias stage. One section is often not steep enough, and the obvious fix, a second section in a row, does not work as expected: the second section draws current from the first, so the two do not multiply, the corner moves down by a factor of 2.7 and the knee becomes soft. Two remedies exist: make the second section of much higher impedance (ten times $R$, a tenth of $C$), or put a buffer (an op-amp follower) between them; going further, an op-amp with feedback shapes the poles directly, which is what the Sallen-Key and multiple-feedback filters of this part do (lessons 11.3–11.4).

## Limits

- The source is assumed to have zero impedance and the load infinite impedance; a real source resistance adds to $R$ and a real load divides the output.
- The capacitor is ideal: a ceramic of class 2 loses capacitance with the voltage, which moves the corner (lesson 22.10).
- A first-order filter has no overshoot and no resonance; filters of higher order (lesson 11.2) trade flatness, steepness and phase.
- The phase shift is a delay that matters in feedback loops (part 9) and in audio crossovers (lesson 14.5).
- The tolerance of $R$ and $C$ (5 % and 10 %) moves the corner by up to 15 %.

## Exercises

1. Which capacitor gives a corner of 100 Hz with 47 kΩ?
2. How much does a low-pass at 1 kHz attenuate a 50 kHz switching ripple?
3. A second section of 100 kΩ and 1 nF follows the first without a buffer: is the loading important?

### Solutions

1. $C = 1/(2\pi\cdot47\,\mathrm{k}\Omega\cdot100) = 33.9$ nF (33 nF).
2. $|H| = 1/\sqrt{1 + 50^2} = 0.020$, −34.0 dB.
3. Little: the second section has ten times the impedance, so it loads the first by about 10 %; the response is close to the buffered one.
