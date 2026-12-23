# 26.5 The bench supply, the signal generator and the counter

**Question.** A bench supply is a voltage source with a current limit, and a signal generator is a source with a resistance of 50 Ω: what do they do to what they feed? Where does the supply change from holding the voltage to holding the current, what does the limit save when a circuit is wrong, how much of the voltage is lost in the leads, and what is the accuracy of the frequency that a counter shows?

**You need:** [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md) (a source with an internal resistance) and [chapter 5.5](../../05-diodes/05-zener-clippers-clamps-leds/lesson.m.md) (LEDs). **You get:** the output of a generator into different loads, the voltage–current characteristic of a supply with a limit, the protection of a diode by the limit, the remote sensing of the voltage at the load, and the error and the resolution of a counter.

## The circuit

A source with an internal resistance feeding a load: the generator has 50 Ω in series, the supply a few milliohms.

| Symbol | Meaning | Value |
|---|---|---|
| $R_s$ | output resistance of the generator | 50 Ω |
| $V_{set}$, $I_{lim}$ | bench supply: voltage and current limit | 5 V, 100 mA |
| $R_{out}$ | output resistance of the supply in voltage mode | 10 mΩ |
| $R_{lead}$ | one lead of the supply to the load | 0.1 Ω |
| LED | model of a red LED | $V_f$ = 1.8 V, 10 Ω of slope resistance |
| time base | counter | 10 MHz, ± 2 ppm |

All values are **chosen for the lesson**, of the order of those of a bench instrument.

```ndsharp
Schematic("A source with an output resistance feeding a load",
    "vsource 0,3 0,8 Vset",
    "wire 0,8 2,8",
    "resistor 2,8 5,8 Rs 50",
    "resistor 5,8 5,3 RL load",
    "wire 0,3 5,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Generator.** The display is calibrated for a load of 50 Ω (or for an open circuit, depending on the setting), and the voltage on a load $R_L$ is

$$V = V_{oc}\,\frac{R_L}{R_s + R_L} \tag{1}$$

so into 50 Ω it is half the open-circuit voltage.

**Supply.** In *voltage mode* the output is $V_{set}$ as long as $V_{set}/R_L < I_{lim}$; above that it works in *current mode*: $I = I_{lim}$ and $V = I_{lim}R_L$. The two modes meet at $R_L = V_{set}/I_{lim}$.

**Leads and sense.** Two leads of $R_{lead}$ drop $2R_{lead}I$ in the load circuit: the voltage at the load is $V_{set} - 2R_{lead}I$, unless the supply senses the voltage at the load with two more wires that carry no current.

**Counter.** A time base with a relative error $\varepsilon$ gives a frequency error $\varepsilon f$; counting for a gate $T_g$ resolves $\pm1/T_g$ in frequency.

## Compute

The generator, the characteristic of the supply, the diode, the leads and the counter.

```ndsharp
double Rs = 50;
foreach (double RL in new[] { 50, 600, 1e3, 10e3, 1e6 })
    Console.WriteLine($"generator into {RL,7:F0} ohm: {RL/(Rs + RL):F3} of the open-circuit voltage; set 1 V open, the load sees {RL/(Rs + RL):F3} V");
Console.WriteLine($"cable and scope: 50 ohm and 115 pF give a corner of {1/(2*Math.PI*50*115e-12)*1e-6:F1} MHz");
double Vset = 5, Ilim = 0.1, Rc = Vset/Ilim;
Console.WriteLine($"crossover at {Rc:F0} ohm");
foreach (double R in new[] { 200, 100, 50, 33, 10, 1 })
{
    string md; double V, I;
    if (Vset/R < Ilim) { md = "voltage"; V = Vset; I = Vset/R; } else { md = "current"; V = Ilim*R; I = Ilim; }
    Console.WriteLine($"load {R,3:F0} ohm: {md,-7} mode, {V:F2} V, {I*1e3:F1} mA, {V*I*1e3:F0} mW in the load");
}
Console.WriteLine($"output resistance 10 mohm: a step of 1 A changes the voltage by {1*0.01*1e3:F0} mV");
double Vf = 1.8, rd = 10, Iled = (5 - Vf)/rd;
Console.WriteLine($"red LED straight on the supply with the limit at 100 mA: current mode, 100 mA at {Vf + rd*0.1:F2} V (5 times its 20 mA); with the limit at 20 mA: 20 mA at {Vf + rd*0.02:F2} V; with no limit it would take {Iled*1e3:F0} mA");
foreach (double I in new[] { 0.5, 2 })
    Console.WriteLine($"{I:F1} A through two leads of 0.1 ohm: {2*0.1*I:F2} V lost, the load sees {5 - 2*0.1*I:F2} V from 5 V ({100*2*0.1*I/5:F1} %); with sense: 5.00 V");
