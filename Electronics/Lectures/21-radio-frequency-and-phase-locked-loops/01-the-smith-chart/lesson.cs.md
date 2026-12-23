# 21.1 The Smith chart

**Question.** Chapter 19.3 computed the impedance along a line with a formula, point by point. Is there a picture in which a line is a rotation, a series reactance is a motion along a circle, and a match is the centre of the page?

**You need:** [chapter 19.3](../../19-lines-coupling-and-decoupling/03-matching-and-standing-waves/lesson.m.md). **You get:** the map $\Gamma = (z-1)/(z+1)$ from the half-plane of impedances to the unit disk, the circles of constant resistance and reactance, a line as a rotation of $2\beta d$ at constant $|\Gamma|$, and the matching of a load with a line of the right length and one series component.

## The circuit

A load $Z_L = 25 + j50$ Ω on a 50 Ω line, to be matched to the line with a piece of the same line and one series reactance.

| Symbol | Meaning | Value |
|---|---|---|
| $Z_0$ | line | 50 Ω |
| $Z_L$ | load | 25 + j50 Ω ($z_L = 0.5 + j1$) |
| $f_0$ | frequency, to turn a reactance into a component | 1 GHz |
| $d$ | length of the line between the load and the series element | to be found, in wavelengths |

The load is **chosen for the lesson**.

```ndsharp
Schematic("Source, a series reactance, a piece of line (the wire from 6 to 8) and the load",
    "terminal 0,6 @left source",
    "wire 0,6 2,6",
    "capacitor 2,6 4,6 X (series)",
    "wire 4,6 6,6",
    "wire 6,6 8,6",
    "dot 8,6",
    "resistor 8,6 8,3 Z_L",
    "ground 8,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

With the normalised impedance $z = Z/Z_0 = r + jx$, the reflection coefficient and its inverse are

$$\Gamma = \frac{z - 1}{z + 1}, \qquad z = \frac{1 + \Gamma}{1 - \Gamma} \tag{1}$$

This maps the right half of the $z$ plane onto the unit disk. A line $r = $ constant becomes a **circle** of centre $\left(\tfrac{r}{1+r}, 0\right)$ and radius $\tfrac{1}{1+r}$ (all pass through $\Gamma = 1$, the open circuit); a line $x = $ constant becomes an **arc of the circle** of centre $(1, 1/x)$ and radius $1/|x|$. The centre is $z = 1$, the match; the left end of the real axis is $z = 0$, the short; the unit circle is $r = 0$, pure reactances.

A distance $d$ towards the generator on a lossless line only turns the phase:

$$\Gamma(d) = \Gamma_L\,e^{-j\,2\beta d} = \Gamma_L\,e^{-j\,4\pi d/\lambda} \tag{2}$$

so the point moves **clockwise on a circle of radius $|\Gamma_L|$**, one turn for $\lambda/2$, half a turn ($\Gamma \to -\Gamma$, $z \to 1/z$) for $\lambda/4$.

A series reactance does not change $r$: the point moves along its circle of constant resistance. To match, the circle of $|\Gamma_L|$ must cross the circle $r = 1$; there $z = 1 + jx$ and a series element of reactance $-x Z_0$ brings the point to the centre.

## Compute

The chart (circles of constant resistance and arcs of constant reactance), the locus of the load along the line, the two lengths at which it crosses $r = 1$ and the reactances that cancel the remaining $x$.

```ndsharp
using System.Numerics;
double Z0 = 50, f0 = 1e9;
Complex ZL = new Complex(25, 50), J = Complex.ImaginaryOne;
Complex Zf(Complex G) => (1 + G)/(1 - G);
Complex GL = (ZL/Z0 - 1)/(ZL/Z0 + 1);
double vswr = (1 + GL.Magnitude)/(1 - GL.Magnitude);
Console.WriteLine($"Gamma_L = {GL.Real:F4} {GL.Imaginary:+0.0000;-0.0000}j, |Gamma| = {GL.Magnitude:F4}, VSWR = {vswr:F3}");
int nd = 50001;
double[] d = Linspace(0, 0.5, nd);
Complex[] Gd = d.Select(x => GL*Complex.Exp(-J*4*Math.PI*x)).ToArray();
double[] rd = Gd.Select(g => Zf(g).Real).ToArray();
var idx = Enumerable.Range(0, nd - 1).Where(k => (rd[k] < 1 && rd[k+1] >= 1) || (rd[k] >= 1 && rd[k+1] < 1)).ToArray();
var dc = new double[2]; var xc = new double[2];
for (int j = 0; j < 2; j++)
{
    int k = idx[j];
    dc[j] = d[k] + (1 - rd[k])*(d[k+1] - d[k])/(rd[k+1] - rd[k]);
    xc[j] = Zf(GL*Complex.Exp(-J*4*Math.PI*dc[j])).Imaginary;
    double X = -xc[j]*Z0;
    string part = X < 0 ? $"a series capacitor of {1/(2*Math.PI*f0*(-X))*1e12:F2} pF" : $"a series inductor of {X/(2*Math.PI*f0)*1e9:F2} nH";
    Console.WriteLine($"crossing {j+1}: d = {dc[j]:F4} wavelengths, z = 1 {xc[j]:+0.0000;-0.0000}j; add X = {X:F2} ohm, {part}");
}
Complex Gq = GL*Complex.Exp(-J*4*Math.PI*0.25);
Console.WriteLine($"quarter wave: Gamma -> {Gq.Real:F4} {Gq.Imaginary:+0.0000;-0.0000}j (minus Gamma_L); half wave: |Gamma - Gamma_L| = {(GL*Complex.Exp(-J*4*Math.PI*0.5) - GL).Magnitude:E2}");
double[] phi = Linspace(0, 2*Math.PI, 361);
NewFigure();
Plot(phi.Map(Math.Cos), phi.Map(Math.Sin), "#bfbfbf", 1.5);
foreach (double r in new[] { 0.2, 0.5, 1, 2, 5 })
    Plot(phi.Map(p => r/(1 + r) + Math.Cos(p)/(1 + r)), phi.Map(p => Math.Sin(p)/(1 + r)), "#bfbfbf", 1);
