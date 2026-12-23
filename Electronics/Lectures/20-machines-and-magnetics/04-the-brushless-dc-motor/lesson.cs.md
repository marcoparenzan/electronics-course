# 20.4 The brushless DC motor

**Question.** A brushless motor has three windings and no brushes: the bridge of chapter 15.14 does the commutation. What does the back-EMF look like, which two phases are driven at each instant, and why does a motor with a sinusoidal back-EMF shake when it is driven in six steps?

**You need:** [chapter 13.2](../../13-automatic-control/02-modelling-a-dc-motor/lesson.m.md) and [chapter 15.14](../../15-power-electronics/14-three-phase-systems/lesson.m.md). **You get:** the trapezoidal back-EMF of three phases, the six-step (120°) commutation chosen by the rotor position, the equivalent circuit of the pair of phases that conduct, the torque and speed line of a DC motor with $K_t = 2K_e$, a start-up with current limit, and the torque ripple that comes from the shape of the back-EMF.

## The circuit

Three phases in star; at any instant the bridge connects the supply to one phase and the return to another, and leaves the third floating. The motor then is a resistance, an inductance and a back-EMF in series with the supply.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{dc}$ | supply of the bridge | 24 V |
| $R$, $L$ | resistance and inductance of one phase | 0.5 Ω, 0.2 mH |
| $K_e$ | back-EMF of one phase per unit of mechanical speed (peak of the flat part) | 0.02 V s/rad |
| $p$ | pole pairs | 4 |
| $J$ | inertia of rotor and load | 2×10⁻⁵ kg m² |
| $T_L$ | load torque | 0.1 N m |
| $I_{max}$ | current limit of the drive | 10 A |

All the motor data are **chosen for the lesson**, of the size of a small drive; they are not those of a particular motor.

