# 11.7 The twin-T notch: removing 50 Hz

**Question.** A sensor signal arrives with 50 Hz hum from the mains on top. A low-pass filter would take the signal away with the hum; a notch removes one frequency and leaves the rest. How do the six parts of a twin-T set the notch, how narrow can it be made, and how much hum is left when the components are not exact?

**You need:** [lesson 4.4](../../04-poles-zeros-and-frequency-response/04-poles-and-zeros/lesson.m.md) (poles and zeros) and [lesson 11.1](../01-filter-specifications/lesson.m.md) (filter specifications). **You get:** the resistor for a 50 Hz notch, the quality factor with and without a bootstrap buffer, the attenuation at 49.8, 50 and 50.2 Hz when the resistor is the nearest standard value, and the frequency response for four bootstrap fractions.

## The circuit

A twin-T is two T networks in parallel between input and output: one is R, R in series with 2C to ground in the middle; the other is C, C in series with R/2 to ground in the middle. At one frequency the two paths deliver equal and opposite currents and the output is zero. In the active version the two "ground" ends go instead to a buffer that returns a fraction $k$ of the output: the larger $k$, the narrower the notch.

| Symbol | Meaning | Value |
|---|---|---|
| $f_0$ | wanted notch | 50 Hz |
| $C$ | capacitors ($2C$ = 200 nF) | 100 nF |
| $R$ | resistors ($R/2$ in the middle) | computed, then the E96 value 31.6 kΩ |
| $k$ | bootstrap fraction | 0, 0.5, 0.9, 0.95 |

The values are **chosen for the lesson**.

## Equations

The notch frequency is

$$f_0 = \frac{1}{2\pi R C} \tag{1}$$

Loaded by a buffer (no current out), the twin-T has two zeros on the imaginary axis and two real poles:

$$H(s) = \frac{s^2 + \omega_0^2}{s^2 + 4(1-k)\,\omega_0 s + \omega_0^2} \tag{2}$$

so its quality factor and its −3 dB width are

$$Q = \frac{1}{4(1-k)}, \qquad \Delta f = \frac{f_0}{Q} \tag{3}$$

The passive twin-T ($k = 0$) has $Q = 1/4$: a notch 200 Hz wide around 50 Hz, which takes much of the signal with it. With the bootstrap the zeros stay where they are and the poles move towards them.

## Compute

```ndsharp
double f0n = 50, C = 100e-9;
var R = 1/(2*Math.PI*f0n*C);
Console.WriteLine($"R for 50 Hz with C = 100 nF: {R/1e3:0.00} kohm, chosen 31.6 kohm (E96)");
var f0 = 1/(2*Math.PI*31.6e3*C);
Console.WriteLine($"notch frequency with 31.6 kohm: {f0:0.00} Hz");
double H(double f, double k) { var x = f/f0; return Math.Abs(1 - x*x)/Math.Sqrt((1 - x*x)*(1 - x*x) + Math.Pow(4*(1 - k)*x, 2)); }
Console.WriteLine("k      Q      -3 dB width (Hz)  49.8 Hz (dB)  50.0 Hz (dB)  50.2 Hz (dB)  25 Hz (dB)  150 Hz (dB)");
foreach (var k in new[] { 0, 0.5, 0.9, 0.95 })
{
    var Q = 1/(4*(1 - k));
    Console.WriteLine($"{k,-5:0.00}  {Q,-5:0.00}  {f0/Q,-16:0.0}  {20*Math.Log10(H(49.8, k)),-12:0.0}  {20*Math.Log10(H(50, k)),-12:0.0}  {20*Math.Log10(H(50.2, k)),-12:0.0}  {20*Math.Log10(H(25, k)),-10:0.00}  {20*Math.Log10(H(150, k)):0.00}");
}
var fv = Logspace(Math.Log10(5), Math.Log10(500), 2000);
NewFigure();
Semilogx(fv, fv.Map(x => 20*Math.Log10(H(x, 0))), "#8c8c8c", 2, label: "k = 0");
Semilogx(fv, fv.Map(x => 20*Math.Log10(H(x, 0.5))), "#eb6834", 2, label: "k = 0.5");
Semilogx(fv, fv.Map(x => 20*Math.Log10(H(x, 0.9))), "#2a78d6", 2, label: "k = 0.9");
XLabel("frequency (Hz)"); YLabel("gain (dB)");
Title("Twin-T notch: k = 0 (gray), 0.5 (orange), 0.9 (blue)");
ShowFigure();
```

