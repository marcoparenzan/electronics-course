# 23.2 Phase control of an AC load

**Question.** A 2.3 kW heater on the 230 V mains is to be dimmed by turning on a triac late in each half cycle. What delay gives half the power? What does the control do to the current waveform and to the power factor? How does the delay come out of an RC network and a diac? And if the load is a motor (a resistance and an inductance), where does the control stop working?

**You need:** [chapter 23.1](../01-the-scr-and-the-latch/lesson.m.md), [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) and [chapter 15.14](../../15-power-electronics/14-three-phase-systems/lesson.m.md). **You get:** the power, the RMS voltage and the power factor as functions of the firing angle $\alpha$, the harmonics of the chopped current, the firing angle from an RC phase-shift network and a diac, and the extinction angle of an inductive load.

## The circuit

The mains, a triac (two SCRs back to back, or one SCR on a bridge) in series with the load, and the trigger network RC with a diac.

| Symbol | Meaning | Value |
|---|---|---|
| $V$, $f$ | mains (RMS), frequency | 230 V, 50 Hz |
| $R$ | resistive load (2.3 kW at full power) | 23 Ω |
| $R_t$, $C$ | trigger network | 20 kΩ to 330 kΩ, 0.1 µF |
| $V_B$ | diac breakover | 32 V |
| $L$ | inductive load | 127 mH (a phase of 60° at 50 Hz) |

The load, the trigger network and the breakover voltage are **chosen for the lesson**.

