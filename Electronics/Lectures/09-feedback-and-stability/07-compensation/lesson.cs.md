# 9.7 Compensation

**Question.** A two-stage amplifier rings or oscillates with unity feedback. How can one small capacitor cure it?

**You need:** [chapter 9.6](../06-gain-margin-and-phase-margin/lesson.m.md), [chapter 8.3](../../08-frequency-limits-and-multi-transistor-circuits/03-the-miller-effect/lesson.m.md) and [chapter 4.10](../../04-poles-zeros-and-frequency-response/10-poles-of-a-circuit-from-its-matrix/lesson.m.md). **You get:** Miller compensation, pole splitting and the nulling resistor.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $g_{m1}, R_1, C_1$ | first stage | 0.1 mA/V, 1 MΩ, 2 pF |
| $g_{m2}, R_2, C_2$ | second stage | 2 mA/V, 50 kΩ, 20 pF |
| $C_c$ | compensation | 5 pF |

```ndsharp
Schematic("Two stages, with the capacitor across the second",
    "icontrolled 0,3 0,0 @left g_{m1} v",
    "resistor 2,3 2,0 R_1",
    "capacitor 4,3 4,0 C_1",
    "capacitor 4,3 6,3 C_c",
    "icontrolled 6,3 6,0 g_{m2} v_1",
    "resistor 8,3 8,0 R_2",
    "capacitor 10,3 10,0 C_2",
    "wire 0,3 4,3",
    "wire 6,3 10,3",
    "wire 0,0 10,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Without $C_c$ the two poles are $1/R_1C_1$ and $1/R_2C_2$, both well below the frequency where the gain reaches 1: the phase approaches $-180°$.

With $C_c$, by the Miller effect the first pole goes **down** and, because $C_c$ turns the second stage into a low resistance at high frequency, the second goes **up**:

$$p_1 \approx \frac{1}{g_{m2}R_2R_1C_c}, \qquad p_2 \approx \frac{g_{m2}C_c}{C_1C_2 + C_c(C_1+C_2)}, \qquad \omega_u \approx \frac{g_{m1}}{C_c} \tag{1}$$

There is also a zero in the right half plane at $g_{m2}/C_c$ (chapter 4.9). A resistor $1/g_{m2}$ in series with $C_c$ removes it.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double gm1 = 1e-4, R1 = 1e6, C1 = 2e-12, gm2 = 2e-3, R2 = 5e4, C2 = 20e-12, Cc = 5e-12;
string[] baseNet = { "V1 i 0 ac(1,0)", "G1 0 a i 0 0.1m", "R1 a 0 1meg", "C1 a 0 2p", "G2 b 0 a 0 2m", "R2 b 0 50k", "C2 b 0 20p" };
var f = Logspace(2, 9, 1400);
```

```ndsharp
(Complex[] G, double[] ph, double PM, double fu) Loop(string[] lines, double[] f)
{
    var a = CircuitAc(lines, f);
    var G = a.NodeVoltages["b"].Map(v => -v);               // the two inversions are taken as negative feedback
    var sign = Sign(G[0].Real);
    G = G.Map(v => v * sign);
    var ph = Degrees(UnwrappedPhase(G));
    var k = Find(Abs(G), x => x < 1)[0];
    return (G, ph, 180 + ph[k], f[k]);
}

string[][] cases = { baseNet, baseNet.Append("C3 a b 5p").ToArray(), baseNet.Concat(new[] { "C3 a m 5p", "R3 m b 500" }).ToArray() };
string[] names = { "uncompensated", "Miller", "Miller + 500 ohm" };
string[] col = { Orange, "#8c8c8c", Blue };
var results = cases.Map(c => Loop(c, f));
for (int k = 0; k < 3; k++)
    Console.WriteLine($"{names[k],-18} unity gain {results[k].fu/1e6,7:F2} MHz,  phase margin {results[k].PM,5:F1} degrees");
```

```text
uncompensated      unity gain   11.31 MHz,  phase margin   1.2 degrees
Miller             unity gain    3.04 MHz,  phase margin  71.5 degrees
Miller + 500 ohm   unity gain    3.04 MHz,  phase margin  74.2 degrees
```

```ndsharp
NewFigure(6.2, 6);
Subplot(2, 1, 1);
for (int k = 0; k < 3; k++)
    Semilogx(f, Db(results[k].G), col[k], 2, label: names[k]);
Legend("lower left"); YLabel("gain (dB)"); Title("One capacitor, a straight slope through 0 dB");
Subplot(2, 1, 2);
for (int k = 0; k < 3; k++)
    Semilogx(f, results[k].ph, col[k], 2);
YLabel("phase (degrees)"); XLabel("frequency (Hz)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

### The poles themselves

```ndsharp
var Gm = Matrix([1/R1, 0], [gm2, 1/R2]);

double[] Split(double cc)
{
    var M = Matrix([C1 + cc, -cc], [-cc, C2 + cc]);
    return Real(Eigenvalues(Multiply(Inverse(M), Gm))).OrderBy(x => x).Select(x => x/(2*PI)).ToArray();
}

var p0 = Split(0);
Console.WriteLine($"p0 = {Show(p0, "G8")}");
var pc = Split(Cc);
Console.WriteLine($"pc = {Show(pc, "G8")}");
```

```text
p0 = [79577.472 159154.94]
pc = [313.15212 10785087]
```

## Check

The approximations (1), and a margin that is now sufficient.

```ndsharp
var p1 = 1/(gm2*R2*R1*Cc)/(2*PI);
var p2 = gm2*Cc/(C1*C2 + Cc*(C1 + C2))/(2*PI);
Check(Abs(pc[0]/p1 - 1) < 0.1 && Abs(pc[1]/p2 - 1) < 0.15, "(1)");
Check(results[0].PM < 30 && results[2].PM > 55 && results[2].PM > results[1].PM, "margin");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

It moves one pole far down and the other far up, so that the gain falls to 1 with only one pole acting.

## Limits

- **Bandwidth is traded** for stability.
- **A capacitive load** lowers $p_2$ and eats the margin.
- The nulling resistor follows $1/g_{m2}$ only if it is made to track it.

## Exercises

1. $\omega_u/2\pi$ from (1)?
2. $C_c$ for half that bandwidth?
3. Where is the zero without the resistor?

### Solutions

```ndsharp
Console.WriteLine($"1.  {gm1/Cc/(2*PI*1e6):F1} MHz\n2.  10 pF\n3.  {gm2/Cc/(2*PI*1e6):F0} MHz, on the right");
```

```text
1.  3.2 MHz
2.  10 pF
3.  64 MHz, on the right
```

## Summary

- Dominant-pole compensation by the Miller effect.
- Pole splitting; watch the right-half-plane zero.

**End of part 9.** Part 10 is the operational amplifier.

**Next:** part 10, operational amplifiers.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
