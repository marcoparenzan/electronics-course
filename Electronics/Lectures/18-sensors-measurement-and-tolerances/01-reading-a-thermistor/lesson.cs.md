# 18.1 Reading a thermistor

**Question.** A 10 kΩ thermistor and one resistor make a temperature sensor for a 12-bit converter. Which resistor, how fine a temperature step can the converter see, and what does the current that reads the sensor do to the sensor?

**You need:** [chapter 1.4](../../01-circuits-constant-in-time/04-series-parallel-voltage-divider/lesson.m.md) and [chapter 12.7](../../12-digital-electronics/07-analogue-to-digital/lesson.m.md). **You get:** the resistance of an NTC thermistor against temperature, the best divider and its sensitivity, the temperature error that self-heating adds, the resolution set by the converter, and what a parallel resistor does for linearity.

## The circuit

The thermistor $R_T$ sits between the output and ground, the fixed resistor $R_f$ between the reference and the output; a 12-bit converter reads the output.

| Symbol | Meaning | Value |
|---|---|---|
| $R_0$ | thermistor resistance at $T_0 = 25\,^\circ$C | 10 kΩ |
| $\beta$ | material constant | 3950 K |
| $V_{ref}$ | reference and converter full scale | 3.3 V |
| $R_f$ | fixed resistor | to be chosen |
| $\delta$ | dissipation constant | 2 mW/K |
| $N$ | converter bits | 12 |

None of these numbers comes from a datasheet: they are values **chosen for the lesson**, of the size common for this kind of part.

```ndsharp
Schematic("The thermistor divider",
    "terminal 0,7 @left V_{ref}",
    "wire 0,7 3,7",
    "resistor 3,7 3,4.6 R_f",
    "dot 3,4.6",
    "wire 3,4.6 5.5,4.6",
    "terminal 5.5,4.6 @right ADC",
    "resistor 3,4.6 3,2 R_T",
    "ground 3,2");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

For an NTC thermistor, with $T$ in kelvin, the usual two-parameter model is

$$R_T(T) = R_0\,\exp\!\left[\beta\left(\frac1T - \frac1{T_0}\right)\right] \tag{1}$$

The resistance falls by a large factor over a few tens of degrees. The divider turns it into a voltage:

$$V_{out} = V_{ref}\,\frac{R_T}{R_T + R_f} \tag{2}$$

The sensitivity follows from $dR_T/dT = -\beta R_T/T^2$:

$$S = \frac{dV_{out}}{dT} = -\,\frac{V_{ref}\,\beta}{T^2}\cdot\frac{R_T R_f}{(R_T + R_f)^2} \tag{3}$$

The last factor is largest, equal to $\tfrac14$, when $R_T = R_f$. So at the temperature where the sensor is read best

$$|S|_{max} = \frac{V_{ref}\,\beta}{4\,T^2} \tag{4}$$

A converter with $N$ bits has a step $V_{ref}/2^N$, and the smallest temperature change it can tell apart is

$$\Delta T_{min} = \frac{V_{ref}/2^N}{|S|} \tag{5}$$

The current that reads the sensor heats it: the power $P = V_{out}^2/R_T$ raises the body of the thermistor above its surroundings by $P/\delta$, and the resistance then belongs to the **warmer** body, so

$$T_{body} = T_{amb} + \frac{P(T_{body})}{\delta} \tag{6}$$

which is solved by repeating the substitution.

## Compute

The model (1)-(3) as functions of the temperature in kelvin.

```ndsharp
double R0 = 10e3, T0 = 298.15, beta = 3950, Vref = 3.3, delta = 2e-3;
int nbits = 12;
double Rntc(double T) => R0*Exp(beta*(1/T - 1/T0));
double Divider(double T, double Rf) => Vref*Rntc(T)/(Rntc(T) + Rf);
double Sens(double T, double Rf) => -Vref*beta/(T*T)*Rntc(T)*Rf/Sq(Rntc(T) + Rf);
double Sq(double x) => x*x;
```

### The resistance

Five temperatures, and the curve on a logarithmic axis: it is nearly a straight line, which is what (1) says when $\ln R$ is plotted against $1/T$.

```ndsharp
var Tc = Arange(-20, 80.5, 0.5);
var T = Tc.Map(t => t + 273.15);
foreach (var t in new[] { -20, 0, 25, 50, 80 })
    Console.WriteLine($"{t,5} C  {Rntc(t + 273.15),9:F1} ohm");
