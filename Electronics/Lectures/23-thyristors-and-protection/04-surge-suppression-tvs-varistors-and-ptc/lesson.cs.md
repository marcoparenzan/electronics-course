# 23.4 Surge suppression: TVS diodes, varistors and resettable fuses

**Question.** A surge of 2 kV from a source of 2 Ω reaches the 230 V mains input of a device, and one of 100 V from 2 Ω reaches a 5 V data line. What does a varistor across the mains and a TVS diode across the data line clamp them to, what current do they take and what energy must they absorb? And a resettable fuse (a PTC) in series with a 12 V load, what current does it hold, how long does it take to trip at 10 A, and what does it do afterwards?

**You need:** [chapter 5.5](../../05-diodes/05-zener-clippers-clamps-leds/lesson.m.md), [chapter 22.5](../../22-components-and-wiring/05-switches-and-contact-bounce/lesson.m.md) and [chapter 22.8](../../22-components-and-wiring/08-fuses-and-breakers/lesson.m.md). **You get:** the clamping curves of a varistor (a power law) and of a TVS diode (a breakdown voltage and a dynamic resistance), the load line of a surge with the impedance of its source, the peak current, voltage and energy of a double-exponential pulse, and the thermal model of a PTC fuse.

## The circuit

A surge source (an open-circuit voltage $V_s(t)$ and a series impedance $Z_s$) feeds the protected input, with the suppressor in parallel. For the PTC: a supply, the PTC in series and a load.

| Symbol | Meaning | Value |
|---|---|---|
| surge | MOV case, TVS case | 2 kV / 2 Ω on 230 V mains; 100 V / 2 Ω on a 5 V line |
| pulse shape | $e^{-t/\tau_2} - e^{-t/\tau_1}$, $\tau_1$, $\tau_2$ | 2 µs, 20 µs (peak at 5.1 µs, half value at 21 µs: close to the 8/20 µs standard pulse, not identical) |
| MOV | $V_{1mA}$, exponent $\alpha$ | 430 V, 25 (for 275 V RMS) |
| TVS | breakdown, dynamic resistance, stand-off | 6.8 V, 0.15 Ω, 5.8 V |
| PTC | cold resistance, switching temperature, heat loss, heat capacity | 0.2 Ω, 125 °C, 0.01 W/K, 0.5 J/K |
| load | 12 V, 10 A in the fault | |

All the parameters are **chosen for the lesson** (they have the order of magnitude of a 14 mm varistor, a 400 W TVS and a 2 A resettable fuse, but not the values of a particular part); the pulse shape is a standard form, not a measured one.

