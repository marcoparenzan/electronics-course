# 5.6 Small signals

**Question.** A diode carrying 1 mA receives a small extra sine. How large a signal can it take before "linear" stops being true?

**You need:** [chapter 5.2](../02-the-diode-equation-and-the-load-line/lesson.m.md) and [chapter 3.3](../../03-complex-numbers-and-alternating-current/03-impedance/lesson.m.md). **You get:** linearisation at an operating point, the small-signal resistance, and the size of the distortion.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_Q, V_Q$ | operating point | 1 mA |
| $i_d, v_d$ | small changes around it | |
| $r_d$ | small-signal resistance | |

```ndsharp
Schematic("Bias from a current source, signal through a capacitor",
    "isource 0,0 0,3 @left I_Q",
    "wire 0,3 3,3",
    "diode 3,3 3,0 D",
    "capacitor 3,3 5,3 C",
    "resistor 5,3 7,3 R",
    "acsource 7,3 7,0 v_s",
    "wire 0,0 7,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Linearise

Write $v = V_Q + v_d$ in the diode law and expand:

$$i = I_Q\,e^{v_d/V_t} = I_Q\left(1 + \frac{v_d}{V_t} + \frac12\left(\frac{v_d}{V_t}\right)^2 + \dots\right) \tag{1}$$

Keeping the first two terms, $i_d = v_d/r_d$ with

$$r_d = \frac{V_t}{I_Q} \tag{2}$$

26 Ω at 1 mA. **The bias chooses the resistance**: an electronically variable resistor.

### Two analyses, superposed

1. DC: find $I_Q$ with the signal off.
2. AC: replace the diode by $r_d$, turn off the DC sources, solve with chapter 3.

### The error

For $v_d = A\sin\omega t$ the square term of (1) produces a second harmonic. Its size relative to the fundamental is

$$\frac{I_2}{I_1} \approx \frac{A}{4V_t} \tag{3}$$

For 1% distortion, $A$ must stay near **1 mV**.

## Compute

Small-signal analysis by the solver (it linearises at the operating point by itself): 1 V of source at 1 kHz through 1 kΩ and 100 µF, so that the result is the gain.

```ndsharp
var Vt = 8.617333262e-5 * 300;
var IQ = 1e-3;
var rd = Vt / IQ;
Console.WriteLine($"rd = {rd:G5} ohm");
string[] net = { "I1 0 d 1m", "D1 d 0", "C1 d x 100u", "R1 x s 1k", "V1 s 0 ac(1,0)" };
var r = CircuitAc(net, 1000);
var H = r.NodeVoltages["d"][0];
Console.WriteLine($"gain to the diode: {H.Magnitude:F5}, divider rd/(R+rd): {rd/(1e3 + rd):F5}");
```

```text
rd = 25.852 ohm
gain to the diode: 0.02520, divider rd/(R+rd): 0.02520
```

### Distortion, from the exact exponential

```ndsharp
var N = 1024;
var th = Arange(N).Map(k => 2 * PI * k / N);
var amps = new double[] { 1, 5, 10, 20, 40 }.Map(a => a * 1e-3);
var d = Zeros(amps.Length);
for (int k = 0; k < amps.Length; k++)
{
    var i = th.Map(a => IQ * (Exp(amps[k] * Sin(a) / Vt) - 1));
    var X = Spectrum(i);
    d[k] = X[2].Magnitude / X[1].Magnitude;
    Console.WriteLine($"A = {1000*amps[k],2:F0} mV: second harmonic {100*d[k]:F1}% (rule: {100*amps[k]/(4*Vt):F1}%)");
}
```

```text
A =  1 mV: second harmonic 1.0% (rule: 1.0%)
A =  5 mV: second harmonic 4.8% (rule: 4.8%)
A = 10 mV: second harmonic 9.6% (rule: 9.7%)
A = 20 mV: second harmonic 18.9% (rule: 19.3%)
A = 40 mV: second harmonic 35.3% (rule: 38.7%)
```

```ndsharp
var A = 30e-3;
var periods = th.Map(a => a / (2 * PI));
NewFigure();
Plot(periods, th.Map(a => 1000 * IQ * Exp(A * Sin(a) / Vt)), Blue, 2, label: "exact");
Plot(periods, th.Map(a => 1000 * IQ * (1 + A * Sin(a) / Vt)), Orange, 2, label: "linear");
Legend(); XLabel("periods"); YLabel("current (mA)"); Title("30 mV of signal is not small");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

## Check

**First:** the solver gain equals the divider. **Second:** the derivative of the exact law by finite differences equals $1/r_d$. **Third:** rule (3) for small amplitudes.

```ndsharp
Check(Abs(H.Magnitude - rd / (1e3 + rd)) < 1e-4, "divider");
var h = 1e-6;
Check(Abs((IQ * Exp(h / Vt) - IQ * Exp(-h / Vt)) / (2 * h) - 1 / rd) < 1e-6 / rd, "derivative");
Check(Abs(d[0] / (amps[0] / (4 * Vt)) - 1) < 0.01, "(3)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A few millivolts. At 5 mV the second harmonic is already near 5%. This is why transistor amplifiers use feedback (chapter 9.2).

## Limits

- **The junction capacitance** of chapter 5.1 matters at high frequency and is not in this model.
- **A series resistance** of the diode adds to $r_d$ and reduces the distortion.
- **The operating point moves** if the signal is large enough to be rectified.

## Exercises

1. $r_d$ at 10 mA?
2. $I_Q$ for $r_d = 1$ kΩ?
3. Distortion at 2 mV?

### Solutions

```ndsharp
Console.WriteLine($"1.  {Vt/10e-3:F2} ohm");
Console.WriteLine($"2.  {1e6*Vt/1e3:F1} uA");
Console.WriteLine($"3.  {100*2e-3/(4*Vt):F1}%");
```

```text
1.  2.59 ohm
2.  25.9 uA
3.  1.9%
```

## Summary

- Small signals see the tangent at the operating point.
- $r_d = V_t/I_Q$.
- Distortion grows in proportion to the amplitude.

**Next:** [chapter 5.7](../07-workshop-a-linear-power-supply/lesson.m.md) builds a power supply.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics, on small-signal models.
