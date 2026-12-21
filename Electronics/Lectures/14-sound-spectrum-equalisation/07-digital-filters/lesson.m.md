# 14.7 Digital filters

**Question.** What is the difference between a filter that remembers its outputs and one that does not?

**You need:** [chapter 13.11](../../13-automatic-control/11-discretisation/lesson.m.md) and [chapter 14.3](../03-reading-a-spectrum/lesson.m.md). **You get:** a FIR filter by the window method, a second-order IIR section from the s plane.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 8000 Hz |
| $f_c$ | cut-off | 1000 Hz |
| FIR | taps | 63 |
| IIR | Butterworth, order 2 | |

## Equations

**FIR**: the output is a weighted sum of past inputs, $y_n = \sum h_k x_{n-k}$. Always stable; symmetric weights give a **linear phase**, a pure delay. The ideal low-pass cut to $M+1$ points and windowed:

$$h_n = \frac{\sin\omega_c(n - M/2)}{\pi (n - M/2)}\, w_n, \qquad \omega_c = 2\pi f_c/f_s \tag{1}$$

**IIR**: past outputs are fed back, $a_0y_n = \sum b_kx_{n-k} - \sum a_ky_{n-k}$. Apply Tustin to $1/(s^2 + \sqrt2 s + 1)$ after **prewarping** the corner, $K = \tan(\omega_c/2)$:

$$b = \frac{K^2}{D}[1,\,2,\,1], \quad a = \left[1,\; \frac{2(K^2-1)}{D},\; \frac{1-\sqrt2K+K^2}{D}\right], \quad D = 1 + \sqrt2K + K^2 \tag{2}$$

The frequency response of either is $B/A$ evaluated on the unit circle.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
fs = 8000;  fc = 1000;  wc = 2*pi*fc/fs;  M = 62;
n = (0:M) - M/2 + 1e-12;
h = (sin(wc*n)./(pi*n)).*hamming(M+1)';
K = tan(wc/2);  D = 1 + sqrt(2)*K + K^2;
b = K^2/D*[1 2 1];  a = [1, 2*(K^2 - 1)/D, (1 - sqrt(2)*K + K^2)/D];
poles = abs(roots(a)).'
```

```text
poles =

    0.5774    0.5774
```

```matlab
f = linspace(1, 3999, 800);  z = exp(1j*2*pi*f/fs);
Hf = polyval(h, z)./z.^M;  Hi = polyval(b, z)./polyval(a, z);
figure('Position', [0 0 620 560])
subplot(2,1,1); plot(f, 20*log10(abs(Hf)), 'Color', blue, 'LineWidth', 2); hold on; plot(f, 20*log10(abs(Hi) + 1e-9), 'Color', orange, 'LineWidth', 2)
ylim([-80 5]); ylabel('dB'); title('63 multiplications against 5'); legend('FIR', 'IIR', 'Location', 'southwest')
ph = @(H) cumsum([angle(H(1)), angle(H(2:end)./H(1:end-1))]);
pf = ph(Hf);  pr = ph(Hi);  p = f < 900;
subplot(2,1,2); plot(f(p), pf(p), 'Color', blue, 'LineWidth', 2); hold on; plot(f(p), pr(p), 'Color', orange, 'LineWidth', 2); ylabel('phase (rad)'); xlabel('frequency (Hz)')
atCut = 20*log10(abs([interp1(f, Hf, fc) interp1(f, Hi, fc)]))
```

```text
atCut =

   -6.0424   -3.0104
```

![Figure 1](lesson.m_images/cell-006-1.png)

### Listen

White noise, then the same noise through each filter.

```matlab
randn('seed', 2);  x = 0.2*randn(1, fs);
sound(x, fs)
sound(filter(h, 1, x), fs)
sound(filter(b, a, x), fs)
```

[Listen (WAV)](lesson.m_images/cell-008-1.wav)

[Listen (WAV)](lesson.m_images/cell-008-2.wav)

[Listen (WAV)](lesson.m_images/cell-008-3.wav)

## Check

The IIR has exactly $-3$ dB at the cut-off and stable poles; the FIR has linear phase and attenuates more.

```matlab
assert(abs(20*log10(abs(polyval(b, exp(1j*wc))/polyval(a, exp(1j*wc)))) + 3.0103) < 0.001, '(2)')
assert(all(poles < 1), 'stable')
assert(max(abs(diff(pf(p), 2))) < 1e-9, 'linear phase')
assert(max(20*log10(abs(Hf(f > 1300)))) < -45 && abs(atCut(1) + 6) < 0.5, '(1)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Feedback: an IIR gets a sharp response from few numbers, but bends the phase and can be unstable; a FIR pays in length for exactness of phase.

## Limits

- **Finite word length** matters for IIR filters of high order: cascade second-order sections.

## Exercises

1. Delay of the FIR in milliseconds?
2. Multiplications per second of each?
3. Why prewarp?

### Solutions

```matlab
printf('1.  %.2f ms\n', 1e3*M/2/fs)
printf('2.  %d and %d\n', 63*fs, 5*fs)
printf('3.  Tustin compresses the frequency axis: prewarping puts the corner where wanted\n')
```

```text
1.  3.88 ms
2.  504000 and 40000
3.  Tustin compresses the frequency axis: prewarping puts the corner where wanted
```

## Summary

- FIR: stable, linear phase, long. IIR: short, recursive.

**Next:** [chapter 14.8](../08-the-equaliser/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
