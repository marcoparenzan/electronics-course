# 12.9 Inside the 555

**Question.** A well-known chip makes pulses and clocks from one capacitor and two resistors, with no program. What is inside, and why does it work?

**You need:** [chapter 10.8](../../10-operational-amplifiers/08-comparators-and-the-schmitt-trigger/lesson.m.md), [chapter 12.4](../04-latches-and-flip-flops/lesson.m.md) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md). **You get:** the timer as three resistors, two comparators, a latch and a transistor; its two thresholds; a Schmitt trigger made from it; and the effect of the control pin.

## The circuit

The chip is a block diagram we already know how to build: a voltage divider, two comparators, a latch and a switch.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{CC}$ | supply | 9 V |
| $V_H,\ V_L$ | upper and lower threshold, from the divider | |
| $v_{thr}$ | voltage on the THRESHOLD pin, the input of the upper comparator | |
| $v_{trg}$ | voltage on the TRIGGER pin, the input of the lower comparator | |
| $v_{ctl}$ | voltage forced on the CONTROL pin; with the pin open it is $\tfrac23 V_{CC}$ | |
| $Q$ | the latch, and the output | |

The block diagram is the idealised one of the textbooks. A real part has offsets, delays and input currents, and its datasheet is the authority on them: this lesson does not quote one.

```ndsharp
Schematic("The 555: divider, two comparators and a latch",
    "terminal -1,8 @left V_{CC}",
    "wire -1,8 0,8",
    "resistor 0,8 0,5.5 R",
    "resistor 0,5.5 0,3 R",
    "resistor 0,3 0,0.5 R",
    "ground 0,0.5",
    "wire 0,5.5 1,5.5",
    "wire 1,5.5 1,7",
    "wire 1,7 3.5,7",
    "opamp 5,6.5",
    "terminal 2,6 @left THR",
    "wire 2,6 3.5,6",
    "wire 0,3 1,3",
    "wire 1,3 1,2.5",
    "wire 1,2.5 3.5,2.5",
    "opamp 5,3",
    "terminal 2,3.5 @left TRG",
    "wire 2,3.5 3.5,3.5",
    "wire 6.5,6.5 8.5,6.5",
    "wire 6.5,3 8.5,3",
    "wire 8.5,2.5 10.5,2.5",
    "wire 10.5,2.5 10.5,7",
    "wire 10.5,7 8.5,7",
    "wire 8.5,7 8.5,2.5",
    "text 9.1,6.5 R",
    "text 9.1,3 S",
    "text 9.7,4.75 latch",
    "wire 10.5,4.75 12,4.75",
    "terminal 12,4.75 @right Q");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Three equal resistors divide $V_{CC}$ into thirds. The upper comparator compares THRESHOLD with the upper tap, the lower comparator compares TRIGGER with the lower tap:

$$V_H = \tfrac23\,V_{CC}, \qquad V_L = \tfrac13\,V_{CC} \tag{1}$$

The CONTROL pin is the upper tap. Forcing a voltage $v_{ctl}$ on it moves both thresholds, because the divider below it still halves what it is given:

$$V_H = v_{ctl}, \qquad V_L = \tfrac12\,v_{ctl} \tag{2}$$

The two comparators drive the latch:

$$v_{trg} < V_L \;\Rightarrow\; Q = 1 \quad (\text{set}), \qquad v_{thr} > V_H \;\Rightarrow\; Q = 0 \quad (\text{reset}) \tag{3}$$

Between the two thresholds neither comparator speaks, and $Q$ **keeps its value**: memory (chapter 12.4). If both speak at once, the model lets the set win. When $Q = 0$ the transistor at the bottom conducts and discharges whatever capacitor is on its collector; when $Q = 1$ it is off. The next chapters use exactly that.

**A Schmitt trigger.** Tie THRESHOLD and TRIGGER together. The input rising above $V_H$ resets the latch, the input falling below $V_L$ sets it, and between them nothing happens: hysteresis of width $V_H - V_L$ (chapter 10.8) with no external feedback. The output is inverted: high for a low input.

## Compute

The latch as a function of its two inputs and its previous value, with the thresholds as arguments.

```ndsharp
double Vcc = 9;
int Latch(int q, double thr, double trg, double vh, double vl) => trg < vl ? 1 : thr > vh ? 0 : q;
```

### The two thresholds, measured

Drive the tied inputs with a slow ramp up and back down, for three voltages on the CONTROL pin: the open one ($\tfrac23 V_{CC} = 6$ V), 3 V and 8 V. The input values where the output switches are the thresholds.

```ndsharp
var vctl = new[] { 3.0, 6.0, 8.0 };
var up = Linspace(0, Vcc, 1801);
var sweep = Concat(up, up.Reverse().ToArray());
var Q = new int[3][];
var measuredH = new double[3];
var measuredL = new double[3];
for (int j = 0; j < 3; j++)
{
    double vh = vctl[j], vl = vctl[j]/2;
    int q = 0;
    Q[j] = new int[sweep.Length];
    for (int n = 0; n < sweep.Length; n++)
    {
        q = Latch(q, sweep[n], sweep[n], vh, vl);
        Q[j][n] = q;
    }
    var fall = Enumerable.Range(0, sweep.Length - 1).Where(n => Q[j][n + 1] < Q[j][n]).ToArray();
    var rise = Enumerable.Range(0, sweep.Length - 1).Where(n => Q[j][n + 1] > Q[j][n]).ToArray();
    measuredH[j] = sweep[fall[0] + 1];
    measuredL[j] = sweep[rise[^1] + 1];
}
for (int j = 0; j < 3; j++)
    Console.WriteLine($"{vctl[j]:F4}  {measuredH[j]:F4}  {vctl[j]/2:F4}  {measuredL[j]:F4}");
