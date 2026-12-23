# 26.3 The oscilloscope and its probe

**Question.** An oscilloscope probe divides by ten and costs one trimmer: what happens when it is set too low or too high, and what does it add to the circuit it touches? How fast a signal can a scope of 100 MHz show, how much does it change the rise time of a fast edge, why does a long ground lead ring, and what is shown when the signal is faster than the sampling?

**You need:** [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) (the RC time constant) and [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md) (the transfer function). **You get:** the compensation of a 10× probe and the step response when it is wrong, the load it puts on the circuit, the combination of rise times and the amplitude error near the bandwidth, the resonance of the ground lead, and the frequency to which an undersampled signal folds.

## The circuit

The probe is a resistor and a trimmer capacitor in parallel, in series with the input of the scope, which is a resistor in parallel with a capacitor (its own plus the cable).

| Symbol | Meaning | Value |
|---|---|---|
| $R_p$, $C_p$ | probe resistor and trimmer | 9 MΩ, adjusted |
| $R_{in}$, $C_t$ | input of the scope, with the cable | 1 MΩ, 115 pF |
| BW | bandwidth of the scope | 100 MHz |
| $t_{sig}$ | rise time of the signal | 5 ns |
| $L_g$ | ground lead of 15 cm, or of 2 cm | 150 nH, 15 nH |
| $R_s$ | source resistance of the test point | 50 Ω |
| $f_s$ | sampling rate | 1 GS/s |

The values are those of a typical bench scope and its probe, **chosen for the lesson**.

```ndsharp
Schematic("The probe and the input of the scope: a divider by ten",
    "vsource 0,3 0,8 Vin",
    "wire 0,8 3,8",
    "resistor 3,8 7,8 Rp 9 Mohm",
    "resistor 7,8 7,3 Rin 1 Mohm",
    "wire 0,3 7,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Compensation.** The divider has the same ratio at dc and at high frequency when

$$R_pC_p = R_{in}C_t,\qquad C_p = \frac{R_{in}C_t}{R_p} \tag{1}$$

The step response goes from $v_0 = C_p/(C_p + C_t)$ to $v_f = R_{in}/(R_p + R_{in})$ with a time constant $\tau = (R_p\parallel R_{in})(C_p + C_t)$. If $v_0 < v_f$ the probe is under-compensated (rounded corner), if $v_0 > v_f$ over-compensated (a spike).

**Load.** A compensated probe shows to the circuit $R_p + R_{in}$ = 10 MΩ and a capacitance $C_pC_t/(C_p + C_t)$.

**Rise time and bandwidth.** The scope behaves as a first-order low-pass of $t_r = 0.35/BW$ and the rise times add in quadrature:

$$t_{meas} = \sqrt{t_{sig}^2 + t_{scope}^2} \tag{2}$$

The amplitude of a sine at $f$ is $1/\sqrt{1 + (f/BW)^2}$ of the true one.

**Ground lead.** $L_g$ with the capacitance of the probe $C$ resonates at $f_0 = 1/(2\pi\sqrt{L_gC})$, with a quality factor $Q = \sqrt{L_g/C}/R_s$ for a source resistance $R_s$.

**Aliasing.** A sine of frequency $f$ sampled at $f_s$ is seen at $|f - f_s\,\mathrm{round}(f/f_s)|$.

## Compute

The compensation, the step responses, the load, the rise time, the amplitude error, the ring of the ground lead and the alias.

```ndsharp
double Rp = 9e6, Rin = 1e6, Ct = 115e-12, Cpo = Rin*Ct/Rp;
Console.WriteLine($"compensation: Cp = {Cpo*1e12:F2} pF; dc ratio {Rin/(Rp + Rin):F4}, high-frequency ratio {Cpo/(Cpo + Ct):F4}");
double vf = Rin/(Rp + Rin);
double[] Cps = { 6e-12, Cpo, 20e-12 }; string[] nm = { "under (6 pF)", "compensated", "over (20 pF)" };
for (int k = 0; k < 3; k++)
{
    double v0 = Cps[k]/(Cps[k] + Ct), ta = (Rp*Rin/(Rp + Rin))*(Cps[k] + Ct);
    Console.WriteLine($"{nm[k],-14}: starts at {v0:F4}, ends at {vf:F4} (initial error {100*(v0/vf - 1):+0;-0} %), time constant {ta*1e6:F0} us");
}
Console.WriteLine($"load of the probe: {(Rp + Rin)*1e-6:F0} Mohm in parallel with {Cpo*Ct/(Cpo + Ct)*1e12:F1} pF (the scope alone: 1 Mohm, {Ct*1e12:F0} pF); bandwidth with a source of 50 kohm: {1/(2*Math.PI*50e3*Cpo*Ct/(Cpo + Ct))*1e-3:F0} kHz with the probe, {1/(2*Math.PI*50e3*Ct)*1e-3:F1} kHz without");
double BW = 100e6, tr = 0.35/BW, ts = 5e-9;
Console.WriteLine($"scope of {BW*1e-6:F0} MHz: rise time {tr*1e9:F1} ns; a signal of {ts*1e9:F0} ns is shown with {1e9*Math.Sqrt(ts*ts + tr*tr):F2} ns ({100*(Math.Sqrt(ts*ts + tr*tr)/ts - 1):+0;-0} %); one of 1 ns with {1e9*Math.Sqrt(1e-18 + tr*tr):F2} ns");
foreach (double f in new[] { BW/10, BW/5, BW/3, BW })
    Console.WriteLine($"sine at {f*1e-6,5:F1} MHz: amplitude {100/Math.Sqrt(1 + (f/BW)*(f/BW)):F1} % of the true one");
