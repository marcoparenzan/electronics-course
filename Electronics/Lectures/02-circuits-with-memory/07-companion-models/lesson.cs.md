# 2.7 Capacitors and inductors as companion models

**Question.** The simulator of chapter 1.8 solves circuits of resistors and sources. How do we teach it capacitors and inductors with almost no new code?

**You need:** [chapter 1.8](../../01-circuits-constant-in-time/08-modified-nodal-analysis/lesson.m.md) (modified nodal analysis) and [chapter 2.6](../06-integrating-in-time/lesson.m.md) (the trapezoidal rule). **You get:** simulator v2, which computes transients.

## The circuit

The test circuit is a series RLC with the step of chapter 2.5.

| Symbol | Meaning |
|---|---|
| $h$ | time step |
| $v_n,\ i_n$ | voltage and current of a part at step $n$ |
| $G_c,\ I_c$ | conductance and source that replace a capacitor |
| $R_c,\ E_c$ | resistance and source that replace an inductor |

```ndsharp
Schematic("The test circuit",
    "vsource 0,3 0,0 @left V",
    "resistor 0,3 2,3 R",
    "inductor 2,3 4,3 L",
    "capacitor 4,3 4,0 C",
    "wire 4,0 0,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

```ndsharp
Schematic("The companion of a capacitor",
    "resistor 0,3 0,0 @left G_c",
    "wire 0,3 2,3",
    "isource 2,0 2,3 I_c",
    "wire 2,0 0,0",
    "current 0,4 0,3 i");
```

![Figure 2](lesson.cs_images/cell-003-1.svg)

## Equations

### The capacitor at one step

Apply the trapezoidal rule to $i = C\,dv/dt$ between steps $n$ and $n+1$:

$$v_{n+1} - v_n = \frac{h}{2C}\,(i_n + i_{n+1})$$

Solve for the new current:

$$i_{n+1} = \underbrace{\frac{2C}{h}}_{G_c}\,v_{n+1} - \underbrace{\left(\frac{2C}{h}\,v_n + i_n\right)}_{I_c} \tag{1}$$

At step $n+1$ this is a **resistor in parallel with a current source**, and the source holds only old values: the memory of the capacitor. This is its **companion model**.

### The inductor

The same on $v = L\,di/dt$:

$$v_{n+1} = \underbrace{\frac{2L}{h}}_{R_c}\,i_{n+1} - \underbrace{\left(\frac{2L}{h}\,i_n + v_n\right)}_{E_c} \tag{2}$$

A resistor in series with a voltage source. We keep the current as an unknown, as for a voltage source, so the row reads $v_a - v_b - R_c\,i = -E_c$.

### The algorithm

1. Build the matrix **once**: the conductances of the resistors and of the capacitors, $-R_c$ in the rows of the inductors.
2. At each step fill the right side from the sources and from $I_c$, $E_c$.
3. Solve; compute the currents of the capacitors from (1); go on.

Nothing else is needed. The part of chapter 1.8 that stamps is unchanged.

### The start

Formulas (1) and (2) need $v_n$ **and** $i_n$, so before the first step we need both for every part, just after the sources have jumped. A capacitor still has its voltage (here zero) and an inductor its current (zero); the rest is not zero. In our test circuit the inductor carries no current, so it has all the 5 V across it at $0^+$. Forget this, and the whole simulation is slightly wrong.

A simple way to find the state at $0^+$: take **one backward Euler step a million times shorter** than the others, $h_0$. In so short a time capacitors and inductors have no time to change, and everything else takes its value. Backward Euler replaces a capacitor by $G = C/h_0$ with the source $G\,v_{old}$, and an inductor by $R = L/h_0$ with $E = R\,i_{old}$; here the old values are zero.

## Compute

### The simulator

The netlist is as in chapter 1.8, with two new letters. A source value written `step` jumps from 0 to that value at time 0.

```ndsharp
record Part(string Name, char Kind, string A, string B, double Value);
record Run(double[] T, List<string> Nodes, Dictionary<string, double[]> V);

