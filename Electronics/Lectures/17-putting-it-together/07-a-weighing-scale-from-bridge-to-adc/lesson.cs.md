# 17.7 A weighing scale from bridge to ADC: the error budget

**Question.** A load cell, an instrumentation amplifier, a filter and the 12-bit ADC of a microcontroller make a kitchen scale for 10 kg. Which gain resistor fills the converter, what is one count worth in grams, how much do noise, offset, gain error and drift each contribute, and what is left after taring and calibrating with a known weight?

**You need:** [lesson 18.2](../../18-sensors-measurement-and-tolerances/02-bridges-and-the-instrumentation-amplifier/lesson.m.md) (bridges and the instrumentation amplifier), [lesson 18.4](../../18-sensors-measurement-and-tolerances/04-tolerances-the-worst-case/lesson.m.md) (worst case) and [lesson 28.2](../../28-microcontrollers/02-the-adc-on-a-microcontroller/lesson.m.md) (the ADC of a microcontroller). **You get:** the gain and the gain resistor, the weight of one count, the noise in the filter bandwidth, and an error budget before and after calibration, summed both in the worst case and as a root sum of squares.

## The circuit

A full bridge load cell (four 350 Ω strain gauges) is excited from a 5 V supply and gives 2 mV per volt at full load. Its output goes to an instrumentation amplifier whose gain is set by one resistor, $G = 1 + 49.4\,\mathrm{k\Omega}/R_G$, then through a first-order RC filter at 10 Hz into a 12-bit ADC with a 3.3 V reference.

| Symbol | Meaning | Value |
|---|---|---|
| load cell | full scale, sensitivity, arms | 10 kg, 2 mV/V, 350 Ω |
| $V_{ex}$ | excitation | 5 V |
| target | amplifier output at full scale | 3.0 V |
| ADC | bits, reference | 12, 3.3 V |
| amplifier | input noise, offset, offset drift | 10 nV/√Hz, 50 µV, 0.5 µV/K |
| errors | $R_G$ tolerance; amplifier gain error; reference | 1 %; 0.1 %; 0.5 % |
| drift | gain drift; temperature span | 50 ppm/K; 20 K |
| load cell | non-linearity | 0.02 % of full scale |
| filter | corner | 10 Hz |

The values are **chosen for the lesson**.

## Equations

**Gain.** Full scale at the bridge $V_{fs} = V_{ex} S$; gain $G = 3.0/V_{fs}$; $R_G = 49.4\,\mathrm{k\Omega}/(G-1)$.

**One count.** $q = 3.3/2^{12}$ at the ADC, $q/G$ at the bridge; at $10\,\mathrm{kg}/V_{fs}$ that is a weight.

**Noise.** The bridge adds the thermal noise of its 350 Ω output resistance to the amplifier's; a first-order filter has a noise bandwidth $B = \tfrac{\pi}{2} f_c$:

$$v_n = \sqrt{\left(e_n^2 + 4kTR_b\right) B} \tag{1}$$

**Budget.** Each error is turned into grams at full load. The worst case adds them; if they are independent, the root sum of squares is a fairer estimate:

$$e_{wc} = \sum |e_i|, \qquad e_{rss} = \sqrt{\sum e_i^2} \tag{2}$$

Taring removes the offset; calibrating with a known weight removes the gain errors and the reference. What drifts after calibration, and the non-linearity, quantisation and noise, stay.

## Compute

```ndsharp
double Vex = 5, S = 2e-3, FS = 10;
var Vfs = Vex*S; var G = 3.0/Vfs; var RG = 49.4e3/(G - 1);
Console.WriteLine($"bridge full scale {Vfs*1e3:0.0} mV, gain needed {G:0}, RG = {RG:0.0} ohm, chosen 165 ohm");
G = 1 + 49.4e3/165; var gpv = FS*1e3/Vfs;
Console.WriteLine($"gain with 165 ohm: {G:0.0}, output at full scale {G*Vfs:0.000} V");
var q = 3.3/4096;
Console.WriteLine($"one count: {q*1e3:0.000} mV at the ADC, {q/G*1e6:0.00} uV at the bridge, {q/G*gpv:0.00} g; {FS*1e3/(q/G*gpv):0} counts over 10 kg");
double en = 10e-9, Rb = 350, k4T = 4*1.380649e-23*300, Bn = Math.PI/2*10;
var vn = Math.Sqrt((en*en + k4T*Rb)*Bn);
Console.WriteLine($"noise in {Bn:0.0} Hz: {vn*1e9:0.0} nV rms = {vn*gpv:0.000} g rms");
var names = new[] { "offset", "RG tolerance", "amplifier gain", "reference", "offset drift", "gain drift", "non-linearity", "quantisation", "noise (3 sigma)" };
var e = new[] { 50e-6*gpv, 0.01*FS*1e3, 0.001*FS*1e3, 0.005*FS*1e3, 0.5e-6*20*gpv, 50e-6*20*FS*1e3, 2e-4*FS*1e3, 0.5*q/G*gpv, 3*vn*gpv };
var after = new double[] { 0, 0, 0, 0, 1, 1, 1, 1, 1 };
Console.WriteLine("error              before (g)  after calibration (g)");
for (int i = 0; i < 9; i++) Console.WriteLine($"{names[i],-17}  {e[i],-10:0.00}  {e[i]*after[i]:0.00}");
var ea = e.Zip(after, (x, y) => x*y).ToArray();
Console.WriteLine($"worst case: {e.Sum():0.0} g before, {ea.Sum():0.0} g after");
Console.WriteLine($"root sum of squares: {Math.Sqrt(e.Sum(x => x*x)):0.0} g before, {Math.Sqrt(ea.Sum(x => x*x)):0.0} g after");
var idx = Enumerable.Range(1, 9).Select(i => (double)i).ToArray();
NewFigure();
Plot(idx, e, "#8c8c8c", 2, label: "before");
Plot(idx, ea, "#2a78d6", 2, label: "after calibration");
XLabel("error source (order of the table)"); YLabel("error at full load (g)");
Title("Error budget of the scale: before (gray) and after calibration (blue)");
ShowFigure();
```