```text
R for 50 Hz with C = 100 nF: 31.83 kohm, chosen 31.6 kohm (E96)
notch frequency with 31.6 kohm: 50.37 Hz
k      Q      -3 dB width (Hz)  49.8 Hz (dB)  50.0 Hz (dB)  50.2 Hz (dB)  25 Hz (dB)  150 Hz (dB)
0.00   0.25   201.5             -45.0         -48.8         -55.7         -9.00       -5.17
0.50   0.50   100.7             -38.9         -42.8         -49.7         -4.37       -1.97
0.90   2.50   20.1              -25.0         -28.8         -35.7         -0.29       -0.10
0.95   5.00   10.1              -19.0         -22.8         -29.7         -0.07       -0.02
```

![Figure 1](lesson.cs_images/cell-002-1.png)

With $C$ = 100 nF the exact resistor is 31.83 kΩ; the nearest E96 value, 31.6 kΩ, puts the notch at **50.37 Hz**. The passive twin-T ($k = 0$) has $Q$ = 0.25 and a −3 dB width of 201.5 Hz: it removes 48.8 dB at 50 Hz (45.0 dB at 49.8 Hz, 55.7 dB at 50.2 Hz), but it also takes 9.0 dB off a 25 Hz signal and 5.2 dB off one at 150 Hz. With $k$ = 0.9 the width falls to **20.1 Hz** and the loss at 25 Hz and 150 Hz to 0.29 dB and 0.10 dB, but the hum at 50 Hz is only 28.8 dB down: the 0.37 Hz of mistuning is now a larger part of a narrower notch. With $k$ = 0.95 the width is 10.1 Hz and the depth at 50 Hz 22.8 dB.

## Check

```ndsharp
{
    var C = 100e-9; var f0 = 1/(2*Math.PI*31.6e3*C);
    Check(Abs(1/(2*Math.PI*50*C) - 31831) < 1 && Abs(f0 - 50.37) < 0.005, "resistor and notch");
    double H(double f, double k) { var x = f/f0; return Math.Abs(1 - x*x)/Math.Sqrt((1 - x*x)*(1 - x*x) + Math.Pow(4*(1 - k)*x, 2)); }
    Check(Abs(20*Math.Log10(H(50, 0)) + 48.8) < 0.05 && Abs(20*Math.Log10(H(50, 0.9)) + 28.8) < 0.05, "depth at 50 Hz");
    Check(Abs(f0/(1/(4*(1 - 0.9))) - 20.15) < 0.01 && 20*Math.Log10(H(25, 0.9)) > -0.3, "narrow notch");
    Console.WriteLine("all checks passed");
}
```

```text
all checks passed
```

### Answer

Two capacitors and a resistor set the notch, $f_0 = 1/(2\pi RC)$; the other three parts are the same values doubled or halved. On its own a twin-T is a very wide notch ($Q$ = 1/4): it removes the hum and a good part of the signal around it. Bootstrapping its ground end with a fraction $k$ of the output narrows it, $Q = 1/(4(1-k))$, and leaves the neighbouring frequencies almost untouched. The price is that a narrow notch must sit exactly on the hum: a 0.7 % error in $RC$ (a standard resistor value) already limits the depth to about 29 dB at $k$ = 0.9. In practice the notch is trimmed, or made with 0.1 % parts, or the hum is removed digitally after the ADC where the frequency can be tracked.

## Limits

- The model assumes the six parts in exact ratio (R, R, R/2; C, C, 2C); a mismatch of 1 % moves the zeros off the axis and limits the depth to some 40 dB even when the notch is tuned.
- The source must have a low resistance and the load a high one (a buffer), otherwise they change the network.
- The mains frequency itself moves by ±0.2 Hz, more on a generator: a very narrow notch misses it.
- Hum has harmonics (100, 150 Hz…) that a single notch does not touch.
- With $k$ close to 1 the circuit is sensitive to the gain of the buffer; a few percent change in $k$ moves $Q$ a lot.

## Exercises

1. What resistor gives a 60 Hz notch with $C$ = 100 nF?
2. What bootstrap fraction gives a −3 dB width of 5 Hz at 50 Hz?
3. With $k$ = 0.9, how close must the notch be to 50 Hz for 40 dB of attenuation?

### Solutions

1. $R = 1/(2\pi\cdot60\cdot100\,\mathrm{nF}) = 26.5$ kΩ (its partner is 13.3 kΩ).
2. $Q = 50/5 = 10$, so $1-k = 1/40$ and $k = 0.975$.
3. Near the notch $|H| \approx 2\delta/(4(1-k)) = 5\delta$ with $\delta = \Delta f/f_0$; 40 dB is $|H| = 0.01$, so $\delta = 0.002$ and the notch must be within **0.1 Hz** of 50 Hz.
