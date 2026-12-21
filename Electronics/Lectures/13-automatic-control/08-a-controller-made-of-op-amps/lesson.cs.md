# 13.8 A controller made of op-amps

**Question.** Which resistors and capacitors give the gains of chapter 13.6?

**You need:** [chapter 10.3](../../10-operational-amplifiers/03-integrator-and-differentiator/lesson.m.md) and [chapter 13.6](../06-tuning-a-pid/lesson.m.md). **You get:** a PID as three op-amp stages and a summer.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $K_p, K_i, K_d$ | from chapter 13.6 | 4.8, 2.65, 2.18 |
| $C$ | both capacitors | 1 µF |

```ndsharp
Schematic("Three inverting stages and an inverting summer",
    "terminal 0,2 @left e",
    "wire 0,2 1,2",
    "wire 1,4 1,0",
    "wire 1,4 2,4",
    "wire 1,0 2,0",
    "wire 1,2 2,2",
    "box 2,4 4,4 -Kp",
    "box 2,2 4,2 -Ki/s",
    "box 2,0 4,0 -Kd s",
    "wire 4,4 5,4",
    "wire 4,0 5,0",
    "wire 4,2 5,2",
    "wire 5,4 5,0",
    "box 5,2 7,2 -sum",
    "terminal 7,2 @right u");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Each term is an inverting amplifier with impedances:

$$P:\ -\frac{R_2}{R_1}, \qquad I:\ -\frac{1}{sR_iC}, \qquad D:\ -sR_dC \tag{1}$$

The inverting summer of equal resistors changes the sign once more:

$$\frac{U}{E} = \frac{R_2}{R_1} + \frac{1}{sR_iC} + sR_dC \tag{2}$$

so $K_p = R_2/R_1$, $K_i = 1/(R_iC)$, $K_d = R_dC$. A resistor $R_s = R_d/20$ in series with the differentiator's capacitor limits its high-frequency gain, the filter of chapter 13.5.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var Kp = 4.8;
double Ki = Kp/1.814, Kd = Kp*0.4534;
var C = 1e-6;
double R2 = 10e3*Kp, Ri = 1/(Ki*C), Rd = Kd/C;
Console.WriteLine($"R2 = {R2/1e3:F1} k, Ri = {Ri/1e3:F0} k, Rd = {Rd/1e6:F2} M");
```

```text
R2 = 48.0 k, Ri = 378 k, Rd = 2.18 M
```

```ndsharp
string[] Net(double Rs) => new[] { "V1 e 0 ac(1,0)",
    "R1 e a 10k", $"R2 a p {10e3*Kp:G9}", "E1 p 0 0 a 1e7",
    $"R3 e b {Ri:G9}", "C1 b i 1u", "E2 i 0 0 b 1e7",
    $"R4 e x {Rs:G9}", "C2 x c 1u", $"R5 c d {Rd:G9}", "E3 d 0 0 c 1e7",
    "R6 p s 10k", "R7 i s 10k", "R8 d s 10k", "R9 s u 10k", "E4 u 0 0 s 1e7" };

var f = Logspace(-3, 2, 400);
var sf = f.Map(v => Complex.ImaginaryOne*2*PI*v);
var a = CircuitAc(Net(1), f);
var b = CircuitAc(Net(Rd/20), f);
Complex[] Ha = a.NodeVoltages["u"], Hb = b.NodeVoltages["u"];
var ideal = sf.Map(s => Kp + Ki/s + Kd*s);
```

```ndsharp
NewFigure();
Loglog(f, Abs(ideal), "#8c8c8c", 4, label: "formula");
Loglog(f, Abs(Ha), Blue, label: "circuit");
Loglog(f, Abs(Hb), Orange, 2, label: "with Rs");
Legend("upper center"); XLabel("frequency (Hz)"); YLabel("gain"); Title("The V shape of a PID");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

## Check

The circuit follows (2); with $R_s$ it departs only at high frequency, where the derivative gain stops growing.

```ndsharp
Check(Arange(f.Length).Max(k => Complex.Abs(Ha[(int)k] - ideal[(int)k])/Complex.Abs(ideal[(int)k])) < 0.01, "(2)");
var low = Find(f, v => v < 0.3);
Check(low.Max(k => Complex.Abs(Hb[k] - ideal[k])/Complex.Abs(ideal[k])) < 0.15, "low frequency");
Check(Complex.Abs(Hb[^1]) < 0.2*Complex.Abs(ideal[^1]), "limited");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

48 kΩ over 10 kΩ for P, 377 kΩ with 1 µF for I, 2.2 MΩ with 1 µF for D.

## Limits

- **Offsets integrate**: a real integrator needs a reset or a large resistor across $C$.
- Large resistors make bias currents matter: use a FET-input op-amp.

## Exercises

1. Change $K_i$ without touching $K_p$?
2. Same gains with 10 µF?
3. High-frequency gain of the D stage with $R_s$?

### Solutions

```ndsharp
Console.WriteLine("1.  change Ri only");
Console.WriteLine($"2.  Ri = {Ri/1e4:F0} k, Rd = {Rd/1e4:F0} k");
Console.WriteLine("3.  Rd/Rs = 20");
```

```text
1.  change Ri only
2.  Ri = 38 k, Rd = 218 k
3.  Rd/Rs = 20
```

## Summary

- One stage per term, one component per gain.

**Next:** [chapter 13.9](../09-state-space/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
