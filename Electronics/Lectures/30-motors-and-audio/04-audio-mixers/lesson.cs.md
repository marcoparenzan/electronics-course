# 30.4 Audio mixers: the summing amplifier, noise and headroom

**Question.** A mixer adds several signals. How does an inverting op amp do it without the signals loading each other, and what is the noise gain as the channels grow in number? How many unity-gain channels can be mixed before the output clips, and what does a passive resistor mixer lose against the active one?

**You need:** [chapter 10.1](../../10-operational-amplifiers/01-the-ideal-op-amp/lesson.m.md) (the ideal op amp) and [chapter 14.5](../../14-sound-spectrum-equalisation/05-microphones-loudspeakers-crossovers/lesson.m.md) (microphones, loudspeakers and crossovers). **You get:** the output of the summing amplifier with different gains per channel, its noise and the signal to noise against the number of channels, the number of channels that fit in the swing, and the loss of the passive mixer.

## The circuit

The inverting summing amplifier: each source goes through its resistor $R_i$ to the virtual ground, and the feedback resistor $R_f$ converts the sum of the currents into a voltage.

| Symbol | Meaning | Value |
|---|---|---|
| $R_i$, $R_f$ | input and feedback resistors | 10 kΩ, 10 kΩ |
| $N$ | channels | 1 to 16 |
| $e_n$ | voltage noise of the op amp | 5 nV/√Hz |
| $B$ | audio bandwidth | 20 kHz |
| $V_{sw}$ | output swing | ±10 V |
| signal | each channel | 1 V rms sine |

The values are **chosen for the lesson**; the noise of a good audio op amp is of that size.

```ndsharp
Schematic("A summing amplifier with two channels",
    "vsource 0,8 0,5.5 V1",
    "wire 0,5.5 1,5.5",
    "resistor 1,5.5 3,5.5 R1 10 kohm",
    "wire 3,5.5 4.5,5.5",
    "vsource 0,12 0,9.5 V2",
    "wire 0,9.5 1,9.5",
    "resistor 1,9.5 3,9.5 R2 10 kohm",
    "wire 3,9.5 3,5.5",
    "wire 0,8 0,12",
    "ground 0,12",
    "wire 4.5,4.5 4.5,3",
    "ground 4.5,3",
    "resistor 3,7 9,7 Rf 10 kohm",
    "wire 9,7 9,5",
    "opamp 6,5",
    "wire 7.5,5 10,5");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Summing.** The virtual ground makes each channel an independent current $v_k/R_k$, and

$$v_{out} = -R_f\sum_k \frac{v_k}{R_k} \tag{1}$$

so the gain of a channel is $-R_f/R_k$ and the channels do not load each other (each source sees its own $R_k$ to a node at 0 V).

**Noise.** With $N$ equal inputs the noise gain of the op amp is $1 + R_f/(R_i/N) = 1 + N$ (for $R_f = R_i$) and the output noise density, with the sources silent and of low impedance, is

$$e_{no} = \sqrt{(e_n(1+N))^2 + N\,e_R^2 + e_R^2},\qquad e_R = \sqrt{4kTR} \tag{2}$$

where $e_R$ is the thermal noise of one resistor of 10 kΩ (12.9 nV/√Hz); the $N$ input resistors and $R_f$ add to the op amp.

**Headroom.** Coherent sines of 1 V rms add as peaks: $N\cdot1.414$ V; the number of channels that fit in $V_{sw}$ is $\lfloor V_{sw}/1.414\rfloor$.

**Passive mixer.** $N$ resistors joined at one node, with a high-impedance load, give $v = \sum v_k/N$: a channel loses $20\log_{10}N$.

## Compute

```ndsharp
double ri = 10e3, rf = 10e3, en = 5e-9, B = 20e3, kT = 1.380649e-23*300;
double er = Math.Sqrt(4*kT*ri);
Console.WriteLine($"thermal noise of 10 kohm: {er*1e9:0.0} nV/rtHz");
double[] v = { 1, -0.5, 0.25 }, r = { 10e3, 20e3, 5e3 };
Func<double[], string> m2s = a => "[" + string.Join(" ", a.Select(x => x.ToString("0.####"))) + "]";
double vo = 0; for (int k = 0; k < 3; k++) vo += -rf*v[k]/r[k];
Console.WriteLine($"example: gains {m2s(r.Select(x => -rf/x).ToArray())}, output {vo:0.000} V for inputs {m2s(v)}");
Console.WriteLine();
Console.WriteLine(" N   noise gain   e_no (nV/rtHz)   noise (uV)   SNR of one channel (dB)   passive loss (dB)");
foreach (var n in new[] { 1, 2, 4, 8, 16 })
{
    var ng = 1 + n*rf/ri;
    var eno = Math.Sqrt(Math.Pow(en*ng, 2) + n*er*er + er*er);
    var vn = eno*Math.Sqrt(B);
    Console.WriteLine($"{n,2}   {ng,9:0}   {eno*1e9,14:0.0}   {vn*1e6,10:0.00}   {20*Math.Log10(1/vn),23:0.0}   {20*Math.Log10(n),17:0.0}");
}
int nmax = (int)Math.Floor(10/Math.Sqrt(2));
Console.WriteLine($"channels of 1 V rms that fit in +-10 V (coherent peaks): {nmax}");
Console.WriteLine($"uncorrelated: rms of 8 channels {Math.Sqrt(8):0.00} V, peak about {3*Math.Sqrt(8):0.0} V");
var nv = Arange(1, 17.0);
var snr = nv.Map(n => 20*Math.Log10(1/(Math.Sqrt(Math.Pow(en*(1 + n*rf/ri), 2) + n*er*er + er*er)*Math.Sqrt(B))));
NewFigure();
Plot(nv, snr, "#2a78d6", 2, label: "SNR");
XLabel("channels mixed"); YLabel("SNR of one channel, 1 V rms (dB)");
Title("Noise of the summing amplifier against the number of channels");
ShowFigure();
```

```text
thermal noise of 10 kohm: 12.9 nV/rtHz
example: gains [-1 -0.5 -2], output -1.250 V for inputs [1 -0.5 0.25]

 N   noise gain   e_no (nV/rtHz)   noise (uV)   SNR of one channel (dB)   passive loss (dB)
 1           2             20.8         2.94                     110.6                 0.0
 2           3             26.9         3.80                     108.4                 6.0
 4           5             38.1         5.39                     105.4                12.0
 8           9             59.3         8.39                     101.5                18.1
