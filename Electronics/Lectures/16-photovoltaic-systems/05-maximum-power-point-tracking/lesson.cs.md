# 16.5 Maximum power point tracking

**Question.** How does a converter find the maximum without knowing the curve?

**You need:** [chapter 15.4](../../15-power-electronics/04-boost-and-buck-boost/lesson.m.md) and [chapter 16.3](../03-from-cell-to-module/lesson.m.md). **You get:** perturb and observe, and incremental conductance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_b$ | output of the boost | 60 V |
| $D$ | duty cycle | the control variable |
| $\Delta D$ | step | 0.005 |
| $G$ | irradiance | 1000, then 500, then 800 W/m² |

```ndsharp
Schematic("Module, boost converter, fixed output voltage",
    "box 0,0 0,2 PV",
    "wire 0,2 1,2",
    "inductor 1,2 3,2 L",
    "diode 4,2 5.5,2 D",
    "wire 3,2 4,2",
    "switch 3,2 3,0 S",
    "capacitor 5.5,2 5.5,0 C",
    "wire 5.5,2 7,2",
    "vsource 7,2 7,0 V_b",
    "wire 0,0 7,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

An ideal boost with fixed output imposes on its input, on average,

$$v_{pv} = (1 - D)V_b \tag{1}$$

so moving $D$ moves the point on the curve. At the maximum $dP/dV = 0$, that is

$$\frac{dI}{dV} = -\frac{I}{V} \tag{2}$$

**Perturb and observe**: change $D$; if power rose keep going, otherwise turn back. **Incremental conductance**: compare the two sides of (2) and stand still when they agree.

The converter settles far faster than the tracker steps, so each step uses (1) directly: the *averaged* time scale of chapter 15.8.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// single-diode model written in the diode voltage vd, so that nothing has to be solved: ns cells, irradiance G (W/m2), cell temperature Tc (C)
(double[] V, double[] I) PvCurve(double G, double Tc, double ns)
{
    var Isc = 9.5 + 0.0047*(Tc - 25);
    var Voc = ns*(0.645 - 0.0021*(Tc - 25));
    double Rs = ns*0.004, Rsh = ns*5;
    var a = 1.2*ns*1.380649e-23*(Tc + 273.15)/1.602176634e-19;
    var I0 = (Isc - Voc/Rsh)/(Exp(Voc/a) - 1);
    var Iph = Isc*G/1000;
    var vd = Linspace(-1, Voc + 1, 4000);
    var i = vd.Map(x => Iph - I0*(Exp(x/a) - 1) - x/Rsh);
    return (vd.Map(i, (x, c) => x - c*Rs), i);
}
```

```ndsharp
double Vb = 60, dD = 0.005;
var N = 300;
var curves = new double[] { 1000, 500, 800 }.Map(G => PvCurve(G, 25, 60));
var best = curves.Map(c => c.V.Map(c.I, (a, b) => a*b).Max());
```

### Perturb and observe

```ndsharp
double D = 0.4, direction = 1, Pold = 0;
double[] po = Zeros(N), vpo = Zeros(N);
for (int k = 0; k < N; k++)
{
    var (cv, ci) = curves[k/100];
    var v = (1 - D)*Vb;
    var i = Interp(v, cv, ci);
    var P = v*i;
    po[k] = P; vpo[k] = v;
    if (P < Pold) direction = -direction;
    Pold = P;
    D = D + direction*dD;
}
```

### Incremental conductance

```ndsharp
double D2 = 0.4, vold = 0, iold = 0;
double[] ic = Zeros(N), vic = Zeros(N);
for (int k = 0; k < N; k++)
{
    var (cv, ci) = curves[k/100];
    var v = (1 - D2)*Vb;
    var i = Interp(v, cv, ci);
    ic[k] = v*i; vic[k] = v;
    double dv = v - vold, di = i - iold;
    var up = 0;                                  // up: raise the voltage
    if (Abs(dv) < 1e-9)
    {
        if (Abs(di) > 0.02) up = Sign(di);
    }
    else
    {
        var e = di/dv + i/v;
        if (Abs(e) > 0.02) up = Sign(e);
    }
    vold = v; iold = i;
    D2 = D2 - up*dD;
}
```

```ndsharp
NewFigure(6.2, 5.2);
var ideal = Arange(N).Map(k => best[(int)k/100]);
var steps = Arange(1, N + 1);
Subplot(2, 1, 1); Plot(steps, ideal, "#8c8c8c", style: "--", label: "available"); Plot(steps, po, Orange, 2, label: "P and O"); Plot(steps, ic, Blue, label: "inc. conductance"); YLabel("W"); Title("Power found by the two trackers"); Legend();
Subplot(2, 1, 2); Plot(steps, vpo, Orange); Plot(steps, vic, Blue); YLabel("V"); XLabel("step");
ShowFigure();
var steady = Find(N, k => k % 100 >= 39);
var total = steady.Sum(k => ideal[k]);
var efficiency = new[] { steady.Sum(k => po[k])/total, steady.Sum(k => ic[k])/total };
Console.WriteLine($"efficiency = {Show(efficiency)}");
```

![Figure 2](lesson.cs_images/cell-012-1.png)

```text
efficiency = [0.9995 0.9998]
```

## Check

Once settled, both collect more than 99% of the available power.

```ndsharp
Check(efficiency.All(e => e > 0.99), "tracking");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

By trying: it moves, measures and compares. The price is a small oscillation around the maximum and a delay after changes.

## Limits

- **Partial shade** (chapter 16.4) gives two peaks: these methods find only the nearest; a periodic sweep is needed.
- Noise in the measurements is ignored.

## Exercises

1. Duty cycle for 31.5 V?
2. Effect of a larger step?
3. Why can P and O go the wrong way under changing light?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1 - 31.5/60:F3}");
Console.WriteLine("2.  faster, with a larger oscillation");
Console.WriteLine("3.  it credits to its step a change due to the sun");
```

```text
1.  0.475
2.  faster, with a larger oscillation
3.  it credits to its step a change due to the sun
```

## Summary

- MPPT: hill climbing on the power curve.

**Next:** [chapter 16.6](../06-batteries/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
