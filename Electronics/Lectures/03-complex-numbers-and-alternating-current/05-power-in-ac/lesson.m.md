# 3.5 Power in AC

**Question.** A small motor draws 4 A from 230 V but converts only 600 W. Where does the rest of the current go, and what capacitor removes it?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) (impedance) and [chapter 3.2](../02-eulers-formula-and-phasors/lesson.m.md). **You get:** effective values, real and reactive power, power factor correction.

## The circuit

The motor is modelled as a resistance and an inductance in series.

| Symbol | Meaning | Unit |
|---|---|---|
| $V_{rms}, I_{rms}$ | effective values | V, A |
| $P$ | real power, the work done | W |
| $Q$ | reactive power, the energy that goes back and forth | var |
| $S = V_{rms} I_{rms}$ | apparent power | VA |
| $\cos\varphi = P/S$ | power factor | |

```matlab
schematic({
  'acsource 0,3 0,0 @left V'
  'current 0,3 3,3 I'
  'resistor 3,3 3,1.5 @left R'
  'inductor 3,1.5 3,0 @left L'
  'capacitor 5,3 5,0 C'
  'wire 3,3 5,3'
  'wire 5,0 0,0'
}, 'A motor and its correction capacitor')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Effective value

The average power in a resistor with $v = V\cos\omega t$ is $\frac{V^2}{R}\,\overline{\cos^2} = \frac{V^2}{2R}$. Define $V_{rms}$ as the DC voltage that gives the same heat:

$$V_{rms} = \sqrt{\overline{v^2}} = \frac{V}{\sqrt 2} \tag{1}$$

230 V of the mains is this value; the peak is 325 V.

### Real and reactive power

With voltage $\cos\omega t$ and current $\cos(\omega t - \varphi)$, the product is

$$p(t) = V_{rms}I_{rms}\,\big[\cos\varphi\,(1 + \cos 2\omega t) + \sin\varphi\,\sin 2\omega t\big] \tag{2}$$

The first term has average $P = S\cos\varphi$: energy that goes one way. The second averages to zero: energy that goes back and forth, amplitude $Q = S\sin\varphi$. So

$$S^2 = P^2 + Q^2 \tag{3}$$

With phasors of effective values, the **complex power** is $\tilde S = \tilde V \tilde I^* = P + jQ$.

### Correction

A capacitor in parallel takes a current that leads by 90 degrees, opposite to the motor's lagging part. Its reactive power is $Q_C = V_{rms}^2\,\omega C$. To cancel a part $Q_0 - Q_1$ of it:

$$C = \frac{Q_0 - Q_1}{\omega V_{rms}^2} \tag{4}$$

## Compute

$S = 230 \times 4 = 920$ VA, $P = 600$ W.

```matlab
V = 230;  I = 4;  P = 600;  f = 50;  w = 2*pi*f;
S = V*I
Q = sqrt(S^2 - P^2)                           % (3)
pf = P/S
C = Q/(w*V^2)                                 % (4), farad
```

```text
S = 920
Q = 697.4238
pf = 0.6522
C = 4.1965e-05
```

```matlab
Z = V/I * exp(1j*acos(pf));                   % the motor's impedance
R = real(Z);  L = imag(Z)/w;
Im = V/Z;                                     % effective-value phasors
Ic = V*1j*w*C;
It = Im + Ic;
printf('motor %.2f A, capacitor %.2f A, line %.2f A, power factor %.3f\n', abs(Im), abs(Ic), abs(It), real(V*conj(It))/(V*abs(It)))
```

```text
motor 4.00 A, capacitor 3.03 A, line 2.61 A, power factor 1.000
```

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
arrow = @(z, c) plot([0 real(z)], [0 imag(z)], 'o-', 'Color', c, 'LineWidth', 2);
figure; hold on
arrow(Im, blue);
arrow(Ic, orange);
arrow(It, [0 0 0]);
plot([real(Im) real(It)], [imag(Im) imag(It)], 'k:')
legend('motor current', 'capacitor current', 'line current', 'Location', 'northeast')
axis equal; xlim([-1 6]); ylim([-4 4]); xlabel('in phase with the voltage (A)'); ylabel('at 90 degrees (A)')
title('Phasors of current')
```

![Figure 2](lesson.m_images/cell-007-1.png)

## Check

**First:** (1) by integrating a sine over a period. **Second:** the power (2) averaged numerically must be $P$. **Third:** the circuit at 50 Hz through the library.

```matlab
t = linspace(0, 1/f, 20001);
v = sqrt(2)*V*cos(w*t);
assert(abs(sqrt(trapz(t, v.^2)*f) - V) < 1e-6, 'rms')
i = sqrt(2)*abs(Im)*cos(w*t + angle(Im));
assert(abs(trapz(t, v.*i)*f - P) < 1e-6, 'real power')

r = circuit_ac({sprintf('V1 a 0 %.12g', sqrt(2)*V), sprintf('R1 a b %.12g', R), sprintf('L1 b 0 %.12g', L), sprintf('C1 a 0 %.12g', C)}, f);
line = -r.current(strcmp('V1', r.names))/sqrt(2);
assert(abs(line - It) < 1e-9, 'library')
assert(abs(abs(It) - P/V) < 1e-9, 'the line carries only the real part')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The other part is reactive current, 697 var, moving back and forth between motor and supply. A capacitor of 42 µF takes it over, and the line current falls from 4 A to 2.6 A: less heat in the wires, same work.

## Limits

- **Full correction is risky**: with a capacitor in parallel and no load, voltages can rise, and utilities ask for a factor near 0.95, not 1.
- **A motor's $R$ and $L$ change with load**: the fixed capacitor is right at one load.
- **Distorted currents** of electronic supplies are not fixed by a capacitor (chapter 16.9).
- **Motor capacitors must be rated for AC mains.**

## Exercises

1. A heater of 2000 W at 230 V has which effective current and power factor?
2. $P = 3$ kW and $\cos\varphi = 0.6$. Find $S$ and $Q$.
3. Which capacitor brings that load from 0.6 to 0.95?

### Solutions

```matlab
printf('1.  %.2f A, 1\n', 2000/230)
S2 = 3000/0.6;  Q2 = sqrt(S2^2 - 3000^2);
printf('2.  S = %.0f VA, Q = %.0f var\n', S2, Q2)
Qn = 3000*tan(acos(0.95));
printf('3.  %.0f uF\n', 1e6*(Q2 - Qn)/(2*pi*50*230^2))
```

```text
1.  8.70 A, 1
2.  S = 5000 VA, Q = 4000 var
3.  181 uF
```

## Summary

- $V_{rms} = V/\sqrt2$ for a sine.
- $P = V_{rms} I_{rms}\cos\varphi$, $Q = V_{rms} I_{rms}\sin\varphi$, $\tilde S = \tilde V\tilde I^*$.
- A parallel capacitor removes lagging reactive current.

**Next:** [chapter 3.6](../06-resonance-and-q/lesson.m.md) lets the coil and capacitor cancel each other exactly.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The motor values are made up for this lesson.
