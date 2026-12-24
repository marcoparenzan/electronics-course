# 13.14 Reading a step response: from overshoot and peak time to damping and frequency

**Question.** A loop answers a step with a ring and a settle. Without a model, from the trace alone, how do you read the overshoot, the peak time, the rise time and the settling time, and turn them into the damping ratio and the natural frequency of an equivalent second-order system?

**You need:** [lesson 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md) (second-order systems) and [lesson 13.3](../03-step-response-and-steady-state-error/lesson.m.md) (step response). **You get:** the four figures of merit measured on a computed step response, the damping ratio and natural frequency recovered from them, the error of the recovery, and the table of overshoot against damping.

## The circuit

A closed loop whose step response is that of a second-order system with damping ratio $\zeta$ and natural frequency $\omega_n$ (unknown to the reader of the trace); the response is sampled at 10 kHz.

| Symbol | Meaning | Value |
|---|---|---|
| $\zeta$ | damping ratio (to be found) | 0.3 |
| $f_n$ | natural frequency (to be found) | 5 Hz |
| sampling | of the trace | 10 kHz, 2 s |
| tolerance | settling band | ±2 % |

The values are **chosen for the lesson**.

## Equations

For $\zeta < 1$ the unit step response is

$$y(t) = 1 - \frac{e^{-\zeta\omega_n t}}{\sqrt{1 - \zeta^2}}\sin\!\left(\omega_d t + \arccos\zeta\right), \qquad \omega_d = \omega_n\sqrt{1 - \zeta^2} \tag{1}$$

**Overshoot and peak time:**

$$M_p = e^{-\pi\zeta/\sqrt{1-\zeta^2}}, \qquad t_p = \frac{\pi}{\omega_d} \tag{2}$$

**Inverting them** from a measured trace:

$$\zeta = \frac{-\ln M_p}{\sqrt{\pi^2 + \ln^2 M_p}}, \qquad \omega_n = \frac{\pi}{t_p\sqrt{1 - \zeta^2}} \tag{3}$$

**Settling** within 2 %: about $4/(\zeta\omega_n)$. **Rise time** (10–90 %): about $1.8/\omega_n$ for moderate damping.

## Compute

```ndsharp
double z = 0.3, wn = 2*Math.PI*5, wd = wn*Math.Sqrt(1 - z*z);
var t = Enumerable.Range(0, 20001).Select(i => i*1e-4).ToArray();
var y = t.Map(x => 1 - Math.Exp(-z*wn*x)/Math.Sqrt(1 - z*z)*Math.Sin(wd*x + Math.Acos(z)));
int ip = Array.IndexOf(y, y.Max()); double ym = y[ip];
double Mp = ym - 1, tp = t[ip];
int i10 = Array.FindIndex(y, v => v >= 0.1), i90 = Array.FindIndex(y, v => v >= 0.9);
double tr = t[i90] - t[i10];
int last = Array.FindLastIndex(y, v => Math.Abs(v - 1) > 0.02);
double ts = t[last + 1];
Console.WriteLine($"measured: overshoot {100*Mp:0.0} %, peak time {tp*1e3:0.0} ms, rise time {tr*1e3:0.0} ms, settling (2 %) {ts*1e3:0} ms");
double ze = -Math.Log(Mp)/Math.Sqrt(Math.PI*Math.PI + Math.Log(Mp)*Math.Log(Mp));
double we = Math.PI/(tp*Math.Sqrt(1 - ze*ze));
Console.WriteLine($"recovered: zeta = {ze:0.0000}, fn = {we/(2*Math.PI):0.0000} Hz (true 0.3 and 5)");
Console.WriteLine($"rules: settling 4/(zeta wn) = {4/(z*wn)*1e3:0} ms, rise 1.8/wn = {1.8/wn*1e3:0.0} ms");
Console.WriteLine();
Console.WriteLine("zeta   overshoot (%)   extremes beyond 2 %");
foreach (var zz in new[] { 0.1, 0.2, 0.3, 0.5, 0.7, 0.9 })
{
    var m = Math.Exp(-Math.PI*zz/Math.Sqrt(1 - zz*zz));
    int np_ = 0; var mm = m;
    while (mm > 0.02) { np_++; mm *= m; }
    Console.WriteLine($"{zz,-5:0.##}  {100*m,-14:0.0}  {np_}");
}
NewFigure();
Plot(t.Map(x => x*1e3), y, "#2a78d6", 2, label: "step response");
Plot(t.Map(x => x*1e3), t.Map(x => 1.02), "#8c8c8c", 1, label: "+2 %");
Plot(t.Map(x => x*1e3), t.Map(x => 0.98), "#8c8c8c", 1, label: "-2 %");
XLim(0, 800);
XLabel("time (ms)"); YLabel("output");
Title("Step response: the peak and the 2 % band (gray)");
ShowFigure();
```

