# 18.7 Noise in an amplifier: input-referred sources, source resistance and bandwidth

**Question.** An amplifier has a voltage noise and a current noise at its input: how do they add to the thermal noise of the source, and what source resistance gives the best signal to noise? How is the noise figure of a stage defined? What is the noise bandwidth of a first-order filter, and why does an RC circuit have the noise $\sqrt{kT/C}$ whatever its resistance?

**You need:** [chapter 18.6](../06-thermal-shot-and-flicker-noise/lesson.m.md) (thermal, shot and flicker noise) and [chapter 7.8](../../07-one-transistor-amplifiers/08-noise/lesson.m.md) (noise in one-transistor amplifiers). **You get:** the total noise at the input for a source resistance from 50 Ω to 1 MΩ, the optimum resistance and the minimum noise figure, the equivalent noise bandwidth of a first-order low-pass, and the noise voltage of an RC.

## The circuit

A source of resistance $R_s$ feeding an amplifier whose noise is described by a voltage source $e_n$ in series and a current source $i_n$ in parallel at the input.

| Symbol | Meaning | Value |
|---|---|---|
| $e_n$, $i_n$ | amplifier noise (white) | 5 nV/√Hz, 1 pA/√Hz |
| $R_s$ | source resistance | 50 Ω to 1 MΩ |
| $T$ | temperature | 300 K |
| $B$ | band of the signal | 20 kHz |
| $v_s$ | signal | 10 µV rms |

The amplifier is **chosen for the lesson**; a bipolar input pair at a few mA has noises of this size.

## Equations

**Total input noise.** The three independent contributions, referred to the input, are the thermal noise of the source, the voltage noise and the current noise through $R_s$:

$$e_{ni}^2 = 4kTR_s + e_n^2 + (i_nR_s)^2 \tag{1}$$

**Noise figure.** The ratio of the noise at the output to the part that comes from the source,

$$F = \frac{e_{ni}^2}{4kTR_s} = 1 + \frac{e_n^2 + (i_nR_s)^2}{4kTR_s},\qquad \mathrm{NF} = 10\log_{10}F \tag{2}$$

is minimum for $R_{opt} = e_n/i_n$.

**Noise bandwidth.** A noise of density $e$ through a first-order low-pass of corner $f_c$ has the mean square $e^2\cdot\frac{\pi}{2}f_c$: the *equivalent noise bandwidth* is $\frac{\pi}{2}f_c = 1.571f_c$.

**kT/C.** A resistor $R$ with a capacitor $C$ gives $v^2 = 4kTR\cdot\frac{1}{4RC} = kT/C$: the resistance cancels.

## Compute

```ndsharp
double k = 1.380649e-23, T = 300, en = 5e-9, inn = 1e-12, B = 20e3, vs = 10e-6;
Console.WriteLine("Rs (ohm)   source (nV)   total (nV)   NF (dB)   SNR (dB)");
foreach (var rs in new[] { 50.0, 500, 5e3, 50e3, 1e6 })
{
    var es = Math.Sqrt(4*k*T*rs);
    var et = Math.Sqrt(es*es + en*en + Math.Pow(inn*rs, 2));
    var nf = 10*Math.Log10(et*et/(es*es));
    var snr = 20*Math.Log10(vs/(et*Math.Sqrt(B)));
    Console.WriteLine($"{rs,9:0.###}   {es*1e9,11:0.00}   {et*1e9,10:0.00}   {nf,7:0.00}   {snr,8:0.0}");
}
double ropt = en/inn;
double fmin = 1 + (en*en + Math.Pow(inn*ropt, 2))/(4*k*T*ropt);
Console.WriteLine($"optimum source resistance {ropt:0} ohm, minimum NF {10*Math.Log10(fmin):0.00} dB");
double fc = 1e3;
Console.WriteLine($"noise bandwidth of a first-order filter with corner {fc:0} Hz: {Math.PI/2*fc:0} Hz");
foreach (var c in new[] { 100e-12, 1e-9, 1e-6 })
    Console.WriteLine($"kT/C for {c*1e9:0.####} nF: {Math.Sqrt(k*T/c)*1e6:0.00} uV");
var rsv = Logspace(1, 6, 80);
var nfv = rsv.Map(r => 10*Math.Log10(1 + (en*en + Math.Pow(inn*r, 2))/(4*k*T*r)));
NewFigure();
Semilogx(rsv, nfv, "#2a78d6", 2, label: "NF");
XLabel("source resistance (ohm)"); YLabel("noise figure (dB)");
Title("Noise figure of the amplifier against the source resistance");
ShowFigure();
```

