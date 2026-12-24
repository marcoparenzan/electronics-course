# 29.4 Timing: setup, hold, skew and pipelining

**Question.** A synchronous design works if every signal that leaves a register reaches the next one before the next edge: what is the shortest clock period of a path of $L$ cells, and what does a design lose to the setup time, the clock-to-output time and the skew? Is a violation of the hold time cured by a slower clock? What does cutting a path with registers (pipelining) gain in throughput and what does it cost in latency?

**You need:** [chapter 29.2](../02-adders-carry-chains-and-logic-depth/lesson.m.md) (adders and logic depth) and [chapter 27.2](../../27-digital-in-practice/02-speed-power-and-timing-of-cmos/lesson.m.md) (setup, hold and skew). **You get:** the minimum period and the maximum clock of a path as a function of its depth, the slack at 100 MHz, the hold margin as a function of skew, and the throughput and the latency of a path of 12 cells cut into 1 to 12 stages.

## The circuit

Two registers with a path of combinational cells between them.

| Symbol | Meaning | Value |
|---|---|---|
| $t_{co}$ | clock to output (max, min) | 0.4 ns, 0.3 ns |
| $t_{su}$, $t_h$ | setup, hold | 0.3 ns, 0.1 ns |
| $t_{skew}$ | clock skew between the two | 0.2 ns |
| $t_{cell}$ | one cell and its hop | 1.5 ns |
| $t_{min}$ | shortest path (a direct hop) | 0.4 ns |

The values are **chosen for the lesson**, of the order of those of a small device.

## Equations

**Setup.** The data leaving at the edge 0 must arrive before the next edge less the setup time and the skew:

$$T \ge t_{co} + L\,t_{cell} + t_{su} + t_{skew},\qquad f_{max} = 1/T \tag{1}$$

and the **slack** at a period $T$ is $T$ minus that sum; it must be $\ge 0$.

**Hold.** The new data must not arrive at the capturing register before the hold time after the same edge:

$$\text{slack}_{hold} = t_{co,min} + t_{path,min} - t_h - t_{skew} \ge 0 \tag{2}$$

and it does not contain $T$: a slower clock does not cure it.

**Pipeline.** A path of $L$ cells cut into $s$ equal stages has $\lceil L/s\rceil$ cells in the longest one: the period is (1) with that depth, the throughput is $1/T$, and the **latency** is $sT$ (it grows because every stage pays the overhead $t_{co} + t_{su} + t_{skew}$ again).

## Compute

```ndsharp
double tco = 0.4, tcomin = 0.3, tsu = 0.3, th = 0.1, sk = 0.2, tcell = 1.5, tmin = 0.4;
double ov = tco + tsu + sk;
Console.WriteLine("L cells   T min (ns)   fmax (MHz)");
foreach (var L in new[] { 1, 2, 4, 8, 12 })
{
    var T = ov + L*tcell;
    Console.WriteLine($"{L,7}  {T,10:0.00}  {1e3/T,10:0.0}");
}
double T100 = 10;
Console.WriteLine($"at 100 MHz: slack of 4 cells {T100-(ov+4*tcell):0.00} ns, of 6 cells {T100-(ov+6*tcell):0.00} ns, of 8 cells {T100-(ov+8*tcell):0.00} ns");
Console.WriteLine($"largest depth at 100 MHz: {(int)Math.Floor((T100-ov)/tcell)} cells");

Console.WriteLine();
Console.WriteLine("skew (ns)  hold slack (ns)");
foreach (var s in new[] { 0.0, 0.2, 0.5, 0.8, 1.2 })
    Console.WriteLine($"{s,9:0.0}  {tcomin + tmin - th - s,14:0.00}");

Console.WriteLine();
Console.WriteLine("stages  T (ns)  fmax (MHz)  latency (ns)  registers added");
int Lt = 12;
foreach (var s in new[] { 1, 2, 3, 4, 6, 12 })
{
    var T = ov + Math.Ceiling((double)Lt/s)*tcell;
    Console.WriteLine($"{s,6}  {T,6:0.0}  {1e3/T,10:0}  {s*T,12:0.0}  {s-1,15}");
}
var sv = Arange(1, 13.0);
var Tv = sv.Map(s => ov + Math.Ceiling(Lt/s)*tcell);
NewFigure();
Plot(sv, Tv.Map(t => 1e3/t), "#2a78d6", 2, label: "fmax");
XLabel("stages"); YLabel("fmax (MHz)");
Title("Pipelining: the clock rises with the stages");
ShowFigure();
```

