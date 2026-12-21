# 17.2 Audio amplifier, part 2

**Question.** Is it stable, how clean is it, and how hot does it get?

**You need:** [chapter 17.1](../01-audio-amplifier-part-1/lesson.m.md), [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md) and [chapter 7.8](../../07-one-transistor-amplifiers/08-noise/lesson.m.md). **You get:** stability margin, distortion, noise and dissipation.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_m$ | compensation capacitor | 10 pF, then 470 pF |
| parasitics | invented, in place of the transistor capacitances | 100 pF to 4 nF |
| $\hat v$ | output amplitude | 12 V |
| $R_s$ | source resistance | 1 kΩ |

## Equations

**Stability.** Break the loop at the inverting input: the **loop gain** $T(s)$ is what comes back. With the phase of $-T$ included, the **phase margin** at $|T| = 1$ is

$$PM = 180^\circ + \arg T(j\omega_c) \tag{1}$$

A capacitor $C_m$ across the voltage stage (Miller, chapter 8.3) makes one pole dominant: less bandwidth, more margin.

**Distortion** is divided by about $1+T$ by the feedback, which is why $T$ should be large in the audio band.

**Noise** at the input, from the resistances seen there:

$$e_n^2 = 4kT\,(R_s + R_1\parallel R_2) + e_{pair}^2 \tag{2}$$

**Dissipation** of the output stage with a sine of amplitude $\hat v$:

$$P_d = \frac{2V_{CC}\hat v}{\pi R_L} - \frac{\hat v^2}{2R_L} \tag{3}$$

largest at $\hat v = 2V_{CC}/\pi$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// the whole amplifier as a netlist: signal source src, spread of bias voltage vb
string[] Amp(string src, double vb) => new[] { "V1 p 0 18", "V2 m 0 -18", "V3 in 0 " + src,
    "I1 p t 2m", "Q1 c1 fb t pnp bf=200", "Q2 c2 in t pnp bf=200",
    "Q3 c1 c1 m npn bf=200", "Q4 c2 c1 m npn bf=200",
    "Q5 b c2 m npn bf=200", "I2 p a 20m", $"V4 a b {vb:G9}",
    "Q6 p a e1 npn bf=150", "Q7 m b e2 pnp bf=150", "R3 e1 out 0.33", "R4 out e2 0.33",
    "R5 out 0 8", "R2 out fb 22k", "R1 fb 0 1k", "C1 c2 b 470p" };
```

```ndsharp
var vb = 1.5926;
// parasitic capacitances, invented: they give the other poles a real transistor would have
string[] par = ["C3 a e1 4n", "C4 b e2 4n", "C5 c2 m 100p", "C6 b 0 100p", "C7 fb 0 100p"];

// loop broken at the inverting input: the inductor keeps the DC bias, the source drives fb for AC
string[] Loop(double bias, double cm, string[] parasitic)
{
    var n = Amp("0", bias);
    n[^3] = "R2 out x 22k";
    n[^2] = "R1 x 0 1k";
    n[^1] = $"C1 c2 b {cm:G12}";
    return Concat(n, parasitic, new[] { "L9 x fb 1000", "C9 fb s 1", "V9 s 0 ac(1,0)" });
}

var f = Logspace(1, 10, 600);
var T = new[] { 10e-12, 470e-12 }.Map(cm =>
{
    var r = CircuitAc(Loop(vb, cm, par), f);
    return r.NodeVoltages["x"].Map(r.NodeVoltages["fb"], (x, fb) => -x/fb);
});
```

```ndsharp
NewFigure(6.2, 5.2);
Subplot(2, 1, 1);
Semilogx(f, Db(T[0]), Orange, 2, label: "10 pF");
Semilogx(f, Db(T[1]), Blue, 2, label: "470 pF");
Semilogx(f, Zeros(f.Length), "#8c8c8c", style: "--");
YLabel("dB"); Title("Loop gain"); Legend();
var ph = new double[2][];
var fc = new double[2];
var PM = new double[2];
for (int m = 0; m < 2; m++)
{
    var Tk_ = T[m];
    var phase = Degrees(CumSum(Arange(Tk_.Length).Map(k => k == 0 ? Tk_[0].Phase : (Tk_[(int)k]/Tk_[(int)k - 1]).Phase)));
    var i = Find(Tk_.Length, k => Tk_[k].Magnitude < 1)[0];
    ph[m] = phase;
    fc[m] = f[i];
    PM[m] = 180 + phase[i];
}
Subplot(2, 1, 2);
Semilogx(f, ph[0], Orange, 2);
Semilogx(f, ph[1], Blue, 2);
YLabel("degrees"); XLabel("Hz");
ShowFigure();
var crossover_kHz = fc.Map(x => x/1e3);
var T1k_dB = 20*Log10(Abs(Interp(1e3, f, Abs(T[1]))));
Console.WriteLine($"crossover_kHz = {Show(crossover_kHz)}");
Console.WriteLine($"PM = {Show(PM)}");
Console.WriteLine($"T1k_dB = {T1k_dB:F4}");
```

![Figure 1](lesson.cs_images/cell-007-1.png)

```text
crossover_kHz = [20441.7244 540.6151]
PM = [69.2539 89.9286]
T1k_dB = 50.1384
```

### Distortion, with and without bias

```ndsharp
double Thd(double[] v)
{
    var X = Abs(Spectrum(v));
    var h = Enumerable.Range(1, 10).Select(k => X[5*k]).ToArray();
    return Sqrt(h[1..].Sum(a => a*a))/h[0];
}

