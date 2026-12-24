# 30.1 RC servos: the pulse, the resolution and the supply

**Question.** A hobby servo takes a pulse of 1 to 2 ms every 20 ms and turns to the angle that the pulse width says: how fine is the angle that a timer can ask for, and how much does the jitter of an interrupt move the horn? How many servos can one timer drive, and what does the supply do when several of them move or stall at the same time?

**You need:** [chapter 28.1](../../28-microcontrollers/01-timers-and-pwm-resolution/lesson.m.md) (timers and PWM) and [chapter 28.3](../../28-microcontrollers/03-interrupts-latency-and-jitter/lesson.m.md) (interrupts, latency and jitter). **You get:** the angle as a function of the pulse width, the angular resolution of an 8-bit and a 16-bit timer, the angle error of a pulse made in an interrupt, the number of servos per timer, and the voltage of the supply with $N$ servos moving or stalled.

## The circuit

A servo is a motor, a gearbox, a potentiometer and a small control circuit: it compares the width of the pulse with the position of the potentiometer and drives the motor to zero the difference. The supply feeds the motor and the logic through a source with a resistance.

| Symbol | Meaning | Value |
|---|---|---|
| pulse | width for the range of the servo | 1000 to 2000 µs = 90° (centre 1500 µs) |
| frame | period | 20 ms |
| dead band | pulse change that is ignored | 5 µs |
| $I_{run}$, $I_{stall}$ | current moving, stalled | 0.25 A, 1.2 A |
| $V_0$, $R_s$ | supply and its resistance | 5.0 V, 0.3 Ω |
| $V_{min}$ | level under which the logic resets | 4.5 V |

The values are **chosen for the lesson**, typical of a small servo; the data sheet of the one used gives the real ones.

## Equations

**Angle and pulse.** With 90° for 1000 µs, a change of 1 µs is $0.09°$ and

$$\theta = 0.09\,(w - 1500\,\mu\mathrm{s}) \;[\text{degrees}] \tag{1}$$

**Resolution.** A timer with a tick $t_k$ makes the pulse in steps of $t_k$: $0.09\,t_k$ degrees per step ($t_k$ in µs), but never finer than the dead band of the servo.

**Jitter.** A pulse started and ended in interrupts has the jitter $\Delta t$ of chapter 28.3 and the angle error is $0.09\,\Delta t$.

**Slots.** One timer with one compare can make one pulse at a time; with pulses of up to 2 ms and a guard of 0.5 ms the slot is 2.5 ms and the number of servos is $\lfloor 20/2.5\rfloor$.

**Supply.** With $N_r$ servos moving and $N_s$ stalled the current is $I = N_rI_{run} + N_sI_{stall}$ and the voltage at the servos is $V_0 - R_sI$.

## Compute

```ndsharp
double k = 0.09;
foreach (var w in new[] { 1000, 1500, 2000 })
    Console.WriteLine($"pulse {w} us: {k*(w - 1500):+0.0;-0.0} deg");
Console.WriteLine();
Console.WriteLine("timer                    tick (us)  steps/90 deg  deg/step  effective (deg)");
double db = 5*k;
var tks = new[] { 0.5, 4 }; var names = new[] { "16-bit, 16 MHz / 8", "8-bit, 16 MHz / 64" };
for (int i = 0; i < 2; i++)
{
    var st = 1000/tks[i]; var dg = k*tks[i];
    Console.WriteLine($"{names[i],-22}  {tks[i],9:0.0}  {st,12:0}  {dg,8:0.000}  {Math.Max(dg, db),15:0.000}");
}
Console.WriteLine($"dead band 5 us = {db:0.00} deg");
Console.WriteLine($"jitter of 12.5 us in an interrupt: {k*12.5:0.000} deg peak to peak");
Console.WriteLine($"servos per timer: {(int)Math.Floor(20/2.5)}");
Console.WriteLine($"sweep of 90 deg in 1 s: {1000*0.02:0} us per frame = {1000*0.02/0.5:0} ticks of 0.5 us");

Console.WriteLine();
Console.WriteLine("N   moving: V (V)   stalled: V (V)");
double v0 = 5, rs = 0.3;
for (int n = 1; n <= 6; n++)
    Console.WriteLine($"{n}   {v0 - rs*n*0.25,13:0.00}   {v0 - rs*n*1.2,14:0.00}");
int nmax = (int)Math.Floor((v0 - 4.5)/(rs*1.2));
Console.WriteLine($"stalled servos before the logic resets: {nmax}");
var nv = Arange(0, 7.0);
NewFigure();
Plot(nv, nv.Map(n => v0 - rs*n*0.25), "#2a78d6", 2, label: "moving");
Plot(nv, nv.Map(n => v0 - rs*n*1.2), "#eb6834", 2, label: "stalled");
Plot(nv, nv.Map(n => 4.5), "#8c8c8c", 1, label: "reset level");
XLabel("servos"); YLabel("supply at the servos (V)");
Title("Supply against the number of servos: moving and stalled");
ShowFigure();
```

