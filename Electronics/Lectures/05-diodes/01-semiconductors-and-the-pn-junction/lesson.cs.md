# 5.1 Semiconductors and the pn junction

**Question.** A diode lets current through one way only. What happens inside, where two kinds of silicon touch?

**You need:** [chapter 1.1](../../01-circuits-constant-in-time/01-charge-current-voltage-power/lesson.m.md). **You get:** doping, drift and diffusion, the depletion region, the built-in voltage and the capacitance of a junction.

## The junction

| Symbol | Meaning | Value |
|---|---|---|
| $n_i$ | intrinsic carrier density of silicon at 300 K | $10^{16}$ m⁻³ |
| $N_A, N_D$ | acceptors (p side), donors (n side) | $10^{23}$, $10^{22}$ m⁻³ |
| $\varepsilon$ | permittivity of silicon | $11.7\,\varepsilon_0$ |
| $V_t = kT/q$ | thermal voltage | 25.85 mV |
| $W = x_p + x_n$ | width of the depletion region | |

```ndsharp
Schematic("The part we are looking inside",
    "vsource 0,3 0,0 @left V",
    "resistor 0,3 3,3 R",
    "diode 3,3 3,0 D",
    "wire 3,0 0,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Carriers

Pure silicon has as many free electrons as holes, $n = p = n_i$. Doping adds donors or acceptors and changes the balance, but in equilibrium

$$n\,p = n_i^2 \tag{1}$$

### Two ways to move

Carriers **drift** in a field and **diffuse** from where they are many to where they are few. For electrons

$$J_n = q\,\mu_n\,n\,E + q\,D_n\,\frac{dn}{dx}, \qquad D_n = \mu_n V_t \tag{2}$$

### The junction in equilibrium

Electrons diffuse from the n side into the p side, holes the other way. What they leave behind are fixed charged atoms: a positive layer on the n side, a negative one on the p side. Their field pushes carriers back. Balance ($J_n = 0$) in (2) and integration across the junction give the **built-in voltage**

$$V_{bi} = V_t \ln\frac{N_A N_D}{n_i^2} \tag{3}$$

### The depletion approximation

Assume the region $-x_p < x < x_n$ has no free carriers at all. Charge neutrality and Poisson's equation:

$$N_A x_p = N_D x_n, \qquad \frac{dE}{dx} = \frac{\rho}{\varepsilon} \tag{4}$$

The field is a triangle and its area is the voltage across the region, $V_{bi} - V$, with $V$ the applied voltage. So

$$W = \sqrt{\frac{2\varepsilon\,(V_{bi}-V)}{q}\left(\frac1{N_A} + \frac1{N_D}\right)} \tag{5}$$

Reverse voltage ($V<0$) widens the region; forward voltage narrows it and lets carriers diffuse across: current.

### It is also a capacitor

Two layers of opposite charge at a distance $W$:

$$C_j = \frac{\varepsilon A}{W} \tag{6}$$

and it changes with the voltage: the varactor.

## Compute

```ndsharp
var q = 1.602176634e-19;
var Vt = 8.617333262e-5 * 300;
var eps = 11.7 * 8.8541878128e-12;
double ni = 1e16, NA = 1e23, ND = 1e22;
var A = 1e-7;                                   // area 0.1 mm^2

var Vbi = Vt * Log(NA * ND / (ni*ni));

double W(double V) => Sqrt(2 * eps * (Vbi - V) / q * (1 / NA + 1 / ND));

var W0 = W(0);
var xn = W0 * NA / (NA + ND);
var xp = W0 * ND / (NA + ND);
Console.WriteLine($"Vbi = {Vbi:G5} V");
Console.WriteLine($"W = {1e9*W0:F0} nm, of which {1e9*xn:F0} nm on the lighter side");
Console.WriteLine($"largest field {1e-6*q*ND*xn/eps:F1} MV/m");
```

```text
Vbi = 0.77384 V
W = 332 nm, of which 302 nm on the lighter side
largest field 4.7 MV/m
```

### Charge, field, potential: two integrations

```ndsharp
var x = Linspace(-1.5 * xp, 1.2 * xn, 20001);
var h = x[1] - x[0];
var rho = x.Map(u => u > -xp && u < 0 ? -q * NA : u >= 0 && u < xn ? q * ND : 0.0);
var E = CumSum(rho).Map(s => s * h / eps);      // (4)
var phi = CumSum(E).Map(s => -s * h);
var nm = x.Map(u => 1e9 * u);

NewFigure(6.2, 7.2);
Subplot(3, 1, 1);
Plot(nm, rho.Map(v => v / 1e3), Blue, 2); YLabel("charge (kC/m^3)"); Title("Charge, field, potential");
Subplot(3, 1, 2);
Plot(nm, E.Map(v => v / 1e6), Orange, 2); YLabel("field (MV/m)");
Subplot(3, 1, 3);
Plot(nm, phi, Blue, 2); YLabel("potential (V)"); XLabel("position (nm)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```ndsharp
var V = Linspace(-10, 0.5, 200);
NewFigure();
Plot(V, V.Map(v => 1e12 * eps * A / W(v)), Blue, 2);
XLabel("applied voltage (V)"); YLabel("capacitance (pF)"); Title("The junction capacitance");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-008-1.png)

## Check

**First:** the numerical integration must give back $V_{bi}$ and a field that returns to zero. **Second:** the area of the field triangle. **Third:** the minority density from (1) and the neutral sides give back (3): $V_{bi} = V_t\ln(p_{p}/p_{n})$.

```ndsharp
Check(Abs(phi[^1] - Vbi) < 1e-3 * Vbi, "potential");
Check(Abs(E[^1]) < 1e-3 * Abs(E).Max(), "field returns to zero");
Check(Abs(0.5 * Abs(E).Max() * W0 - Vbi) < 1e-3 * Vbi, "triangle");
var pn = ni*ni / ND;                            // holes on the n side
Check(Abs(Vt * Log(NA / pn) - Vbi) < 1e-12, "mass action");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Diffusion leaves a layer about 330 nm thick with no carriers and a field of several megavolts per metre, holding 0.77 V. A forward voltage lowers this barrier and current flows; a reverse voltage raises it.

## Limits

- **The edges of the region are not sharp**: the depletion approximation is a simplification.
- **0.77 V cannot be measured at the terminals**: the metal contacts have their own voltages that cancel it.
- **$n_i$ doubles about every 8 K**, which is why junctions are so sensitive to temperature.

## Exercises

1. Minority electron density on the p side?
2. Capacitance at −5 V compared with 0 V?
3. $V_{bi}$ if both dopings are ten times higher?

### Solutions

```ndsharp
Console.WriteLine($"1.  {ni*ni/NA:0e+00} per cubic metre");
Console.WriteLine($"2.  {W(0)/W(-5):F2} of the value at 0 V");
Console.WriteLine($"3.  {Vt*Log(100*NA*ND/(ni*ni)):F3} V");
```

```text
1.  1e+09 per cubic metre
2.  0.37 of the value at 0 V
3.  0.893 V
```

## Summary

- $np = n_i^2$; carriers drift and diffuse.
- At the junction a depletion region holds the built-in voltage.
- Its width, and so its capacitance, follows the applied voltage.

**Next:** [chapter 5.2](../02-the-diode-equation-and-the-load-line/lesson.m.md) gives the current.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on semiconductors; any text on semiconductor devices.
