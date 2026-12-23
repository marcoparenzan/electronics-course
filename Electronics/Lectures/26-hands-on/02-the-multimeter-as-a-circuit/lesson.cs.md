# 26.2 The multimeter as a circuit

**Question.** A meter is not an ideal voltmeter: it has an input resistance, and as an ammeter it adds a resistance of its own. How much does it change what it measures? What do "3½ digits" and "±(0.5 % + 2 digits)" mean for a small reading, why does a resistance of one ohm read wrong with two wires, and why does a meter that only averages read a square wave or a pulse train wrong?

**You need:** [chapter 1.2](../../01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.m.md) (the divider) and [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) (the RMS value). **You get:** the loading error of a voltmeter and the burden of an ammeter, the resolution and the accuracy of a digital meter on its ranges, the error of a two-wire ohm measurement, the response of an averaging and of a true-RMS meter to different waveforms, and the rejection of the mains by an integrating converter.

## The circuit

A divider of two resistors, measured by a meter that is a resistance in parallel with the lower one.

| Symbol | Meaning | Value |
|---|---|---|
| $R_{in}$ | input resistance of the voltage ranges | 10 MΩ (or 1 GΩ on the best range) |
| $R_{sh}$ | shunt of the current ranges | 1 Ω (200 mA), 10 Ω (20 mA) |
| range, digits | 3½ digits: counts up to 1999 | 2 V and 200 mV |
| accuracy | ± (% of reading + digits) | ±(0.5 % + 2 digits) |
| $R_{lead}$ | resistance of one test lead | 0.3 Ω |
| $T$ | integration time of the converter | 100 ms |

The values are those of a common handheld meter, **chosen for the lesson**.

```ndsharp
Schematic("The divider that the meter measures across R2",
    "vsource 0,3 0,8 10 V",
    "wire 0,8 4,8",
    "resistor 4,8 4,5 R1 1 Mohm",
    "resistor 4,5 4,3 R2 1 Mohm",
    "wire 0,3 4,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Loading.** The meter is in parallel with the resistor it measures, so the reading is

$$V_m = V_s\,\frac{R_2\parallel R_{in}}{R_1 + R_2\parallel R_{in}} \tag{1}$$

and the error is small only for a source resistance far below $R_{in}$. As an ammeter the meter is in series and adds $R_{sh}$: $I_m = V/(R + R_{sh})$.

**Accuracy.** The error is $\pm(p\,\%\ \text{of reading} + d\ \text{digits})$, a digit being the value of the last place of the range: for a small reading on a large range the digits are the larger part.

**Waveforms.** An averaging meter measures the mean of $|v|$ and multiplies by $\pi/(2\sqrt2) = 1.1107$ (right for a sine only); a true-RMS meter measures $\sqrt{\overline{v^2}}$. The **crest factor** is the peak over the RMS; a meter is specified up to a crest factor of three or so.

**Integrating converter.** Integrating a signal over $T$ attenuates a disturbance of frequency $f$ by $|\mathrm{sinc}(\pi fT)| = |\sin(\pi fT)/(\pi fT)|$: zero at the multiples of $1/T$, so a time of five periods of the mains cancels it.

## Compute

The loading of the voltmeter, the burden of the ammeter, the accuracy on a range, the ohms with two and four wires, the waveforms and the rejection of the mains.

```ndsharp
double par(double a, double b) => a*b/(a + b);
foreach (double R in new[] { 1e5, 1e6, 1e7 })
    foreach (double Rin in new[] { 10e6, 1e9 })
    {
        double Vm = 10*par(R, Rin)/(R + par(R, Rin));
        Console.WriteLine($"divider of two {R*1e-6:F1} Mohm, meter {Rin*1e-6,4:F0} Mohm: reads {Vm:F4} V instead of 5 (error {100*(Vm/5 - 1):F2} %)");
    }
