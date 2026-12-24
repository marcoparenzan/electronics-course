# 30.2 Kinds of stepper motors: step angle, speed, resonance and pull-out

**Question.** A stepper turns by a fixed angle at each pulse: how is that angle fixed by the construction, for the variable-reluctance, the permanent-magnet and the hybrid motor? What speed does a pulse rate give, and what linear step on a lead screw? At what rate does the rotor ring against its own spring, and up to what speed can the motor drive a given load before it loses steps?

**You need:** [chapter 20.5](../../20-machines-and-magnetics/05-the-stepper-motor-and-microstepping/lesson.m.md) (the stepper motor and microstepping) and [chapter 20.4](../../20-machines-and-magnetics/04-the-brushless-dc-motor/lesson.m.md) (the brushless motor). **You get:** the step angle of the three kinds, the speed and the screw step for a pulse rate, the resonance of the rotor with and without a load inertia, and the maximum speed for a load torque.

## The circuit

There is no circuit here: the motor is described by its teeth, its holding torque and the inertia it moves.

| Symbol | Meaning | Value |
|---|---|---|
| VR | stator poles, rotor teeth | 6, 4 |
| PM | rotor pole pairs | 6 |
| hybrid | rotor teeth, phases | 50, 2 |
| $T_h$ | holding torque | 0.40 N·m |
| $J_r$, $J_l$ | rotor and load inertia | 5.4·10⁻⁶ and 5.4·10⁻⁶ kg·m² |
| $f_c$ | corner of the pull-out torque with the drive of 30.3 | 500 Hz |
| screw | lead | 8 mm per revolution |

The values are **chosen for the lesson**; they are of the size of a motor of 42 mm.

## Equations

**Step angle.** For the three kinds

$$\theta_{VR} = \left|\frac{360°}{N_s} - \frac{360°}{N_r}\right|,\qquad \theta_{PM} = \frac{90°}{p},\qquad \theta_{hyb} = \frac{360°}{4N_r} \tag{1}$$

(full step; half step is half of it, and a microstep $1/m$ of it).

**Speed and screw.** At $f$ steps per second a motor of $S$ steps per revolution turns at $60f/S$ rpm and moves a screw of lead $\ell$ by $\ell/S$ per step.

**Resonance.** The torque of the rotor near a stable point is $T = -T_h\sin(N_r\theta)$ and its stiffness $k = N_rT_h$ (per radian of the rotor), so with the inertia $J$ the oscillation is

$$f_0 = \frac{1}{2\pi}\sqrt{\frac{N_rT_h}{J}} \tag{2}$$

**Pull-out.** The torque available falls with the speed; with a corner $f_c$ we take $T(f) = T_h/\sqrt{1 + (f/f_c)^2}$ and for a load torque $T_l$ the maximum rate is

$$f_{max} = f_c\sqrt{(T_h/T_l)^2 - 1} \tag{3}$$

## Compute

```ndsharp
double ns = 6, nr = 4, p = 6, nh = 50;
double thvr = Math.Abs(360/ns - 360/nr);
double thpm = 90/p;
double thh = 360/(4*nh);
Console.WriteLine($"step angle: variable reluctance {thvr:0.0} deg ({360/thvr:0} steps), permanent magnet {thpm:0.0} deg ({360/thpm:0}), hybrid {thh:0.0} deg ({360/thh:0})");
Console.WriteLine($"hybrid: half step {thh/2:0.00} deg, 1/16 microstep {thh/16:0.0000} deg ({360/thh*16:0} per revolution)");

double S = 360/thh, f = 1000, lead = 8;
Console.WriteLine($"at {f:0} steps/s: {60*f/S:0} rpm; screw step {lead/S*1e3:0} um, {lead/S/16*1e3:0.00} um per 1/16 microstep");
Console.WriteLine($"position error of 5 % of a full step: {0.05*thh:0.00} deg = {0.05*lead/S*1e3:0.0} um on the screw");

double th = 0.40, jr = 5.4e-6, jl = 5.4e-6;
double f0 = Math.Sqrt(nh*th/jr)/(2*Math.PI), f1 = Math.Sqrt(nh*th/(jr + jl))/(2*Math.PI);
Console.WriteLine($"resonance: rotor alone {f0:0} Hz, with an equal load inertia {f1:0} Hz");

double fc = 500;
Console.WriteLine();
Console.WriteLine("load (N m)   max rate (steps/s)   rpm");
foreach (var tl in new[] { 0.05, 0.10, 0.20, 0.30 })
{
    var fm = fc*Math.Sqrt((th/tl)*(th/tl) - 1);
    Console.WriteLine($"{tl,9:0.00}   {fm,18:0}   {60*fm/S,4:0}");
}
var fv = Linspace(0, 3000, 200);
NewFigure();
Plot(fv, fv.Map(x => th/Math.Sqrt(1 + (x/fc)*(x/fc))), "#2a78d6", 2, label: "pull-out torque");
Plot(fv, fv.Map(x => 0.1), "#8c8c8c", 1, label: "load");
XLabel("step rate (steps/s)"); YLabel("pull-out torque (N m)");
Title("Pull-out torque and a load of 0.10 N m");
ShowFigure();
```

