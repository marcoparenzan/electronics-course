# 22.4 Grounds and returns

**Question.** A 2 A power stage, a 0.5 A motor driver and a sensor of 10 mA with 100 mV full scale share one return conductor of 10 mΩ per section. How much does the sensor see of the other two? Why is a "ground" never at zero volt, and how does a second connection to ground, through the shield of a cable, bring a hum of 50 Hz in the signal?

**You need:** [chapter 22.2](../02-wires-gauge-resistance-and-ampacity/lesson.m.md), [chapter 19.4](../../19-lines-coupling-and-decoupling/04-coupling-between-circuits/lesson.m.md) and [chapter 19.5](../../19-lines-coupling-and-decoupling/05-decoupling-and-ground-bounce/lesson.m.md). **You get:** the potential of every point of a return conductor shared by several loads (common-impedance coupling), the star connection that removes it, the current of a ground loop and the hum it makes, the rejection of a differential input and of an isolator, and the magnetic pickup $2\pi f B A$ of a loop and what twisting does to it.

## The circuit

A supply with three loads whose currents return in one conductor; and, separately, two instruments tied to the mains ground whose cable shield closes a loop.

| Symbol | Meaning | Value |
|---|---|---|
| $I_1, I_2, I_3$ | power stage, motor driver, sensor | 2 A, 0.5 A, 10 mA |
| $R$ | resistance of each section of the return | 10 mΩ |
| $V_g$ | difference of potential between the two mains grounds | 50 mV at 50 Hz |
| $R_s$, $R_e$ | shield of the cable, earth path of the loop | 0.1 Ω, 0.4 Ω |
| CMRR | differential input | 80 dB |
| $B$, $A$ | field of a mains wire at 50 Hz, area of the loop | 1 µT, 0.05 m² |
| twists | half-twists of a pair, 0.5 m long | 20 |

The sections, the voltage between grounds, the field and the number of twists are **chosen for the lesson** (a bench with long leads); they are of the order of real ones and vary much from one place to another.

