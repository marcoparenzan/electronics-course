# 16.8 The grid-connected inverter

**Question.** How is the current into the grid controlled?

**You need:** [chapter 16.7](../07-synchronising-with-the-grid/lesson.m.md), [chapter 15.15](../../15-power-electronics/15-clarke-park-and-space-vectors/lesson.m.md) and [chapter 13.5](../../13-automatic-control/05-the-pid-controller/lesson.m.md). **You get:** the LCL filter with its resonance, and current control in the rotating frame.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L_1, L_2$ | inverter and grid side | 3 mH, 1 mH |
| $C, R_d$ | filter capacitor, damping | 5 µF, 4 Ω |
| $R$ | total winding resistance | 0.1 Ω |
| $E$ | grid amplitude | 325 V |
| $f_{bw}$ | current loop | 500 Hz |

```ndsharp
Schematic("LCL filter between inverter and grid",
    "box 0,2 1.6,2 bridge",
    "inductor 1.6,2 3.6,2 L1",
    "capacitor 3.6,2 3.6,1 C",
    "resistor 3.6,1 3.6,-0.5 R_d",
    "inductor 3.6,2 5.6,2 L2",
    "wire 5.6,2 6.6,2",
    "vsource 6.6,2 6.6,-0.5 e",
    "wire 0,-0.5 6.6,-0.5");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Seen from the inverter voltage, with the grid as a short circuit,

$$\frac{I_2}{V} = \frac{1 + sR_dC}{s^3L_1L_2C + s^2(L_1+L_2)R_dC + s(L_1+L_2)} \tag{1}$$

It attenuates switching ripple much more than one inductor, but resonates at

$$\omega_r = \sqrt{\frac{L_1+L_2}{L_1L_2C}} \tag{2}$$

Well below resonance it is just $L = L_1+L_2$, and in the $dq$ frame, with $i = i_d + ji_q$,

$$L\dot i = v - e - (R + j\omega L)\,i \tag{3}$$

Choose $v = PI(i^* - i) + e + j\omega Li$: the grid voltage and the coupling between axes cancel, and with $k_p = L\omega_{bw}$, $k_i = R\omega_{bw}$ the loop is first order.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double L1 = 3e-3, L2 = 1e-3, C = 5e-6, Rd = 4, R = 0.1;
var L = L1 + L2;
var fres = Sqrt(L/(L1*L2*C))/(2*PI);
Console.WriteLine($"fres = {fres:F4}");
var j = Complex.ImaginaryOne;
var f = Logspace(1, 5, 2000);
var s = f.Map(x => 2*PI*j*x);

Complex[] H(double r) => s.Map(p => (1 + p*r*C)/(p*p*p*L1*L2*C + p*p*L*r*C + p*L));

var Hl = s.Map(p => 1/(p*L));
```

```text
fres = 2598.9893
```

```ndsharp
NewFigure();
Semilogx(f, Db(H(0.001)), "#8c8c8c", label: "LCL, undamped");
Semilogx(f, Db(H(Rd)), Blue, 2, label: "LCL, damped");
Semilogx(f, Db(Hl), Orange, style: "--", label: "one inductor");
XLabel("Hz"); YLabel("dB (A per V)"); Title("Inverter voltage to grid current"); Legend();
ShowFigure();

double At20k(Complex[] h) => Complex.Abs(new Complex(Interp(20e3, f, Real(h)), Interp(20e3, f, Imag(h))));

var extra_dB = 20*Log10(At20k(Hl)/At20k(H(Rd)));
Console.WriteLine($"extra_dB = {extra_dB:F4}");
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```text
extra_dB = 26.6660
```

### The current loop

```ndsharp
double w = 2*PI*50, E = 325, wbw = 2*PI*500;
double kp = L*wbw, ki = R*wbw;
var dt = 1e-5;
var N = 4000;
var t = Arange(N).Map(k => k*dt);
var reference = t.Map(x => new Complex(x >= 0.005 ? 10 : 0, x >= 0.025 ? -5 : 0));
Complex i = 0, z = 0;
var output = new Complex[N];
for (int k = 0; k < N; k++)
{
    var e = reference[k] - i;
    var v = kp*e + z + E + j*w*L*i;
    z = z + ki*e*dt;
    output[k] = i;
    i = i + dt*(v - E - (R + j*w*L)*i)/L;
}
var ms = t.Map(x => 1e3*x);
NewFigure();
Plot(ms, Real(reference), "#8c8c8c", style: "--", label: "id reference");
Plot(ms, Real(output), Blue, 2, label: "id");
Plot(ms, Imag(output), Orange, 2, label: "iq");
XLabel("time (ms)"); YLabel("A"); Title("Steps of id and iq"); Legend();
ShowFigure();
var P_W = 1.5*E*output[^1].Real;
var Q_var = -1.5*E*output[^1].Imaginary;
Console.WriteLine($"P_W = {P_W:F4}");
Console.WriteLine($"Q_var = {Q_var:F4}");
```

![Figure 3](lesson.cs_images/cell-009-1.png)

```text
P_W = 4875.0000
Q_var = 2437.5000
```

### Does the resonance make it unstable?

```ndsharp
// states i1, vc, i2 with proportional feedback of the inverter current
var A = Matrix([-(Rd + kp)/L1, -1/L1, Rd/L1], [1/C, 0, -1/C], [Rd/L2, 1/L2, -Rd/L2]);
var p = Eigenvalues(A);
Console.WriteLine($"p = [{string.Join(" ", p.Select(q => $"{q.Real:F8}{q.Imaginary:+0.00000000;-0.00000000}j"))}]");
```

```text
p = [-3169.85575889+15912.20499535j -3182.41202034+0.00000000j -3169.85575889-15912.20499535j]
```

## Check

The step response is that of a first-order system, the two axes do not disturb each other, and all poles of the filter with feedback are in the left half plane.

```ndsharp
var tau = 1/wbw;
var k0 = Find(t, x => x >= 0.005)[0];
Check(Abs(output[k0 + (int)Math.Round(tau/dt)].Real/10 - 0.63) < 0.03, "first order");
Check(Complex.Abs(output[^1] - reference[^1]) < 0.01, "reference reached");
Check(Abs(Imag(output[k0..(k0 + 2001)])).Max() < 0.01, "decoupled");
Check(p.All(q => q.Real < 0) && extra_dB > 20, "filter");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

By controlling $i_d$ for the active and $i_q$ for the reactive power, with the grid voltage fed forward.

## Limits

- The loop uses the averaged model and ignores computing and PWM delay, which limit the bandwidth and can destabilise the resonance.
- The grid has its own inductance, which moves (2).

## Exercises

1. Resonance without $L_2$ resistance, in Hz?
2. Current $i_d$ to inject 3 kW?
3. Why keep resonance between 500 Hz and the switching frequency?

### Solutions

```ndsharp
Console.WriteLine($"1.  {fres:F0} Hz");
Console.WriteLine($"2.  {3000/(1.5*E):F2} A");
Console.WriteLine("3.  above the control band and below the ripple to be removed");
```

```text
1.  2599 Hz
2.  6.15 A
3.  above the control band and below the ripple to be removed
```

## Summary

- LCL filter; $dq$ current control with feed-forward.

**Next:** [chapter 16.9](../09-power-quality-and-protection/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
