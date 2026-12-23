# 23.5 Electrostatic discharge

**Question.** A person charged to 8 kV touches a connector: the discharge is modelled by 150 pF through 330 Ω. What current flows, how much energy is there, and why is the energy not the problem? A TVS diode of 6.8 V is placed on the line. With 0, 2 and 5 nH of trace between the TVS and the pin, what voltage reaches the pin in the first nanoseconds, and how much current does it push into the input clamp of the IC through a series resistor of 100 Ω?

**You need:** [chapter 23.4](../04-surge-suppression-tvs-varistors-and-ptc/lesson.m.md), [chapter 19.5](../../19-lines-coupling-and-decoupling/05-decoupling-and-ground-bounce/lesson.m.md) and [chapter 2.4](../../02-circuits-with-memory/04-rl-and-the-voltage-kick/lesson.m.md). **You get:** the equivalent circuit of an electrostatic discharge (human body and contact models), the double-exponential current with its peak and its steepness, the energy and the charge, the effect of the inductance of a few millimetres of trace in the first nanosecond, and the current in the clamp of an input.

## The circuit

A capacitor charged to $V_0$ discharging through a resistor into the line; the TVS to ground at the connector; a trace of inductance $L_t$; a series resistor $R_s$; the input of the IC with a clamp diode to its supply.

| Symbol | Meaning | Value |
|---|---|---|
| model A | human body: $C$, $R$, $V_0$ | 100 pF, 1.5 kΩ, 2 kV |
| model B | contact discharge: $C$, $R$, $V_0$ | 150 pF, 330 Ω, 8 kV |
| $\tau_r$ | rise time constant of the current | 0.4 ns |
| TVS | $V_{BR}$, $R_d$ | 6.8 V, 0.15 Ω |
| $L_t$ | trace from the TVS to the pin | 0, 2, 5 nH |
| $R_s$ | series resistor | 100 Ω |
| clamp | supply, forward voltage, resistance | 5 V, 0.7 V, 10 Ω |

The capacitances, the resistances and the voltages are those of the usual standard models, simplified; the rise time constant, the TVS and the clamp are **chosen for the lesson**. The standard specifies the current waveform in detail and a part is tested by it, not by this model.

