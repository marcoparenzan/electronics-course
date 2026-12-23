# 22.6 Relays

**Question.** A 12 V relay with a coil of 240 Ω and 0.5 H is driven by a transistor. When does its contact close, and does it close at all on a hot day with the supply 10 % low? When the transistor turns off, how long does the contact take to open with a flyback diode, with a diode and a resistor, and with a diode and a Zener? And what must the transistor withstand?

**You need:** [chapter 2.4](../../02-circuits-with-memory/04-rl-and-the-voltage-kick/lesson.m.md), [chapter 22.2](../02-wires-gauge-resistance-and-ampacity/lesson.m.md) (the resistance of copper with the temperature) and [chapter 22.5](../05-switches-and-contact-bounce/lesson.m.md). **You get:** the pull-in time of a coil from the exponential rise of the current, the pull-in margin when the coil is hot and the supply is low, the release time of a coil with a flyback path (diode, diode with resistor, diode with Zener), and the voltage the driver has to withstand in each case.

## The circuit

A supply, a coil (resistance $R_c$ and inductance $L$) and a switch (the transistor) in series; a diode across the coil, with an optional resistor or Zener in series with the diode.

| Symbol | Meaning | Value |
|---|---|---|
| $V_s$, $R_c$, $L$ | supply, coil at 20 °C, inductance (armature open) | 12 V, 240 Ω, 0.5 H |
| $I_p$ | pull-in current (the contact closes) | 37.5 mA (75 % of nominal 50 mA) |
| $I_d$ | drop-out current (the contact opens) | 12 mA |
| $\alpha_T$ | copper | 0.39 %/K |
| worst case | hot coil, low supply | 85 °C, 10.8 V (−10 %) |
| $V_d$ | forward drop of the diode | 0.7 V |
| flyback paths | diode only; diode + 470 Ω; diode + Zener 24 V | |

The pull-in and drop-out currents, the inductance and the coil are **chosen for the lesson** (typical proportions of a small relay; the inductance also changes with the armature, which is ignored here).

```ndsharp
Schematic("The coil of a relay with its flyback diode: the current has to go somewhere when the driver opens",
    "vsource 0,3 0,7 Vs",
    "wire 0,7 7,7",
    "inductor 4,7 4,5 coil",
    "diode 7,5 7,7 D",
    "wire 4,5 7,5",
    "switch 4,5 4,3 driver",
    "wire 0,3 4,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Pull-in.** The current of the coil rises as $i(t) = I_{ss}\,(1 - e^{-t/\tau})$ with $I_{ss} = V_s/R_c$ and $\tau = L/R_c$. The contact closes when $i = I_p$:

$$t_p = -\tau\ln\!\Bigl(1 - \frac{I_p}{I_{ss}}\Bigr) \tag{1}$$

and it never closes if $I_{ss} \le I_p$, whatever the time. The resistance of the copper grows with the temperature, $R_c(T) = R_{20}[1 + \alpha_T(T - 20)]$: a hot coil and a low supply are the worst case, for the current and for the time.

**Release.** At the opening the current $I_0$ continues through the flyback path of total resistance $R_{tot}$ (coil plus extra resistor) and voltage $V_f$ (diode, plus Zener if present), with $L\,di/dt = -R_{tot}\,i - V_f$. The contact opens when $i$ falls to $I_d$:

$$t_r = \frac{L}{R_{tot}}\ln\frac{I_0R_{tot} + V_f}{I_dR_{tot} + V_f} \tag{2}$$

A bigger voltage in the path makes the current fall faster. **The driver** sees, at the opening, $V_s + V_f + R_xI_0$ ($R_x$ the extra resistor): the price of the speed.

## Compute

Pull-in cold and hot; the release in three ways, by formula and by integration.

```ndsharp
double Vs = 12, Rc = 240, L = 0.5, Ip = 0.0375, Id = 0.012, aT = 0.0039, Vd = 0.7;
double Tp(double v, double r) => -(L/r)*Math.Log(1 - Ip/(v/r));
double Rhot = Rc*(1 + aT*(85 - 20));
Console.WriteLine($"cold, 12 V: Iss {1e3*Vs/Rc:F1} mA, tau {1e3*L/Rc:F2} ms, pull-in after {1e3*Tp(Vs, Rc):F2} ms");
Console.WriteLine($"hot (85 C): R = {Rhot:F1} ohm, Iss {1e3*Vs/Rhot:F1} mA, pull-in after {1e3*Tp(Vs, Rhot):F2} ms");
Console.WriteLine($"hot and 10.8 V: Iss {1e3*10.8/Rhot:F1} mA < Ip {1e3*Ip:F1} mA: the relay does not close; the minimum supply is {Ip*Rhot:F2} V ({100*(1 - Ip*Rhot/12):F1} % below 12 V)");
double I0 = Vs/Rc;
double Trel(double rx, double vf) => L/(Rc + rx)*Math.Log((I0*(Rc + rx) + vf)/(Id*(Rc + rx) + vf));
double Integ(double rtot, double vf)
{
    double dt = 1e-7, i = I0, t = 0;
    while (i > Id) { i += dt*(-rtot*i - vf)/L; t += dt; }
    return t;
}
string[] names = { "diode only", "diode + 470 ohm", "diode + zener 24 V" };
double[] Rx = { 0, 470, 0 }, Vf = { Vd, Vd, Vd + 24 };
for (int k = 0; k < 3; k++)
    Console.WriteLine($"{names[k],-18}: release after {1e3*Integ(Rc + Rx[k], Vf[k]):F3} ms (formula {1e3*Trel(Rx[k], Vf[k]):F3} ms); driver sees {Vs + Vf[k] + Rx[k]*I0:F1} V");