```text
Rs (ohm)   source (nV)   total (nV)   NF (dB)   SNR (dB)
       50          0.91         5.08     14.94       22.9
      500          2.88         5.79      6.07       21.7
     5000          9.10        11.53      2.05       15.8
    50000         28.78        57.91      6.07        1.7
  1000000        128.72      1008.26     17.88      -23.1
optimum source resistance 5000 ohm, minimum NF 2.05 dB
noise bandwidth of a first-order filter with corner 1000 Hz: 1571 Hz
kT/C for 0.1 nF: 6.44 uV
kT/C for 1 nF: 2.04 uV
kT/C for 1000 nF: 0.06 uV
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The amplifier adds almost nothing to a source of 5 kΩ: the total input noise is 11.53 nV/√Hz against 9.10 of the source, a noise figure of **2.05 dB**, which is the minimum, at $R_{opt} = e_n/i_n$ = **5 000 Ω**. With a source of 50 Ω the voltage noise dominates (NF 14.94 dB) and with 1 MΩ the current noise does (NF 17.88 dB, 1 008 nV/√Hz). The signal to noise of the 10 µV signal in 20 kHz is nevertheless best with the smallest source resistance, **22.9 dB at 50 Ω**, and −23.1 dB at 1 MΩ. A first-order filter of corner 1 kHz has a noise bandwidth of **1 571 Hz**, and an RC has $\sqrt{kT/C}$ = 6.44, 2.04 and 0.06 µV for 0.1 nF, 1 nF and 1 µF.

## Check

```ndsharp
double es5 = Math.Sqrt(4*k*T*5e3), et5 = Math.Sqrt(es5*es5 + en*en + Math.Pow(inn*5e3, 2));
Check(Abs(es5*1e9 - 9.10) < 0.01 && Abs(et5*1e9 - 11.53) < 0.01 && Abs(10*Math.Log10(et5*et5/(es5*es5)) - 2.05) < 0.01, "source of 5 kohm");
Check(Abs(ropt - 5000) < 1e-9 && Abs(10*Math.Log10(fmin) - 2.05) < 0.01, "optimum");
Check(nfv.All(x => x >= 10*Math.Log10(fmin) - 1e-9), "minimum of NF");
Check(Abs(Math.PI/2*fc - 1570.8) < 0.1 && Abs(Math.Sqrt(k*T/1e-9)*1e6 - 2.04) < 0.01, "bandwidth and kT/C");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The amplifier is two noise sources at its input, a voltage and a current; the first dominates when the source resistance is low and the second when it is high, and between them there is a resistance, $e_n/i_n$, where the amplifier adds the least to what the source has (NF 2.05 dB at 5 kΩ). The noise figure measures the *degradation* of the signal to noise by the amplifier, not its absolute value: with a source that is a fixed voltage the best SNR is at the smallest resistance, and the optimum matters when the source resistance is given by a transducer (a microphone, a photodiode), where a transformer or a different input stage brings the amplifier to its $R_{opt}$. The bandwidth that counts is the noise bandwidth, 57 % larger than the −3 dB corner for one pole, and the noise of an RC is $\sqrt{kT/C}$, to be lowered only with a larger $C$.

## Limits

- The amplifier noises are white and independent; their correlation and the flicker part (chapter 18.6) are not in the model.
- A real amplifier has $e_n$ and $i_n$ that depend on the bias current: a bipolar input has a lower $e_n$ and a higher $i_n$ at a higher current, and a FET input has almost no $i_n$ (and a high $R_{opt}$).
- The noise figure is defined with the source at the reference temperature of 290 K; here 300 K is used for the whole.
- The $kT/C$ noise is the total over all frequencies of the RC node, as it is sampled by a switch; the noise in a band is smaller.
- The signal of 10 µV is the open-circuit voltage; with a reactive source, the signal and the noise both depend on the frequency.

## Exercises

1. What is $R_{opt}$ for $e_n$ = 2 nV/√Hz and $i_n$ = 4 pA/√Hz?
2. What is the noise bandwidth of a low-pass of 5 kHz (one pole)?
3. What $C$ gives $\sqrt{kT/C}$ = 100 µV?

### Solutions

1. $2\cdot10^{-9}/4\cdot10^{-12} = 500$ Ω.
2. $\pi/2\cdot5 = 7.85$ kHz.
3. $C = kT/v^2 = 4.14\cdot10^{-21}/10^{-8} = 0.41$ pF.