```text
step angle: variable reluctance 30.0 deg (12 steps), permanent magnet 15.0 deg (24), hybrid 1.8 deg (200)
hybrid: half step 0.90 deg, 1/16 microstep 0.1125 deg (3200 per revolution)
at 1000 steps/s: 300 rpm; screw step 40 um, 2.50 um per 1/16 microstep
position error of 5 % of a full step: 0.09 deg = 2.0 um on the screw
resonance: rotor alone 306 Hz, with an equal load inertia 217 Hz

load (N m)   max rate (steps/s)   rpm
     0.05                 3969   1191
     0.10                 1936    581
     0.20                  866    260
     0.30                  441    132
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The step angle is **30°** for the variable-reluctance motor (12 steps per revolution), **15°** for the permanent-magnet one (24) and **1.8°** for the hybrid (200); the hybrid has 0.90° in half step and 0.1125° (3 200 per revolution) in 1/16 microstep. At 1 000 steps/s it turns at **300 rpm** and moves a screw of 8 mm by 40 µm per step, 2.50 µm per microstep; an error of 5 % of a full step is 0.09°, **2.0 µm**. The rotor alone rings at **306 Hz** and with an equal load inertia at 217 Hz. The step rate at which a load of 0.05, 0.10, 0.20 and 0.30 N·m is lost is 3 969, **1 936**, 866 and 441 steps/s (1 191, 581, 260 and 132 rpm).

## Check

```ndsharp
Check(thvr == 30 && thpm == 15 && Abs(thh - 1.8) < 1e-12 && Abs(thh/16 - 0.1125) < 1e-12, "step angles");
Check(Abs(60*f/S - 300) < 1e-9 && Abs(lead/S*1e3 - 40) < 1e-9 && Abs(lead/S/16*1e3 - 2.5) < 1e-9 && Abs(0.05*lead/S*1e3 - 2) < 1e-9, "speed and screw");
Check(Abs(f0 - 306) < 1 && Abs(f1 - 217) < 1 && Abs(f0/f1 - Math.Sqrt(2)) < 1e-9, "resonance");
Check(Abs(fc*Math.Sqrt((th/0.10)*(th/0.10) - 1) - 1936) < 1 && Abs(fc*Math.Sqrt((th/0.30)*(th/0.30) - 1) - 441) < 1, "pull-out");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The step angle is a count of teeth: the hybrid motor has 50 rotor teeth and two phases, hence 4 × 50 = 200 steps, and everything else follows from it (300 rpm at 1 000 steps/s, 40 µm per step on an 8 mm screw). The position is open loop: it is right only if no step is lost, and a step is lost when the load torque is above what the motor gives at that speed (equation 3): a load of 0.10 N·m, a quarter of the holding torque, can be turned up to 1 936 steps/s and a load of 0.30 N·m only up to 441. Near the resonance (about 300 Hz here, and at its sub-multiples) the motor shakes and loses steps at a torque lower than the curve says; it is crossed quickly, damped by the load or avoided with microstepping, and an added inertia lowers it by the root of the ratio.

## Limits

- The step angle formulas are those of the ideal construction; the tolerance of the teeth gives the 5 % of the full step used for the error, and it does not accumulate from step to step.
- The pull-out law with a corner at 500 Hz is a model; the real curve depends on the voltage, the current and the chopper of the drive (chapter 30.3), and it is in the data sheet.
- The resonance of equation (2) is that of a free rotor with a spring; a real motor has friction and a drive that damp it, and the speeds at which it appears depend on the load.
- The 1/16 microstep divides the angle in the model; the real position of a microstep depends on the current accuracy and the load, and is much worse than 0.1125° (chapter 20.5).
- No holding, heating or detent torque of the unpowered motor is included.

## Exercises

1. What is the number of steps per revolution and the angle of a hybrid motor of 100 teeth?
2. At what rate does the motor of the lesson turn at 120 rpm?
3. What is the resonance with a load inertia three times that of the rotor?

### Solutions

1. $4\cdot100 = 400$ steps, $0.9°$.
2. $120\cdot200/60 = 400$ steps/s.
3. $306/\sqrt{1 + 3} = 153$ Hz.
