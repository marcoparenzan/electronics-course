# 30.5 Impedance matching, constant-voltage lines and audible devices

**Question.** An amplifier is not matched to its loudspeaker: why is the output resistance made as low as possible, and what does the damping factor say? How does a 70 V line connect many speakers over a long cable with little loss, and how is the transformer of each speaker chosen? How does the sound pressure change with the power and the distance, and what current does a piezo buzzer draw?

**You need:** [chapter 30.4](../04-audio-mixers/lesson.m.md) (audio mixers) and [chapter 14.5](../../14-sound-spectrum-equalisation/05-microphones-loudspeakers-crossovers/lesson.m.md) (microphones, loudspeakers and crossovers). **You get:** the power and the efficiency of an amplifier into 4, 8 and 16 Ω, the damping factor, the loss of a cable with and without a 70 V line, the taps and turns ratio of a line speaker, the sound level against power and distance, and the current of a piezo buzzer.

## The circuit

An amplifier (a voltage source with a small output resistance $R_o$), a cable of resistance $R_c$ and a load, directly or through a line transformer.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{oc}$, $R_o$ | amplifier open-circuit (rms) and output resistance | 20 V, 0.1 Ω |
| $R_c$ | cable, go and return | 0.5 Ω |
| line | constant voltage | 70 V rms, amplifier 100 W |
| sensitivity | speaker at 1 W, 1 m | 88 dB |
| $C_p$, $f_0$ | piezo buzzer | 20 nF, 2.7 kHz |

The values are **chosen for the lesson**; the data sheet of the speaker, of the amplifier and of the buzzer give the real ones.

## Equations

**Bridging.** With a load $Z$ on a source $R_o$ the power and the efficiency are

$$P = V_{oc}^2\frac{Z}{(R_o + Z)^2},\qquad \eta = \frac{Z}{R_o + Z},\qquad \mathrm{DF} = \frac{Z}{R_o} \tag{1}$$

A matched load ($Z = R_o$) would give half the efficiency; the audio is **voltage-bridged**, with $R_o \ll Z$, so that the amplifier controls the speaker, and the damping factor says by how much it damps the resonance.

**Constant-voltage line.** A speaker of power $P_t$ on a line of $V_L$ looks like $Z = V_L^2/P_t$; the transformer of a speaker of $R_s$ has the turns ratio $n = \sqrt{Z/R_s}$, and the line current is $I = P/V_L$, with the cable loss $I^2R_c$.

**Sound level.** In free field

$$\mathrm{SPL} = S + 10\log_{10}P - 20\log_{10}d \tag{2}$$

with $S$ the sensitivity at 1 W, 1 m, $P$ in watts and $d$ in metres: +3 dB for twice the power, −6 dB for twice the distance.

**Piezo.** The buzzer is a capacitor $C_p$ with a resonance, so the rms current of the fundamental is $I \approx 2\pi f C_p V_{rms}$.

## Compute

```ndsharp
double voc = 20, ro = 0.1, rc = 0.5;
Console.WriteLine("load (ohm)   P (W)   efficiency (%)   damping factor");
foreach (var z in new[] { 4.0, 8, 16 })
    Console.WriteLine($"{z,10:0}   {voc*voc*z/Math.Pow(ro + z, 2),5:0.0}   {100*z/(ro + z),13:0.0}   {z/ro,14:0}");
Console.WriteLine($"matched load 0.1 ohm: efficiency {100*ro/(ro + ro):0} %");

double p = 100, zs = 8;
double vd = Math.Sqrt(p*zs), idr = vd/zs, il = p/70;
Console.WriteLine($"direct, 8 ohm: {vd:0.0} V, {idr:0.00} A, cable loss {idr*idr*rc:0.00} W ({100*idr*idr*rc/p:0.0} %)");
Console.WriteLine($"70 V line: {il:0.00} A, cable loss {il*il*rc:0.00} W ({100*il*il*rc/p:0.0} %)");
Console.WriteLine();
Console.WriteLine("tap (W)   line impedance (ohm)   turns ratio to 8 ohm   speaker V   speakers on 100 W");
foreach (var pt in new[] { 5.0, 10, 20 })
{
    var z = 70.0*70/pt; var n = Math.Sqrt(z/8);
    Console.WriteLine($"{pt,8:0}   {z,20:0}   {n,20:0.00}   {70/n,9:0.00}   {(int)Math.Floor(100/pt),17}");
}

double s = 88, pw = 10;
Console.WriteLine();
foreach (var d in new[] { 1.0, 2, 4, 8 })
    Console.WriteLine($"{d,2:0} m: {s + 10*Math.Log10(pw) - 20*Math.Log10(d):0.0} dB at {pw:0} W, {s - 20*Math.Log10(d):0.0} dB at 1 W");
double preq = Math.Pow(10, (85 - s + 20*Math.Log10(5))/10);
Console.WriteLine($"85 dB at 5 m needs {preq:0.0} W; two speakers add {10*Math.Log10(2):0.0} dB");
double vrms = 5*4/Math.PI/Math.Sqrt(2);
Console.WriteLine($"piezo, 5 V square: fundamental {vrms:0.00} V rms, current {2*Math.PI*2700*20e-9*vrms*1e3:0.00} mA rms; bridge drive +{20*Math.Log10(2):0} dB");
var dd = Logspace(0, 1, 40);
NewFigure();
Semilogx(dd, dd.Map(d => s + 10*Math.Log10(10) - 20*Math.Log10(d)), "#2a78d6", 2, label: "10 W");
Semilogx(dd, dd.Map(d => s + 10*Math.Log10(1) - 20*Math.Log10(d)), "#eb6834", 2, label: "1 W");
XLabel("distance (m)"); YLabel("sound level (dB)");
Title("Sound level of a speaker: 10 W and 1 W");
ShowFigure();
```

