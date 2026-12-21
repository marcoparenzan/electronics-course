# 3.4 AC analysis

**Question.** A loudspeaker box has a woofer for low notes and a tweeter for high ones. A network of a coil and a capacitor sends each to the right place. At which frequency do they share equally?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) (impedance) and [chapter 1.7](../../01-circuits-constant-in-time/07-nodal-analysis/lesson.m.md) (nodal analysis). **You get:** simulator v3, which computes a circuit at every frequency.

## The circuit

A first-order crossover. The loudspeakers are taken as 8 Ω resistors, which they are only roughly.

| Symbol | Meaning | Value |
|---|---|---|
| $L$ | coil in series with the woofer | 1 mH |
| $C$ | capacitor in series with the tweeter | 15.6 µF |
| $R$ | each loudspeaker | 8 Ω |

```ndsharp
Schematic("A two-way crossover",
    "acsource 0,3 0,0 @left V",
    "wire 0,3 3,3",
    "inductor 3,3 6,3 L",
    "resistor 6,3 6,0 woofer",
    "capacitor 3,3 3,1.5 @left C",
    "resistor 3,1.5 3,0 @left tweeter",
    "wire 6,0 0,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### The complex system

For each frequency the nodal equations of chapter 1.7 are written with admittances:

$$Y_R = \frac1R, \qquad Y_C = j\omega C, \qquad Y_L = \frac{1}{j\omega L}$$

A branch of admittance $Y$ stamps the four numbers $\pm Y$. A voltage source adds its current as an unknown, as in chapter 1.8. The result is $\mathbf{M}(\omega)\,\mathbf{u} = \mathbf{z}$, a complex linear system to be solved once per frequency.

### The inductor as an unknown current

$Y_L$ is infinite at $\omega = 0$. As in the transient, keep the inductor's current as an unknown: the row reads $v_a - v_b - j\omega L\,i = 0$. It works also at DC.

### The crossover by hand

Each path is a divider. For the woofer and tweeter:

$$H_w = \frac{R}{R + j\omega L} = \frac{1}{1 + j\omega L/R}, \qquad H_t = \frac{R}{R + 1/(j\omega C)} = \frac{j\omega RC}{1 + j\omega RC} \tag{1}$$

The two powers are equal when $\lvert H_w\rvert = \lvert H_t\rvert$. With $\omega_L = R/L$ and $\omega_C = 1/(RC)$, choose $\omega_L = \omega_C = \omega_x$. Then

$$\lvert H_w\rvert^2 = \lvert H_t\rvert^2 = \tfrac12 \quad\text{at}\quad \omega = \omega_x = \frac{R}{L} = \frac{1}{RC} \tag{2}$$

and $C = L/R^2$.

## Compute

### The simulator

The same parts as in chapter 1.8, with `C` and `L`; the output is a matrix of node voltages, one column per frequency.

```ndsharp
var j = Complex.ImaginaryOne;
record AcResult(double[] F, List<string> Nodes, Dictionary<string, Complex[]> V);

