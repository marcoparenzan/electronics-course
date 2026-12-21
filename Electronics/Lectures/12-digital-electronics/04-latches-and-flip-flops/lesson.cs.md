# 12.4 Latches and flip-flops

**Question.** How can gates remember, and why must data be stable around the clock edge?

**You need:** [chapter 10.8](../../10-operational-amplifiers/08-comparators-and-the-schmitt-trigger/lesson.m.md) and [chapter 12.1](../01-boolean-algebra-and-gates/lesson.m.md). **You get:** the SR latch, the D flip-flop, metastability and setup time.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\bar S, \bar R$ | set and reset, active low | |
| $\tau$ | gate time constant | 100 ps |
| $G$ | small-signal gain of an inverter | 5 |

```ndsharp
Schematic("SR latch: two NAND gates feeding each other (inputs active low)",
    "terminal 0,4.5 @left S",
    "wire 0,4.5 2.5,4.5",
    "nand 4,4",
    "terminal 0,0.5 @left R",
    "wire 0,0.5 2.5,0.5",
    "nand 4,1",
    "wire 5.5,4 7,4",
    "wire 5.5,1 7,1",
    "wire 6,4 6,3",
    "wire 6,3 2,2",
    "wire 2,2 2,1.5",
    "wire 2,1.5 2.5,1.5",
    "wire 6.5,1 6.5,2",
    "wire 6.5,2 2,3",
    "wire 2,3 2,3.5",
    "wire 2,3.5 2.5,3.5",
    "terminal 7,4 @right Q",
    "terminal 7,1 @right Q_n");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Two cross-coupled gates have **two stable states**: positive feedback, as in the Schmitt trigger.

$$Q = \overline{\bar S\, Q_n}, \qquad Q_n = \overline{\bar R\, Q} \tag{1}$$

A **D flip-flop** copies its input at the rising edge of the clock and holds it for the rest of the period. It is made of two latches in series on opposite clock levels.

If the data changes too close to the edge, the loop starts near its balance point. Model the two inverters by one variable $v$:

$$\tau\,\dot v = -v + \tanh(G v) \tag{2}$$

Near $v=0$ it grows as $e^{(G-1)t/\tau}$, so the time to decide from a start $v_0$ is about

$$t_r \approx \frac{\tau}{G-1}\ln\frac{V}{v_0} \tag{3}$$

which has no upper bound as $v_0 \to 0$: **metastability**.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// each gate takes one time step, as a real gate takes a delay
int[] S = { 1, 0, 1, 1, 1, 1, 1 };
int[] R = { 1, 1, 1, 0, 1, 1, 1 };
int q = 0, qn = 1;
var Q = new List<int>();
var Qn = new List<int>();
for (int k = 0; k < S.Length; k++)
{
    for (int step = 0; step < 4; step++)
    {
        var qnew = S[k] != 0 && qn != 0 ? 0 : 1;
        var qnnew = R[k] != 0 && q != 0 ? 0 : 1;
        q = qnew; qn = qnnew;
    }
    Q.Add(q);
    Qn.Add(qn);
}
foreach (var row in new IEnumerable<int>[] { S, R, Q, Qn })
    Console.WriteLine(Show(row));
```

```text
[1 0 1 1 1 1 1]
[1 1 1 0 1 1 1]
[0 1 1 0 0 0 0]
[1 0 0 1 1 1 1]
```

### A D flip-flop against its clock

```ndsharp
var t = Linspace(0, 6, 1200);
var clk = t.Map(x => x % 1 >= 0.5 ? 1.0 : 0.0);
var d = t.Map(x => (x > 0.2 && x < 1.8) || (x > 3.1 && x < 3.3) || x > 4.2 ? 1.0 : 0.0);
double state = 0;
var output = Zeros(t.Length);
for (int k = 1; k < t.Length; k++)
{
    if (clk[k] == 1 && clk[k - 1] == 0) state = d[k];
    output[k] = state;
}
NewFigure(6.2, 5.2);
Subplot(3, 1, 1); Plot(t, clk, "#8c8c8c"); YLabel("clock"); Title("The output changes only at rising edges");
Subplot(3, 1, 2); Plot(t, d, Orange, 2); YLabel("D");
Subplot(3, 1, 3); Plot(t, output, Blue, 2); YLabel("Q"); XLabel("clock periods");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

### Metastability

```ndsharp
double G = 5, tau = 100e-12;
var v0 = Arange(1, 10).Map(k => Pow(10, -k));
var trList = new List<double>();
NewFigure();
foreach (var start in v0)
{
    var sol = Ode((time, v) => new[] { (-v[0] + Tanh(G*v[0]))/tau }, 0, 8e-10, new[] { start }, rtol: 1e-9, atol: 1e-12);
    var tt = sol.T;
    var v = sol.Y[0];
    Plot(tt.Map(x => 1e12*x), v, Blue);
    var rising = Find(v, x => x < 0.9);
    trList.Add(Interp(0.5, v.At(rising), tt.At(rising)));
}
var tr = trList.ToArray();
XLabel("time (ps)"); YLabel("loop voltage"); Title("The closer to balance, the later the decision");
ShowFigure();
var resolve = tr.Map(x => 1e12*x);
Console.WriteLine("resolve = [" + string.Join(" ", resolve.Map(x => $"{x:F4}")) + "]");
var perDecade = Diff(tr[^4..]).Map(x => 1e12*x);
Console.WriteLine("perDecade = [" + string.Join(" ", perDecade.Map(x => $"{x:F4}")) + "]");
var predicted = 1e12*tau/(G - 1)*Log(10);
Console.WriteLine($"predicted = {predicted:F4}");
```

![Figure 3](lesson.cs_images/cell-010-1.png)

```text
resolve = [74.1400 133.0304 190.6022 248.1478 305.7192 363.2755 420.8351 478.4310 535.9945]
perDecade = [57.5596 57.5958 57.5636]
predicted = 57.5646
```

## Check

The latch holds its state when both inputs are 1; the resolution time grows by the constant step predicted by (3).

```ndsharp
Check(Q.SequenceEqual(new[] { 0, 1, 1, 0, 0, 0, 0 }), "latch");
Check(Qn.Zip(Q).All(p => p.First == 1 - p.Second), "complement");
Check(output[Find(t, x => x >= 1.6)[0]] == 1 && output[Find(t, x => x >= 3.4)[0]] == 0, "edges only");
Check(Abs(perDecade.Map(x => x/predicted - 1)).Max() < 0.02, "(3)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Feedback gives two states; the edge picks one. A change too near the edge leaves the loop near balance, and the decision can take arbitrarily long: hence setup and hold times.

## Limits

- **First reading**: the latch table starts with $Q=0$; a real latch powers up in an unknown state.
- The pulse on D between 3.1 and 3.3 is **lost**: it falls between two edges.

## Exercises

1. What happens with $\bar S = \bar R = 0$?
2. Time to resolve from $v_0 = 10^{-18}$?
3. How are asynchronous inputs protected?

### Solutions

```ndsharp
Console.WriteLine("1.  both outputs are 1; releasing both together leaves the result undefined");
Console.WriteLine($"2.  about {1e12*(tr[^1] + 9*tau/(G-1)*Log(10)):F0} ps");
Console.WriteLine("3.  two flip-flops in series give the first one a whole period to decide");
```

```text
1.  both outputs are 1; releasing both together leaves the result undefined
2.  about 1054 ps
3.  two flip-flops in series give the first one a whole period to decide
```

## Summary

- Memory is positive feedback.
- Setup and hold keep the loop away from balance.

**Next:** [chapter 12.5](../05-counters-and-state-machines/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