double Cprobe = Cpo*Ct/(Cpo + Ct), Rs = 50;
foreach (double Lg in new[] { 150e-9, 15e-9 })
    Console.WriteLine($"ground lead of {Lg*1e9,3:F0} nH with {Cprobe*1e12:F1} pF: resonance {1/(2*Math.PI*Math.Sqrt(Lg*Cprobe))*1e-6:F0} MHz, Q = {Math.Sqrt(Lg/Cprobe)/Rs:F1}");
double fs = 1e9;
foreach (double f in new[] { 100e6, 400e6, 900e6, 1.3e9 })
    Console.WriteLine($"sine at {f*1e-6,6:F0} MHz sampled at {fs*1e-6:F0} MS/s is seen at {Math.Abs(f - fs*Math.Round(f/fs))*1e-6:F0} MHz");
double[] t = Arange(0, 201).Map(i => 3e-6*i);
NewFigure();
string[] cols = { "#eb6834", "#2a78d6", "#8c8c8c" };
for (int k = 0; k < 3; k++)
{
    double v0 = Cps[k]/(Cps[k] + Ct), ta = (Rp*Rin/(Rp + Rin))*(Cps[k] + Ct);
    Plot(t.Map(x => x*1e6), t.Map(x => (vf + (v0 - vf)*Math.Exp(-x/ta))/vf), cols[k], 2, label: nm[k]);
}
XLabel("time (us)"); YLabel("reading relative to the final value"); Title("Probe: response to a step when under, well and over compensated"); Legend();
ShowFigure();
```

```text
compensation: Cp = 12.78 pF; dc ratio 0.1000, high-frequency ratio 0.1000
under (6 pF)  : starts at 0.0496, ends at 0.1000 (initial error -50 %), time constant 109 us
compensated   : starts at 0.1000, ends at 0.1000 (initial error +0 %), time constant 115 us
over (20 pF)  : starts at 0.1481, ends at 0.1000 (initial error +48 %), time constant 122 us
load of the probe: 10 Mohm in parallel with 11.5 pF (the scope alone: 1 Mohm, 115 pF); bandwidth with a source of 50 kohm: 277 kHz with the probe, 27.7 kHz without
scope of 100 MHz: rise time 3.5 ns; a signal of 5 ns is shown with 6.10 ns (+22 %); one of 1 ns with 3.64 ns
sine at  10.0 MHz: amplitude 99.5 % of the true one
sine at  20.0 MHz: amplitude 98.1 % of the true one
sine at  33.3 MHz: amplitude 94.9 % of the true one
sine at 100.0 MHz: amplitude 70.7 % of the true one
ground lead of 150 nH with 11.5 pF: resonance 121 MHz, Q = 2.3
ground lead of  15 nH with 11.5 pF: resonance 383 MHz, Q = 0.7
sine at    100 MHz sampled at 1000 MS/s is seen at 100 MHz
sine at    400 MHz sampled at 1000 MS/s is seen at 400 MHz
sine at    900 MHz sampled at 1000 MS/s is seen at 100 MHz
sine at   1300 MHz sampled at 1000 MS/s is seen at 300 MHz
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The trimmer that compensates the probe is **12.78 pF**: both the dc ratio and the high-frequency one are 0.1000. With 6 pF the step starts at 0.0496 and reaches 0.1000 with a time constant of 109 µs (the first value is 50 % low: a rounded corner); with 20 pF it starts at 0.1481, **48 % high**, and settles in 122 µs (a spike). The probe shows the circuit 10 MΩ in parallel with 11.5 pF instead of 1 MΩ and 115 pF: with a source of 50 kΩ the bandwidth is 277 kHz, against 27.7 kHz without the probe. A scope of 100 MHz has a rise time of 3.5 ns and shows an edge of 5 ns as **6.10 ns (+22 %)**, an edge of 1 ns as 3.64 ns; a sine at a fifth of the bandwidth is 1.9 % low and at the bandwidth 70.7 %. A ground lead of 150 nH resonates with the probe at **121 MHz** with Q = 2.3 (the edge rings), a short one of 15 nH at 383 MHz with Q = 0.7. A sine of 900 MHz sampled at 1 GS/s appears at **100 MHz**, one of 1.3 GHz at 300 MHz.

