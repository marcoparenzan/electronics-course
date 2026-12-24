# 5.8 Four models of the same diode and when each is enough

**Question.** The diode equation is exact but needs a numerical solution; the ideal diode is trivial but wrong by 0.7 V. Which of the four models (ideal switch, constant drop, piecewise linear, exponential) gives the current of a diode with a series resistor, how large is the error of each, and how do you choose from the circuit *before* calculating?

**You need:** [lesson 5.2](../02-the-diode-equation-and-the-load-line/lesson.m.md) (the diode equation and the load line). **You get:** the current of a 5 V source with a diode and a resistor of 100 Ω, 1 kΩ or 10 kΩ by four models, the error of each against the exponential one, and the rule that the simpler model is enough when the resistor is large and the supply is much greater than 0.7 V.

## The circuit

A source $V_s = 5$ V in series with a resistor $R$ and a silicon diode forward biased.

| Symbol | Meaning | Value |
|---|---|---|
| $V_s$ | source | 5 V |
| $R$ | series resistor | 100 Ω, 1 kΩ, 10 kΩ |
| $I_s$ | saturation current | $10^{-14}$ A |
| $n V_T$ | emission coefficient × thermal voltage | 25.85 mV |
| $V_{on}$ | constant-drop model | 0.7 V |
| $V_f, r_d$ | piecewise model, tangent at 1 mA | 0.629 V, 25.85 Ω |

The values are **chosen for the lesson**; the piecewise line is the tangent of the exponential at 1 mA.

## Equations

**1. Ideal:** a closed switch for $V>0$, so $I = V_s/R$.

**2. Constant drop:** $I = (V_s - V_{on})/R$.

**3. Piecewise linear** (a drop and a small resistance): $I = (V_s - V_f)/(R + r_d)$, with $r_d = nV_T/I_0$ at the working point $I_0$ and $V_f = V_D(I_0) - r_d I_0$.

**4. Exponential:**

$$I = I_s\left(e^{V_D/nV_T} - 1\right), \qquad V_s = RI + V_D \tag{1}$$

solved by iteration: $V_D \leftarrow nV_T\ln(I/I_s + 1)$ with $I = (V_s - V_D)/R$ (the logarithm makes the iteration converge fast).

## Compute

```ndsharp
double Vs = 5, Is = 1e-14, nVT = 0.02585, Von = 0.7;
double I0 = 1e-3;
double VD0 = nVT*Math.Log(I0/Is + 1);
double rd = nVT/I0;
double Vf = VD0 - rd*I0;
Console.WriteLine($"at 1 mA: VD = {VD0:0.0000} V, rd = {rd:0.00} ohm, Vf = {Vf:0.0000} V");
Console.WriteLine();
Console.WriteLine("R (ohm)   exponential (mA)  VD (V)   ideal (mA) err%   0.7 V (mA) err%   piecewise (mA) err%");
double lastI = 0, lastVD = 0;
foreach (var R in new[] { 100.0, 1000, 10000 })
{
    double VD = 0.6, I = 0;
    for (int it = 0; it < 30; it++)
    {
        I = (Vs - VD)/R;
        VD = nVT*Math.Log(I/Is + 1);
    }
    I = (Vs - VD)/R;
    var i1 = Vs/R; var i2 = (Vs - Von)/R; var i3 = (Vs - Vf)/(R + rd);
    Console.WriteLine($"{R,-8:0.##}  {I*1e3,-16:0.000}  {VD,-7:0.0000}  {i1*1e3,-10:0.000} {100*(i1/I - 1),-7:0.0}   {i2*1e3,-10:0.000} {100*(i2/I - 1),-7:0.0}   {i3*1e3,-14:0.000} {100*(i3/I - 1):0.0}");
    lastI = I; lastVD = VD;
}
Console.WriteLine($"\nVD changes by only {1e3*nVT*Math.Log(100):0} mV when the current changes 100 times: the reason the constant drop works");
var v = Arange(0.0, 0.8001, 0.005);
NewFigure();
Plot(v, v.Map(x => Math.Min((Is*(Math.Exp(x/nVT) - 1))*1e3, 20)), "#2a78d6", 2, label: "exponential");
Plot(v, v.Map(x => Math.Min(Math.Max(0, (x - Vf)/rd)*1e3, 20)), "#eb6834", 1, label: "piecewise");
Plot(new[] { 0.0, 0.7, 0.7 }, new[] { 0.0, 0.0, 20.0 }, "#8c8c8c", 1, label: "constant drop");
XLabel("V_D (V)"); YLabel("I (mA)");
Title("Exponential (blue), piecewise (orange), constant drop (gray)");
ShowFigure();
```

