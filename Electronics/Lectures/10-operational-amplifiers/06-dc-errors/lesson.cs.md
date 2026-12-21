# 10.6 DC errors

**Question.** An amplifier of gain 100 for a sensor shows an output with no input. Where does it come from and how large can it be?

**You need:** [chapter 10.1](../01-the-ideal-op-amp/lesson.m.md). **You get:** offset voltage, bias and offset currents, finite gain, and an error budget.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{OS}$ | input offset voltage | 2 mV max |
| $I_B, I_{OS}$ | bias, offset current | 500 nA, 50 nA |
| $R_1, R_2$ | | 1 kΩ, 99 kΩ |
| $R_3$ | on the plus input | 0 or $R_1\parallel R_2$ |

```ndsharp
Schematic("The non-ideal sources are added at the inputs",
    "vsource 0,2.5 0,0 @left v_{in}",
    "resistor 0,2.5 1.8,2.5 R_1",
    "wire 1.8,2.5 2.5,2.5",
    "wire 1.8,2.5 1.8,4",
    "resistor 1.8,4 5.5,4 R_2",
    "wire 5.5,4 5.5,2",
    "opamp 4,2",
    "wire 2.5,1.5 2.5,0",
    "wire 5.5,2 6.5,2",
    "wire 0,0 6.5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Model the real op-amp as an ideal one with three sources. By superposition, with $G = 1 + R_2/R_1$:

$$v_o = G\,V_{OS} + R_2 I_{B-} - G\,R_3 I_{B+} \tag{1}$$

With $R_3 = R_1\parallel R_2$ we have $G R_3 = R_2$, so only the **difference** $I_{OS} = I_{B-} - I_{B+}$ remains:

$$v_o = G\,V_{OS} + R_2\,I_{OS} \tag{2}$$

Finite gain adds a relative error $1/(A\beta)$. Independent worst cases add; typical values add in squares.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Vos = 2e-3, Ib = 500e-9, Ios = 50e-9, R1 = 1e3, R2 = 99e3;
var G = 1 + R2/R1;
var Rp = R1*R2/(R1 + R2);

DcSolution Run(double r3, double vos, double ibm, double ibp)
    => CircuitDc($"V1 p q {vos:G9}", $"R3 q 0 {r3:G9}",
                 "R1 m 0 1k", "R2 o m 99k", "E1 o 0 p m 1e7", $"I1 m 0 {ibm:G9}", $"I2 q 0 {ibp:G9}");

var a = Run(1e-3, Vos, Ib + Ios/2, Ib - Ios/2);
var b = Run(Rp, Vos, Ib + Ios/2, Ib - Ios/2);
Console.WriteLine($"without R3: {1e3*a.NodeVoltages["o"]:F0} mV;  with R3: {1e3*b.NodeVoltages["o"]:F0} mV");
```

```text
without R3: 252 mV;  with R3: 205 mV
```

```ndsharp
double[] parts = { 1e3*(G*Vos), 1e3*(R2*Ib), 1e3*(R2*Ios) };
string[] names = { "offset voltage", "bias current (no R3)", "offset current" };
for (int n = 0; n < 3; n++)
    Console.WriteLine($"{names[n],-22} {parts[n],6:F1} mV");
Seed(5);
var N = 3000;
var e = Zeros(N);
for (int j = 0; j < N; j++)
    e[j] = G*Vos*(2*Rand() - 1) + R2*Ios*(2*Rand() - 1);
var worst = G*Vos + R2*Ios;
NewFigure();
Plot(Arange(1, N + 1), e.OrderBy(x => x).Select(x => 1e3*x).ToArray(), Blue, 2);
Plot(new double[] { 1, N }, new[] { 1e3*worst, 1e3*worst }, Orange, style: "--");
Plot(new double[] { 1, N }, new[] { -1e3*worst, -1e3*worst }, Orange, style: "--");
XLabel("circuit, sorted"); YLabel("output error (mV)"); Title("The worst case is rarely reached");
ShowFigure();
```

```text
offset voltage          200.0 mV
bias current (no R3)     49.5 mV
offset current            4.9 mV
```

![Figure 2](lesson.cs_images/cell-007-1.png)

## Check

Formulas (1) and (2) against the solver.

```ndsharp
Check(Abs(a.NodeVoltages["o"] - (G*Vos + R2*(Ib + Ios/2) - G*1e-3*(Ib - Ios/2))) < 1e-4, "(1)");
Check(Abs(b.NodeVoltages["o"] - (G*Vos + R2*Ios)) < 1e-4, "(2)");
Check(Abs(e).Max() <= worst, "bound");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

From the offset voltage multiplied by the gain, and the input currents in the resistors: up to about a quarter of a volt, mostly from $V_{OS}$.

## Limits

- **Offsets drift with temperature**: trimming at one temperature is not enough.
- For better, use chopper or auto-zero amplifiers, or block DC with a capacitor.

## Exercises

1. $V_{OS}$ needed for under 10 mV of output error?
2. Bias error with FET inputs, $I_B = 10$ pA?
3. Gain error with $A = 10^5$ and $G = 100$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e6*10e-3/G:F0} uV");
Console.WriteLine($"2.  {1e6*R2*10e-12:F1} uV");
Console.WriteLine($"3.  {100*G/1e5:F1}%");
```

```text
1.  100 uV
2.  1.0 uV
3.  0.1%
```

## Summary

- $G V_{OS} + R_2 I_{OS}$ with a matched $R_3$.
- Make a budget before choosing the part.

**Next:** [chapter 10.7](../07-speed-limits/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
