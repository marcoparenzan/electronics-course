# 17.6 A thermostat from sensor to relay

**Question.** A small heated box (an incubator for a culture, a reptile tank, a proofing box for dough) must stay at 37 °C. The circuit is one thermistor, one comparator with hysteresis and one relay. Which resistors set 36.5 °C and 37.5 °C, how hard must the transistor drive the relay, and how does the box then behave: how long it takes to warm up, how often the heater clicks, how much power it draws on average?

**You need:** [lesson 18.1](../../18-sensors-measurement-and-tolerances/01-reading-a-thermistor/lesson.m.md) (the thermistor), [lesson 10.8](../../10-operational-amplifiers/08-comparators-and-the-schmitt-trigger/lesson.m.md) (the Schmitt trigger), [lesson 6.3](../../06-transistors/03-the-transistor-as-a-switch/lesson.m.md) (the transistor as a switch) and [lesson 13.1](../../13-automatic-control/01-open-loop-and-closed-loop/lesson.m.md) (the thermal model). **You get:** the divider voltage from 36 °C to 38 °C, the two resistors and the reference of the Schmitt trigger, the base resistor of the relay driver, and a simulation of the box over an hour, compared with the closed-form times.

## The circuit

A 10 kΩ NTC thermistor sits at the top of a divider with a 10 kΩ resistor to ground, fed from 5 V: the voltage rises as the box warms. It goes to the inverting input of a comparator; the non-inverting input is fed from a reference through $R_1$ and from the comparator output (0 or 5 V) through $R_2$. When the box is cold the output is high, drives an NPN transistor and closes a 5 V relay that switches the heater. A diode across the coil takes the kick at turn-off.

| Symbol | Meaning | Value |
|---|---|---|
| NTC | $R_{25}$, $B$ | 10 kΩ, 3950 K |
| thresholds | heater on below, off above | 36.5 °C, 37.5 °C |
| $R_2$ | Schmitt feedback resistor | 1 MΩ |
| relay | coil | 5 V, 70 Ω |
| transistor | minimum $\beta$, overdrive | 50, ×2 |
| heater | power | 20 W |
| box | heat capacity, loss conductance | 1000 J/K, 0.5 W/K |
| room | temperature | 15 °C |

The values are **chosen for the lesson**.

## Equations

**Sensor.** $R_{NTC}(T) = R_{25}\,e^{B(1/T - 1/T_{25})}$ and $V = 5\cdot 10\,\mathrm{k}/(10\,\mathrm{k} + R_{NTC})$.

**Schmitt trigger.** With $a = R_1/(R_1 + R_2)$ the non-inverting input is $V_{ref}(1-a) + a V_{out}$, so the thresholds are

$$V_L = V_{ref}(1-a), \qquad V_H = V_L + 5a \tag{1}$$

Given $V_L = V(36.5\,°C)$ and $V_H = V(37.5\,°C)$: $a = (V_H - V_L)/5$, $R_1 = a R_2/(1-a)$, $V_{ref} = V_L/(1-a)$.

**Relay driver.** $I_C = 5/70$, $I_B = 2 I_C/\beta_{min}$, $R_B = (5 - 0.7)/I_B$.

**Box.** $C\,\dot T = P\,h - G(T - T_a)$, with $h$ = 1 when the heater is on. With the heater on the box heads for $T_a + P/G$ = 55 °C, with time constant $\tau = C/G$ = 2000 s. The time to go from $T_1$ to $T_2$ towards a final value $T_\infty$ is

$$t = \tau \ln\frac{T_\infty - T_1}{T_\infty - T_2} \tag{2}$$

## Compute

