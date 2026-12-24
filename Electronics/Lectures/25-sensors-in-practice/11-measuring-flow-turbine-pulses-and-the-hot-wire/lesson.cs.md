# 25.11 Measuring flow: turbine pulses and the hot wire

**Question.** A garden irrigation controller counts litres with a small turbine that gives pulses; a ventilation system measures air speed by how much power a heated wire needs to stay hot. How is a pulse rate turned into litres per minute, why does counting pulses for one second give poor resolution at low flow and how does measuring the period fix it, and how does a hot-wire sensor turn power into velocity?

**You need:** [lesson 25.5](../05-hall-and-reed-sensors/lesson.m.md) (Hall sensors), [lesson 28.1](../../28-microcontrollers/01-timers-and-pwm-resolution/lesson.m.md) (timers) and [lesson 15.16](../../15-power-electronics/16-heat/lesson.m.md) (heat transfer). **You get:** the pulse frequency and its counting and period-measurement resolution from 1 to 30 L/min, the power of a constant-temperature hot wire against air speed, the speed from a power reading, and the sensitivity of the hot wire at low and high speed.

## The circuit

**Turbine.** A rotor with a magnet spins in the water and a Hall sensor gives one pulse per passage; the meter's "K-factor" is the number of pulses per litre. A microcontroller either counts pulses in a fixed gate time, or measures the time between pulses with a timer running at 1 MHz.

**Hot wire.** A thin wire is kept 50 K above the air by a bridge and an amplifier; the power it needs follows King's law: a conduction term plus a convection term that grows as the square root of the speed.

| Symbol | Meaning | Value |
|---|---|---|
| $K$ | turbine K-factor | 450 pulses per litre |
| flow | range | 1 to 30 L/min |
| gate | counting time | 1 s |
| timer | clock for period measurement | 1 MHz |
| $A$, $B$ | King's law constants | 1.0 mW/K, 1.5 mW/(K·(m/s)^0.5) |
| $\Delta T$ | wire above the air | 50 K |

The values are **chosen for the lesson**.

## Equations

**Turbine.** The pulse frequency is $f = K Q/60$ with $Q$ in L/min. Counting for a gate time $T_g$ gives an integer count, so a resolution of one pulse:

$$\frac{\delta Q}{Q} = \frac{1}{f T_g} \tag{1}$$

Measuring one period with a timer of clock $f_{clk}$ gives a resolution of one clock tick:

$$\frac{\delta Q}{Q} = \frac{f}{f_{clk}} \tag{2}$$

so counting is good at high frequency and period measurement at low frequency.

**Hot wire.** At constant temperature,

$$P = \left(A + B\sqrt{v}\right)\Delta T, \qquad v = \left(\frac{P/\Delta T - A}{B}\right)^2 \tag{3}$$

and its sensitivity $\mathrm{d}P/\mathrm{d}v = B\Delta T/(2\sqrt v)$ falls as the speed grows.

## Compute

```ndsharp
double K = 450, Tg = 1, fclk = 1e6;
Console.WriteLine("flow (L/min)  pulses (Hz)  counting 1 s (%)  period (%)");
foreach (var Q in new[] { 1.0, 2, 5, 10, 30 })
{
    var f = K*Q/60;
    Console.WriteLine($"{Q,-12}  {f,-11:0.00}  {100/(f*Tg),-16:0.00}  {100*f/fclk:0.0000}");
}
Console.WriteLine($"flows are equal in resolution at {Math.Sqrt(fclk/Tg):0.0} Hz ({Math.Sqrt(fclk/Tg)*60/K:0.00} L/min)");
Console.WriteLine($"a 10 L counted in pulses: {10*K}");
double A = 1e-3, B = 1.5e-3, dT = 50;
Console.WriteLine("air speed (m/s)  power (mW)  sensitivity (mW per m/s)");
foreach (var v in new[] { 0.0, 0.5, 1, 2, 5, 10, 20 })
{
    var sv = v > 0 ? (B*dT/(2*Math.Sqrt(v))*1e3).ToString("0.00") : "inf";
    Console.WriteLine($"{v,-15}  {(A + B*Math.Sqrt(v))*dT*1e3,-10:0.0}  {sv}");
}
Console.WriteLine($"a reading of 200 mW means {Math.Pow((0.2/dT - A)/B, 2):0.00} m/s");
var vv = Linspace(0, 20, 300);
NewFigure();
Plot(vv, vv.Map(x => (A + B*Math.Sqrt(x))*dT*1e3), "#2a78d6", 2, label: "power");
XLabel("air speed (m/s)"); YLabel("heating power (mW)");
Title("Constant-temperature hot wire: power against speed (blue)");
ShowFigure();
```

