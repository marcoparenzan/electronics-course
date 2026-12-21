# 4.6 Bode plots: one pole, one zero

**Question.** Can we draw the frequency response of a first-order circuit with a ruler, and how wrong is it?

**You need:** [chapter 4.4](../04-poles-and-zeros/lesson.m.md) and [chapter 3.7](../../03-complex-numbers-and-alternating-current/07-decibels-and-logarithmic-scales/lesson.m.md). **You get:** the asymptotes of one pole and one zero, for magnitude and phase.

## The circuit

| Symbol | Meaning |
|---|---|
| $\omega_p$ | pole frequency (corner) |
| $\omega_z$ | zero frequency |

```ndsharp
Schematic("One pole: the RC low-pass",
    "acsource 0,3 0,0 @left V_{in}",
    "resistor 0,3 3,3 R",
    "capacitor 3,3 3,0 C",
    "wire 3,0 0,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### The pole

$$H(j\omega) = \frac{1}{1 + j\omega/\omega_p} \tag{1}$$

Far below the corner the term $j\omega/\omega_p$ is negligible: $\lvert H\rvert \approx 1$, 0 dB. Far above, the 1 is negligible: $\lvert H\rvert \approx \omega_p/\omega$, −20 dB per decade. The two lines meet at $\omega_p$. There the true value is $1/\sqrt2$, **3 dB below**.

The phase is $-\arctan(\omega/\omega_p)$: 0 far below, −90° far above, −45° at the corner. A good straight-line approximation goes from 0 at $\omega_p/10$ to −90° at $10\omega_p$.

### The zero

$$H(j\omega) = 1 + j\omega/\omega_z \tag{2}$$

The mirror image: up 20 dB per decade, phase toward +90°. So in decibels, **a zero is the negative of a pole**.

### A pole at the origin

$1/(j\omega)$ is a straight line of −20 dB per decade through 0 dB at $\omega = 1$, with phase −90° everywhere.

## Compute

Take $\omega_p = 1000$ rad/s and, separately, a zero at the same place.

```ndsharp
var j = Complex.ImaginaryOne;
double wp = 1000;
var w = Logspace(1, 5, 401);
var H = w.Map(x => 1 / (1 + j * x / wp));
var mag = Db(H);
var asym = w.Map(x => -20 * Max(0, Log10(x / wp)));
var ph = Degrees(Angle(H));
var phLine = w.Map(x => -45 * Max(0, Min(2, Log10(x / wp) + 1)));
```

```ndsharp
NewFigure(6.2, 6.4);
Subplot(2, 1, 1);
Semilogx(w, mag, Blue, 2, label: "pole, exact");
Semilogx(w, asym, Orange, label: "pole, straight lines");
Semilogx(w, mag.Map(x => -x), Black, 1, label: "zero, exact");
Legend("upper left");
YLabel("gain (dB)"); Title("Magnitude");
Subplot(2, 1, 2);
Semilogx(w, ph, Blue, 2);
Semilogx(w, phLine, Orange);
YLabel("phase (degrees)"); XLabel("angular frequency (rad/s)"); Title("Phase");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

```ndsharp
var magError = Abs(mag.Map(asym, (a, b) => a - b)).Max();
var phError = Abs(ph.Map(phLine, (a, b) => a - b)).Max();
Console.WriteLine($"largest error in magnitude: {magError:F2} dB");
Console.WriteLine($"largest error in phase: {phError:F2} degrees");
```

```text
largest error in magnitude: 3.01 dB
largest error in phase: 5.71 degrees
```

## Check

**First:** the worst magnitude error is $10\log_{10}2$ at the corner. **Second:** the slope two decades above. **Third:** the zero is the negative of the pole, computed.

```ndsharp
Check(Abs(magError - 10 * Log10(2)) < 1e-6, "corner error");

double GainDb(double x) => Db(1 / (1 + j * x / wp));

Check(Abs((GainDb(1e6) - GainDb(1e5)) + 20) < 1e-3, "slope");
Check(w.Map(mag, (x, m) => Abs(Db(1 + j * x / wp) + m)).Max() < 1e-12, "zero");
Check(phError < 6, "phase");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes. Two straight lines for the magnitude are wrong by at most 3 dB, three for the phase by at most 6 degrees, both exactly where one can remember it.

## Limits

- **Only real poles and zeros**; complex pairs can peak far above the lines (chapter 4.8).
- **Zeros in the right half plane** have the same magnitude and the opposite phase (chapter 4.9).
- The lines are for thinking, not for final design.

## Exercises

1. Corner frequency in hertz of 1 kΩ and 100 nF?
2. Gain of one pole one decade above the corner?
3. Phase of a zero at its own frequency?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1/(2*PI*1e3*100e-9):F0} Hz");
Console.WriteLine($"2.  {Db(1/new Complex(1, 10)):F2} dB (the line says -20)");
Console.WriteLine($"3.  +{new Complex(1, 1).Phase*180/PI:F0} degrees");
```

```text
1.  1592 Hz
2.  -20.04 dB (the line says -20)
3.  +45 degrees
```

## Summary

- One pole: flat, then −20 dB per decade; phase 0 to −90°.
- One zero: the mirror image.
- Error at the corner: 3 dB.

**Next:** [chapter 4.7](../07-bode-plots-putting-the-pieces-together/lesson.m.md) adds several of these.

**Further reading** (not consulted while writing this lesson). Any introduction to control or to filter design.
