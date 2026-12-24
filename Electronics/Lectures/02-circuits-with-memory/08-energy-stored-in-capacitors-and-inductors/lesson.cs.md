# 2.8 Energy stored in a capacitor and in an inductor

**Question.** How much energy is in a charged capacitor or in an inductor that carries a current, how long can a capacitor keep a load alive after the supply goes away, why does charging a capacitor through a resistor always waste half the energy whatever the resistor, and how much power does the kick of an inductor deliver to a clamp diode when it is switched thousands of times per second?

**You need:** [lesson 2.1](../01-the-capacitor/lesson.m.md) and [lesson 2.2](../02-the-inductor/lesson.m.md) (the laws of the capacitor and of the inductor) and [lesson 2.3](../03-rc-time-constant/lesson.m.md) (the RC charge). **You get:** the energy of five parts, the hold-up time of a reservoir capacitor, the energy lost in the resistor during a charge computed by integration and compared with $\tfrac12CV^2$, and the power of a clamp at 10 kHz.

## The circuit

A source $V$ charges a capacitor $C$ through a resistor $R$; separately, an inductor $L$ carries a current $I$ and is switched off into a clamp diode.

| Symbol | Meaning | Value |
|---|---|---|
| reservoir | electrolytic capacitor | 1 000 µF at 25 V |
| decoupling | ceramic capacitor | 100 nF at 5 V |
| supercapacitor | | 1 F at 2.7 V |
| inductor | power inductor | 100 µH at 2 A |
| relay coil | | 0.5 H at 40 mA |
| $P$ | load on the reservoir | 1 W, down to 18 V |
| $R$ | charging resistor | 100 Ω and 1 kΩ |
| $f$ | switching of the inductor | 10 kHz |

The values are **chosen for the lesson**.

## Equations

The power into a capacitor is $p = vi = vC\,dv/dt$, so the energy to charge it from 0 to $V$ is

$$E_C = \int_0^V C v\,dv = \tfrac12 C V^2 \tag{1}$$

and for an inductor, with $v = L\,di/dt$,

$$E_L = \tfrac12 L I^2 \tag{2}$$

**Hold-up.** A capacitor that feeds a constant power $P$ from $V_1$ to $V_2$ lasts

$$t = \frac{C\,(V_1^2 - V_2^2)}{2P} \tag{3}$$

**Charge through a resistor.** With $i = (V/R)e^{-t/RC}$ the resistor dissipates $\int_0^\infty i^2R\,dt = \tfrac12CV^2$: the same energy that ends in the capacitor, for every value of $R$. The source delivers $QV = CV^2$.

**Clamp.** Every switch-off of an inductor dumps $\tfrac12LI^2$ into the clamp, so the clamp power is $\tfrac12LI^2 f$.

## Compute

```ndsharp
var names = new[] { "reservoir 1000 uF, 25 V", "ceramic 100 nF, 5 V", "supercap 1 F, 2.7 V" };
var C = new[] { 1000e-6, 100e-9, 1 }; var V = new[] { 25, 5, 2.7 };
for (int k = 0; k < 3; k++)
    Console.WriteLine($"{names[k],-26}  E = {0.5*C[k]*V[k]*V[k]:0.####e+0} J");
Console.WriteLine($"{"inductor 100 uH, 2 A",-26}  E = {0.5*100e-6*4:0.####e+0} J");
Console.WriteLine($"{"relay coil 0.5 H, 40 mA",-26}  E = {0.5*0.5*0.04*0.04:0.####e+0} J");
Console.WriteLine();
double th = 1000e-6*(25*25 - 18*18)/(2*1.0);
Console.WriteLine($"hold-up of 1000 uF from 25 V to 18 V at 1 W: {th*1e3:0.0} ms ({100.0*(25*25 - 18*18)/(25*25):0} % of the energy used)");
Console.WriteLine();
double Vs = 10, Cc = 100e-6;
Console.WriteLine("R (ohm)   tau (ms)   energy in R (mJ)   energy in C (mJ)   from the source (mJ)");
double ER1k = 0;
foreach (var R in new[] { 100.0, 1000 })
{
    var tau = R*Cc;
    var t = Linspace(0, 12*tau, 200001); var dt = t[1] - t[0];
    var i = t.Map(x => Vs/R*Math.Exp(-x/tau));
    var ER = i.Sum(x => x*x*R)*dt - 0.5*(i[0]*i[0]*R + i[^1]*i[^1]*R)*dt;
    Console.WriteLine($"{R,-8:0.##}  {tau*1e3,-9:0.0}  {ER*1e3,-17:0.0000}  {0.5*Cc*Vs*Vs*1e3,-17:0.0000}  {Cc*Vs*Vs*1e3:0.0000}");
    ER1k = ER;
}
Console.WriteLine();
Console.WriteLine($"clamp: 1/2 L I^2 f = {0.5*100e-6*4*10e3:0.00} W for 100 uH, 2 A, 10 kHz");
double tau1 = 1000*Cc;
var tt = Linspace(0, 5*tau1, 400);
NewFigure();
Plot(tt.Map(x => x*1e3), tt.Map(x => 0.5*Cc*Math.Pow(Vs*(1 - Math.Exp(-x/tau1)), 2)*1e3), "#2a78d6", 2, label: "in C");
Plot(tt.Map(x => x*1e3), tt.Map(x => 0.5*Cc*Vs*Vs*(1 - Math.Exp(-2*x/tau1))*1e3), "#eb6834", 2, label: "lost in R");
XLabel("time (ms)"); YLabel("energy (mJ)");
Title("Charging 100 uF to 10 V: energy in C (blue) and lost in R (orange)");
ShowFigure();
```

