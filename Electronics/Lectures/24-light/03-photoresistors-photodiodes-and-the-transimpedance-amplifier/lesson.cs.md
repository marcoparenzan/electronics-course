# 24.3 Photoresistors, photodiodes and the transimpedance amplifier

**Question.** A photoresistor (10 kΩ at 10 lux) in a divider from 5 V: which fixed resistor centres the output on 100 lux, and what is the output at 1, 10, 100 and 1000 lux? A photodiode gives 0.5 A/W: with a transimpedance amplifier of 1 MΩ, what is the output for 1 µW, how much bandwidth does it have, how large must the feedback capacitor be to avoid peaking, and what is the smallest power it can see?

**You need:** [chapter 10.1](../../10-operational-amplifiers/01-the-ideal-op-amp/lesson.m.md), [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md) and [chapter 24.2](../02-driving-leds/lesson.m.md). **You get:** the power law of a photoresistor and its divider, the responsivity of a photodiode from the quantum efficiency, its two modes (photovoltaic and photoconductive) and the junction capacitance, the transfer function of a transimpedance amplifier with the input capacitance and the op-amp bandwidth, the compensation capacitor, and the noise floor of the photodiode and the feedback resistor.

## The circuit

A divider with a photoresistor; and a photodiode at the inverting input of an op-amp with a feedback resistor $R_f$ and a capacitor $C_f$.

| Symbol | Meaning | Value |
|---|---|---|
| photoresistor | $R_{10}$ at 10 lux, exponent $\gamma$, supply | 10 kΩ, 0.7, 5 V |
| photodiode | quantum efficiency $\eta$, wavelength | 0.8, 850 nm |
| $C_j$ | junction capacitance at 0 V, at −5 V | 45 pF, 16 pF (with 5 pF of amplifier input) |
| $R_f$ | feedback resistor | 1 MΩ |
| op-amp | gain-bandwidth product | 10 MHz |
| $I_d$ | dark current at −5 V | 1 nA |
| $T$ | temperature | 300 K |

The photoresistor's law and the capacitances are **chosen for the lesson**, of the order of a cadmium-sulphide cell and a small silicon photodiode; the datasheet gives them.

```ndsharp
Schematic("The transimpedance amplifier: the photodiode current flows through Rf, the output is I x Rf",
    "diode 1.8,0 1.8,2.5 photodiode",
    "wire 1.8,2.5 2.5,2.5",
    "wire 1.8,2.5 1.8,4",
    "resistor 1.8,4 5.5,4 Rf",
    "wire 5.5,4 5.5,2",
    "wire 1.8,4 1.8,5.5",
    "capacitor 1.8,5.5 5.5,5.5 Cf",
    "wire 5.5,5.5 5.5,4",
    "opamp 4,2",
    "wire 2.5,1.5 2.5,0",
    "wire 5.5,2 6.5,2",
    "wire 0,0 2.5,0",
    "ground 0,0");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Photoresistor.** $R(E) = R_{10}\,(E/10\ \mathrm{lux})^{-\gamma}$. In a divider with a fixed resistor $R_1$ to the supply, $V_{out} = V_s\,R_1/(R_1 + R(E))$ (the output rises with the light); the fixed resistor equal to $R$ at the centre of the range gives the middle of the supply there, and the best slope.

**Photodiode.** Each absorbed photon of energy $hc/\lambda$ gives an electron with probability $\eta$:

$$S = \frac{I_{ph}}{P} = \frac{\eta\,q\,\lambda}{hc} \tag{1}$$

(0.55 A/W at 850 nm for $\eta$ = 0.8). In the **photovoltaic** mode (no bias) the open-circuit voltage is logarithmic, $V_{oc} = nV_T\ln(I_{ph}/I_s + 1)$; in the **photoconductive** mode (reverse bias) the current is linear and the capacitance, $C_j(V) = C_0/\sqrt{1 + V/0.7}$, is lower.

**Transimpedance amplifier.** The current $I$ from the photodiode (capacitance $C_{in}$ at the node) flows through $Z_f = R_f/(1 + sR_fC_f)$ and the op-amp has the gain $A = \omega_t/s$:

$$\frac{V_{out}}{I} = -\frac{Z_f}{1 + (1 + sC_{in}Z_f)/A} \tag{2}$$

The input capacitance and $R_f$ form a pole in the loop that peaks the response. A capacitor

$$C_f = \sqrt{\frac{C_{in}}{2\pi R_f f_t}} \tag{3}$$

gives a flat (Butterworth) response with $f_{-3dB} = \sqrt{f_t/(2\pi R_fC_{in})}$.

**Noise.** The feedback resistor makes the current noise $\sqrt{4kT/R_f}$ and the dark current the shot noise $\sqrt{2qI_d}$, per root hertz. The **noise equivalent power** is their sum in power divided by $S$.

## Compute

The photoresistor in its divider; the photodiode and the transimpedance amplifier with three feedback capacitors.

```ndsharp
using System.Numerics;
double R10 = 1e4, gam = 0.7, Vs = 5;
double Rl(double E) => R10*Math.Pow(E/10, -gam);
double R1 = Rl(100);
Console.WriteLine($"photoresistor: R = {Rl(1):F0} ohm at 1 lux, {Rl(10):F0} at 10, {Rl(100):F0} at 100, {Rl(1000):F0} at 1000; fixed resistor for the centre at 100 lux: {R1:F0} ohm");
foreach (int E in new[] { 1, 10, 100, 1000 })
    Console.WriteLine($"  {E,5} lux: Vout = {Vs*R1/(R1 + Rl(E)):F3} V");
