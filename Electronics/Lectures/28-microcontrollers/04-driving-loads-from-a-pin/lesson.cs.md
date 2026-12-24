# 28.4 Driving loads from a pin: base resistor, gate drive and the relay

**Question.** A pin gives 20 mA and the load wants more: what current can a pin and a package give, how large is the base resistor that makes a transistor saturate for a 100 mA load, and what does a gate resistor do to a MOSFET (peak current of the pin, switching time, switching loss)? What does the coil of a relay do at the turn-off, and how much does the clamp across it slow the release?

**You need:** [chapter 6.3](../../06-transistors/03-the-transistor-as-a-switch/lesson.m.md) (the transistor as a switch), [chapter 5.5](../../05-diodes/05-zener-clippers-clamps-leds/lesson.m.md) (zener, clamps) and [chapter 2.4](../../02-circuits-with-memory/04-rl-and-the-voltage-kick/lesson.m.md) (RL and the voltage kick). **You get:** the resistance and the limits of a pin, the base resistor for a forced gain, the gate resistor and the switching loss of a MOSFET with and without a driver, and the release time of a relay with a diode and with a diode and a zener.

## The circuit

A pin drives a switch to ground that feeds a relay coil with a freewheeling diode (and, in the second case, a zener in series with it).

| Symbol | Meaning | Value |
|---|---|---|
| $I_{pin}$, $I_{pkg}$ | limit of a pin, of the package | 20 mA, 200 mA |
| $V_{OL}$, $V_{OH}$ | pin at 20 mA | 0.5 V low, 4.2 V high (5 V supply) |
| load, $\beta_{forced}$ | bipolar switch | 100 mA, 10 |
| $C_{iss}$, $Q_g$, $Q_{gd}$ | MOSFET | 1 nF, 10 nC, 3 nC |
| $V_{pl}$ | gate plateau | 3 V |
| relay | coil | 5 V, 71 Ω, 0.3 H, release at 14 mA |

All the values are **chosen for the lesson**; the datasheet of the part gives the real ones.

```ndsharp
Schematic("A relay coil, its freewheeling diode and the switch",
    "vsource 0,3 0,8 5 V",
    "wire 0,8 3,8",
    "inductor 3,8 8,8 L 300 mH",
    "wire 3,8 3,6",
    "wire 8,8 8,6",
    "diode 8,6 3,6",
    "wire 8,8 11,8",
    "switch 11,8 11,3 Q",
    "wire 0,3 11,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Pin.** The pin is a source of resistance $R_{OH} = (V_{CC} - V_{OH})/I$ or a sink of $R_{OL} = V_{OL}/I$ at its rated current, and the package has a total limit: $N_{max} = \lfloor I_{pkg}/I_{pin}\rfloor$ pins at full current.

**Base.** For a load $I_C$ and a forced gain $\beta_f$ the base current is $I_B = I_C/\beta_f$ and

$$R_B = \frac{V_{OH} - V_{BE}}{I_B} \tag{1}$$

**Gate.** At the turn-on the pin charges the gate through $R_{pin} + R_g$: the peak current is $V_{CC}/(R_{pin}+R_g)$ and, on the plateau, $I_g = (V_{CC} - V_{pl})/(R_{pin}+R_g)$, so the voltage of the drain moves in $t_{sw} = Q_{gd}/I_g$. The loss of one transition is $\tfrac12 V I t_{sw}$ and, with turn-on and turn-off,

$$P_{sw} = V\,I\,t_{sw}\,f \tag{2}$$

**Relay.** At the turn-off the current $I_0 = V_{CC}/R$ of the coil must go somewhere: the energy $\tfrac12LI_0^2$. With a diode the current decays with $\tau = L/R$; with a clamp of voltage $V_c$ (diode and zener) it is

$$i(t) = \left(I_0 + \frac{V_c}{R}\right)e^{-t/\tau} - \frac{V_c}{R} \tag{3}$$

## Compute

```ndsharp
double vcc = 5, ipin = 20e-3, ipkg = 200e-3, vol = 0.5, voh = 4.2;
Console.WriteLine($"pin: Ron low {vol/ipin:0} ohm, Ron high {(vcc-voh)/ipin:0} ohm, {(int)(ipkg/ipin)} pins at full current");

