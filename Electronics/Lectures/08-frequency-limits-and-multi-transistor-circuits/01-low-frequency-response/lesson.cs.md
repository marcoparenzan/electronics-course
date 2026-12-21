# 8.1 Low-frequency response

**Question.** Why does the stage of chapter 7.2 lose the bass, and which capacitor is to blame?

**You need:** [chapter 7.2](../../07-one-transistor-amplifiers/02-common-emitter/lesson.m.md) and [chapter 4.6](../../04-poles-zeros-and-frequency-response/06-bode-plots-one-pole-one-zero/lesson.m.md). **You get:** each coupling and bypass capacitor as a pole, and how to size them.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_1, C_2$ | coupling | 10 µF, 1 µF |
| $C_E$ | bypass | 100 µF |

```ndsharp
Schematic("Each coupling capacitor is a high-pass with the resistances around it",
    "acsource 0,3 0,0 @left v_s",
    "resistor 0,3 2,3 R_s",
    "capacitor 2,3 4,3 C_1",
    "resistor 4,3 4,0 R_{in}",
    "wire 0,0 4,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

A capacitor in series with the signal makes a high-pass: zero at the origin, pole at

$$f_1 = \frac{1}{2\pi C_1 (R_s + R_{in})}, \qquad f_2 = \frac{1}{2\pi C_2 (R_C + R_L)} \tag{1}$$

The bypass capacitor sees the small resistance at the emitter, so it needs to be large:

$$f_{E} = \frac{1}{2\pi C_E\,R_e'}, \qquad R_e' = R_E \parallel \frac{r_\pi + R_s \parallel R_1 \parallel R_2}{\beta+1} \tag{2}$$

and it gives a zero at $1/(2\pi R_E C_E)$, where the gain stops falling. When one pole is far above the others, it sets the $-3$ dB point.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string[] Ce(double C1, double C2, double CE) => new[] { "V1 v 0 12", "R1 v b 47k", "R2 b 0 10k", "R3 v c 4.7k", "R4 e 0 1k", "Q1 c b e npn bf=150", "V2 s 0 ac(1,0)", "R5 s x 600",
                                                        $"C1 x b {C1:G9}", $"C3 e 0 {CE:G9}", $"C2 c o {C2:G9}", "R6 o 0 47k" };

var bias = CircuitDc("V1 v 0 12", "R1 v b 47k", "R2 b 0 10k", "R3 v c 4.7k", "R4 e 0 1k", "Q1 c b e npn bf=150");
var gm = bias.Parts["Q1"].Current / Vt;
var rpi = 150 / gm;
var Rin = 1 / (1/47e3 + 1/10e3 + 1/rpi);
var Rsp = 1 / (1.0/600 + 1/47e3 + 1/10e3);
var Re = 1 / (1/1e3 + 151/(rpi + Rsp));
double C1 = 10e-6, C2 = 1e-6, CE = 100e-6;
var f1 = 1 / (2*PI*C1*(600 + Rin));
var f2 = 1 / (2*PI*C2*(4.7e3 + 47e3));
var fE = 1 / (2*PI*CE*Re);
Console.WriteLine($"Re seen by CE: {Re:F1} ohm;  poles: C1 {f1:F0} Hz, C2 {f2:F1} Hz, CE {fE:F0} Hz");
```

```text
Re seen by CE: 22.1 ohm;  poles: C1 6 Hz, C2 3.1 Hz, CE 72 Hz
```

```ndsharp
var f = Logspace(0, 4, 400);
var a = CircuitAc(Ce(C1, C2, CE), f);
var G = Abs(a.NodeVoltages["o"]);
var mid = CircuitAc(Ce(1, 1, 1), 1e3);
var Gm = mid.NodeVoltages["o"][0].Magnitude;
var fL = f[Find(G, x => x > Gm/Sqrt(2))[0]];
Console.WriteLine($"midband gain {Gm:F0}, -3 dB at {fL:F0} Hz");
NewFigure();
Semilogx(f, Db(G), Blue, 2);
Semilogx(new[] { f[0], f[^1] }, new[] { 20*Log10(Gm/Sqrt(2)), 20*Log10(Gm/Sqrt(2)) }, Orange, style: "--");
XLabel("frequency (Hz)"); YLabel("gain (dB)"); Title("The bass is set by the bypass capacitor");
ShowFigure();
```

```text
midband gain 175, -3 dB at 77 Hz
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### Sizing for 20 Hz

Give the dominant role to $C_E$, and put the coupling poles ten times lower.

```ndsharp
var CEnew = 1 / (2*PI*20*Re);
var C1new = 1 / (2*PI*2*(600 + Rin));
var C2new = 1 / (2*PI*2*(4.7e3 + 47e3));
Console.WriteLine($"CE = {1e6*CEnew:F0} uF, C1 = {1e6*C1new:F0} uF, C2 = {1e6*C2new:F1} uF");
var b = CircuitAc(Ce(C1new, C2new, CEnew), f);
var H = Abs(b.NodeVoltages["o"]);
var fL2 = f[Find(H, x => x > Gm/Sqrt(2))[0]];
Console.WriteLine($"fL2 = {fL2:F4}");
```

```text
CE = 360 uF, C1 = 29 uF, C2 = 1.5 uF
fL2 = 22.0475
```

## Check

The first corner is near the largest pole; the new values meet the specification.

```ndsharp
Check(Abs(fL/fE - 1) < 0.2, "dominant pole");
Check(fL2 > 18 && fL2 < 26, "design");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The bypass capacitor: it sees only about 20 Ω. With 400 µF or so the stage reaches down to 20 Hz.

## Limits

- **Electrolytic capacitors** have wide tolerances and series resistance.
- **Poles interact** when they are close: (1) and (2) are then estimates.

## Exercises

1. Pole of a 100 nF coupling capacitor into 10 kΩ from a source of 1 kΩ?
2. Effect of doubling $C_E$ on $f_L$?
3. How can the bypass capacitor be avoided?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1/(2*PI*100e-9*11e3):F0} Hz");
Console.WriteLine($"2.  halves it: about {fL/2:F0} Hz");
Console.WriteLine("3.  accept degeneration (chapter 7.3), or bias with two supplies or a differential pair (8.7)");
```

```text
1.  145 Hz
2.  halves it: about 38 Hz
3.  accept degeneration (chapter 7.3), or bias with two supplies or a differential pair (8.7)
```

## Summary

- Series capacitors are high-pass poles.
- The bypass capacitor usually dominates.

**Next:** [chapter 8.2](../02-high-frequency-response/lesson.m.md): the other end.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics.