foreach (int Rsh in new[] { 1, 10 })
{
    double Im = 3.3/(330 + Rsh);
    Console.WriteLine($"ammeter with {Rsh,2} ohm in a loop of 3.3 V and 330 ohm: reads {Im*1e3:F3} mA instead of 10 (error {100*(Im/0.01 - 1):F2} %), burden {Im*Rsh*1e3:F1} mV");
}
foreach (double rd in new[] { 1.5, 0.1 })
    foreach (double rng in new[] { 2.0, 0.2 })
        if (rd < rng)
        {
            double dg = rng/2000, err = 0.005*rd + 2*dg;
            Console.WriteLine($"reading {rd:F1} V on the {rng:F1} V range: resolution {dg:F4} V, accuracy +-{err:F4} V = +-{100*err/rd:F2} %");
        }
double Rl = 0.3;
foreach (int Rx in new[] { 1, 10, 100 })
    Console.WriteLine($"resistor of {Rx,3} ohm, two wires: reads {Rx + 2*Rl:F2} ohm (error {100*2*Rl/Rx:F1} %); four wires: {Rx:F2} ohm");
int n = 20000; double[] tt = Arange(0, (double)n).Map(i => i/n);
double[][] wv = {
    tt.Map(t => Math.Sin(2*Math.PI*t)), tt.Map(t => (double)Math.Sign(Math.Sin(2*Math.PI*t))), tt.Map(t => 4*Math.Abs(t - 0.5) - 1), tt.Map(t => t < 0.1 ? 5.0 : 0.0) };
