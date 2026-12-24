# 28.5 Power and sleep: duty cycle, race to sleep and the battery

**Question.** A microcontroller that wakes up, measures and goes back to sleep spends most of its life asleep: what is its average current as a function of the period, and how many years does a coin cell last? Is it better to run the task slowly at a low clock, or fast and sleep longer? And what does the internal resistance of the battery do to a current pulse at the end of its life?

**You need:** [chapter 28.3](../03-interrupts-latency-and-jitter/lesson.m.md) (interrupts and latency) and [chapter 1.1](../../01-circuits-constant-in-time/01-charge-current-voltage-power/lesson.m.md) (charge, current, voltage and power). **You get:** the current of a processor as a function of the clock, the average current of a duty-cycled system, the charge per task at different clocks, the life of a battery and the maximum pulse at its end of life.

## The circuit

A battery (open-circuit voltage and internal resistance), a decoupling capacitor and a microcontroller that draws a current alternately high and low.

| Symbol | Meaning | Value |
|---|---|---|
| $I_0$, $k$ | static current and slope with the clock | 0.3 mA, 0.3 mA/MHz |
| $I_s$ | sleep current | 2 µA |
| $t_a$ | active time of each cycle (wake-up included) | 5 ms at 16 MHz |
| $Q_{bat}$ | battery | 220 mAh, 80 % usable |
| $V_{oc}$, $R_i$ | battery new, at the end of life | 3.0 V and 15 Ω, 2.7 V and 100 Ω |
| $V_{BOD}$ | brown-out threshold | 1.8 V |
| $C$, pulse | decoupling, load pulse | 1 mF, 20 mA for 5 ms |

The values are **chosen for the lesson** and typical of a coin cell and of a small microcontroller.

```ndsharp
Schematic("Battery, its internal resistance, the decoupling and the load",
    "vsource 0,3 0,8 3 V",
    "resistor 0,8 4,8 Ri 15 ohm",
    "wire 4,8 8,8",
    "capacitor 8,8 8,3 C 1 mF",
    "wire 8,8 12,8",
    "resistor 12,8 12,3 MCU 600 ohm",
    "wire 0,3 12,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Current and clock.** $I_{act}(f) = I_0 + kf$: a static part and a part that follows the clock.

**Average current.** With a period $T$ and an active time $t_a$,

$$\bar I = \frac{I_{act}t_a + I_s(T - t_a)}{T},\qquad \text{life} = \frac{\eta\,Q_{bat}}{\bar I} \tag{1}$$

where $\eta$ is the usable part. At a long period $\bar I \to I_s$: the sleep current is the floor.

**Race to sleep.** A task of $N$ cycles at clock $f$ takes $N/f$ and the charge

$$Q_{task}(f) = (I_0 + kf)\frac{N}{f} = \frac{I_0N}{f} + kN \tag{2}$$

falls with $f$ towards the limit $kN$: finishing quickly and sleeping costs less, as long as $I_0$ is not zero.

**Pulse.** The battery gives at most $I_{max} = (V_{oc} - V_{BOD})/R_i$ before the supply goes under the brown-out level, and a capacitor $C$ supplies a pulse of charge $Q$ with a droop $\Delta V = Q/C$.

## Compute

```ndsharp
double i0 = 0.3e-3, k = 0.3e-3/1e6, isl = 2e-6, ta = 5e-3, qb = 220e-3*3600*0.8, vbod = 1.8;
Func<double, double> ia = f => i0 + k*f;
foreach (var f in new[] { 1e6, 4e6, 16e6 })
    Console.WriteLine($"{f/1e6,2:0} MHz: {ia(f)*1e3:0.00} mA");

Console.WriteLine();
Console.WriteLine("T (s)   average (uA)   life (years)");
foreach (var T0 in new[] { 1.0, 10, 60, 600 })
{
    var im = (ia(16e6)*ta + isl*(T0 - ta))/T0;
    Console.WriteLine($"{T0,5:0}  {im*1e6,12:0.00}  {qb/im/3600/24/365,12:0.0}");
}

Console.WriteLine();
double N = 100e3, T = 60;
Console.WriteLine("f (MHz)  t (ms)  Q task (uC)  average (uA)");
foreach (var f in new[] { 1e6, 4e6, 16e6 })
{
    var t = N/f; var q = ia(f)*t;
    Console.WriteLine($"{f/1e6,7:0}  {t*1e3,6:0.00}  {q*1e6,11:0.0}  {(q + isl*(T - t))/T*1e6,12:0.00}");
}
Console.WriteLine($"limit k*N = {k*N*1e6:0.0} uC");

Console.WriteLine();
double imaxNew = (3.0 - vbod)/15, imaxEnd = (2.7 - vbod)/100;
Console.WriteLine($"maximum pulse: new {imaxNew*1e3:0} mA, end of life {imaxEnd*1e3:0} mA");
Console.WriteLine($"a 20 mA pulse: drop {0.02*15:0.00} V new, {0.02*100:0.00} V at the end; with 1 mF and 5 ms: {0.02*5e-3/1e-3:0.00} V");
var Tv = Logspace(0, 3, 40);
var life = Tv.Map(x => qb/((ia(16e6)*ta + isl*(x - ta))/x)/3600/24/365);
NewFigure();
Semilogx(Tv, life, "#2a78d6", 2, label: "life");
XLabel("period of the measurement T (s)"); YLabel("battery life (years)");
Title("Duty-cycled system: life against period");
ShowFigure();
```

```text
 1 MHz: 0.60 mA
 4 MHz: 1.50 mA