double[] t = Arange(0, 201).Map(k => k*0.02e-3);
NewFigure();
string[] cols = { "#8c8c8c", "#eb6834", "#2a78d6" };
for (int k = 0; k < 3; k++)
{
    double Rt = Rc + Rx[k], vf = Vf[k];
    Plot(t.Map(x => 1e3*x), t.Map(x => 1e3*((I0 + vf/Rt)*Math.Exp(-Rt*x/L) - vf/Rt)), cols[k], 2, label: names[k]);
}
Plot(new double[] { 0, 4 }, new double[] { 1e3*Id, 1e3*Id }, "#8c8c8c", 1, label: "drop-out");
YLim(0, 55); XLabel("time after the driver opens (ms)"); YLabel("current in the coil (mA)"); Title("A voltage in the flyback path makes the contact open sooner"); Legend();
ShowFigure();
```

```text
cold, 12 V: Iss 50.0 mA, tau 2.08 ms, pull-in after 2.89 ms
hot (85 C): R = 300.8 ohm, Iss 39.9 mA, pull-in after 4.68 ms
hot and 10.8 V: Iss 35.9 mA < Ip 37.5 mA: the relay does not close; the minimum supply is 11.28 V (6.0 % below 12 V)
diode only        : release after 2.638 ms (formula 2.638 ms); driver sees 12.7 V
diode + 470 ohm   : release after 0.963 ms (formula 0.963 ms); driver sees 36.2 V
diode + zener 24 V: release after 0.595 ms (formula 0.595 ms); driver sees 36.7 V
```

![Figure 2](lesson.cs_images/cell-004-1.png)

At 20 °C and 12 V the coil takes 50 mA, $\tau$ = 2.08 ms, and the contact closes after 2.89 ms. At 85 °C the coil is 301 Ω: the current in the steady state falls to 39.9 mA, barely above the pull-in current of 37.5 mA, and the closing takes 4.68 ms (62 % longer). With the supply 10 % low the current would be 35.9 mA and **the relay would not close at all**: the minimum supply on a hot coil is 11.3 V, only 6 % below 12 V. At the release, the diode alone keeps the current alive for 2.64 ms before the contact opens (the field decays with the time constant of the coil, with only 0.7 V to help); a 470 Ω resistor in series with the diode brings it to 0.96 ms, but the driver then sees 12.7 + 23.5 = 36 V; a 24 V Zener brings it to 0.60 ms, with 36.7 V on the driver. The faster the release, the higher the voltage the transistor has to withstand: it is the speed that is paid with the voltage, not the contact.

## Check

```ndsharp
Check(Abs(1e3*Tp(Vs, Rc) - 2.89) < 0.01 && Abs(1e3*Tp(Vs, Rhot) - 4.67) < 0.01, "pull-in times");
Check(10.8/Rhot < Ip && Vs/Rhot > Ip && Abs(Ip*Rhot - 11.28) < 0.01, "the hot coil does not close at 10.8 V");
for (int k = 0; k < 3; k++)
    Check(Abs(Integ(Rc + Rx[k], Vf[k])/Trel(Rx[k], Vf[k]) - 1) < 0.005, "integration matches formula");
