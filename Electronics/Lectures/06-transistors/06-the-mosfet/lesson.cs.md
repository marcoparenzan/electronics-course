# 6.6 The MOSFET

**Question.** With an insulated gate, what decides whether current flows, and how much?

**You need:** [chapter 6.5](../05-the-jfet/lesson.m.md). **You get:** threshold, the two conducting regions and where the square law fails.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_T$ | threshold voltage | 2 V |
| $k$ | transconductance parameter | 20 mA/V² |
| $\lambda$ | channel-length modulation | 0.02 V⁻¹ |

```ndsharp
Schematic("Measuring an n-channel MOSFET",
    "vsource 0,2 0,0 @left v_{GS}",
    "wire 0,2 2,2",
    "nmos 3,2",
    "wire 3,3 5,3",
    "vsource 5,3 5,0 v_{DS}",
    "wire 3,1 3,0",
    "wire 0,0 5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The gate is separated from the silicon by oxide: a capacitor. When $v_{GS} > V_T$ it draws electrons to the surface and forms a channel between source and drain. With $v_{ov} = v_{GS} - V_T$:

| Region | Condition | Current |
|---|---|---|
| off | $v_{ov} \le 0$ | 0 |
| triode | $v_{DS} < v_{ov}$ | $k\left(v_{ov}v_{DS} - v_{DS}^2/2\right)(1+\lambda v_{DS})$ |
| saturation | $v_{DS} \ge v_{ov}$ | $\frac k2 v_{ov}^2 (1+\lambda v_{DS})$ |

Note the names: MOSFET **saturation** is the BJT's **active** region.

For small $v_{DS}$ the triode is a resistor $r_{DS} \approx 1/(k v_{ov})$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double k = 20e-3, VT = 2, lam = 0.02;

double Mos(double vgs, double vds, double k, double VT, double lam)
{
    var ov = Max(vgs - VT, 0);
    var i = vds < ov ? k * (ov * vds - vds*vds / 2) : k / 2 * ov*ov;
    return i * (1 + lam * vds);
}

var v = Linspace(0, 8, 401);
NewFigure();
foreach (var g in new[] { 2.5, 3, 3.5, 4, 4.5 })
    Plot(v, v.Map(s => 1e3 * Mos(g, s, k, VT, lam)), Blue);
Plot(v, v.Map(s => 1e3 * k / 2 * s*s * (1 + lam * s)), Orange, style: "--"); YLim(0, 80);
XLabel("drain-source voltage (V)"); YLabel("drain current (mA)"); Title("Gate voltage 2.5 to 4.5 V; dashed: edge of saturation");
ShowFigure();
Console.WriteLine($"on resistance at 4.5 V: {1/(k*(4.5 - VT)):F1} ohm");
```

![Figure 2](lesson.cs_images/cell-006-1.png)

```text
on resistance at 4.5 V: 20.0 ohm
```

## Check

The solver at points in both regions, and in the triode near zero the resistor value.

```ndsharp
foreach (var (vg, vd) in new[] { (3.0, 5.0), (4.5, 0.5), (4, 1.0), (1.5, 5) })
{
    var r = CircuitDc($"V1 g 0 {vg:G6}", $"V2 d 0 {vd:G6}", "M1 d g 0 nmos k=20m vt=2 lambda=0.02");
    Check(Abs(r.Parts["M1"].Current - Mos(vg, vd, k, VT, lam)) < 1e-8, "point");
}
Check(Abs(Mos(4.5, 1e-3, k, VT, lam) / 1e-3 - k * 2.5) < 1e-3 * k, "resistor");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The gate voltage above the threshold: no gate current at DC, a square law in saturation, a controlled resistor in the triode.

## Limits

- **Short modern devices** saturate by velocity: current closer to linear in $v_{ov}$.
- **Below threshold** the current is not zero but exponential.
- **The body diode** of a power MOSFET conducts in reverse.
- **Thin gate oxide** is destroyed by static discharge.

## Exercises

1. Current at $v_{GS}=5$ V, $v_{DS}=10$ V?
2. $v_{GS}$ for 10 mA in saturation, $\lambda = 0$?
3. $g_m$ there?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e3*Mos(5, 10, k, VT, lam):F0} mA");
Console.WriteLine($"2.  {VT + Sqrt(2*10e-3/k):F2} V");
Console.WriteLine($"3.  {1e3*Sqrt(2*k*10e-3):F0} mA/V");
```

```text
1.  108 mA
2.  3.00 V
3.  20 mA/V
```

## Summary

- Threshold, triode, saturation.
- Insulated gate: no DC current, only charge.

**Next:** [chapter 6.7](../07-mosfet-switch-and-cmos-inverter/lesson.m.md): switching.

**Further reading** (not consulted while writing this lesson). Any text on semiconductor devices or digital circuits.
