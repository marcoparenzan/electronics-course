# 14.8 The equaliser

**Question.** How does an equaliser move one band without touching the others?

**You need:** [chapter 14.7](../07-digital-filters/lesson.m.md). **You get:** peaking sections, their sum on a Bode plot, applied to a sound.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 8000 Hz |
| bands | centres | 125, 500, 2000 Hz |
| gains | | +9, −12, +6 dB |
| $Q$ | | 1.4 |

## Equations

A **peaking section** has unit gain far from its centre and $A^2 = 10^{G/20}$ at the centre:

$$H(s) = \frac{s^2 + s\,A/Q + 1}{s^2 + s/(AQ) + 1}, \qquad A = 10^{G/40} \tag{1}$$

Cutting by $G$ is the exact inverse of boosting by $G$. With Tustin and prewarping, $\omega_0 = 2\pi f_0/f_s$ and $\alpha = \sin\omega_0/2Q$:

$$b = [1+\alpha A,\; -2\cos\omega_0,\; 1-\alpha A], \qquad a = [1+\alpha/A,\; -2\cos\omega_0,\; 1-\alpha/A] \tag{2}$$

Sections in cascade multiply: their responses **add in decibels**. A *graphic* equaliser fixes $f_0$ and $Q$; a *parametric* one lets you move them.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
fs = 8000;  f0 = [125 500 2000];  G = [9 -12 6];  Q = 1.4;
function [b, a] = peak(f0, G, Q, fs)
  A = 10^(G/40);  w = 2*pi*f0/fs;  al = sin(w)/(2*Q);
  b = [1 + al*A, -2*cos(w), 1 - al*A];
  a = [1 + al/A, -2*cos(w), 1 - al/A];
end
f = logspace(log10(20), log10(3900), 500);  z = exp(1j*2*pi*f/fs);
total = ones(size(z));
```

```matlab
figure; semilogx(f, 0*f, 'Color', gray); hold on
for k = 1:3
  [b, a] = peak(f0(k), G(k), Q, fs);
  H = polyval(b, z)./polyval(a, z);  total = total.*H;
  semilogx(f, 20*log10(abs(H)), '--', 'Color', gray)
  zc = exp(1j*2*pi*f0(k)/fs);  centre(k) = 20*log10(abs(polyval(b, zc)/polyval(a, zc)));
end
semilogx(f, 20*log10(abs(total)), 'Color', blue, 'LineWidth', 2)
xlabel('frequency (Hz)'); ylabel('dB'); title('Three bands and their sum')
centre
```

```text
centre =

    9.0000  -12.0000    6.0000
```

![Figure 1](lesson.m_images/cell-006-1.png)

### Listen

A chord of the three centre frequencies, before and after.

```matlab
t = (0:fs-1)/fs;
x = 0.15*(sin(2*pi*125*t) + sin(2*pi*500*t) + sin(2*pi*2000*t));
y = x;
for k = 1:3, [b, a] = peak(f0(k), G(k), Q, fs);  y = filter(b, a, y); end
sound(x, fs)
sound(y, fs)
X = abs(fft(x(1601:8000)));  Y = abs(fft(y(1601:8000)));
changed = 20*log10(Y(0.8*f0 + 1)./X(0.8*f0 + 1))
```

[Listen (WAV)](lesson.m_images/cell-008-1.wav)

[Listen (WAV)](lesson.m_images/cell-008-2.wav)

```text
changed =

    8.4753  -11.5040    5.6742
```

## Check

Each section gives its gain at its centre; the tones change by the value of the total curve.

```matlab
assert(max(abs(centre - G)) < 1e-9, '(1), (2)')
[b1, a1] = peak(500, 12, Q, fs);  [b2, a2] = peak(500, -12, Q, fs);
assert(max(abs(polyval(b1, z)./polyval(a1, z).*polyval(b2, z)./polyval(a2, z) - 1)) < 1e-9, 'inverse')
want = 20*log10(abs(interp1(f, total, f0)));
assert(max(abs(changed - want)) < 0.1, 'applied')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Its poles and zeros sit close together: away from the centre they cancel, near it they do not.

## Limits

- **Neighbouring bands interact**: the total is not exactly the slider positions.
- Boosting can clip: leave headroom.

## Exercises

1. $A$ for +12 dB?
2. What does a larger $Q$ do?
3. Gain of the total far above the last band?

### Solutions

```matlab
printf('1.  %.3f\n', 10^(12/40))
printf('2.  narrower peak\n')
printf('3.  0 dB\n')
```

```text
1.  1.995
2.  narrower peak
3.  0 dB
```

## Summary

- Peaking biquads in cascade.

**Next:** [chapter 14.9](../09-the-room/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