```ndsharp
Schematic("A surge source with its impedance, and the suppressor across the input it protects",
    "vsource 0,3 0,8 Vs(t)",
    "resistor 0,8 4,8 Zs",
    "wire 4,8 8,8",
    "resistor 8,8 8,3 TVS / MOV",
    "wire 0,3 8,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Varistor (MOV).** A power law, symmetric in the sign: $V(I) = V_{1mA}\,(I/1\ \mathrm{mA})^{1/\alpha}$. At low voltage the current is leakage; at 100 times the current the voltage has risen only by $100^{1/\alpha}$ (20 % for $\alpha = 25$).

**TVS diode.** An avalanche diode: $V(I) = V_{BR} + R_d\,I$ above the breakdown voltage; the clamping voltage depends on the dynamic resistance.

**Load line.** With the source $V_s$ and the impedance $Z_s$, the device current is the solution of

$$V_s - Z_s I = V_{dev}(I) \tag{1}$$

(the surge current is *limited by the source*, not by the device) and at every instant of the pulse $V_s(t) = V_{pk}\,k\,(e^{-t/\tau_2} - e^{-t/\tau_1})$. The energy to be absorbed is $W = \int V\,I\,dt$ and the peak power $\max V\,I$: they are what the datasheet rates, in joules for a varistor and in watts for a pulse of given shape for a TVS.

**Clamp factor.** The ratio of the clamping voltage to the working voltage, here $V_{max}/V_{rms}$.

**PTC fuse.** Its resistance is small when cold and jumps by several orders of magnitude at the switching temperature. The heat balance is $C_{th}\,dT/dt = I^2R - U(T - T_a)$, so the hold current is $I_h = \sqrt{U(T_{sw} - T_a)/R_{cold}}$, and after tripping it dissipates just $U(T_{sw} - T_a)$ at the voltage across it, which fixes its hot resistance $R_{hot} = V^2/[U(T_{sw}-T_a)]$.

## Compute

The static curves, the two surges, and the PTC.

```ndsharp
double V1 = 430, al = 25, Vbr = 6.8, Rd = 0.15;
double Vmov(double I) => V1*Math.Pow(I/1e-3, 1/al);
double Vtvs(double I) => Vbr + Rd*I;
Console.WriteLine($"MOV: {Vmov(1e-3):F0} V at 1 mA, {Vmov(1):F0} V at 1 A, {Vmov(100):F0} V at 100 A, {Vmov(1e3):F0} V at 1 kA   (the peak of the 230 V mains is {230*Math.Sqrt(2):F0} V)");
Console.WriteLine($"TVS: {Vtvs(1):F1} V at 1 A, {Vtvs(10):F1} V at 10 A, {Vtvs(50):F1} V at 50 A");
double t1 = 2e-6, t2 = 20e-6, tpk = Math.Log(t2/t1)*t1*t2/(t2 - t1);
double Sh(double t) => (Math.Exp(-t/t2) - Math.Exp(-t/t1))/(Math.Exp(-tpk/t2) - Math.Exp(-tpk/t1));
double half = 0; for (double t = tpk; t < 200e-6; t += 0.25e-6) if (Sh(t) < 0.5) { half = t; break; }
Console.WriteLine($"pulse shape: peak at {tpk*1e6:F2} us, half value at {half*1e6:F1} us");
double LoadLine(double Vs, double Zs, Func<double, double> dev)
{
    double lo = 0, hi = Math.Max(Vs, 0)/Zs;
    for (int j = 0; j < 60; j++) { double mid = (lo + hi)/2; if (dev(mid) < Vs - Zs*mid) lo = mid; else hi = mid; }
    return (lo + hi)/2;
}
double[] Surge(double Vpk, double Zs, Func<double, double> dev, double dt, int n)
{
    double W = 0, Ip = 0, Vc = 0, Pp = 0;
    for (int k = 1; k <= n; k++)
    {
        double t = (k - 0.5)*dt, Vs = Vpk*Sh(t);
        if (Vs > 0)
        {
            double I = LoadLine(Vs, Zs, dev), V = dev(I);
            W += V*I*dt; Ip = Math.Max(Ip, I); Vc = Math.Max(Vc, V); Pp = Math.Max(Pp, V*I);
        }
    }
    return new[] { Ip, Vc, W, Pp };
}
var a = Surge(2000, 2, Vmov, 0.5e-6, 400);
var b = Surge(100, 2, Vtvs, 0.5e-6, 400);
Console.WriteLine($"MOV  on 2 kV / 2 ohm: peak current {a[0]:F0} A, clamp {a[1]:F0} V (clamp factor {a[1]/325:F2} vs the 325 V peak), energy {a[2]:F1} J, peak power {a[3]/1e3:F0} kW");
Console.WriteLine($"TVS  on 100 V / 2 ohm: peak current {b[0]:F1} A, clamp {b[1]:F1} V ({b[1]/5:F1} times the 5 V), energy {1e3*b[2]:F1} mJ, peak power {b[3]:F0} W");
double Rc = 0.2, U = 0.01, Ts = 125, Ta = 25, Cth = 0.5, Vsup = 12;
double Ih = Math.Sqrt(U*(Ts - Ta)/Rc), Rhot = Vsup*Vsup/(U*(Ts - Ta));
double Ttrip(double I)
{
    double T = Ta, t = 0, dt = 1e-3;
    while (T < Ts && t < 1e4) { T += dt*(I*I*Rc - U*(T - Ta))/Cth; t += dt; }
    return t;
}
Console.WriteLine($"PTC: hold current {Ih:F2} A; trip time {Ttrip(10):F2} s at 10 A, {Ttrip(4):F1} s at 4 A, {Ttrip(2.5):F0} s at 2.5 A; hot resistance at 12 V {Rhot:F0} ohm -> stays tripped at {1e3*Vsup/Rhot:F0} mA and {1e3*Vsup*Vsup/Rhot:F0} mW");
double[] Ig = Logspace(-3, 3, 80);
NewFigure();
Loglog(Ig, Ig.Map(Vmov), Blue, 2, label: "varistor 275 V");
Loglog(Ig, Ig.Map(Vtvs), Orange, 2, label: "TVS 6.8 V");
Loglog(new double[] { 1e-3, 1e3 }, new double[] { 325, 325 }, "#8c8c8c", 1, label: "peak of the mains");
XLabel("current (A)"); YLabel("voltage (V)"); Title("A varistor is a power law, a TVS diode a voltage plus a resistance"); Legend();
ShowFigure();
```

```text
MOV: 430 V at 1 mA, 567 V at 1 A, 682 V at 100 A, 747 V at 1 kA   (the peak of the 230 V mains is 325 V)
TVS: 7.0 V at 1 A, 8.3 V at 10 A, 14.3 V at 50 A
pulse shape: peak at 5.12 us, half value at 21.1 us
MOV  on 2 kV / 2 ohm: peak current 633 A, clamp 734 V (clamp factor 2.26 vs the 325 V peak), energy 6.5 J, peak power 464 kW
TVS  on 100 V / 2 ohm: peak current 43.3 A, clamp 13.3 V (2.7 times the 5 V), energy 10.3 mJ, peak power 576 W
PTC: hold current 2.24 A; trip time 2.56 s at 10 A, 18.7 s at 4 A, 80 s at 2.5 A; hot resistance at 12 V 144 ohm -> stays tripped at 83 mA and 1000 mW
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The varistor leaves the 230 V line alone (it is a leakage under 430 V at 1 mA) and above that its voltage rises slowly with the current: 567 V at 1 A, 682 V at 100 A, 747 V at 1 kA. The 2 kV surge from 2 Ω could push 1000 A; the varistor takes 633 A (the source impedance limits the current, not the device), clamps at **734 V**, 2.3 times the peak of the mains, and absorbs 6.5 J with a peak power of 464 kW for a few microseconds: the energy, not the power, is what the part must be rated for. The TVS diode on the data line is at 7.0 V with 1 A, 14.3 V with 50 A; the 100 V surge from 2 Ω gives 43 A and a clamp of **13.3 V**, 2.7 times the 5 V of the line, with 10 mJ and a peak of 576 W. A clamp at 13 V is no protection for an input that tolerates 7 V: the surge has to be limited upstream by a series resistance or inductance. The resettable fuse holds 2.24 A; at 10 A it trips in 2.6 s (the simple estimate $C_{th}\Delta T/I^2R = 2.5$ s), at 4 A in 19 s, at 2.5 A, only 12 % over its hold current, in 80 s. Once tripped it takes 1 W at 12 V, keeps the circuit at 83 mA (hot resistance 144 Ω), and stays tripped until the power is removed.

