# 12.11 The astable

**Question.** I want a square wave of a chosen frequency, and of a chosen duty cycle, with no input at all. How do the same two thresholds produce it from two resistors and a capacitor?

**You need:** [chapter 12.9](../09-inside-the-555/lesson.m.md), [chapter 12.10](../10-the-monostable/lesson.m.md) and [chapter 12.8](../08-the-clock/lesson.m.md). **You get:** the period and the duty cycle in closed form; why a 555 astable cannot go below 50 % duty; the diode that fixes it; and a simulation that agrees with the formulas.

## The circuit

The capacitor is tied to THRESHOLD and TRIGGER together (the Schmitt trigger of chapter 12.9). Two resistors in series connect it to the supply, and the node between them is the discharge pin.

| Symbol | Meaning | Value |
|---|---|---|
| $R_1,\ R_2$ | the two timing resistors; $R_1$ from the supply to the discharge pin, $R_2$ from there to the capacitor | |
| $C$ | timing capacitor | |
| $t_H,\ t_L$ | time the output is high and low | |
| $T,\ f,\ D$ | period, frequency, duty cycle | |

While the output is high the discharge transistor is off and the capacitor charges through $R_1 + R_2$. When it reaches $\tfrac23 V_{CC}$ the output falls, the transistor conducts and the capacitor discharges through $R_2$ alone. When it reaches $\tfrac13 V_{CC}$ the output rises again. No trigger is needed: the capacitor oscillates between the two thresholds.

