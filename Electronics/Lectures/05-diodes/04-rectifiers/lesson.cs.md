# 5.4 Rectifiers

**Question.** 12 V of alternating voltage must feed a 100 Ω load with direct current. How big must the capacitor be?

**You need:** [chapter 5.3](../03-newtons-method/lesson.m.md) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md). **You get:** half wave, bridge, ripple and the diode current peaks.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $v_s$ | 50 Hz sine, amplitude $\hat V$ | 17 V (12 V rms) |
| $C$ | reservoir capacitor | 2200 µF |
| $R_L$ | load | 100 Ω |
| $\Delta V$ | ripple, peak to peak | |

```ndsharp
Schematic("Half-wave rectifier",
    "acsource 0,3 0,0 @left v_s",
    "diode 0,3 3,3 D",
    "capacitor 3,3 3,0 @left C",
    "resistor 5,3 5,0 R_L",
    "wire 3,3 5,3",
    "wire 0,0 5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

```ndsharp
Schematic("Bridge rectifier: two diodes conduct at a time",
    "acsource 0,3.8 0,2.6 @left v_s",
    "wire 0,3.8 3,3.8",
    "wire 0,2.6 5,2.6",
    "diode 3,3.8 3,6 @left D_1",
    "diode 5,2.6 5,6 D_2",
    "diode 3,0 3,3.8 @left D_3",
    "diode 5,0 5,2.6 D_4",
    "wire 3,6 9,6",
    "wire 3,0 9,0",
    "capacitor 7,6 7,0 @left C",
    "resistor 9,6 9,0 R_L");
```

![Figure 2](lesson.cs_images/cell-003-1.svg)

## Equations

### Half wave

The diode conducts only when the source is above the capacitor. The output peak is $\hat V - V_D$ (one diode drop). Between peaks the capacitor alone feeds the load:

$$v(t) = V_p\,e^{-(t - t_p)/(R_L C)} \tag{1}$$

With a small ripple, one peak per period $T = 1/f$:

$$\Delta V \approx \frac{I_L}{f C}, \qquad I_L \approx \frac{V_p}{R_L} \tag{2}$$

### Bridge

Both half waves are used: **two** diode drops, but two peaks per period,

$$\Delta V \approx \frac{I_L}{2 f C} \tag{3}$$

### Where the recharge starts

The capacitor meets the source again when

$$V_p\,e^{-(t-t_p)/(R_LC)} = \lvert v_s(t)\rvert - V_D \tag{4}$$

which we solve numerically. All the charge lost in a half period comes back in the short time between that instant and the next peak: the diode current is a narrow, tall pulse.

## Compute

```ndsharp
double Vhat = 17, f = 50, C = 2200e-6, RL = 100;
var half = CircuitTran(new[] { "V1 a 0 sin(0,17,50)", "D1 a p", "C1 p 0 2200u", "R1 p 0 100" }, 2e-5, 0.1);
var bridge = CircuitTran(new[] { "V1 a b sin(0,17,50)", "D1 a p", "D2 b p", "D3 0 a", "D4 0 b", "C1 p 0 2200u", "R1 p 0 100" }, 2e-5, 0.1);
var vh = half.NodeVoltages["p"];
var vb = bridge.NodeVoltages["p"];
var late = Find(half.Time, t => t > 0.06);
var rippleH = vh.At(late).Max() - vh.At(late).Min();
var rippleB = vb.At(late).Max() - vb.At(late).Min();
Console.WriteLine($"half wave: peak {vh.At(late).Max():F2} V, ripple {rippleH:F2} V");
Console.WriteLine($"bridge:    peak {vb.At(late).Max():F2} V, ripple {rippleB:F2} V");
```

```text
half wave: peak 16.20 V, ripple 1.31 V
bridge:    peak 15.38 V, ripple 0.60 V
```

```ndsharp
var msH = half.Time.Map(t => 1000 * t);
var msB = bridge.Time.Map(t => 1000 * t);
NewFigure();
Plot(msH, half.Time.Map(t => Vhat * Abs(Sin(2 * PI * f * t))), "#b3b3b3", label: "|source|");
Plot(msH, vh, Orange, 2, label: "half wave");
Plot(msB, vb, Blue, 2, label: "bridge");
Legend("lower center"); XLabel("time (ms)"); YLabel("V"); Title("Output voltage");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-007-1.png)

