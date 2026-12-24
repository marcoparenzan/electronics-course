# 19.8 Filtering a supply rail: the LC filter and its damping

**Question.** An analogue section takes its 3.3 V from the same rail as a switching regulator and a microcontroller, which fill it with ripple at hundreds of kilohertz. An inductor (or a ferrite bead) and a capacitor between the two make a low-pass filter. How much does it attenuate at 1 MHz, why can it *amplify* noise near its own resonance, and how is that resonance damped without losing the DC voltage?

**You need:** [lesson 3.6](../../03-complex-numbers-and-alternating-current/06-resonance-and-q/lesson.m.md) (resonance and Q) and [lesson 19.5](../05-decoupling-and-ground-bounce/lesson.m.md) (decoupling). **You get:** the resonance and characteristic impedance of the filter, its peak and its attenuation at 1 MHz with and without a damping branch, the DC drop, and the two frequency responses.

## The circuit

From the noisy rail an inductor $L$ (with its winding resistance $R_L$) feeds the clean rail, which has a ceramic capacitor $C$ to ground and the analogue load. A second branch, a resistor $R_d$ in series with a larger capacitor $C_d = nC$, can be added across $C$ to damp the resonance: at DC it carries no current and drops no voltage.

| Symbol | Meaning | Value |
|---|---|---|
| $L$, $R_L$ | inductor, winding resistance | 10 µH, 0.1 Ω |
| $C$ | ceramic capacitor (ESR 5 mΩ) | 10 µF |
| load | analogue section | 20 mA at 3.3 V (165 Ω) |
| $n$ | ratio of the damping capacitor | 4 ($C_d$ = 40 µF) |
| $R_d$ | damping resistor | from the formula, about 0.6 Ω |

The values are **chosen for the lesson**.

## Equations

The undamped filter resonates at

$$f_0 = \frac{1}{2\pi\sqrt{LC}}, \qquad R_0 = \sqrt{L/C} \tag{1}$$

and its quality factor is set by what damps it. A light load (165 Ω against $R_0$ = 1 Ω) damps nothing; the winding resistance gives $Q \approx R_0/R_L$ = 10, so noise at $f_0$ comes out about ten times larger than it went in. Well above $f_0$ the attenuation grows as $(f_0/f)^2$, 40 dB per decade.

The transfer function is a divider between the series branch and the shunt branches:

$$H(j\omega) = \frac{Z_{sh}}{Z_{sh} + R_L + j\omega L}, \qquad \frac{1}{Z_{sh}} = \frac{1}{R_{load}} + \frac{1}{ESR + \frac{1}{j\omega C}} + \frac{1}{R_d + \frac{1}{j\omega n C}} \tag{2}$$

The damping resistor that makes the peak as low as possible for a given $n$ is

$$R_d = R_0\sqrt{\frac{(2+n)(4+3n)}{2n^2(4+n)}} \tag{3}$$

## Compute

```ndsharp
using System.Numerics;
double L = 10e-6, RL = 0.1, C = 10e-6, esr = 5e-3, Rld = 165, n = 4; var Cd = n*C;
var f0 = 1/(2*Math.PI*Math.Sqrt(L*C)); var R0 = Math.Sqrt(L/C);
var Rd = R0*Math.Sqrt((2 + n)*(4 + 3*n)/(2*n*n*(4 + n)));
Console.WriteLine($"resonance {f0/1e3:0.00} kHz, characteristic impedance {R0:0.00} ohm, damping resistor {Rd:0.000} ohm");
var f = Logspace(3, 7, 2001);
double Hf(double fr, bool damped)
{
    var jw = new Complex(0, 2*Math.PI*fr);
    var y = 1/Rld + 1/(esr + 1/(jw*C));
    if (damped) y += 1/(Rd + 1/(jw*Cd));
    var zs = 1/y;
    return (zs/(zs + RL + jw*L)).Magnitude;
}
var H0 = f.Map(x => Hf(x, false)); var H1 = f.Map(x => Hf(x, true));
var i0 = Array.IndexOf(H0, H0.Max()); var i1 = Array.IndexOf(H1, H1.Max());
var k1 = Array.FindIndex(f, x => x >= 0.9999e6);
Console.WriteLine($"undamped: peak {20*Math.Log10(H0[i0]):+0.0;-0.0} dB at {f[i0]/1e3:0.00} kHz, {20*Math.Log10(H0[k1]):0.0} dB at 1 MHz");
Console.WriteLine($"damped:   peak {20*Math.Log10(H1[i1]):+0.0;-0.0} dB at {f[i1]/1e3:0.00} kHz, {20*Math.Log10(H1[k1]):0.0} dB at 1 MHz");
Console.WriteLine($"DC drop at 20 mA: {0.02*RL*1e3:0.0} mV in both");
NewFigure();
Semilogx(f, H0.Map(x => 20*Math.Log10(x)), "#8c8c8c", 2, label: "undamped");
Semilogx(f, H1.Map(x => 20*Math.Log10(x)), "#2a78d6", 2, label: "damped");
XLabel("frequency (Hz)"); YLabel("gain (dB)");
Title("LC rail filter: undamped (gray) and damped with Rd + 4C (blue)");
ShowFigure();
```

