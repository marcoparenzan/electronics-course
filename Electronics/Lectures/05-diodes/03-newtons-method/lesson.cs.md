# 5.3 Newton's method

**Question.** The nodal equations of chapter 1.8 were linear. With diodes they are not. How does a simulator solve them, and why does it sometimes fail?

**You need:** [chapter 5.2](../02-the-diode-equation-and-the-load-line/lesson.m.md) and [chapter 1.8](../../01-circuits-constant-in-time/08-modified-nodal-analysis/lesson.m.md). **You get:** Newton's method, the companion model of a diode, voltage limiting, and **simulator v4**.

## The circuit

| Symbol | Meaning |
|---|---|
| $v_k$ | voltage guess at iteration $k$ |
| $g_k, I_k$ | companion conductance and source |

```ndsharp
Schematic("Two diodes, two resistors",
    "vsource 0,3 0,0 @left V",
    "resistor 0,3 3,3 R_1",
    "diode 3,3 3,0 D_1",
    "resistor 3,3 6,3 R_2",
    "diode 6,3 6,0 D_2",
    "wire 0,0 6,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Newton

To solve $f(v) = 0$, replace $f$ near the guess $v_k$ by its tangent and solve that:

$$v_{k+1} = v_k - \frac{f(v_k)}{f'(v_k)} \tag{1}$$

Close to the solution the number of correct digits **doubles** at each step.

### For a circuit: the companion model

The tangent of the diode law at $v_k$ is a straight line

$$i \approx g_k v + I_k, \qquad g_k = \frac{I_S}{V_t}e^{v_k/V_t}, \qquad I_k = i(v_k) - g_k v_k \tag{2}$$

that is, a **conductance with a current source**. Stamp them into the matrix, solve the linear circuit, take the new voltages, repeat. Newton's method on a circuit is a sequence of ordinary nodal analyses.

### Why it fails

The exponential is very asymmetric. From $v = 0$ the tangent is nearly flat, so the first step jumps to almost the whole supply voltage, where the current is astronomically large. Coming back takes about $V_t$ per step.

### Limiting

Simulators do not trust a large step upwards: above the knee they move along the logarithm instead,

$$v_{new} = v_k + V_t\ln\!\left(1 + \frac{v_{wanted}-v_k}{V_t}\right) \tag{3}$$

## Compute

First one diode, with and without (3).

```ndsharp
double V = 5, R = 1e3, Is = 1e-14;
var Vt = 8.617333262e-5 * 300;

double F(double v) => Is * (Exp(v / Vt) - 1) - (V - v) / R;

double Df(double v) => Is / Vt * Exp(v / Vt) + 1 / R;

var critical = Vt * Log(Vt / (Sqrt(2) * Is));

double Limit(double wanted, double old, double Vt, double critical)
{
    if (wanted > critical && Abs(wanted - old) > 2 * Vt)
    {
        if (old > 0) return old + Vt * Log(Max(1 + (wanted - old) / Vt, 1e-9));
        return Vt * Log(wanted / Vt);
    }
    return wanted;
}

double v = 0.0;
var plain = new List<double>();
for (int k = 0; k < 300; k++)
{
    var step = F(v) / Df(v);
    v = v - step;
    plain.Add(v);
    if (Abs(step) < 1e-9) break;
}
v = 0.0;
var limited = new List<double>();
for (int k = 0; k < 300; k++)
{
    var next = Limit(v - F(v) / Df(v), v, Vt, critical);
    var step = next - v;
    v = next;
    limited.Add(v);
    if (Abs(step) < 1e-9) break;
}
Console.WriteLine($"plain Newton: {plain.Count} iterations;  with limiting: {limited.Count}");
```

```text
plain Newton: 173 iterations;  with limiting: 12
```

```ndsharp
NewFigure();
Plot(Arange(1, plain.Count + 1), plain.ToArray(), Orange, 2, label: "plain");
Plot(Arange(1, limited.Count + 1), limited.ToArray(), Blue, 2, "o-", "limited");
Legend("upper right"); XLabel("iteration"); YLabel("diode voltage (V)"); Title("The same equation, two behaviours");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

### Simulator v4

Unknowns: node voltages and source currents. `G` and `b` hold the linear parts; each row of `D` is a diode, anode and cathode node (0 is ground).