## Check

```ndsharp
double v0c = Cps[2]/(Cps[2] + Ct), v1c = Cps[0]/(Cps[0] + Ct);
Check(Abs(Cpo*1e12 - 12.78) < 0.01 && Abs(Cpo/(Cpo + Ct) - Rin/(Rp + Rin)) < 1e-12, "compensation");
Check(Abs(100*(v0c/vf - 1) - 48.1) < 0.1 && Abs(100*(v1c/vf - 1) + 50.4) < 0.1, "step with the wrong trimmer");
Check(Abs(1e9*Math.Sqrt(ts*ts + tr*tr) - 6.10) < 0.01 && Abs(100/Math.Sqrt(1 + 0.04) - 98.1) < 0.1, "rise time and amplitude");
Check(Abs(1/(2*Math.PI*Math.Sqrt(150e-9*Cprobe))*1e-6 - 121) < 1 && Abs(Math.Sqrt(150e-9/Cprobe)/Rs - 2.28) < 0.02, "ground lead");
Check(Abs(Math.Abs(900e6 - fs*Math.Round(900e6/fs)) - 100e6) < 1 && Abs(Math.Abs(1.3e9 - fs*Math.Round(1.3e9/fs)) - 300e6) < 1, "alias");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A 10× probe is a divider that has to be right at all frequencies: the trimmer must make $R_pC_p = R_{in}C_t$ (12.8 pF here), otherwise a square wave shows a rounded corner (under) or a spike (over), a half-wrong amplitude at the start of every edge. The probe also *unloads* the circuit, 10 MΩ and 11.5 pF instead of 1 MΩ and 115 pF, which is what matters on a high impedance. The bandwidth of the scope is also a rise time, and the two add in quadrature: an edge of 5 ns on a scope of 100 MHz is 22 % slower, and one of 1 ns is three times slower; to see an edge within a few percent the scope must be several times faster than the edge. A long ground lead and the probe capacitance resonate at 121 MHz and ring; the short spring lead is the cure. If the sampling is slower than twice the signal, the signal appears at a false lower frequency.

## Limits

- The probe is modelled with two lumped resistors and capacitors; a real one is a cable with a resistive centre (a lossy line) and a trimmer at the scope end, and has a higher-order response.
- The scope's front end is not first order and its bandwidth is specified with an amplitude of −3 dB; many have a Gaussian response, for which the rise time is 0.35/BW and the quadrature sum is exact.
- Active probes, differential probes and 50 Ω probes have other input capacitance and other limits; a current probe is a transformer or a Hall sensor (chapter 25.5).
- The aliasing is shown for a sine; a real scope has an input low-pass and an interpolation filter, and the rule of five samples per period is for a good shape, not for the frequency alone.
- Ringing of the ground lead is partly real (it exists in the circuit when the lead is part of the loop) and partly an artefact of the measurement: one has to tell them apart by changing the lead.

## Exercises

1. What trimmer would compensate a probe with $R_p$ = 9 MΩ into 1 MΩ and 100 pF?
2. What rise time does a scope of 350 MHz show for a signal of 2 ns?
3. At what frequency does a sine of 640 MHz appear when sampled at 500 MS/s?

### Solutions

1. $C_p = 1\ \mathrm{M\Omega}\cdot100\ \mathrm{pF}/9\ \mathrm{M\Omega} = 11.1$ pF.
2. $t_{scope} = 0.35/350\ \mathrm{MHz} = 1$ ns, and $\sqrt{4 + 1} = 2.24$ ns (+12 %).
3. $|640 - 500\cdot1| = 140$ MHz.
