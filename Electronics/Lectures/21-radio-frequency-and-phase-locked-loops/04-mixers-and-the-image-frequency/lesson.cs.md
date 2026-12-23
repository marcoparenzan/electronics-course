# 21.4 Mixers and the image frequency

**Question.** A radio receiver does not filter 100 MHz with a very narrow filter: it multiplies the signal by an oscillator and filters at a lower, fixed frequency. What does the multiplier produce, what is the unwanted frequency that falls on the same place, and what does a real switching mixer add?

**You need:** [chapter 14.2](../../14-sound-spectrum-equalisation/02-from-fourier-to-the-fft/lesson.m.md) and [chapter 14.3](../../14-sound-spectrum-equalisation/03-reading-a-spectrum/lesson.m.md). **You get:** the product of two sinusoids as a sum and a difference frequency, the conversion gain of an ideal multiplier, the image frequency and its interference with the wanted signal as a function of the phase, and the spurious responses of a mixer driven by a square wave.

## The circuit

A multiplier of a radio signal (RF) and a local oscillator (LO), followed by a filter that keeps only the intermediate frequency (IF).

| Symbol | Meaning | Value |
|---|---|---|
| $f_{RF}$, amplitude | wanted signal | 100 MHz, 0.1 V |
| $f_{LO}$, amplitude | local oscillator | 110 MHz, 1 V |
| $f_{IF}$ | intermediate frequency | $\lvert f_{LO} - f_{RF}\rvert = 10$ MHz |
| $f_{im}$ | image | $f_{LO} + f_{IF} = 120$ MHz |
| sampling | $N$ points at $f_s$ | 4096 at 1.024 GHz (250 kHz per bin) |

The amplitudes are **chosen for the lesson**. All the frequencies are multiples of 250 kHz and each fits in the window a whole number of times, so the spectra have no leakage.

```ndsharp
Schematic("The RF signal is multiplied by the LO in the mixer, and the IF filter keeps the difference",
    "terminal 0,6 @left RF",
    "resistor 0,6 3,6 R_s",
    "dot 3,6",
    "wire 3,6 5,6",
    "inductor 5,6 8,6 mixer (x LO)",
    "wire 8,6 10,6",
    "capacitor 10,6 10,3 IF filter",
    "ground 10,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

The product of two sinusoids is

$$a\cos(\omega_1 t + \varphi_1)\cdot b\cos(\omega_2 t) = \frac{ab}{2}\cos\big((\omega_1 - \omega_2)t + \varphi_1\big) + \frac{ab}{2}\cos\big((\omega_1 + \omega_2)t + \varphi_1\big) \tag{1}$$

A multiplier turns $f_{RF}$ into two lines, at $|f_{RF} - f_{LO}|$ and $f_{RF} + f_{LO}$, with amplitude $ab/2$: the **conversion gain** to the IF is $b/2$; for $b = 1$ it is $0.5$, $-6$ dB.

Two inputs give the same difference: $f_{LO} - f_{RF}$ and $f_{im} - f_{LO}$ with $f_{im} = f_{LO} + f_{IF}$. The **image** at $f_{im}$ falls on the IF, with the same weight as the wanted signal, and after the mixer nothing distinguishes them. With the image of amplitude $c$ and phase $\varphi$, the IF amplitude is

$$A_{IF} = \frac b2\,\big|a + c\,e^{j\varphi}\big| \tag{2}$$

so the interference goes from $a + c$ to $|a - c|$ as the phase changes. The image has to be removed **before** the mixer, by a filter at the RF, whose rejection at $f_{im}$ sets the image rejection of the receiver.

A real mixer is not a multiplier but a switch, which multiplies by $\pm1$: the LO is a square wave, of Fourier series

$$\mathrm{sq}(t) = \frac4\pi\left[\cos\omega_{LO}t - \tfrac13\cos 3\omega_{LO}t + \tfrac15\cos 5\omega_{LO}t - \dots\right] \tag{3}$$

The conversion gain from RF to IF is then $\frac{1}{2}\cdot\frac4\pi = \frac2\pi$ ($-3.9$ dB), and the odd harmonics add other responses: the input at $3f_{LO} - f_{IF}$ ($= 320$ MHz) goes to the IF with the gain $\frac{2}{3\pi}$.

## Compute

The spectra by the FFT of the product, with a sinusoidal and with a square LO; the image with three phases; the spurious response at 320 MHz.

```ndsharp
using System.Numerics;
int N = 4096; double fs = 1.024e9, a = 0.1;
double[] t = Enumerable.Range(0, N).Select(k => k/fs).ToArray();
double[] Amp(double[] y) => Abs(Spectrum(y)).Map(v => v*2/N);
double[] lo = t.Map(x => Math.Cos(2*Math.PI*110e6*x));
double[] rf = t.Map(x => a*Math.Cos(2*Math.PI*100e6*x));
double[] A1 = Amp(rf.Map(lo, (p, q) => p*q));
Console.WriteLine($"sinusoidal LO: line at 10 MHz {A1[40]:F4}, at 210 MHz {A1[840]:F4}, at 100 MHz (RF leakage) {A1[400]:E2}, at 110 MHz (LO leakage) {A1[440]:E2}");
foreach (double ph in new[] { 0, Math.PI/2, Math.PI })
{
    double[] y = Enumerable.Range(0, N).Select(k => rf[k]*lo[k] + a*Math.Cos(2*Math.PI*120e6*t[k] + ph)*lo[k]).ToArray();
    double[] A = Amp(y);
    Console.WriteLine($"image of the same size, phase {ph*180/Math.PI,3:F0} deg: IF amplitude {A[40]:F4} (formula (2): {0.5*(a + a*Complex.Exp(Complex.ImaginaryOne*ph)).Magnitude:F4})");
}
double[] sq = lo.Map(v => (double)Math.Sign(v));
double[] A2 = Amp(rf.Map(sq, (p, q) => p*q));
double[] A3 = Amp(Enumerable.Range(0, N).Select(k => a*Math.Cos(2*Math.PI*320e6*t[k])*sq[k]).ToArray());
Console.WriteLine($"square LO: IF line from 100 MHz {A2[40]:F4} (2/pi * a = {2/Math.PI*a:F4}, {20*Math.Log10(A2[40]/a):F2} dB); from 320 MHz {A3[40]:F4} (2/(3 pi) * a = {2/(3*Math.PI)*a:F4})");
int kmax = (int)(350e6/(fs/N));
double[] f = Enumerable.Range(0, kmax + 1).Select(k => k*fs/N/1e6).ToArray();
NewFigure();
Plot(f, A1.Take(kmax + 1).ToArray(), Blue, 2, label: "sinusoidal LO");
Plot(f, A2.Take(kmax + 1).ToArray(), Orange, 1.5, label: "square LO");
XLabel("frequency (MHz)"); YLabel("amplitude (V)"); Title("Product with a sine LO (two lines) and with a square LO (more lines)"); Legend();
ShowFigure();
```

```text
sinusoidal LO: line at 10 MHz 0.0500, at 210 MHz 0.0500, at 100 MHz (RF leakage) 9.76E-017, at 110 MHz (LO leakage) 9.25E-017
image of the same size, phase   0 deg: IF amplitude 0.1000 (formula (2): 0.1000)
image of the same size, phase  90 deg: IF amplitude 0.0707 (formula (2): 0.0707)
image of the same size, phase 180 deg: IF amplitude 0.0000 (formula (2): 0.0000)
square LO: IF line from 100 MHz 0.0635 (2/pi * a = 0.0637, -3.95 dB); from 320 MHz 0.0211 (2/(3 pi) * a = 0.0212)
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The product of the sinusoids has exactly two lines of 0.05 V, at 10 and 210 MHz; nothing at the RF or at the LO. An image of the same size adds to the wanted signal in phase (0.1 V), in quadrature (0.071 V) or cancels it (0 V): the receiver cannot tell from the IF whether it is hearing the signal or the image. The square LO converts with 0.064 V (−3.9 dB) instead of 0.05 V (−6 dB), but multiplies by every odd harmonic: a signal at 320 MHz, far from the wanted one, reaches the IF with 0.021 V, a third of the wanted conversion.