string[] wn = { "sine", "square", "triangle", "pulses 10 %" };
for (int k = 0; k < 4; k++)
{
    double[] w = wv[k]; double rms = Math.Sqrt(w.Select(x => x*x).Average()), av = 1.1107*w.Select(x => Math.Abs(x)).Average();
    Console.WriteLine($"{wn[k],-12} true RMS {rms:F4}, averaging meter {av:F4} (error {100*(av/rms - 1):+0.0;-0.0} %), crest factor {w.Select(x => Math.Abs(x)).Max()/rms:F2}");
}
double T = 0.1;
foreach (int f in new[] { 50, 49, 45, 25 })
{
    double a = Math.Max(Math.Abs(Math.Sin(Math.PI*f*T)/(Math.PI*f*T)), 1e-12);
    Console.WriteLine($"mains at {f,3} Hz through a time of {T:F1} s: attenuation {a:F4} ({20*Math.Log10(a):F1} dB)");
}
double[] Rs = Logspace(3, 8, 60);
NewFigure();
Semilogx(Rs, Rs.Map(r => 100*(par(r, 10e6)/r - 1)), Orange, 2, label: "10 Mohm");
Semilogx(Rs, Rs.Map(r => 100*(par(r, 1e9)/r - 1)), Blue, 2, label: "1 Gohm");
XLabel("resistance measured across (ohm)"); YLabel("error of a lone resistor (%)"); Title("Loading of the meter on a resistor"); Legend();
ShowFigure();
double[] ff = Arange(0, 101).Map(i => 40 + 0.2*i);
NewFigure();
Semilogy(ff, ff.Map(f => Math.Abs(Math.Sin(Math.PI*f*T)/(Math.PI*f*T)) + 1e-6), Blue, 2);
XLabel("frequency of the disturbance (Hz)"); YLabel("attenuation"); Title("Integration over 100 ms: the mains is cancelled at 50 Hz");
ShowFigure();
```

```text
divider of two 0.1 Mohm, meter   10 Mohm: reads 4.9751 V instead of 5 (error -0.50 %)
divider of two 0.1 Mohm, meter 1000 Mohm: reads 4.9998 V instead of 5 (error -0.00 %)
divider of two 1.0 Mohm, meter   10 Mohm: reads 4.7619 V instead of 5 (error -4.76 %)
divider of two 1.0 Mohm, meter 1000 Mohm: reads 4.9975 V instead of 5 (error -0.05 %)
divider of two 10.0 Mohm, meter   10 Mohm: reads 3.3333 V instead of 5 (error -33.33 %)
divider of two 10.0 Mohm, meter 1000 Mohm: reads 4.9751 V instead of 5 (error -0.50 %)
ammeter with  1 ohm in a loop of 3.3 V and 330 ohm: reads 9.970 mA instead of 10 (error -0.30 %), burden 10.0 mV
ammeter with 10 ohm in a loop of 3.3 V and 330 ohm: reads 9.706 mA instead of 10 (error -2.94 %), burden 97.1 mV
reading 1.5 V on the 2.0 V range: resolution 0.0010 V, accuracy +-0.0095 V = +-0.63 %
reading 0.1 V on the 2.0 V range: resolution 0.0010 V, accuracy +-0.0025 V = +-2.50 %
reading 0.1 V on the 0.2 V range: resolution 0.0001 V, accuracy +-0.0007 V = +-0.70 %
resistor of   1 ohm, two wires: reads 1.60 ohm (error 60.0 %); four wires: 1.00 ohm
resistor of  10 ohm, two wires: reads 10.60 ohm (error 6.0 %); four wires: 10.00 ohm
resistor of 100 ohm, two wires: reads 100.60 ohm (error 0.6 %); four wires: 100.00 ohm
sine         true RMS 0.7071, averaging meter 0.7071 (error +0.0 %), crest factor 1.41
square       true RMS 1.0000, averaging meter 1.1106 (error +11.1 %), crest factor 1.00
triangle     true RMS 0.5774, averaging meter 0.5554 (error -3.8 %), crest factor 1.73
pulses 10 %  true RMS 1.5811, averaging meter 0.5554 (error -64.9 %), crest factor 3.16
mains at  50 Hz through a time of 0.1 s: attenuation 0.0000 (-240.0 dB)
mains at  49 Hz through a time of 0.1 s: attenuation 0.0201 (-33.9 dB)
mains at  45 Hz through a time of 0.1 s: attenuation 0.0707 (-23.0 dB)
mains at  25 Hz through a time of 0.1 s: attenuation 0.1273 (-17.9 dB)
```

![Figure 2](lesson.cs_images/cell-004-1.png)

![Figure 3](lesson.cs_images/cell-004-2.png)

A divider of two 1 MΩ resistors from 10 V should read 5 V; a meter of 10 MΩ reads **4.762 V (−4.76 %)**, one of 1 GΩ 4.9975 V (−0.05 %); with two 10 MΩ the 10 MΩ meter gives 3.333 V, **−33 %**. An ammeter with 10 Ω of shunt in a loop of 3.3 V and 330 Ω reads 9.706 mA instead of 10 (−2.94 %) and takes 97 mV; with 1 Ω the error is −0.30 %. On the 2 V range a reading of 1.5 V has ±9.5 mV (0.63 %) and one of 0.1 V ±2.5 mV (**2.5 %**); the 0.2 V range gives ±0.7 mV for the same 0.1 V (0.70 %). A resistor of 1 Ω measured with two wires of 0.3 Ω reads 1.60 Ω (**60 %**), 10 Ω reads 10.60 (6 %), 100 Ω 100.60 (0.6 %). The averaging meter reads the sine right, the square wave **11.1 % high**, the triangle 3.8 % low and a train of pulses with 10 % duty **64.9 % low** (the crest factor of this one is 3.16, beyond what a handheld meter accepts). A time of 100 ms cancels the mains at 50 Hz; at 49 Hz the attenuation is 0.020 (−33.9 dB), at 45 Hz 0.071 (−23.0 dB).

## Check

```ndsharp
Check(Abs(10*par(1e6, 10e6)/(1e6 + par(1e6, 10e6)) - 4.7619) < 1e-4 && Abs(100*(10*par(1e7, 10e6)/(1e7 + par(1e7, 10e6))/5 - 1) + 33.33) < 0.01, "loading");
Check(Abs(3.3/340*1e3 - 9.706) < 0.001 && Abs(100*(3.3/340/0.01 - 1) + 2.94) < 0.01, "burden");
Check(Abs(0.005*1.5 + 2*2.0/2000 - 0.0095) < 1e-12 && Abs(100*(0.005*0.1 + 2*0.2/2000)/0.1 - 0.70) < 1e-9, "accuracy and range");
Check(Abs(100*2*Rl/1 - 60) < 1e-9, "two-wire ohms");
double[] w1 = wv[1]; Check(Abs(1.1107*w1.Select(x => Math.Abs(x)).Average()/Math.Sqrt(w1.Select(x => x*x).Average()) - 1.1107) < 1e-3, "square wave");
double[] w3 = wv[3]; Check(Abs(Math.Sqrt(w3.Select(x => x*x).Average()) - 5*Math.Sqrt(0.1)) < 1e-3 && Abs(1.1107*w3.Select(x => Math.Abs(x)).Average()/Math.Sqrt(w3.Select(x => x*x).Average()) - 1 + 0.649) < 0.002, "pulses");
Check(Abs(Math.Abs(Math.Sin(Math.PI*49*T)/(Math.PI*49*T)) - 0.0201) < 1e-4 && Abs(Math.Abs(Math.Sin(Math.PI*45*T)/(Math.PI*45*T)) - 0.0707) < 1e-4, "mains rejection");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A voltmeter is a resistor in parallel with the circuit: of 10 MΩ it is harmless on a few kΩ and wrong by 5 % on two megohms, and by a third on two 10 MΩ. An ammeter is a resistor in series: the burden of 100 mV on the small range is 3 % of a loop of 3.3 V, so a current is measured on the range with the least shunt that still has digits. The error is a percentage *plus digits*, and for a small reading on a large range the digits dominate (2.5 % for 0.1 V on 2 V): the smallest range that does not overflow is the best. Two wires add the leads to a small resistor (60 % for 1 Ω): the four-wire connection takes the leads out. An averaging meter is right only for a sine; for anything else, a square wave or a pulse train, one needs a true-RMS meter with a crest-factor margin. An integration time of a multiple of the mains period cancels it.

