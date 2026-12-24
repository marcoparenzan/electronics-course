# 23.7 Inrush current and how to limit it

**Question.** A mains supply with a rectifier and a large reservoir capacitor looks like a short circuit for the first milliseconds: the empty capacitor takes whatever current the line can give. How large is that peak, what does it do to the fuse and the switch, and what does a series NTC thermistor change: the peak, the charge time, the energy it must absorb, and its loss in normal running?

**You need:** [lesson 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) (the RC time constant), [lesson 5.4](../../05-diodes/04-rectifiers/lesson.m.md) (rectifiers) and [lesson 22.8](../../22-components-and-wiring/08-fuses-and-breakers/lesson.m.md) (fuses and $I^2t$). **You get:** the inrush peak, its time constant and its $I^2t$ with and without an NTC, the energy the series resistance absorbs, and the running loss of the NTC when hot.

## The circuit

The mains, 230 V rms, feeds a bridge rectifier and a 470 µF reservoir capacitor. The worst moment to switch on is the peak of the sine, 325 V. The only things limiting the current are the resistance of the line and wiring, the diodes and the capacitor's ESR, together 0.5 Ω; an NTC thermistor in series adds 10 Ω when cold and falls to 0.5 Ω when warmed by the running current.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{pk}$ | mains peak | 325 V |
| $C$ | reservoir capacitor | 470 µF |
| $R_s$ | line, wiring, diodes, ESR | 0.5 Ω |
| NTC | cold, hot | 10 Ω, 0.5 Ω |
| load | running current (rms, in the NTC) | 1 A |
| fuse | $I^2t$ melting value | 20 A²s |

The values are **chosen for the lesson**.

## Equations

Switched on at the peak, the capacitor charges from the source through the series resistance $R$ as if from a DC step (the sine hardly moves in the first millisecond):

$$i(t) = \frac{V_{pk}}{R}\,e^{-t/RC}, \qquad \tau = RC \tag{1}$$

The fuse sees the integral of the square of the current:

$$I^2t = \int_0^\infty i^2\,dt = \frac{V_{pk}^2}{R^2}\cdot\frac{RC}{2} = \frac{V_{pk}^2 C}{2R} \tag{2}$$

Whatever $R$ is, the energy it absorbs while charging the capacitor equals the energy stored:

$$E_R = \tfrac{1}{2} C V_{pk}^2 \tag{3}$$

so a larger resistance lowers the peak and the $I^2t$, but not the energy: the NTC must be rated to absorb it. When hot it loses $R_{hot} I^2$ for as long as the supply runs.

## Compute

```ndsharp
double Vpk = 325, C = 470e-6, Rs = 0.5, Rc = 10, Rh = 0.5, Irun = 1, fuse = 20;
Console.WriteLine("series R           peak (A)  tau (ms)  I2t (A2s)  fuse (20 A2s)");
foreach (var (name, R) in new[] { ("wiring only", Rs), ("with cold NTC", Rs + Rc) })
{
    var i2t = Vpk*Vpk*C/(2*R);
    Console.WriteLine($"{name,-17}  {Vpk/R,-8:0.0}  {R*C*1e3,-8:0.00}  {i2t,-9:0.00}  {(i2t > fuse ? "melts" : "holds")}");
}
Console.WriteLine($"energy absorbed by the series resistance: {0.5*C*Vpk*Vpk:0.0} J (the stored energy, whatever R)");
Console.WriteLine($"NTC running loss at {Irun:0.##} A: {Rh*Irun*Irun:0.00} W; with a bypass relay: 0 W");
var t = Linspace(0, 30e-3, 600);
NewFigure();
Semilogy(t.Map(x => x*1e3), t.Map(x => Vpk/Rs*Math.Exp(-x/(Rs*C))), "#8c8c8c", 2, label: "wiring only");
Semilogy(t.Map(x => x*1e3), t.Map(x => Vpk/(Rs + Rc)*Math.Exp(-x/((Rs + Rc)*C))), "#2a78d6", 2, label: "with NTC");
XLabel("time (ms)"); YLabel("current (A)");
Title("Inrush current: wiring only (gray), with a 10 ohm NTC (blue)");
ShowFigure();
```

