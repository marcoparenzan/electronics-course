# 18.3 Averaging and the noise floor

**Question.** A reading is noisy, so I average. How many readings are worth taking, and can I read a signal smaller than one step of the converter?

**You need:** [chapter 7.8](../../07-one-transistor-amplifiers/08-noise/lesson.m.md), [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md) and [chapter 12.7](../../12-digital-electronics/07-analogue-to-digital/lesson.m.md). **You get:** why averaging white noise gains $\sqrt N$ and averaging flicker noise gains nothing, the two-sample (Allan) deviation as the tool that shows the best averaging time, and dither: the noise that lets an average resolve less than one converter step.

## The setting

A sensor of chapter 18.1 or 18.2 is read at $f_s = 1$ kHz. The reading has two kinds of noise: **white** noise, flat in frequency, and **flicker** noise, whose density falls as $1/f$ and which is larger the longer one looks.

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | sampling rate | 1 kHz |
| $\sigma_w$ | white noise per reading | 1 mV rms |
| $\sigma_f$ | floor of the flicker noise (see (3)) | 50 µV |
| $m$ | readings in one average | 1 to 2048 |
| $N$ | readings in the record | 65 536 |
| $\Delta$ | step of the converter | 0.806 mV (12 bits, 3.3 V) |

Both noise levels are **chosen for the lesson**; no sensor was measured.

## Equations

The mean of $m$ independent readings with rms noise $\sigma_w$ has

$$\sigma_{mean} = \frac{\sigma_w}{\sqrt m} \tag{1}$$

The tool that works for any noise is the **two-sample deviation** of Allan: cut the record into blocks of $m$ readings, take the mean $\bar y_k$ of each block, and

$$\sigma_A^2(m) = \tfrac12\,\big\langle(\bar y_{k+1} - \bar y_k)^2\big\rangle \tag{2}$$

For white noise it equals (1) squared. For flicker noise, whose one-sided density is $K/f$, it does not depend on $m$:

$$\sigma_A^2 = 2\ln 2\;K \;\equiv\; \sigma_f^2 \tag{3}$$

The two add as variances, so the curve of $\sigma_A$ against $m$ falls like $m^{-1/2}$ and then flattens at the **floor** $\sigma_f$:

$$\sigma_A(m) = \sqrt{\frac{\sigma_w^2}{m} + \sigma_f^2} \tag{4}$$

Averaging longer than the crossing, $m^* = (\sigma_w/\sigma_f)^2$, is wasted; with the values above $m^* = 400$ readings, 0.4 s.

A converter rounds to a multiple of $\Delta$. If the input is **constant** and the noise is much smaller than $\Delta$, every reading is the same rounded number, the average is that number, and its error does not decrease. If a noise of about one step rms is added (*dither*), the readings vary between neighbouring codes in a proportion that depends on where the input sits between them, and the average of $N$ readings comes within $\sigma/\sqrt N$ of the true value.

## Compute

The Allan deviation (2), and the two noises. The flicker noise is made in the frequency domain: a white record is multiplied, bin by bin, by $1/\sqrt f$ (the density then falls as $1/f$) and transformed back; its scale is set so that (3) gives $\sigma_f$.

```ndsharp
double Allan(double[] x, int m)
{
    int nb = x.Length/m;
    var y = new double[nb];
    for (int b = 0; b < nb; b++) { double s = 0; for (int i = 0; i < m; i++) s += x[b*m + i]; y[b] = s/m; }
    double acc = 0;
    for (int b = 1; b < nb; b++) acc += (y[b] - y[b - 1])*(y[b] - y[b - 1]);
    return Sqrt(0.5*acc/(nb - 1));
}
int fs = 1000, N = 65536;
double sw = 1e-3, sf = 50e-6;
Seed(3);
var white = Randn(N).Map(v => sw*v);
var gain = new Complex[N];
for (int k = 1; k < N; k++) gain[k] = 1/Sqrt(Math.Min(k, N - k)*(double)fs/N);
double a = sf/Sqrt(4*Log(2)/fs);
var W = Spectrum(Randn(N));
var flick = Real(InverseSpectrum(W.Map(gain, (p, q) => p*q))).Map(v => a*v);
Console.WriteLine($"white: {1000*Std(white):F3} mV rms, flicker over {N/fs} s: {1000*Std(flick):F3} mV rms");
```