```ndsharp
Schematic("The two phases that conduct: a DC motor",
    "vsource 0,3 0,6 V_dc",
    "wire 0,6 2,6",
    "resistor 2,6 4,6 2R",
    "inductor 4,6 7,6 2L",
    "vsource 9,6 9,3 e_ll",
    "wire 7,6 9,6",
    "wire 9,3 0,3",
    "ground 4,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

The back-EMF of phase $k$ is $e_k = K_e\,\omega\,s(\theta_e - \varphi_k)$, with $\omega$ the mechanical speed, $\theta_e = p\theta$ the electrical angle, $\varphi_k = 0, 120°, 240°$ and $s$ a normalised shape: a **trapezoid** (flat at $\pm1$ for 120°, ramps of 60°) in the motors that are meant for six-step drive, a sine in the others.

In the six-step drive the Hall sensors say in which of the six sectors of 60° the rotor is, and the bridge connects the phase with the highest back-EMF to the supply and the one with the lowest to the return. The current $I$ flows in these two, the third is open. Torque is electrical power over speed:

$$T = \frac{(e_{hi} - e_{lo})\,I}{\omega} = K_e\,I\,[s_{hi} - s_{lo}] \tag{1}$$

For the trapezoid $s_{hi} - s_{lo} = 2$ at every angle: $T = K_t I$ with $K_t = 2K_e$, and the line-to-line back-EMF is $K_t\omega$ — the equations of a DC motor, with the two phases in series ($2R$, $2L$):

$$\frac{di}{dt} = \frac{V_{dc} D - 2R\,i - K_t\omega}{2L}, \qquad J\frac{d\omega}{dt} = K_t\,i - T_L \tag{2}$$

with $D$ the duty cycle of the bridge (here 1). In the steady state at no load $\omega_0 = V_{dc}D/K_t$; the torque falls linearly with the speed,

$$T(\omega) = \frac{K_t\,(V_{dc} - K_t\omega)}{2R} \tag{3}$$

and the mechanical power $T\omega$ is largest at $\omega_0/2$, where the efficiency (copper loss only) is 50 %. The electrical frequency is $f_e = p\,\omega/2\pi$ and the bridge commutates $6 f_e$ times per second.

For a sine, $s_{hi} - s_{lo}$ is $\sqrt3\cos\varphi$ with $\varphi \in [-30°, 30°]$ in each sector, between 1.5 and 1.73: at constant current the torque oscillates six times per electrical period.

## Compute

First the shape factor $s_{hi} - s_{lo}$ of (1) for the two kinds of back-EMF. Then the start-up of (2), with the current limited at 10 A (the electrical time constant $L/R$ is much shorter than the mechanical one, so the current is taken as $i = \min\{(V_{dc} - K_t\omega)/2R,\ I_{max}\}$).

```ndsharp
double Vdc = 24, R = 0.5, L = 0.2e-3, Ke = 0.02, J = 2e-5, TL = 0.1, Imax = 10;
int p = 4;
double Kt = 2*Ke, Rll = 2*R;
double Trap(double th) => Math.Max(-1, Math.Min(1, 3*(2/Math.PI)*Math.Asin(Math.Sin(th))));
double[] th = Linspace(0, 2*Math.PI, 3601);
double[] Ttrap = th.Map(x => { var a = Trap(x); var b = Trap(x - 2*Math.PI/3); var c = Trap(x + 2*Math.PI/3); return Math.Max(Math.Max(a, b), c) - Math.Min(Math.Min(a, b), c); });
double[] Tsin = th.Map(x => { var a = Math.Sin(x); var b = Math.Sin(x - 2*Math.PI/3); var c = Math.Sin(x + 2*Math.PI/3); return Math.Max(Math.Max(a, b), c) - Math.Min(Math.Min(a, b), c); });
Console.WriteLine($"shape factor of the torque: trapezoid {Ttrap.Min():F4} to {Ttrap.Max():F4}; sine {Tsin.Min():F4} to {Tsin.Max():F4}, mean {Tsin.Average():F4}, ripple (peak to peak / mean) {100*(Tsin.Max() - Tsin.Min())/Tsin.Average():F1} %");
double w0 = Vdc/Kt, Tstall = Kt*Vdc/Rll, wmp = w0/2;
Console.WriteLine($"Kt = {Kt:F3} N m/A; no-load speed {w0:F0} rad/s ({w0*30/Math.PI:F0} rpm); stall torque {Tstall:F3} N m, stall current {Vdc/Rll:F1} A; maximum mechanical power {Tstall/2*wmp:F1} W at {wmp:F0} rad/s");
double wss = (Vdc - Rll*TL/Kt)/Kt, Iss = TL/Kt;
Console.WriteLine($"with a load of {TL:F2} N m: speed {wss:F1} rad/s, current {Iss:F2} A, electrical frequency {p*wss/(2*Math.PI):F0} Hz ({6*p*wss/(2*Math.PI):F0} commutations/s), input {Vdc*Iss:F1} W, output {TL*wss:F2} W, efficiency {100*TL*wss/(Vdc*Iss):F1} %");
double dt = 10e-6; int n = 10000;
var t = new double[n]; var w = new double[n]; var i = new double[n];
for (int k = 0; k < n - 1; k++)
{
    t[k] = k*dt;
    i[k] = Math.Min((Vdc - Kt*w[k])/Rll, Imax);
    w[k+1] = w[k] + dt*(Kt*i[k] - TL)/J;
}
t[n-1] = (n-1)*dt;
i[n-1] = Math.Min((Vdc - Kt*w[n-1])/Rll, Imax);
int k95 = Array.FindIndex(w, x => x >= 0.95*wss);
Console.WriteLine($"start-up: peak current {i.Max():F1} A, 95 % of the speed after {t[k95]*1e3:F1} ms, speed at 100 ms {w[^1]:F1} rad/s (steady {wss:F1}), final current {i[^1]:F3} A");
NewFigure();
Plot(th.Map(x => x*180/Math.PI), Ttrap, Blue, 2, label: "trapezoid");
Plot(th.Map(x => x*180/Math.PI), Tsin, Orange, 2, label: "sine");
XLabel("electrical angle (deg)"); YLabel("torque per Ke*I"); Title("Six-step drive: trapezoidal back-EMF is flat, sinusoidal ripples"); Legend();
ShowFigure();
NewFigure();
Plot(t.Map(x => x*1e3), w, Blue, 2);
XLabel("time (ms)"); YLabel("speed (rad/s)"); Title("Start-up with the current limit");
ShowFigure();
NewFigure();
Plot(t.Map(x => x*1e3), i, Orange, 2);
XLabel("time (ms)"); YLabel("current (A)"); Title("The current is limited, then falls as the back-EMF grows");
ShowFigure();
```

```text
shape factor of the torque: trapezoid 2.0000 to 2.0000; sine 1.5000 to 1.7321, mean 1.6540, ripple (peak to peak / mean) 14.0 %
Kt = 0.040 N m/A; no-load speed 600 rad/s (5730 rpm); stall torque 0.960 N m, stall current 24.0 A; maximum mechanical power 144.0 W at 300 rad/s
with a load of 0.10 N m: speed 537.5 rad/s, current 2.50 A, electrical frequency 342 Hz (2053 commutations/s), input 60.0 W, output 53.75 W, efficiency 89.6 %
start-up: peak current 10.0 A, 95 % of the speed after 47.6 ms, speed at 100 ms 537.1 rad/s (steady 537.5), final current 2.516 A
```

![Figure 2](lesson.cs_images/cell-004-1.png)

![Figure 3](lesson.cs_images/cell-004-2.png)

![Figure 4](lesson.cs_images/cell-004-3.png)

With the trapezoidal back-EMF the torque factor is exactly 2 at every angle (the two flat parts always overlap); with the sinusoidal one it goes from 1.5 to 1.73 six times per revolution of the field, a ripple of 14 % of the mean — and the mean is 17 % lower than the 2 that the same peak EMF gives with a trapezoid. The motor behaves like a DC motor with $K_t = 0.04$ N m/A: it runs at 5730 rpm without load, produces 0.96 N m and draws 24 A at stall (which is why the drive limits the current), and its mechanical power peaks at 144 W at half speed. With 0.1 N m it settles at 538 rad/s (342 Hz electrical, more than two thousand commutations per second) with 2.5 A, and an efficiency of 90 %, copper loss only.

## Check

```ndsharp
Check(Ttrap.Max(x => Abs(x - 2)) < 1e-9, "trapezoid: constant factor 2");
Check(Abs(Tsin.Min() - 1.5) < 1e-3 && Abs(Tsin.Max() - Sqrt(3)) < 1e-3, "sine: 1.5 to sqrt(3)");
Check(Abs(Tsin.Average() - 1.654) < 0.002, "mean of the sine factor");
Check(Abs(w0 - 600) < 1e-9 && Abs(Tstall - 0.96) < 1e-9 && Abs(Tstall/2*wmp - 144) < 1e-9, "(3)");
Check(Abs(w[^1]/wss - 1) < 0.005 && Abs(i[^1] - Iss) < 0.05, "start-up reaches the steady state");
Check(Abs(i.Max() - Imax) < 1e-9, "current limit");
Check(Abs(100*TL*wss/(Vdc*Iss) - 100*(1 - Rll*Iss*Iss/(Vdc*Iss))) < 1e-9, "efficiency is the copper loss only");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A brushless motor with trapezoidal back-EMF and Hall-sensor commutation is, for the bridge, a DC motor: $K_t = 2K_e$, resistance $2R$, a line-to-line back-EMF $K_t\omega$; the torque falls linearly with speed, the efficiency is 1 minus the copper loss over the input, and the current at stall must be limited. The torque is smooth only if the back-EMF is flat where the current flows: a sinusoidal one in six-step drive ripples by 14 %, and wants a sinusoidal current (chapter 15.15).

