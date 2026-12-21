# 14.3 Reading a spectrum

**Question.** A pure tone shows a whole mountain in the spectrum. Why?

**You need:** [chapter 14.2](../02-from-fourier-to-the-fft/lesson.m.md). **You get:** leakage, windows, resolution and zero-padding.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 1000 Hz |
| $N$ | record length | 200 samples |
| tones | | 102.5 Hz and, later, 100 and 106 Hz |

## Equations

The DFT sees a record of length $T = N/f_s$, repeated for ever. Its lines are spaced $1/T$. A tone that does not complete a whole number of cycles **leaks** into all of them.

Multiplying by a **window** that goes smoothly to zero lowers the leakage, at the price of a wider peak:

$$w_{Hann}(n) = \tfrac12 - \tfrac12\cos\frac{2\pi n}{N-1} \tag{1}$$

Two tones are separated only if $\Delta f$ exceeds about $1/T$ (rectangular) or $2/T$ (Hann). **Zero-padding** draws the same transform at more points: it adds no information.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
fs = 1000;  N = 200;  n = (0:N-1)';  x = sin(2*pi*102.5*n/fs);
M = 8192;  f = (0:M/2-1)*fs/M;
function S = spec(x, w, M)
  X = abs(fft([x.*w; zeros(M - numel(x), 1)]));
  S = 20*log10(X(1:M/2)/max(X) + 1e-9);
end
Sr = spec(x, ones(N, 1), M);  Sh = spec(x, hann(N), M);  Sb = spec(x, blackman(N), M);
```

```matlab
figure; plot(f, Sr, 'Color', gray); hold on; plot(f, Sh, 'Color', blue, 'LineWidth', 2); plot(f, Sb, 'Color', orange, 'LineWidth', 2)
xlim([50 160]); ylim([-100 5]); xlabel('frequency (Hz)'); ylabel('dB'); title('One tone, three windows'); legend('rectangular', 'Hann', 'Blackman')
far = f > 140;
sidelobes = [max(Sr(far)) max(Sh(far)) max(Sb(far))]
```

```text
sidelobes =

  -28.6384  -62.2381  -70.5448
```

![Figure 1](lesson.m_images/cell-006-1.png)

### Two close tones

```matlab
figure('Position', [0 0 620 520]);  lengths = [100 500];
for m = 1:2
  L = lengths(m);  n = (0:L-1)';  y = sin(2*pi*100*n/fs) + sin(2*pi*106*n/fs);
  S = spec(y, ones(L, 1), M);
  subplot(2,1,m); plot(f, S, 'Color', blue, 'LineWidth', 1.5); xlim([80 130]); ylim([-30 2]); ylabel(sprintf('%d samples', L))
  dip(m) = min(S(f > 101.5 & f < 104.5));
end
xlabel('frequency (Hz)')
dip
```

```text
dip =

   -0.1482  -60.0207
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

Windows lower the far leakage by tens of decibels; 100 samples cannot separate tones 6 Hz apart, 500 can.

```matlab
printf('side %.2f %.2f %.2f dip %.2f %.2f\n', sidelobes, dip)
assert(sidelobes(1) > -35 && sidelobes(2) < -60 && sidelobes(3) < sidelobes(1) - 30, 'windows')
assert(dip(1) > -3 && dip(2) < -10, 'resolution')
disp('all checks passed')
```

```text
side -28.64 -62.24 -70.54 dip -0.15 -60.02
all checks passed
```

### Answer

Because the record is cut: the transform is that of the tone multiplied by a rectangle. A smoother cut gives a narrower base.

## Limits

- **Amplitude** read from a peak is low if the tone falls between lines; zero-padding or a flat-top window helps.

## Exercises

1. Line spacing of our 200 samples?
2. Record needed to separate 1 Hz with a Hann window?
3. Does zero-padding to 8192 improve resolution?

### Solutions

```matlab
printf('1.  %.0f Hz\n', fs/N)
printf('2.  about %d s\n', 2)
printf('3.  no: it only draws the same curve more finely\n')
```

```text
1.  5 Hz
2.  about 2 s
3.  no: it only draws the same curve more finely
```

## Summary

- Resolution comes from duration; windows control leakage.

**Next:** [chapter 14.4](../04-the-spectrogram/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
