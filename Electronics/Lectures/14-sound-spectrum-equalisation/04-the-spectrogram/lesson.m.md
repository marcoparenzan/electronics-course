# 14.4 The spectrogram

**Question.** How can we see both when and at what frequency?

**You need:** [chapter 14.3](../03-reading-a-spectrum/lesson.m.md). **You get:** the short-time transform and its time-frequency trade.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 4000 Hz |
| signal | a rising tone, then a click | 2 s |
| windows | | 32 and 512 samples |

## Equations

Cut the signal into overlapping windowed frames and transform each:

$$X(m, k) = \sum_{n=0}^{L-1} x(n + mH)\, w(n)\, e^{-j2\pi kn/L} \tag{1}$$

A frame of length $L$ lasts $L/f_s$ and resolves $f_s/L$: the product is fixed,

$$\Delta t\,\Delta f \approx 1 \tag{2}$$

A **linear chirp** $x = \sin\big(2\pi (f_1t + \tfrac{\beta}{2} t^2)\big)$ has instantaneous frequency $f_1 + \beta t$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
fs = 4000;  t = (0:2*fs-1)/fs;
x = sin(2*pi*(200*t + 0.5*600*t.^2));
x(fs:fs+5) = 6;
sound(0.3*x/max(abs(x)), fs)
```

[Listen (WAV)](lesson.m_images/cell-005-1.wav)

```matlab
function [S, tm, fr] = stft(x, L, H, fs)
  w = hann(L)';  M = floor((numel(x) - L)/H) + 1;
  for m = 1:M
    X = fft(x((m-1)*H + (1:L)).*w);
    S(:, m) = 20*log10(abs(X(1:L/2+1))' + 1e-6);
  end
  tm = ((0:M-1)*H + L/2)/fs;  fr = (0:L/2)*fs/L;
end
figure('Position', [0 0 620 640]);  Ls = [32 512];
for m = 1:2
  [S, tm, fr] = stft(x, Ls(m), Ls(m)/4, fs);
  subplot(2,1,m); imagesc(tm, fr, max(S, -20)); axis xy; ylabel('Hz'); title(sprintf('window of %d samples', Ls(m)))
end
xlabel('time (s)')
```

![Figure 1](lesson.m_images/cell-006-1.png)

## Check

The ridge follows $f_1 + \beta t$; the short window locates the click in time, the long one the frequency.

```matlab
[S, tm, fr] = stft(x, 512, 128, fs);
k = find(tm > 0.5, 1);
[~, i] = max(S(:, k));
assert(abs(fr(i) - (200 + 600*tm(k))) < 2*fs/512, 'chirp')
[S2, tm2] = stft(x, 32, 8, fs);
broad = tm2(mean(S2, 1) > max(mean(S2, 1)) - 6);
assert(max(broad) - min(broad) < 0.02 && abs(mean(broad) - 1) < 0.02, 'click located')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

With a short-time transform, choosing the window according to what matters: short for events, long for pitch.

## Limits

- **No window wins**: that is (2).
- Other representations (wavelets) vary the window with frequency.

## Exercises

1. $\Delta f$ with 512 samples at 4000 Hz?
2. Duration of that frame?
3. Frequency of the chirp at 1.5 s?

### Solutions

```matlab
printf('1.  %.1f Hz\n', fs/512)
printf('2.  %.0f ms\n', 1e3*512/fs)
printf('3.  %d Hz\n', 200 + 600*1.5)
```

```text
1.  7.8 Hz
2.  128 ms
3.  1100 Hz
```

## Summary

- Frames, windows, FFT, picture.

**Next:** [chapter 14.5](../05-microphones-loudspeakers-crossovers/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
