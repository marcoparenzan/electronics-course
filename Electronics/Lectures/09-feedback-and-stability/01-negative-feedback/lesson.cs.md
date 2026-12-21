# 9.1 Negative feedback

**Question.** An amplifier's gain is anywhere between 500 and 2000. How do we make a gain of exactly 10 with it?

**You need:** [chapter 7.3](../../07-one-transistor-amplifiers/03-emitter-degeneration/lesson.m.md). **You get:** the feedback equation, loop gain and sensitivity.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A$ | open-loop gain | 500 to 2000 |
| $\beta$ | feedback fraction | 0.1 |
| $T = A\beta$ | loop gain | |

```ndsharp
Schematic("A divider returns part of the output",
    "vsource 0,3 0,0 @left v_s",
    "vcontrolled 4,3 4,0 A v_e",
    "resistor 4,3 7,3 R_2",
    "resistor 7,3 7,0 R_1",
    "wire 0,0 7,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The amplifier sees the difference between the input and what is fed back:

$$v_o = A\,(v_s - \beta v_o) \quad\Rightarrow\quad A_f = \frac{v_o}{v_s} = \frac{A}{1 + A\beta} = \frac1\beta\,\frac{T}{1+T} \tag{1}$$

With $T$ large, $A_f \to 1/\beta$: the gain is set by two resistors, $\beta = R_1/(R_1+R_2)$. Differentiating,

$$\frac{dA_f}{A_f} = \frac{1}{1+T}\,\frac{dA}{A} \tag{2}$$

The **error voltage** $v_e = v_s/(1+T)$ is small: this becomes the virtual short of chapter 10.1.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var beta = 0.1;
double[] A = { 500, 1000, 2000 };
var Af = A.Map(a => a / (1 + a*beta));
Console.WriteLine($"Af = {Show(Af, "F7")}");
Console.WriteLine($"A changes by a factor {A.Max()/A.Min():G6}, the closed-loop gain by {100*(Af.Max()/Af.Min() - 1):F2}%");
```

```text
Af = [9.8039216 9.9009901 9.9502488]
A changes by a factor 4, the closed-loop gain by 1.49%
```

```ndsharp
var As = Logspace(0, 5, 300);
NewFigure();
Loglog(As, As.Map(a => a/(1 + a*beta)), Blue, 2, label: "closed loop");
Loglog(new[] { 1, 1e5 }, new[] { 1/beta, 1/beta }, Orange, style: "--", label: "1/beta");
Loglog(As, As, "#8c8c8c", style: ":", label: "open loop");
YLim(0.5, 100);
Legend("upper left"); XLabel("open-loop gain"); YLabel("gain"); Title("Above T = 1 the gain stops following A");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

## Check

The circuit with a controlled source and a real divider; (2) against a finite change.

```ndsharp
foreach (var Ak in new[] { 500, 2000 })
{
    var d = CircuitDc("V1 s 0 1", $"E1 o 0 s f {Ak:G6}", "R1 f 0 1k", "R2 o f 9k");
    Check(Abs(d.NodeVoltages["o"] - Ak/(1 + Ak*beta)) < 1e-9, "(1)");
    Check(Abs((d.NodeVoltages["s"] - d.NodeVoltages["f"]) - 1/(1 + Ak*beta)) < 1e-9, "error voltage");
}

double G(double a) => a / (1 + a*beta);

var rel = (G(1001) - G(1000)) / G(1000);
Check(Abs(rel/(1.0/1000/(1 + 100)) - 1) < 0.01, "(2)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Return a tenth of the output and subtract it from the input: a fourfold uncertainty in $A$ becomes less than 1.5% in the gain.

## Limits

- **The gain given up** is the price: from 1000 to 10.
- **$\beta$ must be accurate**: errors in the feedback network are not reduced.
- With frequency dependence, feedback may oscillate (9.4).

## Exercises

1. $A_f$ with $A = 10^5$, $\beta = 0.01$?
2. $T$ needed for a gain error of 0.1%?
3. What if the sign of $\beta$ is reversed?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e5/(1 + 1e3):F3}");
Console.WriteLine($"2.  about {999}");
Console.WriteLine("3.  positive feedback: the denominator 1 - A beta; for A beta >= 1 there is no stable operating point");
```

```text
1.  99.900
2.  about 999
3.  positive feedback: the denominator 1 - A beta; for A beta >= 1 there is no stable operating point
```

## Summary

- $A_f = A/(1+A\beta)$.
- Sensitivity divided by $1 + T$.

**Next:** [chapter 9.2](../02-the-four-feedback-topologies/lesson.m.md): what feedback does to the resistances.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
