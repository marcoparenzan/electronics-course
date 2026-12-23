# 22.10 Real capacitors

**Question.** A ceramic capacitor of 22 µF is marked X7R. What does it give with 5 V across it, at 85 °C, after ten years? An electrolytic of 1000 µF has an ESR of 0.1 Ω and carries a ripple of 1.5 A: how long does it live at 65 °C and at 85 °C? Which of the two makes the smaller ripple on a 100 kHz supply? And what voltage comes back after a capacitor has been charged and shorted?

**You need:** [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md), [chapter 22.9](../09-real-resistors/lesson.m.md) and [chapter 19.5](../../19-lines-coupling-and-decoupling/05-decoupling-and-ground-bounce/lesson.m.md). **You get:** the loss of capacitance of a ceramic dielectric with the bias, the temperature and the age; the electrolytic with its ESR, the heating by the ripple current and its life with the doubling-per-10-K rule; the ripple voltage as the sum of an ESR step and a charge ramp; the leakage and the dielectric absorption.

## The circuit

A capacitor with its parasitic elements (series resistance ESR and inductance ESL, leakage in parallel) fed by a square ripple current, as at the output of a switching supply.

| Symbol | Meaning | Value |
|---|---|---|
| ceramic | $C_0$, $V_h$ (bias at which it loses half), ESR | 22 µF X7R, 6 V, 5 mΩ |
| aging | X7R, per decade of hours | −2.5 % |
| temperature | X7R, Y5V at the ends | −15 % over 100 K, −82 % over 60 K (quadratic) |
| electrolytic | $C$, ESR, $L_0$ at 105 °C, $\theta$ | 1000 µF, 0.1 Ω, 2000 h, 40 K/W |
| ripple | square current, frequency | ±1.5 A, 100 kHz |
| DA | dielectric absorption of film, X7R, electrolytic | 0.1 %, 2.5 %, 10 % |

The shapes and the numbers are **chosen for the lesson**: the dependence on the bias, on the temperature and on the age follows the trend of real parts (the details change with the size of the case and the maker), and the datasheet of the part gives the curves.

```ndsharp
Schematic("A real capacitor: C with its series resistance and inductance and a leakage in parallel",
    "vsource 0,3 0,8 V",
    "resistor 0,8 4,8 ESR",
    "inductor 4,8 7,8 ESL",
    "capacitor 7,8 7,3 C",
    "resistor 10,8 10,3 R_leak",
    "wire 7,8 10,8",
    "wire 0,3 10,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Ceramic.** The capacitance of a class 2 dielectric (X7R, Y5V) is a product of factors:

$$C = \frac{C_0}{1 + (V/V_h)^2}\cdot\bigl[1 - k_T\bigl(\tfrac{T - 25}{\Delta T}\bigr)^2\bigr]\cdot\bigl[1 - 0.025\,\log_{10}(t/1\ \mathrm h)\bigr] \tag{1}$$

with the loss of bias, the temperature curve ($k_T$ = 0.15 over $\Delta T$ = 100 K for X7R; 0.82 over 60 K for Y5V) and the aging after the last heating of the part ($t$ in hours). A class 1 dielectric (C0G) has none of the three.

**Electrolytic.** The ripple current heats the core by $\Delta T = I_{rms}^2\,\mathrm{ESR}\,\theta$, and the life, from the rating $L_0$ at 105 °C, doubles for every 10 K of cooler core:

$$L = L_0\cdot 2^{(105 - T_a - \Delta T)/10} \tag{2}$$

**Ripple.** A square current $\pm I$ of period $T_s$ through $C$ with $\mathrm{ESR}$ makes a voltage

$$\Delta V_{pp} \approx 2\,I\,\mathrm{ESR} + \frac{I\,T_s}{2\,C} \tag{3}$$

the first term a square wave (the resistance), the second a triangle (the charge). Which is the larger depends on the capacitor: electrolytics are limited by their ESR, ceramics by their capacitance.

**Dielectric absorption.** After a long charge and a short discharge, the charge stored in the slow part of the dielectric ($C_a$, with a time constant of minutes) returns: the open-circuit voltage comes back to $\mathrm{DA}\cdot V_0$.

## Compute

The ceramic after bias, temperature and age; the electrolytic life; the ripple, by formula and by simulation; the leakage.

```ndsharp
double C0 = 22e-6, Vh = 6;
double Fb(double V) => 1/(1 + Math.Pow(V/Vh, 2));
double Fx(double T) => 1 - 0.15*Math.Pow((T - 25)/100, 2);
double Fy(double T) => 1 - 0.82*Math.Pow((T - 25)/60, 2);
double Fa(double t) => 1 - 0.025*Math.Log10(t);
Console.WriteLine($"bias: {100*Fb(3.3):F0} % of C at 3.3 V, {100*Fb(5):F0} % at 5 V, {100*Fb(12):F0} % at 12 V");
Console.WriteLine($"temperature: X7R {100*(Fx(85) - 1):F1} % at 85 C, {100*(Fx(125) - 1):F1} % at 125 C; Y5V {100*(Fy(85) - 1):F1} % at 85 C");
Console.WriteLine($"aging of X7R: {100*(Fa(1000) - 1):F1} % after 1000 h, {100*(Fa(87600) - 1):F1} % after 10 years");
double Cw = C0*Fb(5)*Fx(85)*Fa(87600);
Console.WriteLine($"22 uF X7R at 5 V, 85 C, after 10 years: {1e6*Cw:F2} uF ({100*Cw/C0:F0} % of the marking)");
double Ce = 1000e-6, ESRe = 0.1, L0 = 2000, th = 40, I = 1.5;
double Life(double Ta, double Ir) => L0*Math.Pow(2, (105 - Ta - Ir*Ir*ESRe*th)/10);
Console.WriteLine($"electrolytic: core rise {I*I*ESRe*th:F1} K at {I:F1} A, {4*I*I*ESRe*th:F1} K at {2*I:F1} A");
foreach (int Ta in new[] { 40, 65, 85, 105 })
    Console.WriteLine($"  ambient {Ta,3} C: life {Life(Ta, I),7:F0} h ({Life(Ta, I)/8766:F1} years) at 1.5 A; {Life(Ta, 2*I),7:F0} h at 3 A");
