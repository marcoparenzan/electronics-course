# 18.5 Tolerances: Monte Carlo

**Question.** The worst case of chapter 18.4 says that the 1 kHz filter may be off by −10 % to +12 %. If I build many of them with random parts, what fraction meets a specification of ±5 %, and which component should get the tighter tolerance?

**You need:** [chapter 18.4](../04-tolerances-the-worst-case/lesson.m.md). **You get:** the distribution of the cutoff for random parts, the standard deviation predicted by the sensitivities, the yield against a specification, and the yield as a function of the capacitor tolerance: the quantity that decides how much a tighter part is worth.

## The setting

The filter of chapter 18.4: $R = 1.6$ kΩ with 1 % tolerance, $C = 100$ nF with 10 %, $f_c = 1/(2\pi RC)$, nominal 994.7 Hz. A tolerance only says where the value cannot be. To draw random parts we must say how it is **distributed**, and the two choices below are assumptions, not data:

| Model | Distribution of each part | Standard deviation |
|---|---|---|
| uniform | flat inside ±$t$ (a sorted batch) | $t/\sqrt3$ |
| Gaussian | bell with $\sigma = t/3$ (a process centred on the nominal value, limits at $3\sigma$) | $t/3$ |

The Gaussian parts are **not truncated**: a few exceed their tolerance, as parts that are sold with a "3σ" tolerance do.

## Equations

A random draw $x_i = x_{i,0}(1 + \tau_i)$ with $\tau_i$ of standard deviation $\sigma_i$ gives, to first order (chapter 18.4, formula (2)), a deviation of $f$

$$\frac{\delta f}{f} \approx \sum_i S_i\,\tau_i \qquad\Rightarrow\qquad \sigma_f = \sqrt{\sum_i (S_i\sigma_i)^2} \tag{1}$$

For the filter $S_R = S_C = -1$. With the uniform model $\sigma_i = t_i/\sqrt3$, so $\sigma_f$ is the root-sum-square of chapter 18.4 divided by $\sqrt3$; with the Gaussian model it is divided by 3. The sum of several independent errors tends to a bell shape whatever each one looks like; the limits of the sum never exceed the corners.

The **yield** for a specification $|\delta f/f| \le s$ is the fraction of parts that meet it,

$$Y(s) = P\!\left(\left|\frac{\delta f}{f}\right| \le s\right) \tag{2}$$

Monte Carlo estimates $Y$ by drawing $N$ parts and counting; with $N = 10^5$ the standard error of an estimated fraction $Y$ is $\sqrt{Y(1-Y)/N} \le 0.16$ %.

## Compute

$10^5$ filters for each model, and the deviation of the cutoff of each from the nominal 994.7 Hz.

```ndsharp
double R0 = 1600, C0 = 100e-9, tR = 0.01, tC = 0.10;
int N = 100000;
Seed(11);
double[] Dev(double[] r, double[] c) => Arange(N).Map(i => 100*(1/((1 + r[(int)i])*(1 + c[(int)i])) - 1));
var du = Dev(Rand(N).Map(v => tR*(2*v - 1)), Rand(N).Map(v => tC*(2*v - 1)));
var dg = Dev(Randn(N).Map(v => tR/3*v), Randn(N).Map(v => tC/3*v));
double rss = 100*Sqrt(tR*tR + tC*tC);
Console.WriteLine($"uniform : std {Std(du):F2} % (formula {rss/Sqrt(3):F2} %), range {du.Min():F2} .. {du.Max():F2} %");
Console.WriteLine($"gaussian: std {Std(dg):F2} % (formula {rss/3:F2} %), range {dg.Min():F2} .. {dg.Max():F2} %");
```

```text
uniform : std 5.85 % (formula 5.80 %), range -9.98 .. 12.18 %
gaussian: std 3.35 % (formula 3.35 %), range -12.48 .. 16.77 %
```

The standard deviations agree with (1). The uniform draws never leave the corners of chapter 18.4, −10.0 % and +12.2 %; the Gaussian ones reach well beyond them, because the model has no limit.

### The distribution

Both histograms, in percent of the 10⁵ parts per bin of 0.5 %, with the corners of the worst case.

```ndsharp
var edges = Arange(-20, 30.5, 0.5);
int nb = edges.Length - 1;
var centers = Arange(nb).Map(j => edges[(int)j] + 0.25);
var cu = new double[nb]; var cg = new double[nb];
foreach (var v in du) { int b = (int)Math.Floor((v + 20)/0.5); if (b >= 0 && b < nb) cu[b]++; }
foreach (var v in dg) { int b = (int)Math.Floor((v + 20)/0.5); if (b >= 0 && b < nb) cg[b]++; }
NewFigure();
Plot(centers, cu.Map(v => 100*v/N), Blue, 2, label: "uniform parts");
Plot(centers, cg.Map(v => 100*v/N), Orange, 2, label: "Gaussian parts");
Plot(new[] { -9.99, -9.99 }, new[] { 0.0, 9 }, "#8c8c8c", 1.5, label: "corners"); Plot(new[] { 12.23, 12.23 }, new[] { 0.0, 9 }, "#8c8c8c", 1.5);
XLabel("deviation of the cutoff (%)"); YLabel("parts per bin (%)"); Title("Random parts stay inside the corners: usually well inside"); Legend();
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

### The yield

The fraction of parts inside ±5 % and ±10 % for both models, and how often a part leaves the worst-case range of chapter 18.4 (Gaussian parts only; the uniform ones cannot).

```ndsharp
foreach (var s in new[] { 5, 10 })
    Console.WriteLine($"inside +-{s,2} %: uniform {100*du.Count(v => Abs(v) <= s)/(double)N:F2} %, Gaussian {100*dg.Count(v => Abs(v) <= s)/(double)N:F2} %");
