# 10.1 The ideal op-amp

**Question.** With one integrated circuit and two resistors, how do we get an exact gain of −10 or +11?

**You need:** [chapter 9.1](../../09-feedback-and-stability/01-negative-feedback/lesson.m.md). **You get:** the two golden rules and the two basic amplifiers.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_1, R_2$ | | 1 kΩ, 10 kΩ |
| $A$ | open-loop gain | very large |

```ndsharp
Schematic("Inverting amplifier",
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

An op-amp amplifies the difference of its inputs by a huge factor and draws practically no input current. With negative feedback and the output not saturated, two rules follow:

1. **The inputs are at the same voltage** (the virtual short): $v_+ - v_- = v_o/A \to 0$.
2. **No current enters the inputs.**

Inverting: the minus input is a virtual ground, so the current $v_{in}/R_1$ continues through $R_2$:

$$\frac{v_o}{v_{in}} = -\frac{R_2}{R_1}, \qquad R_{in} = R_1 \tag{1}$$

Non-inverting (signal on the plus input, $R_1$ to ground):

$$\frac{v_o}{v_{in}} = 1 + \frac{R_2}{R_1}, \qquad R_{in} \to \infty \tag{2}$$

With finite $A$ and $\beta = R_1/(R_1+R_2)$ both are multiplied by $A\beta/(1+A\beta)$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double A = 1e5, R1 = 1e3, R2 = 10e3;
var beta = R1 / (R1 + R2);
var inv = CircuitDc("V1 i 0 1", "R1 i m 1k", "R2 m o 10k", "E1 o 0 0 m 1e5");
var non = CircuitDc("V1 i 0 1", "R1 0 m 1k", "R2 m o 10k", "E1 o 0 i m 1e5");
Console.WriteLine($"inverting: {inv.NodeVoltages["o"]:F5}  (virtual ground at {inv.NodeVoltages["m"]:0.0e+00} V)\nnon-inverting: {non.NodeVoltages["o"]:F5}");
```

```text
inverting: -9.99890  (virtual ground at 1.0e-04 V)
non-inverting: 10.99879
```

```ndsharp
var As = Logspace(1, 6, 200);
NewFigure();
Semilogx(As, As.Map(a => -R2/R1*a*beta/(1 + a*beta)), Blue, 2);
Semilogx(new[] { 10, 1e6 }, new[] { -R2/R1, -R2/R1 }, Orange, style: "--");
XLabel("open-loop gain"); YLabel("gain"); Title("How large must A be?");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

## Check

The formulas with finite gain against the solver.

```ndsharp
var f = A*beta / (1 + A*beta);
Check(Abs(inv.NodeVoltages["o"] + R2/R1*f) < 1e-9, "(1)");
Check(Abs(non.NodeVoltages["o"] - (1 + R2/R1)*f) < 1e-9, "(2)");
Check(Abs(inv.Parts["V1"].Current + 1/R1) < 1e-6, "input resistance");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Ten times the resistor ratio: inverting $-R_2/R_1$, non-inverting $1 + R_2/R_1$, both accurate to the accuracy of the resistors.

## Limits

- **The rules need negative feedback** and an output inside the supply rails.
- Real op-amps: offset, currents, speed (10.6, 10.7).

## Exercises

1. Resistors for a gain of +2?
2. $R_{in}$ of the inverting amplifier with gain −100 and $R_2 = 100$ kΩ?
3. A follower: what are $R_1$ and $R_2$?

### Solutions

```ndsharp
Console.WriteLine($"1.  equal resistors\n2.  {100.0/100:F0} kohm\n3.  R1 open, R2 a wire: gain 1");
```

```text
1.  equal resistors
2.  1 kohm
3.  R1 open, R2 a wire: gain 1
```

## Summary

- Virtual short, no input current.
- $-R_2/R_1$ and $1 + R_2/R_1$.

**Next:** [chapter 10.2](../02-sum-difference-instrumentation/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