double f = 100e3, Ts = 1/f; int N = 1000; double dt = Ts/N;
double[] Ripple(double C, double ESR, double Ir)
{
    double vc = 0; var v = new double[4*N]; int k = 0;
    for (int p = 0; p < 4; p++)
        for (int q = 0; q < N; q++)
        {
            double i = q < N/2 ? Ir : -Ir;
            vc += dt*i/C; v[k++] = vc + ESR*i;
        }
    var r = v[(2*N)..]; double m = r.Average();
    return r.Map(x => x - m);
}
double[] rc = Ripple(Ce, ESRe, I), rs = Ripple(Cw, 0.005, I);
Console.WriteLine($"ripple pp at 100 kHz: electrolytic 1000 uF/0.1 ohm: {1e3*(rc.Max() - rc.Min()):F1} mV (formula {1e3*(2*I*ESRe + I*Ts/(2*Ce)):F1} mV); ceramic {1e6*Cw:F1} uF/5 mohm: {1e3*(rs.Max() - rs.Min()):F1} mV (formula {1e3*(2*I*0.005 + I*Ts/(2*Cw)):F1} mV)");
double Ileak = 0.01*Ce*16;
Console.WriteLine($"electrolytic leakage 0.01 CV at 16 V: {1e6*Ileak:F0} uA, R = {16/Ileak/1e3:F0} kohm, tau = {16/Ileak*Ce:F0} s; DA recovers {10*0.001:F2} V (film), {10*0.025:F2} V (X7R), {10*0.10:F2} V (electrolytic) from 10 V");
double[] t = Arange(0, 2*N).Map(k => k*dt*1e6);
NewFigure();
Plot(t, rc.Map(x => 1e3*x), Orange, 2, label: "electrolytic");
Plot(t, rs.Map(x => 1e3*x), Blue, 2, label: "ceramic");
XLabel("time (us)"); YLabel("ripple voltage (mV)"); Title("Same ripple current: the ESR makes a square wave, the capacitance a triangle"); Legend();
ShowFigure();
```

```text
bias: 77 % of C at 3.3 V, 59 % at 5 V, 20 % at 12 V
temperature: X7R -5.4 % at 85 C, -15.0 % at 125 C; Y5V -82.0 % at 85 C
aging of X7R: -7.5 % after 1000 h, -12.4 % after 10 years
22 uF X7R at 5 V, 85 C, after 10 years: 10.76 uF (49 % of the marking)
electrolytic: core rise 9.0 K at 1.5 A, 36.0 K at 3.0 A
  ambient  40 C: life   97006 h (11.1 years) at 1.5 A;   14929 h at 3 A
  ambient  65 C: life   17148 h (2.0 years) at 1.5 A;    2639 h at 3 A
  ambient  85 C: life    4287 h (0.5 years) at 1.5 A;     660 h at 3 A
  ambient 105 C: life    1072 h (0.1 years) at 1.5 A;     165 h at 3 A
