# 12.10 The monostable

**Question.** I press a button once and want one clean pulse of a chosen length, whatever the button does afterwards. How do I get it from a 555, a resistor and a capacitor?

**You need:** [chapter 12.9](../09-inside-the-555/lesson.m.md) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md). **You get:** the pulse width $t = RC\ln 3$, derived and then checked on a simulation of the whole loop; what the trigger can and cannot do while the pulse runs; and the effect of the CONTROL pin.

## The circuit

One resistor $R$ from the supply to the capacitor node, the capacitor $C$ to ground, and that node tied to THRESHOLD and to the discharge pin. The trigger input is a separate pin, idle high.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{CC}$ | supply | 9 V |
| $R,\ C$ | timing resistor and capacitor | 10 kΩ, 10 µF |
| $v_C$ | capacitor voltage | |
| $t_p$ | pulse width | |

At rest the latch is reset, the discharge transistor conducts and holds $v_C$ at 0. A falling trigger below $\tfrac13 V_{CC}$ sets the latch: the output goes high, the transistor lets go, and $v_C$ rises through $R$ until it reaches $\tfrac23 V_{CC}$, where the latch is reset again.

```ndsharp
Schematic("The monostable",
    "terminal 0,7 @left V_{CC}",
    "wire 0,7 3,7",
    "wire 3,7 6,7",
    "wire 6,7 6,6",
    "resistor 3,7 3,4.6 R",
    "capacitor 3,4.6 3,2 C",
    "ground 3,2",
    "dot 3,4.6",
    "wire 3,4.6 5,4.6",
    "terminal 1.5,3.3 @left TRG",
    "wire 1.5,3.3 5,3.3",
    "wire 5,2 7,2",
    "wire 7,2 7,6",
    "wire 7,6 5,6",
    "wire 5,6 5,2",
    "text 6,4 555",
    "wire 6,2 6,1.5",
    "ground 6,1.5",
    "wire 7,4 8.5,4",
    "terminal 8.5,4 @right OUT");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

While the output is high the capacitor charges from 0 towards $V_{CC}$:

$$v_C(t) = V_{CC}\left(1 - e^{-t/RC}\right) \tag{1}$$

The pulse ends when $v_C$ reaches the upper threshold $\tfrac23 V_{CC}$:

$$1 - e^{-t_p/RC} = \tfrac23 \;\Rightarrow\; t_p = RC\ln 3 \approx 1.0986\,RC \tag{2}$$

$V_{CC}$ has disappeared: the capacitor charges towards the supply and the threshold is a fraction of the supply, so the **width does not depend on the supply**. With a voltage $v_{ctl}$ on the CONTROL pin the threshold is $v_{ctl}$, and

$$t_p = RC\ln\frac{V_{CC}}{V_{CC} - v_{ctl}} \tag{3}$$

which does depend on it. The latch is *set-dominant* in the model: while the trigger is held low the output stays high, so the width is the longer of (2) and the time the trigger stays low.

## Compute

One function simulates the whole loop of chapter 12.9 with a capacitor on the discharge pin. The trigger is described by the intervals during which it is held low. The capacitor update is the exact exponential step, so the step $\Delta t$ only limits the resolution of the edges.

```ndsharp
double Vcc = 9;
int Latch(int q, double thr, double trg, double vh, double vl) => trg < vl ? 1 : thr > vh ? 0 : q;
(double[] t, double[] vc, double[] q, double[] trg) Mono(double R, double C, double tend, int N, double[][] pulses, double Vcc)
{
    double dt = tend/N;
    var t = new double[N]; var vc = new double[N]; var q = new double[N]; var trg = new double[N];
    double v = 0; int s = 0;
    for (int n = 0; n < N; n++)
    {
        t[n] = (n + 1)*dt;
        double x = Vcc;
        foreach (var p in pulses) if (t[n] >= p[0] && t[n] < p[1]) x = 0;
        s = Latch(s, v, x, 2.0/3*Vcc, 1.0/3*Vcc);
        v = s == 1 ? v + (Vcc - v)*(1 - Exp(-dt/(R*C))) : 0.0;
        vc[n] = v; q[n] = s; trg[n] = x;
    }
    return (t, vc, q, trg);
}
```

### One pulse

$R = 10$ kΩ and $C = 10$ µF give $RC = 0.1$ s and, by (2), $t_p = 0.1099$ s. A trigger pulse of 10 ms starts it.

```ndsharp
double R = 10e3, C = 10e-6, RC = R*C;
var (t, vc, q, trg) = Mono(R, C, 5*RC, 2500, new[] { new[] { 0.3*RC, 0.4*RC } }, Vcc);
double dt = t[1] - t[0];
double tp = q.Sum()*dt;
Console.WriteLine($"measured {tp:F4} s, formula {RC*Log(3):F4} s");
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(t, vc, Blue, 2);
Plot(new[] { 0.0, 5*RC }, new[] { 6.0, 6 }, "#8c8c8c"); Plot(new[] { 0.0, 5*RC }, new[] { 3.0, 3 }, "#8c8c8c");
YLabel("capacitor (V)"); Title("The capacitor charges until it meets the upper threshold");
Subplot(2, 1, 2); Plot(t, trg, "#8c8c8c", label: "trigger"); Plot(t, q.Map(x => x*Vcc), Orange, 2, label: "output");
XLabel("time (s)"); YLabel("V"); Legend();
ShowFigure();
```

```text
measured 0.1100 s, formula 0.1099 s
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### Width against $R$