```ndsharp
var i = bridge.Currents["D1"];
var il = bridge.Voltages["R1"].Map(v => v / RL);
NewFigure();
Plot(msB.At(late), i.At(late), Blue, 2, label: "one diode");
Plot(msB.At(late), il.At(late), Orange, 2, label: "load");
Legend(); XLabel("time (ms)"); YLabel("current (A)"); Title("The diode works in short pulses");
ShowFigure();
Console.WriteLine($"peak diode current {i.At(late).Max():F2} A, load current {il.At(late).Average():F3} A");
```

![Figure 4](lesson.cs_images/cell-008-1.png)

```text
peak diode current 2.58 A, load current 0.151 A
```

## Check

**A second model**, by hand: constant drop, (1) and (4). **And** conservation of charge: over one period the capacitor gets back what it gives, so the two conducting paths together deliver the average load current.

```ndsharp
var tau = RL * C;

double Model(double Vp, double Vd, double Vhat, double f, double tau, int halves)
{
    var tp = 1 / (4 * f);
    double g(double t) => Vp * Exp(-(t - tp) / tau) - (Vhat * Abs(Sin(2 * PI * f * t)) - Vd);
    var following = tp + 1 / (halves * f);
    var t1 = FindRoot(g, following - 1 / (4 * f), following);
    return Vp - Vp * Exp(-(t1 - tp) / tau);
}

var mh = Model(vh.At(late).Max(), Vhat - vh.At(late).Max(), Vhat, f, tau, 1);
var mb = Model(vb.At(late).Max(), Vhat - vb.At(late).Max(), Vhat, f, tau, 2);
Console.WriteLine($"hand model: {mh:F2} V and {mb:F2} V");
Check(Abs(mh / rippleH - 1) < 0.15, "half wave model");
Check(Abs(mb / rippleB - 1) < 0.15, "bridge model");

var period = Find(bridge.Time, t => t > 0.08 && t <= 0.1);
var i2 = bridge.Currents["D2"];
Check(Abs(i.At(period).Map(i2.At(period), (a, b) => a + b).Average() / il.At(period).Average() - 1) < 0.01, "charge");
Console.WriteLine("all checks passed");
```

```text
hand model: 1.32 V and 0.63 V
all checks passed
```

### Answer

With 2200 µF and a bridge the ripple is well under a volt on about 15 V; a half-wave circuit needs about twice the capacitance for the same ripple.

## Limits

- **A real transformer has resistance** that lowers the peaks and lengthens the pulses.
- **The first charge** draws a much larger current than the steady pulses.
- **Capacitors have series resistance** that heats with the ripple current.

## Exercises

1. Estimate (3) for our bridge.
2. Capacitance for 0.2 V ripple?
3. Reverse voltage that a diode of the half-wave circuit must stand?

### Solutions

```ndsharp
var I = vb.At(late).Max() / RL;
Console.WriteLine($"1.  {I/(2*f*C):F2} V (an upper estimate)");
Console.WriteLine($"2.  about {1e6*I/(2*f*0.2):F0} uF");
Console.WriteLine($"3.  {late.Max(k => vh[k] - Vhat*Sin(2*PI*f*half.Time[k])):F1} V, about twice the amplitude");
```

```text
1.  0.70 V (an upper estimate)
2.  about 7690 uF
3.  32.5 V, about twice the amplitude
```

## Summary

- Capacitor holds the peak, discharges exponentially between peaks.
- $\Delta V \approx I/(fC)$, or $I/(2fC)$ for a bridge.
- Diode currents are pulses many times the load current.

**Next:** [chapter 5.5](../05-zener-clippers-clamps-leds/lesson.m.md) uses diodes to shape and protect.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on power supplies.
