# 14.10 Sound pressure level, adding sources and the A-weighting

**Question.** A sound level meter says 85 dB(A). What pressure is that, what do two machines of 80 dB make together, how loud is a 10 W loudspeaker at 4 m, why does a meter weight the bass down, and how long may somebody stay in a given level?

**You need:** [lesson 3.7](../../03-complex-numbers-and-alternating-current/07-decibels-and-logarithmic-scales/lesson.m.md) (decibels) and [lesson 14.1](../01-sound-as-a-signal/lesson.m.md) (sound as a signal). **You get:** the conversion between pressure and dB SPL, the sum of uncorrelated sources, the fall with distance, the level of a loudspeaker from its sensitivity, the A-weighting curve at the octave frequencies, and the allowed exposure time with a 3 dB exchange rate.

## The circuit

A sound field in free air from one or more sources; a microphone and a meter read the rms pressure.

| Symbol | Meaning | Value |
|---|---|---|
| $p_0$ | reference pressure | 20 µPa |
| sources | two machines | 80 dB and 80 dB, or 80 dB and 70 dB |
| loudspeaker | sensitivity | 88 dB at 1 W, 1 m |
| power | into the loudspeaker | 10 W |
| distance | listener | 4 m, free field |
| exposure | reference | 85 dB(A) for 8 h, exchange rate 3 dB |

The values are **chosen for the lesson**; the A-weighting is the standard formula.

## Equations

**Level:** $L_p = 20\log_{10}(p/p_0)$ dB SPL, with $p$ the rms pressure.

**Uncorrelated sources** add their *powers*:

$$L = 10\log_{10}\sum_i 10^{L_i/10} \tag{1}$$

two equal sources give +3 dB, a source 10 dB weaker adds only 0.4 dB.

**Distance:** a point source in free field loses 6 dB per doubling of the distance, $L(r) = L(1\,\mathrm m) - 20\log_{10} r$. **Loudspeaker:** $L = S + 10\log_{10}P - 20\log_{10}r$.

**A-weighting:** the ear is less sensitive at low and very high frequencies; the A curve imitates it at moderate levels:

$$R_A(f) = \frac{12194^2 f^4}{(f^2 + 20.6^2)\sqrt{(f^2 + 107.7^2)(f^2 + 737.9^2)}\,(f^2 + 12194^2)}, \quad A(f) = 20\log_{10}R_A + 2.00 \tag{2}$$

**Exposure:** each 3 dB more halves the allowed time, $t = 8\,\mathrm h/2^{(L - 85)/3}$.

## Compute

```ndsharp
double p0 = 20e-6;
Console.WriteLine("pressure (Pa)   level (dB SPL)");
foreach (var p in new[] { 20e-6, 2e-3, 0.02, 1, 20, 200 })
    Console.WriteLine($"{p,-13:0.######}   {20*Math.Log10(p/p0):0.0}");
Console.WriteLine();
Console.WriteLine($"80 dB + 80 dB = {10*Math.Log10(2e8):0.0} dB; 80 dB + 70 dB = {10*Math.Log10(1e8 + 1e7):0.0} dB; four of 80 dB = {10*Math.Log10(4e8):0.0} dB");
double Ls = 88 + 10*Math.Log10(10) - 20*Math.Log10(4);
Console.WriteLine($"loudspeaker 88 dB/W/m with 10 W at 4 m: {Ls:0.00} dB");
Console.WriteLine();
double Aw(double f)
{
    var ra = 12194.0*12194*Math.Pow(f, 4)/((f*f + 20.6*20.6)*Math.Sqrt((f*f + 107.7*107.7)*(f*f + 737.9*737.9))*(f*f + 12194.0*12194));
    return 20*Math.Log10(ra) + 2.00;
}
Console.WriteLine("f (Hz)   A-weighting (dB)");
foreach (var f in new[] { 31.5, 63, 125, 250, 500, 1000, 2000, 4000, 8000, 16000 })
    Console.WriteLine($"{f,-7:0.##}  {Aw(f):+0.0;-0.0}");
Console.WriteLine();
Console.WriteLine("level dB(A)   allowed time");
foreach (var L in new[] { 85.0, 88, 91, 94, 100, 110 })
{
    var t = 8/Math.Pow(2, (L - 85)/3);
    Console.WriteLine(t >= 1 ? $"{L,-12:0.##}  {t:0.0} h" : $"{L,-12:0.##}  {t*60:0.0} min");
}
var fv = Logspace(Math.Log10(20), Math.Log10(20000), 300);
NewFigure();
Semilogx(fv, fv.Map(Aw), "#2a78d6", 2, label: "A");
XLabel("frequency (Hz)"); YLabel("weight (dB)");
Title("A-weighting: the meter listens like an ear at moderate levels");
ShowFigure();
```

