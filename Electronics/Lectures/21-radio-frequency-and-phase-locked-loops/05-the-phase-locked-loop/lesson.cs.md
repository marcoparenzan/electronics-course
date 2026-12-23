# 21.5 The phase-locked loop

**Question.** A receiver or a clock generator needs an oscillator that follows a reference in phase, by itself. How do a phase detector, a filter and a voltage-controlled oscillator, closed in a loop, do it? How fast does the loop answer, and what happens when the reference moves too far or too fast for it?

**You need:** [chapter 13.5](../../13-automatic-control/05-the-pid-controller/lesson.m.md) and [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** the loop as a control system whose plant is an integrator (the oscillator turns frequency into phase), the second-order model with $\omega_n$ and $\zeta$ for a PI filter, the step response of the small loop, and the nonlinear effects of the sinusoidal phase detector: the **cycle slip** and the limit of lock.

## The circuit

Reference phase $\theta_i$; phase detector with gain $K_d$; PI loop filter ($R_1$, $C$ and $R_2$ in series with $C$ in the feedback of an amplifier); oscillator whose frequency is proportional to the control voltage, $K_v$.

| Symbol | Meaning | Value |
|---|---|---|
| $K_d$ | phase detector, $v = K_d\sin(\theta_i - \theta_o)$ | 0.5 V/rad |
| $K_v$ | oscillator, $d\theta_o/dt = K_v u$ | $2\pi\cdot10^6$ rad/s per V (1 MHz/V) |
| $\omega_n$, $\zeta$ | wanted natural frequency and damping | $2\pi\cdot10$ kHz, 0.707 |
| $u_{max}$ | range of the control voltage | ±5 V |
| $C$ | capacitor of the filter | 10 nF |

All the values are **chosen for the lesson**; $\tau_1$ and $\tau_2$ and the resistors follow from them.

```ndsharp
Schematic("The loop filter is a PI network between the phase detector and the oscillator",
    "terminal 0,6 @left reference",
    "resistor 0,6 3,6 R_1",
    "dot 3,6",
    "resistor 3,6 6,6 R_2",
    "capacitor 6,6 9,6 C",
    "dot 9,6",
    "wire 9,6 11,6",
    "resistor 11,6 11,3 VCO (Kv)",
    "ground 11,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

Call $\theta_e = \theta_i - \theta_o$ the phase error. The three blocks are

$$v = K_d\sin\theta_e, \qquad u = \frac{1}{\tau_1}\int v\,dt + \frac{\tau_2}{\tau_1}\,v, \qquad \frac{d\theta_o}{dt} = K_v\,u \tag{1}$$

The oscillator is an integrator from the control voltage to the phase, and the filter has another: the loop has **two integrators** (type 2). For small errors, $\sin\theta_e \approx \theta_e$, and the closed loop is

$$\frac{\theta_o}{\theta_i}(s) = \frac{2\zeta\omega_n s + \omega_n^2}{s^2 + 2\zeta\omega_n s + \omega_n^2}, \qquad \omega_n = \sqrt{\frac{K_dK_v}{\tau_1}}, \quad \zeta = \frac{\omega_n\tau_2}{2} \tag{2}$$

The step response in phase is $y(t) = 1 - e^{-\zeta\omega_n t}\left[\cos\omega_d t - \frac{\zeta\omega_n}{\omega_d}\sin\omega_d t\right]$ with $\omega_d = \omega_n\sqrt{1 - \zeta^2}$. The zero of (2) makes the overshoot larger than that of the second-order system of chapter 4.8: 21 % at $\zeta = 0.707$. With two integrators the error is zero for a phase step *and* for a frequency step (a ramp of phase): the oscillator ends at exactly the reference frequency.

Given $\omega_n$ and $\zeta$: $\tau_1 = K_dK_v/\omega_n^2$, $\tau_2 = 2\zeta/\omega_n$.

**Nonlinear.** The detector $\sin\theta_e$ has the stable points $\theta_e = 2\pi m$. A phase step of less than $\pi$ goes back to the same point; one of more than $\pi$ is pulled by the other, and the oscillator loses a whole cycle (*cycle slip*). A frequency step within the **lock-in range**, of the order of $2\zeta\omega_n$, locks at once; beyond it, the loop slips cycles until it has reached the right frequency (*pull-in*); beyond the range of the control voltage, $K_v u_{max}$, it never locks.

## Compute

The design and the small-signal step response (formula and simulation of (1) with $0.2$ µs steps), then the large steps: phase steps of $0.9\pi$ and $1.1\pi$, and frequency steps of 5, 20, 50, 100 kHz and 10 MHz (more than $K_vu_{max}$ = 5 MHz).

```ndsharp
double Kd = 0.5, Kv = 2*Math.PI*1e6, wn = 2*Math.PI*1e4, z = 1/Math.Sqrt(2), umax = 5, C = 10e-9;
double t1 = Kd*Kv/(wn*wn), t2 = 2*z/wn;
Console.WriteLine($"tau1 = {t1*1e3:F4} ms (R1 = {t1/C/1e3:F1} kohm), tau2 = {t2*1e6:F2} us (R2 = {t2/C/1e3:F3} kohm)");
double[] w = Logspace(3, 6, 20000).Map(x => x*2*Math.PI);
double[] Habs = w.Select(x => { var s = System.Numerics.Complex.ImaginaryOne*x; return ((2*z*wn*s + wn*wn)/(s*s + 2*z*wn*s + wn*wn)).Magnitude; }).ToArray();
int k3 = Array.FindIndex(Habs, h => h < 1/Math.Sqrt(2));
Console.WriteLine($"closed loop: -3 dB at {w[k3]/2/Math.PI/1e3:F2} kHz ({w[k3]/wn:F2} fn), peaking {20*Math.Log10(Habs.Max()):F2} dB");
double[] Pll(double dphi, double dw, int n)
{
    double dt = 0.2e-6, tho = 0, vi = 0;
    var e = new double[n];
    for (int k = 0; k < n; k++)
    {
        double thi = dphi + dw*k*dt;
        e[k] = thi - tho;
        double v = Kd*Math.Sin(e[k]);
        vi += dt*v/t1;
        double u = Math.Min(Math.Max(vi + t2/t1*v, -umax), umax);
        tho += dt*Kv*u;
    }
    return e;
}
int n = 4000;
double[] t = Enumerable.Range(0, n).Select(k => k*0.2e-6).ToArray();
double wd = wn*Math.Sqrt(1 - z*z);
double[] yth = t.Map(x => 1 - Math.Exp(-z*wn*x)*(Math.Cos(wd*x) - (z*wn/wd)*Math.Sin(wd*x)));
double[] ysm = Pll(0.05, 0, n).Map(x => 1 - x/0.05);
double ovth = (yth.Max() - 1)*100, ovsm = (ysm.Max() - 1)*100;
Console.WriteLine($"overshoot of the phase step: formula {ovth:F2} % at {t[Array.IndexOf(yth, yth.Max())]*1e6:F1} us, simulation {ovsm:F2} %");
double[] e1 = Pll(0.9*Math.PI, 0, 8000), e2 = Pll(1.1*Math.PI, 0, 8000);
Console.WriteLine($"phase step 0.9 pi: final error {e1[^1]:F4} rad ({Math.Round(e1[^1]/(2*Math.PI))} cycles slipped); 1.1 pi: final error {e2[^1]:F4} rad ({Math.Round(e2[^1]/(2*Math.PI))} cycles slipped)");
double[] dfs = { 5e3, 20e3, 50e3, 100e3, 10e6 };
var slips = new int[5]; var tail = new double[5];
for (int j = 0; j < 5; j++)
{
    var e = Pll(0, 2*Math.PI*dfs[j], 40000);
    slips[j] = (int)Math.Round(e[^1]/(2*Math.PI));
    tail[j] = e.Skip(36000).Max(x => Math.Abs(x - e[^1]));
    Console.WriteLine($"frequency step {dfs[j],8:F0} Hz: cycles slipped {slips[j]}, peak error {e.Max(x => Math.Abs(x)):F2} rad, error still moving in the last 0.8 ms: {(tail[j] > 1e-3 ? "True" : "False")}");
}
NewFigure();
Plot(t.Map(x => x*1e6), ysm, Blue, 2, label: "simulation");
Plot(t.Map(x => x*1e6), yth, "#8c8c8c", 1.5, "--", label: "formula");
XLabel("time (us)"); YLabel("output phase / input step"); Title("Small phase step: simulation and formula (2)"); Legend();
ShowFigure();
double[] tt = Enumerable.Range(0, 8000).Select(k => k*0.2).ToArray();
NewFigure();
Plot(tt, e1.Map(x => x/Math.PI), Blue, 2, label: "0.9 pi");
Plot(tt, e2.Map(x => x/Math.PI), Orange, 2, label: "1.1 pi");
XLabel("time (us)"); YLabel("phase error / pi"); Title("A step of 0.9 pi recovers, a step of 1.1 pi slips one cycle"); Legend();
ShowFigure();
```

```text
tau1 = 0.7958 ms (R1 = 79.6 kohm), tau2 = 22.51 us (R2 = 2.251 kohm)
closed loop: -3 dB at 20.59 kHz (2.06 fn), peaking 2.09 dB
overshoot of the phase step: formula 20.79 % at 35.4 us, simulation 20.87 %
phase step 0.9 pi: final error 0.0000 rad (0 cycles slipped); 1.1 pi: final error 6.2832 rad (1 cycles slipped)
frequency step     5000 Hz: cycles slipped 0, peak error 0.23 rad, error still moving in the last 0.8 ms: False
frequency step    20000 Hz: cycles slipped 0, peak error 1.01 rad, error still moving in the last 0.8 ms: False
frequency step    50000 Hz: cycles slipped 7, peak error 44.97 rad, error still moving in the last 0.8 ms: False
frequency step   100000 Hz: cycles slipped 69, peak error 435.74 rad, error still moving in the last 0.8 ms: False
frequency step 10000000 Hz: cycles slipped 79998, peak error 502642.26 rad, error still moving in the last 0.8 ms: True
```

![Figure 2](lesson.cs_images/cell-004-1.png)

![Figure 3](lesson.cs_images/cell-004-2.png)

With $\tau_1 = 0.796$ ms and $\tau_2 = 22.5$ µs (79.6 kΩ and 2.25 kΩ with 10 nF) the loop has a natural frequency of 10 kHz and a closed-loop bandwidth of 20.6 kHz, with 2.1 dB of peaking. A small phase step overshoots by 21 % at 35 µs; the simulation of the sine detector agrees with (2). A step of 0.9π returns to zero error; one of 1.1π ends at an error of exactly $2\pi$: the output has gained one full turn (one cycle slip). A frequency step of 5 kHz or 20 kHz locks with no slip; one of 50 kHz slips seven cycles, 100 kHz sixty-nine, before it pulls in; 10 MHz exceeds the 5 MHz that the control voltage can command, and the error never stops moving.

## Check

```ndsharp
Check(Abs(t1 - 0.7958e-3) < 1e-7 && Abs(t2 - 22.51e-6) < 1e-8, "design");
Check(Abs(w[k3]/wn - 2.06) < 0.02 && Abs(20*Math.Log10(Habs.Max()) - 2.09) < 0.05, "closed-loop bandwidth and peaking");
Check(Abs(ovth - 20.79) < 0.05 && Abs(ovsm/ovth - 1) < 0.03, "overshoot (2) and simulation");
Check(Math.Round(e1[^1]/(2*Math.PI)) == 0 && Abs(e1[^1]) < 1e-6 && Math.Round(e2[^1]/(2*Math.PI)) == 1 && Abs(e2[^1] - 2*Math.PI) < 1e-6, "cycle slip");
Check(slips[0] == 0 && slips[1] == 0 && slips[2] >= 1 && slips[3] > slips[2] && tail[0] < 1e-6 && tail[3] < 1e-6 && tail[4] > 1, "frequency steps");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A phase-locked loop is a control system whose plant is an integrator: with a PI filter the loop is of type 2 and follows a phase step or a frequency step with zero error. Its small-signal response is that of (2): natural frequency $\sqrt{K_dK_v/\tau_1}$, damping $\omega_n\tau_2/2$, an overshoot of 21 % and a bandwidth of 2.06 $f_n$ for $\zeta = 0.707$. The sine detector makes it nonlinear: more than $\pi$ of phase error slips a cycle, and frequency steps beyond $2\zeta\omega_n$ are acquired only after a number of slips that grows quickly with the step.

## Limits

- The phase detector is an ideal sine, with no ripple at twice the reference frequency; a real one (a multiplier or a charge pump with its dead zone) puts a ripple on the control voltage that modulates the oscillator, the *reference spur*, and a second pole in the filter must remove it.
- The oscillator is linear and noiseless. Its phase noise, shaped by the loop, is the main figure of merit of a synthesiser; this lesson does not treat noise.
- The simulation is Euler with a 0.2 µs step against 100 µs of period of $f_n$: accurate to a fraction of a per cent, enough for the numbers above.
- A dividing counter in the feedback (a frequency synthesiser) divides $K_v$ by the ratio $N$; $\omega_n$ and $\zeta$ follow from the same formulas with $K_dK_v/N$.

## Exercises

1. A divide-by-10 counter is put in the feedback. How do $\omega_n$ and $\zeta$ change, with the same filter?
2. What $\tau_2$ gives $\zeta = 1$ for the same $\omega_n$?
3. The VCO is changed to 2 MHz/V. What happens to $\omega_n$ with the same filter?

### Solutions

1. $K_dK_v \to K_dK_v/10$, so $\omega_n$ falls by $\sqrt{10}$ to $3.16$ kHz-equivalent ($2\pi\cdot3.16$ kHz) and $\zeta = \omega_n\tau_2/2$ falls by the same factor: 0.224, a loop that rings much more. $\tau_2$ must be increased by $\sqrt{10}$ to restore $\zeta$.
2. $\tau_2 = 2\zeta/\omega_n = 2/(2\pi\cdot10^4) = 31.8$ µs.
3. $\omega_n \propto \sqrt{K_v}$ rises by $\sqrt2$ to 14.1 kHz, and $\zeta$ too, to 1.0.