```text
bridge full scale 10.0 mV, gain needed 300, RG = 165.2 ohm, chosen 165 ohm
gain with 165 ohm: 300.4, output at full scale 3.004 V
one count: 0.806 mV at the ADC, 2.68 uV at the bridge, 2.68 g; 3729 counts over 10 kg
noise in 15.7 Hz: 40.8 nV rms = 0.041 g rms
error              before (g)  after calibration (g)
offset             50.00       0.00
RG tolerance       100.00      0.00
amplifier gain     10.00       0.00
reference          50.00       0.00
offset drift       10.00       10.00
gain drift         10.00       10.00
non-linearity      2.00        2.00
quantisation       1.34        1.34
noise (3 sigma)    0.12        0.12
worst case: 233.5 g before, 23.5 g after
root sum of squares: 123.7 g before, 14.3 g after
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The bridge gives 10.0 mV at 10 kg; a gain of 300 brings that to 3.0 V and needs $R_G$ = 165.2 Ω; with 165 Ω the gain is 300.4 and full scale is 3.004 V. One count is 0.806 mV at the ADC, 2.68 µV at the bridge, **2.68 g**: 3729 counts over the range. The noise in the 15.7 Hz noise bandwidth is 40.8 nV rms, 0.04 g, far below one count. Before calibration the errors add up to **233.5 g** in the worst case (123.7 g as a root sum of squares), dominated by the 1 % gain resistor (100 g), the offset (50 g) and the reference (50 g). Taring and calibrating with a known weight leave the drifts over 20 K (10 g each), the non-linearity (2 g), half a count and the noise: **23.5 g** in the worst case, **14.3 g** as a root sum of squares.

## Check

```ndsharp
{
    var G = 1 + 49.4e3/165; var q = 3.3/4096; var gpv = 1e4/10e-3;
    Check(Abs(G - 300.4) < 0.05 && Abs(q/G*gpv - 2.68) < 0.01, "gain and count");
    var ea = new[] { 10, 10, 2, 0.5*q/G*gpv, 3*Math.Sqrt((1e-16 + 4*1.380649e-23*300*350)*Math.PI/2*10)*gpv };
    Check(Abs(ea.Sum() - 23.5) < 0.05 && Abs(Math.Sqrt(ea.Sum(x => x*x)) - 14.3) < 0.05, "budget after calibration");
    Console.WriteLine("all checks passed");
}
```

```text
all checks passed
```

### Answer

The chain is set by one number, the gain that maps the bridge's 10 mV onto most of the converter's range: 300, one 165 Ω resistor. A count is then worth 2.7 g, and the noise is so small that it does not matter. What matters are the errors that scale with the reading or shift it: the tolerance of the gain resistor, the reference and the offset make the raw scale wrong by a few hundred grams. They are all constant, so two calibration steps remove them: tare with nothing on the plate, then a known weight. What is left is what changes after calibration: drift with temperature, the non-linearity of the cell, and the resolution. A scale that shows grams therefore needs either a narrow temperature range or parts with low drift, not a better ADC. Exciting the bridge from the ADC reference (a ratiometric connection) would remove the reference error even without calibration.

## Limits

- The errors are taken at full load; offset errors are constant in grams, gain errors grow with the weight.
- The root sum of squares assumes the errors are independent; drifts from the same temperature change are not.
- The load cell's creep (a slow change under a constant load) and its hysteresis are not counted.
- The INA's common-mode rejection and the 50 Hz pick-up on the cable are ignored; the RC filter helps with both.
- Quantisation is counted as half a count; a reading that is averaged with some noise as dither can resolve less than one count.

## Exercises

1. If the bridge is excited from the 3.3 V reference, what gain and $R_G$ give 3.0 V at full scale?
2. How much does averaging 16 readings reduce the noise, and the quantisation?
3. What is the budget after calibration if the temperature span is 40 K?

### Solutions

1. $V_{fs}$ = 6.6 mV, $G$ = 454.5, $R_G = 49.4\,\mathrm{k}/453.5 = 108.9$ Ω.
2. The noise falls by $\sqrt{16} = 4$, to 0.010 g rms; the quantisation does not fall unless the noise is at least about one count (dither).
3. The drifts double to 20 g each: 43.5 g in the worst case, 28.4 g as a root sum of squares.
