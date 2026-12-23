# 20.1 A core and its saturation

**Question.** An inductor of 0.84 mH wound on a ferrite core is connected to 5 V. The linear inductor of chapter 2.2 says the current grows as $Vt/L$ for ever. What does the real one do, and when does it stop being an inductor?

**You need:** [chapter 2.2](../../02-circuits-with-memory/02-the-inductor/lesson.m.md) and [chapter 3.9](../../03-complex-numbers-and-alternating-current/09-coupled-inductors-and-transformers/lesson.m.md). **You get:** the magnetic circuit ($H$, $B$, flux linkage), the saturation curve of a core, the inductance that falls with the current, and the time a core can stand a voltage before it becomes a short circuit.

## The circuit

A coil of $N$ turns on a core of section $A_e$ and magnetic path $l_e$, connected through its winding resistance to a voltage step.

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | turns | 20 |
| $A_e$, $l_e$ | section and path of the core | 50 mm², 60 mm |
| $\mu_r$ | initial relative permeability | 2000 |
| $B_{sat}$ | saturation flux density | 0.3 T |
| $R$ | resistance of the winding | 0.5 Ω |
| $V$ | applied voltage | 5 V |

The core data are **chosen for the lesson**, of the size of a small ferrite core; they are not those of a particular material.

```ndsharp
Schematic("A voltage step on a coil with a core",
    "vsource 0,3 0,6 V",
    "wire 0,6 2,6",
    "resistor 2,6 4,6 R",
    "inductor 4,6 7,6 L(i)",
    "wire 7,6 8,6",
    "wire 8,6 8,3",
    "wire 8,3 0,3",
    "ground 4,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

The current $i$ in the $N$ turns makes a field $H = N i/l_e$ along the core. The flux density is a saturating function of it; a simple one is

$$B(H) = B_{sat}\tanh\frac{H}{H_s} + \mu_0 H, \qquad H_s = \frac{B_{sat}}{\mu_0\mu_r} \tag{1}$$

The first term is the core, which gives $\mu_0\mu_r H$ for small $H$ and tends to $B_{sat}$; the second is the field that exists also without a core. The flux linkage is $\psi = N A_e B$, and the voltage is $v = d\psi/dt + R i$. The **incremental inductance** is the slope $d\psi/di$:

$$L_{inc}(i) = L_0\,\mathrm{sech}^2\frac{i}{I_s} + L_{air}, \qquad L_0 = \frac{\mu_0\mu_r N^2 A_e}{l_e},\quad L_{air} = \frac{\mu_0 N^2 A_e}{l_e},\quad I_s = \frac{H_s l_e}{N} \tag{2}$$

At $i = I_s$ the core inductance has already lost 58 %; at $5I_s$ only $L_{air}$ is left, over a thousand times smaller.

Without resistance, a voltage $V$ applied for a time $t$ makes the flux linkage $\psi = Vt$ whatever the core is. The core saturates when $\psi$ reaches $N A_e B_{sat}$: the **volt-seconds** it can stand are

$$(Vt)_{max} = N A_e B_{sat} \tag{3}$$

Beyond that the current is limited only by $R$ and by the source.

## Compute

First the parameters of (2) and the curve $L_{inc}(i)$. Then the step response: the current is stepped with $di/dt = (V - Ri)/L_{inc}(i)$, with 10 ns steps, and compared with the linear inductor of the same initial inductance.

```ndsharp
double mu0 = 4*Math.PI*1e-7, N = 20, Ae = 50e-6, le = 0.06, mur = 2000, Bsat = 0.3, R = 0.5, V = 5;
double L0 = mu0*mur*N*N*Ae/le, Lair = mu0*N*N*Ae/le, Hs = Bsat/(mu0*mur), Is = Hs*le/N;
Console.WriteLine($"L0 = {L0*1e3:F4} mH, Lair = {Lair*1e6:F4} uH, initial inductance {(L0 + Lair)*1e3:F4} mH, Is = {Is:F3} A, volt-seconds {N*Ae*Bsat*1e6:F1} uVs");
double Linc(double i) => L0/Math.Pow(Math.Cosh(i/Is), 2) + Lair;
foreach (int k in new[] { 0, 1, 2, 3, 5 })
    Console.WriteLine($"i = {k} Is = {k*Is:F3} A: L = {Linc(k*Is)*1e3:F4} mH ({100*Linc(k*Is)/(L0 + Lair):F1} % of the initial)");
