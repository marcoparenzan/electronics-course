# 14.5 Microphones, loudspeakers, crossovers

**Question.** An 8 ohm loudspeaker measures 30 ohms at 50 Hz. Why?

**You need:** [chapter 13.2](../../13-automatic-control/02-modelling-a-dc-motor/lesson.m.md) and [chapter 11.2](../../11-active-filters/02-butterworth-chebyshev-bessel/lesson.m.md). **You get:** the loudspeaker as a circuit, its impedance curve, and a two-way crossover.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_e, L_e$ | voice coil | 6 Ω, 0.5 mH |
| $Bl$ | force factor | 5 Tm |
| $M, C_m, R_m$ | mass, compliance, losses | 10 g, 1 mm/N, 1 Ns/m |
| $f_c$ | crossover | 2500 Hz |

```matlab
schematic({
  'vsource 0,2 0,0 @left v'
  'resistor 0,2 2,2 R_e'
  'inductor 2,2 4,2 L_e'
  'wire 4,2 8,2'
  'capacitor 4,2 4,0 M'
  'inductor 6,2 6,0 C_m'
  'resistor 8,2 8,0 R_m'
  'wire 0,0 8,0'
}, 'The moving part seen from the terminals (values scaled by Bl)')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

A moving coil is a motor (chapter 13.2): the force is $Bl\,i$, the back-EMF $Bl\,v$. The mechanics appear at the terminals as a **parallel resonant circuit**:

$$Z(s) = R_e + sL_e + \frac{(Bl)^2}{sM + R_m + \dfrac{1}{sC_m}} \tag{1}$$

with $C = M/(Bl)^2$, $L = C_m (Bl)^2$, $R = (Bl)^2/R_m$. The resonance is at $f_s = 1/(2\pi\sqrt{MC_m})$. A **dynamic microphone** is the same machine used backwards.

A **crossover** sends low frequencies to the woofer and high ones to the tweeter. The Linkwitz-Riley pair of order 2 is two cascaded first-order filters; with one polarity reversed the two add to a flat magnitude:

$$H_L = \frac{1}{(1+s/\omega_c)^2}, \quad H_H = \frac{(s/\omega_c)^2}{(1+s/\omega_c)^2}, \quad |H_L - H_H| = 1 \tag{2}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Re = 6;  Le = 0.5e-3;  Bl = 5;  M = 0.01;  Cm = 1e-3;  Rm = 1;
C = M/Bl^2;  L = Cm*Bl^2;  R = Bl^2/Rm;
f = logspace(1, log10(20000), 600);  s = 1j*2*pi*f;
Z = Re + s*Le + Bl^2./(s*M + Rm + 1./(s*Cm));
c = circuit_ac({'I1 0 a ac(1,0)', 'R1 a b 6', 'L1 b c 0.5m', sprintf('C2 c 0 %.9g', C), sprintf('L2 c 0 %.9g', L), sprintf('R2 c 0 %.9g', R)}, f);
Zc = c.v(strcmp('a', c.nodes), :);
```

```matlab
figure; loglog(f, abs(Z), 'Color', blue, 'LineWidth', 2); xlabel('frequency (Hz)'); ylabel('impedance (ohm)'); title('Impedance of the loudspeaker')
low = find(f < 200);
[pk, i] = max(abs(Z(low)));
resonance = [f(i) pk]
predicted = 1/(2*pi*sqrt(M*Cm))
```

```text
resonance =

   50.1054   30.9921

predicted = 50.3292
```

![Figure 2](lesson.m_images/cell-007-1.png)

### The crossover

```matlab
wc = 2*pi*2500;
HL = 1./(1 + s/wc).^2;  HH = (s/wc).^2./(1 + s/wc).^2;
figure; semilogx(f, 20*log10(abs(HL)), 'Color', blue, 'LineWidth', 2); hold on; semilogx(f, 20*log10(abs(HH)), 'Color', orange, 'LineWidth', 2)
semilogx(f, 20*log10(abs(HL - HH)), 'k'); semilogx(f, 20*log10(abs(HL + HH) + 1e-6), '--', 'Color', gray)
ylim([-40 5]); legend('woofer', 'tweeter', 'difference', 'sum', 'Location', 'southwest'); xlabel('frequency (Hz)'); ylabel('dB'); title('Linkwitz-Riley, order 2')
```

![Figure 3](lesson.m_images/cell-009-1.png)

## Check

The circuit and formula (1) agree; the peak is at $f_s$; with inverted polarity the crossover sums flat, without it it has a hole.

```matlab
assert(max(abs(Zc - Z)./abs(Z)) < 1e-6, '(1)')
assert(abs(resonance(1)/predicted - 1) < 0.02, 'resonance')
assert(max(abs(abs(HL - HH) - 1)) < 1e-12, '(2)')
assert(min(abs(HL + HH)) < 0.01, 'hole')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

At resonance the cone moves most, generates the largest back-EMF and draws little current. The nominal 8 Ω is a label, not a constant.

## Limits

- **A passive crossover** designed for 8 Ω resistive is disturbed by this curve.
- The enclosure changes the resonance; not modelled here.

## Exercises

1. Impedance at DC?
2. Effect of doubling the moving mass on $f_s$?
3. Power into 6 Ω with 10 V rms?

### Solutions

```matlab
printf('1.  %d ohm\n', Re)
printf('2.  down to %.1f Hz\n', predicted/sqrt(2))
printf('3.  %.1f W\n', 100/6)
```

```text
1.  6 ohm
2.  down to 35.6 Hz
3.  16.7 W
```

## Summary

- Mechanics shows up as a resonant circuit.

**Next:** [chapter 14.6](../06-tone-controls/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
