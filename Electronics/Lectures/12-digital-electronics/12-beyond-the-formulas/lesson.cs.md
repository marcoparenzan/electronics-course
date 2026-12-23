# 12.12 Beyond the formulas

**Question.** The formulas of the last two chapters give exact numbers for ideal parts. How far from them is a real oscillator: with resistors and capacitors that have tolerances, a supply that moves, an input that draws current, thresholds that carry noise, and comparators that take time?

**You need:** [chapter 12.11](../11-the-astable/lesson.m.md), [chapter 11.5](../../11-active-filters/05-sensitivity/lesson.m.md) and [chapter 7.8](../../07-one-transistor-amplifiers/08-noise/lesson.m.md). **You get:** five departures from the ideal astable, each as a formula and a simulation: tolerances, the supply, an input current, jitter and delay.

All the non-ideal numbers in this lesson (tolerances, the input current, the noise, the delay) are **chosen for this lesson** to show the size of each effect. They are not taken from any part: a real design reads the datasheet.

## The circuit

The astable of chapter 12.11 with $R_1 = R_2 = R$, so that $t_H = 2\ln 2\,RC$, $t_L = \ln 2\,RC$ and $f = 1/(3\ln 2\,RC)$; for the first test $R_1 = 1$ kΩ, $R_2 = 10$ kΩ, $C = 10$ µF.

| Symbol | Meaning | Value |
|---|---|---|
| $\varepsilon_R,\ \varepsilon_C$ | tolerances of the resistors and of the capacitor | 1 %, and 5 % or 20 % |
| $I_b$ | current drawn out of the capacitor node by the threshold input | 250 nA |
| $\sigma_v$ | rms noise on each threshold | 5 mV |
| $t_d$ | delay from a threshold crossing to the discharge transistor changing state | 100 ns |

## Equations

**Tolerances.** The frequency is $f = 1/(\ln 2\,(R_1+2R_2)\,C)$. For small independent errors uniform in $\pm\varepsilon$, with standard deviation $\varepsilon/\sqrt3$, the relative variances add (chapter 11.5):

$$\left(\frac{\sigma_f}{f}\right)^2 = \frac{w_1^2\varepsilon_R^2 + w_2^2\varepsilon_R^2 + \varepsilon_C^2}{3}, \qquad w_1 = \frac{R_1}{R_1+2R_2},\ w_2 = \frac{2R_2}{R_1+2R_2} \tag{1}$$

**The supply.** Because both thresholds are fractions of $V_{CC}$, the period (1 of chapter 12.11) does not contain it. A circuit whose comparators used **fixed** thresholds $v_1 < v_2$ would have

$$t_H = \tau_H \ln\frac{V_{CC} - v_1}{V_{CC} - v_2} \tag{2}$$

which does depend on it.

**Input current.** A current $I_b$ taken from the capacitor node moves the targets of the exponentials: $V_{CC} - I_b(R_1+R_2)$ while charging and $-I_b R_2$ while discharging. With $\tau_H = (R_1+R_2)C$ and $\tau_L = R_2 C$:

$$t_H = \tau_H\ln\frac{V_1 - \tfrac13V_{CC}}{V_1 - \tfrac23V_{CC}},\quad t_L = \tau_L\ln\frac{\tfrac23V_{CC} - V_2}{\tfrac13V_{CC} - V_2},\quad V_1 = V_{CC} - I_b(R_1+R_2),\ V_2 = -I_bR_2 \tag{3}$$

**Jitter.** With independent noise $\sigma_v$ on the lower threshold $a$ and the upper threshold $b$ at each crossing, the period $T = \tau_H\ln\frac{V_{CC}-a}{V_{CC}-b} + \tau_L\ln\frac{b}{a'}$ ($a'$ is the next lower crossing) varies by

$$\sigma_T = \sigma_v\sqrt{\left(\frac{\tau_H}{V_{CC}-a}\right)^2 + \left(\frac{\tau_H}{V_{CC}-b} + \frac{\tau_L}{b}\right)^2 + \left(\frac{\tau_L}{a}\right)^2} \tag{4}$$

