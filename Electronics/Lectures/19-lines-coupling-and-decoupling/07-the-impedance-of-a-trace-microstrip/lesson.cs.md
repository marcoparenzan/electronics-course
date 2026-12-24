# 19.7 The impedance of a trace: microstrip

**Question.** Lesson 19.2 says a fast line must be terminated in its characteristic impedance. On a printed board the line is a copper trace over a ground plane, and its impedance is set by the trace width, the thickness of the board under it and the material. How wide must a 50 Ω trace be on a 4-layer board and on a 2-layer board, what impedance does an ordinary thin trace have, and how fast does a signal travel along it?

**You need:** [lesson 19.1](../01-when-a-wire-is-a-line/lesson.m.md) (when a wire is a line) and [lesson 19.2](../02-reflections-and-terminations/lesson.m.md) (terminations). **You get:** the impedance of a microstrip as a function of width over height, the width of a 50 Ω trace on two stack-ups, the impedance of a 0.25 mm trace on each, the effective permittivity and the delay per centimetre.

## The circuit

A microstrip is a trace of width $w$ on a dielectric of thickness $h$ and relative permittivity $\varepsilon_r$, with a ground plane under it. Part of the field is in the board, part in the air above, so the wave sees an effective permittivity between 1 and $\varepsilon_r$.

| Symbol | Meaning | Value |
|---|---|---|
| $\varepsilon_r$ | FR-4 glass-epoxy | 4.3 |
| $h$ | 4-layer board: trace to the plane below | 0.2 mm |
| $h$ | 2-layer board: through the whole board | 1.5 mm |
| $w$ | an ordinary signal trace | 0.25 mm |
| target | | 50 Ω |

The values are **chosen for the lesson**; the copper thickness is neglected.

## Equations

