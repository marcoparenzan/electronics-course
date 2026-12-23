# 24.2 Driving LEDs

**Question.** What resistor lights a red, a green and a blue LED at 20 mA from 3.3 V, 5 V and 12 V, and how much does the current spread when the forward voltage varies by ±0.15 V and the resistor by 1 %? What happens to the current when the LED warms up, with a resistor and without? How much of the supply power goes into light? Two LEDs in parallel on one resistor: do they share? And what duty cycle gives half the *apparent* brightness?

**You need:** [chapter 5.2](../../05-diodes/02-the-diode-equation-and-the-load-line/lesson.m.md), [chapter 5.5](../../05-diodes/05-zener-clippers-clamps-leds/lesson.m.md) and [chapter 24.1](../01-photons-lamps-and-the-eye/lesson.m.md). **You get:** the diode equation with a series resistance fitted to the forward voltage of a colour, the series resistor and the spread of the current with the headroom of the supply, the thermal drift of the forward voltage, the efficiency of resistor driving, the sharing between parallel LEDs, and the duty cycle of a PWM dimmer against the lightness the eye perceives.

## The circuit

A supply $V_{in}$, a resistor $R_s$ and an LED.

| Symbol | Meaning | Value |
|---|---|---|
| $V_F$ | forward voltage at 20 mA: red, yellow, green, blue | 1.8, 2.1, 2.2, 3.4 V |
| $n$, $R_{int}$ | ideality factor, internal resistance | 2, 5 Ω |
| $V_{in}$ | supplies | 3.3, 5, 12 V |
| $\Delta V_F$, tolerance | spread of the forward voltage, of the resistor | ±0.15 V, 1 % |
| $dV_F/dT$ | thermal coefficient | −2 mV/K |
| $I_F$ | wanted current | 20 mA |

The forward voltages are the typical ones of the tables of the book, the other values are **chosen for the lesson**; the light output is taken as proportional to the current (no droop).

```ndsharp
Schematic("An LED with its series resistor: the resistor sets the current",
    "vsource 0,3 0,8 Vin",
    "resistor 0,8 4,8 Rs",
    "diode 4,8 4,3 LED",
    "wire 0,3 4,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**The LED.** $V = nV_T\ln(I/I_s + 1) + R_{int}I$, with $I_s$ fixed by the forward voltage $V_F$ at the rated $I_F$: $I_s = I_F\,/\,\exp[(V_F - R_{int}I_F)/nV_T]$.

**The resistor.** $R_s = (V_{in} - V_F)/I_F$; the exact current solves $V_{in} = V(I) + R_sI$.

**Spread.** The voltage left to the resistor is $V_{in} - V_F$: if $V_F$ changes by $\Delta V_F$ the current changes by about $\Delta V_F/R_s$, that is by the fraction $\Delta V_F/(V_{in} - V_F)$. **A larger headroom, a smaller spread**, at the price of the efficiency $V_F/V_{in}$ of the driver.

**Temperature.** $V_F$ falls by about 2 mV/K at a given current. With a resistor the current rises by $2\ \mathrm{mV}\,\Delta T/R_s$. With the LED driven by a voltage the current is multiplied by $\exp(\Delta V_F/nV_T)$: thermal runaway.

**Parallel.** Two LEDs on one resistor take currents in the ratio of their saturation currents, $\exp[(V_{F2} - V_{F1})/nV_T]$: a difference of 0.1 V in the forward voltage gives 7 to 1.

**Dimming.** Light is proportional to the *average* current, $D\,I_{pk}$, but the eye perceives the lightness $L^* = 116\,Y^{1/3} - 16$ ($Y$ the relative luminance), so a duty of 18 % looks like 50 %.

## Compute

The resistors and the current spread, the temperature, the efficiency, the parallel LEDs and the dimming.

```ndsharp
double Vt = 0.02585, n = 2, Rint = 5, IF = 0.02;
double Isat(double Vf) => IF/Math.Exp((Vf - IF*Rint)/(n*Vt));
double ILed(double Vin, double R, double Vf)
{
    double Is = Isat(Vf), lo = 0, hi = Vin/R;
    for (int j = 0; j < 80; j++) { double m = (lo + hi)/2; if (n*Vt*Math.Log(m/Is + 1) + m*Rint < Vin - m*R) lo = m; else hi = m; }
    return (lo + hi)/2;
}
string[] cols = { "red", "green", "blue" }; double[] vfs = { 1.8, 2.2, 3.4 };
Console.WriteLine("colour  Vin   Rs (ohm)   current   spread with dVf = +-0.15 V and R +-1 %   driver efficiency");
for (int k = 0; k < 3; k++)
    foreach (double Vin in new[] { 3.3, 5.0, 12.0 })
        if (Vin - vfs[k] > 0.5)
        {
            double R = (Vin - vfs[k])/IF, lo = ILed(Vin, R*1.01, vfs[k] + 0.15), hi = ILed(Vin, R*0.99, vfs[k] - 0.15);
            Console.WriteLine($"{cols[k],-6} {Vin,4:F1}   {R,7:F0}   {1e3*ILed(Vin, R, vfs[k]),6:F2} mA   {1e3*lo,5:F1} to {1e3*hi,5:F1} mA ({100*(lo/IF - 1):+0;-0} % / {100*(hi/IF - 1):+0;-0} %)   {100*vfs[k]/Vin,4:F0} %");
        }
