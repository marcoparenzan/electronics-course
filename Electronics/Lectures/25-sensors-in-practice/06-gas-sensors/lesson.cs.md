# 25.6 Gas sensors

**Question.** A heated metal-oxide element changes its resistance by a power law of the concentration of a gas, over a range of one hundred. How is that read with a load resistor, which resistor gives the largest swing, how is the concentration found from the voltage, how long does the sensor take to warm up, and how wrong is the result when the humidity moves the resistance by ten per cent?

**You need:** [chapter 1.2](../../01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.m.md) (resistance and divider) and [chapter 18.1](../../18-sensors-measurement-and-tolerances/01-reading-a-thermistor/lesson.m.md) (reading a sensor with a divider). **You get:** the power-law sensor, its divider and the load that maximises the swing, the inversion with the error of the converter, the effect of a drift of the resistance, the heater and the warm-up, and an alarm with a hysteresis.

## The circuit

The sensing element in series with a load resistor from the supply; the heater is a separate resistor of the same package.

| Symbol | Meaning | Value |
|---|---|---|
| $R_{s}(c)$ | resistance of the element in the gas | $R_{100}(c/100\,\mathrm{ppm})^{-m}$ |
| $R_{100}$ | at 100 ppm | 20 kΩ |
| $m$ | slope on the log-log plot | $\log_{10}4$ = 0.602 (the resistance falls to a quarter at 1000 ppm) |
| $R_L$ | load | 10 kΩ |
| $V_{cc}$ | supply of the divider | 5 V |
| $R_h$ | heater | 33 Ω from 5 V |
| $\tau$ | warm-up | 30 s, with the resistance starting five times higher |
| ADC | 12 bit | 1.22 mV |

The law, the values and the warm-up are **chosen for the lesson**: the real curves are given in a datasheet for each gas, with a strong cross-sensitivity to the others.

```ndsharp
Schematic("The sensing element and its load: the output is across the load",
    "vsource 0,3 0,8 5 V",
    "wire 0,8 4,8",
    "resistor 4,8 4,5 Rs(c) 20 kohm",
    "resistor 4,5 4,3 RL 10 kohm",
    "wire 0,3 4,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Sensor.** Over a range of concentrations, $R_s = R_{100}\,(c/100)^{-m}$ with $c$ in ppm: a straight line on a log-log plot; the resistance falls as the gas increases.

**Divider.** $V_{out} = V_{cc}\,R_L/(R_s + R_L)$. The swing between two concentrations is largest for $R_L$ equal to the *geometric* mean of the two resistances, $R_L = \sqrt{R_{s1}R_{s2}}$.

**Inversion.**

$$c = 100\left(\frac{R_s}{R_{100}}\right)^{-1/m},\qquad R_s = R_L\left(\frac{V_{cc}}{V_{out}} - 1\right) \tag{1}$$

A relative error $\varepsilon$ of $R_s$ gives a relative error $(1+\varepsilon)^{-1/m} - 1$ of $c$, **larger** than $\varepsilon$ because $1/m = 1.66$.

**Warm-up.** The heater $P = V^2/R_h$ brings the element to its temperature with a time constant $\tau$ and the resistance settles as $R_s(t) = R_{s\infty}(1 + 4e^{-t/\tau})$.

## Compute

The sensor, the load that gives the largest swing, the inversion and its errors, the heater and the warm-up, and the alarm.

```ndsharp
double R100 = 20e3, m = Math.Log10(4), RL = 10e3, Vcc = 5;
double Rs(double c) => R100*Math.Pow(c/100, -m);
double Vo(double c, double RLv) => Vcc*RLv/(Rs(c) + RLv);
double cinv(double V) => 100*Math.Pow((RL*(Vcc/V - 1))/R100, -1/m);
foreach (int c in new[] { 10, 30, 100, 300, 1000 })
    Console.WriteLine($"{c,5} ppm: Rs = {Rs(c),7:F0} ohm, output {Vo(c, RL):F3} V, inverse {cinv(Vo(c, RL)):F1} ppm");
foreach (double RLv in new[] { 1e3, 3e3, 10e3, 30e3, 100e3 })
    Console.WriteLine($"load {RLv*1e-3,3:F0} kohm: swing between 100 and 1000 ppm {Vo(1000, RLv) - Vo(100, RLv):F3} V");