```text
pressure (Pa)   level (dB SPL)
0.00002         0.0
0.002           40.0
0.02            60.0
1               94.0
20              120.0
200             140.0

80 dB + 80 dB = 83.0 dB; 80 dB + 70 dB = 80.4 dB; four of 80 dB = 86.0 dB
loudspeaker 88 dB/W/m with 10 W at 4 m: 85.96 dB

f (Hz)   A-weighting (dB)
31.5     -39.5
63       -26.2
125      -16.2
250      -8.7
500      -3.2
1000     +0.0
2000     +1.2
4000     +1.0
8000     -1.1
16000    -6.7

level dB(A)   allowed time
85            8.0 h
88            4.0 h
91            2.0 h
94            1.0 h
100           15.0 min
110           1.5 min
```

![Figure 1](lesson.cs_images/cell-002-1.png)

20 µPa is 0 dB SPL, 0.02 Pa is 60 dB, 1 Pa is **94 dB** (the level of a microphone calibrator) and 20 Pa 120 dB. Two machines of 80 dB make **83.0 dB**, not 160; a machine of 70 dB next to one of 80 dB adds only 0.4 dB; four of 80 dB make 86.0 dB. A loudspeaker of 88 dB/W/m with 10 W is heard at **85.96 dB** at 4 m in free field. The A-weighting takes 39.5 dB off at 31.5 Hz, 16.2 dB at 125 Hz, 3.2 dB at 500 Hz, nothing at 1 kHz, adds 1.2 dB at 2 kHz and takes 6.7 dB at 16 kHz. With a 3 dB exchange rate, 85 dB(A) is allowed for 8 h, 94 dB(A) for 1 h, 100 dB(A) for **15 minutes** and 110 dB(A) for 1.5 minutes.

## Check

```ndsharp
Check(Abs(20*Math.Log10(1/p0) - 93.98) < 0.01, "one pascal");
Check(Abs(10*Math.Log10(2e8) - 83.01) < 0.01 && Abs(10*Math.Log10(1.1e8) - 80.41) < 0.01, "sum of sources");
Check(Abs(Ls - 85.96) < 0.005, "loudspeaker");
Check(Abs(Aw(125) + 16.19) < 0.02, "A at 125 Hz");
Check(Abs(Aw(1000)) < 0.01, "A at 1 kHz");
Check(Abs(8/Math.Pow(2, 5)*60 - 15) < 1e-9, "exposure");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The decibel of sound is a pressure ratio against 20 µPa, the threshold of hearing at 1 kHz, so the audible range from a whisper to pain fits in 0–130 dB. Levels do not add like numbers: uncorrelated sources add their powers, so doubling the sources adds 3 dB and a quieter source next to a loud one hardly counts — the way to quieten a room is to fix the loudest source. In free field the level falls 6 dB for each doubling of the distance, and a loudspeaker's sensitivity plus $10\log P$ gives its level at 1 m. A meter applies the A-weighting because the ear is deaf to low bass at moderate levels; a reading in dB(A) is therefore what a person perceives better than an unweighted one, and is the basis of the exposure rules, where every 3 dB halves the allowed time.

## Limits

- The free-field law ignores the room: indoors the reverberant field (lesson 14.9) stops the fall with distance beyond a few metres.
- Correlated sources (two loudspeakers playing the same signal) add their pressures, up to +6 dB at some points and cancellation at others.
- The A curve is meant for moderate levels; at high levels the ear is flatter (C-weighting), and loudness in sones or phons needs the equal-loudness contours.
- The exposure rule uses an exchange rate of 3 dB; some regulations use 5 dB, and impulsive noise has separate peak limits.
- The loudspeaker sensitivity is an on-axis value at 1 m; the level off axis and at low frequency differs.

## Exercises

1. What pressure is 74 dB SPL?
2. Three machines of 75, 78 and 72 dB run together: what is the level?
3. What power does the loudspeaker of the lesson need to give 94 dB at 4 m?

### Solutions

1. $20\,\mu\mathrm{Pa}\cdot10^{74/20} = 0.1$ Pa.
2. $10\log_{10}(10^{7.5} + 10^{7.8} + 10^{7.2}) = 80.4$ dB.
3. $10\log_{10}P = 94 - 88 + 12.04 = 18.04$, so $P = 64$ W.