double R5 = (5 - 2.1)/IF;
double Ia = ILed(5, R5, 2.1), Ib = ILed(5, R5, 2.1 - 0.002*60);
Console.WriteLine($"+60 K, resistor 145 ohm on 5 V: {1e3*Ia:F2} -> {1e3*Ib:F2} mA (+{100*(Ib/Ia - 1):F1} %); driven at a fixed 2.1 V the current would be x{Math.Exp(0.002*60/(n*Vt)):F1}");
double ratio = Math.Exp(0.1/(n*Vt)); double[] Ires = { ILed(5, R5, 2.1), ILed(5, R5, 2.2) };
Console.WriteLine($"two LEDs 2.1 V and 2.2 V in parallel on one resistor: current ratio {ratio:F1} to 1; with one resistor each: {1e3*Ires[0]:F2} and {1e3*Ires[1]:F2} mA (ratio {Ires[0]/Ires[1]:F2})");
foreach (int Lstar in new[] { 25, 50, 75 })
    Console.WriteLine($"apparent lightness {Lstar} % needs a relative luminance (and duty) of {100*Math.Pow((Lstar + 16)/116.0, 3):F1} %");
double[] Ig = Logspace(-4, Math.Log10(0.04), 60);
double[] Vcurve(double Vf) => Ig.Map(i => n*Vt*Math.Log(i/Isat(Vf) + 1) + i*Rint);
NewFigure();
Plot(Vcurve(1.8), Ig.Map(i => 1e3*i), Orange, 2, label: "red");
Plot(Vcurve(2.2), Ig.Map(i => 1e3*i), "#8c8c8c", 2, label: "green");
Plot(Vcurve(3.4), Ig.Map(i => 1e3*i), Blue, 2, label: "blue");
XLabel("voltage (V)"); YLabel("current (mA)"); Title("Forward characteristic of three LEDs: a knee near the photon energy"); Legend();
ShowFigure();
```

```text
colour  Vin   Rs (ohm)   current   spread with dVf = +-0.15 V and R +-1 %   driver efficiency
red     3.3        75    20.00 mA    18.0 to  22.0 mA (-10 % / +10 %)     55 %
red     5.0       160    20.00 mA    18.9 to  21.1 mA (-5 % / +5 %)     36 %
red    12.0       510    20.00 mA    19.5 to  20.5 mA (-2 % / +2 %)     15 %
green   3.3        55    20.00 mA    17.5 to  22.6 mA (-13 % / +13 %)     67 %
green   5.0       140    20.00 mA    18.8 to  21.2 mA (-6 % / +6 %)     44 %
green  12.0       490    20.00 mA    19.5 to  20.5 mA (-2 % / +3 %)     18 %
blue    5.0        80    20.00 mA    18.1 to  21.9 mA (-9 % / +10 %)     68 %
blue   12.0       430    20.00 mA    19.5 to  20.5 mA (-3 % / +3 %)     28 %
+60 K, resistor 145 ohm on 5 V: 20.00 -> 20.79 mA (+3.9 %); driven at a fixed 2.1 V the current would be x10.2
two LEDs 2.1 V and 2.2 V in parallel on one resistor: current ratio 6.9 to 1; with one resistor each: 20.00 and 19.34 mA (ratio 1.03)
apparent lightness 25 % needs a relative luminance (and duty) of 4.4 %
apparent lightness 50 % needs a relative luminance (and duty) of 18.4 %
apparent lightness 75 % needs a relative luminance (and duty) of 48.3 %
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The resistor that gives 20 mA is $(V_{in} - V_F)/I_F$: 75 Ω for the red LED on 3.3 V, 160 Ω on 5 V, 510 Ω on 12 V. The same ±0.15 V on $V_F$ and ±1 % on the resistor move the current by ±10 % with the 1.5 V of headroom of the red LED on 3.3 V, by ±5 % on 5 V and by ±2 % on 12 V; the green one on 3.3 V (1.1 V of headroom) by ±13 %. But the efficiency of the driver falls as the headroom rises: 55 %, 36 % and 15 % for the red one. A warm-up of 60 K raises the current in the 145 Ω circuit by 3.9 % (20.00 to 20.79 mA); driven at a fixed 2.1 V the current would be multiplied by 10.2. Two LEDs 0.1 V apart in forward voltage, in parallel on one resistor, take currents in the ratio 6.9 to 1; with a resistor each, 20.0 and 19.3 mA. For half the apparent lightness the duty of a PWM dimmer must be only 18 % (4 % for a quarter, 48 % for three quarters).

