# 19.4 Coupling between circuits

**Question.** Two traces run side by side. One carries a 1 V edge, the other is quiet and belongs to a different circuit. How much of the edge appears on the quiet one, through the capacitance and through the mutual inductance between them, and what do twisting and shielding change?

**You need:** [chapter 19.1](../01-when-a-wire-is-a-line/lesson.m.md) and [chapter 3.3](../../03-complex-numbers-and-alternating-current/03-impedance/lesson.m.md). **You get:** the two coupling mechanisms as transfer functions and as pulses in time, the resistance at which one overtakes the other, and the effect of twisting the pair and of a shield.

## The circuit

An *aggressor* net carries a 1 V edge into 50 Ω, so a current of 20 mA. The *victim* is a second net with a driver and a receiver of equal resistance $R_v$; the noise is read at the receiver. Both couplings are taken as lumped and placed at the receiver end. The mutual inductance $M$ links the two loops and is not drawn.

| Symbol | Meaning | Value |
|---|---|---|
| $V_a$, $Z_a$ | aggressor swing and its resistance | 1 V, 50 Ω |
| $t_r$ | rise time of the edge | 1 ns |
| $C_m$ | capacitance between the nets | 2 pF |
| $M$ | mutual inductance between the loops | 20 nH |
| $C_v$ | capacitance of the victim to ground | 10 pF |
| $R_v$ | resistance of the victim's driver and of its receiver | 50 Ω, or 1 kΩ |
| $R_n$ | resistance the noise current sees, $R_v/2$ | 25 Ω, or 500 Ω |

The coupling values are **chosen for the lesson**, of the size of two traces some millimetres apart; they are not measured on a board.