AcResult AcSolve(string[] lines, params double[] f)
{
    var parts = new List<(string name, char kind, string a, string b, double value)>();
    var nodes = new List<string>();
    var kept = new List<string>();
    foreach (var line in lines)
    {
        var s = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var p = (name: s[0], kind: char.ToUpperInvariant(s[0][0]), a: s[1], b: s[2], value: double.Parse(s[3]));
        parts.Add(p);
        foreach (var name in new[] { p.a, p.b })
            if (name != "0" && !nodes.Contains(name)) nodes.Add(name);
        if ("VL".Contains(p.kind)) kept.Add(p.name);
    }
    var nn = nodes.Count;
    var size = nn + kept.Count;
    var row = Enumerable.Range(0, nn).ToDictionary(i => nodes[i], i => i);
    row["0"] = size;
    var extra = Enumerable.Range(0, kept.Count).ToDictionary(i => kept[i], i => nn + i);
    var result = nodes.ToDictionary(name => name, name => new Complex[f.Length]);
    for (int q = 0; q < f.Length; q++)
    {
        var w = 2 * PI * f[q];
        var M = new Complex[size + 1, size + 1];
        var z = new Complex[size + 1];
        foreach (var p in parts)
        {
            int a = row[p.a], b = row[p.b];
            var x = p.value;
            if ("RC".Contains(p.kind))
            {
                var y = p.kind == 'R' ? 1 / x : j * w * x;
                M[a, a] += y;
                M[b, b] += y;
                M[a, b] -= y;
                M[b, a] -= y;
            }
            else
            {
                var k = extra[p.name];
                M[a, k] += 1;
                M[b, k] -= 1;
                M[k, a] += 1;
                M[k, b] -= 1;
                if (p.kind == 'L') M[k, k] = -j * w * x;
                else z[k] = x;
            }
        }
        var reduced = new Complex[size, size];
        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
                reduced[r, c] = M[r, c];
        var u = Solve(reduced, z[..size]);
        foreach (var name in nodes) result[name][q] = u[row[name]];
    }
    return new AcResult(f, nodes, result);
}
```

```ndsharp
double R = 8, L = 1e-3;
var C = L / (R * R);
var fx = R / (2 * PI * L);                      // (2), Hz
Console.WriteLine($"C = {C:G5} F, fx = {fx:G5} Hz");
string[] box = { "V1 in 0 1", "L1 in w 1e-3", "Rw w 0 8", $"C1 in t {C:G10}", "Rt t 0 8" };
var f = Logspace(Log10(20), Log10(20000), 301);
var res = AcSolve(box, f);
var woofer = res.V["w"];
var tweeter = res.V["t"];
```

```text
C = 1.5625E-05 F, fx = 1273.2 Hz
```

```ndsharp
NewFigure(6.2, 5.6);
Subplot(2, 1, 1);
Semilogx(f, Abs(woofer), Blue, 2, label: "woofer");
Semilogx(f, Abs(tweeter), Orange, 2, label: "tweeter");
Semilogx(new[] { fx, fx }, new double[] { 0, 1 }, Black, style: ":");
Legend(); YLabel("amplitude (V)"); Title("The crossover, 1 V in");
Subplot(2, 1, 2);
Semilogx(f, Degrees(Angle(woofer)), Blue, 2);
Semilogx(f, Degrees(Angle(tweeter)), Orange, 2);
YLabel("phase (degrees)"); XLabel("frequency (Hz)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

## Check

**First:** formulas (1). **Second:** the library `circuit_ac`. **Third:** the two halves split the power of the input evenly at $f_x$.

```ndsharp
var Hw = f.Map(x => 1 / (1 + j * 2 * PI * x * L / R));
var Ht = f.Map(x => j * 2 * PI * x * R * C / (1 + j * 2 * PI * x * R * C));
Check(Abs(woofer.Map(Hw, (a, b) => a - b)).Max() < 1e-12 && Abs(tweeter.Map(Ht, (a, b) => a - b)).Max() < 1e-12, "formulas");

var lib = CircuitAc(new[] { "V1 in 0 1", "L1 in w 1m", "R1 w 0 8", $"C1 in t {C:G10}", "R2 t 0 8" }, f);
Check(Abs(lib.NodeVoltages["w"].Map(woofer, (a, b) => a - b)).Max() < 1e-12, "library");

var atx = AcSolve(box, fx);
double aw = atx.V["w"][0].Magnitude, at = atx.V["t"][0].Magnitude;
Check(Abs(aw - 1 / Sqrt(2)) < 1e-9 && Abs(at - 1 / Sqrt(2)) < 1e-9, "half power");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

At 1273 Hz, where each loudspeaker gets half of the power. Below it the woofer dominates, above it the tweeter.

Note a pleasant accident of this network: the two voltages add back to the input, $H_w + H_t = 1$, although 90 degrees apart at the crossover.

## Limits

- **A loudspeaker is not a resistor**: its impedance changes with frequency (chapter 14.5).
- **One coil and one capacitor give a gentle slope**; steeper ones use more parts (chapter 11.2).
- **A solver for one frequency at a time** is simple and exact; only linear circuits (chapter 5.3 does otherwise).

## Exercises

1. Which $L$ and $C$ put the crossover at 3 kHz with 8 Ω?
2. Verify that $H_w + H_t = 1$ at 500 Hz.
3. What is the input impedance of the box at the crossover?

### Solutions

```ndsharp
Console.WriteLine($"1.  L = {1000*8/(2*PI*3000):F3} mH, C = {1e6/(2*PI*3000*8):F2} uF");
var q = AcSolve(box, 500);
Console.WriteLine($"2.  |Hw + Ht - 1| = {(q.V["w"][0] + q.V["t"][0] - 1).Magnitude:0.0e+00}");
var s = j * 2 * PI * fx;
var Zin = 1 / (1 / (8 + s * L) + 1 / (8 + 1 / (s * C)));
Console.WriteLine($"3.  {Zin.Magnitude:F2} ohm at {Zin.Phase*180/PI:F1} degrees: the same resistance at all frequencies");
```

```text
1.  L = 0.424 mH, C = 6.63 uF
2.  |Hw + Ht - 1| = 0.0e+00
3.  8.00 ohm at 0.0 degrees: the same resistance at all frequencies
```

## Summary

- AC analysis is nodal analysis with complex admittances, once per frequency.
- A crossover splits the spectrum between two dividers.
- The library's `circuit_ac` does the same.

**Next:** [chapter 3.5](../05-power-in-ac/lesson.m.md) counts the energy, when voltage and current are not in step.

**Further reading** (not consulted while writing this lesson). The method is that of the SPICE family of simulators. The loudspeaker values are round numbers chosen for this lesson.