Run Transient(string[] lines, double h, double tend)
{
    var parts = new List<Part>();
    var nodes = new List<string>();
    var kept = new List<string>();
    foreach (var line in lines)
    {
        var w = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var p = new Part(w[0], char.ToUpperInvariant(w[0][0]), w[1], w[2], double.Parse(w[3].Replace("u", "e-6")));
        parts.Add(p);
        foreach (var name in new[] { p.A, p.B })
            if (name != "0" && !nodes.Contains(name)) nodes.Add(name);
        if ("VL".Contains(p.Kind)) kept.Add(p.Name);
    }
    var nn = nodes.Count;
    var size = nn + kept.Count;
    var row = Enumerable.Range(0, nn).ToDictionary(i => nodes[i], i => i);
    row["0"] = size;                                            // the ground: last row and column
    var extra = Enumerable.Range(0, kept.Count).ToDictionary(i => kept[i], i => nn + i);

    void Conductance(double[,] M, Part p, double g)
    {
        int a = row[p.A], b = row[p.B];
        M[a, a] += g;
        M[b, b] += g;
        M[a, b] -= g;
        M[b, a] -= g;
    }

    double[,] WithoutGround(double[,] M)
    {
        var m = new double[size, size];
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                m[i, j] = M[i, j];
        return m;
    }

    var M = new double[size + 1, size + 1];                     // the matrix, built once
    foreach (var p in parts)
    {
        var x = p.Value;
        if (p.Kind == 'R') Conductance(M, p, 1 / x);
        else if (p.Kind == 'C') Conductance(M, p, 2 * x / h);   // (1)
        else
        {
            int j = extra[p.Name], a = row[p.A], b = row[p.B];
            M[a, j] += 1;
            M[b, j] -= 1;
            M[j, a] += 1;
            M[j, b] -= 1;
            if (p.Kind == 'L') M[j, j] = -2 * x / h;            // (2)
        }
    }
    var K = Inverse(WithoutGround(M));

    var h0 = h * 1e-6;                                          // one tiny backward Euler step
    var M0 = (double[,])M.Clone();
    var z = Zeros(size + 1);
    foreach (var p in parts)
    {
        var x = p.Value;
        if (p.Kind == 'C') Conductance(M0, p, x / h0 - 2 * x / h);
        if (p.Kind == 'L') M0[extra[p.Name], extra[p.Name]] = -x / h0;
        if (p.Kind == 'V') z[extra[p.Name]] = x;
    }
    var u0 = Solve(WithoutGround(M0), z[..size]).Append(0.0).ToArray();

    var N = (int)Round(tend / h);
    double[] v = Zeros(parts.Count), i = Zeros(parts.Count);    // state of every part at 0+
    for (int k = 0; k < parts.Count; k++)
    {
        var p = parts[k];
        var x = p.Value;
        v[k] = u0[row[p.A]] - u0[row[p.B]];
        i[k] = p.Kind == 'R' ? v[k] / x : p.Kind == 'C' ? x / h0 * v[k] : u0[extra[p.Name]];
    }
    var history = nodes.ToDictionary(name => name, name => Zeros(N + 1));
    foreach (var name in nodes) history[name][0] = u0[row[name]];
    for (int step = 1; step <= N; step++)
    {
        z = Zeros(size + 1);
        for (int k = 0; k < parts.Count; k++)
        {
            var p = parts[k];
            var x = p.Value;
            if (p.Kind == 'V') z[extra[p.Name]] = x;
            else if (p.Kind == 'C')
            {
                var source = 2 * x / h * v[k] + i[k];           // (1)
                z[row[p.A]] += source;
                z[row[p.B]] -= source;
            }
            else if (p.Kind == 'L') z[extra[p.Name]] = -(2 * x / h * i[k] + v[k]);      // (2)
        }
        var u = Multiply(K, z[..size]).Append(0.0).ToArray();
        for (int k = 0; k < parts.Count; k++)
        {
            var p = parts[k];
            var x = p.Value;
            var vnew = u[row[p.A]] - u[row[p.B]];
            if (p.Kind == 'R') i[k] = vnew / x;
            else if (p.Kind == 'C') i[k] = 2 * x / h * (vnew - v[k]) - i[k];            // (1)
            else i[k] = u[extra[p.Name]];
            v[k] = vnew;
        }
        foreach (var name in nodes) history[name][step] = u[row[name]];
    }
    return new Run(Arange(N + 1).Map(k => k * h), nodes, history);
}
```

```ndsharp
string[] circuit = { "V1 a 0 5", "R1 a b 0.3", "L1 b c 1e-6", "C1 c 0 10e-6" };
var r = Transient(circuit, 1e-7, 60e-6);
var vc = r.V["c"];

NewFigure();
Plot(r.T.Map(x => 1e6 * x), vc, Blue, 2);
Plot(new double[] { 0, 60 }, new double[] { 5, 5 }, Black, style: ":");
XLabel("time (us)"); YLabel("voltage on the capacitor (V)"); Title("Simulator v2: series RLC");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-007-1.png)

## Check

A step of 0.1 µs against a period of about 20 µs. Three tests.

**1. The formula** of chapter 2.5. **2. The library** `circuit_tran`, written separately from the same method: the two must agree closely: they differ only in how they find the state at $0^+$. **3. Order:** halving the step must divide the error by four.