NewFigure();
Semilogy(Tc, T.Map(Rntc), Blue, 2);
XLabel("temperature (C)"); YLabel("resistance (ohm)"); Title("A thermistor changes by a factor of 80 in 100 degrees");
ShowFigure();
```

```text
  -20 C   105384.7 ohm
    0 C    33620.6 ohm
   25 C    10000.0 ohm
   50 C     3588.2 ohm
   80 C     1270.3 ohm
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### Which resistor

Five values of $R_f$. A small one favours the warm end, a large one the cold end; $R_f = R_0$ makes the last factor of (3) largest at 25 °C, as (4) says; the factor $1/T^2$ moves the true peak a few degrees lower (about 18 °C on the plot).

```ndsharp
var Rfs = new[] { 2.2, 4.7, 10, 22, 47 }.Map(x => x*1e3);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1);
foreach (var rf in Rfs) Plot(Tc, T.Map(t => Divider(t, rf)), null, 1.5);
YLabel("V_out (V)"); Title("Output voltage for five fixed resistors");
Subplot(2, 1, 2);
string[] names = { "2.2k", "4.7k", "10k", "22k", "47k" };
for (int j = 0; j < 5; j++) { double rf = Rfs[j]; Plot(Tc, T.Map(t => -1000*Sens(t, rf)), null, 1.5, label: names[j]); }
XLabel("temperature (C)"); YLabel("sensitivity (mV/K)"); Legend();
ShowFigure();
double Smax = Vref*beta/(4*T0*T0);
Console.WriteLine($"best sensitivity at 25 C: formula {1000*Smax:F2} mV/K, at Rf = 10k: {-1000*Sens(T0, 10e3):F2} mV/K");
```

![Figure 3](lesson.cs_images/cell-009-1.png)

```text
best sensitivity at 25 C: formula 36.66 mV/K, at Rf = 10k: 36.66 mV/K
```

### What the converter sees, and what the current does

For $R_f = 10$ kΩ, the temperature step (5) of a 12-bit converter at 25 °C, and the self-heating (6) at three ambient temperatures.

```ndsharp
double Rf = 10e3;
double lsb = Vref/Math.Pow(2, nbits);
double dTmin = lsb/Abs(Sens(T0, Rf));
Console.WriteLine($"LSB {1000*lsb:F3} mV -> temperature step {dTmin:F4} K at 25 C");
var rise = new double[3];
var ambient = new[] { 273.15, 298.15, 323.15 };
for (int j = 0; j < 3; j++)
{
    double Tb = ambient[j];
    for (int k = 0; k < 30; k++)
    {
        double r = Rntc(Tb), v = Vref*r/(r + Rf);
        Tb = ambient[j] + v*v/r/delta;
    }
    rise[j] = Tb - ambient[j];
}
Console.WriteLine($"self-heating at 0, 25, 50 C: {rise[0]:F3}  {rise[1]:F3}  {rise[2]:F3} K");
```

```text
LSB 0.806 mV -> temperature step 0.0220 K at 25 C
self-heating at 0, 25, 50 C: 0.096  0.136  0.106 K
```

The converter can tell apart 0.022 K, but reading the sensor already warms it by 0.14 K at 25 °C: **the reading current is a larger error than the converter step**. A smaller reference, a larger $R_f$ or a switched reference that is on only while converting would shrink it; each costs sensitivity or complexity.

### Straightening the curve

A resistor $R_p$ in parallel with the thermistor makes the curve straighter and the sensitivity smaller. The nonlinearity below is the largest distance from the best straight line, as a percentage of the span of the output, between 0 and 50 °C; the first row is no resistor at all (the printed 10¹² Ω stands for infinity) and 32.7 kΩ is the best value found by a scan.

```ndsharp
var Tl = Arange(0, 50.5, 0.5);
var Tk = Tl.Map(t => t + 273.15);
var Gp = new[] { 0, 1/47e3, 1/32.7e3, 1/22e3, 1/10e3 };
var nl = new double[5]; var sl = new double[5];
for (int j = 0; j < 5; j++)
{
    double g = Gp[j];
    var v = Tk.Map(t => { double req = 1/(1/Rntc(t) + g); return Vref*req/(req + Rf); });
    var c = PolyFit(Tl, v, 1);
    var fit = PolyVal(c, Tl);
    nl[j] = Enumerable.Range(0, v.Length).Max(i => Abs(v[i] - fit[i]))/(v.Max() - v.Min())*100;
    sl[j] = c[0]*1000;
    Console.WriteLine($"Rp = {Math.Round(1/Math.Max(g, 1e-12)),7}   nonlinearity {nl[j]:F2} % of span   slope {sl[j],6:F2} mV/K");
}
```

