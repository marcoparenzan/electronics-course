# 13.7 Lead and lag design on Bode

**Question.** How do we get 50 degrees of phase margin without giving up gain at low frequency?

**You need:** [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md). **You get:** a lead compensator and a lag compensator for the same loop.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s(s+1))$ |
| $K$ | gain required by the ramp error | 10 |
| $PM$ | wanted phase margin | at least 45° |

```ndsharp
Schematic("Compensator in series with the plant",
    "terminal 0,2 @left r",
    "box 0,2 2,2 r-y",
    "box 2,2 4,2 K C(s)",
    "box 4,2 6,2 G(s)",
    "wire 6,2 8,2",
    "terminal 8,2 @right y",
    "wire 7,2 7,0.5",
    "wire 7,0.5 1,0.5",
    "wire 1,0.5 1,1.62");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

With $C = 1$ the loop $K/(s(s+1))$ crosses 0 dB near 3 rad/s with little phase margin.

**Lead**: add phase at crossover.

$$C(s) = \frac{1 + s/z}{1 + s/p}, \quad \alpha = \frac pz = \frac{1+\sin\phi_m}{1-\sin\phi_m}, \quad \omega_m = \sqrt{zp} \tag{1}$$

Choose $\phi_m$ = missing margin plus a few degrees; place $\omega_m$ where $|KG| = 1/\sqrt\alpha$: that becomes the new crossover.

**Lag**: instead, lower the gain so that the loop crosses where the plant still has enough phase:

$$C(s) = \frac{1 + s/z}{1 + \beta s/z}, \qquad \beta = |KG(j\omega_c)|, \quad z = \omega_c/10 \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// exact response of b(s)/a(s) to a unit step on the time grid t
double[] TfStep(double[] b, double[] a, double[] t)
{
    var a0 = a[0];
    var an = a.Map(v => v/a0);
    int n = an.Length - 1;
    var bn = Concat(Zeros(n + 1 - b.Length), b.Map(v => v/a0));
    var h = t[1] - t[0];
    var M = new double[n + 1, n + 1];                // state matrix times the step, input as a last column
    for (int i = 0; i < n - 1; i++) M[i, i + 1] = h;
    for (int j = 0; j < n; j++) M[n - 1, j] = -an[n - j]*h;
    M[n - 1, n] = h;
    var C = new double[n];
    for (int i = 0; i < n; i++) C[i] = bn[n - i] - bn[0]*an[n - i];
    var Md = Expm(M);
    var x = new double[n];
    var y = new double[t.Length];
    for (int k = 0; k < t.Length; k++)
    {
        var next = new double[n];
        y[k] = bn[0];
        for (int i = 0; i < n; i++)
        {
            y[k] += C[i]*x[i];
            next[i] = Md[i, n];
            for (int j = 0; j < n; j++) next[i] += Md[i, j]*x[j];
        }
        x = next;
    }
    return y;
}

// sum of two polynomials of different length
double[] PolyAdd(double[] p, double[] q)
{
    var m = Max(p.Length, q.Length);
    return Concat(Zeros(m - p.Length), p).Map(Concat(Zeros(m - q.Length), q), (u, v) => u + v);
}
```

```ndsharp
var K = 10.0;
var j = Complex.ImaginaryOne;
Complex G(Complex s) => K/(s*(s + 1));
double Wco(Func<Complex, Complex> L) => FindRoot(w => Complex.Abs(L(j*w)) - 1, 0.01, 100);
double Pm(Func<Complex, Complex> L) => 180 + L(j*Wco(L)).Phase*180/PI;

var before = new[] { Wco(G), Pm(G) };
Console.WriteLine($"before = {Show(before)}");
```

```text
before = [3.0842 17.9642]
```