```text
measured: overshoot 37.2 %, peak time 104.8 ms, rise time 42.1 ms, settling (2 %) 358 ms
recovered: zeta = 0.3000, fn = 5.0014 Hz (true 0.3 and 5)
rules: settling 4/(zeta wn) = 424 ms, rise 1.8/wn = 57.3 ms

zeta   overshoot (%)   extremes beyond 2 %
0.1    72.9            12
0.2    52.7            6
0.3    37.2            3
0.5    16.3            2
0.7    4.6             1
0.9    0.2             0
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The trace overshoots by **37.2 %**, peaks at **104.8 ms**, rises from 10 % to 90 % in 42.1 ms and stays within ±2 % from 358 ms. From the overshoot and the peak time alone, equations (3) give back $\zeta = 0.3000$ and $f_n = 5.0014$ Hz, within 0.03 % of the true values (the error is the sampling of the peak). The rules of thumb are rougher: $4/(\zeta\omega_n)$ predicts 424 ms of settling (it follows the envelope, and the response happens to enter the band earlier), and $1.8/\omega_n$ predicts 57.3 ms of rise, made for a damping of about 0.5. The table gives the overshoot for each damping: 72.9 % and twelve extremes beyond 2 % at $\zeta = 0.1$, 16.3 % at 0.5, 4.6 % and a single overshoot at 0.7, 0.2 % at 0.9.

## Check

```ndsharp
Check(Abs(Mp - Math.Exp(-Math.PI*0.3/Math.Sqrt(1 - 0.09))) < 1e-4, "overshoot");
Check(Abs(tp - Math.PI/wd) < 1e-4, "peak time");
Check(Abs(ze - 0.3) < 1e-3 && Abs(we/(2*Math.PI) - 5) < 0.01, "recovered parameters");
Check(Abs(ts - 0.358) < 0.002, "settling time");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A step response is a fingerprint of the loop. Two readings on the oscilloscope — how far the first peak goes over the final value, and when it happens — are enough to give the damping ratio and the natural frequency of the dominant pair of poles, and from them the phase margin (roughly $100\zeta$ degrees for moderate damping) and the bandwidth. The overshoot depends on the damping only: 37 % means 0.3 (too lively for most loops), 5 % means 0.7 (the usual target), and a response with several visible rings has a damping below 0.3. The settling and rise times scale with $1/\omega_n$ for a given damping, which is how a loop is made faster without changing its shape. The rules of thumb are good for a first estimate; the equations, applied to a measured overshoot, are exact for a true second-order system.

## Limits

- The method assumes the response is dominated by one pair of complex poles; an extra real pole or a zero changes the overshoot and the timing (lesson 4.9).
- A noisy trace makes the peak and the final value uncertain; fit the whole curve, or average several steps.
- A large step may saturate the actuator, and a saturated loop responds slowly and without the linear overshoot (integrator windup, lesson 13.5).
- The settling time measured on the sampled trace is quantised by the ring crossings; the band of 2 % (or 5 %) must be stated.
- A steady-state error (type 0 loop) means the final value is not 1; the overshoot is then measured relative to the final value.

## Exercises

1. A trace overshoots by 10 %: what is the damping ratio?
2. With that damping, the peak is at 20 ms: what is the natural frequency?
3. Roughly how long does that loop take to settle within 2 %?

### Solutions

1. $\zeta = -\ln0.1/\sqrt{\pi^2 + \ln^2 0.1} = 2.303/3.8 = 0.591$.
2. $\omega_n = \pi/(0.02\sqrt{1 - 0.349}) = 194.7$ rad/s, $f_n = 31.0$ Hz.
3. $4/(0.591\cdot194.7) = 35$ ms.
