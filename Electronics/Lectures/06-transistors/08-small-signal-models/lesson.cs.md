# 6.8 Small-signal models

**Question.** For a small signal, what linear circuit is a biased transistor?

**You need:** [chapter 5.6](../../05-diodes/06-small-signals/lesson.m.md) and [chapter 6.6](../06-the-mosfet/lesson.m.md). **You get:** $g_m$, $r_\pi$, $r_o$ for BJT, JFET and MOSFET.

## The model

| Symbol | Meaning |
|---|---|
| $g_m$ | transconductance |
| $r_\pi$ | input resistance (BJT) |
| $r_o$ | output resistance |

```ndsharp
Schematic("Hybrid-pi: base (top left), collector (top right), emitter (bottom)",
    "resistor 0,3 0,0 @left r_{pi}",
    "voltage -1.5,2.6 -1.5,0.4 v",
    "icontrolled 3,3 3,0 @left g_m v",
    "resistor 5,3 5,0 r_o",
    "wire 3,3 5,3",
    "wire 0,0 5,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Linearise $i_C(v_{BE}, v_{CE})$ and $i_B$ at the operating point:

| | BJT | JFET, MOSFET |
|---|---|---|
| $g_m$ | $I_C/V_t$ | $2I_D/v_{ov}$ |
| input | $r_\pi = \beta/g_m$ | open |
| $r_o$ | $(V_A + V_{CE})/I_C$ | $(1/\lambda + V_{DS})/I_D$ |

($v_{ov} = v_{GS} - V_T$ or $v_{GS} - V_P$.) At equal current the BJT has several times the $g_m$. The **intrinsic gain** $g_m r_o$ is the most a single device can give.

## Compute

Each derivative by the model and by finite differences of the solver.

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Ids(double vbe, double vce, string device)
{
    var s = CircuitDc($"V1 b 0 {vbe:G12}", $"V2 c 0 {vce:G12}", device);
    return s.Parts[device.Split(' ')[0]].Current;
}

var h = 1e-4;
string[] names = { "BJT", "JFET", "MOSFET" };
string[] devs = { "Q1 c b 0 npn bf=150 va=80", "J1 c b 0 njf idss=10m vp=-3 lambda=0.01", "M1 c b 0 nmos k=20m vt=2 lambda=0.02" };
double[] bias = { 0.66, -1.5, 2.5 };
double[] gm = Zeros(3), ro = Zeros(3), I0 = Zeros(3);
for (int n = 0; n < 3; n++)
{
    var d = devs[n];
    I0[n] = Ids(bias[n], 5, d);
    gm[n] = (Ids(bias[n] + h, 5, d) - Ids(bias[n] - h, 5, d)) / (2 * h);
    ro[n] = 2 * h / (Ids(bias[n], 5 + h, d) - Ids(bias[n], 5 - h, d));
    Console.WriteLine($"{names[n],-7} I = {1e3*I0[n],6:F3} mA  gm = {1e3*gm[n],7:F2} mA/V  ro = {1e-3*ro[n],6:F1} kohm  gm*ro = {gm[n]*ro[n],5:F0}");
}
```

```text
BJT     I =  1.290 mA  gm =   49.87 mA/V  ro =   65.4 kohm  gm*ro =  3261
JFET    I =  2.625 mA  gm =    3.50 mA/V  ro =   40.0 kohm  gm*ro =   140
MOSFET  I =  2.750 mA  gm =   11.00 mA/V  ro =   20.0 kohm  gm*ro =   220
```

## Check

Against the table, and an AC analysis of a common-source stage against $-g_m(R_D \parallel r_o)$.

```ndsharp
Check(Abs(gm[0] / (I0[0] / Vt) - 1) < 0.01, "BJT gm");
Check(Abs(gm[1] / (2 * I0[1] / 1.5) - 1) < 0.01, "JFET gm");
Check(Abs(gm[2] / (2 * I0[2] / 0.5) - 1) < 0.01, "MOS gm");
Check(Abs(ro[0] / ((80 + 5) / I0[0]) - 1) < 0.02, "BJT ro");
Check(Abs(ro[2] / ((50 + 5) / I0[2]) - 1) < 0.02, "MOS ro");
var r = CircuitDc("V1 v 0 12", "V2 g 0 2.5", "R1 v d 1k", "M1 d g 0 nmos k=20m vt=2 lambda=0.02");
double vds = r.NodeVoltages["d"], drainCurrent = r.Parts["M1"].Current;
double gs = 2 * drainCurrent / 0.5, o = (50 + vds) / drainCurrent;
var ac = CircuitAc(new[] { "V1 v 0 12", "V2 b 0 2.5", "V3 g b ac(1,0)", "R1 v d 1k", "M1 d g 0 nmos k=20m vt=2 lambda=0.02" }, 1e3);
var A = ac.NodeVoltages["d"][0].Real;
Console.WriteLine($"gain: solver {A:F3}, formula {-gs*(1e3*o/(1e3 + o)):F3}");
Check(Abs(A / (-gs * 1e3 * o / (1e3 + o)) - 1) < 1e-3, "stage");
Console.WriteLine("all checks passed");
```

```text
gain: solver -11.247, formula -11.247
all checks passed
```

### Answer

A voltage-controlled current source $g_m v$, with $r_o$ across it, and for the BJT a resistor $r_\pi$ at the input. The bias sets the values.

## Limits

- **No capacitances**: valid at low frequency only (part 8).
- **Valid for small signals** (chapter 5.6).

## Exercises

1. $g_m$, $r_\pi$ of a BJT at 1 mA with $\beta = 150$?
2. Gain of a common emitter with 4.7 kΩ and $r_o$ ignored at 1 mA?
3. Why does raising $I_C$ not raise $g_m r_o$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e3*1e-3/Vt:F1} mA/V, {150*Vt/1e-3/1e3:F2} kohm");
Console.WriteLine($"2.  {-1e-3/Vt*4.7e3:F0}");
Console.WriteLine($"3.  gm grows and ro falls in the same proportion: the product is about VA/Vt = {80/Vt:F0}");
```

```text
1.  38.7 mA/V, 3.88 kohm
2.  -182
3.  gm grows and ro falls in the same proportion: the product is about VA/Vt = 3095
```

## Summary

- $g_m$ from the bias current; $r_o$ from the Early or $\lambda$ slope.
- The linear model turns part 3 on transistor circuits.

**Next:** [chapter 6.9](../09-transistors-in-the-simulator/lesson.m.md) writes them into our simulator.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics.