```ndsharp
double B = 3950, R25 = 10e3, T25 = 298.15;
double Rntc(double t) => R25*Math.Exp(B*(1/(t + 273.15) - 1/T25));
double V(double t) => 5*10e3/(10e3 + Rntc(t));
Console.WriteLine("T (C)   NTC (kohm)  divider (V)");
foreach (var t in new[] { 36, 36.5, 37, 37.5, 38 })
    Console.WriteLine($"{t,-6:0.0}  {Rntc(t)/1e3,-10:0.000}  {V(t):0.0000}");
var VL = V(36.5); var VH = V(37.5);
Console.WriteLine($"sensitivity near 37 C: {(VH - VL)*1e3:0.0} mV/K");
var a = (VH - VL)/5; double R2 = 1e6; var R1 = a*R2/(1 - a); var Vref = VL/(1 - a);
Console.WriteLine($"Schmitt: R1 = {R1/1e3:0.00} kohm with R2 = 1 Mohm, reference {Vref:0.0000} V");
var Ic = 5.0/70; var Ib = 2*Ic/50; var RB = (5 - 0.7)/Ib;
Console.WriteLine($"relay: coil {Ic*1e3:0.0} mA, base {Ib*1e3:0.00} mA, RB = {RB:0} ohm (1.5 kohm chosen)");
double Cth = 1000, G = 0.5, P = 20, Ta = 15; var tau = Cth/G; var Tinf = Ta + P/G;
int n = 4000; var T = new double[n]; var on = new double[n]; T[0] = Ta; double h = 1;
for (int i = 1; i < n; i++)
{
    if (T[i-1] < 36.5) h = 1;
    if (T[i-1] > 37.5) h = 0;
    on[i] = h;
    T[i] = T[i-1] + (P*h - G*(T[i-1] - Ta))/Cth;
}
var kup = Array.FindIndex(T, x => x >= 36.5);
var starts = Enumerable.Range(1, n - 1).Where(i => on[i] == 1 && on[i-1] == 0).Skip(1).ToArray();
var period = (starts[^1] - starts[0])/(double)(starts.Length - 1);
var duty = Enumerable.Range(starts[0], starts[^1] - starts[0]).Average(i => on[i]);
var tw = tau*Math.Log((Tinf - Ta)/(Tinf - 36.5)); var th = tau*Math.Log((Tinf - 36.5)/(Tinf - 37.5)); var tc = tau*Math.Log((37.5 - Ta)/(36.5 - Ta));
Console.WriteLine($"warm-up to 36.5 C: simulated {kup} s, formula {tw:0} s");
Console.WriteLine($"cycle: simulated {period:0.0} s, formula {th + tc:0.0} s (on {th:0.0} s, off {tc:0.0} s)");
Console.WriteLine($"duty cycle {duty:0.000}, average heater power {duty*P:0.0} W (formula {G*(37 - Ta):0.0} W)");
Console.WriteLine($"relay operations per day: {86400/period:0}");
var tm = Enumerable.Range(0, n).Select(i => i/60.0).ToArray();
NewFigure();
Plot(tm, T, "#2a78d6", 2, label: "box");
Plot(new[] { 0.0, n/60.0 }, new[] { 36.5, 36.5 }, "#8c8c8c", 1, label: "on threshold");
Plot(new[] { 0.0, n/60.0 }, new[] { 37.5, 37.5 }, "#8c8c8c", 1, label: "off threshold");
XLabel("time (min)"); YLabel("box temperature (C)");
Title("Thermostat: box temperature (blue) and thresholds (gray)");
ShowFigure();
```

```text
T (C)   NTC (kohm)  divider (V)
36.0    6.241       3.0786
36.5    6.114       3.1029
37.0    5.989       3.1271
37.5    5.868       3.1510
38.0    5.749       3.1748
sensitivity near 37 C: 48.1 mV/K
Schmitt: R1 = 9.71 kohm with R2 = 1 Mohm, reference 3.1331 V
relay: coil 71.4 mA, base 2.86 mA, RB = 1505 ohm (1.5 kohm chosen)
warm-up to 36.5 C: simulated 1542 s, formula 1542 s
cycle: simulated 204.0 s, formula 202.1 s (on 111.1 s, off 90.9 s)
duty cycle 0.550, average heater power 11.0 W (formula 11.0 W)
relay operations per day: 424
```