```ndsharp
Schematic("The discharge, the TVS at the connector, the trace and the input of the IC",
    "vsource 0,3 0,8 8 kV",
    "resistor 0,8 3,8 330",
    "capacitor 3,8 3,3 150 pF",
    "wire 3,8 6,8",
    "resistor 6,8 6,3 TVS",
    "inductor 6,8 9,8 Lt",
    "resistor 9,8 12,8 Rs",
    "diode 12,8 12,3 IC clamp",
    "wire 0,3 12,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**The source.** A capacitor $C$ charged to $V_0$ discharging through $R$ into a low impedance gives the peak current $I_{pk} \approx V_0/R$ and a decay with $\tau_d = RC$. With a rise time constant $\tau_r$ (the inductance and the capacitance of the contact), the current is

$$i(t) = I_0\,\frac{e^{-t/\tau_d} - e^{-t/\tau_r}}{e^{-t_p/\tau_d} - e^{-t_p/\tau_r}}\cdot I_{pk},\qquad t_p = \frac{\tau_d\tau_r}{\tau_d - \tau_r}\ln\frac{\tau_d}{\tau_r} \tag{1}$$

normalised so that its peak is $I_{pk}$ (that is, $V_0/R$ to a good approximation, since $\tau_r \ll \tau_d$).

**Energy and charge.** The energy stored is $\tfrac12CV_0^2$; but what a small device absorbs is the charge $Q = CV_0$ at the clamp voltage, $W \approx V_{cl}\,Q$: a microjoule, not a millijoule.

**The first nanosecond.** The voltage at the pin is the clamp voltage plus the voltage of the inductance of the trace between them:

$$v_{pin}(t) = V_{BR} + R_d\,i(t) + L_t\,\frac{di}{dt} \tag{2}$$

with $di/dt$ up to $I_{pk}/\tau_r$: tens of gigaamperes per second.

**The input.** The series resistor and the clamp diode limit the current into the IC: $i_{IC} = (v_{pin} - V_{dd} - V_f)/(R_s + R_{cl})$ when positive.

## Compute

The two models of the source, then the pin voltage for three lengths of trace.

```ndsharp
double taur = 0.4e-9;
double[][] mods = { new[] { 100e-12, 1500, 2e3 }, new[] { 150e-12, 330, 8e3 } }; string[] names = { "human body 2 kV", "contact 8 kV" };
for (int k = 0; k < 2; k++)
{
    double Cm = mods[k][0], Rm = mods[k][1], Vm = mods[k][2];
    Console.WriteLine($"{names[k],-16}: peak current {Vm/Rm,5:F2} A, tau = RC = {1e9*Rm*Cm,5:F1} ns, stored energy {0.5e3*Cm*Vm*Vm:F2} mJ, charge {1e6*Cm*Vm:F2} uC, energy absorbed at 10 V about {1e6*10*Cm*Vm:F1} uJ");
}
double C = 150e-12, R = 330, V0 = 8e3, Ipk = V0/R, taud = R*C;
double tp = taud*taur/(taud - taur)*Math.Log(taud/taur);
double dt = 0.02e-9; double[] t = Arange(0, 20001).Map(k => k*dt);
double Sh(double x) => (Math.Exp(-x/taud) - Math.Exp(-x/taur))/(Math.Exp(-tp/taud) - Math.Exp(-tp/taur));
double[] i = t.Map(x => Ipk*Sh(x)); double[] di = new double[i.Length];
for (int k = 1; k < i.Length; k++) di[k] = (i[k] - i[k - 1])/dt;
double At(double tt) => i[(int)Math.Round(tt/dt)];
Console.WriteLine($"peak at {1e9*tp:F2} ns, max di/dt {1e-9*di.Max():F1} A/ns, current at 30 ns {At(30e-9):F1} A, at 60 ns {At(60e-9):F1} A");
double Vbr = 6.8, Rd = 0.15, Rs = 100, Vdd = 5, Vf = 0.7, Rcl = 10;
double[] Ls = { 0, 2e-9, 5e-9 }; var res = new List<double[]>();
foreach (double L in Ls)
{
    double[] vp = Enumerable.Range(0, i.Length).Select(k => Vbr + Rd*i[k] + L*di[k]).ToArray();
    double[] ic = vp.Select(v => Math.Max(v - Vdd - Vf, 0)/(Rs + Rcl)).ToArray();
    res.Add(new[] { vp.Max(), ic.Max(), ic.Sum()*dt*1e9 });
    double wt = 0; for (int k = 0; k < i.Length; k++) wt += (Vbr + Rd*i[k])*i[k]*dt;
    Console.WriteLine($"Lt = {Math.Round(L*1e9)} nH: pin peak {vp.Max(),6:F1} V, current into the IC clamp {ic.Max(),5:F2} A peak, charge {ic.Sum()*dt*1e9:F2} nC; energy in the TVS {1e6*wt:F1} uJ");
}
NewFigure();
string[] cols = { "#8c8c8c", "#2a78d6", "#eb6834" }; string[] labs = { "0 nH", "2 nH", "5 nH" };
for (int j = 0; j < 3; j++)
{
    double L = Ls[j]; int n6 = 300;
    Plot(t[..n6].Map(x => x*1e9), Enumerable.Range(0, n6).Select(k => Vbr + Rd*i[k] + L*di[k]).ToArray(), cols[j], 2, label: labs[j]);
}
XLabel("time (ns)"); YLabel("voltage at the pin (V)"); Title("The trace inductance adds L di/dt to the clamp voltage in the first nanoseconds"); Legend();
ShowFigure();
```

```text
human body 2 kV : peak current  1.33 A, tau = RC = 150.0 ns, stored energy 0.20 mJ, charge 0.20 uC, energy absorbed at 10 V about 2.0 uJ
contact 8 kV    : peak current 24.24 A, tau = RC =  49.5 ns, stored energy 4.80 mJ, charge 1.20 uC, energy absorbed at 10 V about 12.0 uJ
peak at 1.94 ns, max di/dt 61.5 A/ns, current at 30 ns 13.9 A, at 60 ns 7.6 A
Lt = 0 nH: pin peak   10.4 V, current into the IC clamp  0.04 A peak, charge 5.70 nC; energy in the TVS 10.8 uJ
Lt = 2 nH: pin peak  129.9 V, current into the IC clamp  1.13 A peak, charge 5.70 nC; energy in the TVS 10.8 uJ
Lt = 5 nH: pin peak  314.3 V, current into the IC clamp  2.81 A peak, charge 5.70 nC; energy in the TVS 10.8 uJ
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The human-body model of 2 kV peaks at 1.3 A and lasts 150 ns; the contact discharge of 8 kV peaks at 24 A, with 4.8 mJ stored and a charge of 1.2 µC. A TVS clamping near 10 V absorbs only 11 µJ of that: **the energy is not the problem, the speed is**. The current reaches its peak in 1.9 ns, with a steepness of 61 A/ns. With the TVS at the pin (0 nH) the voltage reaches 10.4 V, but with 2 nH of trace the first nanoseconds give 130 V, and with 5 nH (about 5 mm of trace) 314 V: $L\,di/dt = 5\ \mathrm{nH}\times61\ \mathrm{A/ns} = 307$ V. The charge pushed into the clamp of the IC is the same in the three cases, 5.7 nC (the inductor takes and gives back the same charge), but the *peak* current into the diode is 0.04 A, 1.1 A or 2.8 A: it is the peak that melts the junction. With a TVS at 6.8 V and a rail at 5 V the clamp of the IC conducts anyway, through the 100 Ω: the series resistor is what limits the current when the TVS cannot bring the pin below the clamp.