double tb = 2e-6;
foreach (double f in new[] { 10e6, 1e6, 1e3 })
    Console.WriteLine($"{f:0e+00} Hz: time-base error {tb*f:F3} Hz; gate 1 s resolves {1:F0} Hz ({1/f*1e6:F2} ppm); gate 10 ms resolves {100:F0} Hz ({100/f*1e6:F0} ppm)");
double[] Rr = Logspace(0, 3, 80);
double[] Vo = Rr.Map(r => Vset/r < Ilim ? Vset : Ilim*r), Io = Rr.Map(r => Vset/r < Ilim ? Vset/r : Ilim);
NewFigure();
Semilogx(Rr, Vo, Blue, 2, label: "voltage");
Semilogx(Rr, Io.Map(i => 1e3*i/20), Orange, 2, label: "current / 20");
XLabel("load resistance (ohm)"); YLabel("voltage (V) and current/20 (mA/20)"); Title("Bench supply: the voltage mode and the current mode"); Legend();
ShowFigure();
```

```text
generator into      50 ohm: 0.500 of the open-circuit voltage; set 1 V open, the load sees 0.500 V
generator into     600 ohm: 0.923 of the open-circuit voltage; set 1 V open, the load sees 0.923 V
generator into    1000 ohm: 0.952 of the open-circuit voltage; set 1 V open, the load sees 0.952 V
generator into   10000 ohm: 0.995 of the open-circuit voltage; set 1 V open, the load sees 0.995 V
generator into 1000000 ohm: 1.000 of the open-circuit voltage; set 1 V open, the load sees 1.000 V
cable and scope: 50 ohm and 115 pF give a corner of 27.7 MHz
crossover at 50 ohm
load 200 ohm: voltage mode, 5.00 V, 25.0 mA, 125 mW in the load
load 100 ohm: voltage mode, 5.00 V, 50.0 mA, 250 mW in the load
load  50 ohm: current mode, 5.00 V, 100.0 mA, 500 mW in the load
load  33 ohm: current mode, 3.30 V, 100.0 mA, 330 mW in the load
load  10 ohm: current mode, 1.00 V, 100.0 mA, 100 mW in the load
load   1 ohm: current mode, 0.10 V, 100.0 mA, 10 mW in the load
output resistance 10 mohm: a step of 1 A changes the voltage by 10 mV
red LED straight on the supply with the limit at 100 mA: current mode, 100 mA at 2.80 V (5 times its 20 mA); with the limit at 20 mA: 20 mA at 2.00 V; with no limit it would take 320 mA
0.5 A through two leads of 0.1 ohm: 0.10 V lost, the load sees 4.90 V from 5 V (2.0 %); with sense: 5.00 V
2.0 A through two leads of 0.1 ohm: 0.40 V lost, the load sees 4.60 V from 5 V (8.0 %); with sense: 5.00 V
1e+07 Hz: time-base error 20.000 Hz; gate 1 s resolves 1 Hz (0.10 ppm); gate 10 ms resolves 100 Hz (10 ppm)
1e+06 Hz: time-base error 2.000 Hz; gate 1 s resolves 1 Hz (1.00 ppm); gate 10 ms resolves 100 Hz (100 ppm)
1e+03 Hz: time-base error 0.002 Hz; gate 1 s resolves 1 Hz (1000.00 ppm); gate 10 ms resolves 100 Hz (100000 ppm)
```

![Figure 2](lesson.cs_images/cell-004-1.png)

A generator set for 1 V open circuit gives **0.500 V into 50 Ω**, 0.923 V into 600 Ω, 0.952 V into 1 kΩ and 0.995 V into 10 kΩ: the display is right only for the load it assumes. A cable of 115 pF behind the 50 Ω gives a corner of 27.7 MHz. The supply set at 5 V and 100 mA crosses from the voltage mode to the current mode at **50 Ω**: 100 Ω gives 5.00 V and 50 mA, 33 Ω gives 100 mA and **3.30 V**, 1 Ω gives 0.10 V. A red LED connected straight to the supply is held to 100 mA and 2.80 V (five times its rating) with that limit, and to 20 mA and 2.00 V with a limit at 20 mA; without a limit it would take 320 mA. Two leads of 0.1 Ω lose 0.10 V at 0.5 A (2 %) and **0.40 V at 2 A (8 %)**, which the remote sense removes. A time base of ±2 ppm is 20 Hz at 10 MHz; a gate of 1 s resolves 1 Hz (0.1 ppm at 10 MHz, 1000 ppm at 1 kHz) and a gate of 10 ms 100 Hz.

## Check

```ndsharp
Check(Abs(50/(Rs + 50) - 0.5) < 1e-12 && Abs(600/650.0 - 0.923) < 1e-3 && Abs(10e3/(10e3 + 50) - 0.995) < 1e-3, "generator");
Check(Abs(Rc - 50) < 1e-12 && Abs(1/(2*Math.PI*50*115e-12)*1e-6 - 27.7) < 0.05, "crossover and cable");
Check(Abs(Vo[0] - 0.1) < 1e-9 && Abs(33*Ilim - 3.3) < 1e-9 && Vo.Max() == 5 && Abs(Io.Max() - Ilim) < 1e-12, "characteristic of the supply");
Check(Abs(Vf + rd*0.1 - 2.8) < 1e-12 && Abs(Iled - 0.32) < 1e-12 && Abs(2*0.1*2 - 0.4) < 1e-12, "diode and leads");
Check(Abs(tb*10e6 - 20) < 1e-9 && Abs(tb*1e6 - 2) < 1e-9, "time base");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A generator is a source of 50 Ω: its display is right only into the load it assumes, so into 50 Ω the amplitude is half of the open-circuit one, and a long cable (a capacitance) puts a corner of tens of MHz after that resistance. A bench supply is a source in voltage mode that turns into a *current* source at the limit: the load of 33 Ω at 5 V and 100 mA gets 3.3 V, and the limit is what keeps a wrong circuit (a short, a diode with no resistor) from burning: set the limit first, then the voltage. The leads lose a tenth of a volt at half an ampere, and a four-wire (sense) connection takes them out. A counter is as good as its time base (2 ppm: 20 Hz at 10 MHz) and the resolution is the gate: a long gate for a low frequency, or the period.

