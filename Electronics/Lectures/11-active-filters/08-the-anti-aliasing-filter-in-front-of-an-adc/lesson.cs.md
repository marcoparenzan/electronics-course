# 11.8 The anti-aliasing filter in front of an ADC

**Question.** An ADC sampling at $f_s$ folds every frequency above $f_s/2$ back into the band. A signal of interest up to 1 kHz is sampled by a 12-bit converter: what order of filter is needed to push everything that would fold into the band below one LSB, and how does the answer change when the sample rate goes up?

**You need:** [lesson 11.2](../02-butterworth-chebyshev-bessel/lesson.m.md) (Butterworth response) and [lesson 13.10](../../13-automatic-control/10-sampling/lesson.m.md) (sampling). **You get:** the attenuation a 12-bit converter asks for, the Butterworth order needed at five sample rates with the corner at the band edge, the same with the in-band loss held below 0.1 dB, and the attenuation curves of three orders.

## The circuit

A signal band from 0 to $f_{max}$ goes through a Butterworth low-pass of order $n$ and corner $f_c$, then into an ADC of $N$ bits sampling at $f_s$. A tone at $f$ folds to $|f - f_s|$: the first frequency that lands inside the band is $f_a = f_s - f_{max}$.

| Symbol | Meaning | Value |
|---|---|---|
| $f_{max}$ | top of the useful band | 1 kHz |
| $N$ | ADC resolution | 12 bits |
| $f_s$ | sample rate | 5, 10, 20, 50, 100 kHz |
| in-band loss | allowed at $f_{max}$ (second design) | 0.1 dB |

The values are **chosen for the lesson**.

## Equations

A full-scale interferer must end up below the quantisation noise, so the filter must give the converter's signal-to-noise ratio:

$$A = 6.02\,N + 1.76\ \text{dB} \tag{1}$$

The Butterworth attenuation at $f$ is

$$A(f) = 10\log_{10}\!\left[1 + \left(\frac{f}{f_c}\right)^{2n}\right] \tag{2}$$

so the order that reaches $A$ at $f_a$ is

$$n \ge \frac{\log_{10}\left(10^{A/10} - 1\right)}{2\log_{10}(f_a/f_c)} \tag{3}$$

With $f_c = f_{max}$ the band edge is 3 dB down. To keep the loss at $f_{max}$ below $a$ dB, the corner must move up:

$$f_c = \frac{f_{max}}{\left(10^{a/10} - 1\right)^{1/(2n)}} \tag{4}$$

which leaves less distance to $f_a$, so the order grows.

## Compute

```ndsharp
int N = 12; var A = 6.02*N + 1.76;
Console.WriteLine($"attenuation needed for {N} bits: {A:0.0} dB");
double fmax = 1e3; var fss = new[] { 5e3, 10e3, 20e3, 50e3, 100e3 };
Console.WriteLine("corner at the band edge (3 dB loss at 1 kHz)");
Console.WriteLine("fs (kHz)  first alias (kHz)  order  attenuation reached (dB)");
foreach (var fs in fss)
{
    var fa = fs - fmax;
    var n = (int)Math.Ceiling(Math.Log10(Math.Pow(10, A/10) - 1)/(2*Math.Log10(fa/fmax)));
    Console.WriteLine($"{fs/1e3,-8:0.##}  {fa/1e3,-17:0.##}  {n,-5}  {10*Math.Log10(1 + Math.Pow(fa/fmax, 2*n)):0.0}");
}
Console.WriteLine();
Console.WriteLine("loss at 1 kHz held below 0.1 dB");
Console.WriteLine("fs (kHz)  order  corner (kHz)  attenuation reached (dB)");
foreach (var fs in fss)
{
    var fa = fs - fmax; int n = 0; double att = 0, fc = 0;
    while (att < A)
    {
        n++;
        fc = fmax/Math.Pow(Math.Pow(10, 0.01) - 1, 1.0/(2*n));
        att = 10*Math.Log10(1 + Math.Pow(fa/fc, 2*n));
    }
    Console.WriteLine($"{fs/1e3,-8:0.##}  {n,-5}  {fc/1e3,-12:0.000}  {att:0.0}");
}
var fv = Logspace(2, 5, 400);
NewFigure();
Semilogx(fv, fv.Map(x => -10*Math.Log10(1 + Math.Pow(x/fmax, 4))), "#8c8c8c", 2, label: "order 2");
Semilogx(fv, fv.Map(x => -10*Math.Log10(1 + Math.Pow(x/fmax, 8))), "#eb6834", 2, label: "order 4");
Semilogx(fv, fv.Map(x => -10*Math.Log10(1 + Math.Pow(x/fmax, 12))), "#2a78d6", 2, label: "order 6");
Semilogx(new[] { 100.0, 1e5 }, new[] { -A, -A }, "#8c8c8c", 1, label: "12-bit floor");
XLabel("frequency (Hz)"); YLabel("gain (dB)");
Title("Butterworth, corner 1 kHz: order 2 (gray), 4 (orange), 6 (blue); 12-bit floor dashed");
ShowFigure();
```