```text
L cells   T min (ns)   fmax (MHz)
      1        2.40       416.7
      2        3.90       256.4
      4        6.90       144.9
      8       12.90        77.5
     12       18.90        52.9
at 100 MHz: slack of 4 cells 3.10 ns, of 6 cells 0.10 ns, of 8 cells -2.90 ns
largest depth at 100 MHz: 6 cells

skew (ns)  hold slack (ns)
      0.0            0.60
      0.2            0.40
      0.5            0.10
      0.8           -0.20
      1.2           -0.60

stages  T (ns)  fmax (MHz)  latency (ns)  registers added
     1    18.9          53          18.9                0
     2     9.9         101          19.8                1
     3     6.9         145          20.7                2
     4     5.4         185          21.6                3
     6     3.9         256          23.4                5
    12     2.4         417          28.8               11
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The overhead of a register stage is $t_{co} + t_{su} + t_{skew}$ = 0.9 ns. A path of 1, 4, 8 and 12 cells needs 2.40, 6.90, 12.90 and 18.90 ns (417, 145, 77.5 and 52.9 MHz). At 100 MHz the slack is +3.10 ns for 4 cells, **+0.10 ns** for 6 cells and **−2.90 ns** for 8 cells: the deepest legal path is 6 cells. The hold slack is 0.60 ns without skew, 0.40 with 0.2 ns, 0.10 with 0.5 ns and **−0.20 ns** with 0.8 ns, independent of the clock. A path of 12 cells cut into 1, 2, 3, 4, 6 and 12 stages runs at 53, 101, 145, 185, 256 and **417 MHz**, with a latency of 18.9, 19.8, 20.7, 21.6, 23.4 and **28.8 ns**.

## Check

```ndsharp
Check(Abs(ov - 0.9) < 1e-12 && Abs(ov + 8*tcell - 12.9) < 1e-12 && Abs(1e3/(ov + 12*tcell) - 52.9) < 0.05, "minimum period");
Check(Abs(T100 - (ov + 6*tcell) - 0.1) < 1e-9 && Abs(T100 - (ov + 8*tcell) + 2.9) < 1e-9 && Math.Floor((T100 - ov)/tcell) == 6, "slack at 100 MHz");
Check(Abs(tcomin + tmin - th - 0.8 + 0.2) < 1e-9 && Abs(tcomin + tmin - th - 0.2 - 0.4) < 1e-9, "hold");
Check(Abs((ov + 1*tcell)*12 - 28.8) < 1e-9 && Abs(ov + Math.Ceiling(12/4.0)*tcell - 5.4) < 1e-9 && Abs(1e3/(ov + tcell) - 416.7) < 0.1, "pipeline");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Every register stage costs a fixed overhead (clock to output, setup and skew: 0.9 ns here) and every cell a hop: the period is the sum along the slowest path, so the deepest legal path at 100 MHz is 6 cells. Setup violations are cured by a slower clock or a shallower path; a **hold** violation is not, because the slack of equation (2) does not contain the period: it needs a longer path (the tool adds delay cells) or a smaller skew. A pipeline raises the clock and the throughput (417 MHz against 53 for the path of 12 cells, a factor of 7.9) and pays in latency (28.8 against 18.9 ns, +52 %) and in registers, and it is only possible where the data flow has no loop that needs the result of the same cycle.

## Limits

- The path is a sum of equal cells; a real path has cells of different delays, a spread between the fast and the slow corner (voltage and temperature), and a skew that depends on the clock tree.
- The pipeline is cut into equal stages; a real cut is forced by the structure of the logic, and the longest stage decides.
- The slack is taken at one corner; the sign-off is done at the slow corner for the setup and at the fast corner for the hold.
- A loop (a counter, a state machine, a recursive filter) cannot be pipelined as the straight path is: its period is limited by the loop delay.
- Clock-domain crossings and the metastability of asynchronous inputs have their own rules and are not in these equations.

## Exercises

1. What is the maximum clock of a path of 10 cells with a skew of 0.5 ns?
2. How many stages bring a path of 12 cells under 4 ns of period?
3. What skew makes the hold slack zero with $t_{co,min}$ = 0.3 ns and a path of 0.4 ns?

### Solutions

1. $T = 0.4 + 15 + 0.3 + 0.5 = 16.2$ ns, so 61.7 MHz.
2. $0.9 + 1.5\lceil12/s\rceil < 4$ needs $\lceil12/s\rceil \le 2$, i.e. $s = 6$ (3.9 ns).
3. $0.3 + 0.4 - 0.1 = 0.6$ ns.