## Check

```ndsharp
Check(Abs(ILed(5, 145, 2.1) - 0.02) < 1e-9 && Abs(ILed(3.3, 75, 1.8) - 0.02) < 1e-9, "resistors give 20 mA");
double lo33 = ILed(3.3, 75*1.01, 1.95), lo12 = ILed(12, 510*1.01, 1.95);
Check(lo33/IF - 1 < -0.08 && lo12/IF - 1 > -0.03, "the spread falls with the headroom");
Check(Abs(Ib/Ia - 1 - 0.039) < 0.003 && Abs(Math.Exp(0.12/(n*Vt)) - 10.2) < 0.1, "thermal drift");
Check(Abs(ratio - 6.9) < 0.05 && Abs(Ires[0]/Ires[1] - 1) < 0.05, "parallel LEDs");
Check(Abs(Math.Pow((50 + 16)/116.0, 3) - 0.184) < 1e-3, "duty for half the lightness");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

An LED is a diode with its forward voltage set by the colour (about the photon energy), and its current is exponential in the voltage, so it must be driven by a *current*: a series resistor $(V_{in} - V_F)/I_F$ does it, and the spread of the current is the spread of the forward voltage divided by the headroom $V_{in} - V_F$: ±10 % at 1.5 V of headroom, ±2 % at 10 V, at the cost of efficiency. The forward voltage falls by 2 mV/K, which the resistor tames (+4 % for 60 K) and a voltage drive does not (×10). LEDs in parallel need a resistor each. Dimming by PWM is done on the *average* current, and the eye needs a duty of 18 % for half of the lightness.

## Limits

- Light is not exactly proportional to the current: efficiency falls at high current ("droop") and with the temperature, and the colour shifts. The lesson treats it as linear.
- The thermal coefficient of $V_F$ depends on the colour; −2 mV/K is a typical value, and the internal resistance and the ideality factor are fitted to one point.
- A white LED is a blue one with a phosphor: its voltage and its dependence on the temperature are those of the blue.
- A PWM dimmer must be fast enough to avoid the flicker (above 200 Hz, and much more for a camera or a moving object) and slow compared with the settling of the driver.
- Power LEDs are driven by a current regulator (a switching converter or a linear source), not a resistor, and must be mounted on a heat sink (chapter 15.16): the junction temperature sets their life.
- The eye adapts to the ambient light; $L^*$ is a model for a reference white of the display.

## Exercises

1. A blue LED (3.4 V) on 5 V at 10 mA: what resistor and what efficiency?
2. A red LED (1.8 V) on 5 V with 160 Ω: how much power does the resistor dissipate?
3. What is the average current of a 20 mA LED with a duty of 25 %?

### Solutions

1. $R = (5 - 3.4)/0.01 = 160$ Ω; efficiency of the driver $3.4/5 = 68$ %.
2. $I = 3.2/160 = 20$ mA, $P = I^2R = 0.064$ W.
3. $0.25\cdot20 = 5$ mA; the lightness perceived is about 57 % ($116\cdot0.25^{1/3} - 16$).