double h = 6.62607e-34, c = 2.99792458e8, q = 1.602177e-19, kB = 1.380649e-23;
double eta = 0.8, lam = 850e-9, S = eta*q*lam/(h*c);
Console.WriteLine($"photodiode: responsivity {S:F3} A/W at 850 nm; 1 uW gives {1e9*S*1e-6:F0} nA");
double Is = 1e-9, Vt = 0.02585;
Console.WriteLine($"photovoltaic mode (Is = 1 nA, n = 1): Voc = {1e3*Vt*Math.Log(1e-9/Is + 1):F0} mV at 1 nA, {1e3*Vt*Math.Log(1e-6/Is + 1):F0} mV at 1 uA, {1e3*Vt*Math.Log(1e-3/Is + 1):F0} mV at 1 mA: {1e3*Vt*Math.Log(10):F0} mV per decade");
double Cj(double V) => 45e-12/Math.Sqrt(1 + V/0.7);
Console.WriteLine($"junction capacitance: {1e12*Cj(0):F1} pF at 0 V, {1e12*Cj(5):F1} pF at -5 V");
double Rf = 1e6, ft = 10e6, wt = 2*Math.PI*ft;
double Cin0 = 45e-12 + 5e-12, Cin5 = Cj(5) + 5e-12;
double Tia(double fr, double rf, double cf, double cin)
{
    var s = new Complex(0, 2*Math.PI*fr); var zf = rf/(1 + s*rf*cf);
    return Complex.Abs(-zf/(1 + (1 + s*cin*zf)/(wt/s)));
}
double[] f = Logspace(3, 7, 2000);
double Cfopt = Math.Sqrt(Cin0/(2*Math.PI*Rf*ft));
Console.WriteLine($"Cin = {1e12*Cin0:F0} pF at 0 V: Cf optimum {1e12*Cfopt:F2} pF, ideal bandwidth {1e-3*Math.Sqrt(ft/(2*Math.PI*Rf*Cin0)):F0} kHz; Cin = {1e12*Cin5:F0} pF at -5 V: Cf {1e12*Math.Sqrt(Cin5/(2*Math.PI*Rf*ft)):F2} pF, bandwidth {1e-3*Math.Sqrt(ft/(2*Math.PI*Rf*Cin5)):F0} kHz");
double[] cfs = { 0, Cfopt, 2*Cfopt }; string[] names = { "Cf = 0", "Cf optimum", "Cf = 2 x optimum" };
for (int k = 0; k < 3; k++)
{
    double[] m = f.Map(x => Tia(x, Rf, cfs[k], Cin0)); double pk = m.Max()/Rf;
    int i3 = Array.FindIndex(Enumerable.Range(0, f.Length).ToArray(), j => m[j] < Rf/Math.Sqrt(2) && f[j] > 1e4);
    Console.WriteLine($"{names[k],-17}: peak {20*Math.Log10(pk):F2} dB above the DC gain, -3 dB at {1e-3*f[i3]:F0} kHz");
}
Console.WriteLine($"output for 1 uW: {S*1e-6*Rf:F2} V");
double bw = Math.Sqrt(ft/(2*Math.PI*Rf*Cin0));
double inj = Math.Sqrt(4*kB*300/Rf), ish = Math.Sqrt(2*q*1e-9);
Console.WriteLine($"noise: Rf {1e12*inj:F3} pA/rtHz, dark current {1e12*ish:F3} pA/rtHz; in {1e-3*bw:F0} kHz: {1e12*inj*Math.Sqrt(bw):F1} pA and {1e12*ish*Math.Sqrt(bw):F1} pA; NEP = {1e9*Math.Sqrt(inj*inj + ish*ish)*Math.Sqrt(bw)/S:F3} nW ({1e12*Math.Sqrt(inj*inj + ish*ish)/S:F3} pW/rtHz)");
NewFigure();
string[] cols = { "#eb6834", "#2a78d6", "#8c8c8c" }; string[] labs = { "Cf = 0", "Cf optimum", "2 x optimum" };
for (int k = 0; k < 3; k++) Semilogx(f, f.Map(x => 20*Math.Log10(Tia(x, Rf, cfs[k], Cin0)/Rf)), cols[k], 2, label: labs[k]);
YLim(-30, 15); XLabel("frequency (Hz)"); YLabel("gain relative to Rf (dB)"); Title("The input capacitance peaks the transimpedance amplifier; Cf flattens it"); Legend();
ShowFigure();
```

```text
photoresistor: R = 50119 ohm at 1 lux, 10000 at 10, 1995 at 100, 398 at 1000; fixed resistor for the centre at 100 lux: 1995 ohm
      1 lux: Vout = 0.191 V
     10 lux: Vout = 0.832 V
    100 lux: Vout = 2.500 V
   1000 lux: Vout = 4.168 V