```ndsharp
Schematic("The aggressor (top), the victim (bottom) and the coupling capacitance",
    "terminal 0,11 @left V_a",
    "resistor 0,11 2,11 Z_a",
    "wire 2,11 8,11",
    "dot 5,11",
    "resistor 8,11 8,8 Z_a",
    "ground 8,8",
    "capacitor 5,11 5,5 C_m",
    "dot 5,5",
    "wire 2,5 8,5",
    "capacitor 3,5 3,2 C_v",
    "ground 3,2",
    "resistor 8,5 8,2 R_n",
    "ground 8,2");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Capacitive coupling.** The aggressor injects the current $C_m\,dV_a/dt$ into the victim node, which has the resistance $R_n$ and the capacitance $C_m + C_v$ to ground. The transfer function from $V_a$ to the noise is a high-pass:

$$H_C(j\omega) = \frac{j\omega C_m R_n}{1 + j\omega R_n (C_m + C_v)} \tag{1}$$

At low frequency $|H_C| = \omega C_m R_n$: it grows with frequency and with the victim's resistance. For a ramp of height $V_a$ and rise time $t_r$ the noise peaks at the end of the ramp, with $\tau = R_n(C_m + C_v)$:

$$V_{C,pk} = R_n C_m\,\frac{V_a}{t_r}\left(1 - e^{-t_r/\tau}\right) \tag{2}$$

**Inductive coupling.** The aggressor current $I_a = V_a/Z_a$ in a loop linked with the victim loop induces a voltage $M\,dI_a/dt$ in series with it. Half of it (the divider $R_v/2R_v$) reaches the receiver:

$$H_L(j\omega) = \frac{j\omega M}{2 Z_a}, \qquad V_{L,pk} = \frac{M}{2}\,\frac{V_a/Z_a}{t_r} \tag{3}$$

It does *not* depend on $R_v$. The ratio at low frequency is

$$\frac{|H_C|}{|H_L|} = \frac{C_m Z_a R_v}{M} \tag{4}$$

so the **capacitive** coupling dominates above $R_v = M/(C_m Z_a)$ and the **inductive** one below: high-impedance circuits pick up the field of the voltage, low-impedance circuits that of the current.

## Compute

The transfer functions from 1 MHz to 1 GHz for $R_v = 50$ Ω and 1 kΩ, then the two pulses in time for $R_v = 1$ kΩ: the capacitive one from a direct simulation of the victim node, the inductive one from (3). The simulation steps the node equation $(C_m + C_v)\,dv/dt = C_m\,dV_a/dt - v/R_n$ with 2 ps steps.

```ndsharp
using System.Numerics;
double Va = 1, Za = 50, tr = 1e-9, Cm = 2e-12, M = 20e-9, Cv = 10e-12;
double CapPeak(double Rv, double cm) { double Rn = Rv/2; return Rn*cm*(Va/tr)*(1 - Math.Exp(-tr/(Rn*(cm + Cv)))); }
(double[] t, double[] v) CapSim(double Rv, double tend)
{
    double Rn = Rv/2, dt = 2e-12;
    int n = (int)(tend/dt);
    var t = new double[n]; var v = new double[n];
    for (int k = 0; k < n - 1; k++)
    {
        t[k] = k*dt;
        double dva = t[k] < tr ? Va/tr : 0.0;
        v[k+1] = v[k] + dt*(Cm*dva - v[k]/Rn)/(Cm + Cv);
    }
    t[n-1] = (n-1)*dt;
    return (t, v);
}
double HcAbs(double w, double Rv) { double Rn = Rv/2; return (Complex.ImaginaryOne*w*Cm*Rn/(1 + Complex.ImaginaryOne*w*Rn*(Cm + Cv))).Magnitude; }
double[] f = Logspace(6, 9, 300);
double[] HL = f.Map(x => 2*Math.PI*x*M/(2*Za));
double[] HC50 = f.Map(x => HcAbs(2*Math.PI*x, 50));
double[] HC1k = f.Map(x => HcAbs(2*Math.PI*x, 1000));
double w0 = 2*Math.PI*f[0];
double r200 = HcAbs(w0, 200)/HL[0];
Console.WriteLine($"ratio |Hc|/|Hl| at 1 MHz: Rv = 50: {HC50[0]/HL[0]:F3}, Rv = 1 k: {HC1k[0]/HL[0]:F3}, Rv = 200: {r200:F3} (formula (4): {Cm*Za*50/M:F3}, {Cm*Za*1000/M:F3}, {Cm*Za*200/M:F3})");
NewFigure();
Loglog(f.Map(x => x/1e6), HC1k, Blue, 2, label: "capacitive, Rv = 1 k");
Loglog(f.Map(x => x/1e6), HC50, Blue, 1.5, "--", label: "capacitive, Rv = 50");
Loglog(f.Map(x => x/1e6), HL, Orange, 2, label: "inductive (any Rv)");
XLabel("frequency (MHz)"); YLabel("noise / aggressor"); Title("Capacitive pickup rises with the victim resistance, inductive does not"); Legend();
ShowFigure();
var (t1, v1) = CapSim(1000, 30e-9);
var (t2, v2) = CapSim(50, 30e-9);
Console.WriteLine($"capacitive peak: Rv = 1 k: simulated {v1.Max():F4}, formula (2) {CapPeak(1000, Cm):F4}; Rv = 50: simulated {v2.Max():F4}, formula {CapPeak(50, Cm):F4}; inductive (3): {M/2*(Va/Za)/tr:F4}");
NewFigure();
Plot(t1.Map(x => x*1e9), v1, Blue, 2, label: "capacitive");
Plot(t1.Map(x => x*1e9), t1.Map(x => x < tr ? M/2*(Va/Za)/tr : 0.0), Orange, 2, label: "inductive");
XLabel("time (ns)"); YLabel("noise at the receiver (V)"); Title("Rv = 1 k: a long capacitive tail, a short inductive pulse"); Legend();
ShowFigure();
```

```text
ratio |Hc|/|Hl| at 1 MHz: Rv = 50: 0.250, Rv = 1 k: 4.996, Rv = 200: 1.000 (formula (4): 0.250, 5.000, 1.000)
```

![Figure 2](lesson.cs_images/cell-004-1.png)

```text
capacitive peak: Rv = 1 k: simulated 0.1535, formula (2) 0.1535; Rv = 50: simulated 0.0482, formula 0.0482; inductive (3): 0.2000
```

![Figure 3](lesson.cs_images/cell-004-2.png)

At low frequency the capacitive transfer is 5 times the inductive one for $R_v = 1$ kΩ, a quarter of it for 50 Ω, and equal at 200 Ω, as (4) says. Above the corner $1/(2\pi R_n (C_m + C_v))$ (26.5 MHz for 1 kΩ) the capacitive curve flattens at $C_m/(C_m + C_v) = 1/6$; the inductive one keeps rising with the frequency. In time, the 1 kΩ victim receives a capacitive pulse of 0.15 V that decays with $\tau = 6$ ns and an inductive one of 0.20 V that lasts as long as the edge.

### Twisting and shielding

Twisting the pair makes the loop areas alternate and the induced voltages cancel; a shield around the victim intercepts the electric field. How much each helps depends on the construction. The two factors below are **chosen for the lesson** and are not measured: $M$ divided by 20 by the twist, $C_m$ divided by 100 by the shield. The worst case adds the two peaks, taking them with the same sign.

```ndsharp
string[] cases = { "bare", "twisted", "shielded", "both" };
double[] fm = { 1, 1.0/20, 1, 1.0/20 }, fc = { 1, 1, 1.0/100, 1.0/100 };
var w50 = new double[4]; var w1k = new double[4];
foreach (double Rv in new[] { 50.0, 1000.0 })
    for (int j = 0; j < 4; j++)
    {
        double pk = CapPeak(Rv, Cm*fc[j]) + M*fm[j]/2*(Va/Za)/tr;
        if (Rv == 50) w50[j] = pk; else w1k[j] = pk;
        Console.WriteLine($"Rv = {Rv,4:F0}, {cases[j],-8}: worst-case noise {pk:F4} V");
    }
