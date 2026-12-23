# 21.2 S-parameters

**Question.** At radio frequencies one cannot short or open a port to measure it, and voltages and currents are not what an instrument reads: it sends a wave into a 50 Ω port and measures the waves that come back. What are the four numbers that describe a two-port in this way, how are they computed from a circuit, and what do they say about a cascade?

**You need:** [chapter 21.1](../01-the-smith-chart/lesson.m.md) and [chapter 3.7](../../03-complex-numbers-and-alternating-current/07-decibels-and-logarithmic-scales/lesson.m.md). **You get:** $S_{11}$, $S_{21}$, $S_{12}$, $S_{22}$ as ratios of waves, the computation from the ABCD matrices of series and shunt elements, a third-order low-pass filter and a resistive attenuator as examples, the check by conservation of power, and the effect of an attenuator on the input match.

## The circuit

A low-pass filter of three elements between a source and a load of 50 Ω, with and without a 6 dB attenuator in front of it.

| Symbol | Meaning | Value |
|---|---|---|
| $Z_0$ | reference impedance of the ports | 50 Ω |
| $f_c$ | cut-off of the filter | 100 MHz |
| $C_1$, $L_2$, $C_3$ | Butterworth, third order | 31.8 pF, 159 nH, 31.8 pF |
| attenuator | T of resistors, 6 dB | 16.6 Ω, 66.9 Ω, 16.6 Ω |

The filter is the maximally flat (Butterworth) one of third order for 50 Ω; the attenuator is computed in the lesson. Both are **ideal**: no losses in the inductor and the capacitors.

