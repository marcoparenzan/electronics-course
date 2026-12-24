# 21.7 Intermodulation, compression and the third-order intercept point

**Question.** A real amplifier is not exactly linear: what does a cubic term do to a single tone (compression) and to two tones (intermodulation products that fall inside the band)? How does the power of the product grow with the input, and what are the 1 dB compression point and the third-order intercept point? What range of signals is free of spurious products?

**You need:** [chapter 21.6](../06-noise-figure-and-the-friis-formula/lesson.m.md) (noise figure and the Friis formula) and [chapter 7.7](../../07-one-transistor-amplifiers/07-distortion/lesson.m.md) (distortion). **You get:** the output power of the fundamental and of the third-order product against the input, the intercept point from the extrapolated lines, the 1 dB compression point, the relation between them, and the spurious-free dynamic range.

## The circuit

An amplifier in a 50 Ω system with a gain of 20 dB at small signals and a cubic nonlinearity.

| Symbol | Meaning | Value |
|---|---|---|
| $a_1$ | linear gain (voltage) | 10 (20 dB) |
| IIP3 | input third-order intercept | +5 dBm |
| $a_3$ | cubic coefficient | from the IIP3 (negative) |
| $R$ | system impedance | 50 Ω |
| two tones | at $f_1$ and $f_2$, equal | $P_{in}$ each |
| $B$, NF | channel and noise figure of 21.6 | 200 kHz, 1.88 dB |

The intercept point is **chosen for the lesson**; it is the number that a data sheet gives for a part.

## Equations

**Cubic model.** The output is $y = a_1x + a_3x^3$ with $a_3 < 0$ (a stage that saturates). For a tone of amplitude $A$ the fundamental is, to third order,

$$y_1 = a_1A + \tfrac{3}{4}a_3A^3 \tag{1}$$

and for two tones of amplitude $A$ each, the fundamental is $a_1A + \tfrac{9}{4}a_3A^3$ and the products at $2f_1 - f_2$ and $2f_2 - f_1$ have the amplitude

$$y_{IM3} = \tfrac{3}{4}|a_3|A^3 \tag{2}$$

**Slopes.** In dB the product rises 3 dB for each dB of input and the fundamental 1 dB; the extrapolated lines meet at the intercept point, where $a_1A = \tfrac34|a_3|A^3$, i.e. $A_{IP3}^2 = 4a_1/(3|a_3|)$.

**Compression.** For one tone the gain falls by 1 dB when $1 + \tfrac34(a_3/a_1)A^2 = 10^{-1/20}$, which gives $P_{1dB} \approx \mathrm{IIP3} - 9.6$ dB.

**Dynamic range.** With the noise floor $N$ (dBm at the input) the range without spurious products is $\mathrm{SFDR} = \tfrac23(\mathrm{IIP3} - N)$.

## Compute

```ndsharp
double a1 = 10, R = 50, iip3 = 5;
Func<double, double> pw = dbm => Math.Pow(10, dbm/10)/1000;
double aip3 = Math.Sqrt(2*R*pw(iip3));
double a3 = -4*a1/(3*aip3*aip3);
Console.WriteLine($"A_ip3 = {aip3:0.000} V, a3 = {a3:0.00} V^-2");
Console.WriteLine("Pin each (dBm)   fund out (dBm)   IM3 out (dBm)   IM3 below fund (dB)");
Func<double, double> dbm = v => 10*Math.Log10(v*v/(2*R)*1000);
foreach (var pin in new[] { -40.0, -30, -20, -10 })
{
    var a = Math.Sqrt(2*R*pw(pin));
    var yf = a1*a + 9.0/4*a3*a*a*a; var yi = 0.75*Math.Abs(a3)*a*a*a;
    Console.WriteLine($"{pin,14:0}   {dbm(yf),14:0.00}   {dbm(yi),13:0.00}   {dbm(yf) - dbm(yi),19:0.00}");
}
double aa = Math.Sqrt(2*R*pw(-40)), p1 = dbm(0.75*Math.Abs(a3)*aa*aa*aa);
aa = Math.Sqrt(2*R*pw(-30)); double p2 = dbm(0.75*Math.Abs(a3)*aa*aa*aa);
Console.WriteLine($"slope of IM3: {(p2 - p1)/10:0.00} dB/dB");
double xx = Math.Pow(10, -1.0/20);
double a2 = (1 - xx)*4/(3*Math.Abs(a3/a1));
double p1db = 10*Math.Log10(a2/(2*R)*1000);
Console.WriteLine($"P1dB (input) = {p1db:0.00} dBm, IIP3 - 9.6 = {iip3 - 9.6:0.00} dBm");
double nfloor = -174 + 10*Math.Log10(200e3) + 1.88;
Console.WriteLine($"noise floor {nfloor:0.0} dBm, SFDR = {2.0/3*(iip3 - nfloor):0.0} dB");
var pinv = Arange(-60, 1.0, 2);
NewFigure();
Plot(pinv, pinv.Map(p => { var a = Math.Sqrt(2*R*pw(p)); return dbm(a1*a + 9.0/4*a3*a*a*a); }), "#2a78d6", 2, label: "fundamental");
Plot(pinv, pinv.Map(p => { var a = Math.Sqrt(2*R*pw(p)); return dbm(0.75*Math.Abs(a3)*a*a*a); }), "#eb6834", 2, label: "IM3");
XLabel("input power of each tone (dBm)"); YLabel("output power (dBm)");
Title("Fundamental (slope 1) and third-order product (slope 3)");
ShowFigure();
```

