# 20.5 The stepper motor and microstepping

**Question.** A stepper motor moves by 1.8° each time the currents of its two windings change. How stiff is it when it stands, what happens to the rotor when a step is commanded (does it stop at once?), and how do the currents have to be driven to move by a sixteenth of a step?

**You need:** [chapter 13.2](../../13-automatic-control/02-modelling-a-dc-motor/lesson.m.md), [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md) and [chapter 20.4](../04-the-brushless-dc-motor/lesson.m.md). **You get:** the torque–angle curve of a two-phase hybrid stepper, the holding torque and the stiffness at a standstill, the load angle, the ringing of a step as a second-order system with its overshoot, and the position error that comes from rounding the phase currents of a microstepping drive.

## The circuit

A two-phase motor with $N_r$ teeth on the rotor: one electrical cycle of the currents moves the rotor by one tooth pitch, $360°/N_r$, and a full step is a quarter cycle.

| Symbol | Meaning | Value |
|---|---|---|
| $N_r$ | rotor teeth | 50 (so 200 full steps per revolution, 1.8° each) |
| $T_h$ | holding torque, one phase at the rated current | 0.4 N m |
| $J$ | inertia of rotor and load | 1.5×10⁻⁵ kg m² |
| $\zeta$ | damping ratio of the small oscillations | 0.1 |
| $T_L$ | load torque | 0.1 N m |

The motor data are **chosen for the lesson**, of the size of a motor of 57 mm; they are not those of a particular motor.