```matlab
schematic({
  'terminal 0,6 @left port 1'
  'inductor 0,6 4,6 L_2'
  'dot 0,6'
  'capacitor 0,6 0,3 C_1'
  'ground 0,3'
  'dot 4,6'
  'capacitor 4,6 4,3 C_3'
  'ground 4,3'
  'terminal 4,6 @right port 2'
}, 'The filter between port 1 and port 2')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

With the incident waves $a_1$, $a_2$ and the reflected ones $b_1$, $b_2$ (normalised so that $|a|^2$ is the power) a two-port is

$$\begin{pmatrix} b_1 \\ b_2 \end{pmatrix} = \begin{pmatrix} S_{11} & S_{12} \\ S_{21} & S_{22} \end{pmatrix}\begin{pmatrix} a_1 \\ a_2 \end{pmatrix}, \qquad S_{11} = \left.\frac{b_1}{a_1}\right|_{a_2 = 0} \tag{1}$$

with $a_2 = 0$ meaning that port 2 is closed on $Z_0$ (not short or open). $S_{11}$ is the reflection coefficient of chapter 21.1 seen at port 1; $S_{21}$ is the transmission, and $-20\log_{10}|S_{21}|$ the insertion loss.

Series and shunt elements have simple ABCD matrices, $\begin{pmatrix}1 & Z\\0 & 1\end{pmatrix}$ and $\begin{pmatrix}1 & 0\\Y & 1\end{pmatrix}$, and a cascade is their product. From the product,

$$S_{11} = \frac{A + B/Z_0 - CZ_0 - D}{\Delta},\quad S_{21} = \frac{2}{\Delta},\quad S_{12} = \frac{2(AD - BC)}{\Delta},\quad S_{22} = \frac{-A + B/Z_0 - CZ_0 + D}{\Delta} \tag{2}$$

with $\Delta = A + B/Z_0 + CZ_0 + D$. For a passive reciprocal circuit $AD - BC = 1$ and $S_{12} = S_{21}$. If it has **no loss**, the power that does not go back goes through:

$$|S_{11}|^2 + |S_{21}|^2 = 1 \tag{3}$$

**Butterworth filter.** For the order 3 and the cut-off $\omega_c$: $C_1 = C_3 = 1/(Z_0\omega_c)$, $L_2 = 2Z_0/\omega_c$, and $|S_{21}|^2 = 1/(1 + (f/f_c)^6)$.

**Attenuator.** A T of two series resistors $R_s = Z_0\frac{K-1}{K+1}$ and a shunt one $R_p = \frac{2Z_0K}{K^2 - 1}$, with $K = 10^{\mathrm{dB}/20}$, has $S_{11} = 0$ and $S_{21} = 1/K$. In front of a mismatched circuit it reduces the reflection seen at the input by $1/K^2$: $|S_{11}'| \approx |S_{11}|/K^2$.

## Compute

The matrices are carried as four arrays $A, B, C, D$ over the frequency, and multiplied element by element.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Z0 = 50;  fc = 100e6;  wc = 2*pi*fc;
C1 = 1/(Z0*wc);  L2 = 2*Z0/wc;  C3 = C1;
K = 10^(6/20);  Rs = Z0*(K - 1)/(K + 1);  Rp = 2*Z0*K/(K^2 - 1);
printf('C1 = C3 = %.2f pF, L2 = %.1f nH; attenuator K = %.4f, Rs = %.2f ohm, Rp = %.2f ohm\n', C1*1e12, L2*1e9, K, Rs, Rp)
function [A, B, C, D] = casc(a1, b1, c1, d1, a2, b2, c2, d2)
  A = a1.*a2 + b1.*c2;  B = a1.*b2 + b1.*d2;  C = c1.*a2 + d1.*c2;  D = c1.*b2 + d1.*d2;
end
function [s11, s21, s12, s22] = sparams(A, B, C, D, Z0)
  dl = A + B/Z0 + C*Z0 + D;
  s11 = (A + B/Z0 - C*Z0 - D)./dl;  s21 = 2./dl;  s12 = 2*(A.*D - B.*C)./dl;  s22 = (-A + B/Z0 - C*Z0 + D)./dl;
end
function [A, B, C, D] = lowpass(f, C1, L2, C3)
  w = 2*pi*f;  o = ones(size(f));  z = zeros(size(f));
  [A, B, C, D] = casc(o, z, 1i*w*C1, o, o, 1i*w*L2, z, o);
  [A, B, C, D] = casc(A, B, C, D, o, z, 1i*w*C3, o);
end
function [A, B, C, D] = pad(f, Rs, Rp)
  o = ones(size(f));  z = zeros(size(f));
  [A, B, C, D] = casc(o, Rs*o, z, o, o, z, o/Rp, o);
  [A, B, C, D] = casc(A, B, C, D, o, Rs*o, z, o);
end
f = logspace(6, 9, 300);
[A, B, C, D] = lowpass(f, C1, L2, C3);
[s11, s21, s12, s22] = sparams(A, B, C, D, Z0);
[a, b, c, d] = lowpass(fc, C1, L2, C3);  [t11, t21] = sparams(a, b, c, d, Z0);
[a, b, c, d] = lowpass(10*fc, C1, L2, C3);  [u11, u21] = sparams(a, b, c, d, Z0);
printf('filter: S21 at fc = %.3f dB, at 10 fc = %.2f dB; S21 at 1 MHz = %.4f dB; max | |S11|^2 + |S21|^2 - 1 | = %.2e; max |S12 - S21| = %.2e\n', 20*log10(abs(t21)), 20*log10(abs(u21)), 20*log10(abs(s21(1))), max(abs(abs(s11).^2 + abs(s21).^2 - 1)), max(abs(s12 - s21)))
[Ap, Bp, Cp, Dp] = pad(f, Rs, Rp);
[p11, p21] = sparams(Ap, Bp, Cp, Dp, Z0);
printf('attenuator: max |S11| = %.2e, S21 = %.3f dB\n', max(abs(p11)), 20*log10(abs(p21(1))))
[Ac, Bc, Cc, Dc] = casc(Ap, Bp, Cp, Dp, A, B, C, D);
[c11, c21] = sparams(Ac, Bc, Cc, Dc, Z0);
k3 = find(f >= 300e6, 1);
printf('at %.0f MHz: filter |S11| = %.3f (%.2f dB), with the attenuator in front %.3f (%.2f dB); ratio %.3f, 1/K^2 = %.3f\n', f(k3)/1e6, abs(s11(k3)), 20*log10(abs(s11(k3))), abs(c11(k3)), 20*log10(abs(c11(k3))), abs(c11(k3))/abs(s11(k3)), 1/K^2)
figure
semilogx(f/1e6, 20*log10(abs(s21)), 'Color', blue, 'LineWidth', 2); hold on
semilogx(f/1e6, 20*log10(abs(s11)), 'Color', orange, 'LineWidth', 2)
semilogx(f/1e6, 20*log10(abs(c11)), 'Color', gray, 'LineWidth', 2)
axis([1 1000 -60 3])
xlabel('frequency (MHz)'); ylabel('dB'); title('S-parameters of the filter, and S11 with a 6 dB attenuator in front'); legend('S21', 'S11', 'S11 with the attenuator')
```