double dt = 10e-9; int n = 10000;
var t = new double[n]; var i = new double[n];
for (int k = 0; k < n - 1; k++) { t[k] = k*dt; i[k+1] = i[k] + dt*(V - R*i[k])/Linc(i[k]); }
t[n-1] = (n-1)*dt;
int k5 = Array.FindIndex(i, x => x >= 5*Is);
Console.WriteLine($"the current reaches 5 Is = {5*Is:F2} A after {t[k5]*1e6:F1} us; (3) says {N*Ae*Bsat/V*1e6:F1} us; at 100 us: {i[^1]:F2} A against {V*t[^1]/(L0 + Lair):F3} A of a linear inductor");
double[] xs = Linspace(0, 4*Is, 200);
NewFigure();
Plot(xs, xs.Map(x => Linc(x)*1e3), Blue, 2);
XLabel("current (A)"); YLabel("incremental inductance (mH)"); Title("The inductance of a core falls with the current");
ShowFigure();
NewFigure();
Plot(t.Map(x => x*1e6), i, Orange, 2, label: "with the core");
Plot(t.Map(x => x*1e6), t.Map(x => V*x/(L0 + Lair)), "#8c8c8c", 1.5, label: "linear inductor");
XLabel("time (us)"); YLabel("current (A)"); Title("Saturation turns the coil into a short circuit"); Legend();
ShowFigure();
```

```text
L0 = 0.8378 mH, Lair = 0.4189 uH, initial inductance 0.8382 mH, Is = 0.358 A, volt-seconds 300.0 uVs
i = 0 Is = 0.000 A: L = 0.8382 mH (100.0 % of the initial)
i = 1 Is = 0.358 A: L = 0.3523 mH (42.0 % of the initial)
i = 2 Is = 0.716 A: L = 0.0596 mH (7.1 % of the initial)
i = 3 Is = 1.074 A: L = 0.0087 mH (1.0 % of the initial)
i = 5 Is = 1.790 A: L = 0.0006 mH (0.1 % of the initial)
the current reaches 5 Is = 1.79 A after 61.8 us; (3) says 60.0 us; at 100 us: 10.00 A against 0.596 A of a linear inductor
```

![Figure 2](lesson.cs_images/cell-004-1.png)

![Figure 3](lesson.cs_images/cell-004-2.png)

The coil is 0.84 mH for small currents and has lost more than half of it at $I_s = 0.36$ A. The current follows the linear inductor until about 45 µs, where it is $I_s$ and the slope starts to grow; then it leaves the straight line and rises at more than 10 A per microsecond, until $R$ stops it near $V/R = 10$ A. The time of (3), 60 µs, is where the current has passed $5I_s$ and the core has no more flux to give.

## Check

```ndsharp
Check(Abs(L0 - 0.8378e-3) < 1e-6 && Abs((L0 + Lair)/L0 - 1) < 0.01, "(2)");
Check(Abs(Linc(Is)/(L0 + Lair) - 0.4223) < 0.01, "sech^2(1) = 0.42");
Check(Abs(t[k5]/(N*Ae*Bsat/V) - 1) < 0.05, "(3)");
Check(i[^1] > 5 && i[^1] <= V/R + 1e-9, "limited only by R");
Check(i[^1] > 8*0.597, "the linear inductor would be wrong");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A core adds to the coil the inductance $L_0 = \mu_0\mu_r N^2A_e/l_e$ only while $B$ is below $B_{sat}$. The coil of this lesson has 0.84 mH at zero current, 42 % of it at $I_s = 0.36$ A, 7 % at $2I_s$ and 0.1 % at $5I_s$. It can stand $N A_e B_{sat} = 300$ µVs: 5 V for 60 µs. After that it is a small air-core inductor in series with $R$, and the current is limited by the circuit, not by the coil.

## Limits

- The curve (1) is a single-valued function: it has **no hysteresis**. A real core has a loop whose area is the loss of chapter 20.2, and a remanence that moves the starting point of the next cycle.
- $B_{sat}$ falls with temperature (ferrites by 20 % to 30 % towards 100 °C): the margin must be taken hot.
- The coil is a pure inductance plus $R$: no capacitance between the turns, no eddy currents in the core.
- The numbers of the core are declared and not those of a catalogue.

## Exercises

1. How many turns does the coil of this lesson need to stand 5 V for 100 µs without saturating, with 20 % margin on $B_{sat}$?
2. What current corresponds to $B = B_{sat}$ in the linear approximation $B = \mu_0\mu_r H$?
3. A bias current of $I_s$ flows in the coil. By how much does the inductance seen by a small ripple fall?

### Solutions

1. $N \ge Vt/(A_e\cdot 0.8B_{sat}) = 5\cdot10^{-4}/(50\cdot10^{-6}\cdot0.24) = 41.7$, so 42 turns. The inductance then grows as $N^2$, to 3.7 mH: the saturation is moved by more turns, but the cost is a larger $L$ and more copper.
2. $H = B_{sat}/(\mu_0\mu_r)$, so $i = H l_e/N = I_s = 0.358$ A (the tanh is at 76 % there).
3. $L_{inc}(I_s) = 0.42\,L_0 + L_{air}$: it falls to 42 % of the initial value, 58 % less.
