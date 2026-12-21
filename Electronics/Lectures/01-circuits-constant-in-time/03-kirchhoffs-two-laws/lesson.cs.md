# 1.3 Kirchhoff's two laws

**Question.** In a running car, the alternator and the battery feed the lamps together. How many lamps can we switch on before the battery starts to drain?

**You need:** [chapter 1.1](../01-charge-current-voltage-power/lesson.m.md) (signs, power) and [chapter 1.2](../02-resistance-and-real-resistors/lesson.m.md) (Ohm's law). **You get:** the two laws that hold in every circuit of this course, and a way to turn a circuit into a linear system.

## The circuit

The alternator and the battery are modelled as a voltage with a small resistance in series. The lamps are equal and connected side by side.

| Symbol | Meaning | Value |
|---|---|---|
| $E_1,\ R_1$ | alternator: voltage and resistance | 14 V, 0.1 Ω |
| $E_2,\ R_2$ | battery: voltage and resistance | 12.6 V, 0.05 Ω |
| $R$ | all the lamps together | $6/n$ Ω |
| $n$ | number of lamps switched on | |
| $i_1,\ i_2,\ i_3$ | currents in the three branches | unknown, A |
| $v$ | voltage of $a$ with respect to $b$ | unknown, V |

Why $6/n$? Each lamp has 6 Ω and sees the same voltage $v$, so it takes $v/6$. Together they take $n\,v/6$, as one resistor of $6/n$ would.

The arrow of $i_2$ points out of the battery. If $i_2$ comes out negative, the battery is being charged.

```ndsharp
Schematic("Alternator, battery and lamps",
    "vsource 0,5 0,0 @left E_1",
    "resistor 0,5 2.2,5 R_1",
    "current 2.2,5 4,5 i_1",
    "battery 4,1.7 4,0 @left E_2",
    "resistor 4,1.7 4,3.4 @left R_2",
    "current 4,3.4 4,5 @left i_2",
    "current 4,5 7,5 i_3",
    "resistor 7,5 7,0 @left R",
    "wire 7,0 4,0",
    "wire 4,0 0,0",
    "text 4,5.5 a",
    "text 4,-0.5 b",
    "voltage 8,4.6 8,0.4 v");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Some words first. A **branch** is a path with a single current. A **node** is a point where branches meet. A **loop** is a closed walk along the branches. Here there are 3 branches, 2 nodes ($a$ and $b$) and 3 loops: left, right and the outer one.

### The current law

Charge is neither created nor destroyed, and a node has no room to store it. What enters in a second must leave in the same second:

$$\sum_{\text{entering}} i = \sum_{\text{leaving}} i \tag{1}$$

At node $a$:

$$i_1 + i_2 - i_3 = 0 \tag{2}$$

Node $b$ gives the same equation with all the signs changed. It says nothing new. In general, $N$ nodes give $N-1$ independent equations.

### The voltage law

Voltage is energy per coulomb. Carry one coulomb around a loop: it returns to the start with the energy it had. The gains and the losses cancel:

$$\sum_{\text{loop}} v = 0 \tag{3}$$

Walk along the left loop clockwise. We gain $E_1$ and lose $R_1 i_1$. Then we go down the battery branch, whose voltage from $a$ to $b$ is $E_2 - R_2 i_2$. In the right loop we go up the battery branch and down through the lamps:

$$E_1 - R_1 i_1 - (E_2 - R_2 i_2) = 0 \tag{4}$$

$$(E_2 - R_2 i_2) - R\,i_3 = 0 \tag{5}$$

The outer loop gives $E_1 - R_1 i_1 - R\,i_3 = 0$. It is the sum of (4) and (5): nothing new again. With $B$ branches and $N$ nodes in one piece, the independent loops are $B - N + 1$. So the total is always

$$(N-1) + (B-N+1) = B \tag{6}$$

As many equations as unknown currents: exactly what we need.

### By hand

Every branch joins $a$ and $b$, so each current can be written with $v$:

$$i_1 = \frac{E_1 - v}{R_1}, \qquad i_2 = \frac{E_2 - v}{R_2}, \qquad i_3 = \frac{v}{R} \tag{7}$$

Put them in (2) and solve for $v$:

$$v = \frac{E_1/R_1 + E_2/R_2}{1/R_1 + 1/R_2 + 1/R} \tag{8}$$

### As a linear system

Without any trick, (2), (4) and (5) are three linear equations. Constants go to the right:

$$\begin{bmatrix} 1 & 1 & -1 \\ R_1 & -R_2 & 0 \\ 0 & R_2 & R \end{bmatrix}
\begin{bmatrix} i_1 \\ i_2 \\ i_3 \end{bmatrix} =
\begin{bmatrix} 0 \\ E_1 - E_2 \\ E_2 \end{bmatrix} \tag{9}$$

The hand method needs a good idea for every new circuit. The matrix needs only patience, and patience is what computers have.

## Compute

Three lamps, with the matrix.

```ndsharp
double E1 = 14, R1 = 0.1;
double E2 = 12.6, R2 = 0.05;
double Rlamp = 6;

double[] BranchCurrents(double E1, double R1, double E2, double R2, double R)
    => Solve(Matrix([1, 1, -1], [R1, -R2, 0], [0, R2, R]), new[] { 0, E1 - E2, E2 });      // (9)

var i = BranchCurrents(E1, R1, E2, R2, Rlamp / 3);
Console.WriteLine($"alternator {i[0]:F2} A, battery {i[1]:F2} A, lamps {i[2]:F2} A");
```

```text
alternator 11.48 A, battery -5.05 A, lamps 6.43 A
```

The battery current is negative: with three lamps the alternator feeds them **and** charges the battery. We did not have to know that when we drew the arrow. A wrong guess only changes a sign.

Now switch on one lamp after the other.

```ndsharp
var lamps = Arange(1, 13);
var all = lamps.Map(n => BranchCurrents(E1, R1, E2, R2, Rlamp / n));
var currents = new[] { all.Map(c => c[0]), all.Map(c => c[1]), all.Map(c => c[2]) };

NewFigure();
Plot(lamps, currents[2], Black, 1, label: "lamps");
Plot(lamps, currents[0], Blue, 2, "o-", "alternator");
Plot(lamps, currents[1], Orange, 2, "s-", "battery");
Plot(new double[] { 0, 13 }, new double[] { 0, 0 }, Black, style: ":");
Legend("upper left");
XLim(0.5, 12.5); XLabel("lamps switched on"); YLabel("current (A)");
Title("Who feeds the lamps");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

The battery current crosses zero between six and seven lamps. The exact point needs no plot. When $i_2 = 0$, (7) gives $v = E_2$, so the alternator gives $(E_1-E_2)/R_1$ and each lamp takes $E_2/R_{lamp}$:

$$n_0 = \frac{(E_1 - E_2)/R_1}{E_2/R_{lamp}} \tag{10}$$

```ndsharp
var n0 = ((E1 - E2) / R1) / (E2 / Rlamp);                       // (10)
Console.WriteLine($"n0 = {n0:F4}");
Console.WriteLine($"battery with 6 lamps: {currents[1][5]:F2} A,  with 7 lamps: {currents[1][6]:F2} A");
```

```text
n0 = 6.6667
battery with 6 lamps: -0.90 A,  with 7 lamps: 0.45 A
```

## Check

**First check: two methods.** The matrix (9) and the formula (8) must give the same currents for every number of lamps.

**Second check: energy.** In chapter 1.1 the powers of a circuit added up to zero. The two sources give $E_1 i_1 + E_2 i_2$, and each resistance absorbs $R\,i^2$. A battery that charges gives a negative power, that is, it absorbs.

**Third check: the equation we threw away.** The outer loop must add no information: the matrix with all four equations must still have rank 3.

```ndsharp
var R = lamps.Map(n => Rlamp / n);
var v = R.Map(r => (E1 / R1 + E2 / R2) / (1 / R1 + 1 / R2 + 1 / r));            // (8)
for (int k = 0; k < 12; k++)
{
    double a0 = currents[0][k], a1 = currents[1][k], a2 = currents[2][k];
    Check(Abs((E1 - v[k]) / R1 - a0) < 1e-10 && Abs((E2 - v[k]) / R2 - a1) < 1e-10 && Abs(v[k] / R[k] - a2) < 1e-10, "matrix and hand formula disagree");
    var given = E1 * a0 + E2 * a1;
    var absorbed = R1 * a0*a0 + R2 * a1*a1 + R[k] * a2*a2;
    Check(Abs(given - absorbed) < 1e-9, "energy is not conserved");
}
var allFour = Matrix([1, 1, -1], [R1, -R2, 0], [0, R2, R[0]], [R1, 0, R[0]]);
Check(MatrixRank(allFour) == 3, "the outer loop should add nothing");
Check(currents[1][5] < 0 && currents[1][6] > 0 && 6 < n0 && n0 < 7, "where the battery turns");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Six lamps. With the seventh, the alternator alone cannot hold the voltage above the 12.6 V of the battery, and the battery starts to give current.

## Limits

- **The models are simple.** The resistance of a battery changes with its charge, its age and the temperature. A real alternator has a regulator that moves $E_1$. Our number is right for our values, not for your car.
- **A lamp is not a fixed resistance** (chapter 1.2). Here $v$ changes by less than 1 V, so a constant is acceptable.
- **The current law needs a node that stores no charge.** Two metal plates facing each other do store it. They become a component of their own, the capacitor (chapter 2.1), and then the law holds again.
- **The voltage law needs a loop with no changing magnetic field through it.** Near a transformer, two voltmeters on the same two points can disagree.
- **Both laws need a small circuit.** Electric signals travel at about 20 cm per nanosecond in a cable. If a signal changes faster than it crosses the circuit, the current is not the same at the two ends of a wire.

## Exercises

1. Four wires meet at a node. Currents of 3 A and 0.5 A enter from two of them, 1.2 A leaves from the third. What happens in the fourth?
2. Someone connects a second battery, equal to $E_2, R_2$, with the poles **exchanged**. What current flows in the loop of the two batteries, and what power becomes heat?
3. The alternator gets old and gives 13.5 V. How many lamps now?

### Solutions

```ndsharp
// 1: current law
Console.WriteLine($"1.  {3 + 0.5 - 1.2:F1} A leaves");

// 2: voltage law; the two voltages push the same way round the loop
var iLoop = (E2 + E2) / (R2 + R2);
Console.WriteLine($"2.  {iLoop:F0} A, {2*R2*iLoop*iLoop:F0} W: never try it");

// 3: equation (10)
var n3 = ((13.5 - E2) / R1) / (E2 / Rlamp);
Console.WriteLine($"3.  n0 = {n3:F2}, so {(int)n3} lamps");
```

```text
1.  2.3 A leaves
2.  252 A, 6350 W: never try it
3.  n0 = 4.29, so 4 lamps
```

## Summary

- At a node the currents add up to zero, because charge is conserved. Around a loop the voltages add up to zero, because energy is.
- $N-1$ nodes and $B-N+1$ loops give exactly $B$ independent equations for $B$ currents.
- The arrows are free. A negative result means that the current flows the other way.

**Next:** [chapter 1.4](../04-series-parallel-voltage-divider/lesson.m.md) finds the shortcuts for the two most common connections, and the trap in the most common circuit of all.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The values of the car circuit are round numbers chosen for this lesson.