```text
resonance 15.92 kHz, characteristic impedance 1.00 ohm, damping resistor 0.612 ohm
undamped: peak +19.1 dB at 15.85 kHz, -71.5 dB at 1 MHz
damped:   peak +2.6 dB at 6.61 kHz, -71.6 dB at 1 MHz
DC drop at 20 mA: 2.0 mV in both
```

![Figure 1](lesson.cs_images/cell-002-1.png)

10 µH and 10 µF resonate at **15.92 kHz** with a characteristic impedance of 1.00 Ω. Without damping the filter has a peak of **+19.1 dB** at 15.85 kHz: ripple there comes out nine times larger than it went in. With a damping branch of 40 µF in series with **0.612 Ω** the peak falls to **+2.6 dB** (at 6.61 kHz). At 1 MHz the filters attenuate by **71.5 dB** and 71.6 dB, and both drop only 2.0 mV at 20 mA, because the damping branch carries no DC.

## Check

```ndsharp
Check(Abs(f0 - 15915) < 1 && Abs(R0 - 1) < 1e-12, "resonance");
Check(Abs(Math.Sqrt(6.0*16/(2*16*8)) - 0.612) < 0.001, "damping resistor");
Check(Abs(20*Math.Log10(Hf(1e6, false)) + 71.5) < 0.05 && Abs(20*Math.Log10(H1.Max()) - 2.6) < 0.05, "attenuation at 1 MHz, damped peak");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

An LC filter on a supply rail attenuates high frequencies very well, 40 dB per decade above its resonance: 71.5 dB at 1 MHz here. But a ceramic capacitor and a good inductor have almost no loss, and a light load damps nothing, so at the resonance the filter has a high $Q$ and *amplifies* any noise that falls there; a switching regulator at light load, or a microcontroller toggling at a few kilohertz, can sit right on it. The cure is a lossy branch that only works at AC: a larger capacitor in series with a resistor close to $\sqrt{L/C}$. An electrolytic or tantalum capacitor whose ESR is near that value does the same job in one part. A ferrite bead is the same circuit with an inductor that turns resistive at high frequency, but at low frequency it is a plain inductor and resonates in the same way.

## Limits

- The inductor is a constant inductance with a series resistance; a real one has its own self-resonance (a few megahertz for 10 µH) above which it stops filtering.
- A ceramic capacitor loses much of its capacitance under DC bias (lesson 22.10), which moves the resonance up.
- The source is taken as ideal; a regulator's output impedance is part of the circuit and also changes the peak.
- The load is a resistor; an amplifier or a converter as a load can have a negative incremental resistance and make the filter oscillate.
- The optimum damping formula minimises the peak for a given $n$; a larger $n$ damps better at the cost of a larger capacitor.

## Exercises

1. What are the resonance and $R_0$ with $C$ = 22 µF?
2. What damping resistor is optimum with $n$ = 2?
3. Roughly how much does the filter attenuate at 500 kHz?

### Solutions

1. $f_0$ = 10.7 kHz, $R_0$ = 0.674 Ω.
2. $R_d = 1\cdot\sqrt{4\cdot10/(2\cdot4\cdot6)} = 0.913$ Ω.
3. $(15.9/500)^2$ gives −60 dB; the full formula gives −59.8 dB.