Console.WriteLine($"geometric mean of Rs(100) and Rs(1000): {Math.Sqrt(Rs(100)*Rs(1000)):F0} ohm");
double lsb = Vcc/4096;
foreach (int c in new[] { 30, 300, 1000 })
{
    double V = Vo(c, RL);
    Console.WriteLine($"{c,4} ppm: one converter step changes the result by {100*(cinv(V + lsb)/c - 1):+0.00;-0.00} %");
}
Console.WriteLine($"resistance 10 % high: concentration {100*(Math.Pow(1.1, -1/m) - 1):F1} % off; 10 % low: {100*(Math.Pow(0.9, -1/m) - 1):+0.0;-0.0} %; 1 % high: {100*(Math.Pow(1.01, -1/m) - 1):F2} %");
double Ph = 25.0/33, tau = 30;
Console.WriteLine($"heater: {Ph:F3} W, {5.0/33*1e3:F0} mA; battery of 2000 mAh lasts {2000/(5.0/33*1e3):F1} h; warm-up to 5 % of the final resistance in {tau*Math.Log(4/0.05):F0} s");
double Va = Vo(400, RL), Vr = Vo(300, RL);
Console.WriteLine($"alarm at 400 ppm: {Va:F3} V (releases at 300 ppm: {Vr:F3} V; hysteresis {1e3*(Va - Vr):F0} mV)");
double[] c2 = Logspace(1, 3.2, 60);
NewFigure();
Loglog(c2, c2.Map(x => Rs(x)), Blue, 2, label: "Rs");
Loglog(c2, c2.Map(x => 1.1*Rs(x)), "#8c8c8c", 1, label: "+10 %");
Loglog(c2, c2.Map(x => 0.9*Rs(x)), "#8c8c8c", 1, label: "-10 %");
XLabel("concentration (ppm)"); YLabel("resistance (ohm)"); Title("Gas sensor: power law and a drift of +-10 %"); Legend();
ShowFigure();
NewFigure();
Semilogx(c2, c2.Map(x => Vo(x, 3e3)), "#8c8c8c", 2, label: "3 kohm");
Semilogx(c2, c2.Map(x => Vo(x, 10e3)), Blue, 2, label: "10 kohm");
Semilogx(c2, c2.Map(x => Vo(x, 30e3)), Orange, 2, label: "30 kohm");
XLabel("concentration (ppm)"); YLabel("output (V)"); Title("Output for three loads"); Legend();
ShowFigure();
```

```text
   10 ppm: Rs =   80000 ohm, output 0.556 V, inverse 10.0 ppm
   30 ppm: Rs =   41289 ohm, output 0.975 V, inverse 30.0 ppm
  100 ppm: Rs =   20000 ohm, output 1.667 V, inverse 100.0 ppm
  300 ppm: Rs =   10322 ohm, output 2.460 V, inverse 300.0 ppm
 1000 ppm: Rs =    5000 ohm, output 3.333 V, inverse 1000.0 ppm
load   1 kohm: swing between 100 and 1000 ppm 0.595 V
load   3 kohm: swing between 100 and 1000 ppm 1.223 V
load  10 kohm: swing between 100 and 1000 ppm 1.667 V
load  30 kohm: swing between 100 and 1000 ppm 1.286 V
load 100 kohm: swing between 100 and 1000 ppm 0.595 V
geometric mean of Rs(100) and Rs(1000): 10000 ohm
  30 ppm: one converter step changes the result by +0.26 %
 300 ppm: one converter step changes the result by +0.16 %