The closed forms below (Hammerstad's, for a trace of zero thickness) are accurate to about 1 %. With $u = w/h$, the effective permittivity is

$$\varepsilon_{eff} = \frac{\varepsilon_r + 1}{2} + \frac{\varepsilon_r - 1}{2}\left[\left(1 + \frac{12}{u}\right)^{-1/2} + c\right], \quad c = \begin{cases}0.04(1-u)^2 & u < 1\\ 0 & u \ge 1\end{cases} \tag{1}$$

and the impedance

$$Z_0 = \begin{cases}\dfrac{60}{\sqrt{\varepsilon_{eff}}}\ln\left(\dfrac{8}{u} + \dfrac{u}{4}\right) & u < 1\\[2ex] \dfrac{120\pi}{\sqrt{\varepsilon_{eff}}\left[u + 1.393 + 0.667\ln(u + 1.444)\right]} & u \ge 1\end{cases} \tag{2}$$

$Z_0$ falls as the trace widens, so the width for a target impedance is found by bisection. The signal travels at $c/\sqrt{\varepsilon_{eff}}$, a delay of

$$t_d = \frac{\sqrt{\varepsilon_{eff}}}{c} \tag{3}$$

per unit length.

## Compute

```ndsharp
(double z, double e) Mstrip(double u, double er)
{
    if (u < 1)
    {
        var e1 = (er + 1)/2 + (er - 1)/2*(Math.Pow(1 + 12/u, -0.5) + 0.04*(1 - u)*(1 - u));
        return (60/Math.Sqrt(e1)*Math.Log(8/u + u/4), e1);
    }
    var e2 = (er + 1)/2 + (er - 1)/2*Math.Pow(1 + 12/u, -0.5);
    return (120*Math.PI/(Math.Sqrt(e2)*(u + 1.393 + 0.667*Math.Log(u + 1.444))), e2);
}
var er = 4.3;
Console.WriteLine("h (mm)  w for 50 ohm (mm)  w/h    eps_eff  delay (ps/cm)  Z0 of a 0.25 mm trace (ohm)");
foreach (var h in new[] { 0.2, 1.5 })
{
    double lo = 0.01*h, hi = 20*h, w = 0, e = 0;
    for (int it = 0; it < 60; it++)
    {
        w = (lo + hi)/2;
        var r = Mstrip(w/h, er); e = r.e;
        if (r.z > 50) lo = w; else hi = w;
    }
    var z25 = Mstrip(0.25/h, er).z;
    Console.WriteLine($"{h,-6:0.0}  {w,-17:0.000}  {w/h,-5:0.00}  {e,-7:0.000}  {Math.Sqrt(e)/3e8*1e-2*1e12,-13:0.0}  {z25:0.0}");
}
var uv = Logspace(-1, 1, 200);
NewFigure();
Semilogx(uv, uv.Map(x => Mstrip(x, er).z), "#2a78d6", 2, label: "Z0");
Semilogx(new[] { 0.1, 10 }, new[] { 50.0, 50.0 }, "#8c8c8c", 1, label: "50 ohm");
XLabel("w / h"); YLabel("Z_0 (ohm)");
Title("Microstrip on FR-4 (er = 4.3): impedance (blue), 50 ohm (gray)");
ShowFigure();
```

```text
h (mm)  w for 50 ohm (mm)  w/h    eps_eff  delay (ps/cm)  Z0 of a 0.25 mm trace (ohm)
0.2     0.392              1.96   3.268    60.3           64.2
1.5     2.941              1.96   3.268    60.3           136.7
```

![Figure 1](lesson.cs_images/cell-002-1.png)

A 50 Ω microstrip on FR-4 needs $w/h$ = **1.96**, whatever the thickness: **0.39 mm** over a 0.2 mm prepreg on a 4-layer board, **2.94 mm** through a 1.5 mm two-layer board. The effective permittivity is 3.27, so the signal travels at 0.55 $c$, **60.3 ps per centimetre**. An ordinary 0.25 mm trace is 64.2 Ω on the 4-layer board, close to 50 Ω, but 136.7 Ω on the 2-layer board, where the plane is far away.

## Check

```ndsharp
{
    var r1 = Mstrip(1.96, 4.3);
    Check(Abs(r1.z - 50) < 0.2 && Abs(r1.e - 3.268) < 0.002, "50 ohm at w/h = 1.96");
    Check(Abs(Math.Sqrt(r1.e)/3e8*1e-2*1e12 - 60.3) < 0.1, "delay per cm");
    Check(Abs(Mstrip(0.25/1.5, 4.3).z - 136.7) < 0.1, "thin trace on a thick board");
    Console.WriteLine("all checks passed");
}
```

```text
all checks passed
```

### Answer

The impedance of a trace depends on its width over its height above the plane, and on the material: on FR-4, 50 Ω is a trace about twice as wide as the dielectric under it is thick. On a multilayer board, where a plane sits 0.1–0.2 mm under the outer layer, a controlled-impedance trace is a few tenths of a millimetre wide and fits among the others; on a two-layer board it would be 3 mm wide, which is why fast interfaces (USB, Ethernet, memory) need a ground plane close under them. A thin trace far from its return is a high-impedance line, mismatched to every driver, and also a good antenna. The board maker adjusts the width to hit the target with their actual material and copper, so a design asks for "50 Ω ±10 %" rather than a width.

## Limits

- The copper thickness (35 µm) narrows the effective $w/h$ a little and lowers $Z_0$ by a few ohms on thin dielectrics.
- $\varepsilon_r$ of FR-4 spreads from 3.8 to 4.8 and falls with frequency; high-speed boards use specified materials.
- A solder mask over the trace adds dielectric and lowers $Z_0$ by 1–3 Ω.
- A trace between two planes (stripline) has its own formulas, and a differential pair adds the coupling between its two traces.
- Losses (copper and dielectric) are ignored; they matter above a few gigahertz or over long traces.

## Exercises

1. How wide is a 50 Ω trace over a 0.36 mm dielectric?
2. What is the delay of a 10 cm trace, and is it a line for an edge of 1 ns?
3. What is the impedance of a trace with $w/h$ = 0.5?

### Solutions

1. $1.96 \cdot 0.36 = 0.71$ mm.
2. 603 ps; the edge is shorter than twice the delay, so it must be treated as a line (lesson 19.1).
3. $\varepsilon_{eff}$ = 3.00 and $Z_0$ = 96.4 Ω.