```text
load (ohm)   P (W)   efficiency (%)   damping factor
         4    95.2            97.6               40
         8    48.8            98.8               80
        16    24.7            99.4              160
matched load 0.1 ohm: efficiency 50 %
direct, 8 ohm: 28.3 V, 3.54 A, cable loss 6.25 W (6.3 %)
70 V line: 1.43 A, cable loss 1.02 W (1.0 %)

tap (W)   line impedance (ohm)   turns ratio to 8 ohm   speaker V   speakers on 100 W
       5                    980                  11.07        6.32                  20
      10                    490                   7.83        8.94                  10
      20                    245                   5.53       12.65                   5

 1 m: 98.0 dB at 10 W, 88.0 dB at 1 W
 2 m: 92.0 dB at 10 W, 82.0 dB at 1 W
 4 m: 86.0 dB at 10 W, 76.0 dB at 1 W
 8 m: 79.9 dB at 10 W, 69.9 dB at 1 W
85 dB at 5 m needs 12.5 W; two speakers add 3.0 dB
piezo, 5 V square: fundamental 4.50 V rms, current 1.53 mA rms; bridge drive +6 dB
```

![Figure 1](lesson.cs_images/cell-002-1.png)

With $R_o$ = 0.1 Ω the amplifier gives 95.2, 48.8 and 24.7 W into 4, 8 and 16 Ω with an efficiency of 97.6, **98.8** and 99.4 % and a damping factor of 40, 80 and 160; a matched load would give 50 %. A power of 100 W into 8 Ω needs 28.3 V and 3.54 A and loses **6.25 W** (6.3 %) in a cable of 0.5 Ω; on the 70 V line the current is 1.43 A and the loss **1.02 W** (1.0 %). A tap of 5, 10 and 20 W is 980, 490 and 245 Ω on the line, with a transformer of 11.07, **7.83** and 5.53 to 1 for an 8 Ω speaker (6.32, 8.94 and 12.65 V on it), and the amplifier holds 20, 10 and 5 of them. The speaker of 88 dB gives 98.0 dB at 1 m with 10 W, 86.0 dB at 4 m and 79.9 dB at 8 m; 85 dB at 5 m takes **12.5 W**, and a second speaker adds 3.0 dB. The buzzer of 20 nF driven at 5 V (square) draws **1.53 mA** rms.

## Check

```ndsharp
Check(Abs(voc*voc*8/Math.Pow(ro + 8, 2) - 48.8) < 0.05 && Abs(100*8/(ro + 8) - 98.8) < 0.05 && Abs(8/ro - 80) < 1e-9 && Abs(100*ro/(ro + ro) - 50) < 1e-9, "amplifier");
Check(Abs(idr*idr*rc - 6.25) < 0.01 && Abs(il*il*rc - 1.02) < 0.01 && Abs(Math.Sqrt(70.0*70/10/8) - 7.83) < 0.005, "line");
Check(Abs(s + 10*Math.Log10(10) - 98) < 1e-9 && Abs(s + 10 - 20*Math.Log10(8) - 79.9) < 0.05 && Abs(preq - 12.5) < 0.05 && Abs(10*Math.Log10(2) - 3.01) < 0.01, "sound level");
Check(Abs(2*Math.PI*2700*20e-9*vrms*1e3 - 1.53) < 0.01, "piezo");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Audio is not matched: a source resistance of 0.1 Ω into 8 Ω gives 98.8 % of the power to the load and a damping factor of 80, where a matched load would waste half of it and leave the speaker without control. A long cable at low impedance loses power (6 % of 100 W), and the **constant-voltage line** cures it by raising the voltage: at 70 V the current is 2.5 times smaller and the loss 6 times smaller; each speaker has a transformer with taps for its power, and the powers add up to the rating of the amplifier. The loudness follows equation (2): 6 dB less for twice the distance, 3 dB more for twice the power, so 10 dB needs ten times the power, and a quiet buzzer is raised by a bridge drive (6 dB for twice the voltage), by the resonance of its housing and not by a larger current: it is a capacitor.

## Limits

- The loudspeaker is a resistor of 8 Ω; the real impedance varies with the frequency from a resonance peak to the inductance of the voice coil, and the damping factor is a function of the frequency.
- The free-field law has no room: indoors the reverberation limits the fall with distance, and a speaker has a directivity.
- The sensitivity is taken at one frequency; the power handling and the distortion at large power (thermal and mechanical limits) are not in it.
- The line transformer has an insertion loss (0.5 to 1 dB) and a low-frequency limit that make small speakers on a 70 V line less hi-fi.
- A real piezo buzzer is a resonator with a series resistance, and the current at the resonance is larger than the capacitive one; the drive frequency must match $f_0$ to the percent.

## Exercises

1. What is the efficiency and the damping factor of an amplifier of 0.05 Ω into 4 Ω?
2. What is the impedance of a 3 W tap on 100 V?
3. How many dB more does a speaker of 91 dB/W/m give at 3 m with 4 W than the speaker of the lesson with 1 W?

### Solutions

1. $\eta = 4/4.05 = 98.8$ % and $\mathrm{DF} = 80$.
2. $100^2/3 = 3\,333$ Ω.
3. The first: $91 + 6.02 - 9.54 = 87.5$ dB; the second: $88 - 9.54 = 78.5$ dB; the difference is 9.0 dB.
