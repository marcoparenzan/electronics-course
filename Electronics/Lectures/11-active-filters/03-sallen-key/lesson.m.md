# 11.3 Sallen-Key

**Question.** Which resistors and capacitors build the fourth-order Butterworth of chapter 11.1?

**You need:** [chapter 11.1](../01-filter-specifications/lesson.m.md) and [chapter 10.1](../../10-operational-amplifiers/01-the-ideal-op-amp/lesson.m.md). **You get:** the unity-gain Sallen-Key section, its design equations and the effect of standard values.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | both resistors | 10 kΩ |
| $C_1$ | feedback capacitor | from $Q$ |
| $C_2$ | capacitor to ground | from $Q$ |

```matlab
schematic({
  'vsource 0,2.5 0,0 @left v_{in}'
  'resistor 0,2.5 1.8,2.5 R_1'
  'resistor 1.8,2.5 3.6,2.5 R_2'
  'wire 3.6,2.5 4,2.5'
  'capacitor 3.8,2.5 3.8,0 C_2'
  'opamp 5.5,3'
  'wire 4,3.5 4,4.1'
  'wire 4,4.1 7,4.1'
  'wire 7,4.1 7,3'
  'wire 1.8,2.5 1.8,5'
  'capacitor 1.8,5 7.6,5 C_1'
  'wire 7.6,5 7.6,3'
  'wire 7,3 8.5,3'
  'wire 0,0 8.5,0'
}, 'Sallen-Key low-pass, unity gain')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Writing Kirchhoff's current law at the two internal nodes, with $v_- = v_+ = v_o$:

$$H(s) = \frac{1}{1 + sC_2(R_1+R_2) + s^2 R_1R_2C_1C_2} \tag{1}$$

With $R_1 = R_2 = R$, comparison with the standard second-order form gives

$$\omega_0 = \frac{1}{R\sqrt{C_1C_2}}, \qquad Q = \frac12\sqrt{\frac{C_1}{C_2}} \tag{2}$$

and therefore the design equations

$$C_1 = \frac{2Q}{\omega_0 R}, \qquad C_2 = \frac{1}{2Q\,\omega_0 R} \tag{3}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
wp = 2*pi*1e3;  ws = 2*pi*5e3;  Ap = 1;  As = 40;
e2 = 10^(Ap/10) - 1;  n = 4;  wc = wp*e2^(-1/(2*n));
p = wc*exp(1j*pi*(2*(1:n) + n - 1)/(2*n));
p = p([2 1]);   % low Q first
R = 1e4;  Q = abs(p(1:2))./(-2*real(p(1:2)));
C1 = 2*Q/(wc*R);  C2 = 1./(2*Q*wc*R);
printf('corner %.0f Hz\n', wc/(2*pi))
for k = 1:2
  printf('section %d: Q = %.3f, C1 = %.2f nF, C2 = %.2f nF\n', k, Q(k), 1e9*C1(k), 1e9*C2(k))
end
```

```text
corner 1184 Hz
section 1: Q = 0.541, C1 = 14.55 nF, C2 = 12.42 nF
section 2: Q = 1.307, C1 = 35.13 nF, C2 = 5.14 nF
```

```matlab
% two sections in cascade, op-amps as followers of very large gain
filt = @(c1, c2) {'V1 i 0 ac(1,0)', 'R1 i a 10k', 'R2 a b 10k', sprintf('C1 a m %.9g', c1(1)), sprintf('C2 b 0 %.9g', c2(1)), 'E1 m 0 b m 1e6', ...
                  'R3 m c 10k', 'R4 c d 10k', sprintf('C3 c o %.9g', c1(2)), sprintf('C4 d 0 %.9g', c2(2)), 'E2 o 0 d o 1e6'};
f = logspace(2, 4.3, 400);
x = circuit_ac(filt(C1, C2), f);
s1 = [15e-9 36e-9];  s2 = [12e-9 5.1e-9];
y = circuit_ac(filt(s1, s2), f);
Hx = x.v(strcmp('o', x.nodes), :);  Hy = y.v(strcmp('o', y.nodes), :);
```

```matlab
figure('Position', [0 0 620 560])
subplot(2,1,1); semilogx(f, 20*log10(abs(Hx)), 'Color', blue, 'LineWidth', 2); hold on
semilogx(f, 20*log10(abs(Hy)), '--', 'Color', orange); ylabel('gain (dB)'); title('Exact and standard capacitor values'); legend('exact', 'standard', 'Location', 'southwest')
subplot(2,1,2); semilogx(f, 20*log10(abs(Hy./Hx)), 'Color', orange, 'LineWidth', 2); ylabel('difference (dB)'); xlabel('frequency (Hz)')
worst = max(abs(20*log10(abs(Hy(f <= 1000)./Hx(f <= 1000)))))
```

```text
worst = 0.4042
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The simulated circuit has the Butterworth magnitude of equation (1) of chapter 11.1.

```matlab
assert(max(abs(abs(Hx) - 1./sqrt(1 + (2*pi*f/wc).^(2*n)))) < 1e-4, 'Butterworth')
assert(worst < 0.6, 'standard values')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Two sections with equal 10 kΩ resistors: 14.5 nF and 12.4 nF, then 35.1 nF and 5.14 nF. Rounding to the nearest standard values (15, 12, 36 and 5.1 nF) moves the passband by a fraction of a dB.

## Limits

- **Put the low-Q section first**, so that the high-Q one does not clip.
- A real op-amp's output resistance lets signal leak through $C_1$ at high frequency (chapter 11.5).

## Exercises

1. Capacitor ratio needed for $Q = 5$?
2. Same filter at 10 kHz: what changes?
3. Same filter with 100 kΩ resistors?

### Solutions

```matlab
printf('1.  C1/C2 = %d\n', 4*5^2)
printf('2.  the capacitors, divided by %.1f\n', 1e4/(wc/(2*pi)))
printf('3.  capacitors ten times smaller, but ten times more resistor noise voltage power\n')
```

```text
1.  C1/C2 = 100
2.  the capacitors, divided by 8.4
3.  capacitors ten times smaller, but ten times more resistor noise voltage power
```

## Summary

- $C_1/C_2 = 4Q^2$, $\omega_0 = 1/R\sqrt{C_1C_2}$.

**Next:** [chapter 11.4](../04-multiple-feedback-and-state-variable/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
