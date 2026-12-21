# 3.8 Real components over frequency

**Question.** A 100 nF capacitor is put next to a chip to short noise to ground. At 100 MHz, does it still behave as a capacitor?

**You need:** [chapter 3.6](../06-resonance-and-q/lesson.m.md) (resonance) and [chapter 3.7](../07-decibels-and-logarithmic-scales/lesson.m.md). **You get:** the models of real capacitors and inductors, and their self-resonance.

## The circuit

| Symbol | Meaning | Typical |
|---|---|---|
| $C$ | the capacitance | 100 nF |
| $ESR$ | series resistance | 20 mΩ |
| $ESL$ | series inductance of leads and body | 1 nH |
| $L$ | the inductance of a coil | 10 µH |
| $C_p$ | capacitance between its turns | 5 pF |
| $R_w$ | resistance of the wire | 0.5 Ω |

These values are typical orders of size; a data sheet gives the real ones.

```ndsharp
Schematic("A real capacitor",
    "capacitor 0,3 2,3 C",
    "resistor 2,3 4,3 ESR",
    "inductor 4,3 6,3 ESL");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

```ndsharp
Schematic("A real inductor",
    "resistor 0,3 2.5,3 R_w",
    "inductor 2.5,3 5,3 L",
    "wire 0,3 0,4.5",
    "capacitor 0,4.5 5,4.5 C_p",
    "wire 5,4.5 5,3");
```

![Figure 2](lesson.cs_images/cell-003-1.svg)

## Equations

### The capacitor

$$Z_c = ESR + j\left(\omega\,ESL - \frac{1}{\omega C}\right) \tag{1}$$

A series resonance (chapter 3.6). Below $f_r = 1/(2\pi\sqrt{ESL\,C})$ it is a capacitor; at $f_r$ it is just $ESR$; above, an **inductor**.

### The inductor

$$Z_L = \frac{(R_w + j\omega L)\,/\,(j\omega C_p)}{R_w + j\omega L + 1/(j\omega C_p)} \tag{2}$$

A parallel resonance near $1/(2\pi\sqrt{LC_p})$: below it an inductor, above it a capacitor.

## Compute

```ndsharp
double C = 100e-9, ESR = 20e-3, ESL = 1e-9;
double L = 10e-6, Cp = 5e-12, Rw = 0.5;
var frC = 1 / (2 * PI * Sqrt(ESL * C));         // Hz
var frL = 1 / (2 * PI * Sqrt(L * Cp));          // Hz
Console.WriteLine($"fr_c = {frC:G5} Hz, fr_l = {frL:G5} Hz");
```

```text
fr_c = 1.5915E+07 Hz, fr_l = 2.2508E+07 Hz
```

```ndsharp
var j = Complex.ImaginaryOne;
var f = Logspace(3, 9, 601);
var w = f.Map(x => 2 * PI * x);
var Zc = w.Map(x => ESR + j * (x * ESL - 1 / (x * C)));                                 // (1)
var Zideal = w.Map(x => 1 / (j * x * C));
var Zp = w.Map(x => 1 / (j * x * Cp));
var ZL = w.Map(Zp, (x, zp) => (Rw + j * x * L) * zp / (Rw + j * x * L + zp));           // (2)

NewFigure(6.2, 7.6);
Subplot(2, 1, 1);
Loglog(f, Abs(Zc), Blue, 2, label: "real");
Loglog(f, Abs(Zideal), Black, style: ":", label: "ideal");
Legend(); YLabel("ohm"); Title("Capacitor of 100 nF");
Subplot(2, 1, 2);
Loglog(f, Abs(ZL), Orange, 2, label: "real");
Loglog(f, w.Map(x => x * L), Black, style: ":", label: "ideal");
Legend(); YLabel("ohm"); XLabel("frequency (Hz)"); Title("Inductor of 10 uH");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-007-1.png)

```ndsharp
var z100 = ESR + j * (2 * PI * 100e6 * ESL - 1 / (2 * PI * 100e6 * C));
Console.WriteLine($"at 100 MHz: |Z| = {z100.Magnitude:F3} ohm, angle {z100.Phase*180/PI:F0} degrees");
```

```text
at 100 MHz: |Z| = 0.613 ohm, angle 88 degrees
```

## Check

**First:** the minimum of $\lvert Z_c \rvert$ is at $f_r$ and equals $ESR$. **Second:** the circuit solver on the same models. **Third:** the sign of the angle changes across the resonance.

```ndsharp
var k = ArgMin(Abs(Zc));
var smallest = Zc[k].Magnitude;
Check(Abs(f[k] / frC - 1) < 0.03 && Abs(smallest - ESR) < 0.01 * ESR + 0.01, "minimum");

var every = Find(f.Length, n => n % 20 == 0);
var lib = CircuitAc(new[] { "I1 0 a 1", "C1 a b 100n", "R1 b c 20m", "L1 c 0 1n" }, f.At(every));
Check(lib.NodeVoltages["a"].Map(Zc.At(every), (a, b) => (a - b).Magnitude / b.Magnitude).Max() < 1e-6, "library");
Check(Zc[0].Phase * 180 / PI < -85 && Zc[^1].Phase * 180 / PI > 85, "capacitor then inductor");
Check(ZL[0].Phase * 180 / PI > 0 && ZL[^1].Phase * 180 / PI < -80, "inductor then capacitor");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

No. Above 16 MHz this capacitor is an inductor; at 100 MHz its impedance is about 0.6 Ω, angle near +90°. For fast digital noise one uses small capacitors, close to the pins, often several values in parallel, and short traces.

## Limits

- **The values here are a model.** ESR depends on frequency, and the capacitance of many ceramics falls with voltage.
- **Capacitors in parallel can resonate with each other**, giving a peak between their two minima.
- **The board adds its own inductance**, often larger than the part's.

## Exercises

1. A capacitor of 10 µF with ESL 2 nH: self-resonance?
2. What ESL gives $f_r$ = 50 MHz with 100 nF?
3. How large is $\lvert Z_L\rvert$ at its resonance? Compare with $L/(R_w C_p)$. The peak is so narrow that the curve above, with its 100 points per decade, misses its top.

### Solutions

```ndsharp
Console.WriteLine($"1.  {1/(2*PI*Sqrt(2e-9*10e-6))/1e6:F2} MHz");
Console.WriteLine($"2.  {1e9/(Pow(2*PI*50e6, 2)*100e-9):F3} nH");
var wr = 2 * PI * frL;
var zpr = 1 / (j * wr * Cp);
var atResonance = ((Rw + j * wr * L) * zpr / (Rw + j * wr * L + zpr)).Magnitude;    // (2) exactly at the peak
Console.WriteLine($"3.  {atResonance/1e6:F2} Mohm (approximation {L/(Rw*Cp)/1e6:F2} Mohm)");
```

```text
1.  1.13 MHz
2.  0.101 nH
3.  4.00 Mohm (approximation 4.00 Mohm)
```

## Summary

- A capacitor is a capacitor only below its self-resonance.
- A coil is a coil only below its own.
- Design by the data sheet's impedance curve, not by the label.

**Next:** [chapter 3.9](../09-coupled-inductors-and-transformers/lesson.m.md) lets two coils share their flux.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 3, for the subject. The parasitic values are typical orders of size chosen for this lesson.
