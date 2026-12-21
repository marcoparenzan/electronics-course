# 9.6 Gain margin and phase margin

**Question.** A loop is stable. How far is it from oscillating, and how will its step response look?

**You need:** [chapter 9.5](../05-the-nyquist-criterion/lesson.m.md) and [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** the two margins from a Bode plot and their link with overshoot.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\omega_c$ | crossover, $\lvert L\rvert = 1$ | |
| $\omega_{180}$ | phase $-180°$ | |
| PM, GM | margins | |

## Equations

$$\mathrm{PM} = 180° + \arg L(j\omega_c), \qquad \mathrm{GM} = \frac{1}{\lvert L(j\omega_{180})\rvert} \tag{1}$$

For the loop $L = \dfrac{\omega_0^2}{s(s + 2\zeta\omega_0)}$, the closed loop is the standard second-order system of chapter 4.8, and

$$\mathrm{PM} = \arctan\frac{2\zeta}{\sqrt{\sqrt{1+4\zeta^4} - 2\zeta^2}} \approx 100\,\zeta \ \text{degrees (for } \zeta < 0.6) \tag{2}$$

So a phase margin of 60° means little overshoot, 45° about 23%, 20° a ringing circuit.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var j = Complex.ImaginaryOne;
var w = Logspace(-2, 2, 4001);
var L = w.Map(x => 4 / Complex.Pow(1 + j*x, 3));
var ph = Degrees(UnwrappedPhase(L));                       // unwrapped phase
var mag = Abs(L);
var kc = Find(mag, x => x < 1)[0];
var k180 = Find(ph, x => x < -180)[0];
var PM = 180 + ph[kc];
var GM = 1 / mag[k180];
Console.WriteLine($"K = 4: crossover {w[kc]:F2}, PM {PM:F1} degrees, GM {GM:F2} ({20*Log10(GM):F1} dB)");
```

```text
K = 4: crossover 1.23, PM 27.1 degrees, GM 2.00 (6.0 dB)
```

```ndsharp
NewFigure(6.2, 6);
Subplot(2, 1, 1); Semilogx(w, Db(L), Blue, 2);
Semilogx(w, Zeros(w.Length), "#8c8c8c", style: ":"); Semilogx(new[] { w[k180] }, new[] { -20*Log10(GM) }, Orange, style: "o"); YLabel("gain (dB)"); Title("Margins read from the Bode plot");
Subplot(2, 1, 2); Semilogx(w, ph, Blue, 2);
Semilogx(w, Full(w.Length, -180), "#8c8c8c", style: ":"); Semilogx(new[] { w[kc] }, new[] { ph[kc] }, Orange, style: "o"); YLabel("phase (degrees)"); XLabel("angular frequency");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

### Margin and overshoot

```ndsharp
var z = Arange(2, 37).Map(k => k*0.025);
var pm = z.Map(x => Atan(2*x/Sqrt(Sqrt(1 + 4*Pow(x, 4)) - 2*x*x))*180/PI);
var overshoot = z.Map(x => 100*Exp(-PI*x/Sqrt(1 - x*x)));
NewFigure();
Plot(pm, overshoot, Blue, 2);
XLabel("phase margin (degrees)"); YLabel("overshoot (%)"); Title("Second-order loop");
ShowFigure();
foreach (var target in new[] { 30, 45, 60 })
    Console.WriteLine($"PM {target}: overshoot about {Interp(target, pm, overshoot):F0}%");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
PM 30: overshoot about 42%
PM 45: overshoot about 23%
PM 60: overshoot about 9%
```

## Check

The gain margin of the three-pole loop is $8/K = 2$; formula (2) against a numerical crossover.

```ndsharp
Check(Abs(GM/2 - 1) < 0.01, "GM");
var zt = 0.3;
var H = w.Map(x => 1 / (j*x*(j*x + 2*zt)));
var kh = Find(Abs(H), x => x < 1)[0];
var num = 180 + H[kh].Phase*180/PI;
Check(Abs(num - Atan(2*zt/Sqrt(Sqrt(1+4*Pow(zt, 4)) - 2*zt*zt))*180/PI) < 0.3, "(2)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Its distance is read as a factor in gain (2 here) and as degrees of phase (27°); about 27° predicts a lively overshoot.

## Limits

- **Two margins can both look fine** while the curve passes near $-1$.
- (2) is exact only for the second-order loop.

## Exercises

1. $K$ that gives $\mathrm{GM} = 4$?
2. A delay $T_d$ takes how much phase at $\omega_c$?
3. Largest delay the loop above tolerates?

### Solutions

```ndsharp
Console.WriteLine($"1.  K = 2\n2.  omega_c Td radians\n3.  {PM*PI/180/w[kc]:F2} time units");
```

```text
1.  K = 2
2.  omega_c Td radians
3.  0.38 time units
```

## Summary

- PM at crossover, GM at $-180°$.
- Aim for 45° to 60°.

**Next:** [chapter 9.7](../07-compensation/lesson.m.md): how to get the margin.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
