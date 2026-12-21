# 5.6 Small signals

**Question.** A diode carrying 1 mA receives a small extra sine. How large a signal can it take before "linear" stops being true?

**You need:** [chapter 5.2](../02-the-diode-equation-and-the-load-line/lesson.m.md) and [chapter 3.3](../../03-complex-numbers-and-alternating-current/03-impedance/lesson.m.md). **You get:** linearisation at an operating point, the small-signal resistance, and the size of the distortion.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_Q, V_Q$ | operating point | 1 mA |
| $i_d, v_d$ | small changes around it | |
| $r_d$ | small-signal resistance | |

```matlab
schematic({
  'isource 0,0 0,3 @left I_Q'
  'wire 0,3 3,3'
  'diode 3,3 3,0 D'
  'capacitor 3,3 5,3 C'
  'resistor 5,3 7,3 R'
  'acsource 7,3 7,0 v_s'
  'wire 0,0 7,0'
}, 'Bias from a current source, signal through a capacitor')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Linearise

Write $v = V_Q + v_d$ in the diode law and expand:

$$i = I_Q\,e^{v_d/V_t} = I_Q\left(1 + \frac{v_d}{V_t} + \frac12\left(\frac{v_d}{V_t}\right)^2 + \dots\right) \tag{1}$$

Keeping the first two terms, $i_d = v_d/r_d$ with

$$r_d = \frac{V_t}{I_Q} \tag{2}$$

26 Ω at 1 mA. **The bias chooses the resistance**: an electronically variable resistor.

### Two analyses, superposed

1. DC: find $I_Q$ with the signal off.
2. AC: replace the diode by $r_d$, turn off the DC sources, solve with chapter 3.

### The error

For $v_d = A\sin\omega t$ the square term of (1) produces a second harmonic. Its size relative to the fundamental is

$$\frac{I_2}{I_1} \approx \frac{A}{4V_t} \tag{3}$$

For 1% distortion, $A$ must stay near **1 mV**.

## Compute

Small-signal analysis by the solver (it linearises at the operating point by itself): 1 V of source at 1 kHz through 1 kΩ and 100 µF, so that the result is the gain.

```matlab
Vt = 8.617333262e-5*300;  IQ = 1e-3;  rd = Vt/IQ
net = {'I1 0 d 1m', 'D1 d 0', 'C1 d x 100u', 'R1 x s 1k', 'V1 s 0 ac(1,0)'};
r = circuit_ac(net, 1000);
H = r.v(strcmp('d', r.nodes));
printf('gain to the diode: %.5f, divider rd/(R+rd): %.5f\n', abs(H), rd/(1e3 + rd))
```

```text
rd = 25.8520
gain to the diode: 0.02520, divider rd/(R+rd): 0.02520
```

### Distortion, from the exact exponential

```matlab
N = 1024;  th = 2*pi*(0:N-1)/N;
amps = [1 5 10 20 40]*1e-3;
d = zeros(size(amps));
for k = 1:numel(amps)
  i = IQ*(exp(amps(k)*sin(th)/Vt) - 1);
  X = fft(i);
  d(k) = abs(X(3))/abs(X(2));
  printf('A = %2.0f mV: second harmonic %.1f%% (rule: %.1f%%)\n', 1000*amps(k), 100*d(k), 100*amps(k)/(4*Vt))
end
```

```text
A =  1 mV: second harmonic 1.0% (rule: 1.0%)
A =  5 mV: second harmonic 4.8% (rule: 4.8%)
A = 10 mV: second harmonic 9.6% (rule: 9.7%)
A = 20 mV: second harmonic 18.9% (rule: 19.3%)
A = 40 mV: second harmonic 35.3% (rule: 38.7%)
```

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
A = 30e-3;
figure; hold on
plot(th/(2*pi), 1000*IQ*exp(A*sin(th)/Vt), 'Color', blue, 'LineWidth', 2)
plot(th/(2*pi), 1000*IQ*(1 + A*sin(th)/Vt), 'Color', orange, 'LineWidth', 2)
legend('exact', 'linear'); xlabel('periods'); ylabel('current (mA)'); title('30 mV of signal is not small')
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

**First:** the solver gain equals the divider. **Second:** the derivative of the exact law by finite differences equals $1/r_d$. **Third:** rule (3) for small amplitudes.

```matlab
assert(abs(abs(H) - rd/(1e3 + rd)) < 1e-4, 'divider')
h = 1e-6;
assert(abs((IQ*exp(h/Vt) - IQ*exp(-h/Vt))/(2*h) - 1/rd) < 1e-6/rd, 'derivative')
assert(abs(d(1)/(amps(1)/(4*Vt)) - 1) < 0.01, '(3)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A few millivolts. At 5 mV the second harmonic is already near 5%. This is why transistor amplifiers use feedback (chapter 9.2).

## Limits

- **The junction capacitance** of chapter 5.1 matters at high frequency and is not in this model.
- **A series resistance** of the diode adds to $r_d$ and reduces the distortion.
- **The operating point moves** if the signal is large enough to be rectified.

## Exercises

1. $r_d$ at 10 mA?
2. $I_Q$ for $r_d = 1$ kΩ?
3. Distortion at 2 mV?

### Solutions

```matlab
printf('1.  %.2f ohm\n', Vt/10e-3)
printf('2.  %.1f uA\n', 1e6*Vt/1e3)
printf('3.  %.1f%%\n', 100*2e-3/(4*Vt))
```

```text
1.  2.59 ohm
2.  25.9 uA
3.  1.9%
```

## Summary

- Small signals see the tangent at the operating point.
- $r_d = V_t/I_Q$.
- Distortion grows in proportion to the amplitude.

**Next:** [chapter 5.7](../07-workshop-a-linear-power-supply/lesson.m.md) builds a power supply.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics, on small-signal models.