```text
white: 0.999 mV rms, flicker over 65 s: 0.143 mV rms
```

The flicker record has a larger rms than its floor $\sigma_f$ suggests, and wanders: it contains slow components that no average of a few seconds removes. Five seconds of both:

```ndsharp
var t = Arange(N).Map(i => i/fs);
int shown = 5*fs;
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(t[..shown], white[..shown].Map(v => 1000*v), "#8c8c8c"); Plot(t[..shown], Arange(shown).Map(i => 1000*(white[(int)i] + flick[(int)i])), Blue);
YLabel("mV"); Title("White noise alone (gray) and with flicker noise added (blue)");
Subplot(2, 1, 2); Plot(t[..shown], flick[..shown].Map(v => 1000*v), Orange, 1.5);
XLabel("time (s)"); YLabel("mV"); Title("The flicker part alone");
ShowFigure();
```

![Figure 1](lesson.cs_images/cell-006-1.png)

### The curve of (4)

The Allan deviation of the sum, for $m = 1, 2, 4, \dots, 2048$, against (4) and against the line $\sigma_w/\sqrt m$ that white noise alone would follow.

```ndsharp
var xs = Arange(N).Map(i => white[(int)i] + flick[(int)i]);
var ms = Arange(12).Map(j => Math.Pow(2, j));
var meas = ms.Map(m => Allan(xs, (int)m));
var theory = ms.Map(m => Sqrt(sw*sw/m + sf*sf));
foreach (int j in new[] { 0, 2, 4, 6, 8, 10 })
    Console.WriteLine($"m = {ms[j],5:F0}: measured {1e6*meas[j],7:F1} uV, formula (4) {1e6*theory[j],7:F1} uV, white alone {1e6*sw/Sqrt(ms[j]),7:F1} uV");
NewFigure();
Loglog(ms, ms.Map(m => 1e6*sw/Sqrt(m)), "#8c8c8c", 1.5, "--", label: "white alone");
Loglog(ms, theory.Map(v => 1e6*v), Orange, 2, label: "formula (4)");
Loglog(ms, meas.Map(v => 1e6*v), Blue, 2, "o", label: "measured");
XLabel("readings averaged m"); YLabel("Allan deviation (uV)"); Title("Averaging helps until the flicker floor"); Legend();
ShowFigure();
```

```text
m =     1: measured   997.4 uV, formula (4)  1001.2 uV, white alone  1000.0 uV
m =     4: measured   505.2 uV, formula (4)   502.5 uV, white alone   500.0 uV
m =    16: measured   250.6 uV, formula (4)   255.0 uV, white alone   250.0 uV
m =    64: measured   138.0 uV, formula (4)   134.6 uV, white alone   125.0 uV
m =   256: measured    79.3 uV, formula (4)    80.0 uV, white alone    62.5 uV
m =  1024: measured    61.1 uV, formula (4)    59.0 uV, white alone    31.2 uV
```

![Figure 2](lesson.cs_images/cell-008-1.png)

Up to about 100 readings the points lie on the white line: each doubling of the average gains $\sqrt2$. Then the curve bends and flattens near 50 µV: 20 times more readings gain almost nothing, because the error is now the slow wandering of the flicker noise, which the average follows instead of removing. Averaging is a cure for white noise only; the cure for the rest is to **measure the drift** (a reference reading, a chopper) rather than to average it.

### Dither: reading less than one step

