# 4.7 Bode plots: putting the pieces together

**Question.** A microphone preamplifier must pass 100 Hz to 10 kHz with a gain of 100. Given its poles and zeros, what does it do, before computing anything?

**You need:** [chapter 4.6](../06-bode-plots-one-pole-one-zero/lesson.m.md). **You get:** the rule that gains in decibels and phases add, and a sketching method.

## The circuit

We describe the amplifier by its transfer function, a model with two real poles and one zero at the origin:

$$H(s) = K\,\frac{s}{(s + \omega_1)(1 + s/\omega_2)}$$

| Symbol | Meaning | Value |
|---|---|---|
| $\omega_1$ | low corner, $2\pi\cdot 100$ | rad/s |
| $\omega_2$ | high corner, $2\pi\cdot 10^4$ | rad/s |
| $K$ | gain in the middle | 100 |

```matlab
schematic({
  'acsource 0,3 0,0 @left V_{in}'
  'capacitor 0,3 2,3 C_1'
  'resistor 2,3 2,0 @left R_1'
  'vcontrolled 4,3 4,0 @left 100x'
  'resistor 4,3 6,3 R_2'
  'capacitor 6,3 6,0 C_2'
  'wire 0,0 2,0'
  'wire 2,0 4,0'
  'wire 4,0 6,0'
  'voltage 7.5,2.6 7.5,0.4 v_{out}'
}, 'One circuit with this H: high-pass, ideal gain, low-pass')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Logarithms add

$$20\log\lvert H\rvert = 20\log K + 20\log\lvert\text{zero terms}\rvert - 20\log\lvert\text{pole terms}\rvert \tag{1}$$

and the phases add too. So we draw each factor's straight lines and **add them**.

### The method

1. Write $H$ in the form with constants and factors $(1 + s/\omega_k)$ and $s$.
2. Order the corner frequencies.
3. Start on the left with the slope of the factors $s$: $+20$ dB/decade per zero at the origin.
4. At each pole the slope drops by 20, at each zero it rises by 20.
5. Fix the height at one point.

### Ours

Write $H = K\,\dfrac{s/\omega_1}{(1 + s/\omega_1)(1 + s/\omega_2)}$. Slope +20 up to $\omega_1$, flat to $\omega_2$ at $20\log K = 40$ dB, then −20.

## Compute

```matlab
K = 100;  w1 = 2*pi*100;  w2 = 2*pi*1e4;
f = logspace(0, 6, 601);  s = 1j*2*pi*f;
H = K*(s/w1)./((1 + s/w1).*(1 + s/w2));

sketch = 20*log10(K) + 20*min(0, log10(f/100)) - 20*max(0, log10(f/1e4));
```

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure('Position', [0 0 620 640])
subplot(2,1,1); hold on
semilogx(f, 20*log10(abs(H)), 'Color', blue, 'LineWidth', 2)
semilogx(f, sketch, 'Color', orange)
legend('exact', 'sketch', 'Location', 'south'); ylabel('gain (dB)'); title('Magnitude')
subplot(2,1,2)
semilogx(f, angle(H)*180/pi, 'Color', blue, 'LineWidth', 2)
ylabel('phase (degrees)'); xlabel('frequency (Hz)'); title('Phase: from +90 to -90')
```

![Figure 2](lesson.m_images/cell-006-1.png)

```matlab
for fk = [10 100 1000 1e4 1e5]
  printf('%7g Hz:  exact %6.1f dB   sketch %6.1f dB\n', fk, 20*log10(abs(K*(1j*fk/100)/((1 + 1j*fk/100)*(1 + 1j*fk/1e4)))), 20*log10(K) + 20*min(0, log10(fk/100)) - 20*max(0, log10(fk/1e4)))
end
```

```text
     10 Hz:  exact   20.0 dB   sketch   20.0 dB
    100 Hz:  exact   37.0 dB   sketch   40.0 dB
   1000 Hz:  exact   39.9 dB   sketch   40.0 dB
  10000 Hz:  exact   37.0 dB   sketch   40.0 dB
 100000 Hz:  exact   20.0 dB   sketch   20.0 dB
```

## Check

**First:** the sum (1) of the factors equals the whole, in magnitude and phase. **Second:** the sketch is within 3.1 dB everywhere. **Third:** the middle gain is 100 within 1%.

```matlab
parts = 20*log10(K) + 20*log10(abs(s/w1)) - 20*log10(abs(1 + s/w1)) - 20*log10(abs(1 + s/w2));
assert(max(abs(parts - 20*log10(abs(H)))) < 1e-9, 'magnitudes add')
phases = angle(s/w1) - angle(1 + s/w1) - angle(1 + s/w2);
assert(max(abs(angle(exp(1j*(phases - angle(H)))))) < 1e-9, 'phases add')
assert(max(abs(20*log10(abs(H)) - sketch)) < 3.1, 'sketch')
mid = abs(K*(1j*1000/100)/((1 + 1j*10)*(1 + 1j*0.1)));
assert(abs(mid - K) < 1.1, 'middle gain')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Rising 20 dB per decade below 100 Hz, flat at 40 dB up to 10 kHz, falling above; 3 dB down at both ends. Phase turns from +90° to −90°.

## Limits

- **Corners closer than a decade** influence each other; the sketch is then off by more.
- **The real amplifier has more poles** at high frequency (chapter 8.2).
- Component tolerances move the corners.

## Exercises

1. Slope of the magnitude of $s^2/(s+10)^2$ at low frequency?
2. Sketch value at 1 Hz of our amplifier?
3. What is the gain of $10/(1 + s/100)$ at $\omega = 1000$, in dB?

### Solutions

```matlab
printf('1.  +40 dB per decade\n')
printf('2.  %.0f dB\n', 20*log10(K) + 20*log10(1/100))
printf('3.  %.2f dB\n', 20*log10(abs(10/(1 + 10j))))
```

```text
1.  +40 dB per decade
2.  0 dB
3.  -0.04 dB
```

## Summary

- Decibels and phases of factors add.
- Slopes change by 20 dB per decade at each corner.
- Sketch first, compute second.

**Next:** [chapter 4.8](../08-second-order-systems/lesson.m.md) takes the complex pair that lines cannot follow.

**Further reading** (not consulted while writing this lesson). Any introduction to control or to filter design.
