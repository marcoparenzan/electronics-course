# 15.7 Simulating switched circuits

**Question.** How can a simulation be exact when the circuit changes at unknown instants?

**You need:** [chapter 2.7](../../02-circuits-with-memory/07-companion-models/lesson.m.md) and [chapter 15.5](../05-discontinuous-conduction/lesson.m.md). **You get:** one linear circuit per switch state, exact solutions joined at exact instants.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| circuit | buck with diode | 24 V, D = 0.4 |
| $L, C, R$ | | 20 µH, 5 µF, 100 Ω |
| $f$ | | 100 kHz |

## Equations

With ideal switches the circuit is **linear between events**: $\dot x = A_qx + b_q$ in configuration $q$. Its solution is exact,

$$x(t_0 + h) = e^{A_qh}x(t_0) + \int_0^h e^{A_q\tau}b_q\,d\tau \tag{1}$$

Events are of two kinds: **commanded** ones (the clock turns the switch on and off), known in advance, and **state** ones (the diode current reaches zero), to be found: solve $i_L(t_0 + h) = 0$ for $h$.

The alternative, small fixed steps, misses the event by up to one step.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Vin = 24, D = 0.4, L = 20e-6, C = 5e-6, R = 100, T = 10e-6;
// the three configurations, each as an augmented matrix
var Mon = Matrix([0, -1/L, Vin/L], [1/C, -1/(R*C), 0], [0, 0, 0]);
var Moff = Matrix([0, -1/L, 0], [1/C, -1/(R*C), 0], [0, 0, 0]);
var Midle = Matrix([0, 0, 0], [0, -1/(R*C), 0], [0, 0, 0]);

double[,] Over(double[,] M, double h)
{
    var m = (double[,])M.Clone();
    for (int i = 0; i < 3; i++)
        for (int j = 0; j < 3; j++) m[i, j] *= h;
    return Expm(m);
}

double[] Adv(double[] x, double[,] M, double h) => Multiply(Over(M, h), x);
```

```ndsharp
(double[] X, double Conduction) Period(double[] x)
{
    x = Adv(x, Mon, D*T);                                  // switch closed
    var rest = (1 - D)*T;
    var xe = Adv(x, Moff, rest);
    if (xe[0] >= 0) return (xe, rest);
    var h0 = FindRoot(h => Adv(x, Moff, h)[0], 0, rest);   // the diode stops conducting
    x = Adv(x, Moff, h0);
    x[0] = 0;
    return (Adv(x, Midle, rest - h0), h0);
}

double[] x = [0, D*Vin, 1.0];
var h0 = 0.0;
for (int k = 0; k < 1200; k++)
    (x, h0) = Period(x);
var exact = x[1];
Console.WriteLine($"exact = {exact:F4}");
var conductionTime = h0;
Console.WriteLine($"conductionTime = {conductionTime:0.0000e+00}");
```

```text
exact = 19.8563
conductionTime = 8.2015e-07
```

### Fixed steps for comparison

```ndsharp
var Aon = Over(Mon, D*T);
int[] steps = [10, 30, 100, 300, 1000];
var err = Zeros(steps.Length);
for (int m = 0; m < steps.Length; m++)
{
    var n = steps[m];
    var h = (1 - D)*T/n;
    var Ms = Over(Moff, h);
    var Mi = Over(Midle, h);
    // one period from the exact steady state, clamping the current at each step
    var y = Multiply(Aon, x);
    for (int j = 0; j < n; j++)
    {
        if (y[0] == 0)
            y = Multiply(Mi, y);
        else
        {
            y = Multiply(Ms, y);
            if (y[0] < 0) y[0] = 0;
        }
    }
    err[m] = Abs(y[1] - x[1]);
}
for (int m = 0; m < steps.Length; m++)
    Console.WriteLine($"{steps[m],5} steps   error {err[m]:0.00e+00} V");
```

```text
   10 steps   error 1.43e-02 V
   30 steps   error 3.21e-03 V
  100 steps   error 3.91e-05 V
  300 steps   error 3.91e-05 V
 1000 steps   error 3.40e-07 V
```

```ndsharp
NewFigure();
Loglog(steps.Map(v => (double)v), err.Map(e => e + 1e-16), Orange, 2, "o-"); XLabel("steps in the off interval"); YLabel("error in one period (V)"); Title("Fixed steps converge; events are exact at once");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-009-1.png)

### The waveform

```ndsharp
double[] s = [x[0], x[1], 1.0];
var N = 100;
var t = Zeros(3*N + 1);
var i = Zeros(3*N + 1);
i[0] = s[0];
for (int k = 0; k < 3*N; k++)
{
    var j = k % N;
    var h = T/N;
    if (j < D*N)
        s = Adv(s, Mon, h);
    else if ((j - D*N + 1)*h < h0)
        s = Adv(s, Moff, h);
    else
    {
        s[0] = 0;
        s = Adv(s, Midle, h);
    }
    t[k + 1] = (k + 1)*h;
    i[k + 1] = s[0];
}
NewFigure();
Plot(t.Map(v => 1e6*v), i, Blue, 2); XLabel("time (us)"); YLabel("inductor current (A)"); Title("Three periods: charge, discharge, idle");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-011-1.png)

## Check

The steady state agrees with the formula of chapter 15.5 and the fixed-step error shrinks towards the exact result.

```ndsharp
var K = 2*L/(R*T);
Check(Abs(exact/(2*Vin/(1 + Sqrt(1 + 4*K/(D*D)))) - 1) < 0.01, "formula");
Check(h0 > 0 && h0 < (1 - D)*T, "event found");
Check(err[^1] < err[0]/10, "convergence");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

By solving each configuration exactly and finding the switching instants by root finding: the only approximation left is rounding.

## Limits

- **Zero crossings must be bracketed**: two events in one interval need care.
- Real devices are not ideal: chapter 15.2 adds their losses afterwards.

## Exercises

1. How many matrix exponentials per period here?
2. Why can they be precomputed?
3. When is small-step integration preferable?

### Solutions

```ndsharp
Console.WriteLine("1.  two or three, plus those of the root search");
Console.WriteLine("2.  for fixed intervals the matrix does not change");
Console.WriteLine("3.  with nonlinear devices, where (1) does not hold");
```

```text
1.  two or three, plus those of the root search
2.  for fixed intervals the matrix does not change
3.  with nonlinear devices, where (1) does not hold
```

## Summary

- Linear between events: exact solution, root-found events.

**Next:** [chapter 15.8](../08-the-averaged-model/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
