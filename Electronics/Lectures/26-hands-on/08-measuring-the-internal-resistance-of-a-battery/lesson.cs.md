# 26.8 Measuring the internal resistance of a battery

**Question.** A battery that reads 3.8 V on a multimeter can still collapse when a radio transmits. What matters is its internal resistance, and it is measured on the bench with a load step: switch on a known current and watch the voltage fall. Why does the answer depend on *when* the voltage is read, why must the voltmeter be wired to the cell's own terminals, and how small a current can still give a useful number?

**You need:** [lesson 22.7](../../22-components-and-wiring/07-batteries-as-components/lesson.m.md) (batteries as components), [lesson 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) (the RC time constant) and [lesson 26.2](../02-the-multimeter-as-a-circuit/lesson.m.md) (the multimeter). **You get:** the voltage of a lithium cell during and after a 1 A load step, the resistance read at the instant, after 10 s and at steady state, the error of a two-wire connection, the resolution for three test currents, and the drop during a radio burst.

## The circuit

A lithium-ion cell is modelled by its open-circuit voltage, an ohmic resistance $R_0$ (electrolyte, contacts, tabs) and a slower polarisation, a resistance $R_1$ in parallel with a capacitance $C_1$. An electronic load draws a constant current from $t$ = 10 s to $t$ = 40 s. A voltmeter reads the cell either at its own terminals (four-wire, Kelvin connection) or at the far end of the leads that carry the current (two-wire).

| Symbol | Meaning | Value |
|---|---|---|
| $V_{oc}$ | open-circuit voltage | 3.80 V |
| $R_0$ | ohmic resistance | 60 mΩ |
| $R_1$, $C_1$ | polarisation ($\tau$ = 10 s) | 40 mΩ, 250 F |
| $I$ | test current | 1 A (also 0.1 A and 3 A) |
| leads | contact and lead resistance, each side | 20 mΩ |
| voltmeter | resolution | 1 mV |
| radio burst | current, duration | 0.5 A, 5 ms |

The values are **chosen for the lesson**.

## Equations

During the step the terminal voltage is

$$V(t) = V_{oc} - I R_0 - I R_1\left(1 - e^{-(t - t_0)/\tau}\right), \qquad \tau = R_1 C_1 \tag{1}$$

so a resistance computed as $\Delta V/I$ depends on how long after the step the voltage is read:

$$R(t) = R_0 + R_1\left(1 - e^{-(t - t_0)/\tau}\right) \tag{2}$$

from $R_0$ at the instant to $R_0 + R_1$ at steady state. When the current stops, the $R_0$ part disappears at once and the polarisation decays with the same $\tau$.

A two-wire connection adds the leads: $R_{read} = R + 2R_{lead}$. A voltmeter of resolution $\delta V$ resolves $\delta R = \delta V/I$.

## Compute

```ndsharp
double Voc = 3.80, R0 = 0.060, R1 = 0.040, C1 = 250, I = 1; var tau = R1*C1;
double V(double t)
{
    var on = t >= 10 && t < 40 ? 1.0 : 0.0; var after = t >= 40 ? 1.0 : 0.0;
    return Voc - I*R0*on - I*R1*(on*(1 - Math.Exp(-(t - 10)/tau)) + after*(1 - Math.Exp(-30/tau))*Math.Exp(-(t - 40)/tau));
}
Console.WriteLine($"time constant {tau:0} s");
Console.WriteLine("read after (s)  resistance (mohm)");
foreach (var dt in new[] { 0, 0.1, 1, 10, 30 }) Console.WriteLine($"{dt,-14}  {(R0 + R1*(1 - Math.Exp(-dt/tau)))*1e3:0.0}");
Console.WriteLine($"steady state {(R0 + R1)*1e3:0} mohm; two-wire at the instant: {(R0 + 2*0.020)*1e3:0} mohm");
foreach (var Ii in new[] { 0.1, 1, 3 })
    Console.WriteLine($"test current {Ii:0.0} A: drop {Ii*R0*1e3:0} mV at the instant, resolution {1e-3/Ii*1e3:0.0} mohm");
Console.WriteLine($"radio burst 0.5 A for 5 ms: drop {0.5*R0*1e3:0.0} mV (polarisation adds {0.5*R1*(1 - Math.Exp(-5e-3/tau))*1e3:0.000} mV)");
Console.WriteLine($"voltage just before the load is released: {V(39.999):0.0000} V; 30 s after: {V(70):0.0000} V");
var tv = Linspace(0, 80, 800);
NewFigure();
Plot(tv, tv.Map(V), "#2a78d6", 2, label: "terminal");
Plot(new[] { 0.0, 80 }, new[] { Voc, Voc }, "#8c8c8c", 1, label: "open circuit");
XLabel("time (s)"); YLabel("terminal voltage (V)");
Title("Lithium cell, 1 A from 10 s to 40 s: terminal voltage (blue), open circuit (gray)");
ShowFigure();
```

