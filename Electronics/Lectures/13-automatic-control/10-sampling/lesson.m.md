# 13.10 Sampling

**Question.** A 900 Hz tone sampled 1000 times a second: what do we see?

**You need:** [chapter 11.2](../../11-active-filters/02-butterworth-chebyshev-bessel/lesson.m.md). **You get:** aliasing, the sampling theorem, reconstruction and the anti-alias filter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | sampling frequency | 1000 Hz |
| $f_1, f_2$ | two tones | 100 Hz, 900 Hz |
| filter | Butterworth, order 4 | 200 Hz |

```matlab
schematic({
  'terminal 0,2 @left x(t)'
  'box 0,2 2.5,2 low-pass'
  'switch 2.5,2 4.5,2 T'
  'box 4.5,2 6.5,2 ADC'
  'terminal 7.5,2 @right x_n'
  'wire 6.5,2 7.5,2'
}, 'Filter, then sample, then convert')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Sampling every $T = 1/f_s$ keeps only $x_n = x(nT)$. A sinusoid of frequency $f$ and one of frequency $f - kf_s$ give **the same samples**. The frequency seen is

$$f_a = \left| f - f_s\,\mathrm{round}(f/f_s) \right| \tag{1}$$

**Sampling theorem**: a signal with nothing above $f_s/2$ can be rebuilt exactly,

$$x(t) = \sum_n x_n\, \mathrm{sinc}\!\left(\frac{t - nT}{T}\right) \tag{2}$$

What lies above $f_s/2$ must be removed **before** sampling: no computation can separate it afterwards.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
fs = 1000;  n = 0:999;  x1 = cos(2*pi*100*n/fs);  x2 = cos(2*pi*900*n/fs);
same = max(abs(x1 - x2))
tc = 0:1e-5:0.02;
figure; plot(1e3*tc, cos(2*pi*900*tc), 'Color', gray); hold on; plot(1e3*tc, cos(2*pi*100*tc), 'Color', blue, 'LineWidth', 2)
plot(1e3*n(1:21)/fs, x2(1:21), 'o', 'Color', orange); xlabel('time (ms)'); ylabel('V'); title('Two signals, the same samples')
```

```text
same = 1.0905e-12
```

![Figure 2](lesson.m_images/cell-006-1.png)

```matlab
X = abs(fft(x2))*2/numel(n);
[pk, k] = max(X(1:500));  seen = (k - 1)*fs/numel(n)
predicted = abs(900 - fs*round(900/fs))
```

```text
seen = 100
predicted = 100
```

### Rebuilding, and filtering first

```matlab
% sinc reconstruction of a 100 Hz tone from its samples
t = 0.4:1e-4:0.42;  m = 0:999;  y = zeros(size(t));
for k = 1:numel(t)
  u = fs*t(k) - m + 1e-12;
  y(k) = sum(x1.*sin(pi*u)./(pi*u));
end
rebuildError = max(abs(y - cos(2*pi*100*t)))
gain = 1./sqrt(1 + ([100 900]/200).^8);
attenuation_dB = -20*log10(gain)
```

```text
rebuildError = 6.6257e-04
attenuation_dB =

    0.0169   52.2570
```

## Check

The 900 Hz tone appears at the frequency of (1), and the in-band tone is rebuilt by (2).

```matlab
assert(same < 1e-9 && seen == predicted, '(1)')
assert(rebuildError < 0.01, '(2)')
assert(attenuation_dB(1) < 0.02 && attenuation_dB(2) > 50, 'anti-alias')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A 100 Hz tone, indistinguishable from a real one. The filter in front of the converter is the only remedy.

## Limits

- **A finite record** makes (2) approximate, more so near its ends.
- Sampling much faster than needed makes the analogue filter easier.

## Exercises

1. Alias of 1700 Hz at 1000 Hz sampling?
2. Lowest $f_s$ for audio to 20 kHz?
3. Why does a filmed wheel seem to turn backwards?

### Solutions

```matlab
printf('1.  %d Hz\n', abs(1700 - 1000*round(1.7)))
printf('2.  above 40 kHz\n')
printf('3.  its rotation is above half the frame rate: it aliases to a negative frequency\n')
```

```text
1.  300 Hz
2.  above 40 kHz
3.  its rotation is above half the frame rate: it aliases to a negative frequency
```

## Summary

- Aliasing is irreversible.
- Filter below $f_s/2$, then sample.

**Next:** [chapter 13.11](../11-discretisation/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
