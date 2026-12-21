# 16.9 Power quality and protection

**Question.** What must an inverter do when the grid disappears?

**You need:** [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) and [chapter 16.8](../08-the-grid-connected-inverter/lesson.m.md). **You get:** harmonics, reactive power and the detection of an island.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $S$ | inverter rating | 5 kVA |
| $P_L$ | local load, parallel RLC | 3 kW |
| $Q_f, f_0$ | its quality factor and resonance | 1, 50 Hz |
| limits | invented for the lesson | 0.85 to 1.1 of 230 V, 47.5 to 51.5 Hz |

```ndsharp
Schematic("Inverter, local load and the grid breaker",
    "isource 0,0 0,2 inverter",
    "wire 0,2 2,2",
    "resistor 2,2 2,0 R",
    "wire 2,2 3.5,2",
    "inductor 3.5,2 3.5,0 L",
    "wire 3.5,2 5,2",
    "capacitor 5,2 5,0 C",
    "switch 5,2 7,2 grid",
    "vsource 7,2 7,0 e",
    "wire 0,0 7,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

With harmonics $I_h$ and a sinusoidal voltage,

$$THD = \frac{\sqrt{\sum_{h>1}I_h^2}}{I_1}, \qquad PF = \frac{P}{S} = \frac{\cos\varphi_1}{\sqrt{1+THD^2}} \tag{1}$$

The rating limits $\sqrt{P^2+Q^2} \le S$.

If the breaker opens, the inverter goes on feeding the load: an **island**. It injects current in phase with the voltage, so voltage and frequency settle at

$$V = V_0\frac{P_{inv}}{P_L}, \qquad f = f_0 \tag{2}$$

If both stay within limits, nothing notices. **Frequency drift** adds a phase $\theta = k(f-50)$ to the current. The load needs $\varphi_Z(f) = -\theta$, with $\tan\varphi_Z = Q_f(f_0/f - f/f_0)$; when $k > 2Q_f/f_0$ the point 50 Hz becomes unstable.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double[] h = [1, 3, 5, 7];
double[] inverter = [1, 0.02, 0.02, 0.01];
double[] rectifier = [1, 0.80, 0.50, 0.25];          // invented, a capacitor-input supply

double Thd(double[] a) => Sqrt(a[1..].Sum(x => x*x))/a[0];

var THD = new[] { Thd(inverter), Thd(rectifier) };
var PF = THD.Map(x => 1/Sqrt(1 + x*x));
Console.WriteLine($"THD = {Show(THD)}");
Console.WriteLine($"PF = {Show(PF)}");
```

```text
THD = [0.0300 0.9760]
PF = [0.9996 0.7157]
```

```ndsharp
var t = Linspace(0, 0.04, 800);

double[] Wave(double[] a) => t.Map(x => a.Map(h, (ak, hk) => ak*Sin(hk*(2*PI*50*x))).Sum());

var ms = t.Map(x => 1e3*x);
NewFigure();
Plot(ms, Wave(inverter), Blue, 2, label: "inverter");
Plot(ms, Wave(rectifier), Orange, 2, label: "rectifier load");
XLabel("time (ms)"); YLabel("current (per unit)"); Legend(); Title("Same fundamental, different distortion");
ShowFigure();
var p = Linspace(0, 5, 200);
NewFigure();
Plot(p, p.Map(x => Sqrt(Max(25 - x*x, 0))), Blue, 2);
XLabel("P (kW)"); YLabel("largest Q (kvar)"); Title("Capability of a 5 kVA inverter");
ShowFigure();
var Qat4 = Sqrt(25 - 4*4);
Console.WriteLine($"Qat4 = {Qat4:G6}");
```

![Figure 2](lesson.cs_images/cell-007-1.png)

![Figure 3](lesson.cs_images/cell-007-2.png)

```text
Qat4 = 3
```

### The non-detection zone

```ndsharp
var ratios = Linspace(0.6, 1.4, 81);
var freqs = Linspace(45, 55, 101);
var hidden = freqs.Map(f0 => ratios.Map(r => r >= 0.85 - 1e-9 && r <= 1.1 + 1e-9 && f0 >= 47.5 - 1e-9 && f0 <= 51.5 + 1e-9 ? 1.0 : 0.0));
NewFigure();
Image(hidden, 0.6, 1.4, 45, 55);
XLabel("P inverter / P load"); YLabel("load resonance (Hz)"); Title("Bright: the island is not detected by limits alone");
ShowFigure();
```

![Figure 4](lesson.cs_images/cell-009-1.png)

### Frequency drift

```ndsharp
double Qf = 1, f50 = 50;
var cycles = 25;
var hist = new[] { Full(cycles, double.NaN), Full(cycles, double.NaN) };
for (int s = 0; s < 2; s++)
{
    var k = s*0.08;                                   // rad per Hz
    var f = 50.01;
    for (int n = 0; n < cycles; n++)
    {
        hist[s][n] = f;
        var tn = Tan(k*(f - 50))/Qf;
        f = f50*(tn + Sqrt(tn*tn + 4))/2;
        if (f > 51.5)                             // the protection opens
        {
            if (n < cycles - 1) hist[s][n + 1] = f;
            break;
        }
    }
}
NewFigure();
var cycle = Arange(1, cycles + 1);
var seen = Find(hist[1], x => !double.IsNaN(x));
Plot(cycle, hist[0], "#8c8c8c", 2, label: "no drift");
Plot(cycle.At(seen), hist[1].At(seen), Orange, 2, label: "with drift");
Plot(cycle, Full(cycles, 51.5), Blue, style: "--", label: "trip level");
XLabel("cycle"); YLabel("Hz"); YLim(49.5, 53); Legend(); Title("A small error grows until the protection trips");
ShowFigure();
var tripped = Find(hist[1], x => x > 51.5);
var tripCycle = tripped[0] + 1;
Console.WriteLine($"tripCycle = {tripCycle}");
```

![Figure 5](lesson.cs_images/cell-011-1.png)

```text
tripCycle = 9
```

## Check

A matched load hides the island from the limits, and the drift method pushes the frequency out.

```ndsharp
Check(Abs(THD[0] - 0.03) < 1e-9 && PF[0] > 0.999 && PF[1] < 0.75, "(1)");
Check(Abs(Qat4 - 3) < 1e-9, "capability");
Check(hist[0].Max(x => Abs(x - 50)) < 0.02, "island hidden");
Check(tripped.Length > 0 && tripCycle < 20, "detected");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Stop, within a short time. Limits on voltage and frequency catch mismatched islands; matched ones need an active method.

## Limits

- Real limits and times are set by the grid code of the country; those here are invented.
- Grid codes also ask the opposite: to **stay connected** through short dips.

## Exercises

1. $PF$ of a current with 10% THD in phase?
2. Island voltage when the inverter gives 80% of the load power?
3. Why is the drift harmless with the grid connected?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1/Sqrt(1.01):F4}");
Console.WriteLine($"2.  {230*0.8:F0} V");
Console.WriteLine("3.  the grid holds the frequency at 50 Hz");
```

```text
1.  0.9950
2.  184 V
3.  the grid holds the frequency at 50 Hz
```

## Summary

- Clean current, limited rating, and no islands.

**Next:** [chapter 16.10](../10-a-year-of-energy/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