16          17            100.2        14.17                      97.0                24.1
channels of 1 V rms that fit in +-10 V (coherent peaks): 7
uncorrelated: rms of 8 channels 2.83 V, peak about 8.5 V
```

![Figure 2](lesson.cs_images/cell-003-1.png)

A resistor of 10 kΩ has a noise of 12.9 nV/√Hz. With three channels of gains −1, −0.5 and −2 and inputs 1, −0.5 and 0.25 V the output is **−1.250 V**. For $N$ = 1, 2, 4, 8 and 16 channels the noise gain is 2, 3, 5, 9 and 17, the output noise is 2.94, 3.80, 5.39, 8.39 and 14.17 µV in 20 kHz, and one channel of 1 V rms has a signal to noise of 110.6, 108.4, 105.4, 101.5 and **97.0 dB**: 13.6 dB lost between 1 and 16 channels. A passive mixer loses 6.0, 12.0, 18.1 and 24.1 dB at 2, 4, 8 and 16 channels. Only **7** coherent channels of 1 V rms fit in ±10 V; 8 uncorrelated channels have 2.83 V rms and a peak of about 8.5 V.

## Check

```ndsharp
Check(Abs(er*1e9 - 12.9) < 0.05 && Abs(vo + 1.25) < 1e-12, "noise of a resistor and sum");
Check(Abs(20*Math.Log10(1/(Math.Sqrt(Math.Pow(en*17, 2) + 16*er*er + er*er)*Math.Sqrt(B))) - 97.0) < 0.05 && Abs(20*Math.Log10(1/(Math.Sqrt(Math.Pow(en*2, 2) + 2*er*er)*Math.Sqrt(B))) - 110.6) < 0.05, "SNR");
Check(Abs(20*Math.Log10(8) - 18.06) < 0.01 && nmax == 7, "passive loss and headroom");
Check(Enumerable.Range(1, 15).All(i => snr[i] < snr[i - 1]), "SNR falls with the channels");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The summing amplifier adds the currents of its channels at the virtual ground, so each channel has its own gain $-R_f/R_k$ and no channel loads another (equation 1); the passive mixer has no gain stage but loses $20\log_{10}N$ and lets the sources load each other. The price of the active mixer is the noise: the op amp sees a noise gain of $1+N$ and the resistors of all the channels add, so the noise power grows with the channels and the signal to noise of one channel falls by 13.6 dB from 1 to 16 channels. A mixer of many channels is designed with the gain per channel lower than 1, for the headroom (7 coherent channels at unity), and with a mute that grounds the unused channels' sources, not just the faders.

## Limits

- The op amp is ideal in the gain; at 20 kHz its finite loop gain gives a virtual ground that moves, and the crosstalk between channels that follows is not computed.
- The noise of the sources is zero (they are taken as of low impedance); a microphone of 200 Ω or a fader adds its own noise and changes the equation.
- Only the voltage noise of the op amp and the thermal noise of the resistors are used; the current noise matters if the resistors are large.
- The peak of uncorrelated signals is estimated as three times the rms, not as a distribution of the real music.
- The inversion of the phase is not corrected; a mixer with an output stage that inverts again, a pan law and a bus with several outputs are an application of the same sum.

## Exercises

1. What is the output for $v_1$ = 0.5 V on 10 kΩ and $v_2$ = 0.2 V on 4.7 kΩ with $R_f$ = 22 kΩ?
2. What $R_i$ for each of 8 channels gives a gain of −0.25 per channel with $R_f$ = 10 kΩ, and what is the noise gain?
3. How many dB does the passive mixer of 4 channels lose against the active one at unity?

### Solutions

1. $-22\,\mathrm{k}\Omega\,(0.5/10\,\mathrm{k}\Omega + 0.2/4.7\,\mathrm{k}\Omega) = -22\cdot(0.05 + 0.04255) = -2.036$ V.
2. $R_i = 40$ kΩ and the noise gain is $1 + 8\cdot10/40 = 3$.
3. $20\log_{10}4 = 12.0$ dB.