// base resistor
double ic = 100e-3, bf = 10, vbe = 0.7, voh2 = 4.6;
double ib = ic/bf, rb = (voh2 - vbe)/ib;
Console.WriteLine($"base: Ib {ib*1e3:0} mA, Rb {rb:0} ohm, base drive {(voh2-vbe)*ib*1e3:0.0} mW");

// MOSFET gate
double rpin = (vcc - voh)/ipin, qg = 10e-9, qgd = 3e-9, vpl = 3, vl = 12, il = 2, f = 100e3;
Console.WriteLine();
Console.WriteLine("Rg (ohm)  peak (mA)  plateau (mA)  t_sw (ns)  Psw (W)");
foreach (var rg in new[] { 0.0, 100, 250, 470 })
{
    var pk = vcc/(rpin + rg); var ig = (vcc - vpl)/(rpin + rg); var tsw = qgd/ig;
    Console.WriteLine($"{rg,8:0}  {pk*1e3,9:0.0}  {ig*1e3,12:0.0}  {tsw*1e9,9:0}  {vl*il*tsw*f,7:0.00}");
}
double rgmin = vcc/ipin - rpin;
Console.WriteLine($"minimum Rg for a peak of {ipin*1e3:0} mA: {rgmin:0} ohm");
double tdrv = qgd/1;
Console.WriteLine($"with a 1 A driver: t_sw {tdrv*1e9:0} ns, Psw {vl*il*tdrv*f:0.000} W; average gate current {qg*f*1e3:0.0} mA");

// relay
double r = 71, L = 0.3, irel = 14e-3, vc = 12.7;
double i0 = vcc/r, tau = L/r;
double t1 = tau*Math.Log(i0/irel);
double t2 = tau*Math.Log((i0 + vc/r)/(irel + vc/r));
Console.WriteLine($"relay: I0 {i0*1e3:0.0} mA, energy {0.5*L*i0*i0*1e3:0.00} mJ, tau {tau*1e3:0.00} ms");
Console.WriteLine($"release: diode {t1*1e3:0.00} ms, diode + zener {t2*1e3:0.00} ms");
var tv = Linspace(0, 10e-3, 200);
var i1 = tv.Map(t => i0*Math.Exp(-t/tau)*1e3);
var i2 = tv.Map(t => Math.Max(((i0 + vc/r)*Math.Exp(-t/tau) - vc/r)*1e3, 0));
NewFigure();
Plot(tv.Map(t => t*1e3), i1, "#2a78d6", 2, label: "diode");
Plot(tv.Map(t => t*1e3), i2, "#eb6834", 2, label: "diode + zener");
Plot(tv.Map(t => t*1e3), tv.Map(t => irel*1e3), "#8c8c8c", 1, label: "release");
XLabel("time after the turn-off (ms)"); YLabel("coil current (mA)");
Title("Release of the relay: diode and diode + zener");
ShowFigure();
```

```text
pin: Ron low 25 ohm, Ron high 40 ohm, 10 pins at full current
base: Ib 10 mA, Rb 390 ohm, base drive 39.0 mW

Rg (ohm)  peak (mA)  plateau (mA)  t_sw (ns)  Psw (W)
       0      125.0          50.0         60     0.14
     100       35.7          14.3        210     0.50
     250       17.2           6.9        435     1.04
     470        9.8           3.9        765     1.84