photodiode: responsivity 0.548 A/W at 850 nm; 1 uW gives 548 nA
photovoltaic mode (Is = 1 nA, n = 1): Voc = 18 mV at 1 nA, 179 mV at 1 uA, 357 mV at 1 mA: 60 mV per decade
junction capacitance: 45.0 pF at 0 V, 15.8 pF at -5 V
Cin = 50 pF at 0 V: Cf optimum 0.89 pF, ideal bandwidth 178 kHz; Cin = 21 pF at -5 V: Cf 0.57 pF, bandwidth 277 kHz
Cf = 0           : peak 34.95 dB above the DC gain, -3 dB at 277 kHz
Cf optimum       : peak 1.20 dB above the DC gain, -3 dB at 224 kHz
Cf = 2 x optimum : peak -0.00 dB above the DC gain, -3 dB at 115 kHz
output for 1 uW: 0.55 V
noise: Rf 0.129 pA/rtHz, dark current 0.018 pA/rtHz; in 178 kHz: 54.4 pA and 7.6 pA; NEP = 0.100 nW (0.237 pW/rtHz)
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The photoresistor goes from 50 kΩ at 1 lux to 0.4 kΩ at 1000 lux, a power law of exponent −0.7; with a fixed resistor of 2.0 kΩ (its value at 100 lux) the output is 0.19 V at 1 lux, 0.83 V at 10, 2.50 V at 100 and 4.17 V at 1000 lux: it covers three decades of light in a 4 V swing, with a slope that is steepest at the centre. The photodiode gives 0.548 A/W at 850 nm, 548 nA for 1 µW; in the photovoltaic mode its voltage rises by 60 mV per decade of current (a logarithmic sensor of large range, but slow), in the photoconductive mode its capacitance falls from 45 pF to 16 pF with 5 V of reverse bias. The transimpedance amplifier with 1 MΩ gives 0.55 V for 1 µW. With the 50 pF of input capacitance (0 V bias) and no $C_f$ the response **peaks by 35 dB**: the amplifier is on the verge of oscillating. With $C_f$ = 0.89 pF the peak is 1.2 dB and the bandwidth about 200 kHz (the ideal 178 kHz); with twice that value the response is flat and the bandwidth 115 kHz. Biasing the diode at −5 V lowers $C_{in}$ to 21 pF and raises the ideal bandwidth to 277 kHz with a $C_f$ of 0.57 pF. The noise of the 1 MΩ is 0.129 pA/√Hz, the shot noise of 1 nA of dark current 0.018 pA/√Hz: in 178 kHz, 54 pA and 8 pA, a noise-equivalent power of 0.10 nW.

