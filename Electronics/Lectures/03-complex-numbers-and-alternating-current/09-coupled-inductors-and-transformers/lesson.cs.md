# 3.9 Coupled inductors and transformers

**Question.** An amplifier with 100 Ω output must drive a loudspeaker of 8 Ω. Can a transformer give the loudspeaker all the power the amplifier can give?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) and [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md) (maximum power). **You get:** mutual inductance, turns ratio, reflected impedance and leakage.

## The circuit

| Symbol | Meaning |
|---|---|
| $L_1, L_2$ | primary and secondary inductance |
| $M$ | mutual inductance |
| $k = M/\sqrt{L_1 L_2}$ | coupling, from 0 to 1 |
| $n = N_1/N_2$ | turns ratio |

```ndsharp
Schematic("A transformer between source and load",
    "acsource 0,3 0,0 @left V",
    "resistor 0,3 2,3 R_s",
    "inductor 2,3 2,0 @left L_1",
    "inductor 3.5,3 3.5,0 L_2",
    "resistor 6,3 6,0 R_L",
    "wire 3.5,3 6,3",
    "wire 0,0 2,0",
    "wire 3.5,0 6,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Two coils that share flux

The flux of each coil passes in part through the other. Each voltage depends on **both** currents:

$$\begin{aligned} V_1 &= j\omega L_1 I_1 + j\omega M I_2 \\ V_2 &= j\omega M I_1 + j\omega L_2 I_2 \end{aligned} \tag{1}$$

with $M = k\sqrt{L_1 L_2}$. Currents enter both coils at the dotted ends.

### The ideal transformer

With $k = 1$ all flux is shared: the voltage per turn is the same, $V_1/V_2 = N_1/N_2 = n$, and $L_1/L_2 = n^2$. If also $L_1$ is very large, the currents are in the ratio $1/n$.

### Reflected impedance

With load $Z_L$ on the secondary, $V_2 = -I_2 Z_L$. Eliminate $I_2$ from (1):

$$Z_{in} = \frac{V_1}{I_1} = j\omega L_1 + \frac{\omega^2 M^2}{j\omega L_2 + Z_L} \tag{2}$$

For an ideal transformer this becomes $Z_{in} \approx n^2 Z_L$: **a transformer multiplies impedances by the square of the turns ratio**.

### Matching

Maximum power (chapter 1.5) needs $n^2 R_L = R_s$:

$$n = \sqrt{R_s/R_L} \tag{3}$$

The part of the flux that is not shared, the **leakage**, acts as a series inductance $(1-k^2)L_1$ and cuts high frequencies. The finite $L_1$ cuts low ones.

## Compute

```ndsharp
double Rs = 100, RL = 8;
var n = Sqrt(Rs / RL);                      // (3)
double L1 = 0.2, k = 0.999;                 // an audio transformer
var L2 = L1 / (n*n);
var M = k * Sqrt(L1 * L2);
var leak = (1 - k*k) * L1;                  // H, leakage seen from the primary
Console.WriteLine($"n = {n:G5}, leakage = {leak:G5} H");
```

```text
n = 3.5355, leakage = 0.0003998 H
```

```ndsharp
var j = Complex.ImaginaryOne;

Complex[,] MutualMatrix(double w, double L1, double L2, double M, double Rs, double RL)      // (1) with source and load
    => ComplexMatrix([Rs + j * w * L1, j * w * M], [j * w * M, RL + j * w * L2]);

(double[] p, Complex[] Zin) Transfer(double[] f, double V)
{
    var p = Zeros(f.Length);
    var Zin = new Complex[f.Length];
    for (int q = 0; q < f.Length; q++)
    {
        var i = Solve(MutualMatrix(2 * PI * f[q], L1, L2, M, Rs, RL), new Complex[] { V, 0 });
        p[q] = RL * Pow(i[1].Magnitude, 2) / 2;                     // peak phasors
        Zin[q] = V / i[0] - Rs;
    }
    return (p, Zin);
}

double V = 1;
var f = Logspace(1, 6, 301);
var (p, Zin) = Transfer(f, V);
var pmax = V*V / (8 * Rs);
```

```ndsharp
var direct = RL / Pow(Rs + RL, 2) * V*V / 2;
var at1k = Transfer(new double[] { 1000 }, V).p[0];
Console.WriteLine($"available {1000*pmax:F2} mW, without transformer {1000*direct:F2} mW, with it at 1 kHz {1000*at1k:F2} mW");

NewFigure();
Semilogx(f, p.Map(x => x / pmax), Blue, 2, label: "through the transformer");
Semilogx(new[] { 10, 1e6 }, new[] { direct / pmax, direct / pmax }, Orange, 2, label: "direct connection");
Legend("lower center");
XLabel("frequency (Hz)"); YLabel("power, relative to the maximum"); Title("Matching 100 ohm to 8 ohm");
ShowFigure();
```

```text
available 1.25 mW, without transformer 0.34 mW, with it at 1 kHz 1.25 mW
```

![Figure 2](lesson.cs_images/cell-007-1.png)

The transformer is good over a band: at low frequency $j\omega L_1$ shorts the source, at high frequency the leakage blocks it.

## Check

**First:** formula (2) against the matrix. **Second:** the reflected impedance near $n^2 R_L$ in the middle band. **Third:** conservation: the source power splits between the resistors.

```ndsharp
var w = f.Map(x => 2 * PI * x);
var formula = w.Map(x => j * x * L1 + Pow(x * M, 2) / (j * x * L2 + RL));
Check(Zin.Map(formula, (a, b) => (a - b).Magnitude / b.Magnitude).Max() < 1e-10, "(2)");
var at = ArgMin(f.Map(x => Abs(x - 3000)));
Check(Abs(Zin[at].Real - n*n * RL) / (n*n * RL) < 0.01, "reflected impedance");
var i = Solve(MutualMatrix(w[at], L1, L2, M, Rs, RL), new Complex[] { V, 0 });
var given = (V * Complex.Conjugate(i[0])).Real / 2;
var used = (Rs * Pow(i[0].Magnitude, 2) + RL * Pow(i[1].Magnitude, 2)) / 2;
Check(Abs(given - used) < 1e-12, "energy");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes, over a band: with $n$ = 3.54, the loudspeaker sees the maximum, 1.25 mW for 1 V, against 0.34 mW when connected directly. A real transformer also loses some power in its wire and core.

## Limits

- **The core saturates** if the flux is too large: a low note or a DC current distorts.
- **Winding resistance and core losses** are left out here.
- **Capacitance between windings** adds a resonance at high frequency.
- **A transformer does not pass DC**, and isolates input from output, which a resistor cannot.

## Exercises

1. 230 V to 12 V: what turns ratio?
2. A 4 Ω load behind $n$ = 10 looks like what?
3. With $k$ = 0.99 and $L_1$ = 1 H, how large is the leakage?

### Solutions

```ndsharp
Console.WriteLine($"1.  n = {230.0/12:F2}");
Console.WriteLine($"2.  {100*4:G6} ohm");
Console.WriteLine($"3.  {1000*(1 - 0.99*0.99):F1} mH");
```

```text
1.  n = 19.17
2.  400 ohm
3.  19.9 mH
```

## Summary

- Coupled coils: $V = j\omega [L]\,I$ with mutual term $M$.
- Ideal: voltages scale by $n$, impedances by $n^2$.
- Leakage and finite inductance limit the band.

**Next:** [chapter 3.10](../10-fourier/lesson.m.md) takes any periodic signal apart into sines.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 3, for the subject. The transformer values are made up for this lesson.