```ndsharp
(double[] u, double[] history) Newton4(double[,] G, double[] b, (int anode, int cathode)[] D, double Is, double Vt)
{
    var critical = Vt * Log(Vt / (Sqrt(2) * Is));
    var u = Zeros(b.Length);
    var vd = Zeros(D.Length);
    var history = new List<double>();
    for (int it = 0; it < 100; it++)
    {
        var M = (double[,])G.Clone();
        var r = (double[])b.Clone();
        for (int k = 0; k < D.Length; k++)                      // stamp the companions (2)
        {
            var g = Is / Vt * Exp(vd[k] / Vt);
            var I = Is * (Exp(vd[k] / Vt) - 1) - g * vd[k];
            var e = Zeros(b.Length);
            if (D[k].anode > 0) e[D[k].anode - 1] = 1;
            if (D[k].cathode > 0) e[D[k].cathode - 1] = -1;
            for (int a = 0; a < b.Length; a++)
            {
                for (int c = 0; c < b.Length; c++) M[a, c] += g * e[a] * e[c];
                r[a] -= I * e[a];
            }
        }
        var next = Solve(M, r);
        var before = (double[])vd.Clone();
        for (int k = 0; k < D.Length; k++)
        {
            var a = D[k].anode > 0 ? next[D[k].anode - 1] : 0.0;
            var c = D[k].cathode > 0 ? next[D[k].cathode - 1] : 0.0;
            vd[k] = Limit(a - c, vd[k], Vt, critical);
        }
        history.Add(Norm(Concat(next.Map(u, (a, c) => a - c), vd.Map(before, (a, c) => a - c))));
        u = next;
        if (history[^1] < 1e-9) return (u, history.ToArray());
    }
    throw new InvalidOperationException("newton4 does not converge");
}

// nodes: 1 = supply, 2 = first diode, 3 = second diode; 4th unknown = source current
double g1 = 1 / 1e3, g2 = 1.0 / 470;
var G = Matrix([g1, -g1, 0, 1],
               [-g1, g1 + g2, -g2, 0],
               [0, -g2, g2, 0],
               [1, 0, 0, 0]);
double[] b = { 0, 0, 0, 5 };
var (u, history) = Newton4(G, b, new[] { (2, 0), (3, 0) }, Is, Vt);
Console.WriteLine($"nodes: {u[1]:F5} V, {u[2]:F5} V after {history.Length} iterations");
```

```text
nodes: 0.69148 V, 0.60961 V after 12 iterations
```

```ndsharp
var shown = history.Where(h => h > 0).ToArray();
NewFigure();
Semilogy(Arange(1, shown.Length + 1), shown, Blue, 2, "o-");
XLabel("iteration"); YLabel("size of the step"); Title("Quadratic convergence at the end");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-009-1.png)

## Check

The library solver must agree; and Kirchhoff's current law must hold at the middle node with the exact diode law.

```ndsharp
var r = CircuitDc("V1 a 0 5", "R1 a x 1k", "D1 x 0", "R2 x y 470", "D2 y 0");
Check(Abs(r.NodeVoltages["x"] - u[1]) < 1e-6, "node x");
Check(Abs(r.NodeVoltages["y"] - u[2]) < 1e-6, "node y");
var kcl = (5 - u[1]) * g1 - Is * (Exp(u[1] / Vt) - 1) - (u[1] - u[2]) * g2;
Check(Abs(kcl) < 1e-9, "KCL");
Check(Abs(plain[^1] - limited[^1]) < 1e-9, "same root");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

By a sequence of linear circuits. It fails, or crawls, when a tangent step lands far up the exponential; limiting the step, and if necessary raising the sources gradually, cures most cases.

## Limits

- **Newton needs a reasonable start**; some circuits have several solutions (chapter 12.4).
- **A circuit node held only by reverse-biased diodes** is badly determined; simulators add a tiny conductance.
- **Discontinuous models** (ideal switches) defeat the method and need other techniques (chapter 15.7).

## Exercises

1. Newton for $x^2 = 2$ from $x = 1$: the first three guesses.
2. The companion model of our diode at 0.6 V.
3. Solve a diode in series with a second diode and 1 kΩ on 5 V with `circuit_dc`.

### Solutions

```ndsharp
double x = 1;
for (int k = 0; k < 3; k++)
{
    x = x - (x*x - 2) / (2 * x);
    Console.WriteLine($"1.  {x:F8}");
}
var g06 = Is / Vt * Exp(0.6 / Vt);
Console.WriteLine($"2.  g = {1000*g06:F4} mS, source {1000*(Is*(Exp(0.6/Vt)-1) - g06*0.6):F4} mA");
r = CircuitDc("V1 a 0 5", "R1 a b 1k", "D1 b c", "D2 c 0");
Console.WriteLine($"3.  {1000*r.Parts["D1"].Current:F3} mA");
```

```text
1.  1.50000000
1.  1.41666667
1.  1.41421569
2.  g = 4.6458 mS, source -2.6674 mA
3.  3.624 mA
```

## Summary

- Newton: solve the tangent, repeat.
- A diode becomes a conductance plus a source at each step.
- Limit the voltage steps.

**Next:** [chapter 5.4](../04-rectifiers/lesson.m.md) puts diodes to work on alternating current.

**Further reading** (not consulted while writing this lesson). Texts on the numerical methods of circuit simulation, for instance on SPICE.
