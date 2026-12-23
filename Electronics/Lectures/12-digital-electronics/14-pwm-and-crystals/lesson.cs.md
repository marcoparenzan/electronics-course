# 12.14 PWM and crystals

**Question.** Two last uses of the timer. First: can the CONTROL pin turn the clock into a modulator, whose pulses carry a signal that a simple filter recovers? Second: an RC clock is good to a few percent at best and drifts with the temperature. What do you use when a second a day matters, and why does it work?

**You need:** [chapter 12.9](../09-inside-the-555/lesson.m.md), [chapter 12.11](../11-the-astable/lesson.m.md), [chapter 15.12](../../15-power-electronics/12-pulse-width-modulation/lesson.m.md) and [chapter 10.9](../../10-operational-amplifiers/09-oscillators/lesson.m.md). **You get:** the astable with a voltage on the CONTROL pin as a pulse-width modulator, and the signal recovered by an RC filter; the quartz crystal as a series and a parallel resonance with a very high quality factor; and what the two clocks cost in seconds per day.

All the crystal numbers and the temperature coefficients are **chosen for this lesson** as typical orders of magnitude. They are not taken from any part.

## The circuit

The astable of chapter 12.11 with $R_1 = R_2 = 10$ kΩ and $C = 10$ nF, so that the carrier is near 4.8 kHz, and a voltage $v_{ctl}(t)$ forced on the CONTROL pin: a sine of 100 Hz around the open-pin value, $v_{ctl} = 6\ \text{V} + 1.2\ \text{V}\,\sin 2\pi f_m t$. The output goes through a first-order RC low-pass filter with $f_c = 400$ Hz.

| Symbol | Meaning | Value |
|---|---|---|
| $v_{ctl}$ | voltage on the CONTROL pin | $6 \pm 1.2$ V, 100 Hz |
| $V_{CC}$ | supply | 9 V |
| $f_m,\ f_c$ | signal and filter cut-off frequency | 100 Hz, 400 Hz |
| $R_m,\ L_m,\ C_m$ | motional arm of the crystal | 50 Ω, 79.2 mH, 20 fF |
| $C_p$ | capacitance of the holder and the leads | 5 pF |

