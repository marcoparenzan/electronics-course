# 6.9 Transistors in the simulator

**Question.** What must we add to the Newton solver of chapter 5.3 for a transistor?

**You need:** [chapter 5.3](../../05-diodes/03-newtons-method/lesson.m.md) and [chapter 6.1](../01-the-bipolar-transistor/lesson.m.md). **You get:** **simulator v5**: a three-terminal stamp, and the curves of 6.2 and 6.6 reproduced.

## The circuit

| Symbol | Meaning |
|---|---|
| $\mathbf i(\mathbf v)$ | currents into the three terminals |
| $\mathbf J$ | 3×3 Jacobian $\partial \mathbf i/\partial \mathbf v$ |

```ndsharp
Schematic("The test circuit",
    "vsource 0,4.5 0,0 @left V_{CC}",
    "wire 0,4.5 5,4.5",
    "resistor 3,4.5 3,2 @left R_B",
    "wire 3,2 4,2",
    "npn 5,2",
    "resistor 5,4.5 5,3 R_C",
    "wire 5,1 5,0",
    "wire 0,0 5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

A nonlinear device with terminals $c, b, e$ gives currents $\mathbf i(\mathbf v)$. Near the guess $\mathbf v_k$:

$$\mathbf i \approx \mathbf J\,\mathbf v + (\mathbf i(\mathbf v_k) - \mathbf J\,\mathbf v_k) \tag{1}$$

Add $\mathbf J$ to the matrix in the rows and columns of the three nodes, and subtract the constant part from the right side. A diode is the 2×2 case. Each column and each row of $\mathbf J$ adds to zero: currents add to zero, and only voltage differences matter.

The Jacobian can be obtained numerically, which needs no derivative by hand:

$$J_{mn} \approx \frac{i_m(\mathbf v + h\,\mathbf e_n) - i_m(\mathbf v - h\,\mathbf e_n)}{2h} \tag{2}$$

## Compute

The transistor and its limiting on the base-emitter voltage.

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double[] Bjt(double[] v, double Vt)                     // v = [vc, vb, ve]
{
    var f = 1e-14 * (Exp((v[1] - v[2]) / Vt) - 1);
    var r = 1e-14 * (Exp((v[1] - v[0]) / Vt) - 1);
    var ic = f - 2 * r;
    var ib = f / 100 + r;
    return new[] { ic, ib, -ic - ib };
}

double[,] Jac(Func<double[], double[]> fun, double[] v)
{
    var h = 1e-6;
    var J = new double[3, 3];
    for (int n = 0; n < 3; n++)
    {
        var e = Zeros(3);
        e[n] = h;
        var up = fun(v.Map(e, (a, b) => a + b));
        var down = fun(v.Map(e, (a, b) => a - b));
        for (int m = 0; m < 3; m++) J[m, n] = (up[m] - down[m]) / (2 * h);
    }
    return J;
}

(double[] u, int iterations) Newton5(double[,] G, double[] b, int[] nodes, Func<double[], double[]> dev)    // nodes are numbered from 1, 0 is ground
{
    var u = Zeros(b.Length);
    for (int it = 1; it <= 500; it++)
    {
        var v = nodes.Map(n => n > 0 ? u[n - 1] : 0.0);
        var J = Jac(dev, v);
        var I = dev(v).Map(Multiply(J, v), (a, c) => a - c);        // the constant part of (1)
        var M = (double[,])G.Clone();
        var r = (double[])b.Clone();
        for (int m = 0; m < 3; m++)
        {
            if (nodes[m] == 0) continue;
            r[nodes[m] - 1] -= I[m];
            for (int n = 0; n < 3; n++)
                if (nodes[n] > 0) M[nodes[m] - 1, nodes[n] - 1] += J[m, n];
        }
        var step = Solve(M, r).Map(u, (a, c) => a - c);
        int collector = nodes[0] - 1, bas = nodes[1] - 1;
        var dvb = nodes[1] > 0 ? Abs(step[bas]) : 0.0;
        if (nodes[0] > 0 && nodes[1] > 0)
        {
            var wanted = u[bas] + step[bas] - u[collector] - step[collector];       // base-collector voltage
            if (wanted > 0.3) dvb = Max(dvb, Abs(step[bas] - step[collector]));
        }
        u = u.Map(step, (a, s) => a + s * Min(1, 0.1 / Max(dvb, 1e-12)));           // shorten the whole step: junctions move at most 0.1 V
        if (Abs(step).Max() < 1e-9) return (u, it);
    }
    throw new InvalidOperationException("newton5 does not converge");
}

// nodes: 1 supply, 2 base, 3 collector; unknown 4 is the source current. Start the sources at full value.
double RB = 1e6, RC = 4.7e3;
var G = Matrix([1 / RB + 1 / RC, -1 / RB, -1 / RC, 1],
               [-1 / RB, 1 / RB, 0, 0],
               [-1 / RC, 0, 1 / RC, 0],
               [1, 0, 0, 0]);
double[] b = { 0, 0, 0, 10 };
```

