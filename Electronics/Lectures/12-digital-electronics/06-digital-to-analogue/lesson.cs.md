# 12.6 Digital to analogue

**Question.** How do resistors of only two values turn a binary number into a voltage, and how precise must they be?

**You need:** [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md) and [chapter 12.5](../05-counters-and-state-machines/lesson.m.md). **You get:** the R-2R ladder, solved, and its errors from mismatch.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | bits | 8 |
| $V_{ref}$ | reference | 2.56 V |
| $R, 2R$ | | 10 kΩ, 20 kΩ |

```ndsharp
Schematic("R-2R ladder, three bits shown",
    "resistor -0.8,2 -0.8,0 @left 2R",
    "ground -0.8,0",
    "wire -0.8,2 1,2",
    "resistor 1,2 3,2 R",
    "resistor 3,2 5,2 R",
    "resistor 1,2 1,0 2R",
    "resistor 3,2 3,0 2R",
    "resistor 5,2 5,0 2R",
    "terminal 1,0 @below b_0",
    "terminal 3,0 @below b_1",
    "terminal 5,0 @below b_2",
    "wire 5,2 6.5,2",
    "terminal 6.5,2 @right v_o");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Looking down the ladder from any node, the resistance is always $2R$ to either side: each node halves what comes from the previous one. By superposition

$$v_o = V_{ref}\sum_{k=0}^{N-1} \frac{b_k}{2^{N-k}} = V_{ref}\frac{D}{2^N} \tag{1}$$

One step is the **LSB**, $V_{ref}/2^N$. Two measures of error:

$$DNL_D = \frac{v_D - v_{D-1}}{LSB} - 1, \qquad INL_D = \frac{v_D - v_D^{ideal}}{LSB} \tag{2}$$

A $DNL$ below $-1$ means the output **goes down** when the code goes up.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
int N = 8;
double Vref = 2.56;
var LSB = Vref/256;

string[] Ladder(int D, double[] rs, double[] rb, double Vref, int N)
{
    var lines = new List<string> { $"R0 n0 0 {rs[N - 1]:G9}" };
    for (int k = 0; k < N; k++)
    {
        var bit = (D >> k) & 1;
        lines.Add($"V{k+1} b{k} 0 {Vref*bit:G9}");
        lines.Add($"R{k+1} b{k} n{k} {rb[k]:G9}");
        if (k < N - 1) lines.Add($"R{20+k} n{k} n{k+1} {rs[k]:G9}");
    }
    return lines.ToArray();
}
```

```ndsharp
Seed(4);
var series = Full(N, 10e3);
var shunt = Full(N, 20e3);
series[N - 1] = 20e3;
var r1 = series.Map(Randn(N), (s, g) => s*(1 + 0.01*g));
var r2 = shunt.Map(Randn(N), (s, g) => s*(1 + 0.01*g));
var codes = Enumerable.Range(0, 256).ToArray();
var v = codes.Map(D => CircuitDc(Ladder(D, series, shunt, Vref, N)).NodeVoltages["n7"]);
var w = codes.Map(D => CircuitDc(Ladder(D, r1, r2, Vref, N)).NodeVoltages["n7"]);
var dnl = Diff(w).Map(x => x/LSB - 1);
var inl = w.Map(codes, (x, code) => (x - code*LSB)/LSB);
```

```ndsharp
var axis = codes.Map(c => (double)c);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(axis, inl, Blue, 2); YLabel("INL (LSB)"); Title("1% resistors in an 8-bit ladder");
Subplot(2, 1, 2); Plot(axis[1..], dnl, Orange); YLabel("DNL (LSB)"); XLabel("code");
ShowFigure();
var worstINL = Abs(inl).Max();
Console.WriteLine($"worstINL = {worstINL:F4}");
var worstDNL = Abs(dnl).Max();
Console.WriteLine($"worstDNL = {worstDNL:F4}");
var code = ArgMax(Abs(dnl)) + 1;
Console.WriteLine($"code = {code}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
worstINL = 0.6483
worstDNL = 1.0847
code = 128
```

## Check

The ideal ladder gives (1) for all 256 codes, and the largest step error is at a major carry.

```ndsharp
Check(v.Map(codes, (x, c) => Abs(x - c*LSB)).Max() < 1e-6, "(1)");
Check(worstDNL > 0.2 && worstDNL < 4, "mismatch visible");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Each node halves the contribution of the previous bit. Errors of 1% are already of the order of an LSB at 8 bits: precision, not topology, limits the converter.

## Limits

- **The bit switches have resistance**, not included.
- The output needs a buffer: its source resistance is $R$.

## Exercises

1. LSB of a 12-bit converter with 3.3 V?
2. Resistor matching needed for 12 bits, roughly?
3. Output impedance of the ladder?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e6*3.3/4096:F0} uV");
Console.WriteLine($"2.  better than 1/2^12 = {100.0/4096:F3}%");
Console.WriteLine("3.  R, whatever the code");
```

```text
1.  806 uV
2.  better than 1/2^12 = 0.024%
3.  R, whatever the code
```

## Summary

- R-2R: two values, binary weights.
- DNL below $-1$ means non-monotonic.

**Next:** [chapter 12.7](../07-analogue-to-digital/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
