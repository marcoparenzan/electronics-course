# 2.1 The capacitor

**Question.** The flash of a camera has a capacitor of 1000 µF charged to 300 V. How much energy does it hold, how long does a 10 mA charger need, and what power comes out if it empties in 1 ms?

**You need:** [chapter 1.1](../../01-circuits-constant-in-time/01-charge-current-voltage-power/lesson.m.md) (charge, current, power). **You get:** the first component with a memory, and the derivative and the integral as they are used in electronics.

## The circuit

| Symbol | Meaning | Unit |
|---|---|---|
| $q$ | charge stored on one plate | C |
| $v$ | voltage between the plates | V |
| $i$ | current into the + plate | A |
| $C$ | capacitance | farad, F = C/V |
| $A,\ d$ | area of the plates and their distance | m², m |
| $\varepsilon_0,\ \varepsilon_r$ | permittivity of vacuum, factor of the material | F/m, none |

```ndsharp
Schematic("A charger and a capacitor",
    "isource 0,0 0,3 @left I",
    "current 0,3 3,3 i",
    "capacitor 3,3 3,0 C",
    "wire 3,0 0,0",
    "voltage 4.4,2.6 4.4,0.4 v");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Charge proportional to voltage

Two metal plates, close but not touching. A current moves electrons from one plate to the other. No charge crosses the gap: one plate gets $+q$, the other $-q$. The charges attract across the gap, and it takes a voltage to keep them there. Twice the charge needs twice the voltage:

$$q = C\,v \tag{1}$$

The constant $C$ depends only on shape and material. For flat plates

$$C = \varepsilon_0\,\varepsilon_r\,\frac{A}{d} \tag{2}$$

Large plates and a thin gap give a large capacitance.

### The derivative

Current is charge per second (chapter 1.1). If the charge changes unevenly, we look at a short time $\Delta t$ and at the change $\Delta q$ in it. The ratio $\Delta q/\Delta t$, as $\Delta t$ becomes shorter and shorter, approaches a number: the **derivative** $dq/dt$, the slope of the curve $q(t)$ at that instant. With (1):

$$i = C\,\frac{dv}{dt} \tag{3}$$

This is the law of the capacitor. Note what it says:

- a constant voltage gives no current: for DC a capacitor is an open circuit;
- the voltage cannot jump, because a jump would need an infinite current.

### The integral

Turn (3) around. In each short time $\Delta t$ the voltage grows by $i\,\Delta t / C$. Adding all the steps from 0 to $t$ is the **integral**:

$$v(t) = v(0) + \frac{1}{C}\int_0^t i(\tau)\,d\tau \tag{4}$$

The voltage remembers the whole past of the current. That is the memory of the capacitor. With a constant current, $v = v(0) + I t / C$: a straight ramp.

### Energy

The power into the capacitor is $p = v\,i = C\,v\,dv/dt$. In a short step the energy is $dw = C v\,dv$: the area of a thin strip under the line $q = Cv$. Adding the strips gives the area of a triangle:

$$w = \tfrac12\,C\,v^2 \tag{5}$$

Unlike the heat of a resistor, this energy comes back.

### Capacitors together

In parallel they share the voltage, and the charges add: $C = C_1 + C_2$. In series they share the current, so the same charge, and the voltages add:

$$\frac1C = \frac1{C_1} + \frac1{C_2} \tag{6}$$

The rules are the opposite of those of resistors (chapter 1.4).

## Compute

```ndsharp
double C = 1000e-6, V = 300, I = 10e-3;
var q = C * V;                          // (1), coulomb
var w = C * V*V / 2;                    // (5), joule
var tCharge = C * V / I;                // (4) with constant current, second
var pFlash = w / 1e-3;                  // watt, if it empties in 1 ms
Console.WriteLine($"q = {q:G6} C, w = {w:G6} J, t_charge = {tCharge:G6} s, p_flash = {pFlash:G6} W");
```

```text
q = 0.3 C, w = 45 J, t_charge = 30 s, p_flash = 45000 W
```

A few tens of joule, stored in half a minute and released in a thousandth of a second: 45 kW from a pocket camera. **A capacitor is a tank that can be emptied very fast.**

How large would (2) make it? Take plates of 1 m² separated by 1 µm of a plastic with $\varepsilon_r = 3$.

```ndsharp
var eps0 = 8.8541878128e-12;
var cPlates = eps0 * 3 * 1 / 1e-6;                  // farad
var areaNeeded = 1000e-6 * 1e-6 / (eps0 * 3);       // m^2, for 1000 uF
Console.WriteLine($"C_plates = {cPlates:G5} F, area_needed = {areaNeeded:G5} m^2");
```

```text
C_plates = 2.6563E-05 F, area_needed = 37.647 m^2
```

Some 38 square metres of foil, 1 µm apart. Real capacitors of this size are electrolytic: a rough surface, to get area, and a layer of oxide a few nanometres thick.

### A current that changes

Feed the capacitor with a current that rises and falls like a half sine for 10 ms, then stops.

```ndsharp
double C2 = 100e-6, Ip = 20e-3, T = 10e-3;
var t = Linspace(0, 15e-3, 3001);
var i = t.Map(x => x < T ? Ip * Sin(PI * x / T) : 0.0);
var v = CumTrapz(i, t).Map(s => s / C2);                        // (4)

