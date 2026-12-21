# 11.4 Multiple feedback and state-variable filters

**Question.** Can one circuit give low-pass, band-pass and high-pass at once, with frequency and Q set separately?

**You need:** [chapter 11.3](../03-sallen-key/lesson.m.md) and [chapter 10.3](../../10-operational-amplifiers/03-integrator-and-differentiator/lesson.m.md). **You get:** the multiple-feedback section and the state-variable filter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_0$ | natural frequency | 1 kHz |
| $Q$ | quality factor | 5 |
| $R$ | | 10 kΩ |

```ndsharp
Schematic("Multiple-feedback low-pass",
    "vsource 0,2.5 0,0 @left v_{in}",
    "resistor 0,2.5 1.8,2.5 R_1",
    "wire 1.8,2.5 2,2.5",
    "capacitor 2,2.5 2,0 C_1",
    "resistor 2,2.5 3.8,2.5 R_3",
    "wire 3.8,2.5 4,2.5",
    "opamp 5.5,2",
    "wire 4,1.5 4,0",
    "wire 4,2.5 4,3.8",
    "capacitor 4,3.8 7,3.8 C_2",
    "wire 7,3.8 7,2",
    "wire 2,2.5 2,5",
    "resistor 2,5 7.6,5 R_2",
    "wire 7.6,5 7.6,2",
    "wire 7,2 8.5,2",
    "wire 0,0 8.5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

**Multiple feedback** (inverting). With all resistors equal,

$$H = \frac{-1}{1 + 3sRC_2 + s^2R^2C_1C_2}, \qquad \omega_0 = \frac{1}{R\sqrt{C_1C_2}}, \qquad Q = \frac13\sqrt{\frac{C_1}{C_2}} \tag{1}$$

**State variable.** Solve the second-order equation with two integrators, exactly as an analogue computer does:

$$v_{hp} = v_{in} + \frac{v_{bp}}{Q} - v_{lp}, \qquad v_{bp} = -\frac{\omega_0}{s}v_{hp}, \qquad v_{lp} = -\frac{\omega_0}{s}v_{bp} \tag{2}$$

Eliminating, with $D = s^2 + s\,\omega_0/Q + \omega_0^2$:

$$H_{hp} = \frac{s^2}{D}, \quad H_{bp} = \frac{-s\,\omega_0}{D}, \quad H_{lp} = \frac{\omega_0^2}{D}, \quad H_{notch} = H_{hp}+H_{lp} \tag{3}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double f0 = 1e3, Q = 5, R = 1e4;
var w0 = 2*PI*f0;
double C1 = 3*Q/(w0*R), C2 = 1/(3*Q*w0*R);
Console.WriteLine($"multiple feedback: C1 = {1e9*C1:F1} nF, C2 = {1e9*C2:F2} nF, ratio {(int)Round(C1/C2)}");
var f = Logspace(2, 4, 801);
var m = CircuitAc(new[] { "V1 i 0 ac(1,0)", "R1 i x 10k", $"C1 x 0 {C1:G9}", "R2 x o 10k", "R3 x m 10k", $"C2 m o {C2:G9}", "E1 o 0 0 m 1e6" }, f);
var Hm = m.NodeVoltages["o"];
```

```text
multiple feedback: C1 = 238.7 nF, C2 = 1.06 nF, ratio 225
```

```ndsharp
var C = 1/(w0*R);
// the summer is drawn as sources in series: they add their voltages
var sv = CircuitAc(new[] { "V1 i 0 ac(1,0)", "E2 a 0 i 0 1", "E3 b a bp 0 0.2", "E4 hp b 0 lp 1",
                           "R1 hp m1 10k", $"C1 m1 bp {C:G9}", "E5 bp 0 0 m1 1e6",
                           "R2 bp m2 10k", $"C2 m2 lp {C:G9}", "E6 lp 0 0 m2 1e6",
                           "E7 c 0 hp 0 1", "E8 notch c lp 0 1" }, f);

Complex[] G(string name) => sv.NodeVoltages[name];

double[] DbFloor(Complex[] h) => h.Map(z => 20*Log10(z.Magnitude + 1e-6));
```

```ndsharp
NewFigure();
Semilogx(f, DbFloor(G("lp")), Blue, 2, label: "low-pass");
Semilogx(f, DbFloor(G("bp")), Orange, 2, label: "band-pass");
Semilogx(f, DbFloor(G("hp")), "#8c8c8c", 2, label: "high-pass");
Semilogx(f, DbFloor(G("notch")), Black, label: "notch");
YLim(-50, 20); Legend("lower left");
XLabel("frequency (Hz)"); YLabel("gain (dB)"); Title("One circuit, four responses");
ShowFigure();
var band = Abs(G("bp"));
var k = ArgMax(band);
var pk = band[k];
var above = f.At(Find(band, v => v >= pk/Sqrt(2)));
double[] measured = { f[k], pk, f[k]/(above[^1] - above[0]) };
Console.WriteLine($"measured = [{measured[0]:F4} {measured[1]:F4} {measured[2]:F4}]");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
measured = [1000.0000 5.0000 5.1012]
```

## Check

Both circuits match (1) and (3); the band-pass has bandwidth $f_0/Q$.

```ndsharp
var j = Complex.ImaginaryOne;
var s = f.Map(v => j*2*PI*v);
var D = s.Map(z => z*z + z*w0/Q + w0*w0);
var err1 = Hm.Map(s, (h, z) => (h + 1/(1 + 3*z*R*C2 + z*z*R*R*C1*C2)).Magnitude).Max();
Console.WriteLine($"err1 = {err1:0.0000e+00}");
Check(err1 < 1e-3, "(1)");
Check(G("lp").Map(D, (h, d) => (h - w0*w0/d).Magnitude).Max() < 1e-3
      && Enumerable.Range(0, f.Length).Max(i => (G("bp")[i] + s[i]*w0/D[i]).Magnitude) < 1e-3
      && Enumerable.Range(0, f.Length).Max(i => (G("hp")[i] - s[i]*s[i]/D[i]).Magnitude) < 1e-3, "(3)");
Check(Abs(measured[2]/Q - 1) < 0.05, "Q");
Console.WriteLine("all checks passed");
```

```text
err1 = 3.8174e-04
all checks passed
```

### Answer

Yes. Two integrators and a summer give all the responses; $R$ and $C$ set $f_0$, the summer's feedback gain sets $Q$.

## Limits

- **Three op-amps** against one: the price of independent adjustment.
- The multiple-feedback circuit needs a capacitor ratio of $9Q^2$: impractical for high Q.

## Exercises

1. Capacitor ratio of the MFB section for $Q = 0.707$?
2. Peak gain of the band-pass?
3. Where is the notch zero?

### Solutions

```ndsharp
Console.WriteLine($"1.  {9*0.5:F1}");
Console.WriteLine($"2.  Q = {Q:G6}");
Console.WriteLine("3.  at s = +- j w0: the low-pass and high-pass cancel");
```

```text
1.  4.5
2.  Q = 5
3.  at s = +- j w0: the low-pass and high-pass cancel
```

## Summary

- MFB: one op-amp, moderate Q.
- State variable: integrators solve the differential equation.

**Next:** [chapter 11.5](../05-sensitivity/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
