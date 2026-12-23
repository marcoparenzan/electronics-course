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

```python
from circuits import schematic

schematic([
    'terminal 0,6 @left RF',
    'resistor 0,6 3,6 R_s',
    'dot 3,6',
    'wire 3,6 5,6',
    'inductor 5,6 8,6 mixer (x LO)',
    'wire 8,6 10,6',
    'capacitor 10,6 10,3 IF filter',
    'ground 10,3',
], 'The RF signal is multiplied by the LO in the mixer, and the IF filter keeps the difference')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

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

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
N, fs, a = 4096, 1.024e9, 0.1
t = np.arange(N)/fs
amp = lambda y: np.abs(np.fft.fft(y))*2/N
lo = np.cos(2*np.pi*110e6*t)
rf = a*np.cos(2*np.pi*100e6*t)
A1 = amp(rf*lo)
print(f'sinusoidal LO: line at 10 MHz {A1[40]:.4f}, at 210 MHz {A1[840]:.4f}, at 100 MHz (RF leakage) {A1[400]:.2e}, at 110 MHz (LO leakage) {A1[440]:.2e}')
for ph in (0, np.pi/2, np.pi):
    A = amp(rf*lo + a*np.cos(2*np.pi*120e6*t + ph)*lo)
    print(f'image of the same size, phase {ph*180/np.pi:3.0f} deg: IF amplitude {A[40]:.4f} (formula (2): {0.5*abs(a + a*np.exp(1j*ph)):.4f})')
sq = np.sign(lo)
A2 = amp(rf*sq)
A3 = amp(a*np.cos(2*np.pi*320e6*t)*sq)
print(f'square LO: IF line from 100 MHz {A2[40]:.4f} (2/pi * a = {2/np.pi*a:.4f}, {20*np.log10(A2[40]/a):.2f} dB); from 320 MHz {A3[40]:.4f} (2/(3 pi) * a = {2/(3*np.pi)*a:.4f})')
f = np.arange(N//2)*fs/N/1e6
k = f <= 350
plt.figure()
plt.plot(f[k], A1[:N//2][k], color=BLUE, linewidth=2)
plt.plot(f[k], A2[:N//2][k], color=ORANGE, linewidth=1.5)
plt.xlabel('frequency (MHz)'); plt.ylabel('amplitude (V)'); plt.title('Product with a sine LO (two lines) and with a square LO (more lines)'); plt.legend(['sinusoidal LO', 'square LO'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
sinusoidal LO: line at 10 MHz 0.0500, at 210 MHz 0.0500, at 100 MHz (RF leakage) 9.76e-17, at 110 MHz (LO leakage) 9.25e-17
image of the same size, phase   0 deg: IF amplitude 0.1000 (formula (2): 0.1000)
image of the same size, phase  90 deg: IF amplitude 0.0707 (formula (2): 0.0707)
image of the same size, phase 180 deg: IF amplitude 0.0000 (formula (2): 0.0000)
square LO: IF line from 100 MHz 0.0635 (2/pi * a = 0.0637, -3.95 dB); from 320 MHz 0.0211 (2/(3 pi) * a = 0.0212)
```

The product of the sinusoids has exactly two lines of 0.05 V, at 10 and 210 MHz; nothing at the RF or at the LO. An image of the same size adds to the wanted signal in phase (0.1 V), in quadrature (0.071 V) or cancels it (0 V): the receiver cannot tell from the IF whether it is hearing the signal or the image. The square LO converts with 0.064 V (−3.9 dB) instead of 0.05 V (−6 dB), but multiplies by every odd harmonic: a signal at 320 MHz, far from the wanted one, reaches the IF with 0.021 V, a third of the wanted conversion.

## Check

```python
assert abs(A1[40] - a/2) < 1e-9 and abs(A1[840] - a/2) < 1e-9 and A1[400] < 1e-9 and A1[440] < 1e-9, '(1): two lines of ab/2'
for ph in (0, np.pi/2, np.pi):
    A = amp(rf*lo + a*np.cos(2*np.pi*120e6*t + ph)*lo)
    assert abs(A[40] - 0.5*abs(a + a*np.exp(1j*ph))) < 1e-9, '(2)'
assert abs(A2[40]/(2/np.pi*a) - 1) < 0.05 and abs(A3[40]/(2/(3*np.pi)*a) - 1) < 0.05, '(3)'
assert abs(A2[40]/a - 0.637) < 0.03 and A2[40] > A1[40], 'a switch converts better than a sine multiplier'
print('all checks passed')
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