```ndsharp
Schematic("One of the two phases of the motor, driven by its bridge",
    "vsource 0,3 0,6 V_A",
    "wire 0,6 2,6",
    "resistor 2,6 4,6 R",
    "inductor 4,6 7,6 L (phase A)",
    "wire 7,6 8,6",
    "wire 8,6 8,3",
    "wire 8,3 0,3",
    "ground 4,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

With the currents $i_A = I\cos\varphi$, $i_B = I\sin\varphi$ the motor produces, at the angle $\theta$ of the rotor,

$$T(\theta) = -T_h\,\sin\left(N_r\theta - \varphi\right) \tag{1}$$

The rotor is pulled to the **equilibrium** $\theta_{eq} = \varphi/N_r$, which moves by $360°/(4N_r) = 1.8°$ when $\varphi$ moves by 90° (a full step). Writing $\delta = \theta - \theta_{eq}$:

- *stiffness* at the equilibrium: $k = N_r T_h$ (20 N m/rad, 0.35 N m per degree);
- *load angle*: a load torque $T_L$ displaces the rotor by $\delta = -\arcsin(T_L/T_h)/N_r$;
- *pull-out torque*: $T_L > T_h$ has no equilibrium and the motor slips.

**Dynamics.** With friction $D\dot\theta$, $J\ddot\theta = T(\theta) - D\dot\theta - T_L$. For small $\delta$ it is the second-order system of chapter 4.8 with

$$\omega_n = \sqrt{\frac{k}{J}}, \quad \zeta = \frac{D}{2\sqrt{kJ}}, \quad \text{overshoot} = e^{-\pi\zeta/\sqrt{1 - \zeta^2}} \tag{2}$$

A stepper that is lightly damped (a stepper has little friction) rings after every step. For a large step the torque (1) is not linear: the sine saturates at $T_h$ for a step of 90° electrical and the response is less oscillatory.

**Microstepping.** Instead of the four combinations of full steps, the currents follow the sine and the cosine in $n$ levels per full step. The currents come from a converter of $b$ bits: $i = \mathrm{round}(I\cos\varphi\cdot q)/q$ with $q = 2^{b-1}-1$. The error of the equilibrium is the error of the angle $\arctan(i_B/i_A)$, divided by $N_r$ for the mechanical one.

## Compute

The torque curve and the load angle; then the step response of the full step and of a sixteenth of a step (the equation of motion integrated with 20 µs steps, rotor and speed updated in turn); then the position error of 16 microsteps per full step against the number of bits of the currents.

```ndsharp
double Th = 0.4, J = 1.5e-5, zeta = 0.1, TL = 0.1;
int Nr = 50;
double k = Nr*Th, wn = Math.Sqrt(k/J), D = 2*zeta*Math.Sqrt(k*J), dload = Math.Asin(TL/Th)/Nr;
double deg = 180/Math.PI;
Console.WriteLine($"full step {360.0/(4*Nr):F2} deg; stiffness {k:F1} N m/rad = {k*Math.PI/180:F3} N m/deg; natural frequency {wn/(2*Math.PI):F1} Hz, damping D = {D:F5} N m s/rad; with {TL:F2} N m the rotor lags by {dload*deg:F4} deg ({dload*Nr*deg:F1} deg electrical)");
double[] StepResp(double th0, double dt, int n)
{
    double th = 0, w = 0;
    var y = new double[n];
    for (int j = 0; j < n; j++)
    {
        w += dt*(-Th*Math.Sin(Nr*(th - th0)) - D*w)/J;
        th += dt*w;
        y[j] = th;
    }
    return y;
}
double dt = 20e-6; int n = 3000;
double[] t = Enumerable.Range(0, n).Select(j => j*dt).ToArray();
double s1 = 2*Math.PI/(4*Nr), s16 = s1/16;
var y1 = StepResp(s1, dt, n); var y16 = StepResp(s16, dt, n);
double ov1 = (y1.Max() - s1)/s1*100, ov16 = (y16.Max() - s16)/s16*100, ovf = Math.Exp(-Math.PI*zeta/Math.Sqrt(1 - zeta*zeta))*100;
Console.WriteLine($"overshoot: full step {ov1:F1} % ({(y1.Max() - s1)*deg:F3} deg), sixteenth of a step {ov16:F1} % ({(y16.Max() - s16)*deg:F4} deg), formula (2) {ovf:F1} %");
NewFigure();
Plot(t.Map(x => x*1e3), y1.Map(v => v*deg), Blue, 2, label: "full step");
Plot(t.Map(x => x*1e3), y16.Map(v => v*deg*16), Orange, 2, label: "1/16 step (x16)");
Plot(new[] { 0.0, 60 }, new[] { 1.8, 1.8 }, "#8c8c8c", 1.5, "--", label: "target");
XLabel("time (ms)"); YLabel("angle (deg), the sixteenth multiplied by 16"); Title("A step rings; a microstep rings by a sixteenth"); Legend();
ShowFigure();
int[] bits = { 3, 4, 5, 6, 7, 8 };
var err = new double[6];
for (int b = 0; b < 6; b++)
{
    double q = Math.Pow(2, bits[b] - 1) - 1;
    for (int m = 0; m <= 16; m++)
    {
        double ph = m*Math.PI/2/16;
        double a = Math.Round(Math.Cos(ph)*q, MidpointRounding.AwayFromZero)/q, bb = Math.Round(Math.Sin(ph)*q, MidpointRounding.AwayFromZero)/q;
        err[b] = Math.Max(err[b], Math.Abs(Math.Atan2(bb, a) - ph));
    }
    Console.WriteLine($"{bits[b]} bits: worst error {err[b]*deg:F3} deg electrical = {err[b]*deg/Nr:F4} deg of the shaft");
}
NewFigure();
Semilogy(bits.Select(b => (double)b).ToArray(), err.Map(e => e*deg), Blue, 2, "o-");
XLabel("bits of the current converter"); YLabel("worst position error (deg electrical)"); Title("Microstep accuracy is set by the converter");
ShowFigure();
```

```text
full step 1.80 deg; stiffness 20.0 N m/rad = 0.349 N m/deg; natural frequency 183.8 Hz, damping D = 0.00346 N m s/rad; with 0.10 N m the rotor lags by 0.2896 deg (14.5 deg electrical)
overshoot: full step 67.5 % (1.216 deg), sixteenth of a step 72.9 % (0.0820 deg), formula (2) 72.9 %
```

![Figure 2](lesson.cs_images/cell-004-1.png)

```text
3 bits: worst error 11.250 deg electrical = 0.2250 deg of the shaft
4 bits: worst error 4.065 deg electrical = 0.0813 deg of the shaft
5 bits: worst error 1.811 deg electrical = 0.0362 deg of the shaft
6 bits: worst error 0.930 deg electrical = 0.0186 deg of the shaft
7 bits: worst error 0.296 deg electrical = 0.0059 deg of the shaft
8 bits: worst error 0.224 deg electrical = 0.0045 deg of the shaft
```

![Figure 3](lesson.cs_images/cell-004-2.png)

The motor holds with a stiffness of 0.35 N m per degree, and a load of a quarter of the holding torque makes it lag by 0.29° (14.5° electrical), a sixth of a full step. It is a second-order system of 184 Hz and $\zeta = 0.1$: after a full step the rotor overshoots by 67 % (1.2°) and rings for some 30 ms; the sixteenth of a step overshoots by the predicted 73 %, but of 0.12° only. A microstep is not stiffer, it just moves the rotor over a smaller distance, so the ringing is smaller in the same proportion. The rounding of the currents produces errors of the equilibrium angle that fall, on the whole, with the number of bits (the list above): with 8 bits it is 0.22° electrical, 0.0045° of the shaft.

## Check

```ndsharp
Check(Abs(k - 20) < 1e-12 && Abs(wn/(2*Math.PI) - 183.8) < 0.1, "(2)");
Check(Abs(dload*Nr*deg - Math.Asin(0.25)*deg) < 1e-9, "load angle");
Check(Abs(ov16/ovf - 1) < 0.03, "small step: overshoot of the linear system");
Check(ov1 < ov16 && ov1 > 50, "a large step overshoots less (the sine saturates)");
Check(Abs(y1[^1]/s1 - 1) < 0.01 && Abs(y16[^1]/s16 - 1) < 0.01, "both come to rest on the target");
Check(err[1] < err[0] && err[5] < err[0]/10 && err[5]*deg < 0.3, "bits");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A two-phase hybrid stepper with 50 teeth moves 1.8° per full step, holds with a torque $T_h$ and a stiffness $N_rT_h$, and lags by $\arcsin(T_L/T_h)/N_r$ under a load. It rings after each step with the frequency $\sqrt{N_rT_h/J}$ and the overshoot of a second-order system with its small damping. Microstepping divides the step by feeding the two phases with $I\cos\varphi$ and $I\sin\varphi$: the resolution is then limited by the converter of the currents and by the load angle, not by the mechanics.

