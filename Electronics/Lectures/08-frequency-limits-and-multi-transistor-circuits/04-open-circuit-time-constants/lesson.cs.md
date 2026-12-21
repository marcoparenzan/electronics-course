# 8.4 Open-circuit time constants

**Question.** Can we estimate the bandwidth of a circuit with several capacitors without computing its poles?

**You need:** [chapter 8.3](../03-the-miller-effect/lesson.m.md) and [chapter 4.10](../../04-poles-zeros-and-frequency-response/10-poles-of-a-circuit-from-its-matrix/lesson.m.md). **You get:** a method that also tells which capacitor to attack.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_\pi, C_\mu, C_L$ | capacitors | 60, 4, 20 pF |
| $R_{k}^{0}$ | resistance seen by $C_k$, others open | |

```ndsharp
Schematic("Input off: what resistance does each capacitor see?",
    "resistor 0,3 0,0 @left R_s",
    "capacitor 2,3 2,0 C_{pi}",
    "capacitor 2,3 5,3 C_{mu}",
    "icontrolled 5,3 5,0 g_m v",
    "capacitor 7,3 7,0 C_L",
    "resistor 9,3 9,0 R_L",
    "wire 0,3 2,3",
    "wire 5,3 9,3",
    "wire 0,0 9,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Turn the input off. For each capacitor, open all the others and find the resistance $R_k^0$ across it. Then

$$f_H \approx \frac{1}{2\pi \sum_k R_k^0 C_k} \tag{1}$$

The sum is **exactly** the coefficient of $s$ in the denominator, $a_1 = \sum 1/(-p_k)$. So (1) is pessimistic but never far when one pole dominates, and the largest term points to the culprit. For $C_\mu$:

$$R_\mu^0 = R_s' + R_L + g_m R_s' R_L \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double gm = 40e-3, rpi = 3750, Rs = 600, RL = 4.7e3;
double[] C = { 60e-12, 4e-12, 20e-12 };
var Rp = 1 / (1/Rs + 1/rpi);
string[] names = { "C_pi", "C_mu", "C_L" };
string[] baseNet = { $"R1 b 0 {Rp:G9}", "G1 c 0 b 0 40m", "R3 c 0 4.7k" };
var ports = new[] { ("b", "0"), ("b", "c"), ("c", "0") };
var R0 = Zeros(3);
for (int k = 0; k < 3; k++)
{
    var (p1, n1) = ports[k];
    var d = CircuitDc(baseNet.Append($"I1 {n1} {p1} 1").ToArray());
    double V(string node) => node == "0" ? 0.0 : d.NodeVoltages[node];          // ground is 0
    R0[k] = V(p1) - V(n1);
    Console.WriteLine($"{names[k],-5} sees {Abs(R0[k]),8:F0} ohm;  time constant {1e9*Abs(R0[k])*C[k],6:F1} ns");
}
R0 = Abs(R0);
var sumRC = R0.Map(C, (r, c) => r*c).Sum();
var fH = 1 / (2*PI*sumRC);
Console.WriteLine($"fH = {fH:0.0000e+00}");
```

```text
C_pi  sees      517 ohm;  time constant   31.0 ns
C_mu  sees   102459 ohm;  time constant  409.8 ns
C_L   sees     4700 ohm;  time constant   94.0 ns
fH = 2.9756e+05
```

### Against the exact poles

The method of chapter 4.10 with the matrices of this circuit.

```ndsharp
var G = Matrix([1/Rp, 0], [gm, 1/RL]);
var Cm = Matrix([C[0] + C[1], -C[1]], [-C[1], C[1] + C[2]]);
var p = Real(Eigenvalues(Multiply(Inverse(Cm), G))).OrderBy(x => x).ToArray();      // minus the poles, rad/s
Console.WriteLine($"poles at -{p[0]/(2*PI*1e3):F0} kHz and -{p[1]/(2*PI*1e6):F0} MHz");
var a1 = p.Sum(x => 1/x);
var f = Logspace(3, 8, 3000);
var ac = CircuitAc(new[] { "V1 s 0 ac(1,0)", "R1 s b 600", "R2 b 0 3750", "C1 b 0 60p", "C2 b c 4p", "G1 c 0 b 0 40m", "R3 c 0 4.7k", "C3 c 0 20p" }, f);
var M = Abs(ac.NodeVoltages["c"]);
var trueFH = f[Find(M, x => x < M[0]/Sqrt(2))[0]];
Console.WriteLine($"true_fH = {trueFH:0.0000e+00}");
```

```text
poles at -302 kHz and -23 MHz
true_fH = 3.0257e+05
```

```ndsharp
NewFigure();
Bar(new double[] { 1, 2, 3 }, R0.Map(C, (r, c) => 1e9*r*c));
YLabel("time constant (ns)"); Title("1: C_pi, 2: C_mu, 3: C_L");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-009-1.png)

## Check

The sum of time constants equals $a_1$ from the poles; (2); and the estimate is close to the true corner.

```ndsharp
Check(Abs(a1/sumRC - 1) < 1e-9, "a1");
Check(Abs(R0[1] - (Rp + RL + gm*Rp*RL)) < 1e-6*R0[1], "(2)");
Check(fH <= trueFH && fH > 0.85*trueFH, "(1)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes, within a few per cent here, and the bars show that $C_\mu$ is responsible for most of the limit.

## Limits

- **It fails with complex poles** or when zeros are near.
- **Coupling capacitors** are treated as shorts here (they belong to the low end).

## Exercises

1. $f_H$ if $C_L = 0$?
2. Effect of halving $R_L$ on the $C_\mu$ term?
3. Gain times bandwidth here?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1/(2*PI*(R0[0]*C[0] + R0[1]*C[1]))/1e3:F0} kHz");
Console.WriteLine($"2.  from {1e9*R0[1]*C[1]:F0} to {1e9*C[1]*(Rp + RL/2 + gm*Rp*RL/2):F0} ns");
Console.WriteLine($"3.  {M[0]*trueFH/1e6:F0} MHz");
```

```text
1.  361 kHz
2.  from 410 to 206 ns
3.  49 MHz
```

## Summary

- $1/2\pi\sum R^0C$ estimates the bandwidth.
- The biggest term is the one to reduce.

**Next:** [chapter 8.5](../05-multistage-amplifiers/lesson.m.md) puts stages in series.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
