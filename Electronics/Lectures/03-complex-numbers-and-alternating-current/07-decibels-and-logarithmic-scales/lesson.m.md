# 3.7 Decibels and logarithmic scales

**Question.** A signal goes through a cable that loses 6 dB, an amplifier of 20 dB, and another cable of 3 dB. What happens to its voltage?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) (transfer of a divider) and logarithms. **You get:** the decibel, decades, and how to read a frequency response on log scales.

## The idea

| Symbol | Meaning |
|---|---|
| $G_{dB}$ | gain in decibels |
| decade | a factor of 10 in frequency |
| octave | a factor of 2 in frequency |

```matlab
schematic({
  'acsource 0,3 0,0 @left V_{in}'
  'box 0,3 2.5,3 cable'
  'box 2.5,3 5,3 amp'
  'box 5,3 7.5,3 cable'
  'resistor 7.5,3 7.5,0 R_L'
  'wire 7.5,0 0,0'
}, 'A chain of stages')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### The definition

A decibel compares **powers**:

$$G_{dB} = 10\log_{10}\frac{P_2}{P_1} \tag{1}$$

On the same resistance $P = V^2/R$, so for voltages

$$G_{dB} = 20\log_{10}\frac{V_2}{V_1} \tag{2}$$

The point of a logarithm: **gains in a chain add**, since $\log(ab) = \log a + \log b$.

### Values worth remembering

$$\times 2 \text{ voltage} \approx 6\,\text{dB}, \quad \times 10 \approx 20\,\text{dB}, \quad \times\tfrac{1}{\sqrt2} \approx -3\,\text{dB (half power)}$$

### Decades

A response like $1/\sqrt{1 + (\omega RC)^2}$ behaves, far above $1/RC$, like $1/(\omega RC)$: each decade divides by 10, that is **−20 dB per decade**, the same as −6 dB per octave. On a logarithmic frequency axis and a dB scale, a power law is a straight line.

## Compute

```matlab
gains = [-6 20 -3];                       % dB
total = sum(gains)
printf('voltage ratio %.3f, power ratio %.1f\n', 10^(total/20), 10^(total/10))
```

```text
total = 11
voltage ratio 3.548, power ratio 12.6
```

```matlab
for ratio = [1 1.4142 2 3.1623 10 100]
  printf('voltage x %-7g = %6.2f dB\n', ratio, 20*log10(ratio))
end
```

```text
voltage x 1       =   0.00 dB
voltage x 1.4142  =   3.01 dB
voltage x 2       =   6.02 dB
voltage x 3.1623  =  10.00 dB
voltage x 10      =  20.00 dB
voltage x 100     =  40.00 dB
```

### A low-pass on two kinds of axes

```matlab
R = 1e3;  C = 159.15e-9;                  % corner near 1 kHz
f = logspace(1, 5, 401);
H = 1./(1 + 1j*2*pi*f*R*C);

blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure('Position', [0 0 620 620])
subplot(2,1,1)
plot(f(f <= 5000), abs(H(f <= 5000)), 'Color', blue, 'LineWidth', 2)
ylabel('|H|'); xlabel('frequency (Hz), linear'); title('The same filter, two ways of drawing')
subplot(2,1,2); hold on
semilogx(f, 20*log10(abs(H)), 'Color', blue, 'LineWidth', 2)
fc = 1/(2*pi*R*C);
semilogx([10 fc 1e5], [0 0 -20*log10(1e5/fc)], 'Color', orange)
semilogx(fc, -3.01, 'ko', 'MarkerSize', 6)
legend('exact', 'two straight lines', 'the corner', 'Location', 'southwest')
ylabel('gain (dB)'); xlabel('frequency (Hz), logarithmic'); ylim([-45 5])
```

![Figure 2](lesson.m_images/cell-008-1.png)

Two straight lines describe it, wrong by at most 3 dB at the corner. This is the idea of the Bode plot (chapter 4.6).

## Check

**First:** a chain: the product of the ratios equals the sum in dB. **Second:** the slope of the exact curve at high frequency. **Third:** the error at the corner.

```matlab
r = [10^(-6/20) 10^(20/20) 10^(-3/20)];
assert(abs(20*log10(prod(r)) - total) < 1e-12, 'chain')
g = @(f) 20*log10(abs(1/(1 + 1j*2*pi*f*R*C)));
slope = g(100e3) - g(10e3)
assert(abs(slope + 20) < 0.05, 'slope')
assert(abs(g(fc) + 3.0103) < 1e-4, 'corner')
disp('all checks passed')
```

```text
slope = -19.9572
all checks passed
```

### Answer

+11 dB: the voltage is multiplied by 3.55, the power by 12.6.

## Limits

- **Decibels are ratios.** To name an absolute level add a reference: dBm is relative to 1 mW, dBV to 1 V, dB SPL to the quietest sound we hear.
- **Formula (2) assumes equal impedances.** With different ones, voltage dB and power dB are not the same.
- **Zero has no logarithm**: a perfect null is $-\infty$ dB.

## Exercises

1. An amplifier gives 40 dB of voltage gain. Out of 10 mV?
2. 2 W in dBm?
3. How many dB from 100 Hz to 1600 Hz on a −20 dB/decade line?

### Solutions

```matlab
printf('1.  %g V\n', 10e-3*10^(40/20))
printf('2.  %.2f dBm\n', 10*log10(2/1e-3))
printf('3.  %.2f dB\n', -20*log10(1600/100))
```

```text
1.  1 V
2.  33.01 dBm
3.  -24.08 dB
```

## Summary

- dB $= 10\log$ of power ratio, $20\log$ of voltage ratio.
- Gains in series add.
- On log axes a power law is a straight line; a first-order low-pass falls 20 dB per decade.

**Next:** [chapter 3.8](../08-real-components-over-frequency/lesson.m.md) shows that real parts are not the ideal ones.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject.