## Limits

- The values are those of a handheld meter of the lesson, not of a particular instrument; the datasheet gives the accuracy per range and per function, with a temperature coefficient and a calibration period.
- The input of a real meter has a capacitance (about 100 pF) and an AC range with a bandwidth of a few kHz, so an alternating measurement at high frequency is wrong in a way that is not in these numbers.
- The true-RMS meter has its own limits (the crest factor, the bandwidth, a dc-coupled or ac-coupled input), and a pulse train of 10 % is at the limit.
- A fast ripple on a dc voltage is not removed by an integration of 100 ms if its frequency is not a multiple of 10 Hz, and the rejection of the mains drops with the drift of its frequency.
- A meter on the current range of a circuit that can short (the "10 A" input on a voltage source) is a classic way to blow a fuse and to burn a lead: the test leads belong in the right sockets for the quantity measured.

## Exercises

1. A 10 MΩ meter measures the output of a divider of 470 kΩ and 470 kΩ. What does it read for 12 V?
2. On the 200 mV range (1999 counts, ±(0.5 % + 2 digits)) what is the accuracy at 150 mV?
3. What is the reading of an averaging meter for a square wave of ±5 V?

### Solutions

1. $R_2\parallel R_{in} = 449$ kΩ and $V = 12\cdot449/(470 + 449) = 5.86$ V, **2.3 % low**.
2. $\pm(0.75 + 0.2)$ mV $= \pm0.95$ mV = ±0.63 %.
3. $1.1107\cdot5 = 5.55$ V (the true RMS is 5 V).
