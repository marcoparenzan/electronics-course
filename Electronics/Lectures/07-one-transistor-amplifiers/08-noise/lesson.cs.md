# 7.8 Noise

**Question.** How small a signal can the stage of chapter 7.2 distinguish from its own noise?

**You need:** [chapter 7.2](../02-common-emitter/lesson.m.md) and [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md). **You get:** thermal and shot noise, noise densities, how they add, and signal-to-noise ratio.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_s$ | source | 600 Ω |
| $r_b$ | base resistance | 100 Ω |
| $I_C, \beta$ | | 1.36 mA, 150 |
| $B$ | bandwidth | 20 kHz |

## Equations

A resistor at temperature $T$ has a noise voltage, a conducting junction a noise current, each with a flat density (per hertz):

$$e_n^2 = 4kTR \;\;[\mathrm{V^2/Hz}], \qquad i_n^2 = 2qI \;\;[\mathrm{A^2/Hz}] \tag{1}$$

Independent sources add in **power**. Referred to the input of the common emitter:

$$e_{in}^2 = 4kT(R_s + r_b) + 2qI_C\left(\frac{1}{g_m}\right)^2 + 2qI_B (R_s + r_b)^2 \tag{2}$$

The rms value over bandwidth $B$ is $\sqrt{e^2 B}$. Through a low-pass $RC$ the total noise of a resistor is $\sqrt{kT/C}$, whatever the resistance. The **noise figure** compares (2) with the source alone.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double k = 1.380649e-23, q = 1.602176634e-19, T = 300;
double Rs = 600, rb = 100, IC = 1.36e-3, B = 20e3;
var gm = IC / Vt;
double[] parts = { 4*k*T*Rs, 4*k*T*rb, 2*q*IC/(gm*gm), 2*q*IC/150*Pow(Rs + rb, 2) };
string[] names = { "source resistance", "base resistance", "collector shot", "base shot" };
for (int n = 0; n < 4; n++)
    Console.WriteLine($"{names[n],-18} {1e9*Sqrt(parts[n]):F2} nV/rtHz");
var total = Sqrt(parts.Sum());
var NF = 10*Log10(parts.Sum()/parts[0]);
Console.WriteLine($"total {1e9*total:F2} nV/rtHz, {1e6*total*Sqrt(B):F2} uV rms in 20 kHz, noise figure {NF:F1} dB");
```

```text
source resistance  3.15 nV/rtHz
base resistance    1.29 nV/rtHz
collector shot     0.40 nV/rtHz
base shot          1.19 nV/rtHz
total 3.63 nV/rtHz, 0.51 uV rms in 20 kHz, noise figure 1.2 dB
```

```ndsharp
var I = Logspace(-6, -1.5, 200);
var e = I.Map(x => Sqrt(4*k*T*(Rs + rb) + 2*q*x/Pow(x / Vt, 2) + 2*q*x/150*Pow(Rs + rb, 2)));
NewFigure();
Loglog(I.Map(x => 1e3 * x), e.Map(x => 1e9 * x), Blue, 2);
XLabel("collector current (mA)"); YLabel("input noise (nV per root hertz)"); Title("There is a best current");
ShowFigure();
var j = ArgMin(e);
Console.WriteLine($"least noise at {1e3*I[j]:F2} mA");
```

![Figure 1](lesson.cs_images/cell-006-1.png)

```text
least noise at 0.44 mA
```

### Noise you can see: a resistor and a capacitor

Sample white noise of density (1), filter it through 10 kΩ and 1 nF with the companion model of chapter 2.7, and compare with $\sqrt{kT/C}$.

```ndsharp
double R = 10e3, C = 1e-9;
var h = R*C/50;
var N = 400000;
Seed(2);
var sigma = Sqrt(4*k*T*R/(2*h));               // density times the bandwidth 1/(2h)
var x = Randn(N).Map(v => sigma * v);
var a = R*C/(R*C + h);
var y = Filter(new[] { 1 - a }, new[] { 1, -a }, x);        // backward Euler for the RC
Console.WriteLine($"simulated {1e6*Std(y):F3} uV, sqrt(kT/C) = {1e6*Sqrt(k*T/C):F3} uV");
NewFigure();
Plot(Arange(1000).Map(n => 1e6*h*n), y[..1000].Map(v => 1e6 * v), Blue);
XLabel("time (us)"); YLabel("uV"); Title("Thermal noise on a capacitor");
ShowFigure();
```

```text
simulated 2.029 uV, sqrt(kT/C) = 2.035 uV
```

![Figure 2](lesson.cs_images/cell-008-1.png)

## Check

The simulation against $\sqrt{kT/C}$; the optimum current against its formula $I = V_t\sqrt{\beta}/(R_s+r_b)$.

```ndsharp
Check(Abs(Std(y)/Sqrt(k*T/C) - 1) < 0.05, "kT/C");
Check(Abs(I[j]/(Vt*Sqrt(150)/(Rs + rb)) - 1) < 0.05, "optimum");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

About half a microvolt rms in the audio band: signals of a few microvolts are at the limit. The source itself is the largest contribution.

## Limits

- **Flicker (1/f) noise** dominates at low frequencies and is not included.
- **The base resistance** is a parameter of the device to choose.
- Interference picked up from outside is often larger than any of this.

## Exercises

1. Noise density of 50 Ω?
2. Two independent noises of 3 and 4 nV/√Hz together?
3. SNR for a 1 mV rms signal here?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e9*Sqrt(4*k*T*50):F2} nV/rtHz");
Console.WriteLine($"2.  {Norm(new double[] { 3, 4 }):G6} nV/rtHz");
Console.WriteLine($"3.  {20*Log10(1e-3/(total*Sqrt(B))):F0} dB");
```

```text
1.  0.91 nV/rtHz
2.  5 nV/rtHz
3.  66 dB
```

## Summary

- $4kTR$ and $2qI$; powers add.
- There is a best bias current for a given source.

**End of part 7.** Part 8 asks how fast.

**Next:** part 8, frequency limits.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
