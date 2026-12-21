# 13.11 Discretisation

**Question.** How does a differential equation become a difference equation, and can the method make a stable system unstable?

**You need:** [chapter 13.10](../10-sampling/lesson.m.md). **You get:** forward and backward Euler, Tustin, zero-order hold, in the z plane.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $H(s)$ | $\omega_n^2/(s^2+2\zeta\omega_ns+\omega_n^2)$ | $\omega_n = 10$, $\zeta = 0.1$ |
| $T$ | step | 50 ms |

## Equations

$z = e^{sT}$ is the exact relation between a continuous pole $s$ and the pole $z$ of its samples. The other methods approximate it:

$$\text{forward: } z = 1 + sT, \quad \text{backward: } z = \frac{1}{1-sT}, \quad \text{Tustin: } z = \frac{1+sT/2}{1-sT/2} \tag{1}$$

A discrete system is stable when **all poles are inside the unit circle**. Backward and Tustin map the whole left half plane inside it; forward Euler does not: a pole $p$ needs $|1+pT| < 1$.

**Zero-order hold**: exact for an input constant over each step,

$$x_{k+1} = e^{AT}x_k + \left(\int_0^T e^{A\tau}d\tau\right)B\,u_k \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string Z(Complex z) => $"{z.Real:F4}{z.Imaginary:+0.0000;-0.0000}j";
double wn = 10, z = 0.1, T = 0.05;
double W = wn*wn*T*T, D = 2*z*wn*T;
var s = Roots(1, 2*z*wn, wn*wn);
Console.WriteLine($"s = [{string.Join(" ", s.Select(Z))}]");
double[] af = [1, D - 2, 1 - D + W], bf = [0, 0, W];
double[] ab = [1 + D + W, -2 - D, 1], bb = [W, 0, 0];
double[] at = [4 + 2*D + W, -8 + 2*W, 4 - 2*D + W], bt = [W, 2*W, W];
var M = Expm(Matrix([0, T, 0], [-wn*wn*T, -2*z*wn*T, wn*wn*T], [0, 0, 0]));
var Ad = Matrix([M[0, 0], M[0, 1]], [M[1, 0], M[1, 1]]);
double[] Bd = [M[0, 2], M[1, 2]];
var sets = new[] { Roots(af), Roots(ab), Roots(at), Eigenvalues(Ad) };
var radius = sets.Map(p => p.Max(Complex.Abs));
Console.WriteLine($"radius = {Show(radius)}");
```

```text
s = [-1.0000+9.9499j -1.0000-9.9499j]
radius = [1.0724 0.8607 0.9540 0.9512]
```

```ndsharp
var th = Linspace(0, 2*PI, 200);
NewFigure();
Plot(th.Map(Cos), th.Map(Sin), "#8c8c8c", label: "unit circle"); AxisEqual(); Grid();
var marks = new[] { "x", "s", "x", "o" };
var colors = new[] { Orange, "#8c8c8c", Black, Blue };
var names = new[] { "forward", "backward", "Tustin", "ZOH" };
for (int m = 0; m < 4; m++) Plot(Real(sets[m]), Imag(sets[m]), colors[m], style: marks[m], label: names[m]);
Legend(); Title("The same two poles, four ways");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

### Step responses

```ndsharp
var N = 61;
var k = Arange(N);
var u = Ones(N);
var yt = Filter(bt, at, u);
var yb = Filter(bb, ab, u);
var x = new double[2];
var yz = Zeros(N);
for (int m = 0; m < N; m++)
{
    yz[m] = x[0];
    x = Multiply(Ad, x).Map(Bd, (p, q) => p + q);
}
var tt = k.Map(v => v*T);
var wd = wn*Sqrt(1 - z*z);
var exact = tt.Map(v => 1 - Exp(-z*wn*v)*(Cos(wd*v) + z/Sqrt(1 - z*z)*Sin(wd*v)));
NewFigure();
Plot(tt, exact, "#8c8c8c", 4, label: "exact"); Plot(tt, yz, Blue, style: "o", label: "ZOH");
Plot(tt, yt, Black, label: "Tustin"); Plot(tt, yb, Orange, 2, label: "backward");
Legend("lower right"); XLabel("time (s)"); YLabel("output");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

## Check

Forward Euler is unstable at this step; the zero-order hold gives the exact samples.

```ndsharp
Check(radius[0] > 1 && radius[1..].All(r => r < 1), "stability");
Check(yz.Map(exact, (p, q) => Abs(p - q)).Max() < 1e-9, "(2)");
var sampled = s.Select(p => Complex.Exp(p*T).Imaginary).OrderBy(v => v).ToArray();
var held = Imag(sets[3]).OrderBy(v => v).ToArray();
Check(held.Map(sampled, (p, q) => Abs(p - q)).Max() < 1e-9, "z = exp(sT)");
Check(yt.Map(exact, (p, q) => Abs(p - q)).Max() < yb.Map(exact, (p, q) => Abs(p - q)).Max(), "Tustin better than backward");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

By replacing the derivative; and yes: forward Euler turns this damped system into a growing one. Backward Euler over-damps, Tustin stays close, zero-order hold is exact for held inputs.

## Limits

- **Tustin warps frequency**: $\omega_d = \frac2T\tan(\omega T/2)$; prewarp if one frequency matters.
- A step of a tenth of the fastest time constant makes all methods similar.

## Exercises

1. Largest forward-Euler step for this system?
2. Where does Tustin send $s = j\infty$?
3. Forward Euler for a pole at $-100$?

### Solutions

```ndsharp
Console.WriteLine($"1.  {1e3*2*z/wn:F0} ms");
Console.WriteLine("2.  to z = -1");
Console.WriteLine($"3.  T below {1e3*2/100:F0} ms");
```

```text
1.  20 ms
2.  to z = -1
3.  T below 20 ms
```

## Summary

- $z = e^{sT}$; methods are approximations of it.
- Check the radius of the poles.

**Next:** [chapter 13.12](../12-frequency-response-of-discrete-systems/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