```text
attenuation needed for 12 bits: 74.0 dB
corner at the band edge (3 dB loss at 1 kHz)
fs (kHz)  first alias (kHz)  order  attenuation reached (dB)
5         4                  7      84.3
10        9                  4      76.3
20        19                 3      76.7
50        49                 3      101.4
100       99                 2      79.8

loss at 1 kHz held below 0.1 dB
fs (kHz)  order  corner (kHz)  attenuation reached (dB)
5         8      1.265         80.0
10        5      1.456         79.1
20        4      1.600         86.0
50        3      1.871         85.1
100       3      1.871         103.4
```

![Figure 1](lesson.cs_images/cell-002-1.png)

A 12-bit converter asks for **74.0 dB** of attenuation at the first frequency that folds into the band. With the corner at 1 kHz: sampling at 5 kHz (alias at 4 kHz) needs a 7th-order filter; at 10 kHz a **4th order** (76.3 dB at 9 kHz); at 20 kHz and 50 kHz a 3rd order; at 100 kHz a 2nd order (79.8 dB at 99 kHz). Holding the loss at 1 kHz below 0.1 dB moves the corner up (1.60 kHz for a 4th order) and costs about one order more: 8, 5, 4, 3 and 3 for the five sample rates.

## Check

```ndsharp
{
    var A = 6.02*12 + 1.76;
    Check(Abs(A - 74.0) < 1e-9, "attenuation for 12 bits");
    int nn(double fa) => (int)Math.Ceiling(Math.Log10(Math.Pow(10, A/10) - 1)/(2*Math.Log10(fa/1e3)));
    Check(nn(9e3) == 4 && nn(99e3) == 2 && nn(4e3) == 7, "orders");
    Check(Abs(1e3/Math.Pow(Math.Pow(10, 0.01) - 1, 1.0/8) - 1600) < 1, "corner for 0.1 dB with order 4");
    Console.WriteLine("all checks passed");
}
```

```text
all checks passed
```

### Answer

The filter has to bring a full-scale interferer at $f_s - f_{max}$ below one LSB: about 6 dB per bit, 74 dB for 12 bits. A Butterworth gives $20n$ dB per decade above its corner, so the order depends on how many decades separate the band edge from the first alias. Sampling just above twice the band asks for a steep, high-order filter; sampling ten times faster lets a 2nd or 3rd order do the job. This is why converters oversample and then filter and decimate digitally: an analogue filter of high order is large, needs precise parts and bends the phase, while a digital filter is free and exact. The analogue filter cannot disappear altogether, because nothing after the sampler can tell an alias from a real signal.

## Limits

- The full-scale interferer is the worst case; if the real noise above the band is small, much less attenuation is enough.
- Only the Butterworth response is used; a Chebyshev or elliptic filter reaches the same attenuation with fewer poles, at the cost of ripple and phase.
- The noise of the filter and of the ADC is ignored, and so is the effective number of bits, which is lower than the nominal resolution.
- The ADC input has its own sampling capacitor, which loads the filter (lesson 28.2).
- Tones between $f_s/2$ and $f_s - f_{max}$ fold outside the band and are removed later by a digital filter; they are not counted here.

## Exercises

1. What attenuation does a 16-bit converter ask for?
2. What Butterworth order does a 16-bit converter need at $f_s$ = 20 kHz with the corner at 1 kHz?
3. With a 2nd-order filter at 1 kHz, what is the lowest sample rate for 12 bits?

### Solutions

1. $6.02\cdot16 + 1.76 = 98.1$ dB.
2. $n \ge 9.81/(2\log_{10}19) = 3.83$, so a 4th order.
3. $(f_a/1\,\mathrm{kHz})^4 = 10^{7.4}$ gives $f_a$ = 70.8 kHz, so $f_s$ = 71.8 kHz.