```ndsharp
var (u, it) = Newton5(G, b, new[] { 3, 2, 0 }, v => Bjt(v, Vt));
Console.WriteLine($"base {u[1]:F4} V, collector {u[2]:F4} V after {it} iterations");
```

```text
base 0.6530 V, collector 5.6069 V after 14 iterations
```

### The output curves of chapter 6.2 again

```ndsharp
var vce = Linspace(0, 8, 81);
NewFigure();
foreach (var ib in Arange(10, 51, 10).Map(x => x * 1e-6))
{
    var ic = vce.Map(s => CircuitDc($"I1 0 b {ib:G12}", $"V1 c 0 {s:G12}", "Q1 c b 0 npn va=80").Parts["Q1"].Current);
    Plot(vce, ic.Map(x => 1e3 * x), Blue);
}
XLabel("collector-emitter voltage (V)"); YLabel("collector current (mA)"); Title("The library solver: curves with Early effect");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-009-1.png)

## Check

The library solver on the same circuit; the Jacobian rows and columns add to zero.

```ndsharp
var r = CircuitDc("V1 s 0 10", "R1 s b 1meg", "R2 s c 4.7k", "Q1 c b 0 npn bf=100 br=1");
Check(Abs(r.NodeVoltages["b"] - u[1]) < 1e-6 && Abs(r.NodeVoltages["c"] - u[2]) < 1e-5, "library");
var J = Jac(v => Bjt(v, Vt), new[] { 5, 0.65, 0 });
for (int m = 0; m < 3; m++)
    Check(Abs(J[m, 0] + J[m, 1] + J[m, 2]) < 1e-6 && Abs(J[0, m] + J[1, m] + J[2, m]) < 1e-6, "sums");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A function for the three currents, their Jacobian, and the same loop. Limiting is what needs care; a MOSFET needs only another function.

## Limits

- **Numerical derivatives** cost more evaluations and lose a few digits.
- **Real simulators** have far richer device models (charges, temperature, breakdown).

## Exercises

1. $g_m$ read from the Jacobian at 0.65 V.
2. Replace the function with a MOSFET square law: what changes elsewhere?
3. How many iterations if the base resistor is 100 kΩ?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e3*J[0, 1]:F2} mA/V");
Console.WriteLine("2.  only the function: the gate current is zero");
var G2 = (double[,])G.Clone();
G2[0, 0] = 1 / 1e5 + 1 / RC;
G2[0, 1] = -1 / 1e5;
G2[1, 0] = -1 / 1e5;
G2[1, 1] = 1 / 1e5;
var (u2, n2) = Newton5(G2, b, new[] { 3, 2, 0 }, v => Bjt(v, Vt));
Console.WriteLine($"3.  {n2} iterations, collector {u2[2]:F3} V (saturated)");
r = CircuitDc("V1 s 0 10", "R1 s b 100k", "R2 s c 4.7k", "Q1 c b 0 npn bf=100 br=1");
Check(Abs(r.NodeVoltages["c"] - u2[2]) < 1e-5, "saturated solution");
```

```text
1.  32.14 mA/V
2.  only the function: the gate current is zero
3.  19 iterations, collector 0.089 V (saturated)
```

## Summary

- A device is a current function plus its Jacobian.
- The simulator of part 1, with a loop around it, now handles transistors.

**End of part 6.** Part 7 builds amplifiers.

**Further reading** (not consulted while writing this lesson). Texts on circuit simulation.