1000 ppm: one converter step changes the result by +0.18 %
resistance 10 % high: concentration -14.6 % off; 10 % low: +19.1 %; 1 % high: -1.64 %
heater: 0.758 W, 152 mA; battery of 2000 mAh lasts 13.2 h; warm-up to 5 % of the final resistance in 131 s
alarm at 400 ppm: 2.677 V (releases at 300 ppm: 2.460 V; hysteresis 216 mV)
```

![Figure 2](lesson.cs_images/cell-004-1.png)

![Figure 3](lesson.cs_images/cell-004-2.png)

The sensor goes from 80 kΩ at 10 ppm to 5 kΩ at 1000 ppm, and with a load of 10 kΩ the output goes from 0.556 V to 3.333 V (1.667 V at 100 ppm); the inversion brings each value back. The swing between 100 and 1000 ppm is 0.60 V for 1 kΩ, 1.22 V for 3 kΩ, **1.667 V for 10 kΩ**, 1.29 V for 30 kΩ and 0.60 V for 100 kΩ: the maximum is at the geometric mean of the two resistances, 10 000 Ω. One step of the 12-bit converter moves the result by 0.16 % to 0.26 %. A resistance that is 10 % high reads a concentration **14.6 % low**, one that is 10 % low reads **19.1 % high**, and 1 % gives 1.6 %: the error of the concentration is one and two thirds that of the resistance. The heater dissipates 0.758 W (152 mA), so a battery of 2000 mAh lasts 13.2 hours; the resistance is within 5 % of its final value after **131 s**. An alarm at 400 ppm is 2.677 V, with a release at 300 ppm of 2.460 V (216 mV of hysteresis).

## Check

```ndsharp
double[] swg = new[] { 1e3, 3e3, 10e3, 30e3, 100e3 }.Select(r => Vo(1000, r) - Vo(100, r)).ToArray();
Check(Abs(Rs(10) - 80000) < 1 && Abs(Rs(1000) - 5000) < 1e-6 && Abs(Vo(100, RL) - 5.0/3) < 1e-9, "sensor and divider");
Check(Abs(cinv(Vo(300, RL)) - 300) < 1e-9 && Abs(cinv(Vo(30, RL)) - 30) < 1e-9, "inversion");
Check(Abs(swg.Max() - swg[2]) < 1e-12 && Abs(Math.Sqrt(Rs(100)*Rs(1000)) - RL) < 1e-6, "the best load is the geometric mean");
Check(Abs(100*(Math.Pow(1.1, -1/m) - 1) + 14.6) < 0.05 && Abs(100*(Math.Pow(0.9, -1/m) - 1) - 19.1) < 0.05, "effect of a 10 % drift");
Check(Abs(tau*Math.Log(4/0.05) - 131.5) < 0.1 && Abs(Va - 2.677) < 0.001 && Va > Vr, "warm-up and alarm");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A metal-oxide gas sensor is a resistor that falls as a power law of the concentration, here to a quarter over a decade, and a divider turns it into a voltage; the largest swing is with a load equal to the geometric mean of the resistances at the ends of the range (10 kΩ). The inversion is exact on the model, and the converter is not the problem (0.2 %): the sensor is, because the concentration error is 1.66 times the error of the resistance, so a drift of 10 % with the humidity or the age is **15 to 19 %** of the reading. That, the warm-up of two minutes and the 0.76 W of the heater are what decide how the sensor is used: for an alarm with a hysteresis, calibrated against a reference, and not as an instrument.

## Limits

- A real metal-oxide sensor responds to many gases, to the humidity and to the temperature, and its law is a power law only in a range; the heater temperature is the selectivity.
- The long-term drift (days) and the poisoning of the surface are not in the numbers; the sensor needs a calibration in the field and a baseline.
- An electrochemical cell gives a *current* (a transimpedance amplifier of chapter 24.3), a catalytic bead sits in a bridge (chapter 25.4) and an infrared sensor is a photodetector with a filter: other circuits, other limits.
- The warm-up as a single exponential is a model; the first reading after a long pause can be many minutes late.
- A safety alarm for a toxic or explosive gas must be a certified device; this lesson is for the circuit.

## Exercises

1. What does the sensor give at 500 ppm with a load of 10 kΩ?
2. What concentration is read if the resistance is 20 % high at 200 ppm?
3. What load maximises the swing between 10 and 100 ppm?

### Solutions

1. $R_s = 20\,000\cdot5^{-0.602} = 7\,589$ Ω and $V = 5\cdot10/17.589 = 2.84$ V.
2. At 200 ppm $R_s = 13\,176$ Ω; 20 % higher is 15 811 Ω, so $c = 100\cdot(15\,811/20\,000)^{-1.661} = 147.7$ ppm: **26 % low**.
3. The geometric mean of 80 000 Ω and 20 000 Ω: 40 kΩ.
