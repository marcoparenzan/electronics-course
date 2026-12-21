# 15.13 The single-phase inverter

**Question.** How large must the output filter be for 3% distortion?

**You need:** [chapter 15.12](../12-pulse-width-modulation/lesson.m.md) and [chapter 11.1](../../11-active-filters/01-filter-specifications/lesson.m.md). **You get:** bridge, PWM and LC filter: the waveform and its distortion.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{dc}$ | | 400 V |
| output | | 230 V rms, 50 Hz |
| $f_c$ | carrier, unipolar | 10 kHz |
| $R$ | load | 26.5 Ω (2 kW) |
| $L, C$ | filter | to be chosen |

```matlab
schematic({
  'box 0,2 2.5,2 bridge'
  'inductor 2.5,2 4.5,2 L'
  'capacitor 4.5,2 4.5,0 C'
  'wire 4.5,2 6.5,2'
  'resistor 6.5,2 6.5,0 R'
  'wire 0,0 6.5,0'
}, 'Inverter and LC filter')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The bridge produces the PWM wave of chapter 15.12; the filter

$$H(s) = \frac{1}{1 + sL/R + s^2LC} \tag{1}$$

passes 50 Hz and attenuates the carrier group by about $(f_0/2f_c)^2$, with $f_0 = 1/2\pi\sqrt{LC}$. The **total harmonic distortion** is

$$THD = \frac{\sqrt{\sum_{h\ge2} V_h^2}}{V_1} \tag{2}$$

Since the circuit is linear, each harmonic can be filtered separately: multiply the spectrum by (1).

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Vdc = 400;  f1 = 50;  fc = 10e3;  R = 26.5;  N = 2^17;  t = (0:N-1)/N*0.02;
m = 230*sqrt(2)/Vdc
tri = 4*abs(mod(t*fc, 1) - 0.5) - 1;  ref = m*sin(2*pi*f1*t);
v = Vdc*((ref > tri) - (-ref > tri));
X = fft(v);
h = [0:N/2-1, -N/2:-1];  w = 2*pi*f1*h;
```

```text
m = 0.8132
```

```matlab
function [out, thd] = filtered(X, w, L, C, R)
  s = 1j*w;
  Y = X./(1 + s*L/R + s.^2*L*C);
  out = real(ifft(Y));
  A = abs(Y(2:1001));  thd = sqrt(sum(A(2:end).^2))/A(1);
end
L = [0.2e-3 0.5e-3 1e-3 2e-3];  C = 10e-6;
for k = 1:4
  [out, thd(k)] = filtered(X, w, L(k), C, R);
  f0(k) = 1/(2*pi*sqrt(L(k)*C));
end
table = [1e3*L; f0; 100*thd]
```

```text
table =

   1.0e+03 *

    0.0002    0.0005    0.0010    0.0020
    3.5588    2.2508    1.5915    1.1254
    0.0020    0.0008    0.0004    0.0002
```

```matlab
[out, d] = filtered(X, w, 1e-3, C, R);
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(1e3*t, v, 'Color', gray); ylabel('bridge (V)'); title('Before and after a 1 mH, 10 uF filter')
subplot(2,1,2); plot(1e3*t, out, 'Color', blue, 'LineWidth', 2); ylabel('load (V)'); xlabel('time (ms)')
rms_ = sqrt(mean(out.^2))
needed = find(thd < 0.03, 1);  chosen_mH = 1e3*L(needed)
```

```text
rms_ = 230.1615
chosen_mH = 0.2000
```

![Figure 2](lesson.m_images/cell-008-1.png)

### Distortion against filter size

```matlab
Ls = logspace(log10(1e-4), log10(3e-3), 25);
for k = 1:25, [out, th(k)] = filtered(X, w, Ls(k), C, R); end
figure; loglog(1e3*Ls, 100*th, 'Color', orange, 'LineWidth', 2); hold on; loglog(1e3*Ls, 3*ones(1, 25), '--', 'Color', gray); xlabel('L (mH)'); ylabel('THD (%)'); title('C = 10 uF')
```

![Figure 3](lesson.m_images/cell-010-1.png)

## Check

The output has the wanted rms value, and distortion falls as the filter grows.

```matlab
assert(abs(rms_/230 - 1) < 0.02, '230 V')
assert(all(diff(thd) < 0), 'monotonic')
assert(thd(4) < 0.03, 'design')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Read from the table: the smallest value of the list below 3%. Filter size trades against distortion, cost and the voltage dropped at 50 Hz.

## Limits

- **Open loop**: with a nonlinear load the distortion rises; a voltage loop is needed.
- The LC resonance rings at no load.

## Exercises

1. Resonance with 1 mH and 10 µF?
2. Capacitor current at 50 Hz?
3. Why unipolar PWM?

### Solutions

```matlab
printf('1.  %.0f Hz\n', 1/(2*pi*sqrt(1e-3*10e-6)))
printf('2.  %.2f A rms\n', 230*2*pi*50*10e-6)
printf('3.  first harmonics at twice the carrier, smaller filter\n')
```

```text
1.  1592 Hz
2.  0.72 A rms
3.  first harmonics at twice the carrier, smaller filter
```

## Summary

- PWM plus LC: a sine from a DC source.

**Next:** [chapter 15.14](../14-three-phase-systems/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