```ndsharp
Schematic("Phase control: the delay is set by the RC network that triggers the triac",
    "vsource 0,3 0,8 230 V",
    "resistor 0,8 4,8 R_t",
    "capacitor 4,8 4,3 C",
    "diode 4,8 8,8 diac",
    "resistor 8,8 8,3 load",
    "wire 0,3 8,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Resistive load.** With the triac fired at the angle $\alpha$ in every half cycle, the load voltage is $v = \sqrt2V\sin\theta$ for $\alpha \le \theta < \pi$ (and the same in the next half cycle), zero before:

$$V_{rms}^2 = V^2\left[1 - \frac{\alpha}{\pi} + \frac{\sin 2\alpha}{2\pi}\right],\qquad \frac{P}{P_{max}} = 1 - \frac{\alpha}{\pi} + \frac{\sin2\alpha}{2\pi} \tag{1}$$

and the power factor seen by the mains is $\mathrm{PF} = P/(V\,I_{rms}) = \sqrt{P/P_{max}}$.

**Harmonics.** The current is chopped: its Fourier components $a_k, b_k$ (odd $k$ only) give the distortion $\mathrm{THD} = \sqrt{\sum_{k\ge3}(a_k^2 + b_k^2)}\,/\sqrt{a_1^2 + b_1^2}$.

**RC trigger.** The capacitor voltage is the mains through $R_t$ and $C$: with $x = \omega R_tC$,

$$v_C = \frac{\sqrt2 V}{\sqrt{1 + x^2}}\sin(\theta - \varphi),\quad \varphi = \arctan x,\qquad \alpha = \varphi + \arcsin\frac{V_B}{V_{C,pk}} \tag{2}$$

(the first angle at which $v_C$ reaches the breakover of the diac); if $V_{C,pk} < V_B$ the triac never fires.

**RL load.** The current from the firing angle with $\varphi = \arctan(\omega L/R)$ and $Z = \sqrt{R^2 + \omega^2L^2}$:

$$i(\theta) = \frac{\sqrt2V}{Z}\left[\sin(\theta - \varphi) - \sin(\alpha - \varphi)\,e^{-(\theta - \alpha)/\tan\varphi}\right] \tag{3}$$

It ends at the **extinction angle** $\beta > \pi$ where $i = 0$. If $\alpha \le \varphi$ the current never stops before the next trigger: the load has full voltage whatever the setting, and control is lost.

## Compute

The power against the angle, the harmonics, the trigger network and the inductive load.

```ndsharp
double V = 230, f = 50, R = 23; int N = 3600;
double[] th = Arange(0, N).Map(k => k*2*Math.PI/N);
double Pr(double a) => 1 - a/Math.PI + Math.Sin(2*a)/(2*Math.PI);
double[] Vl(double a) => th.Map(t => ((t >= a && t < Math.PI) || t >= Math.PI + a) ? Math.Sqrt(2)*V*Math.Sin(t) : 0);
double Mean(double[] x) => x.Sum()/x.Length;
Console.WriteLine("alpha (deg)   P/Pmax formula   numeric   Vrms (V)   power (W)   PF");
foreach (int ad in new[] { 0, 45, 90, 135, 170 })
{
    double a = ad*Math.PI/180; var v = Vl(a); double m2 = Mean(v.Map(x => x*x)), Vr = Math.Sqrt(m2);
    Console.WriteLine($"{ad,8}   {Pr(a),12:F4}   {m2/(V*V),9:F4}   {Vr,8:F1}   {Vr*Vr/R,9:F0}   {Math.Sqrt(Pr(a)):F3}");
}
double lo = 0, hi = Math.PI;
for (int j = 0; j < 60; j++) { double mid = (lo + hi)/2; if (Pr(mid) > 0.5) lo = mid; else hi = mid; }
double ahalf = hi;
Console.WriteLine($"half power at alpha = {ahalf*180/Math.PI:F2} deg ({1e3*ahalf/(2*Math.PI*f):F2} ms after the zero crossing)");
double Thd(double[] i)
{
    double ss = 0, f1 = 0;
    for (int k = 1; k <= 15; k += 2)
    {
        double ak = 0, bk = 0;
        for (int n = 0; n < N; n++) { ak += i[n]*Math.Cos(k*th[n]); bk += i[n]*Math.Sin(k*th[n]); }
        ak *= 2.0/N; bk *= 2.0/N;
        if (k == 1) f1 = Math.Sqrt(ak*ak + bk*bk); else ss += ak*ak + bk*bk;
    }
    return Math.Sqrt(ss)/f1;
}
Console.WriteLine($"current THD at alpha = 90 deg: {100*Thd(Vl(Math.PI/2).Map(x => x/R)):F1} %; at 45 deg: {100*Thd(Vl(Math.PI/4).Map(x => x/R)):F1} %; at 0: {100*Thd(Vl(0).Map(x => x/R)):F2} %");
double C = 0.1e-6, VB = 32, w = 2*Math.PI*f;
double AlphaRc(double Rt) => Math.Atan(w*Rt*C) + Math.Asin(Math.Min(1, VB*Math.Sqrt(1 + Math.Pow(w*Rt*C, 2))/(Math.Sqrt(2)*V)));
foreach (double Rt in new[] { 20e3, 100e3, 200e3, 300e3 })
{
    double x = w*Rt*C, Vc = Math.Sqrt(2)*V/Math.Sqrt(1 + x*x);
    Console.WriteLine($"Rt = {Rt/1e3,3:F0} kohm: x = {x:F2}, Vc pk {Vc:F1} V, alpha = {AlphaRc(Rt)*180/Math.PI:F1} deg");
}
Console.WriteLine($"the triac never fires above Rt = {1e-3*Math.Sqrt(Math.Pow(Math.Sqrt(2)*V/VB, 2) - 1)/(w*C):F0} kohm (Vc pk < {VB:F0} V)");
double phi = Math.PI/3, L = R*Math.Tan(phi)/w, Z = Math.Sqrt(R*R + Math.Pow(w*L, 2));
double Ii(double t, double a) => Math.Sqrt(2)*V/Z*(Math.Sin(t - phi) - Math.Sin(a - phi)*Math.Exp(-(t - a)/Math.Tan(phi)));
double Extinct(double a)
{
    if (a <= phi + 1e-9) return a + Math.PI;
    double t = Math.PI;
    while (Ii(t, a) > 0 && t < 2*Math.PI + a) t += 1e-4;
    return t;
}
foreach (int ad in new[] { 150, 120, 90, 70, 60, 45 })
{
    double a = ad*Math.PI/180, b = Extinct(a);
    Console.WriteLine($"RL load (phi = 60): alpha = {ad,3} deg -> extinction {b*180/Math.PI:F1} deg, conduction {(b - a)*180/Math.PI:F1} deg" + (a <= phi + 1e-9 ? "  (continuous: control lost)" : ""));
}
double[] ang = Linspace(0, Math.PI, 200);
NewFigure();
Plot(ang.Map(x => x*180/Math.PI), ang.Map(Pr), Blue, 2, label: "P / Pmax");
Plot(ang.Map(x => x*180/Math.PI), ang.Map(x => Math.Sqrt(Math.Max(Pr(x), 0))), Orange, 2, label: "power factor");
Plot(new[] { ahalf*180/Math.PI, ahalf*180/Math.PI }, new double[] { 0, 1 }, "#8c8c8c", 1, label: "half power");
XLabel("firing angle (deg)"); YLabel("P / Pmax, power factor"); Title("Power and power factor of a phase-controlled resistance"); Legend();
ShowFigure();
```

```text
alpha (deg)   P/Pmax formula   numeric   Vrms (V)   power (W)   PF
       0         1.0000      1.0000      230.0        2300   1.000
      45         0.9092      0.9094      219.3        2092   0.953
      90         0.5000      0.5006      162.7        1151   0.707
     135         0.0908      0.0911       69.4         210   0.301
     170         0.0011      0.0011        7.6           3   0.033
