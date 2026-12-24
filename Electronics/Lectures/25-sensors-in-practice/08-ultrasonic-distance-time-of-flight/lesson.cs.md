# 25.8 Ultrasonic distance: time of flight, temperature and range

**Question.** An ultrasonic module sends a 40 kHz burst and times the echo. How is the time converted into a distance, how much does the air temperature bias the result, what limits the shortest and the longest distance, and how many measurements per second can it make?

**You need:** [lesson 14.1](../../14-sound-spectrum-equalisation/01-sound-as-a-signal/lesson.m.md) (sound as a signal) and [lesson 28.1](../../28-microcontrollers/01-timers-and-pwm-resolution/lesson.m.md) (timers). **You get:** the speed of sound against the temperature, the distance error when the temperature is not compensated, the resolution of a microsecond timer, the echo level against the distance with spreading and absorption, the blind zone and the measurement rate.

## The circuit

A transmitter and a receiver transducer side by side; a microcontroller starts a timer when it sends the burst and stops it at the first echo above a threshold. The target is a flat wall.

| Symbol | Meaning | Value |
|---|---|---|
| $f$ | ultrasound frequency | 40 kHz |
| $c(T)$ | speed of sound | $331.3 + 0.606\,T$ m/s ($T$ in °C) |
| assumed $T$ | in the firmware | 20 °C |
| timer | resolution | 1 µs |
| $L_0$ | echo level at 0.3 m (round trip 0.6 m) | 60 dB above the threshold |
| $\alpha$ | absorption of air at 40 kHz | 1.3 dB/m |
| ringing | transducer after the burst | 1.0 ms |

The values are **chosen for the lesson**.

## Equations

The sound goes to the wall and back, so the distance is

$$d = \frac{c\,t}{2}, \qquad c = 331.3 + 0.606\,T \tag{1}$$

If the firmware assumes $T_0$ but the air is at $T$, the relative error is $c(T_0)/c(T) - 1$, about 0.18 % per kelvin.

**Resolution.** A timer step $\Delta t$ is a distance step $c\,\Delta t/2$.

**Echo level** from a wall at distance $d$ (the path is $2d$, the wall acts as a mirror, spreading as $1/r$ in amplitude):

$$L(d) = L_0 - 20\log_{10}\frac{2d}{0.6\,\mathrm m} - \alpha\,(2d - 0.6\,\mathrm m) \tag{2}$$

and the maximum range is where $L$ falls to the threshold (0 dB).

**Blind zone:** an echo that returns while the transducer still rings is lost: $d_{min} = c\,t_{ring}/2$. **Rate:** the next burst must wait for the echoes of the farthest target: $1/(2d_{max}/c)$.

## Compute

```ndsharp
double C(double T) => 331.3 + 0.606*T;
Console.WriteLine("T (C)   c (m/s)   echo time for 1 m (ms)   reading if 20 C assumed (m)   error (%)");
foreach (var T in new[] { -10.0, 0, 20, 40 })
{
    var t = 2/C(T);
    var dr = C(20)*t/2;
    Console.WriteLine($"{T,-6:0.##}  {C(T),-8:0.0}  {t*1e3,-23:0.000}  {dr,-28:0.0000}  {100*(dr - 1):+0.00;-0.00}");
}
Console.WriteLine($"sensitivity: {100*0.606/C(20):0.000} % per kelvin at 20 C");
Console.WriteLine($"resolution of a 1 us timer: {C(20)*1e-6/2*1e3:0.000} mm");
Console.WriteLine();
double L0 = 60, a = 1.3;
double L(double d) => L0 - 20*Math.Log10(2*d/0.6) - a*(2*d - 0.6);
Console.WriteLine("distance (m)   echo level (dB over threshold)");
foreach (var d in new[] { 0.3, 1, 2, 4, 6, 8 })
    Console.WriteLine($"{d,-12:0.##}   {L(d):0.0}");
double lo = 1, hi = 20;
for (int it = 0; it < 60; it++) { var mid = (lo + hi)/2; if (L(mid) > 0) lo = mid; else hi = mid; }
double dmax = lo;
Console.WriteLine($"maximum range: {dmax:0.00} m");
double dmin = C(20)*1e-3/2;
Console.WriteLine($"blind zone: {dmin*100:0.0} cm; rate for the full range: {1/(2*dmax/C(20)):0.0} measurements per second");
var dd = Linspace(0.3, 10, 200);
NewFigure();
Plot(dd, dd.Map(L), "#2a78d6", 2, label: "echo");
Plot(dd, dd.Map(x => 0.0), "#8c8c8c", 1, label: "threshold");
XLabel("distance (m)"); YLabel("echo over threshold (dB)");
Title("Echo from a wall: spreading and absorption of air at 40 kHz");
ShowFigure();
```