## Check

```ndsharp
Check(Abs(mods[1][2]/mods[1][1] - 24.24) < 0.01 && Abs(0.5e3*mods[1][0]*mods[1][2]*mods[1][2] - 4.8) < 1e-9, "standard figures");
Check(Abs(i.Max()/Ipk - 1) < 0.01 && Abs(1e9*tp - 1.94) < 0.01 && Abs(1e-9*di.Max() - 61.5) < 1.5, "waveform");
Check(Abs(i.Sum()*dt/(C*V0) - 1) < 0.06, "the charge of the pulse is C V0 to within the normalisation of the peak");
Check(res[0][0] < 11 && res[1][0] > 100 && res[2][0] > 2*res[1][0] && Abs(res[2][0] - (6.8 + 0.15*Ipk + 5e-9*61.5e9)) < 0.1*res[2][0], "pin voltage");
Check(Abs(res[0][2] - res[2][2]) < 0.05 && res[2][1] > 50*res[0][1], "same charge, very different peak current");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

An electrostatic discharge is a small charge (about 1 µC) delivered in a few nanoseconds: a peak of 24 A and a steepness of 60 A/ns for the 8 kV contact discharge, with little energy (5 mJ stored, microjoules in the clamp). What matters is therefore the *impedance* of the path to ground at gigahertz, not the energy rating of the suppressor. A TVS clamps at 10 V if it sits at the pin; each nanohenry between it and the pin adds 60 V for the first two nanoseconds. The rules follow: put the TVS at the connector, with the shortest trace and a direct via to the ground plane; put a resistor (or a ferrite bead) between it and the IC; do not count on the internal clamp of the IC alone.

## Limits

- The model of the generator is that of the standard with a simplified rise: the real current has a first sharp peak (of 3.75 A per kilovolt in 1 ns for the contact discharge) followed by a second, slower one, and it is the sum of the two that is tested.
- The TVS is taken with a constant dynamic resistance and no turn-on delay; a real device has a capacitance (the inrush of the first picofarads), a turn-on overshoot of several volts, and a bipolar or unipolar behaviour that has to match the line.
- The trace inductance is a lumped $L_t$; at these frequencies it is a transmission line (chapter 19.1) and the voltage at the pin depends on the return path. A continuous ground plane under the trace keeps $L_t$ near 1 nH/mm.
- The IC is modelled by one diode and a resistor; the real protection of an input is a network of diodes and a clamp between the rails, and its failure level is given in the datasheet as a voltage for the human-body and the machine models.
- A product is qualified on the whole system, with air and contact discharges at several points, and with the cables connected: a simulation of one line does not replace it.

## Exercises

1. What are the peak current and the stored energy of a contact discharge at 4 kV (150 pF, 330 Ω)?
2. A TVS is 3 mm from the pin, with 1 nH/mm. What voltage does the trace add for a steepness of 30 A/ns?
3. What series resistor limits the current into a clamp diode to 0.1 A if the pin could reach 15 V (rail 5 V, diode 0.7 V, 10 Ω)?

### Solutions

1. $4000/330 = 12.1$ A; $\tfrac12\cdot150\ \mathrm{pF}\cdot(4\ \mathrm{kV})^2 = 1.2$ mJ.
2. $3\ \mathrm{nH}\cdot30\ \mathrm{A/ns} = 90$ V.
3. $R_s + 10 = (15 - 5 - 0.7)/0.1 = 93$ Ω, so $R_s \approx 83$ Ω.