```ndsharp
Schematic("The return is shared: every load sees the drop of the others",
    "vsource 0,3 0,7 V",
    "wire 0,7 9,7",
    "resistor 3,7 3,3 power",
    "resistor 6,7 6,3 motor",
    "resistor 9,7 9,3 sensor",
    "resistor 0,3 3,3 R1",
    "resistor 3,3 6,3 R2",
    "resistor 6,3 9,3 R3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Shared return (daisy chain).** If section $k$ is the $k$-th from the supply and the loads sit at its ends, the section $k$ carries the sum of the currents of all the loads beyond it, and the potential of the node $k$ above the supply ground is

$$V_k = R\sum_{m=1}^{k}\ \sum_{j\ge m} I_j \tag{1}$$

The loads at the far end see the largest shift, and the shift contains the **currents of the others**.

**Star.** If every load has its own return to a single point (the supply), the potential of a load is only its own current by its own conductor:

$$V_k = R\,I_k \tag{2}$$

**Ground loop.** A cable whose shield is tied to ground at both ends closes a loop with the earth. A difference of potential $V_g$ between the two grounds drives

$$I_{loop} = \frac{V_g}{R_s + R_e},\qquad V_{hum} = I_{loop}R_s \tag{3}$$

in the shield; if the shield is also the signal return, that voltage is added to the signal. A differential input divides it by the CMRR; an isolator (transformer or optocoupler) opens the loop.

**Magnetic pickup.** A loop of area $A$ in a field $B$ of frequency $f$ has an electromotive force

$$\mathcal{E} = 2\pi f\,B\,A \tag{4}$$

Twisting the pair cancels the flux of adjacent half-twists: the residual is that of **one** half-twist, $1/N$ of the area.

## Compute

The potential of the sensor in the three arrangements; the hum from the loop; the pickup of the loop.

```ndsharp
double R = 0.01;
double[] Daisy(double[] I)
{
    int n = I.Length; var V = new double[n]; double seg = 0, v = 0;
    var s = new double[n];
    for (int m = n - 1; m >= 0; m--) { seg += I[m]; s[m] = seg; }
    for (int m = 0; m < n; m++) { v += R*s[m]; V[m] = v; }
    return V;
}
double[] Ilast = { 2, 0.5, 0.01 }, Ifirst = { 0.01, 0.5, 2 };
double[] Vlast = Daisy(Ilast), Vfirst = Daisy(Ifirst), Vstar = Ilast.Map(x => R*x);
Console.WriteLine($"sensor last in the chain: nodes {1e3*Vlast[0]:F1} {1e3*Vlast[1]:F1} {1e3*Vlast[2]:F1} mV -> sensor sees {1e3*Vlast[2]:F1} mV ({100*Vlast[2]/0.1:F0} % of 100 mV)");
Console.WriteLine($"sensor first in the chain: sensor sees {1e3*Vfirst[0]:F1} mV ({100*Vfirst[0]/0.1:F0} %)");
Console.WriteLine($"star: nodes {1e3*Vstar[0]:F1} {1e3*Vstar[1]:F1} {1e3*Vstar[2]:F2} mV -> sensor sees {1e3*Vstar[2]:F2} mV ({100*Vstar[2]/0.1:F1} %)");
double Vg = 0.05, Rs = 0.1, Re = 0.4, cmrr = 1e4;
double Iloop = Vg/(Rs + Re), Vhum = Iloop*Rs;
Console.WriteLine($"ground loop: {1e3*Iloop:F0} mA in the shield; hum {1e3*Vhum:F1} mV on the signal ({100*Vhum/0.1:F0} % of full scale); with a differential input {1e6*Vhum/cmrr:F2} uV; with an isolator 0");
double B = 1e-6, A = 0.05, N = 20;
double Emf(double f, double a) => 2*Math.PI*f*B*a;
Console.WriteLine($"pickup at 50 Hz: untwisted {1e6*Emf(50, A):F2} uV, twisted {1e6*Emf(50, A/N):F3} uV; at 1 kHz: untwisted {1e6*Emf(1000, A):F0} uV, twisted {1e6*Emf(1000, A/N):F1} uV");
double[] Ar = Logspace(-4, 0, 50);
NewFigure();
Loglog(Ar, Ar.Map(a => 1e6*Emf(1000, a)), Orange, 2, label: "1 kHz");
Loglog(Ar, Ar.Map(a => 1e6*Emf(50, a)), Blue, 2, label: "50 Hz");
Loglog(Ar, Ar.Map(a => 1e6*Emf(50, a/N)), "#8c8c8c", 1.5, label: "50 Hz, twisted");
XLabel("area of the loop (m^2)"); YLabel("voltage picked up (uV)"); Title("A loop picks up as much as its area: small loops, twisted pairs"); Legend();
ShowFigure();
```

```text
sensor last in the chain: nodes 25.1 30.2 30.3 mV -> sensor sees 30.3 mV (30 % of 100 mV)
sensor first in the chain: sensor sees 25.1 mV (25 %)
star: nodes 20.0 5.0 0.10 mV -> sensor sees 0.10 mV (0.1 %)
ground loop: 100 mA in the shield; hum 10.0 mV on the signal (10 % of full scale); with a differential input 1.00 uV; with an isolator 0
pickup at 50 Hz: untwisted 15.71 uV, twisted 0.785 uV; at 1 kHz: untwisted 314 uV, twisted 15.7 uV
```

![Figure 2](lesson.cs_images/cell-004-1.png)

With the sensor at the end of the chain the three loads share the return and the sensor finds itself 30.3 mV above the supply ground, 30 % of its full scale, almost all of it caused by the two other loads (the sensor alone would give 0.1 mV). Put first in the chain it still sees 25.1 mV, because the first section carries everyone's current. With the star, each return carries its own current only and the sensor sees 0.1 mV, 0.1 %, 300 times less. The ground loop of 100 mA in the shield puts 10 mV (10 % of full scale) on a signal that uses the shield as return; a differential input with 80 dB of rejection cuts it to 1 µV, an isolator to zero. The loop of 0.05 m² picks up 15.7 µV from 1 µT at 50 Hz, 314 µV at 1 kHz; the twisted pair, with 20 half-twists, one twentieth of that.

## Check

```ndsharp
Check(Abs(1e3*Vlast[2] - 30.3) < 0.05 && Abs(1e3*Vfirst[0] - 25.1) < 0.05 && Abs(1e3*Vstar[2] - 0.1) < 1e-6, "potentials");
Check(Vstar[2] < Vlast[2]/250 && Vfirst[0] < Vlast[2], "star is much better, first better than last");
Check(Abs(Iloop - 0.1) < 1e-12 && Abs(Vhum - 0.01) < 1e-12, "ground loop");
Check(Abs(1e6*Emf(50, A) - 15.708) < 0.01 && Abs(Emf(1000, A)/Emf(50, A) - 20) < 1e-9 && Abs(Emf(50, A/N)*N/Emf(50, A) - 1) < 1e-12, "pickup");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A return conductor has a resistance, so its points are at different potentials, and each load sees the current of the others multiplied by the resistance they share: with the sensor last in a chain, 30 % of its full scale comes from the other loads. The cure is geometry, not copper: a star where each load has its own return to one point, power returns away from the signal returns. A second ground connection (a shield tied at both ends) closes a loop in which the difference of potential between two grounds drives a current, and if that current flows in the signal return it becomes hum: 10 mV here. Break the loop (isolation), keep it out of the signal (differential input), or tie the shield at one end. And a loop of any kind picks up the magnetic field in proportion to its area and frequency: keep the area small, twist the pair.

## Limits

- The resistance of the return is taken as pure and constant; above a few kHz the inductance of the section (chapter 19.5) dominates and the shift is $L\,dI/dt$, which a star helps against as well.
- A ground plane (a solid copper layer) has so little resistance and inductance that the star is not needed; it is the usual cure on a printed circuit, and the return of a high frequency current follows the path just under its signal.
- The voltage between two mains grounds depends on the building and on the loads on the circuits; 50 mV is a value chosen for the lesson.
- The magnetic pickup is only one of the ways a loop couples: the electric field (capacitive coupling, chapter 19.4) needs a shield, which is not the same as the twist.
- Safety earthing of the mains is a different function: it must never be removed to cure a hum.

## Exercises

1. Three loads of 1 A, 1 A and 1 A hang at the ends of three sections of 10 mΩ in a chain. Which node is highest, and by how much? And in a star?
2. A ground loop has $V_g = 20$ mV and a total resistance of 0.25 Ω. What is the current, and what voltage is added to a signal whose return has 0.05 Ω?
3. A loop of 0.2 m² is in a field of 5 µT at 50 Hz. What emf, and how much with a twisted pair of 10 half-twists?

### Solutions

1. Sections carry 3 A, 2 A, 1 A: the nodes are 30, 50, 60 mV, the last the highest. In the star every load sees $1\ \mathrm A\cdot 10\ \mathrm{m\Omega} = 10$ mV.
2. $I = 20/250 = 80$ mA; added voltage $0.08\cdot0.05 = 4$ mV.
3. $\mathcal E = 2\pi\cdot50\cdot5\cdot10^{-6}\cdot0.2 = 314$ µV; with 10 half-twists, 31.4 µV.
