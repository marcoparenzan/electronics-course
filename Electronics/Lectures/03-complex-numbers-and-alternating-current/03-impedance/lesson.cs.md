# 3.3 Impedance

**Question.** A 50 Hz supply of 230 V feeds a lamp through a capacitor. What current flows, and why is no heat made in the capacitor?

**You need:** [chapter 3.2](../02-eulers-formula-and-phasors/lesson.m.md) (phasors) and [chapter 2.1](../../02-circuits-with-memory/01-the-capacitor/lesson.m.md). **You get:** one law for resistors, capacitors and inductors.

## The circuit

The lamp is taken as a 100 Ω resistor. 230 V is the effective value (chapter 3.5): the amplitude is $230\sqrt2$.

| Symbol | Meaning | Unit |
|---|---|---|
| $Z$ | impedance: ratio of phasors $\tilde V/\tilde I$ | Ω |
| $\mathrm{Re}\,Z = R$ | resistance | Ω |
| $\mathrm{Im}\,Z = X$ | reactance | Ω |
| $Y = 1/Z$ | admittance | S |

```ndsharp
Schematic("A lamp fed through a capacitor",
    "acsource 0,3 0,0 @left V",
    "capacitor 0,3 3,3 C",
    "current 3,3 4.5,3 i",
    "lamp 4.5,3 4.5,0 @left R",
    "wire 4.5,0 0,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### One law

With phasors, $d/dt$ is $j\omega$. So:

$$\text{resistor: } \tilde V = R\,\tilde I \qquad \text{capacitor: } \tilde I = j\omega C\,\tilde V \qquad \text{inductor: } \tilde V = j\omega L\,\tilde I$$

All three are $\tilde V = Z\tilde I$, **Ohm's law**, with

$$Z_R = R, \qquad Z_C = \frac{1}{j\omega C} = -\frac{j}{\omega C}, \qquad Z_L = j\omega L \tag{1}$$

Because the laws are linear and the same, everything of part 1 holds again: series and parallel, dividers, Thévenin, nodal analysis, with complex numbers.

### Lead and lag

The angle of $Z$ is the angle by which the voltage leads the current. For a capacitor it is $-90°$: the **current leads**. For an inductor $+90°$: the current lags.

### Why there is no heat

The instantaneous power is $p = v\,i$. For a capacitor $i$ is a quarter of a period ahead of $v$: the product is a sine of twice the frequency, positive half the time and negative half the time. The capacitor takes energy and gives it back. Its average is zero.

### The circuit

In series:

$$\tilde I = \frac{\tilde V}{R + 1/(j\omega C)}, \qquad \lvert \tilde I\rvert = \frac{V}{\sqrt{R^2 + 1/(\omega C)^2}} \tag{2}$$

## Compute

A capacitor of 10 µF.

```ndsharp
var j = Complex.ImaginaryOne;
double Vpk = 230 * Sqrt(2), f = 50;
var w = 2 * PI * f;
double C = 10e-6, R = 100;
var Zc = 1 / (j * w * C);                   // (1), ohm
var Z = R + Zc;
var I = Vpk / Z;                            // (2), amplitude and phase
Console.WriteLine($"Zc = {Zc.Real:F4} {Zc.Imaginary:+0.0000;-0.0000}j ohm");
Console.WriteLine($"|I| = {I.Magnitude:F3} A, leading the voltage by {I.Phase*180/PI:F1} degrees");
Console.WriteLine($"rms {I.Magnitude/Sqrt(2):F3} A, lamp power {R*I.Magnitude*I.Magnitude/2:F1} W");
```

```text
Zc = 0.0000 -318.3099j ohm
|I| = 0.975 A, leading the voltage by 72.6 degrees
rms 0.689 A, lamp power 47.5 W
```

```ndsharp
var t = Linspace(0, 40e-3, 801);
var v = t.Map(x => Vpk * Cos(w * x));
var i = t.Map(x => I.Magnitude * Cos(w * x + I.Phase));
var vc = t.Map(x => (I * Zc * Complex.Exp(j * w * x)).Real);
var pc = vc.Map(i, (a, b) => a * b);
var ms = t.Map(x => 1000 * x);