The same experiment for five resistors, $C$ unchanged: the width is proportional to $R$, with the slope $C\ln 3$.

```ndsharp
var Rs = new[] { 4.7, 10, 22, 47, 100 }.Map(x => x*1e3);
var widths = new double[5];
for (int j = 0; j < 5; j++)
{
    double RCj = Rs[j]*C;
    var r = Mono(Rs[j], C, 4*RCj, 2000, new[] { new[] { 0.3*RCj, 0.4*RCj } }, Vcc);
    widths[j] = r.q.Sum()*(r.t[1] - r.t[0]);
}
for (int j = 0; j < 5; j++)
    Console.WriteLine($"{Rs[j]/1e3,6:F1} {widths[j]*1000,9:F3} {Rs[j]*C*Log(3)*1000,9:F3}");
NewFigure();
Plot(Rs.Map(x => x/1e3), Rs.Map(x => x*C*Log(3)*1000), "#8c8c8c", 2, label: "formula (2)");
Plot(Rs.Map(x => x/1e3), widths.Map(x => x*1000), Blue, 2, label: "simulation");
XLabel("R (kOhm)"); YLabel("pulse width (ms)"); Title("Width is proportional to R");
Legend();
ShowFigure();
```

```text
   4.7    51.700    51.635
  10.0   110.000   109.861
  22.0   242.000   241.695
  47.0   517.000   516.348
 100.0  1100.000  1098.612
```

![Figure 3](lesson.cs_images/cell-009-1.png)

### What the trigger can and cannot do

Three triggers on the same circuit: one short pulse; two short pulses, the second **during** the output; and a trigger held low for $2RC$, much longer than $t_p$.

```ndsharp
var q1 = Mono(R, C, 4*RC, 4000, new[] { new[] { 0.3*RC, 0.4*RC } }, Vcc).q;
var q2 = Mono(R, C, 4*RC, 4000, new[] { new[] { 0.3*RC, 0.4*RC }, new[] { 0.7*RC, 0.8*RC } }, Vcc).q;
var q3 = Mono(R, C, 4*RC, 4000, new[] { new[] { 0.3*RC, 2.0*RC } }, Vcc).q;
dt = 4*RC/4000;
var wide = new[] { q1.Sum(), q2.Sum(), q3.Sum() }.Map(x => x*dt/RC);
Console.WriteLine("widths in units of RC: " + string.Join(" ", wide.Select(x => x.ToString("F4"))));
```

```text
widths in units of RC: 1.0990 1.0990 1.7000
```

## Check

The measured widths agree with (2) within 1 %; a second trigger during the pulse changes nothing (the circuit is *not retriggerable*); and a trigger held low longer than the pulse sets the width: $2RC - 0.3RC$.

```ndsharp
Check(Enumerable.Range(0, 5).Max(j => Abs(widths[j]/(Rs[j]*C*Log(3)) - 1)) < 0.01, "(2)");
Check(Abs(wide[0] - Log(3)) < 0.01, "one pulse");
Check(Abs(wide[1] - wide[0]) < 0.005, "a second trigger changes nothing");
Check(Abs(wide[2] - 1.7) < 0.01, "a long trigger sets the width");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A falling trigger sets the latch; the capacitor then charges through $R$ and, when it reaches two thirds of the supply, resets it: one pulse of $t_p = RC\ln 3$, independent of the supply, and insensitive to further triggers while it runs.

## Limits

- The trigger must return high **before** the pulse ends, or the output stays high with it (the set-dominant latch of the model). Real parts differ; a differentiating network on the trigger is the usual cure.
- The capacitor is ideal: no leakage. An electrolytic capacitor has a large tolerance and leakage, so long widths are only as good as the capacitor.
- The discharge transistor is assumed to hold $v_C$ at exactly 0 V and to act instantly.
- Resistor and capacitor tolerances are not applied here; chapter 12.12 does it.

## Exercises

1. Choose $R$ for a pulse of 2 s with $C = 100$ µF.
2. What does (3) give for $v_{ctl} = 4$ V with $R = 10$ kΩ, $C = 10$ µF at $V_{CC} = 9$ V?
3. The supply drops from 9 V to 5 V. By how much does the width change with the CONTROL pin open, and with the CONTROL pin fixed at 4 V?

### Solutions

```ndsharp
Console.WriteLine($"1.  R = {2/(100e-6*Log(3))/1e3:F2} kOhm");
Console.WriteLine($"2.  {RC*Log(9.0/(9 - 4)):F4} s");
Console.WriteLine($"3.  open: 0 %;  fixed at 4 V: {(Log(5.0/(5 - 4))/Log(9.0/(9 - 4)) - 1)*100:F1} %");
```

```text
1.  R = 18.20 kOhm
2.  0.0588 s
3.  open: 0 %;  fixed at 4 V: 173.8 %
```

## Summary

- The monostable gives one pulse of $t_p = RC\ln 3 \approx 1.1\,RC$ after a falling trigger.
- The width does not depend on the supply when the CONTROL pin is open, because the threshold follows it.
- It ignores triggers while it runs; a trigger held low makes the pulse as long as the trigger.

**Next:** [chapter 12.11](../11-the-astable/lesson.m.md).