```text
pulse 1000 us: -45.0 deg
pulse 1500 us: +0.0 deg
pulse 2000 us: +45.0 deg

timer                    tick (us)  steps/90 deg  deg/step  effective (deg)
16-bit, 16 MHz / 8            0.5          2000     0.045            0.450
8-bit, 16 MHz / 64            4.0           250     0.360            0.450
dead band 5 us = 0.45 deg
jitter of 12.5 us in an interrupt: 1.125 deg peak to peak
servos per timer: 8
sweep of 90 deg in 1 s: 20 us per frame = 40 ticks of 0.5 us

N   moving: V (V)   stalled: V (V)
1            4.93             4.64
2            4.85             4.28
3            4.78             3.92
4            4.70             3.56
5            4.63             3.20
6            4.55             2.84
stalled servos before the logic resets: 1
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The pulse of 1000, 1500 and 2000 µs gives −45°, 0° and +45°. A 16-bit timer with a tick of 0.5 µs has 2000 steps of 0.045° and an 8-bit timer with a tick of 4 µs has 250 steps of **0.36°**; the dead band of the servo (5 µs) is 0.45°, so both are finer than the servo can use, and the 8-bit timer is enough. An interrupt with the jitter of 12.5 µs (chapter 28.3) moves the horn by **1.125°** peak to peak, 2.5 times the dead band. One timer makes 8 pulses of 2.5 ms in a frame. A sweep of 90° in 1 s is 20 µs, or 40 ticks, per frame. With a supply of 5.0 V and 0.3 Ω, four moving servos bring the rail to 4.70 V, six to 4.55 V; a single stalled servo gives 4.64 V and **two** stalled ones 4.28 V, under the reset level of 4.5 V.

## Check

```ndsharp
Check(Abs(k*(2000 - 1500) - 45) < 1e-12 && Abs(k*0.5 - 0.045) < 1e-12 && Abs(k*4 - 0.36) < 1e-12 && Abs(db - 0.45) < 1e-12, "angle and resolution");
Check(Abs(k*12.5 - 1.125) < 1e-12 && k*12.5 > 2.4*db && Math.Floor(20/2.5) == 8, "jitter and slots");
Check(Abs(v0 - rs*4*0.25 - 4.7) < 1e-12 && Abs(v0 - rs*6*0.25 - 4.55) < 1e-12 && Abs(v0 - rs*1*1.2 - 4.64) < 1e-12 && Abs(v0 - rs*2*1.2 - 4.28) < 1e-12, "supply");
Check(nmax == 1 && Abs(1000*0.02/0.5 - 40) < 1e-12, "stalled servos and sweep");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The pulse width is the command: 0.09° per microsecond, so what limits the position is not the timer but the dead band of the servo (0.45°) and the **jitter of the pulse**: a pulse made by software in interrupts moves the horn by 1.1°, a pulse made by the timer in hardware (compare output) has no jitter, and an 8-bit timer is already finer than the servo. A single timer drives 8 servos in time slots. The supply is the weak point: the servo is a motor and its current is that of the load, from 0.25 A moving to 1.2 A stalled, and the resistance of the source drops the rail until the logic of the controller resets. The servos are powered from their own supply, with a common ground, and a capacitor at the servo cable.

## Limits

- The range of 90° for 1000 µs is one common choice; others have 180° for the same pulse, and the pulse limits of each servo are in its data sheet.
- The currents are a model of a small servo; the current of a motor that holds a load is proportional to the torque, and the peak at the start is larger than the running current.
- The supply is a resistor; a real source (a battery, a regulator with a current limit) has an inductance and a limit, and it will reset or sag in a different way.
- The slot of 2.5 ms is a simple scheme; the pulses may overlap if the hardware has more than one compare channel, and many servos are driven with a dedicated chip.
- A digital servo has a frame of 3 ms or less and a different dead band; the 20 ms is for analogue servos.

## Exercises

1. What pulse gives +30°?
2. What is the supply with 3 servos moving and 1 stalled?
3. What source resistance lets two stalled servos keep the rail above 4.5 V?

### Solutions

1. $1500 + 30/0.09 = 1833$ µs.
2. $I = 3\cdot0.25 + 1.2 = 1.95$ A and $V = 5.0 - 0.3\cdot1.95 = 4.42$ V (under the reset level).
3. $(5.0 - 4.5)/(2\cdot1.2) = 0.208$ Ω.
