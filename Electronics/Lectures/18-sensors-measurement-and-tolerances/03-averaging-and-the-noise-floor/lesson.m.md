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

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
function s = allan(x, m)
  nb = floor(numel(x)/m);
  y = mean(reshape(x(1:nb*m), m, nb), 1);
  s = sqrt(0.5*mean(diff(y).^2));
end
fs = 1000;  N = 65536;  sw = 1e-3;  sf = 50e-6;
randn('seed', 3);
white = sw*randn(1, N);
k = 0:N-1;  kk = min(k, N - k);
g = zeros(1, N);  g(2:N) = 1./sqrt(kk(2:N)*fs/N);
a = sf/sqrt(4*log(2)/fs);
flick = a*real(ifft(fft(randn(1, N)).*g));
printf('white: %.3f mV rms, flicker over %d s: %.3f mV rms\n', 1000*std(white), floor(N/fs), 1000*std(flick))
```

```text
white: 1.000 mV rms, flicker over 65 s: 0.142 mV rms
```

The flicker record has a larger rms than its floor $\sigma_f$ suggests, and wanders: it contains slow components that no average of a few seconds removes. Five seconds of both:

```matlab
t = (0:N-1)/fs;  show = t < 5;
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(t(show), 1000*white(show), 'Color', gray); hold on; plot(t(show), 1000*(white(show) + flick(show)), 'Color', blue)
ylabel('mV'); title('White noise alone (gray) and with flicker noise added (blue)')
subplot(2,1,2); plot(t(show), 1000*flick(show), 'Color', orange, 'LineWidth', 1.5)
xlabel('time (s)'); ylabel('mV'); title('The flicker part alone')
```

![Figure 1](lesson.m_images/cell-006-1.png)

### The curve of (4)

The Allan deviation of the sum, for $m = 1, 2, 4, \dots, 2048$, against (4) and against the line $\sigma_w/\sqrt m$ that white noise alone would follow.

```matlab
x = white + flick;
ms = 2.^(0:11);
meas = zeros(size(ms));
for j = 1:numel(ms), meas(j) = allan(x, ms(j)); end
theory = sqrt(sw^2./ms + sf^2);
for j = [1 3 5 7 9 11]
  printf('m = %5d: measured %7.1f uV, formula (4) %7.1f uV, white alone %7.1f uV\n', ms(j), 1e6*meas(j), 1e6*theory(j), 1e6*sw/sqrt(ms(j)))
end
figure
loglog(ms, 1e6*sw./sqrt(ms), '--', 'Color', gray, 'LineWidth', 1.5); hold on
loglog(ms, 1e6*theory, 'Color', orange, 'LineWidth', 2)
loglog(ms, 1e6*meas, 'o', 'Color', blue)
xlabel('readings averaged m'); ylabel('Allan deviation (uV)'); title('Averaging helps until the flicker floor'); legend('white alone', 'formula (4)', 'measured')
```

```text
m =     1: measured  1002.1 uV, formula (4)  1001.2 uV, white alone  1000.0 uV
m =     4: measured   508.9 uV, formula (4)   502.5 uV, white alone   500.0 uV
m =    16: measured   253.4 uV, formula (4)   255.0 uV, white alone   250.0 uV
m =    64: measured   131.9 uV, formula (4)   134.6 uV, white alone   125.0 uV
m =   256: measured    77.3 uV, formula (4)    80.0 uV, white alone    62.5 uV
m =  1024: measured    57.3 uV, formula (4)    59.0 uV, white alone    31.2 uV
```

![Figure 2](lesson.m_images/cell-008-1.png)

Up to about 100 readings the points lie on the white line: each doubling of the average gains $\sqrt2$. Then the curve bends and flattens near 50 µV: 20 times more readings gain almost nothing, because the error is now the slow wandering of the flicker noise, which the average follows instead of removing. Averaging is a cure for white noise only; the cure for the rest is to **measure the drift** (a reference reading, a chopper) rather than to average it.

### Dither: reading less than one step

A constant 1 531.37 steps of the converter, i.e. $V = 1.2341$ V (the fraction 0.37 is the part below the last code). The converter rounds to a whole number of steps. We average 4 000 readings, first with almost no noise and then with noise of one step rms added to the input.

```matlab
Delta = 3.3/4096;
V0 = 1531.37*Delta;
n = 4000;
randn('seed', 5);
q = @(v) round(v/Delta)*Delta;
clean = mean(q(V0 + 1e-6*randn(1, n)));
dith = mean(q(V0 + Delta*randn(1, n)));
printf('true %.4f mV, clean average %.4f mV (error %.3f steps), dithered average %.4f mV (error %.3f steps)\n', 1000*V0, 1000*clean, (clean - V0)/Delta, 1000*dith, (dith - V0)/Delta)
```

```text
true 1233.7698 mV, clean average 1233.4717 mV (error -0.370 steps), dithered average 1233.7776 mV (error 0.010 steps)
```

The clean average is stuck on the code 1 531: its error is the 0.37 step that the converter threw away, however many readings are taken. With noise the average moves to the true value, with an error of about $\Delta/\sqrt{4000} \approx 0.016$ step. The noise that was a nuisance is what makes the sub-step reading possible, at the price of needing many readings.

## Check

```matlab
assert(abs(std(white)/sw - 1) < 0.02, 'white level')
assert(abs(meas(1)/theory(1) - 1) < 0.05, 'm = 1')
assert(meas(1)/meas(5) > 3.5 && meas(1)/meas(5) < 4.4, 'averaging 16 readings gains 4')
assert(meas(12)/meas(9) > 0.5, 'the floor: 8 times more readings, no gain')
assert(abs(meas(12)/sf - 1) < 0.5, 'the floor is near sigma_f')
assert(abs((clean - V0)/Delta + 0.37) < 0.02, 'clean average is stuck at the code')
assert(abs((dith - V0)/Delta) < 0.1, 'dither resolves below one step')
disp('all checks passed')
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