```text
reservoir 1000 uF, 25 V     E = 3.125e-1 J
ceramic 100 nF, 5 V         E = 1.25e-6 J
supercap 1 F, 2.7 V         E = 3.645e+0 J
inductor 100 uH, 2 A        E = 2e-4 J
relay coil 0.5 H, 40 mA     E = 4e-4 J

hold-up of 1000 uF from 25 V to 18 V at 1 W: 150.5 ms (48 % of the energy used)

R (ohm)   tau (ms)   energy in R (mJ)   energy in C (mJ)   from the source (mJ)
100       10.0       5.0000             5.0000             10.0000
1000      100.0      5.0000             5.0000             10.0000

clamp: 1/2 L I^2 f = 2.00 W for 100 uH, 2 A, 10 kHz
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The reservoir of 1 000 µF at 25 V holds **0.3125 J**, the ceramic of 100 nF at 5 V only 1.25 µJ, the supercapacitor of 1 F at 2.7 V 3.645 J (ten times the reservoir at a tenth of the voltage). The inductor of 100 µH at 2 A stores 0.2 mJ and the relay coil 0.4 mJ. The reservoir keeps a load of 1 W alive for **150.5 ms** while it falls from 25 V to 18 V, using 48 % of its energy. Charging 100 µF to 10 V wastes **5.0000 mJ** in the resistor, with 100 Ω (τ = 10 ms) as with 1 kΩ (τ = 100 ms): the source delivers 10 mJ, half ends in the capacitor. An inductor of 100 µH at 2 A switched at 10 kHz puts **2.00 W** into its clamp.

## Check

```ndsharp
Check(Abs(0.5*1000e-6*625 - 0.3125) < 1e-9 && Abs(0.5*1*2.7*2.7 - 3.645) < 1e-9, "energy in C");
Check(Abs(0.5*100e-6*4 - 2e-4) < 1e-12, "energy in L");
Check(Abs(th - 0.1505) < 1e-6, "hold-up");
Check(Abs(ER1k - 0.5*Cc*Vs*Vs) < 1e-6, "half the energy in R");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A capacitor stores energy in the electric field, $\tfrac12CV^2$, and an inductor in the magnetic field, $\tfrac12LI^2$; the square makes the voltage of a capacitor much more important than its capacitance, which is why a reservoir is charged to the highest voltage it can take and why the last volts of a hold-up are worth little. Charging a capacitor from a fixed voltage through a resistor *always* loses half of the delivered energy, whatever the resistor, because a smaller resistor gives a larger current for a shorter time; the loss is avoided only by charging with a current source or an inductor (a switching converter, part 15). The energy of an inductor must go somewhere when it is switched off: into a clamp it becomes heat, $\tfrac12LI^2f$, which is a power to size.

## Limits

- The capacitor is ideal: the equivalent series resistance and the leakage (lesson 22.10) add loss and self-discharge, and the capacitance of a ceramic falls with the voltage.
- The supercapacitor has a series resistance of tens of milliohms and its rated voltage must not be exceeded; cells in series need balancing.
- The inductor energy assumes a constant inductance; a core that saturates (lesson 20.1) stores less and the current rises steeply.
- The hold-up assumes a constant power down to 18 V; a regulator below its dropout no longer draws constant power.
- Charging through a diode bridge from the mains (lesson 5.4) is not a charge through a resistor: the loss is in the diodes and the transformer.

## Exercises

1. How much energy is in a 4 700 µF capacitor at 35 V?
2. What capacitance holds a 5 W load up for 20 ms while it falls from 48 V to 36 V?
3. A relay coil of 0.5 H at 40 mA switches 10 times a second: what is the clamp power?

### Solutions

1. $\tfrac12\cdot4700\times10^{-6}\cdot35^2 = 2.88$ J.
2. $C = 2Pt/(V_1^2 - V_2^2) = 2\cdot5\cdot0.02/(2304 - 1296) = 198\ \mu$F (take 220 µF).
3. $0.4\,\mathrm{mJ}\cdot10 = 4$ mW.