![Figure 1](lesson.cs_images/cell-002-1.png)

At 37 °C the thermistor is 5.99 kΩ and the divider gives 3.127 V, rising by **48.1 mV per kelvin**. With $R_2$ = 1 MΩ the hysteresis between 36.5 °C (3.103 V) and 37.5 °C (3.151 V) needs **$R_1$ = 9.71 kΩ** and a reference of 3.133 V. The relay coil draws 71.4 mA; with a β of 50 and an overdrive of 2 the base needs 2.86 mA, so $R_B$ = 1.5 kΩ. The box warms from 15 °C to 36.5 °C in **1542 s** (26 minutes), then the heater is on for 111 s and off for 91 s: a cycle of 202 s by the formula, 204 s in the one-second simulation. The duty cycle is 0.55 and the average heater power 11.0 W, exactly the loss $G(37 - 15)$. That is about **424 relay operations a day**.

## Check

```ndsharp
{
    double Rn(double t) => 10e3*Math.Exp(3950*(1/(t + 273.15) - 1/298.15)); double Vd(double t) => 5*10e3/(10e3 + Rn(t));
    var a = (Vd(37.5) - Vd(36.5))/5;
    Check(Abs(a*1e6/(1 - a) - 9710) < 10, "Schmitt resistor");
    Check(Abs(2000*Math.Log(40/18.5) - 1542) < 1, "warm-up time");
    var th = 2000*Math.Log(18.5/17.5); var tc = 2000*Math.Log(22.5/21.5);
    Check(Abs(th + tc - 202.1) < 0.1 && Abs(th/(th + tc) - 0.55) < 0.01, "cycle");
    Check(Abs(0.5*(37 - 15) - 11) < 1e-12, "average power");
    Console.WriteLine("all checks passed");
}
```

```text
all checks passed
```

### Answer

The thermistor turns the temperature into about 48 mV per kelvin, the Schmitt trigger turns two voltages into two temperatures, the transistor turns the comparator output into the 71 mA of the coil. The hysteresis sets the behaviour of the whole box: the temperature swings between the two thresholds with a period set by the heat capacity and by how far each threshold is from the temperature the box is heading for. The average power does not depend on the electronics at all: it is what the box loses at 37 °C. Narrowing the hysteresis holds the temperature closer but makes the relay switch more often, and a relay has a finite life: at 424 operations a day a contact rated for 100 000 operations lasts eight months. A solid-state relay, or a PWM drive of the heater with a proportional controller, removes the trade-off.

## Limits

- The thermistor is assumed to have the temperature of the box; in reality it lags behind, and the swing is wider than the hysteresis.
- The box is one heat capacity with one loss; air, walls and contents are separate capacities with their own time constants.
- The divider is fed from the same 5 V as the reference, so a change of supply cancels out only if the reference is derived from it; a separate reference would add an error.
- The 10 kΩ divider dissipates 1.6 mW in the thermistor, which heats it by a fraction of a kelvin (lesson 18.1).
- The relay is a simple coil with a fixed resistance; its pull-in and drop-out voltages and its contact bounce are ignored.

## Exercises

1. Which $R_1$ and reference give thresholds of 36.8 °C and 37.2 °C?
2. With a 40 W heater, what is the cycle length?
3. What base resistor is needed with a minimum β of 100 and the same overdrive?

### Solutions

1. $a = (V(37.2) - V(36.8))/5$ gives $R_1$ = 3.86 kΩ and $V_{ref}$ = 3.129 V.
2. The box heads for 95 °C: on for $2000\ln(58.5/57.5)$ = 34.5 s, off for 90.9 s, a cycle of 125 s.
3. $I_B = 2\cdot71.4/100 = 1.43$ mA, $R_B = 4.3/1.43\,\mathrm{mA} = 3.0$ kΩ.
