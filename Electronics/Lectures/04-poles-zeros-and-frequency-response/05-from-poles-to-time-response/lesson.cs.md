# 4.5 From poles to the time response

**Question.** A third-order filter is switched on with a step. What does the output do, and which pole decides how long it takes?

**You need:** [chapter 4.4](../04-poles-and-zeros/lesson.m.md). **You get:** partial fractions, the meaning of each pole in time, and the idea of the dominant pole.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L, C, R$ | a second-order section | 10 mH, 10 µF, 40 Ω |
| $R_2, C_2$ | a first-order section, separated by a buffer (an ideal gain of 1) | 1 kΩ, 1 µF |

```ndsharp
Schematic("Second order, buffer, first order",
    "vsource 0,3 0,0 @left V",
    "resistor 0,3 2,3 R",
    "inductor 2,3 4,3 L",
    "capacitor 4,3 4,0 @left C",
    "vcontrolled 6,3 6,0 @left 1x",
    "resistor 6,3 8,3 R_2",
    "capacitor 8,3 8,0 C_2",
    "wire 0,0 4,0",
    "wire 4,0 6,0",
    "wire 6,0 8,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

With a buffer the sections multiply:

$$H(s) = \frac{1}{LCs^2 + RCs + 1}\cdot\frac{1}{1 + sR_2C_2} \tag{1}$$

### Partial fractions

The step response is $Y(s) = H(s)/s$. With distinct poles $p_k$ (including the pole at 0 from the step) we can write

$$Y(s) = \sum_k \frac{r_k}{s - p_k} \tag{2}$$

To find $r_k$, multiply by $(s - p_k)$ and put $s = p_k$: all other terms vanish. For a ratio $B/A$ this is

$$r_k = \frac{B(p_k)}{A'(p_k)} \tag{3}$$

and by chapter 4.2 each term is $r_k e^{p_k t}$:

$$y(t) = \sum_k r_k\,e^{p_k t} \tag{4}$$

The pole at 0 gives the final value. A complex pair gives conjugate residues, and their sum is a real decaying oscillation.

### Which pole matters

A pole at $-a + jb$ dies like $e^{-at}$. The pole **closest to the imaginary axis** (smallest $a$) lasts longest: it is **dominant**. Poles ten times farther out matter only at the start.

## Compute

```ndsharp
double R = 40, L = 10e-3, C = 10e-6, R2 = 1e3, C2 = 1e-6;
var den = Convolve(new[] { L * C, R * C, 1 }, new[] { R2 * C2, 1 });
var poles = Roots(den);
Console.WriteLine("poles = " + Show(poles));

var A = den.Append(0.0).ToArray();                      // the step adds a pole at 0
var p = Roots(A);
var dA = Arange(A.Length - 1).Map(k => A[(int)k] * (A.Length - 1 - k));     // derivative of the denominator
var res = p.Map(root => 1 / PolyVal(dA, root));         // (3), with B = 1
Console.WriteLine("res = " + Show(res));
```

```text
poles = [-2000+2449.49j, -2000-2449.49j, -1000+0j]
res = [0.214286+0.116642j, 0.214286-0.116642j, -1.42857+0j, 1+0j]
```

```ndsharp
var t = Linspace(0, 8e-3, 1001);

double[] Sum(IEnumerable<int> which) => t.Map(x => which.Aggregate(Complex.Zero, (a, k) => a + res[k] * Complex.Exp(p[k] * x)).Real);     // (4)

var y = Sum(Enumerable.Range(0, p.Length));
var keep = Find(p.Length, k => p[k].Magnitude < 1e-9 || (p[k] + 1000).Magnitude < 1);      // the step and the slowest pole
var dom = Sum(keep);
var ms = t.Map(x => 1000 * x);
NewFigure();
Plot(ms, y, Blue, 2, label: "all poles");
Plot(ms, dom, Orange, label: "slowest pole only");
Legend("lower right");
XLabel("time (ms)"); YLabel("output (V)"); Title("The slowest pole gives the tail, not the start");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

## Check

**First:** (4) against the circuit simulator, buffer included. **Second:** at $t=0$ the output and its slope are zero, so the residues must cancel. **Third:** the final value is $H(0) = 1$.

```ndsharp
var sim = CircuitTran(new[] { "V1 in 0 step(0,1,0)", "R1 in a 40", "L1 a b 10m", "C1 b 0 10u", "E1 x 0 b 0 1", "R2 x y 1k", "C2 y 0 1u" }, 1e-6, 8e-3);
var model = sim.Time.Map(x => Enumerable.Range(0, p.Length).Aggregate(Complex.Zero, (a, k) => a + res[k] * Complex.Exp(p[k] * x)).Real);
Check(Abs(sim.NodeVoltages["y"].Map(model, (a, b) => a - b)).Max() < 1e-4, "simulation");
Check(res.Aggregate(Complex.Zero, (a, c) => a + c).Magnitude < 1e-9 && res.Map(p, (a, b) => a * b).Aggregate(Complex.Zero, (a, c) => a + c).Magnitude < 1e-6, "start");
Check(Abs(y[^1] - 1) < 1e-3 && (res[ArgMin(Abs(p))] - 1).Magnitude < 1e-12, "final value");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The output rises and settles in a few milliseconds. The single real pole at $-1000$ is the slowest, with a time constant of 1 ms: it is the **dominant** one. The pair at $-2000 \pm 2449j$ decays twice as fast (0.5 ms).

Keeping only the slowest pole predicts the tail of the response and fails at the start, where the output and its slope are zero: the faster poles are what make that true.

## Limits

- **Repeated poles** give terms $t\,e^{pt}$ and need a different formula than (3).
- **Poles very close together** make (3) numerically delicate.
- **A zero near a pole** almost cancels it: that pole may hardly be seen.

## Exercises

1. Residues of $1/((s+1)(s+2))$?
2. A system has poles at $-10$ and $-1000$. About when has it settled?
3. What time function has the transform $1/(s+3)^2$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1.0/(-1+2):G6} at -1 and {1.0/(-2+1):G6} at -2");
Console.WriteLine($"2.  after about {Log(100)/10:F2} s, set by the pole at -10");
Console.WriteLine("3.  t exp(-3t)");
```

```text
1.  1 at -1 and -1 at -2
2.  after about 0.46 s, set by the pole at -10
3.  t exp(-3t)
```

## Summary

- Each pole gives one exponential; each residue its weight.
- The pole nearest the imaginary axis lasts longest.
- Zeros change the weights, not the exponentials.

**Next:** [chapter 4.6](../06-bode-plots-one-pole-one-zero/lesson.m.md) draws frequency responses by hand.

**Further reading** (not consulted while writing this lesson). Any introduction to signals and systems.