double[] rr = new[] { 0.0 }.Concat(Logspace(-3, 3, 300)).ToArray();
foreach (double x in new[] { 0.5, 1, 2, 5 })
    foreach (double s in new[] { 1.0, -1.0 })
    {
        var g = rr.Select(r => (new Complex(r, s*x) - 1)/(new Complex(r, s*x) + 1)).ToArray();
        Plot(g.Select(c => c.Real).ToArray(), g.Select(c => c.Imaginary).ToArray(), "#bfbfbf", 1);
    }
Plot(Gd.Select(c => c.Real).ToArray(), Gd.Select(c => c.Imaginary).ToArray(), Blue, 2);
Plot(new[] { GL.Real }, new[] { GL.Imaginary }, Orange, 2, "o");
for (int j = 0; j < 2; j++)
{
    var g = GL*Complex.Exp(-J*4*Math.PI*dc[j]);
    Plot(new[] { g.Real }, new[] { g.Imaginary }, Orange, 2, "s");
}
Plot(new[] { 0.0 }, new[] { 0.0 }, Orange, 2, "+");
XLabel("Re Gamma"); YLabel("Im Gamma"); Title("Smith chart: the load (circle), the two crossings of r = 1 (squares) and the match (+)");
ShowFigure();
```

```text
Gamma_L = 0.0769 +0.6154j, |Gamma| = 0.6202, VSWR = 4.266
crossing 1: d = 0.0433 wavelengths, z = 1 +1.5811j; add X = -79.06 ohm, a series capacitor of 2.01 pF
crossing 2: d = 0.1869 wavelengths, z = 1 -1.5811j; add X = 79.06 ohm, a series inductor of 12.58 nH
quarter wave: Gamma -> -0.0769 -0.6154j (minus Gamma_L); half wave: |Gamma - Gamma_L| = 1.53E-016
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The load has $\Gamma_L = 0.077 + 0.615j$, $|\Gamma_L| = 0.62$ and a standing-wave ratio of 4.27. Moving towards the generator on the circle of radius 0.62, the point meets the circle $r = 1$ twice: after $0.0433\lambda$, at $z = 1 + 1.58j$, and after $0.1869\lambda$, at $z = 1 - 1.58j$. In the first case a series capacitor of $79$ Ω (2.01 pF at 1 GHz) cancels the reactance; in the second a series inductor of 79 Ω (12.6 nH). Both end at the centre: $\Gamma = 0$.

## Check

```ndsharp
Check(Gd.Max(g => Abs(g.Magnitude - GL.Magnitude)) < 1e-12, "a line only turns the phase");
Check((Gq + GL).Magnitude < 1e-12 && (Gd[^1] - GL).Magnitude < 1e-12, "quarter wave: -Gamma, half wave: Gamma");
Check(Abs(dc[0] - 0.0433) < 5e-4 && Abs(dc[1] - 0.1869) < 5e-4 && Abs(xc[0] - 1.581) < 5e-3 && Abs(xc[1] + 1.581) < 5e-3, "crossings");
for (int j = 0; j < 2; j++)
{
    var z = Zf(GL*Complex.Exp(-J*4*Math.PI*dc[j])) - J*xc[j];
    Check(((z - 1)/(z + 1)).Magnitude < 1e-3, "matched");
}
Check(Enumerable.Range(1, 358).Max(k => Abs(Zf(0.5/1.5 + Complex.Exp(J*phi[k])/1.5).Real - 0.5)) < 1e-9, "the circle of centre r/(1+r) is r = const");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

On the Smith chart a load is a point, a line is a rotation clockwise of $4\pi d/\lambda$ at constant $|\Gamma|$, and a series reactance is a motion along a circle of constant $r$. The load $25 + j50$ Ω on 50 Ω has $|\Gamma| = 0.62$ and is matched by $0.0433\lambda$ of line and a series capacitor of 2.01 pF at 1 GHz, or by $0.1869\lambda$ and a series inductor of 12.6 nH.

## Limits

- The chart is drawn for one value of $Z_0$ and a lossless line. With losses the point spirals inwards instead of turning on a circle.
- The reactances turned into components are exact only at $f_0$: the match of this lesson is **narrow-band**, the more so the larger $|x|$ is.
- Admittances (shunt elements) are the same chart turned by 180°; not used here, so that the picture stays one.
- The line of the example is the same in the two solutions, and is cut at an exact length; a real one has tolerances of the dielectric and of the length.

## Exercises

1. Where on the chart is a short circuit, an open circuit, and a pure capacitor of $-j50$ Ω on 50 Ω?
2. A load of $100$ Ω on a 50 Ω line: give $\Gamma$ and the point after $\lambda/4$.
3. How long, in millimetres, is $0.0433\lambda$ at 1 GHz for $u = 2\times10^8$ m/s?

### Solutions

1. Short: $\Gamma = -1$ (left end of the real axis). Open: $\Gamma = +1$. Pure capacitor $z = -j$: $\Gamma = (-j - 1)/(-j + 1) = -j$, on the unit circle in the lower half (reactances are on the unit circle).
2. $\Gamma = 1/3$; after $\lambda/4$ it is $-1/3$, which is $z = 0.5$, $Z = 25$ Ω ($Z_0^2/R_L$ as in chapter 19.3).
3. $\lambda = u/f = 0.2$ m, so $0.0433\lambda = 8.7$ mm.