```text
C1 = C3 = 31.83 pF, L2 = 159.2 nH; attenuator K = 1.9953, Rs = 16.61 ohm, Rp = 66.93 ohm
filter: S21 at fc = -3.010 dB, at 10 fc = -60.00 dB; S21 at 1 MHz = -0.0000 dB; max | |S11|^2 + |S21|^2 - 1 | = 7.77e-16; max |S12 - S21| = 7.80e-15
attenuator: max |S11| = 5.56e-17, S21 = -6.000 dB
at 301 MHz: filter |S11| = 0.999 (-0.01 dB), with the attenuator in front 0.251 (-12.01 dB); ratio 0.251, 1/K^2 = 0.251
```

![Figure 2](lesson.m_images/cell-004-1.png)

The filter gives $-3.01$ dB at 100 MHz and $-60$ dB at 1 GHz; below the cut-off it is transparent ($S_{21} = 0$ dB) and matched. Above it, $S_{11}$ approaches 0 dB: the filter is a reflector, not an absorber, and the power that does not go through comes back to the source (the sum of $|S_{11}|^2$ and $|S_{21}|^2$ is 1 to rounding). The attenuator of 6 dB is matched at every frequency by itself; with it in front, the reflection seen by the source at 300 MHz drops by $1/K^2 = 1/4$, that is 12 dB, at the cost of 6 dB of signal.

## Check

```matlab
assert(abs(20*log10(abs(t21)) + 3.0103) < 1e-3 && abs(20*log10(abs(u21)) + 10*log10(1 + 1e6)) < 1e-3, 'Butterworth: -3.01 dB at fc, 10 log(1 + (f/fc)^6) at 10 fc')
assert(max(abs(abs(s11).^2 + abs(s21).^2 - 1)) < 1e-12 && max(abs(s12 - s21)) < 1e-12, '(3) and reciprocity')
assert(max(abs(p11)) < 1e-12 && abs(abs(p21(1)) - 1/K) < 1e-12, 'attenuator')
assert(abs(abs(c11(k3))/abs(s11(k3))/(1/K^2) - 1) < 0.1 && abs(abs(c21(k3)) - abs(s21(k3))/K) < 1e-12, 'cascade')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

S-parameters are the four ratios of waves at two ports closed on $Z_0$. They follow from the ABCD matrices of the elements by (2), and for a circuit without loss $|S_{11}|^2 + |S_{21}|^2 = 1$. The third-order Butterworth filter of 100 MHz has $S_{21} = -3.01$ dB at the cut-off and $-60$ dB at 1 GHz, and reflects what it does not pass; a 6 dB attenuator in front of it is itself matched, costs 6 dB and improves the return loss seen by the source by 12 dB.

## Limits

- The filter is ideal. Real inductors and capacitors have loss ($Q$ of a few tens to hundreds) and the cut-off is rounded; with loss $|S_{11}|^2 + |S_{21}|^2 < 1$ and the difference is the power absorbed.
- The matrices are for lumped elements. At the frequencies where an element is a sizable fraction of a wavelength (chapters 19.1 and 19.3) it has to be a piece of line, with its ABCD matrix.
- The attenuator is exact only if it is matched at both ports; in front of the filter, the reflected wave that goes back through the pad is 12 dB lower, but it is still reflected again by the source if it is mismatched.
- The reference impedance is the same at the two ports: other choices change the numbers (not the physics).

## Exercises

1. A two-port has $S_{21} = 0.1$. What is the insertion loss in dB and the power ratio?
2. A 10 dB T attenuator: $K$, $R_s$ and $R_p$.
3. Two filters with $S_{21} = -3$ dB at their cut-off are cascaded through a matched pad. What is the total at that frequency?

### Solutions

1. $-20\log_{10}0.1 = 20$ dB of insertion loss; the power ratio is $|S_{21}|^2 = 0.01$.
2. $K = 10^{0.5} = 3.162$; $R_s = 50\cdot2.162/4.162 = 25.97$ Ω; $R_p = 100\cdot3.162/(10 - 1) = 35.14$ Ω.
3. The dB add: $-3 - 3 = -6$ dB (the losses of a matched cascade add up; with a mismatch the two reflections interact and it is not so simple).
