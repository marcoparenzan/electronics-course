# 6.4 Biasing

**Question.** Transistors of one type have $\beta$ from 100 to 400. How do we place the operating point so that it does not care?

**You need:** [chapter 6.2](../02-characteristic-curves/lesson.m.md) and [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md). **You get:** the four-resistor bias and a Monte Carlo test of it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{CC}$ | supply | 12 V |
| $R_1, R_2$ | base divider | 47 kΩ, 10 kΩ |
| $R_C, R_E$ | collector, emitter | 4.7 kΩ, 1 kΩ |
| $\beta$ | | 100 to 400 |
| $T$ | junction temperature | 0 to 70 °C |

```ndsharp
Schematic("Four-resistor bias",
    "vsource 0,5 0,0 @left V_{CC}",
    "wire 0,5 5,5",
    "resistor 3,5 3,2.5 @left R_1",
    "resistor 3,2.5 3,0 @left R_2",
    "wire 3,2.5 4,2.5",
    "npn 5,2.5",
    "resistor 5,5 5,3.5 R_C",
    "resistor 5,1.5 5,0 R_E",
    "wire 0,0 5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Thevenin of the divider: $V_{th} = V_{CC}\dfrac{R_2}{R_1+R_2}$, $R_{th} = R_1 \parallel R_2$. Around the base loop:

$$I_C = \beta\,\frac{V_{th} - V_{BE}}{R_{th} + (\beta+1)R_E} \tag{1}$$

If $(\beta+1)R_E \gg R_{th}$ then $I_C \approx (V_{th} - V_{BE})/R_E$: **no $\beta$**. The emitter resistor is feedback: more current raises the emitter, which reduces $v_{BE}$.

The simple alternative, one resistor to the base, gives $I_C = \beta (V_{CC}-V_{BE})/R_B$: everything depends on $\beta$.

### Temperature

$$I_S(T) = I_S(300)\left(\frac{T}{300}\right)^3 \exp\!\left[\frac{E_g}{k}\left(\frac1{300} - \frac1T\right)\right] \tag{2}$$

## Compute

200 random transistors: $\beta$ uniform in 100 to 400, temperature in 0 to 70 °C.

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
Seed(1);
var N = 200;
var fixedBias = Zeros(N);
var divider = Zeros(N);
for (int k = 0; k < N; k++)
{
    var b = 100 + 300 * Rand();
    var T = 273.15 + 70 * Rand();
    var saturation = 1e-14 * Pow(T / 300, 3) * Exp(1.12 / 8.617333262e-5 * (1.0 / 300 - 1 / T));
    var q = $"npn bf={b:G6} is={saturation:G6} t={T:G6}";
    var s = CircuitDc("V1 v 0 12", "R1 v b 2.2meg", "R2 v c 4.7k", "Q1 c b 0 " + q);
    fixedBias[k] = s.Parts["Q1"].Current;
    s = CircuitDc("V1 v 0 12", "R1 v b 47k", "R2 b 0 10k", "R3 v c 4.7k", "R4 e 0 1k", "Q1 c b e " + q);
    divider[k] = s.Parts["Q1"].Current;
}

double Spread(double[] x) => (x.Max() - x.Min()) / x.Average();

Console.WriteLine($"one resistor: {1e3*fixedBias.Min():F2} to {1e3*fixedBias.Max():F2} mA (spread {100*Spread(fixedBias):F0}%)");
Console.WriteLine($"four resistors: {1e3*divider.Min():F2} to {1e3*divider.Max():F2} mA (spread {100*Spread(divider):F0}%)");
```

```text
one resistor: 0.52 to 2.07 mA (spread 120%)
four resistors: 1.29 to 1.48 mA (spread 14%)
```

```ndsharp
var n = Arange(1, N + 1);
NewFigure();
Plot(n, fixedBias.OrderBy(x => x).Select(x => 1e3 * x).ToArray(), Orange, 2, label: "one resistor");
Plot(n, divider.OrderBy(x => x).Select(x => 1e3 * x).ToArray(), Blue, 2, label: "four resistors");
Legend("upper left"); XLabel("transistor, sorted"); YLabel("collector current (mA)"); Title("The same 200 transistors in two circuits");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

## Check

Formula (1), with $V_{BE}$ taken from the solution, against the solver for one device.

```ndsharp
var r = CircuitDc("V1 v 0 12", "R1 v b 47k", "R2 b 0 10k", "R3 v c 4.7k", "R4 e 0 1k", "Q1 c b e npn bf=200");
var vbe = r.NodeVoltages["b"] - r.NodeVoltages["e"];
double Vth = 12.0 * 10 / 57, Rth = 47e3 * 10e3 / 57e3;
var model = 200 * (Vth - vbe) / (Rth + 201 * 1e3);
Check(Abs(model / r.Parts["Q1"].Current - 1) < 1e-3, "(1)");
Check(Spread(divider) < 0.3 && Spread(fixedBias) > 3 * Spread(divider), "stability");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

With a divider and an emitter resistor the current moves little; with one base resistor it follows $\beta$, and for the largest values the transistor comes close to saturation.

## Limits

- **$R_E$ costs signal gain** unless bypassed by a capacitor (chapter 7.3).
- **Resistor tolerances** add their own spread.

## Exercises

1. $I_C$ from the approximation, with $V_{BE} = 0.65$ V?
2. Collector voltage then?
3. Current taken by the divider, compared with the base current?

### Solutions

```ndsharp
var I = (Vth - 0.65) / 1e3;
Console.WriteLine($"1.  {1e3*I:F2} mA");
Console.WriteLine($"2.  {12 - 4.7e3*I:F2} V");
Console.WriteLine($"3.  {1e6*12/57e3:F0} uA against {1e6*I/200:F0} uA");
```

```text
1.  1.46 mA
2.  5.16 V
3.  211 uA against 7 uA
```

## Summary

- Design so that $\beta$ drops out.
- Test a design over the spread of parts, not for one.

**Next:** [chapter 6.5](../05-the-jfet/lesson.m.md): a transistor driven by voltage alone.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics.