```text
flow (L/min)  pulses (Hz)  counting 1 s (%)  period (%)
1             7.50         13.33             0.0008
2             15.00        6.67              0.0015
5             37.50        2.67              0.0038
10            75.00        1.33              0.0075
30            225.00       0.44              0.0225
flows are equal in resolution at 1000.0 Hz (133.33 L/min)
a 10 L counted in pulses: 4500
air speed (m/s)  power (mW)  sensitivity (mW per m/s)
0                50.0        inf
0.5              103.0       53.03
1                125.0       37.50
2                156.1       26.52
5                217.7       16.77
10               287.2       11.86
20               385.4       8.39
a reading of 200 mW means 4.00 m/s
```

![Figure 1](lesson.cs_images/cell-002-1.png)

With 450 pulses per litre the turbine gives **7.5 Hz** at 1 L/min and 225 Hz at 30 L/min. Counting pulses for one second resolves only one pulse: **13 %** at 1 L/min and 0.44 % at 30 L/min. Timing one period with a 1 MHz clock resolves 0.0008 % to 0.02 %; the two methods would be equal only at 1 kHz (133 L/min), so over this whole range period measurement wins. Volume, on the other hand, is simply the total count: 10 L is 4500 pulses. The hot wire 50 K above the air needs 50 mW in still air, 125 mW at 1 m/s and 385 mW at 20 m/s; a reading of 200 mW means **4.0 m/s**. Its sensitivity falls from 37.5 mW per m/s at 1 m/s to 8.4 at 20 m/s.

## Check

```ndsharp
Check(Abs(K*1/60 - 7.5) < 1e-12 && Abs(100/7.5 - 13.33) < 0.01, "turbine counting");
Check(Abs(Math.Sqrt(fclk/Tg) - 1000) < 1e-9, "equal resolution frequency");
Check(Abs(Math.Pow((0.2/dT - A)/B, 2) - 4) < 1e-9 && Abs((A + B*1)*dT - 0.125) < 1e-12, "hot wire");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A turbine meter turns flow into a frequency, which a microcontroller measures with no analogue electronics at all. For the *volume* nothing is easier: count the pulses. For the *rate*, counting in a fixed window is coarse when the pulses are few: at low flow a one-second window holds a handful of pulses. Measuring the time between pulses with a fast timer turns the problem around, and is the better method below a frequency equal to the square root of the timer clock over the gate time; firmware often combines the two. A hot-wire anemometer measures the cooling of a heated element: the power needed to keep it at a fixed temperature above the air grows as the square root of the speed. It is fast and has no moving parts, but it is most sensitive at low speed and needs the air temperature to be measured too, since only the difference matters.

## Limits

- The K-factor is a constant; real turbines are non-linear at the bottom of their range, where friction slows the rotor, and depend on the liquid's viscosity.
- The pulses are clean; a Hall sensor near a pump may need filtering, and air bubbles give false counts.
- King's constants depend on the gas, its temperature and pressure; the sensor must be calibrated in its real conditions.
- The hot wire measures the speed at one point; the flow in a duct is not uniform.
- Pressure-difference flow meters (orifice, Venturi) and ultrasonic ones are not treated.

## Exercises

1. What is the counting resolution at 0.5 L/min with a one-second window?
2. What is the resolution of the volume when 4500 pulses are counted?
3. What air speed does a 300 mW reading mean?

### Solutions

1. 3.75 pulses per second: one pulse is 26.7 %.
2. One pulse in 4500: 0.022 %.
3. $((0.3/50 - 0.001)/0.0015)^2 = 11.1$ m/s.