```ndsharp
// lead
var phi = (50 - Pm(G) + 8)*PI/180;
var alpha = (1 + Sin(phi))/(1 - Sin(phi));
Console.WriteLine($"alpha = {alpha:F4}");
var wm = FindRoot(w => Complex.Abs(G(j*w)) - 1/Sqrt(alpha), 0.1, 100);
double z = wm/Sqrt(alpha), p = wm*Sqrt(alpha);
Complex Llead(Complex s) => G(s)*(1 + s/z)/(1 + s/p);

var lead = new[] { Wco(Llead), Pm(Llead) };
Console.WriteLine($"lead = {Show(lead)}");
// lag: crossover where the plant phase is -125 degrees
var wl = Tan(35*PI/180);
var beta = Complex.Abs(G(j*wl));
var zl = wl/10;
Complex Llag(Complex s) => G(s)*(1 + s/zl)/(1 + beta*s/zl);

var lag = new[] { Wco(Llag), Pm(Llag) };
Console.WriteLine($"lag = {Show(lag)}");
```

```text
alpha = 4.6064
lead = [4.5791 52.3547]
lag = [0.7028 49.6989]
```

```ndsharp
var w = Logspace(-3, 2, 600);
var sw = w.Map(v => j*v);
double[] Ph(Complex[] h) => Degrees(CumSum(Arange(h.Length).Map(k => k == 0 ? h[0].Phase : (h[(int)k]/h[(int)k - 1]).Phase)));

var curves = new[] { (H: sw.Map(G), Color: "#8c8c8c", Name: "plain"), (H: sw.Map(Llead), Color: Blue, Name: "lead"), (H: sw.Map(Llag), Color: Orange, Name: "lag") };
NewFigure(6.2, 5.6);
Subplot(2, 1, 1);
foreach (var (h, color, name) in curves) Semilogx(w, Db(h), color, 2, label: name);
YLabel("gain (dB)"); Title("Loop gain"); Legend("lower left");
Subplot(2, 1, 2);
foreach (var (h, color, name) in curves) Semilogx(w, Ph(h), color, 2);
YLabel("phase (deg)"); XLabel("rad/s");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-009-1.png)

### Step responses

```ndsharp
var t = Arange(2401).Map(k => k*0.005);
var y0 = TfStep(new[] { K }, new[] { 1, 1, K }, t);
var n1 = new[] { K/z, K };
var d1 = Convolve([1, 1, 0], [1/p, 1]);
var y1 = TfStep(n1, PolyAdd(d1, n1), t);
var n2 = new[] { K/zl, K };
var d2 = Convolve([1, 1, 0], [beta/zl, 1]);
var y2 = TfStep(n2, PolyAdd(d2, n2), t);
NewFigure();
Plot(t, y0, "#8c8c8c", label: "plain");
Plot(t, y1, Blue, 2, label: "lead");
Plot(t, y2, Orange, 2, label: "lag");
Legend(); XLabel("time (s)"); YLabel("output");
ShowFigure();
var overshoot = new[] { y0, y1, y2 }.Map(y => 100*(y.Max() - 1));
Console.WriteLine($"overshoot = {Show(overshoot)}");
```

![Figure 3](lesson.cs_images/cell-011-1.png)

```text
overshoot = [60.4675 19.8049 22.3282]
```

## Check

Both designs exceed 45° with the same low-frequency gain; the lead is faster, the lag slower.

```ndsharp
Check(before[1] < 25, "too little margin");
Check(lead[1] > 45 && lag[1] > 45, "designs");
Check(lead[0] > before[0] && lag[0] < before[0], "speed");
Check(overshoot[1] < overshoot[0] - 20 && overshoot[2] < overshoot[0] - 20, "calmer");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Either add phase at the crossover (lead: faster, more high-frequency gain) or move the crossover down (lag: slower, quieter).

## Limits

- **Lead amplifies noise** by up to $\alpha$.
- The lag leaves a slow tail, from its pole-zero pair.

## Exercises

1. $\alpha$ for 45° of lead?
2. Largest lead from one section?
3. Which controller is a PI similar to?

### Solutions

```ndsharp
Console.WriteLine($"1.  {(1 + Sin(PI/4))/(1 - Sin(PI/4)):F2}");
Console.WriteLine("2.  below 90 degrees");
Console.WriteLine("3.  to a lag with its pole at zero");
```

```text
1.  5.83
2.  below 90 degrees
3.  to a lag with its pole at zero
```

## Summary

- Lead raises phase, lag lowers gain.

**Next:** [chapter 13.8](../08-a-controller-made-of-op-amps/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