half power at alpha = 90.00 deg (5.00 ms after the zero crossing)
current THD at alpha = 90 deg: 62.2 %; at 45 deg: 24.4 %; at 0: 0.00 %
Rt =  20 kohm: x = 0.63, Vc pk 275.4 V, alpha = 38.8 deg
Rt = 100 kohm: x = 3.14, Vc pk 98.7 V, alpha = 91.3 deg
Rt = 200 kohm: x = 6.28, Vc pk 51.1 V, alpha = 119.7 deg
Rt = 300 kohm: x = 9.42, Vc pk 34.3 V, alpha = 152.8 deg
the triac never fires above Rt = 322 kohm (Vc pk < 32 V)
RL load (phi = 60): alpha = 150 deg -> extinction 204.9 deg, conduction 54.9 deg
RL load (phi = 60): alpha = 120 deg -> extinction 221.9 deg, conduction 101.9 deg
RL load (phi = 60): alpha =  90 deg -> extinction 233.2 deg, conduction 143.2 deg
RL load (phi = 60): alpha =  70 deg -> extinction 238.2 deg, conduction 168.2 deg
RL load (phi = 60): alpha =  60 deg -> extinction 240.0 deg, conduction 180.0 deg  (continuous: control lost)
RL load (phi = 60): alpha =  45 deg -> extinction 225.0 deg, conduction 180.0 deg  (continuous: control lost)
```

![Figure 2](lesson.cs_images/cell-004-1.png)

Half power is reached at exactly $\alpha$ = 90°, 5 ms after the zero crossing: 1151 W of the 2300 W, 163 V RMS on the load. At 45° the load still has 91 % of the power, at 135° 9 %. The power factor seen by the mains falls as $\sqrt{P/P_{max}}$: 0.71 at half power. The current is cut: at 90° its distortion is 62 % (the harmonics 3, 5, 7 ... of the 50 Hz), at 45° 24 %. The trigger network sets $\alpha$ through the phase of $v_C$: 100 kΩ gives 91° (about half power), 200 kΩ 120°, 300 kΩ 153°; above 322 kΩ the capacitor never reaches 32 V and the triac does not fire. With an inductive load of 60° the current goes on after the voltage has turned negative, until the extinction angle (233° for $\alpha$ = 90°), and when the firing angle is below 60° the current is continuous: the triac conducts all the time and the control has no effect.

## Check

```ndsharp
Check(Abs(Pr(Math.PI/2) - 0.5) < 1e-12 && Abs(ahalf - Math.PI/2) < 1e-9 && Abs(Pr(0) - 1) < 1e-12, "power law");
var vv = Vl(Math.PI/4); Check(Abs(Mean(vv.Map(x => x*x))/(V*V) - Pr(Math.PI/4)) < 2e-3, "numeric power matches (1)");
Check(Abs(100*Thd(Vl(Math.PI/2).Map(x => x/R)) - 62.2) < 0.3 && Thd(Vl(0).Map(x => x/R)) < 1e-9, "distortion");
Check(Abs(AlphaRc(100e3)*180/Math.PI - 91.3) < 0.2 && AlphaRc(300e3) > AlphaRc(200e3) && AlphaRc(200e3) > AlphaRc(100e3), "RC trigger");
Check(Abs(Extinct(90*Math.PI/180)*180/Math.PI - 233.2) < 0.2 && Abs(Extinct(60*Math.PI/180) - 60*Math.PI/180 - Math.PI) < 1e-9, "extinction angle");
Check(Abs(Ii(Extinct(120*Math.PI/180), 120*Math.PI/180)) < 5e-3*Math.Sqrt(2)*V/Z, "current is zero at the extinction angle");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Delaying the firing in each half cycle cuts a slice off the sine: the power is $1 - \alpha/\pi + \sin2\alpha/2\pi$ of the full one, exactly half at $\alpha$ = 90°, and the price is paid on the mains side: the current is non-sinusoidal (62 % of distortion at half power) and the power factor is $\sqrt{P/P_{max}}$. The delay comes from the phase of an RC network charged from the mains until the diac fires, from about 40° to 150° with the values of the lesson. With a resistive load the current stops when the voltage does; with an inductive load it goes on past the zero up to the extinction angle, the conduction becomes longer and below $\alpha = \varphi$ the control is lost.

## Limits

- The equations use an ideal switch: the trigger takes microseconds, the on-state drop (1 to 2 V) is neglected, and the holding current must be exceeded at the end of every half cycle (chapter 23.1).
- A real RC trigger has a hysteresis: the diac discharges the capacitor on firing, so the next half cycle starts from a different charge (the "flyback" of dimmers); it is cured with a second RC section.
- The harmonics of the chopped current are limited by standards, and the sudden steps in the current radiate noise at radio frequency: a dimmer needs a choke and a capacitor as a filter.
- Phase control suits resistive loads (lamps, heaters) and universal motors; it is not suitable for loads with a capacitor input (a switching supply) or for fluorescent lamps with a magnetic ballast.
- A zero-crossing (burst) control avoids the distortion for slow loads such as a heater: whole half cycles are passed or skipped.

## Exercises

1. At what angle is the power 25 % of the maximum?
2. At $\alpha$ = 135° what is the load voltage (RMS) and the power factor?
3. With a load angle $\varphi$ = 30° what is the smallest $\alpha$ that still gives control?

### Solutions

1. Solve $1 - \alpha/\pi + \sin2\alpha/2\pi = 0.25$: $\alpha \approx 113.8°$.
2. $P/P_{max} = 0.0908$: $V_{rms} = 230\sqrt{0.0908} = 69.3$ V, power factor $= \sqrt{0.0908} = 0.30$.
3. The control exists for $\alpha > \varphi$: 30°. Below it the current is continuous and the triac conducts all the time.