minimum Rg for a peak of 20 mA: 210 ohm
with a 1 A driver: t_sw 3 ns, Psw 0.007 W; average gate current 1.0 mA
relay: I0 70.4 mA, energy 0.74 mJ, tau 4.23 ms
release: diode 6.83 ms, diode + zener 1.08 ms
```

![Figure 2](lesson.cs_images/cell-003-1.png)

At full current a pin is 25 Ω to ground and 40 Ω to the supply, and the package of 200 mA allows **10** pins. A load of 100 mA with a forced gain of 10 needs 10 mA of base: **390 Ω** and 39 mW from the pin. For the MOSFET the peak at the turn-on is 125 mA with no gate resistor (six times the limit of the pin) and 17.2 mA with 250 Ω; the minimum is **210 Ω**. With 250 Ω the voltage of the drain takes 435 ns and a load of 12 V, 2 A at 100 kHz dissipates **1.04 W** in the switching alone, against 0.007 W with a driver of 1 A (3 ns); the average gate current is only 1.0 mA. The coil of the relay holds 0.74 mJ at 70.4 mA, and with the diode it releases (14 mA) in **6.83 ms**, with the diode and a zener (clamp 12.7 V) in **1.08 ms**.

## Check

```ndsharp
Check(Abs(vol/ipin - 25) < 1e-9 && Abs(rpin - 40) < 1e-9 && (int)(ipkg/ipin) == 10, "pin");
Check(Abs(ib - 10e-3) < 1e-12 && Abs(rb - 390) < 1e-6, "base");
Check(Abs(vcc/(rpin + 250)*1e3 - 17.2) < 0.05 && Abs(vcc/(rpin + 0)*1e3 - 125) < 1e-9 && Abs(rgmin - 210) < 1e-9, "peak and Rg");
Check(Abs(vl*il*(qgd/((vcc - vpl)/(rpin + 250)))*f - 1.04) < 0.005 && Abs(vl*il*tdrv*f - 0.0072) < 1e-4 && Abs(qg*f - 1e-3) < 1e-12, "switching loss");
Check(Abs(i0*1e3 - 70.4) < 0.05 && Abs(0.5*L*i0*i0*1e3 - 0.74) < 0.005 && Abs(t1*1e3 - 6.83) < 0.01 && Abs(t2*1e3 - 1.08) < 0.01, "relay");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A pin is a weak, resistive source (tens of ohms, 20 mA, and a package budget), so every larger load goes through a switch driven by the pin: a base resistor sets the base current at the forced gain (equation 1), and a MOSFET needs a gate resistor so that the *peak* of the charge of the gate stays inside the pin's limit. That resistor makes the transition slow, and the loss of equation (2) grows with it: above a few kilohertz or a few watts the pin is replaced by a gate driver. An inductive load needs a path for its current at the turn-off; a diode gives it, but the coil then releases late (6.8 ms against 1.1 ms with the zener in series), and a faster release costs a higher voltage on the switch (12.7 V plus the supply).

## Limits

- The peak current of the gate is that of a resistor charging a capacitor; the real $C_{iss}$ varies with the drain voltage, and the plateau time is an estimate from $Q_{gd}$.
- The loss formula takes the current and the voltage of the load as constant in the transition and leaves out the reverse recovery of the diode and the energy of $C_{oss}$.
- The coil is a constant inductance; a real relay has an inductance that depends on the position of the armature, and the contact opens at a current different from the nominal one.
- The voltages at the pin (4.2 V, 4.6 V, 0.5 V) are assumptions; at a different current they differ, and the datasheet gives them in a graph.
- A zener across the transistor must withstand the energy and be sized to the rating of the switch; the 12.7 V here is not a design.

## Exercises

1. How many LEDs of 10 mA can a package of 200 mA drive if 40 mA go to the other pins?
2. What base resistor drives 200 mA at a forced gain of 20 with $V_{OH}$ = 4.6 V?
3. What is the release time of the relay with a clamp of 30 V?

### Solutions

1. $(200 - 40)/10 = 16$ LEDs.
2. $I_B = 10$ mA, so $R_B = (4.6 - 0.7)/10\,\mathrm{mA} = 390$ Ω.
3. $\tau\ln\!\big((I_0 + 30/71)/(0.014 + 30/71)\big) = 4.23\,\mathrm{ms}\cdot\ln(0.4930/0.4365) = 0.51$ ms.
