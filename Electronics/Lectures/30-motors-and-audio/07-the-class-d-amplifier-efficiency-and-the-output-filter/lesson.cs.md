# 30.7 The class-D amplifier: efficiency and the output filter

**Question.** A class-AB output stage (lesson 8.8) wastes most of its power at the levels music is actually played. A class-D amplifier switches its transistors fully on and off at hundreds of kilohertz and lets a filter recover the audio. How efficient is it at low and full power compared with class AB, where do its losses come from, and what filter takes the switching frequency out before the loudspeaker?

**You need:** [lesson 8.8](../../08-frequency-limits-and-multi-transistor-circuits/08-output-stages/lesson.m.md) (output stages), [lesson 15.12](../../15-power-electronics/12-pulse-width-modulation/lesson.m.md) (pulse-width modulation) and [lesson 11.2](../../11-active-filters/02-butterworth-chebyshev-bessel/lesson.m.md) (Butterworth). **You get:** the maximum power of a bridged stage from 12 V, the conduction, switching and fixed losses, the efficiency against output power for class D and class AB, the LC filter for a 4 Ω speaker and its attenuation at the switching frequency, and the ripple current in the inductor.

## The circuit

Two half-bridges of MOSFETs (a full bridge, "bridge-tied load") drive a 4 Ω loudspeaker from a 12 V supply, each through an LC low-pass filter. A comparator turns the audio into a PWM signal at 400 kHz; the average of the bridge output follows the audio.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{DD}$ | supply | 12 V |
| $R_L$ | loudspeaker | 4 Ω |
| $R_{on}$ | each MOSFET (two in the current path) | 50 mΩ |
| $f_{sw}$ | switching frequency | 400 kHz |
| $t_{sw}$ | time of one transition | 10 ns |
| $P_q$ | gate drive and control | 0.15 W |
| filter | Butterworth corner | 40 kHz |

The values are **chosen for the lesson**.

## Equations

A bridged stage puts up to $\pm V_{DD}$ across the load, so a sine of peak $V_p \le V_{DD}$ gives $P_o = V_p^2/(2R_L)$, at most 18 W. With $I_p = V_p/R_L$ the losses are

$$P_{cond} = \frac{I_p^2}{2}\,2R_{on}, \qquad P_{sw} = 2\,V_{DD}\,\bar I\,t_{sw}\,f_{sw}, \quad \bar I = \frac{2 I_p}{\pi}, \qquad P_q \tag{1}$$

(each leg makes two transitions per period, each costing about $\tfrac12 V I t_{sw}$). A class-AB bridge from the same supply has

$$\eta_{AB} = \frac{\pi}{4}\,\frac{V_p}{V_{DD}} \tag{2}$$

which is 78.5 % only at full swing and falls in proportion to the amplitude.

**Filter.** A second-order Butterworth low-pass loaded by $R_L$ has

$$L = \frac{\sqrt2\,R_L}{\omega_c}, \qquad C = \frac{1}{\sqrt2\,\omega_c R_L} \tag{3}$$

and attenuates by about $40\log_{10}(f_{sw}/f_c)$ dB at the switching frequency. At zero signal (duty 50 %) the inductor sees $\pm V_{DD}/2$ alternately, a ripple of $\Delta I = V_{DD}/(4 L f_{sw})$.

## Compute

```ndsharp
double Vdd = 12, RL = 4, Ron = 0.05, fsw = 400e3, tsw = 10e-9, Pq = 0.15;
Console.WriteLine($"maximum output power (sine, bridged): {Vdd*Vdd/(2*RL):0.0} W");
Console.WriteLine("output (W)  conduction (W)  switching (W)  fixed (W)  class D eff. (%)  class AB eff. (%)");
foreach (var Po in new[] { 0.1, 1, 5, 10, 18 })
{
    var Vp = Math.Sqrt(2*Po*RL); var Ip = Vp/RL;
    var Pc = Ip*Ip/2*2*Ron; var Ps = 2*Vdd*(2*Ip/Math.PI)*tsw*fsw;
    Console.WriteLine($"{Po,-10:0.##}  {Pc,-14:0.000}  {Ps,-13:0.000}  {Pq,-9:0.00}  {100*Po/(Po + Pc + Ps + Pq),-16:0.0}  {100*Math.PI/4*Vp/Vdd:0.0}");
}
var wc = 2*Math.PI*40e3; var L = Math.Sqrt(2)*RL/wc; var C = 1/(Math.Sqrt(2)*wc*RL);
Console.WriteLine($"filter: L = {L*1e6:0.0} uH, C = {C*1e6:0.00} uF; attenuation at 400 kHz about {40*Math.Log10(fsw/40e3):0} dB");
Console.WriteLine($"inductor ripple at zero signal: {Vdd/(4*L*fsw):0.00} A peak to peak");
var Pov = Logspace(-2, Math.Log10(18), 200);
double EtaD(double po) { var ip = Math.Sqrt(2*po*RL)/RL; return po/(po + ip*ip*Ron + 2*Vdd*(2*ip/Math.PI)*tsw*fsw + Pq); }
NewFigure();
Semilogx(Pov, Pov.Map(po => 100*EtaD(po)), "#2a78d6", 2, label: "class D");
Semilogx(Pov, Pov.Map(po => 100*Math.PI/4*Math.Sqrt(2*po*RL)/Vdd), "#8c8c8c", 2, label: "class AB");
XLabel("output power (W)"); YLabel("efficiency (%)");
Title("Efficiency from 12 V into 4 ohm: class D (blue), class AB (gray)");
ShowFigure();
```