```text
at 1 mA: VD = 0.6547 V, rd = 25.85 ohm, Vf = 0.6289 V

R (ohm)   exponential (mA)  VD (V)   ideal (mA) err%   0.7 V (mA) err%   piecewise (mA) err%
100       42.483            0.7517   50.000     17.7      43.000     1.2       34.733         -18.2
1000      4.308             0.6925   5.000      16.1      4.300      -0.2      4.261          -1.1
10000     0.437             0.6333   0.500      14.5      0.430      -1.5      0.436          -0.2

VD changes by only 119 mV when the current changes 100 times: the reason the constant drop works
```

![Figure 1](lesson.cs_images/cell-002-1.png)

For $R=1$ kΩ the exponential model gives **4.308 mA** at $V_D = 0.6925$ V; the ideal switch gives 5.000 mA (+16.1 %), the constant drop 4.300 mA (−0.2 %) and the piecewise line 4.261 mA (−1.1 %). With 10 kΩ the diode drops 0.633 V, the constant drop is 1.5 % low and the piecewise model −0.2 %; with 100 Ω the diode carries 42.5 mA and drops 0.752 V, the constant drop is +1.2 % but the piecewise line, tangent at 1 mA, is **−18 %** off, because it is used far from its point. The voltage over the diode moves by only 119 mV for a hundredfold change of the current: that is why 0.7 V is a good guess for any current.

## Check

```ndsharp
Check(Abs(VD0 - 0.6547) < 0.0005 && Abs(Vf - 0.6289) < 0.0005, "tangent");
double RR = 1000, vd = 0.6, ii = 0;
for (int it = 0; it < 30; it++) { ii = (Vs - vd)/RR; vd = nVT*Math.Log(ii/Is + 1); }
ii = (Vs - vd)/RR;
Check(Abs(ii*1e3 - 4.308) < 0.001 && Abs(vd - 0.6925) < 0.0005, "exponential, 1 kohm");
Check(Abs(100*(Vs/RR/ii - 1) - 16.1) < 0.1 && Abs(100*((Vs - Von)/RR/ii - 1) + 0.2) < 0.1, "errors");
Check(Abs(Is*(Math.Exp(vd/nVT) - 1) - ii) < 1e-6, "the diode equation holds at the answer");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Choose the model from the circuit, not from habit. If the supply is many times 0.7 V and the resistor sets the current, the **ideal** switch is enough for a rough value (error $\approx 0.7/V_s$, here 16 %); with a supply of a few volts or less, or when the result is a *threshold* (a rectifier output, a clipper), use the **constant drop** (error of 1–2 % over a hundredfold of current). The **piecewise** line is the right model of a diode in a small-signal or a limited-range analysis: it gives the *resistance* $r_d = nV_T/I$ that matters for the ripple and the gain, but only near its working point. Use the **exponential** model, solved by iteration, when the current spans many decades or when the answer is a voltage to a few millivolts (a temperature sensor, a reference): the exponential is the only model that predicts that $V_D$ falls 2 mV for each degree.

## Limits

- The four models use one diode at one temperature; $V_{on}$ and $I_s$ change with the temperature ($-2$ mV/K) and between types (a Schottky has 0.3 V, an LED 1.8 to 3 V).
- At high current the series resistance of the bulk silicon (a fraction of an ohm) and the high-level injection add to the drop; the exponential model overestimates the current of a power diode.
- The reverse side (leakage, breakdown) and the dynamic behaviour (capacitance, recovery time) are left out.
- The iteration converges here because the starting guess is near the answer; for strongly non-linear circuits use Newton's method (lesson 5.3).
- The piecewise line is tangent at 1 mA by choice; another point gives another $V_f$ and $r_d$.

## Exercises

1. With $V_s = 12$ V and $R = 1$ kΩ, how large is the error of the ideal model?
2. What does the constant-drop model give for $V_s = 1$ V and $R = 1$ kΩ, and the exponential one?
3. Which resistance sets the ripple of a rectifier when the diode carries 100 mA at its peak?

### Solutions

1. Exact $\approx (12 - 0.69)/1000 = 11.3$ mA against 12 mA: +6 %, about $0.7/12$.
2. The constant drop gives 0.3 mA; the exponential model gives $V_D \approx 0.63$ V and 0.37 mA: the model is 19 % low when the supply is close to the drop.
3. $r_d = nV_T/I = 25.85\,\mathrm{mV}/100\,\mathrm{mA} = 0.26\ \Omega$.