16 MHz: 5.10 mA

T (s)   average (uA)   life (years)
    1         27.49           0.7
   10          4.55           4.4
   60          2.42           8.3
  600          2.04           9.8

f (MHz)  t (ms)  Q task (uC)  average (uA)
      1  100.00         60.0          3.00
      4   25.00         37.5          2.62
     16    6.25         31.9          2.53
limit k*N = 30.0 uC

maximum pulse: new 80 mA, end of life 9 mA
a 20 mA pulse: drop 0.30 V new, 2.00 V at the end; with 1 mF and 5 ms: 0.10 V
```

![Figure 2](lesson.cs_images/cell-003-1.png)

The current is 0.60, 1.50 and 5.10 mA at 1, 4 and 16 MHz. With the active window of 5 ms at 16 MHz the average is 27.5 µA for a measurement every second (**0.7 years** with 176 mAh usable), 4.55 µA every 10 s (4.4 years), **2.42 µA** every minute (**8.3 years**) and 2.04 µA every 10 minutes (9.8 years): the life stops growing near the sleep current. A task of 100 000 cycles costs 60.0, 37.5 and **31.9 µC** at 1, 4 and 16 MHz, towards a limit of 30.0 µC; over a period of one minute the averages are 3.00, 2.62 and 2.53 µA. The battery new can give 80 mA before the brown-out, at the end of life **9 mA**: a pulse of 20 mA drops 0.30 V new and 2.00 V at the end of life, while a capacitor of 1 mF lets the pulse draw only 0.10 V.

## Check

```ndsharp
Check(Abs(ia(16e6)*1e3 - 5.1) < 1e-9 && Abs(ia(1e6)*1e3 - 0.6) < 1e-9, "current");
Check(Abs((ia(16e6)*ta + isl*(60 - ta))/60*1e6 - 2.42) < 0.01 && Abs(qb/((ia(16e6)*ta + isl*(60 - ta))/60)/3600/24/365 - 8.3) < 0.05 && Abs(qb/((ia(16e6)*ta + isl*(1 - ta))/1)/3600/24/365 - 0.7) < 0.05, "average and life");
Check(Abs(ia(16e6)*N/16e6*1e6 - 31.9) < 0.05 && Abs(ia(1e6)*N/1e6*1e6 - 60) < 1e-6 && Abs(k*N*1e6 - 30) < 1e-9, "race to sleep");
Check(Abs(imaxNew*1e3 - 80) < 1e-9 && Abs(imaxEnd*1e3 - 9) < 1e-9 && Abs(0.02*5e-3/1e-3 - 0.1) < 1e-12, "pulse");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The average current of a duty-cycled system is the sleep current plus the active charge divided by the period (equation 1): at a short period the active part decides, at a long one the sleep current is the floor, so the life of the battery is limited by the sleep current and the self-discharge, not by the processor. Because the static part $I_0$ does not follow the clock, a faster clock finishes sooner and costs less charge per task (equation 2) as long as there is a sleep state to go to; the gain is 47 % from 1 to 16 MHz and the rest is bounded by $kN$. At the end of life the battery resistance is the limit of the pulses, not its charge: the radio or the motor of the example would reset the system long before the charge of the cell is used, if there is no capacitor.

## Limits

- The battery model is a source with a resistance; a real coin cell has a diffusion effect (the voltage recovers slowly) and a capacity that falls with the pulse current and with the cold.
- Self-discharge (about 1 % a year for lithium) and the leakage of the capacitors are not included; at 2 µA they are not negligible.
- The 5 ms window includes the oscillator start and the measurement; the current of the sensors, of the pull-ups and of the regulator (its quiescent current) are in $I_s$ only if they are small.
- The linear $I_0 + kf$ is an approximation; the voltage also changes the current, and some oscillators have their own start-up charge.
- A lower supply voltage saves power but limits the maximum clock of the part; the datasheet gives the pairs.

## Exercises

1. What is the life with a measurement every 5 minutes?
2. What sleep current would halve the life of the 60 s system?
3. What capacitor holds the droop of a 20 mA pulse of 5 ms to 50 mV?

### Solutions

1. $\bar I = (25.5\,\mu\mathrm{C} + 2\,\mu\mathrm{A}\cdot299.995\,\mathrm{s})/300\,\mathrm{s} = 2.09$ µA, so $633\,\mathrm{C}/2.09\,\mu\mathrm{A}\approx9.6$ years.
2. Halving the life doubles the average, 4.84 µA, so $I_s \approx 4.84 - 0.425 = 4.4$ µA (the active part is 0.425 µA of the average).
3. $C = Q/\Delta V = 100\,\mu\mathrm{C}/0.05\,\mathrm{V} = 2$ mF.