```

```text
Rv =   50, bare    : worst-case noise 0.2482 V
Rv =   50, twisted : worst-case noise 0.0582 V
Rv =   50, shielded: worst-case noise 0.2005 V
Rv =   50, both    : worst-case noise 0.0105 V
Rv = 1000, bare    : worst-case noise 0.3535 V
Rv = 1000, twisted : worst-case noise 0.1635 V
Rv = 1000, shielded: worst-case noise 0.2018 V
Rv = 1000, both    : worst-case noise 0.0118 V
```

The twist is worth the most where the inductive pulse dominates (50 Ω); the shield where the capacitive one does (1 kΩ). Only with **both** is the noise small in both cases. Fixing the wrong one does little: the twisted pair on the 1 kΩ victim improves it by 2 times, the shield on the 50 Ω one by 1.2 times.

## Check

```ndsharp
Check(Abs(HC50[0]/HL[0]/(Cm*Za*50/M) - 1) < 0.01 && Abs(HC1k[0]/HL[0]/(Cm*Za*1000/M) - 1) < 0.01, "(4) at 1 MHz");
Check(Abs(r200 - 1) < 0.01, "crossover at M/(Cm Za) = 200 ohm");
Check(Abs(v1.Max()/CapPeak(1000, Cm) - 1) < 0.015 && Abs(v2.Max()/CapPeak(50, Cm) - 1) < 0.015, "(2)");
Check(Abs(M/2*(Va/Za)/tr - 0.2) < 1e-12, "(3)");
Check(w50[0]/w50[3] > 5 && w1k[0]/w1k[3] > 25, "both measures give the largest reduction");
Check(w1k[0]/w1k[1] < 2.5 && w50[0]/w50[2] < 1.3, "the wrong measure helps little");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A 1 V, 1 ns edge couples a pulse on a neighbouring net by two paths. The capacitive pulse, $R_n C_m V_a/t_r$ up to the divider $C_m/(C_m + C_v)$, grows with the resistance of the victim; the inductive pulse, $M\,dI_a/dt$ halved by the divider, does not depend on it. They are equal for $R_v = M/(C_m Z_a) = 200$ Ω: below it use twisting (cuts $M$), above it shielding (cuts $C_m$), and use both when in doubt.

## Limits

- Both couplings are lumped at the receiver end. On a real line the coupling is distributed and adds *near-end* and *far-end* crosstalk (a pulse at the source end of the victim that lasts $2T$, and one at the far end that lasts $t_r$); the lumped result is valid for $T \ll t_r$ (chapter 19.1).
- The victim loop inductance is neglected: this requires $L_{loop}/(2R_v) \ll t_r$, which fails for 50 Ω and a loop of 100 nH ($2$ ns).
- The signs of the two pulses depend on the geometry; adding the peaks is the worst case, not the expected one.
- The twist and shield factors are declared. A shield grounded at one end stops the electric field but not the magnetic one; the effect on $M$ of a shield grounded at both ends is not considered.

## Exercises

1. What is the inductive pulse for a 3.3 V edge into 50 Ω of 0.5 ns, with $M = 10$ nH, on a victim with $R_v = 50$ Ω?
2. Which resistance equalises the two couplings if $C_m$ is halved?
3. Why does doubling $C_v$ (the victim's capacitance to ground) reduce the capacitive pulse, and the inductive one not?

### Solutions

1. $I_a = 3.3/50 = 66$ mA; $V_{L,pk} = (M/2)(I_a/t_r) = 5\text{ nH}\cdot 66\text{ mA}/0.5\text{ ns} = 0.66$ V.
2. $R_v = M/(C_m Z_a)$ is inversely proportional to $C_m$: it doubles, to 400 Ω.
3. The capacitive current is divided between $C_m$ and $C_v$: the larger $C_v$, the smaller the voltage for the same charge ($C_m/(C_m + C_v)$ in (1)); the induced voltage in series with the loop does not involve any capacitor.