```text
series R           peak (A)  tau (ms)  I2t (A2s)  fuse (20 A2s)
wiring only        650.0     0.24      49.64      melts
with cold NTC      31.0      4.94      2.36       holds
energy absorbed by the series resistance: 24.8 J (the stored energy, whatever R)
NTC running loss at 1 A: 0.50 W; with a bypass relay: 0 W
```

![Figure 1](lesson.cs_images/cell-002-1.png)

With nothing but 0.5 Ω of wiring, switching on at the peak pushes **650 A** into the capacitor, with a time constant of 0.23 ms and an $I^2t$ of **49.6 A²s**, enough to melt a fuse rated at 20 A²s. A 10 Ω NTC brings the peak down to **31 A**, spreads the charge over a time constant of 4.9 ms and cuts the $I^2t$ to 2.36 A²s, which the fuse survives. Whatever the resistance, it absorbs **24.8 J** while the capacitor charges, the energy the capacitor stores. Once hot, the NTC costs 0.5 W at 1 A for as long as the supply runs.

## Check

```ndsharp
{
    Check(Abs(Vpk/0.5 - 650) < 1e-9 && Abs(Vpk/10.5 - 30.95) < 0.01, "peaks");
    Check(Abs(Vpk*Vpk*C/1 - 49.64) < 0.01 && Abs(Vpk*Vpk*C/21 - 2.364) < 0.001, "I2t");
    double dt = 1e-6, E = 0;
    for (int k = 0; k <= 100000; k++) { var i = Vpk/10.5*Math.Exp(-k*dt/(10.5*C)); E += i*i*10.5*dt; }
    Check(Abs(E - 0.5*C*Vpk*Vpk) < 0.05, "energy in the resistor equals the stored energy");
    Console.WriteLine("all checks passed");
}
```

```text
all checks passed
```

### Answer

An empty reservoir capacitor is a short circuit, and switched on at the peak of the mains it draws a current limited only by a fraction of an ohm: hundreds of amperes for a fraction of a millisecond. The peak stresses the bridge diodes, welds switch and relay contacts and can blow the fuse, whose melting depends on $I^2t$. A series NTC thermistor is the cheapest limit: cold it is a few ohms, which cuts the peak twentyfold and the $I^2t$ by the same factor; warmed by the running current it falls to a fraction of an ohm. It cannot avoid absorbing the capacitor's stored energy, so it is chosen by its energy rating, not its resistance alone. Its weaknesses are the loss in running and the hot restart: switched off and on again while still hot, it limits nothing. Larger supplies short the NTC (or a plain resistor) with a relay once the capacitor is charged, or charge the capacitor actively.

## Limits

- The charge is computed as from a DC step at the mains peak; switching at a lower point of the sine gives less, at the zero crossing almost none.
- The source is a resistance; the inductance of the line slows the rise and lowers the very first peak.
- The NTC is a fixed 10 Ω during the charge; it actually starts to warm during it.
- The fuse $I^2t$ is a single number; real fuses have a time-current curve and age with repeated surges.
- A transformer at switch-on has its own inrush (lesson 20.6), often larger than the capacitor's.

## Exercises

1. What cold resistance keeps the peak below 20 A?
2. What is then the $I^2t$?
3. With 940 µF instead of 470 µF and the 10 Ω NTC, what are the energy, the $I^2t$ and the time constant?

### Solutions

1. $325/20 - 0.5 = 15.75$ Ω.
2. $325^2\cdot470\,\mathrm{\mu F}/(2\cdot16.25) = 1.53$ A²s.
3. 49.6 J, 4.73 A²s, 9.9 ms.