```text
Rp = 1000000000000   nonlinearity 3.92 % of span   slope -34.64 mV/K
Rp =   47000   nonlinearity 2.46 % of span   slope -28.22 mV/K
Rp =   32700   nonlinearity 1.88 % of span   slope -25.98 mV/K
Rp =   22000   nonlinearity 2.70 % of span   slope -22.93 mV/K
Rp =   10000   nonlinearity 4.89 % of span   slope -15.44 mV/K
```

The best parallel resistor halves the nonlinearity (3.9 % to 1.9 % of span) and costs a quarter of the sensitivity. The straightening is modest; a better cure is to **invert (1) in software**.

### Inverting the model

The processor knows $V_{ref}$, $R_f$, $R_0$, $\beta$ and $T_0$. From the converter code it computes $V_{out}$, then $R_T = R_f V_{out}/(V_{ref} - V_{out})$, then

$$T = \left[\frac1{T_0} + \frac1\beta \ln\frac{R_T}{R_0}\right]^{-1} \tag{7}$$

Here the voltage is rounded to the converter step first, so the remaining error is the quantisation alone.

```ndsharp
var vv = Tk.Map(t => Divider(t, Rf));
var Tm = vv.Map(x =>
{
    double q = Math.Round(x/lsb)*lsb, rm = Rf*q/(Vref - q);
    return 1/(1/T0 + Log(rm/R0)/beta) - 273.15;
});
var err = Tm.Map(Tl, (a, b) => a - b);
Console.WriteLine($"largest error after inversion: {err.Select(Abs).Max():F4} K");
NewFigure();
Plot(Tl, err.Map(x => 1000*x), Blue, 1.5);
XLabel("temperature (C)"); YLabel("error (mK)"); Title("Quantisation is the only error left");
ShowFigure();
```

```text
largest error after inversion: 0.0145 K
```

![Figure 4](lesson.cs_images/cell-015-1.png)

## Check

Formula (4) against the model, the resolution, the self-heating, and the straightening.

```ndsharp
Check(Abs(Rntc(T0) - 10e3) < 1e-6, "R at T0");
Check(Abs(-Sens(T0, 10e3) - Smax) < 1e-9, "(4)");
Check(Abs(dTmin - 0.022) < 0.001, "(5)");
Check(Abs(rise[1] - 0.136) < 0.002, "(6)");
Check(nl[2] < nl[0], "a parallel resistor straightens");
Check(Abs(sl[2]) < Abs(sl[0]), "and costs sensitivity");
Check(err.Select(Abs).Max() < 0.03, "(7)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Take $R_f$ equal to the thermistor resistance in the middle of the range, 10 kΩ here: the sensitivity is then $V_{ref}\beta/4T^2 = 36.7$ mV/K at 25 °C and the 12-bit converter sees steps of 0.022 K. The reading current heats the thermistor by 0.14 K, more than that step, so the power in the sensor, not the converter, limits the accuracy; and inverting the model in software straightens the curve better than any resistor.

## Limits

- The $\beta$ model (1) is a **two-parameter** fit: over a wide range the real curve departs from it by tenths of a kelvin, and a three-parameter law is used then. The numbers above are those of the model, not of a part.
- The tolerance of the thermistor ($R_0$ and $\beta$) and of $R_f$ is not applied; it is the subject of chapters 18.4 and 18.5.
- The dissipation constant $\delta$ depends on the mounting, in air or in a liquid, by a large factor; 2 mW/K is a value chosen for the lesson.
- The converter is ideal apart from the step: no offset, gain error, noise or reference drift.

## Exercises

1. With $R_f = 10$ kΩ, what is the sensitivity at 0 °C and at 50 °C? Compare with the plot.
2. How large must $R_f$ be to cut the self-heating at 25 °C to 0.03 K? What does it do to the sensitivity?
3. Redo the inversion for a 10-bit converter. By what factor does the largest error grow?

### Solutions

1. From (3) with $R_T(0\,^\circ C) = 33.6$ kΩ: $S = 30.9$ mV/K, and $S = 24.3$ mV/K at 50 °C (3.6 kΩ). The maximum, 36.7 mV/K, is at 25 °C.
2. The heating is $P/\delta$ with $P = V_{out}^2/R_T$. Solving (6) for several values gives 0.060 K at $R_f = 20$ kΩ, 0.034 K at 30 kΩ and 0.029 K at 33 kΩ, where the sensitivity is 26.2 mV/K: 71 % of the maximum. A larger resistor reduces the heating faster than the sensitivity; $R_f = 1$ kΩ would be worse, 0.46 K, because it puts more voltage across the thermistor. Lowering $V_{ref}$ cuts the heating by its square and the sensitivity only by its first power, and is the better knob when the converter allows it.
3. A 10-bit step is four times larger, so the largest error grows by a factor of four, to about 0.06 K.