NewFigure(6.2, 5.2);
Subplot(2, 1, 1);
Plot(ms, v.Map(x => x / 100), Blue, 2, label: "supply voltage, in hundreds of V");
Plot(ms, i, Orange, 2, label: "current, A");
Legend(); YLim(-4, 6); Title("The current comes first");
Subplot(2, 1, 2);
Plot(ms, pc, Black, 2);
YLabel("power in the capacitor (W)"); XLabel("time (ms)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

## Check

**First:** the average power of the capacitor over whole periods must be zero, and the lamp's must be $R\lvert I\rvert^2/2$. **Second:** simulate the circuit in time and compare the steady part with the phasor. The start-up transient lasts $RC = 1$ ms, so after two periods it is gone.

```ndsharp
var T = 1 / f;
var tk = Linspace(0, T, 1001);
var ik = tk.Map(x => I.Magnitude * Cos(w * x + I.Phase));
var vck = tk.Map(x => (I * Zc * Complex.Exp(j * w * x)).Real);
Check(Abs(Trapz(vck.Map(ik, (a, b) => a * b), tk) / T) < 1e-9 * I.Magnitude * Vpk, "capacitor power");
Check(Abs(Trapz(ik.Map(a => R * a * a), tk) / T - R * I.Magnitude * I.Magnitude / 2) < 1e-9 * R * I.Magnitude * I.Magnitude, "lamp power");

var sim = CircuitTran(new[] { $"V1 a 0 sin(0,{Vpk:G10},50)", "C1 a b 10u", "R1 b 0 100" }, 1e-5, 0.1);
var last = Find(sim.Time, x => x > 0.08);
var ir = sim.Currents["R1"].At(last);
var expect = sim.Time.At(last).Map(x => I.Magnitude * Sin(w * x + I.Phase));
Check(Abs(ir.Map(expect, (a, b) => a - b)).Max() < 1e-3, "simulation");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

The `sin` source starts at zero and follows a sine; the phasor calculation used a cosine, so the same phase shift applies to the current.

### Answer

About 0.69 A effective, leading by 73 degrees. The capacitor makes no heat because it returns every joule it takes. This is why capacitive droppers power some small LEDs. They are not isolated from the mains: **dangerous to touch**.

## Limits

- **Real capacitors have resistance** and make a little heat (chapter 3.8).
- **At switch-on** an empty capacitor can draw a large current (chapter 2.3); droppers need a resistor in series.
- **A lamp is not a fixed resistance** (chapter 1.2).
- **Mains work needs rated parts** and training.

## Exercises

1. What is the impedance of 100 mH at 50 Hz?
2. At which frequency do 1 µF and 1 kΩ have equal magnitude?
3. Find the impedance of 100 Ω in parallel with 10 µF at 1 kHz.

### Solutions

```ndsharp
Console.WriteLine($"1.  {(j*2*PI*50*0.1).Magnitude:F1} ohm, inductive");
Console.WriteLine($"2.  {1/(2*PI*1e3*1e-6):F1} Hz");

Complex Par(Complex a, Complex b) => a * b / (a + b);

var q = Par(100, 1 / (j * 2 * PI * 1000 * 10e-6));
Console.WriteLine($"3.  {q.Magnitude:F2} ohm at {q.Phase*180/PI:F1} degrees");
```

```text
1.  31.4 ohm, inductive
2.  159.2 Hz
3.  15.72 ohm at -81.0 degrees
```

## Summary

- $\tilde V = Z\tilde I$ for R, C, L.
- $Z_C = 1/(j\omega C)$, $Z_L = j\omega L$.
- Ideal C and L take no average power.

**Next:** [chapter 3.4](../04-ac-analysis/lesson.m.md) gives the whole method to a computer.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The lamp and capacitor values are made up for this lesson.