with $a = \tfrac13 V_{CC}$ and $b = \tfrac23 V_{CC}$. The upper threshold $b$ occurs in both half cycles, so its two contributions add before squaring.

**Delay.** After each crossing the capacitor keeps moving for $t_d$ before the output reacts. Each half cycle lasts $t_d$ longer, and the overshoot, of $\tfrac13V_{CC}\,t_d/\tau$, must be recovered by the next half cycle, which adds $\tau_{next}/(2\tau)\,t_d$. For $R_1 = R_2$, $\tau_H = 2\tau_L$:

$$T \approx T_0 + t_d\left(2 + \frac{\tau_H}{2\tau_L} + \frac{\tau_L}{2\tau_H}\right) = T_0 + 3.25\,t_d \quad\Rightarrow\quad \frac{f - f_0}{f_0} \approx -3.25\,t_d\,f_0 \tag{5}$$

so the error grows in proportion to the frequency.

## Compute

```ndsharp
double Vcc = 9;
double[] Fmc(double tR, double tC, int N, double R1, double R2, double C)
{
    var u1 = Rand(N); var u2 = Rand(N); var u3 = Rand(N);
    var f = new double[N];
    for (int i = 0; i < N; i++)
    {
        double r1 = R1*(1 + tR*(2*u1[i] - 1)), r2 = R2*(1 + tR*(2*u2[i] - 1)), c = C*(1 + tC*(2*u3[i] - 1));
        f[i] = 1/(Log(2)*(r1 + 2*r2)*c);
    }
    return f;
}
```

### Tolerances

5000 oscillators with 1 % resistors and a 5 % capacitor, then with a 20 % electrolytic: the sorted frequencies are the cumulative distribution.

```ndsharp
Seed(1);
int N = 5000;
double R1 = 1e3, R2 = 10e3, C = 10e-6;
double f0 = 1/(Log(2)*(R1 + 2*R2)*C);
var fa = Fmc(0.01, 0.05, N, R1, R2, C);
var fb = Fmc(0.01, 0.20, N, R1, R2, C);
double w1 = R1/(R1 + 2*R2), w2 = 2*R2/(R1 + 2*R2);
double predA = Sqrt((w1*w1*0.01*0.01 + w2*w2*0.01*0.01 + 0.05*0.05)/3);
double predB = Sqrt((w1*w1*0.01*0.01 + w2*w2*0.01*0.01 + 0.20*0.20)/3);
Console.WriteLine($"5% capacitor:  sigma/f = {Std(fa)/fa.Average()*100:F2} % (formula {predA*100:F2} %)");
Console.WriteLine($"20% capacitor: sigma/f = {Std(fb)/fb.Average()*100:F2} % (formula {predB*100:F2} %)");
var sa = (double[])fa.Clone(); Array.Sort(sa);
var sb = (double[])fb.Clone(); Array.Sort(sb);
var p = Arange(1, N + 1).Map(i => i/N*100);
NewFigure();
Plot(sa.Map(v => v/f0), p, Blue, 2, label: "5 % capacitor");
Plot(sb.Map(v => v/f0), p, Orange, 2, label: "20 % capacitor");
XLabel("f / nominal"); YLabel("oscillators below (%)"); Title("Spread of the frequency");
Legend();
ShowFigure();
```

```text
5% capacitor:  sigma/f = 2.93 % (formula 2.94 %)
20% capacitor: sigma/f = 11.68 % (formula 11.56 %)
```

![Figure 1](lesson.cs_images/cell-006-1.png)

### The supply

The same $R_1 = R_2$ oscillator with the 555 thresholds and with fixed thresholds of 2 V and 4 V (an invented comparison), for $V_{CC}$ between 6 V and 15 V, as the frequency relative to its value at 9 V.