A constant 1 531.37 steps of the converter, i.e. $V = 1.2341$ V (the fraction 0.37 is the part below the last code). The converter rounds to a whole number of steps. We average 4 000 readings, first with almost no noise and then with noise of one step rms added to the input.

```ndsharp
double Delta = 3.3/4096;
double V0 = 1531.37*Delta;
int n = 4000;
Seed(5);
double Q(double v) => Math.Round(v/Delta)*Delta;
double clean = Randn(n).Map(r => Q(V0 + 1e-6*r)).Average();
double dith = Randn(n).Map(r => Q(V0 + Delta*r)).Average();
Console.WriteLine($"true {1000*V0:F4} mV, clean average {1000*clean:F4} mV (error {(clean - V0)/Delta:F3} steps), dithered average {1000*dith:F4} mV (error {(dith - V0)/Delta:F3} steps)");
```

```text
true 1233.7698 mV, clean average 1233.4717 mV (error -0.370 steps), dithered average 1233.7865 mV (error 0.021 steps)
```

The clean average is stuck on the code 1 531: its error is the 0.37 step that the converter threw away, however many readings are taken. With noise the average moves to the true value, with an error of about $\Delta/\sqrt{4000} \approx 0.016$ step. The noise that was a nuisance is what makes the sub-step reading possible, at the price of needing many readings.

## Check

```ndsharp
Check(Abs(Std(white)/sw - 1) < 0.02, "white level");
Check(Abs(meas[0]/theory[0] - 1) < 0.05, "m = 1");
Check(meas[0]/meas[4] > 3.5 && meas[0]/meas[4] < 4.4, "averaging 16 readings gains 4");
Check(meas[11]/meas[8] > 0.5, "the floor: 8 times more readings, no gain");
Check(Abs(meas[11]/sf - 1) < 0.5, "the floor is near sigma_f");
Check(Abs((clean - V0)/Delta + 0.37) < 0.02, "clean average is stuck at the code");
Check(Abs((dith - V0)/Delta) < 0.1, "dither resolves below one step");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Averaging $m$ readings gains $\sqrt m$ only while white noise dominates: here up to $m^* = (\sigma_w/\sigma_f)^2 = 400$ readings, 0.4 s, where the Allan deviation reaches its floor near 50 µV; beyond that the flicker noise (and drift) sets the limit and the remedy is to measure it, not to average it. A reading smaller than one converter step is possible only if there is noise of about one step on the input: dither turns the rounding error into a random one that the average removes.

## Limits

- **The two noises are made up.** A real sensor has its own white and flicker levels; the method (the Allan curve) is what carries over, not the numbers.
- The flicker noise is built from an FFT of a record of 65 536 readings: it contains no frequency below 1/65 s, so the floor cannot be measured for averaging times near the length of the record. That is why $m$ stops at 2048.
- The Allan estimate from few blocks is uncertain; at $m = 2048$ there are 32 blocks, and its error is tens of percent.
- Drift (a random walk) would make the curve **rise** at large $m$; it is not included.
- MatSharp draws different random numbers from PySharp and C#, so its printed figures differ in the last digits; the checks have tolerances for that.
- The converter is ideal: uniform steps, no differential nonlinearity.

## Exercises

1. How many readings does it take to bring the white part of the error below 10 µV? Is that useful with the floor above?
2. With $\sigma_w = 0.2$ mV, where is the crossing $m^*$?
3. The dithered average has an error that falls as $1/\sqrt N$. How many readings give 0.005 steps?

### Solutions

1. From (1): $m = (\sigma_w/10\,\mu\text{V})^2 = 10\,000$ readings, ten seconds; not useful, since the floor of 50 µV remains.
2. $m^* = (0.2\ \text{mV}/50\ \mu\text{V})^2 = 16$ readings: with less white noise, averaging stops helping very early.
3. The error is about $\Delta\cdot(\text{noise in steps})/\sqrt N$: for one step rms, $N = (1/0.005)^2 = 40\,000$ readings.
