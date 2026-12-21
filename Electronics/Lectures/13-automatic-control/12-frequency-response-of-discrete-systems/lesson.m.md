# 13.12 Frequency response of discrete systems

**Question.** How much phase margin does sampling take away?

**You need:** [chapter 9.5](../../09-feedback-and-stability/05-the-nyquist-criterion/lesson.m.md) and [chapter 13.11](../11-discretisation/lesson.m.md). **You get:** Bode and Nyquist on the unit circle, and the delay of the hold.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(s)$ | continuous loop | $K/s$, $K = 10$ |
| $T$ | sampling period | 10 to 250 ms |

```matlab
schematic({
  'terminal 0,2 @left r'
  'box 0,2 2,2 r-y'
  'box 2,2 4,2 hold'
  'box 4,2 6,2 K/s'
  'wire 6,2 8,2'
  'terminal 8,2 @right y'
  'wire 7,2 7,0.5'
  'wire 7,0.5 1,0.5'
  'wire 1,0.5 1,1.62'
}, 'Digital loop: sampler and hold before an integrator')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The response of a discrete system is its transfer function on the unit circle, $z = e^{j\omega T}$, periodic with period $2\pi/T$. An integrator with a zero-order hold is $L(z) = KT/(z-1)$, and

$$L(e^{j\omega T}) = \frac{KT}{2\sin(\omega T/2)}\; e^{-j(\pi/2 + \omega T/2)} \tag{1}$$

Compared with $K/(j\omega)$, the phase has an extra $-\omega T/2$: **the hold behaves as a delay of half a period**. The closed-loop pole is $z = 1 - KT$, stable for

$$KT < 2 \tag{2}$$

On the Nyquist plane (1) is a vertical line at $-KT/2$, so (2) says that the line passes to the right of $-1$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
K = 10;  Ts = [0.01 0.05 0.15 0.25];
for m = 1:4
  T = Ts(m);
  wc(m) = 2/T*asin(min(K*T/2, 1));
  PM(m) = 90 - wc(m)*T/2*180/pi;
  pole(m) = 1 - K*T;
end
table = [Ts; wc; PM; pole]
```

```text
table =

    0.0100    0.0500    0.1500    0.2500
   10.0042   10.1072   11.3075   12.5664
   87.1340   75.5225   41.4096    0.0000
    0.9000    0.5000   -0.5000   -1.5000
```

```matlab
w = logspace(0, log10(300), 500);
figure('Position', [0 0 620 560])
subplot(2,1,1); semilogx(w, 20*log10(abs(K./(1j*w))), 'Color', gray, 'LineWidth', 2); hold on; col = {blue, orange};
for m = 1:2
  T = Ts(m+1);  v = w(w < pi/T);
  semilogx(v, 20*log10(abs(K*T./(exp(1j*v*T) - 1))), 'Color', col{m}, 'LineWidth', 2)
end
ylabel('gain (dB)'); title('Bode, up to half the sampling frequency'); legend('continuous', 'T = 50 ms', 'T = 150 ms', 'Location', 'southwest')
subplot(2,1,2); semilogx(w, -90*ones(size(w)), 'Color', gray, 'LineWidth', 2); hold on
for m = 1:2
  T = Ts(m+1);  v = w(w < pi/T);
  semilogx(v, -90 - v*T/2*180/pi, 'Color', col{m}, 'LineWidth', 2)
end
ylabel('phase (deg)'); xlabel('rad/s')
```

![Figure 2](lesson.m_images/cell-007-1.png)

### Nyquist and time

```matlab
th = linspace(0.15, 2*pi - 0.15, 600);
figure; hold on
for m = 2:4
  H = K*Ts(m)./(exp(1j*th) - 1);
  plot(real(H), imag(H), 'LineWidth', 2)
end
plot(-1, 0, 'x', 'Color', 'k'); xlim([-2 0.5]); ylim([-3 3]); xlabel('real'); ylabel('imaginary'); legend('50 ms', '150 ms', '250 ms'); title('Nyquist: the point -1')
figure; hold on
for m = 2:4
  y = 0;  for k = 1:15, seq(k) = y; y = y + K*Ts(m)*(1 - y); end
  plot((0:14)*Ts(m), seq, 'o-')
end
legend('50 ms', '150 ms', '250 ms'); xlabel('time (s)'); ylabel('output'); ylim([-2 4])
last = seq(15)
```

```text
last = -290.9293
```

![Figure 3](lesson.m_images/cell-009-1.png)

![Figure 4](lesson.m_images/cell-009-2.png)

## Check

The formula matches the direct evaluation, and the loop with $KT = 2.5$ diverges.

```matlab
v = 3.7;  T = 0.05;
assert(abs(K*T/(exp(1j*v*T) - 1) - K*T/(2*sin(v*T/2))*exp(-1j*(pi/2 + v*T/2))) < 1e-12, '(1)')
assert(all(PM(1:3) > 0) && abs(pole(4)) > 1 && abs(last) > 10, '(2)')
assert(abs(PM(1) - 87.13) < 0.1, 'margin')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

About $\omega_cT/2$ radians. With crossover at a twentieth of the sampling frequency it is 9°; near half of it nothing is left.

## Limits

- **Computation delay** adds a further $-\omega\tau$, often a whole period.
- Rule of thumb: sample at least 10 to 20 times the bandwidth.

## Exercises

1. Phase lost at $\omega_c = 100$ rad/s with $T$ = 1 ms?
2. Largest $T$ for stability with $K = 10$?
3. $T$ for a deadbeat response?

### Solutions

```matlab
printf('1.  %.1f degrees\n', 100*1e-3/2*180/pi)
printf('2.  %.2f s\n', 2/K)
printf('3.  %.2f s: the pole is at z = 0\n', 1/K)
```

```text
1.  2.9 degrees
2.  0.20 s
3.  0.10 s: the pole is at z = 0
```

## Summary

- Unit circle instead of imaginary axis.
- The hold costs phase.

**Next:** [chapter 13.13](../13-digital-control/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
