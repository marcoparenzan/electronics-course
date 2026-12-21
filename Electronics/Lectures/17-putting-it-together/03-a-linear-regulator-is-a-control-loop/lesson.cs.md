# 17.3 A linear regulator is a control loop

**Question.** Why does the datasheet of a regulator care about the output capacitor?

**You need:** [chapter 5.7](../../05-diodes/07-workshop-a-linear-power-supply/lesson.m.md) and [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md). **You get:** reference, error amplifier and pass transistor seen as a loop, with its load steps.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{ref}$ | reference | 5 V |
| $\beta$ | divider | 5/12, output 12 V |
| $A_0, f_a$ | error amplifier | 1000, 10 kHz |
| $g_m$ | pass transistor | 5 A/V |
| $C, r_e$ | output capacitor and its series resistance | 10 µF, 0 or 0.3 Ω |

```ndsharp
Schematic("Series regulator",
    "terminal 0,2 V_{in}",
    "wire 0,2 1,2",
    "box 1,2 3,2 pass",
    "wire 3,2 5,2",
    "resistor 5,2 5,0.5 R1",
    "resistor 5,0.5 5,-1.5 R2",
    "wire 5,2 7,2",
    "capacitor 7,2 7,0 C",
    "resistor 7,0 7,-1.5 r_e",
    "wire 7,2 8.5,2",
    "resistor 8.5,2 8.5,-1.5 load",
    "box 2,0.5 3.6,0.5 A",
    "wire 3.6,0.5 5,0.5",
    "wire 2.8,0.85 2.8,1.6",
    "terminal 1,0.5 V_{ref}",
    "wire 1,0.5 2,0.5",
    "wire 0,-1.5 8.5,-1.5",
    "ground 5,-1.5");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The amplifier compares a fraction $\beta$ of the output with the reference and drives the pass transistor, which behaves as a follower: $i = g_m(v_g - v_o)$. The loop gain is

$$L(s) = \frac{A_0\beta}{1 + s/\omega_a}\cdot\frac{g_mZ(s)}{1 + g_mZ(s)}, \qquad Z = R_L \parallel \left(r_e + \frac1{sC}\right) \tag{1}$$

Two poles (amplifier and output) give a phase that approaches $-180^\circ$: a small margin, hence ringing. The series resistance of the capacitor adds a **zero** at $1/r_eC$ that returns phase.

The static output is

$$V_o = \frac{A_0V_{ref}\,g_mR}{1 + g_mR(1 + A_0\beta)} \tag{2}$$

for an ideal follower driven by $v_g = A_0(V_{ref} - \beta V_o)$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Vref = 5, beta = 5.0/12, A0 = 1000, wa = 2*PI*10e3, gm = 5, C = 10e-6;
var f = Logspace(2, 8, 600);
var s = f.Map(x => 2*PI*Complex.ImaginaryOne*x);

Complex LoopGain(Complex p, double R, double re)
{
    var Z = 1/(1/R + p*C/(1 + p*re*C));
    return A0*beta/(1 + p/wa)*gm*Z/(1 + gm*Z);
}
```

```ndsharp
double R = 24;
var fc = new double[2];
var PM = new double[2];
var mag = new double[2][];
var phases = new double[2][];
var series = new[] { 0, 0.3 };
for (int m = 0; m < 2; m++)
{
    var T = s.Map(p => LoopGain(p, R, series[m]));
    var ph = Degrees(CumSum(Arange(T.Length).Map(k => k == 0 ? T[0].Phase : (T[(int)k]/T[(int)k - 1]).Phase)));
    var i = Find(T.Length, k => T[k].Magnitude < 1)[0];
    fc[m] = f[i];
    PM[m] = 180 + ph[i];
    mag[m] = Db(T);
    phases[m] = ph;
}
Console.WriteLine($"crossover_kHz = [{fc[0]/1e3:F4} {fc[1]/1e3:F4}]");
Console.WriteLine($"PM = {Show(PM)}");
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Semilogx(f, mag[0], Orange, 2, label: "no series resistance"); Semilogx(f, mag[1], Blue, 2, label: "0.3 ohm"); YLabel("dB"); Title("Loop gain"); Legend();
Subplot(2, 1, 2); Semilogx(f, phases[0], Orange, 2); Semilogx(f, phases[1], Blue, 2); YLabel("degrees"); XLabel("Hz");
ShowFigure();
```