```ndsharp
var V = Linspace(6, 15, 91);
double tauH = 2, tauL = 1;
double T555 = (tauH + tauL)*Log(2);
var Tfix = V.Map(v => tauH*Log((v - 2)/(v - 4)) + tauL*Log(4.0/2));
double Tfix9 = tauH*Log((9.0 - 2)/(9 - 4)) + tauL*Log(4.0/2);
var f555 = V.Map(v => 1.0);
var ffix = Tfix.Map(T => Tfix9/T);
NewFigure();
Plot(V, f555, Blue, 2, label: "555 thresholds");
Plot(V, ffix, Orange, 2, label: "fixed thresholds");
XLabel("V_CC (V)"); YLabel("f relative to 9 V"); Title("Thresholds that follow the supply keep the frequency");
Legend();
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-008-1.png)

### The input current

$R_1 = R_2 = R$ from 1 kΩ to 3 MΩ with $I_b = 250$ nA, by (3), against the ideal frequency.

```ndsharp
double Ib = 250e-9; C = 1e-9;
var Rr = Logspace(3, Log10(3e6), 40);
var errb = new double[40];
for (int j = 0; j < 40; j++)
{
    double Rj = Rr[j], tH = 2*Rj*C, tL = Rj*C;
    double V1 = Vcc - Ib*2*Rj, V2 = -Ib*Rj;
    double tHj = tH*Log((V1 - Vcc/3)/(V1 - 2*Vcc/3));
    double tLj = tL*Log((2*Vcc/3 - V2)/(Vcc/3 - V2));
    errb[j] = (1/(tHj + tLj))/(1/(3*Log(2)*Rj*C)) - 1;
}
NewFigure();
Semilogx(Rr, errb.Map(e => e*100), Blue, 2);
XLabel("R (ohm)"); YLabel("frequency error (%)"); Title("A bias current matters only with large resistors");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-010-1.png)

### Jitter

100 000 periods with independent noise of 5 mV on each threshold crossing, against (4), for $R_1 = R_2$.

```ndsharp
double sig = 5e-3, RC = 1e-4; int M = 100000;
double tauH = 2*RC, tauL = RC;
var ga = Randn(M + 1); var gb = Randn(M);
var T = new double[M];
for (int i = 0; i < M; i++)
{
    double a1 = Vcc/3 + sig*ga[i], a2 = Vcc/3 + sig*ga[i + 1], b = 2*Vcc/3 + sig*gb[i];
    T[i] = tauH*Log((Vcc - a1)/(Vcc - b)) + tauL*Log(b/a2);
}
double a0 = Vcc/3, b0 = 2*Vcc/3;
double sigT = sig*Sqrt(Pow(tauH/(Vcc - a0), 2) + Pow(tauH/(Vcc - b0) + tauL/b0, 2) + Pow(tauL/a0, 2));
Console.WriteLine($"T = {T.Average()*1e3:F4} ms, jitter {Std(T)*1e6:F3} us rms (formula {sigT*1e6:F3} us), {Std(T)/T.Average()*100:F3} % of the period");
```

```text
T = 0.2079 ms, jitter 0.478 us rms (formula 0.479 us), 0.230 % of the period
```

### Delay

$t_d = 100$ ns after each crossing. The function iterates the half cycles until the period is steady, with the exact exponentials (the overshoot changes the starting point of the next half cycle), for $R = 10$ kΩ and $C$ from 100 pF to 1 µF.

