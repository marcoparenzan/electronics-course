# 11.2 Butterworth, Chebyshev, Bessel

**Question.** Three filters of the same order: what does a sharper cut cost?

**You need:** [chapter 11.1](../01-filter-specifications/lesson.m.md). **You get:** the three families, their poles, delay and step response.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $n$ | order | 4 |
| ripple | Chebyshev passband | 1 dB |
| all | corner normalised to | 1 rad/s |

## Equations

**Butterworth**: as flat as possible at DC; poles on a circle.

**Chebyshev**: equal ripple in the passband; with $\epsilon^2 = 10^{A_p/10}-1$, $a = \mathrm{asinh}(1/\epsilon)/n$ and $\theta_k = (2k-1)\pi/2n$, the poles lie on an ellipse:

$$p_k = -\sinh a\,\sin\theta_k + j \cosh a\,\cos\theta_k \tag{1}$$

**Bessel**: as constant a delay as possible. For $n=4$ the denominator is

$$D(s) = s^4 + 10s^3 + 45s^2 + 105s + 105 \tag{2}$$

The **group delay** $\tau(\omega) = -d\angle H/d\omega$ tells how late each frequency arrives. Where it varies, the shape of a pulse is altered.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
n = 4;  e2 = 10^0.1 - 1;  th = (2*(1:n) - 1)*pi/(2*n);
pB = exp(1j*pi*(2*(1:n) + n - 1)/(2*n));
a = asinh(1/sqrt(e2))/n;  pC = -sinh(a)*sin(th) + 1j*cosh(a)*cos(th);
dbes = [1 10 45 105 105];
w3 = fzero(@(w) abs(105/polyval(dbes, 1j*w)) - 1/sqrt(2), [1 4])
pL = roots(dbes).'/w3;
dB = real(poly(pB));  dC = real(poly(pC));  dL = real(poly(pL));
```

```text
w3 = 2.1139
```

```matlab
figure; hold on
plot(real(pB), imag(pB), 'o', 'Color', blue); plot(real(pC), imag(pC), 'x', 'Color', orange); plot(real(pL), imag(pL), 's', 'Color', gray)
axis equal; grid on; legend('Butterworth', 'Chebyshev', 'Bessel'); title('Poles: circle, ellipse, and farther out')
```

![Figure 1](lesson.m_images/cell-006-1.png)

```matlab
w = logspace(-1, 1, 500);
HB = dB(end)./polyval(dB, 1j*w);  HC = dC(end)./polyval(dC, 1j*w)/sqrt(1 + e2);  HL = dL(end)./polyval(dL, 1j*w);
figure('Position', [0 0 620 560])
subplot(2,1,1); semilogx(w, 20*log10(abs(HB)), 'Color', blue, 'LineWidth', 2); hold on
semilogx(w, 20*log10(abs(HC)), 'Color', orange, 'LineWidth', 2); semilogx(w, 20*log10(abs(HL)), 'Color', gray, 'LineWidth', 2)
ylim([-60 5]); ylabel('gain (dB)'); title('Gain and group delay'); legend('Butterworth', 'Chebyshev', 'Bessel', 'Location', 'southwest')
ph = @(H) cumsum([angle(H(1)), angle(H(2:end)./H(1:end-1))]);
gd = @(H) -diff(ph(H))./diff(w);
wm = (w(1:end-1) + w(2:end))/2;  tB = gd(HB);  tC = gd(HC);  tL = gd(HL);
subplot(2,1,2); semilogx(wm, tB, 'Color', blue, 'LineWidth', 2); hold on
semilogx(wm, tC, 'Color', orange, 'LineWidth', 2); semilogx(wm, tL, 'Color', gray, 'LineWidth', 2)
ylabel('delay (s)'); xlabel('frequency (rad/s)')
```

![Figure 2](lesson.m_images/cell-007-1.png)

### The step response

```matlab
% x' = companion form of the denominator; output = d0 x1
step4 = @(d) ode45(@(t, x) [x(2); x(3); x(4); 1 - d(5)*x(1) - d(4)*x(2) - d(3)*x(3) - d(2)*x(4)], [0 20], [0;0;0;0], odeset('RelTol', 1e-8, 'MaxStep', 0.05));
[t1, x1] = step4(dB);  [t2, x2] = step4(dC);  [t3, x3] = step4(dL);
yB = dB(end)*x1(:,1);  yC = dC(end)*x2(:,1);  yL = dL(end)*x3(:,1);
figure; plot(t1, yB, 'Color', blue, 'LineWidth', 2); hold on
plot(t2, yC, 'Color', orange, 'LineWidth', 2); plot(t3, yL, 'Color', gray, 'LineWidth', 2)
legend('Butterworth', 'Chebyshev', 'Bessel', 'Location', 'southeast'); xlabel('time (s)'); ylabel('output'); title('Step response')
overshoot = 100*([max(yB), max(yC), max(yL)] - 1)
atten = -20*log10(abs([interp1(w, HB, 5), interp1(w, HC, 5), interp1(w, HL, 5)]))
```

```text
overshoot =

   10.8301   21.8571    0.8354

atten =

   55.9169   67.7576   41.9202
```

![Figure 3](lesson.m_images/cell-009-1.png)

## Check

Chebyshev cuts hardest and overshoots most; Bessel barely overshoots and cuts least.

```matlab
assert(atten(2) > atten(1) && atten(1) > atten(3), 'selectivity')
assert(overshoot(3) < 2 && overshoot(1) > 5 && overshoot(2) > overshoot(1), 'overshoot')
flat = tL(wm < 1);
assert((max(flat) - min(flat))/flat(1) < 0.05, 'constant delay')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A sharper cut costs ripple, uneven delay and ringing. Choose Chebyshev for rejection, Bessel for pulse shape, Butterworth in between.

## Limits

- **Same order, same parts count**: the difference is only in the values.
- Elliptic filters go further by adding zeros; not treated here.

## Exercises

1. Which pole sets the ringing of the Chebyshev filter?
2. DC gain of an even-order Chebyshev?
3. Which family for an oscilloscope front end?

### Solutions

```matlab
q = abs(pC)./(-2*real(pC));
printf('1.  the pair with Q = %.2f, closest to the imaginary axis\n', max(q))
printf('2.  %.3f, that is -1 dB\n', 1/sqrt(1 + e2))
printf('3.  Bessel: the pulse shape matters\n')
```

```text
1.  the pair with Q = 3.56, closest to the imaginary axis
2.  0.891, that is -1 dB
3.  Bessel: the pulse shape matters
```

## Summary

- Butterworth: flat. Chebyshev: steep. Bessel: constant delay.
- Sharpness in frequency is paid in time.

**Next:** [chapter 11.3](../03-sallen-key/lesson.m.md) builds them.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