NewFigure(6.2, 5.2);
Subplot(2, 1, 1);
Plot(t.Map(x => 1000 * x), i.Map(x => 1000 * x), Orange, 2);
YLabel("current (mA)"); Title("Current in, voltage accumulated");
Subplot(2, 1, 2);
Plot(t.Map(x => 1000 * x), v, Blue, 2);
YLabel("voltage (V)"); XLabel("time (ms)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-009-1.png)

The voltage keeps growing while the current flows, fastest when the current is largest. When the current stops the voltage **stays**.

## Check

**First check: (4) against the exact integral**, $v_{end} = 2 I_p T / (\pi C)$. **Second: (3) back again**, the slope of $v$ times $C$ must give the current. **Third: energy.** The integral of $v\,i$ must be (5).

```ndsharp
var exact = 2 * Ip * T / (PI * C2);
Console.WriteLine($"exact = {exact:G5} V");
Check(Abs(v[^1] - exact) < 1e-5 * exact, "the integral");

var back = Diff(v).Map(Diff(t), (dv, dt) => C2 * dv / dt);
var middle = Arange(i.Length - 1).Map(k => (i[(int)k] + i[(int)k + 1]) / 2);
Check(Abs(back.Map(middle, (a, b) => a - b)).Max() < 1e-9, "derivative and integral must be inverses");

var energy = Trapz(v.Map(i, (a, b) => a * b), t);
Check(Abs(energy - C2 * v[^1]*v[^1] / 2) < 1e-4 * energy, "energy");
Console.WriteLine("all checks passed");
```

```text
exact = 1.2732 V
all checks passed
```

## A puzzle

Charge a capacitor $C$ to $V$ and connect it to a second, equal and empty one. Charge is conserved, so both end at $V/2$. And the energy?

```ndsharp
var before = C2 * 100 / 2;
var after = 2 * C2 * 25 / 2;
Console.WriteLine($"before {1000*before:F1} mJ, after {1000*after:F1} mJ");
```

```text
before 5.0 mJ, after 2.5 mJ
```

Half of it is gone. It became heat in the wires, however good they are, or a spark at the switch. Chapter 2.3 shows that the loss does not depend on the resistance.

### Answer

45 J, 30 s to charge at 10 mA, and 45 kW during the flash.

## Limits

- **The oxide of an electrolytic works one way.** Reverse voltage destroys it, and so does too high a voltage.
- **A real capacitor leaks** and has a small resistance and inductance in series (chapter 3.8).
- **The capacitance is not exact.** Electrolytics are often ±20%, and some ceramics lose more than half of their value under voltage.
- **A large charged capacitor is dangerous** long after the power is off. This flash can give a serious shock.

## Exercises

1. A 470 µF capacitor supplies 100 mA for 10 ms. By how much does its voltage fall?
2. Two capacitors, 10 µF and 40 µF, are in series across 100 V. Find the total and the voltage on each.
3. The voltage on 1 µF is $5\sin(2\pi\,1000\,t)$ V. Find the largest current.

### Solutions

```ndsharp
Console.WriteLine($"1.  {0.1*10e-3/470e-6:F2} V");
var Cs = 1 / (1 / 10e-6 + 1 / 40e-6);
var qs = Cs * 100;
Console.WriteLine($"2.  {1e6*Cs:G6} uF; {qs/10e-6:G6} V on 10 uF, {qs/40e-6:G6} V on 40 uF");
Console.WriteLine($"3.  {1000*1e-6*5*2*PI*1000:F1} mA");
```

```text
1.  2.13 V
2.  8 uF; 80 V on 10 uF, 20 V on 40 uF
3.  31.4 mA
```

## Summary

- $q = Cv$, hence $i = C\,dv/dt$: the current follows the slope of the voltage.
- $v$ is the integral of the current: it cannot jump.
- Stored energy $\tfrac12 C v^2$.

**Next:** [chapter 2.2](../02-the-inductor/lesson.m.md) does the same with the roles of voltage and current exchanged.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The camera is a typical example, not a specific model.