## Limits

- The supply is an ideal switch between two modes in the lesson; a real one has a transition region, a response time of tens or hundreds of microseconds to a load step (an overshoot or an undershoot), and an output capacitor that stores energy and can put a current spike in a diode even if the limit is low.
- The generator in the "high-Z" setting doubles the displayed amplitude into a 50 Ω load; the 50 Ω cable should be terminated at the far end to avoid the reflections of chapter 19.2 for the fast edges.
- The accuracy of the amplitude and of the dc voltage of the display is a few percent: measure the output with a meter or a scope.
- The ripple and noise of the supply (millivolts, with switching spikes) are not in the numbers; a linear supply has less, and a circuit for a sensor may need one.
- A counter with a time base of an oven or a GPS is 1000 times better than the 2 ppm of the lesson; the principle is the same.

## Exercises

1. A generator is set to 2 V into a load of 50 Ω. What does it show with the output open?
2. What load gives 2 V from a 6 V, 150 mA supply?
3. How long a gate resolves 0.01 ppm at 1 MHz?

### Solutions

1. 4 V (open circuit): the display says 2 V only for 50 Ω.
2. In current mode $R = 2/0.15 = 13.3$ Ω (it is below the crossover of 40 Ω).
3. $0.01\cdot10^{-6}\cdot10^6 = 0.01$ Hz, so $T_g = 100$ s.