## Limits

- The commutation is idealised: when the bridge switches from one pair to the next, the current of the old phase decays through the diodes in a time $\approx L/R$ while the new one rises, and the torque dips for a part of each sector. The model gives no ripple at all for the trapezoid.
- The electrical time constant $L/R = 0.4$ ms is neglected in the start-up (the current follows the voltage at once). It is short against the mechanical $J\cdot 2R/K_t^2 = 12.5$ ms; it would matter for a motor with a small inertia.
- No friction, no iron losses, no cogging. The efficiency of 90 % is therefore an upper bound.
- The drive is at full duty with a current limit; a real drive modulates $D$ by PWM (chapter 15.12), with $V_{dc}D$ in place of $V_{dc}$ in (2) and (3).

## Exercises

1. What is the no-load speed in rpm and the electrical frequency at 3000 rpm for $p = 4$?
2. The load torque is 0.3 N m. Which speed and current result, and what is the efficiency?
3. At which duty cycle does the motor run at 300 rad/s with a load of 0.1 N m?

### Solutions

1. $\omega_0 = 600$ rad/s $= 5730$ rpm. At 3000 rpm the electrical frequency is $p\cdot3000/60 = 200$ Hz.
2. $I = T_L/K_t = 7.5$ A; $\omega = (V_{dc} - 2R I)/K_t = (24 - 7.5)/0.04 = 412.5$ rad/s; the efficiency is $1 - 2R I/V_{dc} = 1 - 7.5/24 = 68.8$ %.
3. From (3) with $D$: $V_{dc}D = K_t\omega + 2R\,T_L/K_t = 12 + 2.5 = 14.5$ V, so $D = 0.604$.