```ndsharp
Schematic("A 555 as a pulse-width modulator",
    "terminal 0,6 @left V_{CC}",
    "wire 0,6 2,6",
    "wire 2,6 4,6",
    "wire 4,6 4,5.5",
    "resistor 2,6 2,3.6 R_1",
    "resistor 2,3.6 2,1.2 R_2",
    "capacitor 2,1.2 2,0 C",
    "ground 2,0",
    "dot 2,3.6",
    "dot 2,1.2",
    "wire 2,3.6 3.5,3.6",
    "wire 2,1.2 3.5,1.2",
    "wire 3.5,0.5 5.5,0.5",
    "wire 5.5,0.5 5.5,5.5",
    "wire 5.5,5.5 3.5,5.5",
    "wire 3.5,5.5 3.5,0.5",
    "text 4.5,3 555",
    "wire 4.5,0.5 4.5,0",
    "ground 4.5,0",
    "vsource 5,7.5 2,7.5 v_{ctl}",
    "wire 5,5.5 5,7.5",
    "wire 2,7.5 1,7.5",
    "ground 1,7.5",
    "wire 5.5,3 7,3",
    "resistor 7,3 10,3 R_f",
    "capacitor 10,3 10,0.8 C_f",
    "ground 10,0.8",
    "dot 10,3",
    "wire 10,3 12,3",
    "terminal 12,3 @right v_{out}");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

With $v_{ctl}$ on the CONTROL pin the thresholds are $V_H = v_{ctl}$ and $V_L = \tfrac12 v_{ctl}$ (chapter 12.9). The discharge goes from $V_H$ to $\tfrac12 V_H$ whatever $V_H$ is, so it lasts the same time. The charge does not:

$$t_L = \ln 2\; R_2 C, \qquad t_H = (R_1+R_2)\,C\,\ln\frac{V_{CC} - \tfrac12 v_{ctl}}{V_{CC} - v_{ctl}}, \qquad D = \frac{t_H}{t_H + t_L} \tag{1}$$

A larger $v_{ctl}$ gives a longer high time: the duty cycle follows the control voltage. The average of the output over a carrier period is $V_{CC}D$. A low-pass filter well below the carrier keeps that average and removes the pulses; a first-order one multiplies the component at $f_m$ by

$$|H(f_m)| = \frac{1}{\sqrt{1 + (f_m/f_c)^2}} \tag{2}$$

**The crystal.** Its electrical model is a series branch $R_m, L_m, C_m$ (the motion of the quartz) in parallel with the capacitance $C_p$ of the holder. It has two resonances, one in series and one in parallel:

$$f_s = \frac{1}{2\pi\sqrt{L_m C_m}}, \qquad f_p = f_s\sqrt{1 + \frac{C_m}{C_p}} \approx f_s\left(1 + \frac{C_m}{2C_p}\right), \qquad Q = \frac{2\pi f_s L_m}{R_m} \tag{3}$$

Between $f_s$ and $f_p$ the crystal looks inductive, and that narrow band is where an oscillator uses it. The half-power width of the series resonance is $f_s/Q$.

**The clock error** from a fractional frequency error of $\varepsilon$ parts per million, in seconds a day:

$$\Delta t = \varepsilon \cdot 10^{-6} \times 86\,400\ \text{s} \tag{4}$$

## Compute

```ndsharp
double Vcc = 9;
int Latch(int q, double thr, double trg, double vh, double vl) => trg < vl ? 1 : thr > vh ? 0 : q;
(double[] t, double[] q, double[] vc) Pwm555(double R1, double R2, double C, double Vcc, double vc0, double am, double fm, double tend, int per)
{
    double dt = Log(2)*(R1 + 2*R2)*C/per; int N = (int)Round(tend/dt);
    var t = new double[N]; var q = new double[N]; var vc = new double[N];
    double v = 0; int s = 0;
    for (int n = 0; n < N; n++)
    {
        t[n] = (n + 1)*dt; vc[n] = vc0 + am*Sin(2*PI*fm*t[n]);
        s = Latch(s, v, v, vc[n], vc[n]/2);
        v = s == 1 ? v + (Vcc - v)*(1 - Exp(-dt/((R1 + R2)*C))) : v*Exp(-dt/(R2*C));
        q[n] = s;
    }
    return (t, q, vc);
}
double Ampl(double[] x, double[] t, double fm, double t0)
{
    double sc = 0, ss = 0; int cnt = 0;
    for (int i = 0; i < x.Length; i++) if (t[i] >= t0) { sc += x[i]*Cos(2*PI*fm*t[i]); ss += x[i]*Sin(2*PI*fm*t[i]); cnt++; }
    return 2.0/cnt*Sqrt(sc*sc + ss*ss);
}
```

### Pulse-width modulation

Four periods of the 100 Hz signal, 100 steps per carrier period. The filter is advanced with the same exact exponential step. The orange line is the quasi-static average $V_{CC}D$ of (1) at each instant.

```ndsharp
double R1 = 10e3, R2 = 10e3, C = 10e-9, fm = 100, fc = 400;
var (t, q, vc) = Pwm555(R1, R2, C, Vcc, 6, 1.2, fm, 4/fm, 100);
double dt = t[1] - t[0];
var y = new double[t.Length];
double vf = 0;
for (int n = 0; n < t.Length; n++) { vf = vf + (Vcc*q[n] - vf)*(1 - Exp(-dt*2*PI*fc)); y[n] = vf; }
double tL = Log(2)*R2*C;
var tH = vc.Map(v => (R1 + R2)*C*Log((Vcc - v/2)/(Vcc - v)));
var mq = tH.Map(h => Vcc*h/(h + tL));
Console.WriteLine($"duty from {tH.Map(h => h/(h + tL)).Min():F3} to {tH.Map(h => h/(h + tL)).Max():F3}");
int kk = t.Count(x => x < 1/fm/2);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(t[..kk].Map(x => x*1e3), q[..kk].Map(v => v*Vcc), Orange, 1); YLabel("output (V)"); Title("The pulses get wider as the control voltage rises");
Subplot(2, 1, 2); Plot(t.Map(x => x*1e3), y, Blue, 1, label: "after the low-pass filter"); Plot(t.Map(x => x*1e3), mq, Orange, 2, label: "Vcc x D, formula (1)");
XLabel("time (ms)"); YLabel("filtered (V)"); Legend();
ShowFigure();
```

```text
duty from 0.566 to 0.760
```

![Figure 2](lesson.cs_images/cell-007-1.png)

The amplitude of the recovered 100 Hz component, against the quasi-static amplitude multiplied by (2), over the last three periods.

```ndsharp
double aq = Ampl(mq, t, fm, 1/fm);
double ay = Ampl(y, t, fm, 1/fm);
double gain = 1/Sqrt(1 + Pow(fm/fc, 2));
Console.WriteLine($"quasi-static {aq:F4} V x |H| {gain:F4} = {aq*gain:F4} V;  measured {ay:F4} V");
```

```text
quasi-static 0.8717 V x |H| 0.9701 = 0.8456 V;  measured 0.8451 V
```

### The crystal

$L_m$ is chosen for $f_s = 4$ MHz with $C_m = 20$ fF. The magnitude of the impedance of the whole model, from 3.99 to 4.03 MHz.

```ndsharp
double Cm = 20e-15, Cp = 5e-12, Rm = 50, fs0 = 4e6;
double Lm = 1/Pow(2*PI*fs0, 2)/Cm;
double fs = 1/(2*PI*Sqrt(Lm*Cm)), fp = fs*Sqrt(1 + Cm/Cp), Qx = 2*PI*fs*Lm/Rm;
var f = Linspace(3.99e6, 4.03e6, 4001);
var Z = f.Map(ff =>
{
    double w = 2*PI*ff, X = w*Lm - 1/(w*Cm);
    double G = Rm/(Rm*Rm + X*X), B = w*Cp - X/(Rm*Rm + X*X);
    return 1/Sqrt(G*G + B*B);
});
int imin = Array.IndexOf(Z, Z.Min()), imax = Array.IndexOf(Z, Z.Max());
Console.WriteLine($"Lm = {Lm*1e3:F2} mH, fs = {fs:F0} Hz, fp = {fp:F0} Hz, Q = {Qx:F0}");
Console.WriteLine($"minimum |Z| = {Z[imin]:F1} ohm at {f[imin]:F0} Hz;  maximum |Z| = {Z[imax]/1e6:F2} Mohm at {f[imax]:F0} Hz");
NewFigure();
Semilogy(f.Map(v => v/1e6), Z, Blue, 2);
XLabel("frequency (MHz)"); YLabel("|Z| (ohm)"); Title("A crystal: series resonance below, parallel resonance above");
ShowFigure();
```

```text
Lm = 79.16 mH, fs = 4000000 Hz, fp = 4007992 Hz, Q = 39789
minimum |Z| = 50.0 ohm at 4000000 Hz;  maximum |Z| = 1.26 Mohm at 4007990 Hz
```

![Figure 3](lesson.cs_images/cell-011-1.png)

### What the two clocks cost

An RC clock with a resistor of 100 ppm/°C and a capacitor of 300 ppm/°C; a crystal of 0.5 ppm/°C near room temperature (all invented, orders of magnitude only). The temperature moves 10 °C in a day. Both are assumed trimmed to the right frequency at the start.

```ndsharp
double dT = 10;
double ppmRC = (100 + 300)*dT, ppmXT = 0.5*dT;
Console.WriteLine($"RC clock:      {ppmRC,6:F0} ppm  = {ppmRC*1e-6*86400,7:F2} s per day");
Console.WriteLine($"crystal clock: {ppmXT,6:F1} ppm  = {ppmXT*1e-6*86400,7:F2} s per day");
Console.WriteLine($"divide 32768 Hz by 2^{(int)Log2(32768)} to get 1 Hz");
```

```text
RC clock:        4000 ppm  =  345.60 s per day
crystal clock:    5.0 ppm  =    0.43 s per day
divide 32768 Hz by 2^15 to get 1 Hz
```

## Check

```ndsharp
Check(tH.Map(h => h/(h + tL)).Max() > 0.75 && tH.Map(h => h/(h + tL)).Min() < 0.6, "(1), the duty cycle follows the control voltage");
Check(Abs(ay/(aq*gain) - 1) < 0.06, "(2), the recovered amplitude");
Check(Abs(f[imin] - fs) < 100 && Abs(f[imax] - fp) < 300, "(3), the two resonances");
Check(Abs(Z[imin] - Rm) < 1, "the series resonance is the resistance Rm");
var Y = Z.Map(z => 1/z); double Ymax = Y.Max();
var wide = Enumerable.Range(0, Y.Length).Where(i => Y[i] > Ymax/Sqrt(2)).ToArray();
Check(Abs((f[wide[^1]] - f[wide[0]])/(fs/Qx) - 1) < 0.15, "half-power width fs/Q");
Check(Abs(ppmRC*1e-6*86400 - 345.6) < 0.1, "(4)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Forcing a voltage on the CONTROL pin moves the thresholds, so the high time and the duty cycle follow it, and a low-pass filter returns the signal, attenuated as (2) says. A crystal is a resonance with $Q$ of tens of thousands: its frequency is set by the quartz and not by a time constant that drifts with the temperature, so it keeps a second in a day where the RC clock loses minutes. Divided by a counter, a 32 768 Hz crystal gives the one second of a watch.

## Limits

- The modulator output is a pulse train whose carrier frequency also changes with the control voltage: it is not a fixed-carrier PWM like the one of chapter 15.12, and the filter output is not distortion-free (the relation (1) is not linear).
- The crystal is a small-signal linear model. It ignores drive level, the temperature curve of cut and aging, and the load capacitance that pulls the frequency in a real oscillator.
- The ppm figures are assumed for the lesson, and the supply voltage and the humidity are ignored.
- The oscillator circuit that makes the crystal run (an inverter with feedback) is not designed here.

## Exercises

1. How many flip-flops divide 32 768 Hz to 1 Hz?
2. What is the half-power width of the series resonance, in hertz and in ppm of $f_s$?
3. How many seconds a day correspond to 20 ppm?

### Solutions

```ndsharp
Console.WriteLine($"1.  {(int)Log2(32768)}");
Console.WriteLine($"2.  {fs/Qx:F0} Hz = {1e6/Qx:F0} ppm");
Console.WriteLine($"3.  {20e-6*86400:F2} s");
```

```text
1.  15
2.  101 Hz = 25 ppm
3.  1.73 s
```

## Summary

- A voltage on the CONTROL pin changes the high time of the astable: a pulse-width modulator, demodulated by a low-pass filter.
- A crystal has a series and a parallel resonance, a few tenths of a percent apart, with a quality factor of tens of thousands.
- Parts per million are seconds per day: a crystal clock keeps a second where an RC clock loses minutes.

**Next:** [chapter 13.1](../../13-automatic-control/01-open-loop-and-closed-loop/lesson.m.md).