```ndsharp
double td = 100e-9, R = 10e3;
double Tdelay(double R, double C, double td, double Vcc)
{
    double tauH = 2*R*C, tauL = R*C, vl = Vcc/3, tH = 0, tL = 0;
    for (int it = 0; it < 20; it++)
    {
        tH = tauH*Log((Vcc - vl)/(Vcc/3));
        double vh = Vcc - (Vcc/3)*Exp(-td/tauH);
        tL = tauL*Log(vh/(Vcc/3));
        vl = (Vcc/3)*Exp(-td/tauL);
    }
    return tH + td + tL + td;
}
var Cd = Logspace(-10, -6, 25);
var f0d = Cd.Map(c => 1/(3*Log(2)*R*c));
var errd = new double[25];
for (int j = 0; j < 25; j++) errd[j] = (1/Tdelay(R, Cd[j], td, Vcc))/f0d[j] - 1;
NewFigure();
Semilogx(f0d, errd.Map(e => e*100), Blue, 2, label: "simulation");
Semilogx(f0d, f0d.Map(f => -3.25*td*f*100), "#8c8c8c", 1, label: "-3.25 t_d f (5)");
XLabel("ideal frequency (Hz)"); YLabel("frequency error (%)"); Title("The delay costs a fixed time every cycle");
Legend();
ShowFigure();
```

![Figure 4](lesson.cs_images/cell-014-1.png)

## Check

```ndsharp
Check(Abs(Std(fa)/fa.Average()/predA - 1) < 0.06, "tolerance (1), 5 %");
Check(Abs(Std(fb)/fb.Average()/predB - 1) < 0.06, "tolerance (1), 20 %");
Check(f555.All(v => v == 1.0), "the 555 does not feel the supply");
Check(ffix.Max() - ffix.Min() > 0.2, "fixed thresholds do");
Check(Abs(errb[0]) < 1e-3 && errb[^1] < -0.2, "bias current (3)");
Check(Abs(Std(T)/sigT - 1) < 0.03, "jitter (4)");
Check(Abs(errd[^1]) < 1e-4 && errd[0] < -0.1 && errd[0] > -0.16, "delay");
Check(Enumerable.Range(0, 25).Where(j => f0d[j] < 5e4).All(j => Abs(errd[j]/(-3.25*td*f0d[j]) - 1) < 0.05), "(5)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

With 1 % resistors and a 5 % capacitor the frequency is good to about 3 %; a 20 % electrolytic makes it about 12 %. The supply does not matter, as the thresholds follow it. A threshold input current matters only above some hundreds of kilohms. Threshold noise gives a jitter of a fraction of a percent. A delay of 100 ns costs about $3.25\,t_d f$ of the frequency: 13 % near 500 kHz.

## Limits

- Every non-ideal number here is invented for the lesson. The datasheet of the actual part gives the real ones, with their temperature and supply dependence.
- The effects are applied one at a time and are small enough to add; at the extremes of the plots they interact.
- Temperature coefficients, capacitor leakage and dielectric absorption are not modelled, and they dominate long timing in practice.
- Bipolar and CMOS versions of the timer typically differ by a lot in input current, supply current and top frequency: that is a choice made from the datasheet, not from these formulas.

## Exercises

1. Which tolerance dominates (1) for $R_1 = 1$ kΩ, $R_2 = 10$ kΩ with a 1 % resistor and a 5 % capacitor, and what is the worst-case (not statistical) frequency error?
2. For what $R$ is the frequency error from $I_b = 250$ nA already 5 % (use the plot's table)?
3. With $t_d = 100$ ns, what frequency has a 1 % error?

### Solutions

```ndsharp
Console.WriteLine($"1.  the capacitor; worst case +-{(w1*0.01 + w2*0.01 + 0.05)*100:F1} %");
int kk = Array.FindIndex(errb, e => e < -0.05);
Console.WriteLine($"2.  about {Rr[kk]/1e3:F0} kOhm");
Console.WriteLine($"3.  f = {0.01/(3.25*td)/1e3:F0} kHz");
```

```text
1.  the capacitor; worst case +-6.0 %
2.  about 875 kOhm
3.  f = 31 kHz
```

## Summary

- Tolerances add in quadrature: $\sigma_f/f$ is set by the capacitor, the weakest part.
- Thresholds that are fractions of the supply make the frequency independent of it.
- An input current, noise and delay each set a limit: large resistors, jitter and the top frequency.

**Next:** [chapter 12.13](../13-a-clock-at-work/lesson.m.md).