Check(Trel(0, Vd) > Trel(470, Vd) && Trel(470, Vd) > Trel(0, Vd + 24), "more voltage, faster release");
Check(Abs(1e3*Trel(0, Vd) - 2.64) < 0.01 && Abs(1e3*Trel(470, Vd) - 0.963) < 0.01 && Abs(1e3*Trel(0, Vd + 24) - 0.594) < 0.01, "times");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The coil is a resistance and an inductance: the contact closes when the current, rising with $\tau = L/R_c$, reaches the pull-in value, after 2.9 ms cold and 4.7 ms hot; and it does not close at all if the steady current is less than the pull-in one, which is what a hot coil at a low supply risks (the minimum supply here is 11.3 V against a nominal 12 V). On release, the current must have a path (the diode) and the time the contact stays closed is the time for the current to fall to the drop-out value: 2.6 ms with the diode alone, 1.0 ms with a 470 Ω resistor, 0.6 ms with a 24 V Zener. A resistor or a Zener makes the release faster and the driver sees more voltage: choose the driver for it.

## Limits

- The inductance is not constant: it is lower with the armature open and higher when it is closed, and the current has a knee at the instant the armature moves. The times are a first estimate; the datasheet gives the operate and release times (usually 5 to 15 ms, with the bounce of the contacts in addition).
- The pull-in and drop-out currents also change with the temperature and from one relay to the next; the datasheet gives them as limits at a stated temperature.
- The contact has its own ratings for resistive and inductive loads, AC and DC; a DC load is far harder than an AC one at the same current, because the arc does not extinguish at a zero of the current (chapter 22.5 for the arc and the snubber).
- A diode across the coil makes the release slower and the contact opens late under load; if the contact must open fast (a safety function), do not use the diode alone.
- A solid-state relay has no coil and no bounce, but has a drop and a leakage of its own.

## Exercises

1. A 5 V relay of 70 Ω, $L$ = 0.1 H, pull-in at 3.5 V. After how long does it close? And what is the pull-in time at 4.5 V?
2. At the opening, the coil carries 50 mA with a diode (0.7 V) and a 1 kΩ resistor in series. What does the driver see at the opening if the supply is 12 V?
3. By how many per cent does the coil resistance grow from 20 °C to 85 °C?

### Solutions

1. $I_{ss} = 71.4$ mA, $I_p = 50$ mA, $\tau = 1.43$ ms: $t_p = -1.43\ln(1 - 0.7) = 1.72$ ms. At 4.5 V, $I_{ss} = 64.3$ mA: $t_p = -1.43\ln(1 - 50/64.3) = 2.15$ ms.
2. $12 + 0.7 + 0.05\cdot1000 = 62.7$ V: the transistor must be rated well above that.
3. $0.0039\cdot65 = 25$ %: the coil is 1.25 times its cold resistance.
