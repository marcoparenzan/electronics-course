# 3.6 Resonance and Q

**Question.** A radio must pick one station at 1 MHz out of many spaced 9 kHz apart. Can a coil and a capacitor do it, and how good must they be?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md). **You get:** resonance, bandwidth and the quality factor.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L$ | coil | 250 µH |
| $C$ | tuning capacitor | chosen for 1 MHz |
| $R$ | losses of the coil, in series | chosen by $Q$ |
| $\omega_0$ | resonance frequency | $1/\sqrt{LC}$ |
| $Q$ | quality factor | $\omega_0 L/R$ |

```ndsharp
Schematic("A series resonant circuit",
    "acsource 0,3 0,0 @left V",
    "resistor 0,3 2.5,3 R",
    "inductor 2.5,3 5,3 L",
    "capacitor 5,3 5,0 C",
    "wire 5,0 0,0",
    "voltage 6.5,2.6 6.5,0.4 v_C");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### The impedance

$$Z(\omega) = R + j\left(\omega L - \frac{1}{\omega C}\right) \tag{1}$$

The two reactances are opposite. They cancel at

$$\omega_0 = \frac{1}{\sqrt{LC}} \tag{2}$$

where $Z = R$, the smallest value: the current is largest.

### Sharpness

Put $\omega = \omega_0(1 + \delta)$ with small $\delta$. Then $\omega L - 1/(\omega C) \approx 2\omega_0 L\,\delta$, so

$$\frac{I(\omega)}{I(\omega_0)} = \frac{1}{1 + j\,2Q\delta}, \qquad Q = \frac{\omega_0 L}{R} = \frac{1}{\omega_0 C R} \tag{3}$$

The current falls by $\sqrt2$ (half power) when $2Q\delta = \pm1$. The width between those two points is

$$\Delta f = \frac{f_0}{Q} \tag{4}$$

### The voltages inside

At resonance the capacitor voltage is $I_0/(\omega_0 C) = Q V$: it is $Q$ times larger than the source. The coil's voltage is equal and opposite.

### The parallel circuit

A coil and capacitor side by side do the dual: at resonance the impedance is **largest**, and the current from the source smallest, while a current $Q$ times larger circulates between them.

## Compute

```ndsharp
var j = Complex.ImaginaryOne;
double L = 250e-6, f0 = 1e6;
var w0 = 2 * PI * f0;
var C = 1 / (w0*w0 * L);                        // from (2)
var df = 9e3;                                   // station spacing
Console.WriteLine($"C = {C:G5} F");
```

```text
C = 1.0132E-10 F
```

```ndsharp
var f = Linspace(0.94e6, 1.06e6, 1201);
var mhz = f.Map(x => x / 1e6);
int[] Qs = { 20, 100, 300 };
string[] colors = { Blue, Orange, Black };
NewFigure();
for (int k = 0; k < 3; k++)
{
    var Rk = w0 * L / Qs[k];
    var Z = f.Map(x => Rk + j * (2 * PI * x * L - 1 / (2 * PI * x * C)));
    Plot(mhz, Z.Map(z => Rk / z.Magnitude), colors[k], 2, label: $"Q = {Qs[k]}");
}
Plot(new[] { 1 + df / 1e6, 1 + df / 1e6 }, new double[] { 0, 1 }, Black, style: ":", label: "the neighbours");
Plot(new[] { 1 - df / 1e6, 1 - df / 1e6 }, new double[] { 0, 1 }, Black, style: ":");
Legend("upper right");
XLabel("frequency (MHz)"); YLabel("current, relative to the peak"); Title("Sharper with higher Q");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

```ndsharp
foreach (var Qk in Qs)
{
    var Rk = w0 * L / Qk;
    var other = Rk / (Rk + j * (2 * PI * (f0 + df) * L - 1 / (2 * PI * (f0 + df) * C))).Magnitude;
    Console.WriteLine($"Q = {Qk,3}: bandwidth {f0/Qk/1000:F1} kHz, neighbour station reduced to {100*other:F1}%");
}
```