ripple pp at 100 kHz: electrolytic 1000 uF/0.1 ohm: 307.5 mV (formula 307.5 mV); ceramic 10.8 uF/5 mohm: 711.7 mV (formula 711.7 mV)
electrolytic leakage 0.01 CV at 16 V: 160 uA, R = 100 kohm, tau = 100 s; DA recovers 0.01 V (film), 0.25 V (X7R), 1.00 V (electrolytic) from 10 V
```

![Figure 2](lesson.cs_images/cell-004-1.png)

A ceramic of 22 µF marked X7R gives 77 % of its capacitance at 3.3 V, 59 % at 5 V and 20 % at 12 V; at 85 °C it loses 5.4 % more (an Y5V would lose 82 %), and 12.4 % after ten years of aging: **10.8 µF, 49 % of the marking**. The electrolytic of 1000 µF with 1.5 A of ripple warms its core by 9 K and lasts 17 000 h (2 years) at 65 °C, 4300 h (6 months) at 85 °C and 11 years at 40 °C; with twice the ripple the heating is four times larger (36 K) and the life is six times shorter at 65 °C. On the same ripple of ±1.5 A at 100 kHz the electrolytic makes 307 mV pp, almost all of it the ESR (300 mV, a square wave), and the ceramic, with its 10.8 µF and 5 mΩ, makes 712 mV, almost all of it the **charge** (a triangle of 697 mV): the large capacitance of the electrolytic is useless at this frequency, and the ceramic has lost half of its capacitance. A capacitor charged to 10 V and shorted returns 0.01 V (film), 0.25 V (X7R) or 1 V (electrolytic) when the short is removed: the dielectric absorption, harmless for a bypass, a problem in a sample-and-hold or an integrator.

## Check

```ndsharp
Check(Abs(Fb(5) - 0.590) < 0.002 && Abs(100*(Fx(85) - 1) + 5.4) < 0.05 && Abs(100*(Fy(85) - 1) + 82) < 0.5 && Abs(100*(Fa(87600) - 1) + 12.4) < 0.1, "factors");
Check(Abs(1e6*Cw - 10.76) < 0.02, "effective capacitance");
Check(Abs(Life(65, I) - 17148) < 5 && Abs(Life(85, I)/Life(65, I) - 0.25) < 1e-9 && Life(65, 2*I) < Life(65, I)/6, "life");
Check(Abs(1e3*(rc.Max() - rc.Min()) - 307.5) < 1 && Abs(1e3*(rs.Max() - rs.Min()) - 711.7) < 2, "ripple by simulation");
Check(Abs((rc.Max() - rc.Min())/(2*I*ESRe + I*Ts/(2*Ce)) - 1) < 0.01 && Abs((rs.Max() - rs.Min())/(2*I*0.005 + I*Ts/(2*Cw)) - 1) < 0.01, "ripple matches the formula");
Check(1e3*(rs.Max() - rs.Min()) > 1e3*(rc.Max() - rc.Min()) && Abs(Ileak - 0.16e-3) < 1e-12, "the ceramic is limited by its capacitance");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The marking of a capacitor is its capacitance with no bias, at 25 °C, when new. A class 2 ceramic loses capacitance with the voltage (here 41 % at 5 V), with the temperature (5 % at 85 °C for X7R, 82 % for Y5V) and with the time (2.5 % per decade of hours): the 22 µF of the question are 10.8 µF in the worst case, and a design must use that value. An electrolytic has a large capacitance and a large ESR, so its ripple is a square wave of $2I\cdot\mathrm{ESR}$, and its life is set by the heating of the ripple current and the ambient: it doubles for every 10 K cooler. A ceramic has a small ESR but a limited capacitance: its ripple is the triangle $IT_s/2C$. Neither alone is the answer at high ripple; in practice they are used in parallel, and the ceramic takes the frequencies at which the electrolytic is only a resistor (chapter 19.5).

## Limits

- The factors of (1) are an illustration of the trend. The loss with the bias depends on the thickness of the dielectric and on the case size, and the datasheet of the maker gives the curve; some parts lose 80 % at the rated voltage.
- Aging of a class 2 dielectric restarts after a heating above the Curie point (soldering): the percentage per decade is counted from that moment.
- The ESR of an electrolytic rises when it is cold (several times at −20 °C) and with age; the heating is computed with its value at the working temperature.
- ESL is neglected: above the self-resonance frequency, a few MHz for a large capacitor and some tens of MHz for a small ceramic, a capacitor is an inductor (chapter 19.5).
- The model of the absorption with one slow branch is the simplest: the real response is spread on many time constants.
- A ceramic capacitor can also be microphonic (piezoelectric): a class 2 dielectric changes its voltage with a mechanical stress.

## Exercises

1. A capacitor X7R of 4.7 µF has $V_h$ = 4 V. What capacitance has it at 3.3 V?
2. An electrolytic of 105 °C and 5000 h works at 75 °C with 10 K of core heating. What is its life?
3. A ripple of ±3 A at 200 kHz flows in a ceramic of 10 µF and 2 mΩ. What is the ripple, peak to peak?

### Solutions

1. $4.7/(1 + (3.3/4)^2) = 4.7/1.681 = 2.80$ µF (60 %).
2. $5000\cdot2^{(105 - 75 - 10)/10} = 5000\cdot4 = 20\,000$ h.
3. $2\cdot3\cdot0.002 + 3\cdot5\cdot10^{-6}/(2\cdot10^{-5}) = 0.012 + 0.75 = 0.76$ V ($T_s = 5$ µs).