```text
maximum output power (sine, bridged): 18.0 W
output (W)  conduction (W)  switching (W)  fixed (W)  class D eff. (%)  class AB eff. (%)
0.1         0.003           0.014          0.15       37.6              5.9
1           0.025           0.043          0.15       82.1              18.5
5           0.125           0.097          0.15       93.1              41.4
10          0.250           0.137          0.15       94.9              58.5
18          0.450           0.183          0.15       95.8              78.5
filter: L = 22.5 uH, C = 0.70 uF; attenuation at 400 kHz about 40 dB
inductor ripple at zero signal: 0.33 A peak to peak
```

![Figure 1](lesson.cs_images/cell-002-1.png)

From 12 V a bridged stage can give **18 W** of sine into 4 Ω. At full power the class-D losses are 0.45 W of conduction, 0.18 W of switching and 0.15 W fixed: an efficiency of **95.8 %** against 78.5 % for class AB. The difference grows as the power falls: at 1 W class D is still at **82.1 %**, class AB at 18.5 %; at 0.1 W, where the fixed losses dominate, they are 37.6 % and 5.9 %. A Butterworth filter at 40 kHz for 4 Ω needs **22.5 µH** and **0.70 µF** and attenuates the 400 kHz carrier by about 40 dB; the inductor carries 0.33 A of ripple even with no signal.

## Check

```ndsharp
Check(Abs(Vdd*Vdd/(2*RL) - 18) < 1e-12, "maximum power");
Check(Abs(EtaD(1) - 0.821) < 0.001 && Abs(Math.PI/4*Math.Sqrt(8)/12 - 0.185) < 0.001, "efficiency at 1 W");
Check(Abs(L - 22.5e-6) < 0.05e-6 && Abs(Vdd/(4*L*fsw) - 0.333) < 0.001, "filter and ripple");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A transistor wastes nothing when it is fully off (no current) or fully on (almost no voltage); a linear stage spends most of its time in between. Class D keeps its transistors at the two ends and moves only the *average* voltage, by pulse-width modulation, so its losses are the small $R_{on}$, the brief transitions and the fixed cost of driving the gates. Its efficiency stays above 80 % down to a twentieth of full power, where class AB is below 20 %; since music spends most of its time well below full power, the battery life and the heatsink both shrink by large factors. The price is a switching waveform that must not reach the speaker cable: an LC filter, chosen for the speaker's impedance, removes it. Some small amplifiers drop the filter and rely on the speaker's own inductance and on modulation schemes that leave little carrier at zero signal, which works only with short leads.

## Limits

- The switching loss is a rough model (a linear transition at a constant current); real losses include the gate charge, the body diode's recovery and the output capacitance of the MOSFETs.
- The speaker is a 4 Ω resistor; its impedance rises with frequency and has a resonance, which upsets the filter's response.
- Distortion, dead time and the effect of supply ripple on the output (class D without feedback has poor supply rejection) are not modelled.
- The class-AB efficiency is the ideal figure; real stages lose a few percent more.
- The 18 W assumes a sine at full swing; clipping gives more power with much more distortion.

## Exercises

1. What maximum power does the bridge give into 8 Ω?
2. What is the class-D efficiency at 1 W if the fixed losses fall to 0.05 W?
3. What filter suits an 8 Ω speaker at the same corner?

### Solutions

1. $144/16 = 9$ W.
2. $1/(1 + 0.025 + 0.043 + 0.05) = 89.4$ %.
3. $L$ = 45 µH, $C$ = 0.35 µF.