```text
time constant 10 s
read after (s)  resistance (mohm)
0               60.0
0.1             60.4
1               63.8
10              85.3
30              98.0
steady state 100 mohm; two-wire at the instant: 100 mohm
test current 0.1 A: drop 6 mV at the instant, resolution 10.0 mohm
test current 1.0 A: drop 60 mV at the instant, resolution 1.0 mohm
test current 3.0 A: drop 180 mV at the instant, resolution 0.3 mohm
radio burst 0.5 A for 5 ms: drop 30.0 mV (polarisation adds 0.010 mV)
voltage just before the load is released: 3.7020 V; 30 s after: 3.7981 V
```

![Figure 1](lesson.cs_images/cell-002-1.png)

At the instant the 1 A load switches on, the cell drops 60 mV: **60 mΩ**, the ohmic part. Read 0.1 s later the answer is 60.4 mΩ, after 1 s 63.8 mΩ, after 10 s **85.3 mΩ**, and at steady state 100 mΩ, as the polarisation builds with its 10 s time constant. With the voltmeter clipped to the load's leads instead of the cell, the 2 × 20 mΩ of contacts are added and the instant reading is 100 mΩ, two thirds too high. A 1 mV meter resolves 10 mΩ at 0.1 A, 1 mΩ at 1 A and 0.3 mΩ at 3 A. A radio burst of 0.5 A for 5 ms sees essentially only $R_0$: a 30 mV dip. At the end of the step the cell sits at 3.702 V, jumps back by 60 mV at once and recovers to 3.798 V in 30 s.

## Check

```ndsharp
Check(Abs(R0 + R1*(1 - Math.Exp(-1)) - 0.08528) < 1e-5, "resistance read after 10 s");
Check(Abs(V(39.999) - 3.7020) < 1e-4, "voltage before the release");
Check(Abs(0.5*R1*(1 - Math.Exp(-5e-3/tau)) - 1.0e-5) < 1e-7, "polarisation during a burst");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A battery's internal resistance is not one number: there is a fast, ohmic part, and a slow part that comes from the chemistry and builds up over seconds. A load step shows both: the instant drop divided by the current is the ohmic resistance, what matters for short bursts like a radio transmission or a motor start; the drop after seconds or minutes includes the polarisation, what matters for a sustained load. A measurement must therefore state when it was taken (datasheets give "1 kHz AC resistance", which is close to the ohmic part, and "DC resistance after 10 s"). It must also be taken with four wires: the current through its own leads, the voltmeter on the cell's tabs, otherwise the contacts, often as large as the cell's own resistance, are measured too. Finally, the test current must be large enough for the voltmeter to resolve the drop: an amp or more for a cell of tens of milliohms.

## Limits

- The model has one RC branch; real cells have several time constants, from milliseconds to hours.
- The resistance changes with the state of charge, the temperature (it doubles or more near 0 °C) and the age of the cell.
- The open-circuit voltage is taken as constant during the test; a long test at high current also discharges the cell.
- The voltmeter is ideal apart from its resolution; its sampling time must be known to say what "the instant" means.
- AC impedance meters at 1 kHz measure a related but different quantity.

## Exercises

1. What resistance does a reading taken 1 s after the step give?
2. What is the terminal voltage at the instant of a 3 A step?
3. With two wires and a 0.1 A test current, what is the reading at the instant and its resolution?

### Solutions

1. 63.8 mΩ.
2. $3.80 - 3\cdot0.060 = 3.62$ V.
3. 100 mΩ (60 of cell, 40 of contacts), resolved to 10 mΩ: a poor measurement on both counts.
