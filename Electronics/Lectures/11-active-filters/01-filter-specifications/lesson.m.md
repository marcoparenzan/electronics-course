# 11.1 Filter specifications

**Question.** Pass 1 kHz within 1 dB, attenuate 5 kHz by at least 40 dB. What order is needed?

**You need:** [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md) and [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** from four numbers to an order, poles and second-order sections.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_p, A_p$ | passband edge, allowed loss | 1 kHz, 1 dB |
| $f_s, A_s$ | stopband edge, required attenuation | 5 kHz, 40 dB |

## Equations

A low-pass specification is a mask: the gain must stay above $-A_p$ up to $f_p$ and below $-A_s$ from $f_s$.

A **Butterworth** filter of order $n$ and corner $\omega_c$ has

$$|H(j\omega)|^2 = \frac{1}{1 + (\omega/\omega_c)^{2n}} \tag{1}$$

Imposing the two corners of the mask and eliminating $\omega_c$:

$$n \ge \frac{\log\dfrac{10^{A_s/10}-1}{10^{A_p/10}-1}}{2\log(f_s/f_p)} \tag{2}$$

A **Chebyshev** filter accepts ripple in the passband and needs only

$$n \ge \frac{\mathrm{acosh}\sqrt{\dfrac{10^{A_s/10}-1}{10^{A_p/10}-1}}}{\mathrm{acosh}(f_s/f_p)} \tag{3}$$

The poles of (1) lie equally spaced on a circle of radius $\omega_c$, in the left half plane:

$$p_k = \omega_c\, e^{j\pi(2k+n-1)/2n}, \qquad k = 1 \dots n \tag{4}$$

Each conjugate pair is a **second-order section** with natural frequency $\omega_0 = |p|$ and $Q = |p|/(-2\,\mathrm{Re}\,p)$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
wp = 2*pi*1e3;  ws = 2*pi*5e3;  Ap = 1;  As = 40;
ratio = (10^(As/10) - 1)/(10^(Ap/10) - 1);
nB = log10(ratio)/(2*log10(ws/wp))
nC = acosh(sqrt(ratio))/acosh(ws/wp)
printf('Butterworth needs order %d, Chebyshev order %d\n', ceil(nB), ceil(nC))
```

```text
nB = 3.2811
nC = 2.6059
Butterworth needs order 4, Chebyshev order 3
```

```matlab
wp = 2*pi*1e3;  ws = 2*pi*5e3;  Ap = 1;  As = 40;
e2 = 10^(Ap/10) - 1;  n = 4;  wc = wp*e2^(-1/(2*n));
p = wc*exp(1j*pi*(2*(1:n) + n - 1)/(2*n));
w0 = abs(p(1:2))/(2*pi)
Q = abs(p(1:2))./(-2*real(p(1:2)))
```

```text
w0 =

   1.0e+03 *

    1.1840    1.1840

Q =

    1.3066    0.5412
```

```matlab
f = logspace(2, 4.3, 400);  s = 1j*2*pi*f;
H = ones(size(s));
for k = 1:2
  w = abs(p(k));  q = w/(-2*real(p(k)));
  H = H .* (w^2 ./ (s.^2 + s*w/q + w^2));
end
figure; semilogx(f, 20*log10(abs(H)), 'Color', blue, 'LineWidth', 2); hold on
semilogx([100 1000 1000], [-Ap -Ap -60], '--', 'Color', orange)
semilogx([5000 5000 20000], [0 -As -As], '--', 'Color', orange)
xlabel('frequency (Hz)'); ylabel('gain (dB)'); title('The response stays inside the mask')
```

![Figure 1](lesson.m_images/cell-007-1.png)

## Check

The product of the two sections equals (1), and meets both corners of the mask.

```matlab
assert(max(abs(abs(H) - 1./sqrt(1 + (2*pi*f/wc).^(2*n)))) < 1e-9, '(1)')
g = @(w) -10*log10(1 + (w/wc)^(2*n));
atEdges = [g(wp), g(ws)]
assert(abs(g(wp) + Ap) < 1e-9 && g(ws) <= -As, 'mask')
disp('all checks passed')
```

```text
atEdges =

   -1.0000  -50.0494

all checks passed
```

### Answer

Order 4 with a Butterworth response, order 3 if 1 dB of passband ripple is acceptable.

## Limits

- **The mask says nothing about phase** or step response: chapter 11.2.
- Component tolerances eat the margin: keep some (chapter 11.5).

## Exercises

1. Butterworth order for $A_s = 60$ dB?
2. And if $f_s = 2$ kHz at 40 dB?
3. Why is an odd order built with one first-order section?

### Solutions

```matlab
r = @(As, k) log10((10^(As/10) - 1)/(10^(Ap/10) - 1))/(2*log10(k));
printf('1.  n = %d\n', ceil(r(60, 5)))
printf('2.  n = %d\n', ceil(r(40, 2)))
printf('3.  poles come in conjugate pairs, so one of them is left alone, on the real axis\n')
```

```text
1.  n = 5
2.  n = 8
3.  poles come in conjugate pairs, so one of them is left alone, on the real axis
```

## Summary

- The mask gives the order, the order gives the poles.
- Build as a chain of second-order sections.

**Next:** [chapter 11.2](../02-butterworth-chebyshev-bessel/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
