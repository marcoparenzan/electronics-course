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

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
fs = 8000;  f0 = 220;  t = (0:fs-1)/fs;
pure = sin(2*pi*f0*t);
odd = 0;  full_ = 0;
for k = 1:11
  if mod(k, 2) == 1, odd = odd + sin(2*pi*k*f0*t)/k; end
  full_ = full_ + (-1)^(k+1)*sin(2*pi*k*f0*t)/k;
end
odd = odd/max(abs(odd));  full_ = full_/max(abs(full_));
```

```matlab
figure('Position', [0 0 620 560]);  n = 1:100;
subplot(3,1,1); plot(1e3*t(n), pure(n), 'Color', blue, 'LineWidth', 2); title('Same pitch, three timbres'); ylabel('pure')
subplot(3,1,2); plot(1e3*t(n), odd(n), 'Color', orange, 'LineWidth', 2); ylabel('odd')
subplot(3,1,3); plot(1e3*t(n), full_(n), 'Color', gray, 'LineWidth', 2); ylabel('all'); xlabel('time (ms)')
```

![Figure 1](lesson.m_images/cell-006-1.png)

### Listen

One second each: the pure tone, the odd harmonics, all harmonics.

```matlab
sound(0.5*pure, fs)
sound(0.5*odd, fs)
sound(0.5*full_, fs)
```

[Listen (WAV)](lesson.m_images/cell-008-1.wav)

[Listen (WAV)](lesson.m_images/cell-008-2.wav)

[Listen (WAV)](lesson.m_images/cell-008-3.wav)

```matlab
A = abs(fft(odd))*2/fs;
harmonics = A(f0*(1:6) + 1)
L = @(prms) 20*log10(prms/20e-6);
levels = [L(20e-6) L(0.02) L(1)]
```

```text
harmonics =

    1.0782    0.0000    0.3594    0.0000    0.2156    0.0000

levels =

    0.0000   60.0000   93.9794
```

## Check

The spectrum of the second tone holds only odd harmonics, falling as $1/k$.

```matlab
assert(max(harmonics([2 4 6])) < 1e-9, 'no even harmonics')
assert(abs(harmonics(3)/harmonics(1) - 1/3) < 1e-9 && abs(harmonics(5)/harmonics(1) - 1/5) < 1e-9, '1/k')
assert(abs(levels(3) - 93.98) < 0.01, '(1)')
disp('all checks passed')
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

```matlab
printf('1.  %.0f dB\n', L(2))
printf('2.  %.1f Hz\n', 220*2^(19/12))
printf('3.  harmonics must stay below fs/2: %d Hz is inside\n', 11*f0)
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
