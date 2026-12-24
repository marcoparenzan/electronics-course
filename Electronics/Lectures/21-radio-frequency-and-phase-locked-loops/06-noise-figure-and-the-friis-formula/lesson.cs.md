# 21.6 Noise figure and the Friis formula: the first stage decides

**Question.** A radio receiver is a chain of stages, each with a gain and a noise figure. What is the noise figure of the whole chain, and why does the first stage count most? What does a cable between the antenna and the amplifier cost? How is the noise figure turned into a noise temperature and into the weakest signal the receiver can detect (the sensitivity)?

**You need:** [chapter 18.7](../../18-sensors-measurement-and-tolerances/07-noise-in-an-amplifier-and-the-source-resistance/lesson.m.md) (noise in an amplifier) and [chapter 21.4](../04-mixers-and-the-image-frequency/lesson.m.md) (mixers and the image frequency). **You get:** the noise figure of a three-stage receiver and of the same stages in another order, the cost of a lossy cable at the input, the noise temperature, and the sensitivity in dBm for a bandwidth and a signal to noise.

## The circuit

A receiver chain: a low-noise amplifier (LNA), a mixer and an intermediate-frequency amplifier, each with a power gain $G$ and a noise figure $F$ (as ratios; the table is in dB).

| Stage | Gain (dB) | Noise figure (dB) |
|---|---|---|
| LNA | 20 | 1.5 |
| mixer | −7 | 8 |
| IF amplifier | 30 | 4 |
| cable (before the LNA) | −2 | 2 |

| Symbol | Meaning | Value |
|---|---|---|
| $B$ | channel bandwidth | 200 kHz |
| $\mathrm{SNR}_{min}$ | needed at the demodulator | 10 dB |
| $T_0$ | reference temperature | 290 K |

The stage values are **chosen for the lesson**, typical of a small receiver; a passive stage (a cable) has a noise figure equal to its loss.

## Equations

**Friis.** For stages 1, 2, 3 in order, with $F$ and $G$ as power ratios,

$$F = F_1 + \frac{F_2 - 1}{G_1} + \frac{F_3 - 1}{G_1G_2} \tag{1}$$

the noise of each stage is divided by the gain that comes before it.

**Noise temperature.** $T_e = T_0(F - 1)$ and $F = 1 + T_e/T_0$.

**Sensitivity.** The noise power at the input of an ideal receiver is $kT_0B$ = $-174\,\mathrm{dBm/Hz} + 10\log_{10}B$, and the weakest signal is

$$P_{min} = -174 + 10\log_{10}B + \mathrm{NF} + \mathrm{SNR}_{min}\quad[\mathrm{dBm}] \tag{2}$$

## Compute

```ndsharp
Func<double, double> db2 = x => Math.Pow(10, x/10);
double[] gdb = { 20, -7, 30 }, nfdb = { 1.5, 8, 4 };
var g = gdb.Select(db2).ToArray(); var f = nfdb.Select(db2).ToArray();
double ftot = f[0] + (f[1] - 1)/g[0] + (f[2] - 1)/(g[0]*g[1]);
Console.WriteLine($"LNA, mixer, IF: NF = {10*Math.Log10(ftot):0.000} dB (F = {ftot:0.000})");
double fb = f[1] + (f[0] - 1)/g[1] + (f[2] - 1)/(g[1]*g[0]);
Console.WriteLine($"mixer first: NF = {10*Math.Log10(fb):0.00} dB");
double gc = db2(-2), fcb = db2(2);
double fcTot = fcb + (ftot - 1)/gc;
Console.WriteLine($"with 2 dB of cable before the LNA: NF = {10*Math.Log10(fcTot):0.000} dB");
double te = 290*(ftot - 1);
Console.WriteLine($"noise temperature {te:0} K (cable: {290*(fcTot - 1):0} K)");
double B = 200e3, snr = 10;
foreach (var nf in new[] { 10*Math.Log10(ftot), 10*Math.Log10(fcTot), 8 })
    Console.WriteLine($"NF {nf:0.00} dB: sensitivity {-174 + 10*Math.Log10(B) + nf + snr:0.0} dBm");
Console.WriteLine();
Console.WriteLine("LNA gain (dB)   system NF (dB)");
foreach (var gl in new[] { 0, 10, 20, 30 })
{
    var gg = db2(gl);
    Console.WriteLine($"{gl,13}   {10*Math.Log10(f[0] + (f[1] - 1)/gg + (f[2] - 1)/(gg*g[1])),14:0.000}");
}
var glv = Arange(0, 41.0, 2);
var nfv = glv.Map(x => 10*Math.Log10(f[0] + (f[1] - 1)/db2(x) + (f[2] - 1)/(db2(x)*g[1])));
NewFigure();
Plot(glv, nfv, "#2a78d6", 2, label: "NF");
XLabel("LNA gain (dB)"); YLabel("system noise figure (dB)");
Title("The gain of the first stage lowers the noise of the others");
ShowFigure();
```

