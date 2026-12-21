# 14.1 Sound as a signal

**Question.** Why do a flute and a violin playing the same note sound different?

**You need:** [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md). **You get:** pressure, level, pitch and timbre; tones built from harmonics, plotted and played.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | sampling frequency | 8000 Hz |
| $f_0$ | fundamental | 220 Hz |
| $p_{ref}$ | reference pressure | 20 µPa |

## Equations

Sound is a small oscillation of air pressure. Its **level** is logarithmic:

$$L = 20\log_{10}\frac{p_{rms}}{20\,\mu\text{Pa}}\ \text{dB SPL} \tag{1}$$

**Pitch** follows the fundamental frequency, on a logarithmic scale too: an octave is a factor 2, a semitone $2^{1/12}$. **Timbre** is mostly the recipe of harmonics:

$$x(t) = \sum_{k} a_k \sin(2\pi k f_0 t + \varphi_k) \tag{2}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
int fs = 8000, f0 = 220;
var t = Arange(fs).Map(k => k/fs);
var pure = t.Map(x => Sin(2*PI*f0*x));
var odd = Zeros(fs);
var full = Zeros(fs);
for (int k = 1; k < 12; k++)
    for (int m = 0; m < fs; m++)
    {
        var term = Sin(2*PI*k*f0*t[m])/k;
        if (k % 2 == 1) odd[m] += term;
        full[m] += (k % 2 == 1 ? 1 : -1)*term;
    }
var oddPeak = Abs(odd).Max();
var fullPeak = Abs(full).Max();
odd = odd.Map(v => v/oddPeak);
full = full.Map(v => v/fullPeak);
```

```ndsharp
var ms = t[..100].Map(x => 1e3*x);
NewFigure(6.2, 5.6);
Subplot(3, 1, 1); Plot(ms, pure[..100], Blue, 2); Title("Same pitch, three timbres"); YLabel("pure");
Subplot(3, 1, 2); Plot(ms, odd[..100], Orange, 2); YLabel("odd");
Subplot(3, 1, 3); Plot(ms, full[..100], "#8c8c8c", 2); YLabel("all"); XLabel("time (ms)");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

### Listen

One second each: the pure tone, the odd harmonics, all harmonics.

```ndsharp
Sound(pure.Map(v => 0.5*v), fs, normalize: false);
Sound(odd.Map(v => 0.5*v), fs, normalize: false);
Sound(full.Map(v => 0.5*v), fs, normalize: false);
```

[Listen (WAV)](lesson.cs_images/cell-008-1.wav)

[Listen (WAV)](lesson.cs_images/cell-008-2.wav)

[Listen (WAV)](lesson.cs_images/cell-008-3.wav)

```ndsharp
var A = Abs(Spectrum(odd)).Map(v => v*2/fs);
var harmonics = Enumerable.Range(1, 6).Select(k => A[f0*k]).ToArray();
Console.WriteLine($"harmonics = {Show(harmonics)}");

double L(double prms) => 20*Log10(prms/20e-6);

var levels = new[] { L(20e-6), L(0.02), L(1) };
Console.WriteLine($"levels = {Show(levels)}");
```

```text
harmonics = [1.0782 0.0000 0.3594 0.0000 0.2156 0.0000]
levels = [0.0000 60.0000 93.9794]
```

## Check

The spectrum of the second tone holds only odd harmonics, falling as $1/k$.

```ndsharp
Check(Max(harmonics[1], Max(harmonics[3], harmonics[5])) < 1e-9, "no even harmonics");
Check(Abs(harmonics[2]/harmonics[0] - 1.0/3) < 1e-9 && Abs(harmonics[4]/harmonics[0] - 1.0/5) < 1e-9, "1/k");
Check(Abs(levels[2] - 93.98) < 0.01, "(1)");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Because their harmonics differ in strength (and in how they start and stop, which this steady tone does not show).

## Limits

- **Loudness is not level**: the ear is less sensitive at low and very high frequencies.
- Phases change the waveform but are hardly audible here.

## Exercises

1. Level of 2 Pa rms?
2. Frequency one octave and a fifth above 220 Hz (equal temperament)?
3. Why stop at the 11th harmonic here?

### Solutions

```ndsharp
Console.WriteLine($"1.  {L(2):F0} dB");
Console.WriteLine($"2.  {220*Pow(2, 19.0/12):F1} Hz");
Console.WriteLine($"3.  harmonics must stay below fs/2: {11*f0} Hz is inside");
```

```text
1.  100 dB
2.  659.3 Hz
3.  harmonics must stay below fs/2: 2420 Hz is inside
```

## Summary

- dB SPL, octaves, harmonics.

**Next:** [chapter 14.2](../02-from-fourier-to-the-fft/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
