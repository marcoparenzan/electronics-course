# 9.5 The Nyquist criterion

**Question.** Can we tell whether the closed loop is stable from the frequency response of the loop alone, without finding any pole?

**You need:** [chapter 9.4](../04-loop-gain-when-feedback-oscillates/lesson.m.md) and [chapter 3.1](../../03-complex-numbers-and-alternating-current/01-complex-numbers-as-rotations/lesson.m.md). **You get:** the Nyquist plot and counting encirclements of $-1$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(j\omega)$ | loop gain | $K/(1+j\omega)^3$ |
| $N$ | encirclements of $-1$ | |
| $Z, P$ | closed-loop and open-loop poles on the right | |

## Equations

Draw $L(j\omega)$ in the complex plane for $\omega$ from $-\infty$ to $\infty$. Count how many times the curve turns **clockwise** around the point $-1$: that is $N$. Then

$$Z = N + P \tag{1}$$

For a loop that is stable by itself ($P = 0$): **stable if and only if the curve does not encircle $-1$**.

Why: $1 + L(s) = \prod(s - z_k)/\prod(s - p_k)$. As $s$ goes around the whole right half plane, every factor whose root is inside turns once; the net turns of $1+L$ around 0, that is of $L$ around $-1$, count zeros minus poles inside.

The count can be computed: add the small changes of angle of $1 + L$ along the path.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var w = Linspace(-PI/2 + 1e-4, PI/2 - 1e-4, 4001).Map(a => Tan(a));      // the whole axis
var j = Complex.ImaginaryOne;

Complex[] L(double K) => w.Map(x => K / Complex.Pow(1 + j*x, 3));

int Turns(Complex[] L)
{
    var F = L.Append(L[0]).Select(z => 1 + z).ToArray();
    double sum = 0;
    for (int i = 1; i < F.Length; i++) sum += (F[i]/F[i-1]).Phase;
    return -(int)Round(sum/(2*PI));                         // clockwise turns
}

int RightPoles(double K) => Roots(1, 3, 3, 1 + K).Count(z => z.Real > 0);
```

```ndsharp
NewFigure();
int[] Ks = { 4, 8, 16 };
string[] col = { Blue, "#8c8c8c", Orange };
for (int k = 0; k < 3; k++)
{
    var z = L(Ks[k]);
    Plot(Real(z), Imag(z), col[k], 2, label: $"K = {Ks[k]}");
}
Plot(new double[] { -1 }, new double[] { 0 }, Black, style: "x", markerSize: 12); AxisEqual();
Legend(); XLabel("real part"); YLabel("imaginary part"); Title("At K = 8 the curve goes through -1");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

```ndsharp
foreach (var K in new[] { 2, 4, 16, 40 })
    Console.WriteLine($"K = {K,2}:  encirclements {Turns(L(K))},  poles on the right {RightPoles(K)}");
```

```text
K =  2:  encirclements 0,  poles on the right 0
K =  4:  encirclements 0,  poles on the right 0
K = 16:  encirclements 2,  poles on the right 2
K = 40:  encirclements 2,  poles on the right 2
```

## Check

(1) for many gains, and the crossing of the negative real axis at $-K/8$.

```ndsharp
foreach (var K in new[] { 0.5, 2, 6, 7.9, 8.1, 12, 30, 100 })
    Check(Turns(L(K)) == RightPoles(K), "(1)");
var crossing = 8 / Complex.Pow(1 + j*Sqrt(3), 3);
Check((crossing + 1).Magnitude < 1e-12, "crossing");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes: the loop is stable as long as the curve of $L(j\omega)$ leaves $-1$ outside. Here it passes through $-1$ at $K = 8$ and above that circles it twice.

## Limits

- **It needs $P$**: an unstable open loop must be encircled the right number of times.
- **Poles on the axis** (integrators) need a small detour in the path.
- It is its great strength that a **measured** response is enough, delays included.

## Exercises

1. Where does $L(0)$ lie?
2. Where does the curve cross the negative real axis for $K = 4$?
3. With a delay $e^{-s}$ and one pole, is the loop with $K = 0.5$ stable?

### Solutions

```ndsharp
Console.WriteLine($"1.  at K on the positive real axis\n2.  at {-4.0/8:F2}");
Console.WriteLine("3.  yes: |L| <= 0.5, the curve can never reach -1");
```

```text
1.  at K on the positive real axis
2.  at -0.50
3.  yes: |L| <= 0.5, the curve can never reach -1
```

## Summary

- $Z = N + P$.
- Stability margin is the distance from $-1$.

**Next:** [chapter 9.6](../06-gain-margin-and-phase-margin/lesson.m.md) measures that distance.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