double outside = 100*dg.Count(v => v < -9.99 || v > 12.23)/(double)N;
Console.WriteLine($"Gaussian parts outside the corners of chapter 18.4: {outside:F3} %");
```

```text
inside +- 5 %: uniform 49.93 %, Gaussian 86.54 %
inside +-10 %: uniform 95.33 %, Gaussian 99.65 %
Gaussian parts outside the corners of chapter 18.4: 0.088 %
```

With uniform 10 % capacitors **half** of the filters miss a ±5 % specification, and about 4.7 % miss ±10 % although the worst case is only 12 %; with Gaussian parts of the same nominal tolerance 86 % meet ±5 %. The distribution inside the tolerance matters as much as the tolerance: the datasheet says only the limit.

### What a better capacitor buys

The yield for ±5 % as the capacitor tolerance goes from 1 % to 20 %, resistor fixed at 1 %, uniform model, 40 000 parts per point.

```ndsharp
var tCs = new[] { 0.01, 0.02, 0.05, 0.10, 0.20 };
var Y = new double[5];
for (int j = 0; j < 5; j++)
{
    double tc = tCs[j];
    var r = Rand(40000).Map(v => tR*(2*v - 1));
    var c = Rand(40000).Map(v => tc*(2*v - 1));
    int ok = 0;
    for (int i = 0; i < 40000; i++) if (Abs(100*(1/((1 + r[i])*(1 + c[i])) - 1)) <= 5) ok++;
    Y[j] = 100.0*ok/40000;
    Console.WriteLine($"capacitor {100*tc,4:F0} %: yield {Y[j],6:F2} %");
}
NewFigure();
Semilogx(tCs.Map(v => 100*v), Y, Blue, 2, "o-");
XLabel("capacitor tolerance (%)"); YLabel("yield for ±5 % (%)"); Title("Past 5 % the capacitor decides the yield");
ShowFigure();
```

```text
capacitor    1 %: yield 100.00 %
capacitor    2 %: yield 100.00 %
capacitor    5 %: yield  94.83 %
capacitor   10 %: yield  50.16 %
capacitor   20 %: yield  24.93 %
```

![Figure 2](lesson.cs_images/cell-010-1.png)

## Check

```ndsharp
Check(Abs(Std(du)/(rss/Sqrt(3)) - 1) < 0.03, "uniform standard deviation, formula (1)");
Check(Abs(Std(dg)/(rss/3) - 1) < 0.03, "Gaussian standard deviation, formula (1)");
Check(du.Min() >= -10.0 && du.Max() <= 12.24, "uniform parts stay inside the corners");
Check(Abs(du.Count(v => Abs(v) <= 5)/(double)N - 0.50) < 0.02, "half of the uniform parts meet ±5 %");
Check(Abs(dg.Count(v => Abs(v) <= 5)/(double)N - 0.865) < 0.02, "Gaussian yield");
Check(Y[0] > 99.9 && Y[1] > 99.9, "tight capacitors: all parts meet the specification");
Check(Y[4] < 30 && Enumerable.Range(1, 4).All(j => Y[j] - Y[j - 1] <= 0.5), "the yield falls as the tolerance grows");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

With a 1 % resistor and a 10 % capacitor, a uniform batch has a standard deviation of 5.8 % in the cutoff and only **half** of it meets ±5 %; the worst case of chapter 18.4 (−10 % to +12 %) is never exceeded by uniform parts and reached by almost none. The capacitor dominates, so spending on the resistor is pointless: a 2 % capacitor gives full yield for ±5 %, and the yield falls fast once the capacitor tolerance passes the specification.

## Limits

- **The distributions are assumed.** Real parts of a given tolerance may be bimodal (the good ones taken out of the batch and sold as a tighter grade), skewed, or correlated; none of that is in the draws.
- The parts are independent. Two capacitors from the same reel or two resistors on one substrate vary together, which changes the result a lot for ratios: that is the reason matched networks exist.
- Only the initial tolerance is modelled; temperature, ageing and bias are not.
- The yields are estimates with the sampling error of (2): about 0.2 % at $10^5$ draws and up to 0.25 % at 40 000. The random numbers differ between languages (MatSharp's from the others), so the second decimal of each figure may differ.
- The filter is a formula, not a simulation of the circuit; a design with more components would also need the correlation of their sensitivities.

## Exercises

1. What yield for ±3 % do you expect with a 5 % capacitor? Check with the second plot's method.
2. Show with (1) that doubling the resistor tolerance from 1 % to 2 % hardly changes $\sigma_f$ for a 10 % capacitor.
3. For the amplifier gain of chapter 18.4 with two 1 % resistors, estimate the yield for ±1 % with the uniform model.

### Solutions

1. With $t_R = 1$ %, $t_C = 5$ % uniform, $\sigma_f = \sqrt{0.01^2 + 0.05^2}/\sqrt3 = 2.9$ %; a bell of that width would have about 68 % inside ±3 %, but the sum of two flat distributions is flatter than a bell, and a Monte Carlo run with these tolerances gives about 60 %.
2. $\sigma_f \propto \sqrt{t_R^2 + t_C^2}$: from $\sqrt{1 + 100}$ to $\sqrt{4 + 100}$ is a 1.5 % change.
3. The two contributions are of equal size, $S = 0.91$ times 1 % each, uniform on $[-0.91, 0.91]$ %; their sum has a triangular distribution of half-width 1.82 %, and the fraction inside ±1 % is $1 - (1.82 - 1)^2/1.82^2 = 80$ %.