```ndsharp
Schematic("The astable",
    "terminal 0,8.5 @left V_{CC}",
    "wire 0,8.5 3,8.5",
    "wire 3,8.5 6,8.5",
    "wire 6,8.5 6,7",
    "resistor 3,8.5 3,5.2 R_1",
    "resistor 3,5.2 3,2.8 R_2",
    "capacitor 3,2.8 3,0.5 C",
    "ground 3,0.5",
    "dot 3,5.2",
    "dot 3,2.8",
    "wire 3,5.2 5,5.2",
    "wire 3,2.8 5,2.8",
    "wire 5,1 7,1",
    "wire 7,1 7,7",
    "wire 7,7 5,7",
    "wire 5,7 5,1",
    "text 6,4 555",
    "wire 6,1 6,0.5",
    "ground 6,0.5",
    "wire 7,4 8.5,4",
    "terminal 8.5,4 @right OUT");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Between the two thresholds the capacitor follows an exponential towards a target. Charging, from $\tfrac13 V_{CC}$ towards $V_{CC}$ with time constant $(R_1+R_2)C$, until $\tfrac23 V_{CC}$:

$$t_H = (R_1+R_2)\,C\,\ln\frac{V_{CC} - \tfrac13 V_{CC}}{V_{CC} - \tfrac23 V_{CC}} = \ln 2\,(R_1+R_2)\,C \tag{1}$$

Discharging, from $\tfrac23 V_{CC}$ towards 0 with time constant $R_2 C$, until $\tfrac13 V_{CC}$:

$$t_L = R_2\,C\,\ln\frac{\tfrac23 V_{CC}}{\tfrac13 V_{CC}} = \ln 2\; R_2\,C \tag{2}$$

Both are independent of $V_{CC}$. The period, the frequency and the duty cycle follow:

$$T = \ln 2\,(R_1 + 2R_2)\,C, \qquad f = \frac{1.44}{(R_1+2R_2)\,C}, \qquad D = \frac{t_H}{T} = \frac{R_1+R_2}{R_1+2R_2} \tag{3}$$

Since $R_1 + R_2 > R_2$ the duty cycle is **always above 50 %**, and it approaches 50 % only for $R_1 \ll R_2$.

**With a diode** across $R_2$, pointing from the discharge pin to the capacitor, the charge current bypasses $R_2$ (an ideal diode, with no voltage drop):

$$t_H = \ln 2\; R_1\,C, \qquad t_L = \ln 2\; R_2\,C, \qquad D = \frac{R_1}{R_1+R_2} \tag{4}$$

and $D$ can be anything between 0 and 1.

## Compute

The function advances the capacitor with the exact exponential step, with the time constant and the target given by the state of the latch: charge through $R_1+R_2$ (or $R_1$ with the diode) when the output is high, discharge through $R_2$ when it is low. The step is a fixed fraction of the formula's period, and `meas` reads the frequency and the duty cycle from the rising edges, discarding the first, longer, cycle which starts from an empty capacitor.

```ndsharp
double Vcc = 9;
int Latch(int q, double thr, double trg, double vh, double vl) => trg < vl ? 1 : thr > vh ? 0 : q;
(double[] t, double[] vc, int[] q) Astable(double R1, double R2, double C, double Vcc, bool diode, int ncyc, int per)
{
    double T = Log(2)*(diode ? R1 + R2 : R1 + 2*R2)*C;
    int N = ncyc*per; double dt = T/per;
    var t = new double[N]; var vc = new double[N]; var q = new int[N];
    double v = 0; int s = 0;
    for (int n = 0; n < N; n++)
    {
        t[n] = (n + 1)*dt;
        s = Latch(s, v, v, 2.0/3*Vcc, 1.0/3*Vcc);
        if (s == 1) { double tau = diode ? R1*C : (R1 + R2)*C; v = v + (Vcc - v)*(1 - Exp(-dt/tau)); }
        else v = v*Exp(-dt/(R2*C));
        vc[n] = v; q[n] = s;
    }
    return (t, vc, q);
}
(double f, double d) Meas(int[] q, double dt)
{
    var idx = Enumerable.Range(0, q.Length - 1).Where(n => q[n + 1] > q[n]).Select(n => n + 1).ToArray();
    double f = 1/((double)(idx[^1] - idx[0])/(idx.Length - 1)*dt);
    double d = (double)q[idx[0]..idx[^1]].Sum()/(idx[^1] - idx[0]);
    return (f, d);
}
```

### One oscillator

$R_1 = 1$ kΩ, $R_2 = 10$ kΩ, $C = 10$ µF: (3) gives $f = 6.86$ Hz and a duty cycle of 52.4 %.

```ndsharp
double R1 = 1e3, R2 = 10e3, C = 10e-6;
int per = 400;
var (t, vc, q) = Astable(R1, R2, C, Vcc, false, 8, per);
double dt = t[1] - t[0];
var (f, d) = Meas(q, dt);
Console.WriteLine($"f = {f:F3} Hz (formula {1/(Log(2)*(R1 + 2*R2)*C):F3}),  duty = {d:F3} (formula {(R1 + R2)/(R1 + 2*R2):F3})");
double T = 1/f;
int mCount = t.Count(x => x <= 4*T);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(t[..mCount], vc[..mCount], Blue, 2);
Plot(new[] { 0.0, 4*T }, new[] { 6.0, 6 }, "#8c8c8c"); Plot(new[] { 0.0, 4*T }, new[] { 3.0, 3 }, "#8c8c8c");
YLabel("capacitor (V)"); Title("The capacitor swings between the two thresholds");
Subplot(2, 1, 2); Plot(t[..mCount], q[..mCount].Map(x => x*Vcc), Orange, 2);
XLabel("time (s)"); YLabel("output (V)");
ShowFigure();
```

```text
f = 6.853 Hz (formula 6.870),  duty = 0.524 (formula 0.524)
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### Three oscillators

Frequency from (3) for three combinations, from a few hertz to a few hundred hertz.

```ndsharp
var Rs1 = new[] { 1e3, 10e3, 4.7e3 }; var Rs2 = new[] { 10e3, 10e3, 47e3 }; var Cs = new[] { 10e-6, 1e-6, 0.1e-6 };
var fm = new double[3]; var dm = new double[3]; var ff = new double[3];
for (int j = 0; j < 3; j++)
{
    var r = Astable(Rs1[j], Rs2[j], Cs[j], Vcc, false, 8, per);
    (fm[j], dm[j]) = Meas(r.q, r.t[1] - r.t[0]);
    ff[j] = 1/(Log(2)*(Rs1[j] + 2*Rs2[j])*Cs[j]);
    Console.WriteLine($"{Rs1[j]/1e3,5:F1} k  {Rs2[j]/1e3,5:F1} k  {Cs[j]*1e6,6:F2} uF   f = {fm[j],9:F3} Hz  (formula {ff[j],9:F3})");
}
```

```text
  1.0 k   10.0 k   10.00 uF   f =     6.853 Hz  (formula     6.870)
 10.0 k   10.0 k    1.00 uF   f =    47.851 Hz  (formula    48.090)
  4.7 k   47.0 k    0.10 uF   f =   145.805 Hz  (formula   146.170)
```

### The duty cycle, with and without the diode