var source = $"sin(0,{12.0/23:G6},1k)";
var output = new double[2][];
var THD = new double[2];
var biases = new[] { vb, 1.0 };
for (int m = 0; m < 2; m++)
{
    var r = CircuitTran(Amp(source, biases[m]), 1e-6, 7e-3);
    var o = r.NodeVoltages["out"][^5000..];                        // five whole periods
    output[m] = o;
    THD[m] = Thd(o);
}
var THD_percent = THD.Map(x => 100*x);
Console.WriteLine($"THD_percent = {Show(THD_percent)}");
NewFigure();
Plot(Arange(1, 5001).Map(k => k/1000), output[1].Map(output[0], (a, b) => a - b), Orange);
XLabel("time (ms)"); YLabel("V"); Title("What under-biasing adds to the output");
ShowFigure();
```

```text
THD_percent = [0.0003 0.0118]
```

![Figure 2](lesson.cs_images/cell-009-1.png)

### Noise

```ndsharp
double k_ = 1.380649e-23, Tk = 298, Rs = 1000;
var Rfb = 1/(1.0/1000 + 1.0/22000);
var gm = 1e-3/(k_*Tk/1.602176634e-19);                        // each input transistor at 1 mA
var e2 = 4*k_*Tk*(Rs + Rfb) + 2*(2*k_*Tk/gm);                 // two transistors, shot noise
var noise_in_uV = 1e6*Sqrt(e2*20e3);
var noise_out_uV = 23*noise_in_uV;
var SNR_dB = 20*Log10((12.65/Sqrt(2))/(noise_out_uV*1e-6));
Console.WriteLine($"noise_in_uV = {noise_in_uV:F4}");
Console.WriteLine($"noise_out_uV = {noise_out_uV:F4}");
Console.WriteLine($"SNR_dB = {SNR_dB:F4}");
```

```text
noise_in_uV = 0.8077
noise_out_uV = 18.5779
SNR_dB = 113.6516
```

### Heat

```ndsharp
var vo = Linspace(0, 17, 200);
var Pd = vo.Map(v => 2*18*v/(PI*8) - v*v/(2*8));
var best = ArgMax(Pd);
var Pdmax = Pd[best];
NewFigure();
Plot(vo.Map(v => v*v/16), Pd, Orange, 2);
XLabel("output power (W)"); YLabel("dissipation (W)"); Title("The heat is largest well below full power");
ShowFigure();
var at_volts = vo[best];
var Rsa = (125 - 40)/(Pdmax + 2*18*0.08) - 1.0;          // K/W, chapter 15.16, quiescent power included
Console.WriteLine($"Pdmax = {Pdmax:F4}");
Console.WriteLine($"at_volts = {at_volts:F4}");
Console.WriteLine($"Rsa = {Rsa:F4}");
```

![Figure 3](lesson.cs_images/cell-013-1.png)

```text
Pdmax = 8.2070
at_volts = 11.4472
Rsa = 6.6666
```

## Check

More compensation gives more margin and less bandwidth; correct bias gives much less distortion; (3) peaks at $2V_{CC}/\pi$.

```ndsharp
Check(PM[1] > 60 && PM[1] > PM[0] && fc[1] < fc[0], "(1)");
Check(THD[1] > 3*THD[0] && THD[0] < 0.001, "distortion");
Check(Abs(at_volts - 36/PI) < 0.1 && SNR_dB > 90, "noise and heat");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

With 470 pF it has a comfortable margin, distortion is tiny with the right bias, and the heat sink is set by the worst case, not by full power.

## Limits

- The capacitances are stand-ins: the margin of a real circuit must be **measured**, with a square wave and a capacitive load.
- Simulated distortion with identical, ideal transistors is far lower than real.

## Exercises

1. Loop gain at 20 kHz, if it falls 20 dB per decade and is 40 dB at 200 kHz... at 20 kHz?
2. Output noise if $R_s = 0$?
3. Why not compensate with a very large capacitor?

### Solutions

```ndsharp
Console.WriteLine($"1.  {40 + 20} dB");
Console.WriteLine($"2.  {23*1e6*Sqrt((4*k_*Tk*Rfb + 4*k_*Tk/gm)*20e3):F1} uV");
Console.WriteLine($"3.  less loop gain at high audio frequencies, and the VAS cannot charge it: slew rate {20e-3/470e-12/1e6:F1} V/us");
```

```text
1.  60 dB
2.  13.1 uV
3.  less loop gain at high audio frequencies, and the VAS cannot charge it: slew rate 42.6 V/us
```

## Summary

- Margin, distortion, noise, heat: the four checks before building.

**Next:** [chapter 17.3](../03-a-linear-regulator-is-a-control-loop/lesson.m.md).

**Further reading** (not consulted while writing this lesson). B. Cordell, *Designing Audio Power Amplifiers*, McGraw-Hill, 2011.
