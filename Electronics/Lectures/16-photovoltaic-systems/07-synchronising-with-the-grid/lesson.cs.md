# 16.7 Synchronising with the grid

**Question.** How does an inverter know the angle of the grid?

**You need:** [chapter 15.15](../../15-power-electronics/15-clarke-park-and-space-vectors/lesson.m.md) and [chapter 13.5](../../13-automatic-control/05-the-pid-controller/lesson.m.md). **You get:** the phase-locked loop, designed as a control loop.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | phase amplitude | 325 V |
| $f$ | grid frequency | 50 Hz |
| $f_n, \zeta$ | wanted loop | 20 Hz, 0.707 |

```ndsharp
Schematic("Phase-locked loop in the rotating frame",
    "terminal 0,0 v_{abc}",
    "wire 0,0 1,0",
    "box 1,0 2.6,0 Park",
    "wire 2.6,0 3.6,0",
    "box 3.6,0 5,0 PI",
    "wire 5,0 6,0",
    "box 6,0 7.6,0 1/s",
    "wire 7.6,0 8.6,0",
    "terminal 8.6,0 θ",
    "wire 8,0 8,-1.4",
    "wire 8,-1.4 1.8,-1.4",
    "wire 1.8,-1.4 1.8,-0.2");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Apply Park (chapter 15.15) with the **estimated** angle $\hat\theta$ to the grid voltage. The second component is

$$v_q = V\sin(\theta - \hat\theta) \approx V(\theta - \hat\theta) \tag{1}$$

a measure of the angle error. A PI controller turns it into a frequency and an integrator into the angle:

$$\hat\omega = \omega_0 + k_pv_q + k_i\int v_q\,dt, \qquad \dot{\hat\theta} = \hat\omega$$

The linear loop is second order:

$$\frac{\hat\Theta}{\Theta} = \frac{k_pVs + k_iV}{s^2 + k_pVs + k_iV} \;\Rightarrow\; k_i = \frac{\omega_n^2}{V}, \quad k_p = \frac{2\zeta\omega_n}{V} \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double V = 325, wn = 2*PI*20, zeta = 1/Sqrt(2);
var kp = 2*zeta*wn/V;
var ki = wn*wn/V;
var dt = 5e-5;
var N = 12000;
var t = Arange(N).Map(k => k*dt);
Console.WriteLine($"kp = {kp:F4}");
Console.WriteLine($"ki = {ki:F4}");
```

```text
kp = 0.5468
ki = 48.5888
```

```ndsharp
// 30 degree phase jump at 0.1 s, frequency step to 50.5 Hz at 0.3 s
var f = t.Map(x => x >= 0.3 ? 50.5 : 50.0);
var theta = CumSum(f.Map(x => 2*PI*x*dt)).Map(t, (a, x) => a + (x >= 0.1 ? PI/6 : 0));
var j = Complex.ImaginaryOne;
double th = 0, z = 0;
double[] err = Zeros(N), fe = Zeros(N);
for (int k = 0; k < N; k++)
{
    var s = V*Complex.Exp(j*theta[k]);             // space vector of the grid
    var vq = (s*Complex.Exp(-j*th)).Imaginary;
    z = z + ki*vq*dt;
    var w = 2*PI*50 + kp*vq + z;
    err[k] = Complex.Exp(j*(theta[k] - th)).Phase;
    fe[k] = w/(2*PI);
    th = th + w*dt;
}
```

```ndsharp
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(t, err.Map(x => x*180/PI), Orange, 2); YLabel("angle error (deg)"); Title("Phase jump, then frequency step");
Subplot(2, 1, 2); Plot(t, f, "#8c8c8c", style: "--", label: "grid"); Plot(t, fe, Blue, 2, label: "estimate"); YLabel("Hz"); XLabel("time (s)"); Legend();
ShowFigure();
var errorBeforeJump = Abs(err[1998]);
var settle = t[Find(N, k => Abs(err[k]) > PI/180 && t[k] < 0.3)[^1]] - 0.1;
Console.WriteLine($"errorBeforeJump = {errorBeforeJump:G4}");
Console.WriteLine($"settle = {settle:F4}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
errorBeforeJump = 2.906E-06
settle = 0.0367
```

### The poles

```ndsharp
var poles = Roots(1, kp*V, ki*V);
Console.WriteLine($"poles = [{string.Join(" ", poles.Select(q => $"{q.Real:F8}{q.Imaginary:+0.00000000;-0.00000000}j"))}]");
var checkWn = Complex.Abs(poles[0])/(2*PI);
Console.WriteLine($"checkWn = {checkWn:F4}");
```

```text
poles = [-88.85765876+88.85765876j -88.85765876-88.85765876j]
checkWn = 20.0000
```

## Check

The error returns to zero after both disturbances (the loop has two integrators) and the frequency estimate follows.

```ndsharp
Check(Abs(err[5998]) < 1e-3 && Abs(err[^1]) < 1e-3, "locks");
Check(Abs(fe[^1] - 50.5) < 1e-3, "frequency");
Check(poles.All(q => Abs(q.Magnitude - wn) < 1e-6 && q.Real < 0), "(2)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

With a feedback loop that rotates its own reference until the quadrature voltage is zero.

## Limits

- **Unbalance and harmonics** of the grid appear in $v_q$; a lower bandwidth or a filter is then needed.
- The estimated frequency jumps during a phase jump: protection functions must allow for it.

## Exercises

1. Why a PI and not just a gain?
2. Effect of halving $f_n$?
3. What is $v_d$ when locked?

### Solutions

```ndsharp
Console.WriteLine("1.  a gain alone leaves a constant angle error for a frequency offset");
Console.WriteLine("2.  twice as slow, half the noise bandwidth");
Console.WriteLine($"3.  the amplitude, {V:G6} V");
```

```text
1.  a gain alone leaves a constant angle error for a frequency offset
2.  twice as slow, half the noise bandwidth
3.  the amplitude, 325 V
```

## Summary

- PLL: a second-order loop whose error is $v_q$.

**Next:** [chapter 16.8](../08-the-grid-connected-inverter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