## Limits

- The torque (1) is a pure sine of the angle. A real motor has higher harmonics and a *detent* torque even with no current, which make the microsteps unequal (an error of a few per cent of the full step).
- The currents are taken as ideal: the inductance of the phase (chapter 2.4) limits how fast they change, which makes the torque fall with the speed (the pull-out curve) and is not modelled here; no steps are lost in this lesson because no speed is commanded.
- Damping is a single number $D$; in a real motor it depends on the driver (a chopper drive adds damping) and on the load.
- The resolution of the microsteps is not the accuracy: a motor of 1.8° with $\pm5\%$ of accuracy holds ±0.09° however finely it is driven.

## Exercises

1. How many microsteps per revolution at 1/16 of a step with the motor of the lesson?
2. At which load torque does the rotor lag by one full step electrically (90°)?
3. The inertia of the load is multiplied by 4. How do the natural frequency and the damping ratio change, with $D$ unchanged?

### Solutions

1. $200\times16 = 3200$ microsteps per revolution, 0.1125° each.
2. $\arcsin(T_L/T_h) = 90°$ means $T_L = T_h = 0.4$ N m: it is the pull-out torque, and the motor has no equilibrium beyond it.
3. $\omega_n \propto 1/\sqrt J$ halves (92 Hz) and $\zeta = D/(2\sqrt{kJ})$ also halves (0.05): a bigger load rings for longer at a lower frequency.