## Check

```ndsharp
Check(Abs(R1 - 1995) < 1 && Abs(Vs*R1/(R1 + Rl(100)) - 2.5) < 1e-9 && Abs(Rl(1)/Rl(1000) - Math.Pow(10, 3*gam)) < 1e-6, "photoresistor");
Check(Abs(S - 0.548) < 0.002 && Abs(1e3*Vt*Math.Log(10) - 59.5) < 0.1, "photodiode");
double[] m0 = f.Map(x => Tia(x, Rf, 0, Cin0)), m1 = f.Map(x => Tia(x, Rf, Cfopt, Cin0)), m2 = f.Map(x => Tia(x, Rf, 2*Cfopt, Cin0));
Check(20*Math.Log10(m0.Max()/Rf) > 20 && 20*Math.Log10(m1.Max()/Rf) < 2 && m2.Max()/Rf < 1.001, "peaking");
Check(Abs(1e12*Cfopt - 0.89) < 0.02 && Abs(1e-3*Math.Sqrt(ft/(2*Math.PI*Rf*Cin0)) - 178) < 1, "optimum Cf and bandwidth");
Check(Abs(m1[0]/Rf - 1) < 1e-3, "DC gain is Rf");
Check(Abs(1e12*inj - 0.129) < 0.002 && Abs(1e9*Math.Sqrt(inj*inj + ish*ish)*Math.Sqrt(bw)/S - 0.100) < 0.005, "noise");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A photoresistor follows a power law of the light and, in a divider whose fixed resistor equals its value at the centre of the range (2.0 kΩ at 100 lux), turns three decades of light into a swing of 4 V; it is cheap and slow. A photodiode is a current source proportional to the optical power ($S = \eta q\lambda/hc$ = 0.55 A/W): in the photoconductive mode, with reverse bias, it is linear and fast and read by a transimpedance amplifier, whose gain is $R_f$ and whose bandwidth is limited by $\sqrt{f_t/2\pi R_fC_{in}}$. The input capacitance makes the response peak (35 dB without $C_f$): a feedback capacitor of $\sqrt{C_{in}/2\pi R_ff_t}$ (0.9 pF) flattens it. The floor is the noise of $R_f$, about 0.1 nW in the band.

## Limits

- A photoresistor has a memory of the light it saw before (minutes), a response of tens of milliseconds, a temperature coefficient and a spectral response peaked in the green; its exponent changes with the level.
- The responsivity depends on the wavelength (zero beyond 1.1 µm for silicon) and the quantum efficiency on the coating; it is taken as constant here.
- The transfer function (2) assumes a single-pole op-amp; a real one has more poles and an output resistance, which change the optimum $C_f$ by a factor of order one, and the stray capacitance across $R_f$ (0.1 to 0.2 pF) is part of $C_f$.
- A high $R_f$ makes the output sensitive to the leakage on the board and to the offset current of the op-amp; guard rings and a FET input are used.
- The noise has also the voltage noise of the op-amp acting on $C_{in}$, which dominates at high frequency ("noise gain peaking").
- In the photovoltaic mode the diode is nonlinear but has no dark current and less low-frequency noise; solar cells (chapter 16.2) work in that mode.

## Exercises

1. What fixed resistor centres the photoresistor divider on 1000 lux?
2. What is the output of the transimpedance amplifier (1 MΩ) for 5 µW at 850 nm?
3. What $C_f$ and what bandwidth for $R_f$ = 100 kΩ, $C_{in}$ = 20 pF, $f_t$ = 10 MHz?

### Solutions

1. $R(1000) = 10\,\mathrm{k}\Omega\cdot100^{-0.7} = 398$ Ω.
2. $0.548\cdot5\cdot10^{-6}\cdot10^6 = 2.74$ V.
3. $C_f = \sqrt{20\cdot10^{-12}/(2\pi\cdot10^5\cdot10^7)} = 1.8$ pF; the bandwidth is $\sqrt{10^7/(2\pi\cdot10^5\cdot20\cdot10^{-12})} = 892$ kHz.
