# 10.4 Inside the op-amp

**Question.** Where do a gain of 100 000, a high input resistance and a single pole come from?

**You need:** [chapter 8.6](../../08-frequency-limits-and-multi-transistor-circuits/06-current-mirrors-and-active-loads/lesson.m.md), [8.7](../../08-frequency-limits-and-multi-transistor-circuits/07-the-differential-pair/lesson.m.md), [8.8](../../08-frequency-limits-and-multi-transistor-circuits/08-output-stages/lesson.m.md) and [9.7](../../09-feedback-and-stability/07-compensation/lesson.m.md). **You get:** the three stages, their gains and what each specification comes from.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_T$ | tail current | 200 µA |
| $I_2$ | second stage current | 1 mA |
| $C_c$ | compensation | 30 pF |
| $\beta, V_A$ | | 150, 80 V |

```ndsharp
Schematic("Three stages",
    "box 0,3 3,3 pair",
    "box 4,3 7,3 gain",
    "box 8,3 11,3 buffer",
    "capacitor 3.5,4.5 7.5,4.5 C_c",
    "wire 3.5,3 3.5,4.5",
    "wire 7.5,3 7.5,4.5",
    "wire 3,3 4,3",
    "wire 7,3 8,3");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

| Stage | Circuit | Gives |
|---|---|---|
| input | differential pair with mirror load | difference, $g_{m1} = I_T/2V_t$ |
| middle | common emitter with current-source load | most of the gain; the compensation |
| output | follower | low output resistance, current |

The first stage drives the input resistance of the second:

$$A_1 = g_{m1}\,(r_{o2}\parallel r_{o4}\parallel r_{\pi5}), \qquad A_2 = g_{m5}\,(r_{o5}\parallel R_{I}\parallel \beta R_L) \tag{1}$$

With Miller compensation,

$$GBW \approx \frac{g_{m1}}{2\pi C_c}, \qquad SR = \frac{I_T}{C_c} \tag{2}$$

The **slew rate** appears because the first stage can deliver at most its tail current into $C_c$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double IT = 200e-6, I2 = 1e-3, Cc = 30e-12, VA = 80, beta = 150;
var gm1 = IT/2/Vt;

double Ro(double I) => (VA + 5) / I;

double Par(params double[] r) => 1 / r.Sum(x => 1/x);

var A1 = gm1 * Par(Ro(IT/2), Ro(IT/2), beta*Vt/I2);
var A2 = I2/Vt * Par(Ro(I2), 150*10e3);
Console.WriteLine($"A1 = {A1:F0}, A2 = {A2:F0}, total {A1*A2:F0} ({20*Log10(A1*A2):F0} dB)");
Console.WriteLine($"GBW = {gm1/(2*PI*Cc)/1e6:F2} MHz, slew rate {IT/Cc/1e6:F1} V/us");
```

```text
A1 = 15, A2 = 3112, total 46252 (93 dB)
GBW = 20.52 MHz, slew rate 6.7 V/us
```

```ndsharp
var f = Logspace(0, 7, 300);
var A0 = A1*A2;
var GBW = gm1/(2*PI*Cc);
var fp = GBW/A0;
NewFigure();
Semilogx(f, Db(f.Map(x => A0/(1 + Complex.ImaginaryOne*x/fp))), Blue, 2);
XLabel("frequency (Hz)"); YLabel("open-loop gain (dB)"); Title("The expected response: one pole, then -20 dB per decade");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-007-1.png)

## Check

The model's consistency: the single pole that gives this gain-bandwidth is the Miller pole of chapter 9.7.

```ndsharp
double R1 = A1/gm1, R2 = A2/(I2/Vt);
var pMiller = 1/(2*PI*R1*Cc*(I2/Vt)*R2);
Check(Abs(pMiller/fp - 1) < 1e-9, "Miller pole");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Gain from two high-resistance nodes; input resistance from a pair running at small current; the single pole from one capacitor around the second stage.

## Limits

- These are estimates; chapter 10.5 builds the circuit and measures them.
- Real op-amps add bias circuits, protection and more refined stages.

## Exercises

1. Input bias current with $\beta = 150$?
2. GBW with $C_c = 10$ pF?
3. Why not more than three stages?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e9*IT/2/beta:F0} nA");
Console.WriteLine($"2.  {gm1/(2*PI*10e-12)/1e6:F1} MHz");
Console.WriteLine("3.  each high-resistance node adds a pole, and compensation gets harder");
```

```text
1.  667 nA
2.  61.6 MHz
3.  each high-resistance node adds a pole, and compensation gets harder
```

## Summary

- Pair, gain stage, follower.
- $GBW = g_{m1}/2\pi C_c$, $SR = I_T/C_c$.

**Next:** [chapter 10.5](../05-build-an-op-amp-from-transistors/lesson.m.md) builds it.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