```text
crossover_kHz = [583.8175 2496.4845]
PM = [8.8071 89.7450]
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### Load steps

```ndsharp
// load 24 ohm (0.5 A), then 12 ohm (1 A), then back
(double[] T, double[] V) Regulator(double re)
{
    var dt = 20e-9;
    var N = 40000;
    var t = Arange(N).Map(k => k*dt);
    double vc = 12.0, v = 12.0;
    var vg = 12 + 0.5/gm;
    var vo = new double[N];
    for (int k = 0; k < N; k++)
    {
        var tk = t[k];
        double R = 1e-4 < tk && tk < 4e-4 ? 12 : 24;
        v = (vc + re*gm*vg)/(1 + re/R + re*gm);       // follower current and capacitor branch solved together
        if (vg < v)
            v = vc/(1 + re/R);                        // the follower cannot take current back
        var ip = Max(gm*(vg - v), 0);
        vc = vc + dt*(ip - v/R)/C;
        vg = vg + dt*wa*(Min(Max(A0*(Vref - beta*v), 0), 18) - vg);
        vo[k] = v;
    }
    return (t, vo);
}

var (_, v0) = Regulator(0);
var (t, v3) = Regulator(0.3);
var us = t.Map(x => 1e6*x);
NewFigure();
Plot(us, v0, Orange, label: "no series resistance");
Plot(us, v3, Blue, 2, label: "0.3 ohm");
XLabel("time (us)"); YLabel("V"); Title("Load from 0.5 A to 1 A and back"); Legend();
ShowFigure();
var dip = new[] { v0.Min(), v3.Min() };
Console.WriteLine($"dip = {Show(dip)}");
```

![Figure 3](lesson.cs_images/cell-009-1.png)

```text
dip = [11.9408 11.9118]
```

```ndsharp
var Vo24 = v3[3999];
var Vo12 = v3[17999];

double Formula(double load) => A0*Vref*gm*load/(1 + gm*load*(1 + A0*beta));

var static_ = new[] { Formula(24), Formula(12) };
var load_regulation_percent = 100*(static_[0] - static_[1])/static_[0];
Console.WriteLine($"Vo24 = {Vo24:F4}");
Console.WriteLine($"Vo12 = {Vo12:F4}");
Console.WriteLine($"static_ = {Show(static_)}");
Console.WriteLine($"load_regulation_percent = {load_regulation_percent:F4}");
```

```text
Vo24 = 11.9710
Vo12 = 11.9708
static_ = [11.9710 11.9708]
load_regulation_percent = 0.0020
```

## Check

The series resistance improves the margin, and the simulation settles on the static values of (2).

```ndsharp
Check(PM[1] > PM[0] + 20, "(1)");
Check(Max(Abs(Vo24 - static_[0]), Abs(Vo12 - static_[1])) < 0.003, "(2)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Because the capacitor is part of the loop: its value places a pole and its series resistance a zero. The same circuit can ring with one capacitor and behave with another. The resistance is not free: at a load step the output also jumps by about $r_e\,\Delta I$, visible in the plot.

## Limits

- Ideal follower and one-pole amplifier; no current limit, no input ripple.
- Real low-dropout regulators have a different pass stage and are even more sensitive.

## Exercises

1. Frequency of the zero with 0.3 Ω and 10 µF?
2. Dissipation at 1 A from 18 V?
3. Efficiency?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1/(2*PI*0.3*C)/1e3:F0} kHz");
Console.WriteLine($"2.  {(18 - 12)*1} W");
Console.WriteLine($"3.  {100.0*12/18:F0} %");
```

```text
1.  53 kHz
2.  6 W
3.  67 %
```

## Summary

- A regulator is a feedback loop: judge it by its margin.

**Next:** [chapter 17.4](../04-photovoltaic-plant-part-1/lesson.m.md).

**Further reading** (not consulted while writing this lesson). B. Cordell, *Designing Audio Power Amplifiers*, McGraw-Hill, 2011.