```ndsharp
var w0 = 1 / Sqrt(1e-6 * 10e-6);
var z = 0.3 / 2 * Sqrt(10e-6 / 1e-6);
var wd = w0 * Sqrt(1 - z*z);

double[] Exact(double[] t) => t.Map(x => 5 * (1 - Exp(-z * w0 * x) * (Cos(wd * x) + z / Sqrt(1 - z*z) * Sin(wd * x))));

var lib = CircuitTran(new[] { "V1 a 0 step(0,5,0)", "R1 a b 0.3", "L1 b c 1u", "C1 c 0 10u" }, 1e-7, 60e-6);
var other = lib.NodeVoltages["c"];
var difference = Abs(vc.Map(other, (a, b) => a - b)).Max();
Console.WriteLine($"difference from the library: {difference:0.0e+00} V");
Check(difference < 1e-5, "our simulator and the library differ");

var err = new[] { 2e-7, 1e-7, 5e-8 }.Map(step =>
{
    var run = Transient(circuit, step, 60e-6);
    return Abs(run.V["c"].Map(Exact(run.T), (a, b) => a - b)).Max();
});
Console.WriteLine("err = " + Show(err, "G8"));
double[] ratios = { err[0] / err[1], err[1] / err[2] };
Console.WriteLine("ratios = " + Show(ratios, "F8"));
Check(Abs(ratios.Map(q => q - 4)).Max() < 0.3, "order two");
Console.WriteLine("all checks passed");
```

```text
difference from the library: 8.9e-08 V
err = [0.0011468297 0.00028664406 7.1637756E-05]
ratios = [4.00088431 4.00129864]
all checks passed
```

### Answer

Replace each capacitor and inductor by a resistor and a source that depend on the step and on the past. The resistor goes in the matrix, the source on the right side. Fifty lines, and the simulator follows the ringing circuit to within a millivolt.

### A circuit we could not solve by hand

Three RC sections in a row, the start of a filter, excited by a step. The library takes `pulse` and `sin` sources as well.

```ndsharp
var ladder = CircuitTran(new[] { "V1 in 0 pulse(0,5,0,5m,10m)", "R1 in a 1k", "C1 a 0 100n", "R2 a b 10k", "C2 b 0 100n",
                                 "R3 b c 100k", "C3 c 0 100n" }, 20e-6, 30e-3);
string[] colors = { "#999999", Blue, Orange, Black };
string[] nodeNames = { "in", "a", "b", "c" };
string[] labels = { "input", "after 1st", "after 2nd", "after 3rd" };
NewFigure();
for (int k = 0; k < 4; k++)
    Plot(ladder.Time.Map(x => 1000 * x), ladder.NodeVoltages[nodeNames[k]], colors[k], label: labels[k]);
Legend();
XLabel("time (ms)"); YLabel("voltage (V)"); Title("A square wave through three RC sections");
ShowFigure();
```

![Figure 4](lesson.cs_images/cell-011-1.png)

Each section slows the signal down more. Which frequencies survive is the subject of part 4.

## Limits

- **The matrix depends on the step.** Changing it means factoring again.
- **Only linear parts.** Diodes need an iteration at every step (chapter 5.3).
- **The trapezoidal rule rings on jumps** (chapter 2.6). The library offers `'euler'` for comparison.
- **Sources jump between samples**: the edge of a pulse is placed on the grid of the step.

## Exercises

1. Compute $G_c$ for 1 µF with a step of 1 µs.
2. Simulate an RL circuit, 5 V, 100 Ω, 10 mH, and compare the current at 100 µs with the formula of chapter 2.4. Use the library.
3. Add a second capacitor in parallel with the first in the test circuit and check that the ringing slows down.

### Solutions

```ndsharp
Console.WriteLine($"1.  {2*1e-6/1e-6:G6} S");
var s = CircuitTran(new[] { "V1 a 0 step(0,5,0)", "R1 a b 100", "L1 b 0 10m" }, 1e-6, 100e-6);
Console.WriteLine($"2.  {1000*s.Currents["L1"][^1]:F4} mA, formula {1000*0.05*(1 - Exp(-1)):F4} mA");
var two = Transient(circuit.Append("C2 c 0 10e-6").ToArray(), 1e-7, 60e-6);
var v2 = two.V["c"];
int first = ArgMax(vc), second = ArgMax(v2);
Console.WriteLine($"3.  first peak at {1e6*two.T[second]:F1} us instead of {1e6*r.T[first]:F1} us");
```

```text
1.  2 S
2.  31.6062 mA, formula 31.6060 mA
3.  first peak at 18.9 us instead of 11.3 us
```

## Summary

- One trapezoidal step turns C into a conductance with a current source, and L into a resistance with a voltage source.
- The matrix is built once; only the right side changes.
- The suite's `circuit_tran` does the same and gives the same numbers.

**End of part 2.** Part 3 treats sine waves, where all of this becomes algebra with complex numbers.

**Further reading** (not consulted while writing this lesson). Companion models are the method of the SPICE family of simulators; the derivation and code are written for this lesson.
