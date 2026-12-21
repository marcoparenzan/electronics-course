# 9.3 Feedback, bandwidth and distortion

**Question.** Feedback costs gain. What else does it buy?

**You need:** [chapter 9.1](../01-negative-feedback/lesson.m.md) and [chapter 7.7](../../07-one-transistor-amplifiers/07-distortion/lesson.m.md). **You get:** wider bandwidth and less distortion, both by $1+T$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A_0, f_p$ | open-loop gain and pole | 1000, 1 kHz |
| $\beta$ | | 0 to 0.1 |

## Equations

With a one-pole amplifier $A(s) = A_0/(1 + s/\omega_p)$, equation (1) of chapter 9.1 gives

$$A_f(s) = \frac{A_0/(1+A_0\beta)}{1 + s/[\omega_p (1 + A_0\beta)]} \tag{1}$$

Gain divided by $1+T$, bandwidth multiplied by it: the **product stays** $A_0 f_p$.

For a curved amplifier $y = g(x)$, with feedback the output solves

$$y = g(u - \beta y) \tag{2}$$

The distortion of the amplifier is divided by about $1+T$, at the same output level. It does nothing once the amplifier saturates: there the loop gain is zero.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double A0 = 1000, fp = 1e3;
double[] betas = { 0, 0.009, 0.099 };
var f = Logspace(1, 7, 400);
double[] bw = Zeros(3), g0 = Zeros(3);
var j = Complex.ImaginaryOne;
NewFigure();
for (int k = 0; k < 3; k++)
{
    var H = f.Map(x => A0 / (1 + j*x/fp));
    var Hf = H.Map(h => h / (1 + h*betas[k]));
    Semilogx(f, Db(Hf), Blue, 2);
    bw[k] = f[Find(Abs(Hf), x => x < Hf[0].Magnitude/Sqrt(2))[0]];
    g0[k] = Hf[0].Magnitude;
}
XLabel("frequency (Hz)"); YLabel("gain (dB)"); Title("Less gain, more bandwidth");
ShowFigure();
for (int k = 0; k < 3; k++)
    Console.WriteLine($"gain {g0[k],6:F0}   bandwidth {bw[k],7:F0} Hz   product {g0[k]*bw[k]/1e6:F2} MHz");
```

![Figure 1](lesson.cs_images/cell-005-1.png)

```text
gain   1000   bandwidth    1035 Hz   product 1.04 MHz
gain    100   bandwidth   10175 Hz   product 1.02 MHz
gain     10   bandwidth  103523 Hz   product 1.04 MHz
```

### Distortion

An amplifier of gain 100 that compresses, $g(x) = \tanh(100x + 0.15) - \tanh 0.15$, driven for the same output of 0.5.

```ndsharp
double G(double x) => Tanh(100*x + 0.15) - Tanh(0.15);

var N = 256;
var th = Arange(N).Map(k => 2*PI*k/N);
// open loop: find the input for an output amplitude of 0.5
var xin = th.Map(a => (Atanh(0.5*Sin(a) + Tanh(0.15)) - 0.15) / 100);      // exact inverse
var X = Spectrum(xin);
var x1 = th.Map(a => (2*X[1].Magnitude/N) * Sin(a));                       // the same input without its distortion
var y1 = x1.Map(v => G(v));

double[] Closed(double[] u, double beta) => u.Map(un => FindRoot(v => v - G(un - beta*v), -2, 2));

var beta = 0.09;
var T = 100*(1 - Pow(Tanh(0.15), 2))*beta;
var u = x1.Map(v => v*(1 + T));
var y2 = Closed(u, beta);

double Thd(double[] y)
{
    var mean = y.Average();
    var Y = Abs(Spectrum(y.Map(v => v - mean)));
    return Norm(Y[2..8]) / Y[1];
}

Console.WriteLine($"open loop THD {100*Thd(y1):F2}%;  closed loop {100*Thd(y2):F3}%;  1 + T = {1 + T:F1}");
```

```text
open loop THD 4.29%;  closed loop 0.669%;  1 + T = 9.8
```

```ndsharp
double[] Residue(double[] y)
{
    var Y = Spectrum(y).Map(c => c * 2 / y.Length);
    return y.Map(th, (v, a) => v - Y[0].Real/2 - (Y[1]*Complex.Exp(j*a)).Real);       // what is left without mean and fundamental
}

var periods = th.Map(a => a/(2*PI));
NewFigure();
Plot(periods, Residue(y1), Orange, 2, label: "open loop");
Plot(periods, Residue(y2), Blue, 2, label: "with feedback");
Legend(); XLabel("periods"); YLabel("distortion"); Title("What is left after removing the sine");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

## Check

The constant product from (1), and the distortion improved by about $1+T$.

```ndsharp
Check(Abs(g0.Map(bw, (a, b) => a*b/(A0*fp) - 1)).Max() < 0.05, "(1)");
var ratio = Thd(y1) / Thd(y2);
Console.WriteLine($"ratio = {ratio:F4}");
Check(ratio > 0.6*(1+T) && ratio < 1.6*(1+T), "distortion");
Console.WriteLine("all checks passed");
```

```text
ratio = 6.4187
all checks passed
```

### Answer

Bandwidth and linearity. The bandwidth grows by exactly the factor lost in gain; the distortion falls by a factor of the same order, here somewhat less than $1+T$ because the loop gain changes over the wave.

## Limits

- **Two or more poles** make the closed loop peak or oscillate (9.4).
- **Noise at the input is not reduced** by feedback.
- **Saturation and slew rate** are not cured.

## Exercises

1. Bandwidth at a closed gain of 100 with $GBW = 1$ MHz?
2. Why feed back around the output stage in particular?
3. Distortion 2% open loop, $T = 99$: closed loop?

### Solutions

```ndsharp
Console.WriteLine($"1.  10 kHz\n2.  it distorts most, and feedback divides what happens inside the loop\n3.  about {2.0/100:F2}%");
```

```text
1.  10 kHz
2.  it distorts most, and feedback divides what happens inside the loop
3.  about 0.02%
```

## Summary

- Gain × bandwidth constant.
- Distortion divided by $1+T$ while the amplifier is linear enough.

**Next:** [chapter 9.4](../04-loop-gain-when-feedback-oscillates/lesson.m.md): the danger.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