```text
LNA, mixer, IF: NF = 1.879 dB (F = 1.541)
mixer first: NF = 9.27 dB
with 2 dB of cable before the LNA: NF = 3.879 dB
noise temperature 157 K (cable: 418 K)
NF 1.88 dB: sensitivity -109.1 dBm
NF 3.88 dB: sensitivity -107.1 dBm
NF 8.00 dB: sensitivity -103.0 dBm

LNA gain (dB)   system NF (dB)
            0           11.553
           10            4.316
           20            1.879
           30            1.539
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The chain LNA, mixer and IF amplifier has a noise figure of **1.879 dB** (F = 1.541), little more than the 1.5 dB of the LNA alone; the same stages with the mixer first give **9.27 dB**. A cable of 2 dB before the LNA adds its 2 dB and the chain becomes **3.879 dB**. The noise temperature is 157 K and with the cable 418 K. In a channel of 200 kHz with a signal to noise of 10 dB the sensitivity is **−109.1 dBm** for the chain, −107.1 dBm with the cable and −103.0 dBm for a receiver with an 8 dB noise figure. The gain of the LNA changes the system: 11.55 dB with 0 dB of gain, 4.32 with 10, 1.88 with 20 and 1.54 dB with 30.

## Check

```ndsharp
Check(Abs(10*Math.Log10(ftot) - 1.879) < 0.001 && Abs(10*Math.Log10(fb) - 9.27) < 0.01 && Abs(10*Math.Log10(fcTot) - 3.879) < 0.001, "noise figures");
Check(Abs(te - 157) < 1 && Abs(290*(fcTot - 1) - 418) < 1, "noise temperature");
Check(Abs(-174 + 10*Math.Log10(B) + 10*Math.Log10(ftot) + snr + 109.1) < 0.05 && Abs(-174 + 10*Math.Log10(B) + 8 + snr + 103.0) < 0.05, "sensitivity");
Check(Abs(nfv[0] - 11.553) < 0.001 && Abs(nfv[10] - 1.879) < 0.001 && Enumerable.Range(1, nfv.Length - 1).All(i => nfv[i] < nfv[i - 1]), "LNA gain");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

In the Friis formula the noise of a stage is divided by the total gain before it, so a stage with a low noise figure *and* a high gain at the front makes the later stages almost irrelevant (the mixer and the IF amplifier add 0.4 dB to the LNA); put in another order, the same parts are 7 dB worse. Anything that attenuates before the first amplifier adds its loss, dB for dB: a cable of 2 dB costs 2 dB of sensitivity, which is why the LNA is placed at the antenna. The sensitivity follows from the noise figure and the bandwidth (equation 2): each dB of noise figure is a dB of sensitivity, and each doubling of the bandwidth costs 3 dB.

## Limits

- The stages are linear and matched; the real noise figure depends on the source impedance (chapter 18.7) and on the match to the previous stage.
- The mixer has the noise of the image frequency (chapter 21.4): a single-sideband noise figure is 3 dB more than the double-sideband one, which is not distinguished here.
- A strong signal compresses the front end and raises the effective noise (chapter 21.7); Friis is a small-signal formula.
- The antenna adds the noise of the sky and of the environment, which can exceed $T_0$ at low frequencies and dominate the receiver.
- The sensitivity needs a signal to noise of 10 dB; it is set by the modulation and the demodulator, not by the amplifier.

## Exercises

1. What is the noise figure of a chain: attenuator of 3 dB, then an amplifier of NF 2 dB and gain 15 dB, then a stage of NF 10 dB?
2. What is the sensitivity of a receiver with NF 3 dB, $B$ = 25 kHz and SNR 12 dB?
3. What noise figure corresponds to 100 K?

### Solutions

1. The attenuator ($F_1 = 2$, $G_1 = 0.5$): $F = 2 + (1.585 - 1)/0.5 + (10 - 1)/(0.5\cdot31.6) = 2 + 1.17 + 0.57 = 3.74$, i.e. 5.7 dB.
2. $-174 + 44 + 3 + 12 = -115$ dBm.
3. $F = 1 + 100/290 = 1.345$, i.e. 1.29 dB.
