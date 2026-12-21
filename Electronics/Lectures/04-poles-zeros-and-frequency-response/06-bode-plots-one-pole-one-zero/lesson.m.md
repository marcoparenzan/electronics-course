# 4.6 Bode plots: one pole, one zero

**Question.** Can we draw the frequency response of a first-order circuit with a ruler, and how wrong is it?

**You need:** [chapter 4.4](../04-poles-and-zeros/lesson.m.md) and [chapter 3.7](../../03-complex-numbers-and-alternating-current/07-decibels-and-logarithmic-scales/lesson.m.md). **You get:** the asymptotes of one pole and one zero, for magnitude and phase.

## The circuit

| Symbol | Meaning |
|---|---|
| $\omega_p$ | pole frequency (corner) |
| $\omega_z$ | zero frequency |

```matlab
schematic({
  'acsource 0,3 0,0 @left V_{in}'
  'resistor 0,3 3,3 R'
  'capacitor 3,3 3,0 C'
  'wire 3,0 0,0'
}, 'One pole: the RC low-pass')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### The pole

$$H(j\omega) = \frac{1}{1 + j\omega/\omega_p} \tag{1}$$

Far below the corner the term $j\omega/\omega_p$ is negligible: $\lvert H\rvert \approx 1$, 0 dB. Far above, the 1 is negligible: $\lvert H\rvert \approx \omega_p/\omega$, −20 dB per decade. The two lines meet at $\omega_p$. There the true value is $1/\sqrt2$, **3 dB below**.

The phase is $-\arctan(\omega/\omega_p)$: 0 far below, −90° far above, −45° at the corner. A good straight-line approximation goes from 0 at $\omega_p/10$ to −90° at $10\omega_p$.

### The zero

$$H(j\omega) = 1 + j\omega/\omega_z \tag{2}$$

The mirror image: up 20 dB per decade, phase toward +90°. So in decibels, **a zero is the negative of a pole**.

### A pole at the origin

$1/(j\omega)$ is a straight line of −20 dB per decade through 0 dB at $\omega = 1$, with phase −90° everywhere.

## Compute

Take $\omega_p = 1000$ rad/s and, separately, a zero at the same place.

```matlab
wp = 1000;
w = logspace(1, 5, 401);
H = 1./(1 + 1j*w/wp);
mag = 20*log10(abs(H));
asym = -20*max(0, log10(w/wp));
ph = angle(H)*180/pi;
ph_line = -45*max(0, min(2, log10(w/wp) + 1));
```

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure('Position', [0 0 620 640])
subplot(2,1,1); hold on
semilogx(w, mag, 'Color', blue, 'LineWidth', 2)
semilogx(w, asym, 'Color', orange)
semilogx(w, -mag, 'k', 'LineWidth', 1)
legend('pole, exact', 'pole, straight lines', 'zero, exact', 'Location', 'northwest')
ylabel('gain (dB)'); title('Magnitude')
subplot(2,1,2); hold on
semilogx(w, ph, 'Color', blue, 'LineWidth', 2)
semilogx(w, ph_line, 'Color', orange)
ylabel('phase (degrees)'); xlabel('angular frequency (rad/s)'); title('Phase')
```

![Figure 2](lesson.m_images/cell-006-1.png)

```matlab
printf('largest error in magnitude: %.2f dB\n', max(abs(mag - asym)))
printf('largest error in phase: %.2f degrees\n', max(abs(ph - ph_line)))
```

```text
largest error in magnitude: 3.01 dB
largest error in phase: 5.71 degrees
```

## Check

**First:** the worst magnitude error is $10\log_{10}2$ at the corner. **Second:** the slope two decades above. **Third:** the zero is the negative of the pole, computed.

```matlab
assert(abs(max(abs(mag - asym)) - 10*log10(2)) < 1e-6, 'corner error')
g = @(w) 20*log10(abs(1/(1 + 1j*w/wp)));
assert(abs((g(1e6) - g(1e5)) + 20) < 1e-3, 'slope')
assert(max(abs(20*log10(abs(1 + 1j*w/wp)) + mag)) < 1e-12, 'zero')
assert(max(abs(ph - ph_line)) < 6, 'phase')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Yes. Two straight lines for the magnitude are wrong by at most 3 dB, three for the phase by at most 6 degrees, both exactly where one can remember it.

## Limits

- **Only real poles and zeros**; complex pairs can peak far above the lines (chapter 4.8).
- **Zeros in the right half plane** have the same magnitude and the opposite phase (chapter 4.9).
- The lines are for thinking, not for final design.

## Exercises

1. Corner frequency in hertz of 1 kΩ and 100 nF?
2. Gain of one pole one decade above the corner?
3. Phase of a zero at its own frequency?

### Solutions

```matlab
printf('1.  %.0f Hz\n', 1/(2*pi*1e3*100e-9))
printf('2.  %.2f dB (the line says -20)\n', 20*log10(abs(1/(1+10j))))
printf('3.  +%.0f degrees\n', angle(1+1j)*180/pi)
```

```text
1.  1592 Hz
2.  -20.04 dB (the line says -20)
3.  +45 degrees
```

## Summary

- One pole: flat, then −20 dB per decade; phase 0 to −90°.
- One zero: the mirror image.
- Error at the corner: 3 dB.

**Next:** [chapter 4.7](../07-bode-plots-putting-the-pieces-together/lesson.m.md) adds several of these.

**Further reading** (not consulted while writing this lesson). Any introduction to control or to filter design.