NewFigure();
Plot(up, Q[1][..1801].Map(v => (double)v), Blue, 2, label: "input rising");
Plot(up.Reverse().ToArray(), Q[1][1801..].Map(v => v - 0.04), Orange, 2, label: "input falling");
XLabel("input voltage (V)"); YLabel("output Q"); Title("The output follows a different path up and down");
Legend();
ShowFigure();
```

```text
3.0000  3.0050  1.5000  1.4950
6.0000  6.0050  3.0000  2.9950
8.0000  8.0050  4.0000  3.9950
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### Against a single threshold

A slow sine of 3.2 V amplitude around 4.5 V with a fast ripple of 0.6 V on top, for two seconds. A plain comparator with its threshold at 4.5 V and the 555 as a Schmitt trigger look at the same signal.

```ndsharp
var t = Linspace(0, 2, 8001);
var v = t.Map(x => 4.5 + 3.2*Sin(2*PI*x) + 0.6*Sin(2*PI*200*x));
var single = v.Map(x => x > 4.5 ? 1 : 0);
var trigger = new int[t.Length];
int state = 0;
for (int n = 0; n < t.Length; n++)
{
    state = Latch(state, v[n], v[n], 2.0/3*Vcc, 1.0/3*Vcc);
    trigger[n] = state;
}
int Edges(int[] x) => Enumerable.Range(0, x.Length - 1).Count(n => x[n + 1] != x[n]);
var edges = new[] { Edges(single), Edges(trigger) };
Console.WriteLine("edges = " + string.Join(" ", edges));
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(t, v, "#8c8c8c"); Plot(new[] { 0.0, 2 }, new[] { 6.0, 6 }, Orange); Plot(new[] { 0.0, 2 }, new[] { 3.0, 3 }, Orange); Plot(new[] { 0.0, 2 }, new[] { 4.5, 4.5 }, Blue);
YLabel("input (V)"); Title("A noisy input and the thresholds");
Subplot(2, 1, 2); Plot(t, single.Map(x => x + 1.2), Blue, 1); Plot(t, trigger.Map(x => (double)x), Orange, 2);
XLabel("time (s)"); Title("Plain comparator (upper) and 555 (lower)");
ShowFigure();
```

```text
edges = 97 3
```

![Figure 3](lesson.cs_images/cell-009-1.png)

## Check

The measured thresholds are (2) for each control voltage, and the noise that makes the plain comparator chatter leaves the 555 with one edge for each crossing of the whole band.

```ndsharp
Check(Enumerable.Range(0, 3).Max(j => Abs(measuredH[j] - vctl[j])) < 0.01, "(2), upper");
Check(Enumerable.Range(0, 3).Max(j => Abs(measuredL[j] - vctl[j]/2)) < 0.01, "(2), lower");
Check(edges[0] > 10, "the plain comparator chatters");
Check(edges[1] == 3, "one clean edge for each crossing");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The timer is a divider that fixes two thresholds at one third and two thirds of the supply, two comparators that watch them and a latch that remembers which one was crossed last. Everything that follows (a pulse, a clock) is that loop plus a capacitor.

## Limits

- The comparators are **ideal**: no offset, no delay, no input current. Chapter 12.12 gives them some.
- The priority when both comparators speak at once is an assumption of the model. Parts differ; the datasheet decides.
- The RESET pin, which forces the output low whatever the comparators say, is not modelled.
- The supply is constant. The thresholds follow it, as (1) says, and that will be useful.

## Exercises

1. With $V_{CC} = 12$ V and the CONTROL pin open, what are the thresholds?
2. The CONTROL pin is held at 5 V. What are they now, and how wide is the hysteresis?
3. What is the largest peak ripple, on a slow signal, that the 555 as a Schmitt trigger ignores at $V_{CC} = 9$ V?

### Solutions

```ndsharp
Console.WriteLine($"1.  {2.0/3*12:F0} V and {1.0/3*12:F0} V");
Console.WriteLine($"2.  {5.0:F1} V and {5.0/2:F1} V, hysteresis {5.0/2:F1} V");
Console.WriteLine($"3.  half the hysteresis, {(2.0/3 - 1.0/3)*Vcc/2:F1} V");
```

```text
1.  8 V and 4 V
2.  5.0 V and 2.5 V, hysteresis 2.5 V
3.  half the hysteresis, 1.5 V
```

## Summary

- The 555 is a divider (thresholds at $\tfrac13$ and $\tfrac23$ of the supply), two comparators, a latch and a discharge transistor.
- With the two inputs tied it is a Schmitt trigger; the CONTROL pin moves both thresholds together.

**Next:** [chapter 12.10](../10-the-monostable/lesson.m.md).