$R_2 = 10$ kΩ and $R_1$ from 1 kΩ to 100 kΩ, the diode being ideal.

```ndsharp
var ratio = new[] { 0.1, 0.5, 1, 2, 5, 10 };
R2 = 10e3; C = 1e-6;
var d1 = new double[6]; var d2 = new double[6];
for (int j = 0; j < 6; j++)
{
    double R1x = ratio[j]*R2;
    var a = Astable(R1x, R2, C, Vcc, false, 8, per); d1[j] = Meas(a.q, a.t[1] - a.t[0]).d;
    var b = Astable(R1x, R2, C, Vcc, true, 8, per); d2[j] = Meas(b.q, b.t[1] - b.t[0]).d;
}
var x = Logspace(-1, 1, 200);
NewFigure();
Semilogx(x, x.Map(u => (u + 1)/(u + 2)*100), Blue, 2, label: "(3)");
Semilogx(x, x.Map(u => u/(u + 1)*100), Orange, 2, label: "(4), diode");
Semilogx(ratio, d1.Map(u => u*100), Blue, 0, "o", label: "simulation");
Semilogx(ratio, d2.Map(u => u*100), Orange, 0, "o");
XLabel("R_1 / R_2"); YLabel("duty cycle (%)"); Title("Without the diode the duty cycle stays above 50 %");
Legend();
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-011-1.png)

## Check

Simulated frequencies agree with (3) within 1.5 %, duty cycles within two points of (3) and (4), and without the diode no duty cycle falls below 50 %.

```ndsharp
Check(Enumerable.Range(0, 3).Max(j => Abs(fm[j]/ff[j] - 1)) < 0.015, "frequency (3)");
Check(Enumerable.Range(0, 3).Max(j => Abs(dm[j] - (Rs1[j] + Rs2[j])/(Rs1[j] + 2*Rs2[j]))) < 0.02, "duty (3)");
Check(Enumerable.Range(0, 6).Max(j => Abs(d1[j] - (ratio[j] + 1)/(ratio[j] + 2))) < 0.02, "duty (3), sweep");
Check(Enumerable.Range(0, 6).Max(j => Abs(d2[j] - ratio[j]/(ratio[j] + 1))) < 0.02, "duty (4)");
Check(d1.Min() > 0.5, "above 50 percent");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The capacitor charges through $R_1+R_2$ and discharges through $R_2$ between the same two thresholds, so $f = 1.44/((R_1+2R_2)C)$ and $D = (R_1+R_2)/(R_1+2R_2)$, both independent of the supply. The duty cycle cannot be below 50 %; a diode across $R_2$ removes the limit.

## Limits

- Ideal comparators, ideal transistor, ideal diode (no 0.6 V drop, which in reality shifts the duty cycle) and a capacitor without leakage.
- The discharge transistor is assumed to hold the pin at exactly 0 V; the output stage and its load do not enter the timing.
- The numbers are those of the model. A real part adds delay and offsets: chapter 12.12.

## Exercises

1. Choose $R_2$ and $C$ for a clock of 1 kHz with $R_1 = 1$ kΩ and $C = 100$ nF.
2. What duty cycle does that give?
3. With the diode, what $R_1$ and $R_2$ give a 1 kHz square wave at 50 % with $C = 100$ nF?

### Solutions

```ndsharp
double C1 = 100e-9, R1a = 1e3;
double R2a = (1/(Log(2)*1000*C1) - R1a)/2;
Console.WriteLine($"1.  R2 = {R2a/1e3:F2} kOhm");
Console.WriteLine($"2.  D = {(R1a + R2a)/(R1a + 2*R2a)*100:F1} %");
double Rb = 1/(Log(2)*1000*C1)/2;
Console.WriteLine($"3.  R1 = R2 = {Rb/1e3:F2} kOhm");
```

```text
1.  R2 = 6.71 kOhm
2.  D = 53.5 %
3.  R1 = R2 = 7.21 kOhm
```

## Summary

- The astable makes the capacitor oscillate between $\tfrac13$ and $\tfrac23$ of the supply: $T = \ln 2\,(R_1+2R_2)\,C$.
- The duty cycle is $(R_1+R_2)/(R_1+2R_2)$, always above 50 %; a diode across $R_2$ gives $R_1/(R_1+R_2)$.
- Frequency and duty cycle do not depend on the supply.

**Next:** [chapter 12.12](../12-beyond-the-formulas/lesson.m.md).