## Check

```ndsharp
Check(Abs(Vmov(1e-3) - 430) < 1e-9 && Abs(Vmov(100)/Vmov(1) - Math.Pow(100, 1/al)) < 1e-9 && Abs(Vtvs(10) - 8.3) < 1e-9, "clamping curves");
Check(Abs(tpk*1e6 - 5.12) < 0.01 && Abs(half*1e6 - 21.2) < 0.3, "pulse shape");
Check(a[0] < 2000/2 && Abs(2000*Sh(tpk) - 2*a[0] - Vmov(a[0])) < 5 && a[1] < 800 && a[1] > 700, "MOV load line at the peak");
Check(a[2] > 5 && a[2] < 8 && b[2] > 8e-3 && b[2] < 13e-3, "energies");
Check(b[1] > Vbr && Abs(b[1] - (Vbr + Rd*b[0])) < 1e-9 && b[1]/5 > 2, "TVS clamp is more than twice the line voltage");
Check(Abs(Ih - 2.236) < 0.001 && Abs(Rhot - 144) < 1e-9 && Abs(Ttrip(10)/(Cth*(Ts - Ta)/(100*Rc)) - 1) < 0.1, "PTC");
Check(Ttrip(4) > 5*Ttrip(10) && Ttrip(2.5) > Ttrip(4), "trip time falls with the current");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A surge suppressor is a voltage clamp whose current is set by the source: a varistor follows a power law ($V \propto I^{1/25}$), a TVS diode a breakdown voltage plus a small resistance, and both are rated by the *energy* (joules) or the peak power they absorb in a standard pulse. The varistor takes 633 A and keeps the mains below 734 V with 6.5 J; the TVS takes 43 A and clamps at 13 V with 10 mJ. The clamp factor (2.3 and 2.7 here) is what the protected circuit must withstand, and it decides between the two. The resettable fuse is not a clamp but a thermal switch: it holds below 2.2 A, trips at higher currents in a time that falls as $1/I^2$ and keeps the fault current at a trickle until the supply is removed.

## Limits

- The varistor wears out: every surge lowers its clamping voltage a little, and the leakage rises, so its life is a number of pulses of a given energy. A varistor on the mains needs a thermal fuse for the end of life.
- The TVS diode has a capacitance of tens to hundreds of picofarads: on a fast data line a low-capacitance part, or a diode bridge to the supply, is used.
- The surge is not a source with a constant impedance (a lightning surge has a different shape from the one of a switching transient), and the standard waves (8/20 µs current, 1.2/50 µs voltage) are applied in a combination.
- Layout matters as much as the part: 10 nH of lead inductance with a $dI/dt$ of 100 A/µs adds 1 V; the suppressor goes at the entry point of the line, with short leads, before the filter.
- A PTC has a hold and a trip current that depend on the ambient temperature (it holds less at 60 °C) and its resistance in the cold state is not zero: it drops a voltage in normal operation.
- Gas discharge tubes and spark gaps take much more energy than a varistor, but ignite slower and keep a follow-on current.

## Exercises

1. What voltage does the varistor give at 10 A?
2. A TVS has $V_{BR}$ = 6.8 V and $R_d$ = 0.15 Ω: what current makes the clamp reach 12 V?
3. A PTC has a cold resistance of 0.5 Ω and a heat loss of 0.02 W/K; it switches at 100 °C in a 25 °C ambient. What is its hold current?

### Solutions

1. $430\cdot(10/10^{-3})^{1/25} = 430\cdot10^{4/25} = 430\cdot1.445 = 621$ V.
2. $I = (12 - 6.8)/0.15 = 34.7$ A.
3. $I_h = \sqrt{0.02\cdot75/0.5} = \sqrt{3} = 1.73$ A.