```text
T (C)   c (m/s)   echo time for 1 m (ms)   reading if 20 C assumed (m)   error (%)
-10     325.2     6.149                    1.0559                        +5.59
0       331.3     6.037                    1.0366                        +3.66
20      343.4     5.824                    1.0000                        +0.00
40      355.5     5.625                    0.9659                        -3.41
sensitivity: 0.176 % per kelvin at 20 C
resolution of a 1 us timer: 0.172 mm

distance (m)   echo level (dB over threshold)
0.3            60.0
1              47.7
2              39.1
4              27.9
6              19.2
8              11.5
maximum range: 11.26 m
blind zone: 17.2 cm; rate for the full range: 15.2 measurements per second
```

![Figure 1](lesson.cs_images/cell-002-1.png)

At 20 °C sound travels at 343.4 m/s and the echo of a wall at 1 m returns after **5.824 ms**. If the firmware assumes 20 °C, the same wall reads 1.0366 m at 0 °C (+3.66 %), 1.0559 m at −10 °C and 0.9659 m at 40 °C: **0.176 % per kelvin**, much more than the resolution of a 1 µs timer (0.172 mm). The echo is 60 dB above the threshold at 0.3 m, 47.7 dB at 1 m, 27.9 dB at 4 m and 11.5 dB at 8 m; it reaches the threshold at **11.26 m** with this wall and these values. The ringing of 1 ms hides everything closer than **17.2 cm**, and waiting for echoes from 11.26 m allows 15.2 measurements per second.

## Check

```ndsharp
Check(Abs(C(20) - 343.42) < 0.01 && Abs(2/C(20)*1e3 - 5.824) < 0.001, "speed and time");
Check(Abs(C(20)/C(0) - 1 - 0.0366) < 0.0001, "temperature error");
Check(Abs(L(dmax)) < 1e-6 && Abs(dmax - 11.26) < 0.005, "maximum range");
Check(Abs(dmin - 0.1717) < 0.0001, "blind zone");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

An ultrasonic sensor measures a *time*, and the time becomes a distance through the speed of sound, which depends on the air temperature: without a thermometer the reading drifts by almost 2 mm per metre per kelvin, an error far larger than the resolution of any timer. So the first improvement of such a sensor is not a faster timer but a temperature sensor (and, for the best accuracy, humidity). The range is limited at both ends: near, by the ringing of the transducer after the burst (a blind zone of some centimetres); far, by the loss of the echo with distance, 6 dB per doubling of the path plus the absorption of the air, which grows quickly with the frequency. The repetition rate is set by the longest echo the sensor must wait for, so a sensor that looks far is a slow sensor.

## Limits

- The target is a large flat wall facing the sensor; a small, soft or slanted target returns much less (falling as $1/d^2$ in amplitude for a small target) and cheap modules quote 2–4 m for this reason.
- The absorption of 1.3 dB/m is a typical value at 40 kHz; it depends on humidity and temperature.
- The threshold detection of the first echo adds an error of up to a cycle (8.6 mm at 40 kHz); correlation or phase detection does better.
- Multiple reflections, echoes of earlier bursts and other sensors working nearby cause false readings.
- Wind and temperature gradients bend and slow the sound; the model has still, uniform air.

## Exercises

1. What is the speed of sound at 30 °C, and the echo time from 2 m?
2. A reading of 3.000 m was taken with 20 °C assumed at an actual 5 °C: what is the true distance?
3. How many measurements per second are possible if the range is limited to 4 m?

### Solutions

1. $331.3 + 18.2 = 349.5$ m/s; $4/349.5 = 11.44$ ms.
2. The time was $6/343.4$ s, so $d = 334.3\cdot6/(2\cdot343.4) = 2.920$ m.
3. $343.4/8 = 42.9$ per second.