```text
A_ip3 = 0.562 V, a3 = -42.16 V^-2
Pin each (dBm)   fund out (dBm)   IM3 out (dBm)   IM3 below fund (dB)
           -40           -20.00         -110.00                 90.00
           -30           -10.01          -80.00                 69.99
           -20            -0.08          -50.00                 49.92
           -10             9.13          -20.00                 29.13
slope of IM3: 3.00 dB/dB
P1dB (input) = -4.64 dBm, IIP3 - 9.6 = -4.60 dBm
noise floor -119.1 dBm, SFDR = 82.7 dB
```

![Figure 1](lesson.cs_images/cell-002-1.png)

With an intercept of +5 dBm ($A_{IP3}$ = 0.562 V, $a_3 = -42.2$ V⁻²) two tones of −40 dBm each give a fundamental of **−20.00 dBm** and a product of **−110.00 dBm**, 90 dB below; at −30 dBm the product is 70 dB below, at −20 dBm 50 dB below and at −10 dBm 29 dB below, while the fundamental has already lost 0.9 dB of its gain (9.13 dBm instead of 10). The product rises **3.00 dB** for each dB of input. The 1 dB compression is at **−4.64 dBm**, close to IIP3 − 9.6 = −4.60 dBm. With a noise floor of −119.1 dBm the spurious-free dynamic range is **82.7 dB**.

## Check

```ndsharp
Check(Abs(aip3 - 0.562) < 0.001 && Abs(a3 + 42.16) < 0.01, "intercept amplitude");
Check(Abs(p2 - p1 - 30) < 1e-9 && Abs(p1 + 110) < 0.01, "IM3 slope and level");
Check(Abs(p1db + 4.64) < 0.01 && Abs(p1db - (iip3 - 9.6)) < 0.1, "P1dB");
Check(Abs(2.0/3*(iip3 - nfloor) - 82.7) < 0.05, "SFDR");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The cubic term compresses a single tone and, with two tones close together, makes products at $2f_1 - f_2$ and $2f_2 - f_1$ that fall *inside* the band and cannot be filtered. They rise three times as fast as the signal, so they are negligible for weak signals (90 dB below at −40 dBm) and large for strong ones (29 dB below at −10 dBm); the intercept point is the imaginary level where the lines would cross, and it is a figure of merit that does not depend on the level at which it is measured. The 1 dB compression point is about 9.6 dB below it. The receiver works between the noise floor and the level at which the products reach the noise: the spurious-free dynamic range, two thirds of the distance from the floor to the intercept.

## Limits

- Only a third-order term is in the model; real stages have a fifth-order term, a memory (dependence on the modulation frequency) and a soft or hard saturation at large signals.
- The intercept is an extrapolation: the amplifier is never driven there, and the compression comes first; the relation of 9.6 dB is the one of a pure cubic.
- A chain of stages adds the intercepts in a way that favours the *last* stages (the opposite of the noise), and the gain before a stage lowers its input intercept referred to the antenna.
- Two tones of equal level is a standard test; real signals (modulated, many carriers) give a different statistics of the products.
- The 50 Ω is a convention; in other impedances the powers follow with the same equations.

## Exercises

1. What is the product level for two tones of −25 dBm each with the intercept of the lesson (output, with 20 dB gain)?
2. What input intercept gives a P1dB of −15 dBm?
3. What SFDR has a receiver with IIP3 = −10 dBm and a noise floor of −110 dBm?

### Solutions

1. The product is $3\cdot(-25) - 2\cdot(\text{IIP3}) + \text{gain}$ in dBm: $3(-25 + 20) - 2(5 + 20) + \dots$; directly: IM3 out = $3P_{in} - 2\,\mathrm{IIP3} + G = -75 - 10 + 20 = -65$ dBm.
2. IIP3 ≈ −15 + 9.6 = −5.4 dBm.
3. $\tfrac23(-10 + 110) = 66.7$ dB.