## Check

```ndsharp
Check(Abs(A1[40] - a/2) < 1e-9 && Abs(A1[840] - a/2) < 1e-9 && A1[400] < 1e-9 && A1[440] < 1e-9, "(1): two lines of ab/2");
foreach (double ph in new[] { 0, Math.PI/2, Math.PI })
{
    double[] y = Enumerable.Range(0, N).Select(k => rf[k]*lo[k] + a*Math.Cos(2*Math.PI*120e6*t[k] + ph)*lo[k]).ToArray();
    Check(Abs(Amp(y)[40] - 0.5*(a + a*Complex.Exp(Complex.ImaginaryOne*ph)).Magnitude) < 1e-9, "(2)");
}
Check(Abs(A2[40]/(2/Math.PI*a) - 1) < 0.05 && Abs(A3[40]/(2/(3*Math.PI)*a) - 1) < 0.05, "(3)");
Check(Abs(A2[40]/a - 0.637) < 0.03 && A2[40] > A1[40], "a switch converts better than a sine multiplier");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Multiplying the RF by the LO gives lines at $|f_{RF} - f_{LO}|$ and $f_{RF} + f_{LO}$, each with half of the product of the amplitudes; the filter keeps the first. The image, at the other side of the LO, falls on the same IF and adds to or cancels the wanted signal according to its phase; a filter before the mixer has to remove it. A switching mixer converts better ($2/\pi$) but also responds to $3f_{LO} \pm f_{IF}$ and the other odd harmonics.

## Limits

- The multiplier is perfect and the LO has no phase noise. A real LO has a skirt that adds the noise of the strong neighbours (reciprocal mixing), which limits the selectivity of the receiver.
- The leakage of the LO and of the RF to the IF is zero here; in a real mixer it is 20 to 40 dB below the other lines (the isolation).
- The square wave is a perfect one with a sharp edge; one with a finite rise time has weaker odd harmonics.
- The mixer is linear in the RF; a strong signal compresses it and a pair of strong signals makes intermodulation, which this lesson does not treat.

## Exercises

1. What LO frequency makes a 98 MHz signal fall at an IF of 10.7 MHz with a low-side LO, and where is the image?
2. A mixer has a conversion gain of $-7$ dB. What is the IF amplitude for 0.2 V of RF?
3. For the square LO of the lesson, at which RF frequencies other than the wanted one is there a response at the IF from the fifth harmonic?

### Solutions

1. $f_{LO} = 98 + 10.7 = 108.7$ MHz; the image is $108.7 + 10.7 = 119.4$ MHz.
2. $10^{-7/20} = 0.447$, so $0.2\cdot0.447 = 0.089$ V.
3. The fifth harmonic is at 550 MHz; the input at $550 \pm 10 = 540$ and $560$ MHz is converted to 10 MHz with the gain $\frac12\cdot\frac{4}{5\pi} = 2/(5\pi)$, a fifth of the wanted one (above the Nyquist limit of the sampling of the lesson, so it does not appear in the spectra).