```text
Q =  20: bandwidth 50.0 kHz, neighbour station reduced to 94.1%
Q = 100: bandwidth 10.0 kHz, neighbour station reduced to 48.7%
Q = 300: bandwidth 3.3 kHz, neighbour station reduced to 18.3%
```

## Check

**First:** bandwidth (4) against the exact half-power points found numerically. **Second:** the circuit solver and $v_C = QV$ at resonance. **Third:** simulate in time and watch the amplitude grow.

```ndsharp
var Q = 100;
var R = w0 * L / Q;

double Half(double x) => R / (R + j * (2 * PI * x * L - 1 / (2 * PI * x * C))).Magnitude - 1 / Sqrt(2);

var low = FindRoot(Half, 0.97e6, f0);
var high = FindRoot(Half, f0, 1.03e6);
Check(Abs((high - low) / (f0 / Q) - 1) < 1e-3, "bandwidth");

var lib = CircuitAc(new[] { "V1 a 0 1", $"R1 a b {R:G12}", $"L1 b c {L:G12}", $"C1 c 0 {C:G12}" }, f0);
var vc = lib.NodeVoltages["c"][0];
Check(Abs(vc.Magnitude - Q) < 1e-6, "voltage multiplies by Q");

var sim = CircuitTran(new[] { "V1 a 0 sin(0,1,1meg)", $"R1 a b {R:G12}", $"L1 b c {L:G12}", $"C1 c 0 {C:G12}" }, 5e-9, 300e-6);
var vout = sim.NodeVoltages["c"];
var peak = vout[^401..].Max();
Console.WriteLine($"amplitude after {300} cycles: {peak:F1} V, steady value {Q} V");
Check(Abs(peak - Q) / Q < 0.02, "simulation");
Console.WriteLine("all checks passed");
```

```text
amplitude after 300 cycles: 100.0 V, steady value 100 V
all checks passed
```

```ndsharp
var every = Find(vout.Length, k => k % 12 == 0);
NewFigure();
Plot(sim.Time.At(every).Map(x => x * 1e6), vout.At(every), Blue);
XLabel("time (us)"); YLabel("capacitor voltage (V)"); Title("Q = 100: it takes about Q cycles to build up");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-010-1.png)

### Answer

One tuned circuit with $Q$ = 100 lets the neighbour station through at 49%: not enough. $Q$ = 300 reduces it to 18%. Radios use several tuned circuits, or move all stations to one fixed frequency and filter there.

## Limits

- **Coil losses rise with frequency**, so $Q$ is not constant; real air or ferrite coils give 50 to 300.
- **The load across the circuit lowers $Q$** (chapter 1.4 in another form).
- **High $Q$ also means slow**: the circuit needs about $Q$ cycles to follow a change.
- Formula (3) is an approximation near resonance.

## Exercises

1. A circuit resonates at 10 kHz with $L$ = 10 mH. Which $C$?
2. With $R$ = 20 Ω, what is its $Q$ and bandwidth?
3. With 1 V in, what is the capacitor voltage at resonance?

### Solutions

```ndsharp
var Cx = 1 / (Pow(2 * PI * 1e4, 2) * 10e-3);
Console.WriteLine($"1.  {1e9*Cx:F1} nF");
var Qx = 2 * PI * 1e4 * 10e-3 / 20;
Console.WriteLine($"2.  Q = {Qx:F1}, {1e4/Qx:F0} Hz");
Console.WriteLine($"3.  {Qx:F1} V");
```

```text
1.  25.3 nF
2.  Q = 31.4, 318 Hz
3.  31.4 V
```

## Summary

- $\omega_0 = 1/\sqrt{LC}$.
- $Q = \omega_0 L/R$; bandwidth $f_0/Q$.
- At resonance the voltages on L and C are $Q$ times the source.

**Next:** [chapter 3.7](../07-decibels-and-logarithmic-scales/lesson.m.md) gives a scale on which such curves become readable.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The radio numbers are made up for this lesson.
