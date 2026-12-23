# 12.14 PWM and crystals

**Question.** Two last uses of the timer. First: can the CONTROL pin turn the clock into a modulator, whose pulses carry a signal that a simple filter recovers? Second: an RC clock is good to a few percent at best and drifts with the temperature. What do you use when a second a day matters, and why does it work?

**You need:** [chapter 12.9](../09-inside-the-555/lesson.m.md), [chapter 12.11](../11-the-astable/lesson.m.md), [chapter 15.12](../../15-power-electronics/12-pulse-width-modulation/lesson.m.md) and [chapter 10.9](../../10-operational-amplifiers/09-oscillators/lesson.m.md). **You get:** the astable with a voltage on the CONTROL pin as a pulse-width modulator, and the signal recovered by an RC filter; the quartz crystal as a series and a parallel resonance with a very high quality factor; and what the two clocks cost in seconds per day.

All the crystal numbers and the temperature coefficients are **chosen for this lesson** as typical orders of magnitude. They are not taken from any part.

## The circuit

The astable of chapter 12.11 with $R_1 = R_2 = 10$ kΩ and $C = 10$ nF, so that the carrier is near 4.8 kHz, and a voltage $v_{ctl}(t)$ forced on the CONTROL pin: a sine of 100 Hz around the open-pin value, $v_{ctl} = 6\ \text{V} + 1.2\ \text{V}\,\sin 2\pi f_m t$. The output goes through a first-order RC low-pass filter with $f_c = 400$ Hz.

| Symbol | Meaning | Value |
|---|---|---|
| $v_{ctl}$ | voltage on the CONTROL pin | $6 \pm 1.2$ V, 100 Hz |
| $V_{CC}$ | supply | 9 V |
| $f_m,\ f_c$ | signal and filter cut-off frequency | 100 Hz, 400 Hz |
| $R_m,\ L_m,\ C_m$ | motional arm of the crystal | 50 Ω, 79.2 mH, 20 fF |
| $C_p$ | capacitance of the holder and the leads | 5 pF |

```matlab
schematic({
  'terminal 0,6 @left V_{CC}'
  'wire 0,6 2,6'
  'wire 2,6 4,6'
  'wire 4,6 4,5.5'
  'resistor 2,6 2,3.6 R_1'
  'resistor 2,3.6 2,1.2 R_2'
  'capacitor 2,1.2 2,0 C'
  'ground 2,0'
  'dot 2,3.6'
  'dot 2,1.2'
  'wire 2,3.6 3.5,3.6'
  'wire 2,1.2 3.5,1.2'
  'wire 3.5,0.5 5.5,0.5'
  'wire 5.5,0.5 5.5,5.5'
  'wire 5.5,5.5 3.5,5.5'
  'wire 3.5,5.5 3.5,0.5'
  'text 4.5,3 555'
  'wire 4.5,0.5 4.5,0'
  'ground 4.5,0'
  'vsource 5,7.5 2,7.5 v_{ctl}'
  'wire 5,5.5 5,7.5'
  'wire 2,7.5 1,7.5'
  'ground 1,7.5'
  'wire 5.5,3 7,3'
  'resistor 7,3 10,3 R_f'
  'capacitor 10,3 10,0.8 C_f'
  'ground 10,0.8'
  'dot 10,3'
  'wire 10,3 12,3'
  'terminal 12,3 @right v_{out}'
}, 'A 555 as a pulse-width modulator')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

With $v_{ctl}$ on the CONTROL pin the thresholds are $V_H = v_{ctl}$ and $V_L = \tfrac12 v_{ctl}$ (chapter 12.9). The discharge goes from $V_H$ to $\tfrac12 V_H$ whatever $V_H$ is, so it lasts the same time. The charge does not:

$$t_L = \ln 2\; R_2 C, \qquad t_H = (R_1+R_2)\,C\,\ln\frac{V_{CC} - \tfrac12 v_{ctl}}{V_{CC} - v_{ctl}}, \qquad D = \frac{t_H}{t_H + t_L} \tag{1}$$

A larger $v_{ctl}$ gives a longer high time: the duty cycle follows the control voltage. The average of the output over a carrier period is $V_{CC}D$. A low-pass filter well below the carrier keeps that average and removes the pulses; a first-order one multiplies the component at $f_m$ by

$$|H(f_m)| = \frac{1}{\sqrt{1 + (f_m/f_c)^2}} \tag{2}$$

**The crystal.** Its electrical model is a series branch $R_m, L_m, C_m$ (the motion of the quartz) in parallel with the capacitance $C_p$ of the holder. It has two resonances, one in series and one in parallel:

$$f_s = \frac{1}{2\pi\sqrt{L_m C_m}}, \qquad f_p = f_s\sqrt{1 + \frac{C_m}{C_p}} \approx f_s\left(1 + \frac{C_m}{2C_p}\right), \qquad Q = \frac{2\pi f_s L_m}{R_m} \tag{3}$$

Between $f_s$ and $f_p$ the crystal looks inductive, and that narrow band is where an oscillator uses it. The half-power width of the series resonance is $f_s/Q$.

**The clock error** from a fractional frequency error of $\varepsilon$ parts per million, in seconds a day:

$$\Delta t = \varepsilon \cdot 10^{-6} \times 86\,400\ \text{s} \tag{4}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vcc = 9;
function q = latch(q, thr, trg, vh, vl)
  if trg < vl
    q = 1;
  elseif thr > vh
    q = 0;
  end
end
function [t, q, vc] = pwm555(R1, R2, C, Vcc, vc0, am, fm, tend, per)
  dt = log(2)*(R1 + 2*R2)*C/per;  N = round(tend/dt);  t = (1:N)*dt;
  q = zeros(1, N);  vc = vc0 + am*sin(2*pi*fm*t);
  v = 0;  s = 0;
  for n = 1:N
    s = latch(s, v, v, vc(n), vc(n)/2);
    if s == 1
      v = v + (Vcc - v)*(1 - exp(-dt/((R1 + R2)*C)));
    else
      v = v*exp(-dt/(R2*C));
    end
    q(n) = s;
  end
end
function a = ampl(x, t, fm, t0)
  w = t >= t0;
  a = 2/sum(w)*sqrt(sum(x(w).*cos(2*pi*fm*t(w)))^2 + sum(x(w).*sin(2*pi*fm*t(w)))^2);
end
```

### Pulse-width modulation

Four periods of the 100 Hz signal, 100 steps per carrier period. The filter is advanced with the same exact exponential step. The orange line is the quasi-static average $V_{CC}D$ of (1) at each instant.

```matlab
R1 = 10e3;  R2 = 10e3;  C = 10e-9;  fm = 100;  fc = 400;
[t, q, vc] = pwm555(R1, R2, C, Vcc, 6, 1.2, fm, 4/fm, 100);
dt = t(2) - t(1);
y = zeros(size(t));  v = 0;
for n = 1:numel(t)
  v = v + (Vcc*q(n) - v)*(1 - exp(-dt*2*pi*fc));
  y(n) = v;
end
tH = (R1 + R2)*C*log((Vcc - vc/2)./(Vcc - vc));  tL = log(2)*R2*C;
mq = Vcc*tH./(tH + tL);
printf('duty from %.3f to %.3f\n', min(tH./(tH + tL)), max(tH./(tH + tL)))
figure('Position', [0 0 620 520])
subplot(2,1,1); k = t < 1/fm/2; plot(t(k)*1e3, q(k)*Vcc, 'Color', orange); ylabel('output (V)'); title('The pulses get wider as the control voltage rises')
subplot(2,1,2); plot(t*1e3, y, 'Color', blue, 'LineWidth', 1); hold on; plot(t*1e3, mq, 'Color', orange, 'LineWidth', 2)
xlabel('time (ms)'); ylabel('filtered (V)'); legend('after the low-pass filter', 'Vcc x D, formula (1)')
```

```text
duty from 0.566 to 0.760
```

![Figure 2](lesson.m_images/cell-007-1.png)

The amplitude of the recovered 100 Hz component, against the quasi-static amplitude multiplied by (2), over the last three periods.

```matlab
aq = ampl(mq, t, fm, 1/fm);
ay = ampl(y, t, fm, 1/fm);
gain = 1/sqrt(1 + (fm/fc)^2);
printf('quasi-static %.4f V x |H| %.4f = %.4f V;  measured %.4f V\n', aq, gain, aq*gain, ay)
```

```text
quasi-static 0.8717 V x |H| 0.9701 = 0.8456 V;  measured 0.8451 V
```

### The crystal

$L_m$ is chosen for $f_s = 4$ MHz with $C_m = 20$ fF. The magnitude of the impedance of the whole model, from 3.99 to 4.03 MHz.

```matlab
Cm = 20e-15;  Cp = 5e-12;  Rm = 50;  fs0 = 4e6;
Lm = 1/((2*pi*fs0)^2*Cm);
fs = 1/(2*pi*sqrt(Lm*Cm));  fp = fs*sqrt(1 + Cm/Cp);  Qx = 2*pi*fs*Lm/Rm;
f = linspace(3.99e6, 4.03e6, 4001);  w = 2*pi*f;
X = w*Lm - 1./(w*Cm);
G = Rm./(Rm^2 + X.^2);  B = w*Cp - X./(Rm^2 + X.^2);
Z = 1./sqrt(G.^2 + B.^2);
[zmin, imin] = min(Z);  [zmax, imax] = max(Z);
printf('Lm = %.2f mH, fs = %.0f Hz, fp = %.0f Hz, Q = %.0f\n', Lm*1e3, fs, fp, Qx)
printf('minimum |Z| = %.1f ohm at %.0f Hz;  maximum |Z| = %.2f Mohm at %.0f Hz\n', zmin, f(imin), zmax/1e6, f(imax))
figure
semilogy(f/1e6, Z, 'Color', blue, 'LineWidth', 2)
xlabel('frequency (MHz)'); ylabel('|Z| (ohm)'); title('A crystal: series resonance below, parallel resonance above')
```

```text
Lm = 79.16 mH, fs = 4000000 Hz, fp = 4007992 Hz, Q = 39789
minimum |Z| = 50.0 ohm at 4000000 Hz;  maximum |Z| = 1.26 Mohm at 4007990 Hz
```

![Figure 3](lesson.m_images/cell-011-1.png)

### What the two clocks cost

An RC clock with a resistor of 100 ppm/°C and a capacitor of 300 ppm/°C; a crystal of 0.5 ppm/°C near room temperature (all invented, orders of magnitude only). The temperature moves 10 °C in a day. Both are assumed trimmed to the right frequency at the start.

```matlab
dT = 10;
ppmRC = (100 + 300)*dT;  ppmXT = 0.5*dT;
printf('RC clock:      %6.0f ppm  = %7.2f s per day\n', ppmRC, ppmRC*1e-6*86400)
printf('crystal clock: %6.1f ppm  = %7.2f s per day\n', ppmXT, ppmXT*1e-6*86400)
printf('divide 32768 Hz by 2^%d to get 1 Hz\n', log2(32768))
```

```text
RC clock:        4000 ppm  =  345.60 s per day
crystal clock:    5.0 ppm  =    0.43 s per day
divide 32768 Hz by 2^15 to get 1 Hz
```

## Check

```matlab
assert(max(tH./(tH + tL)) > 0.75 && min(tH./(tH + tL)) < 0.6, '(1), the duty cycle follows the control voltage')
assert(abs(ay/(aq*gain) - 1) < 0.06, '(2), the recovered amplitude')
assert(abs(f(imin) - fs) < 100 && abs(f(imax) - fp) < 300, '(3), the two resonances')
assert(abs(zmin - Rm) < 1, 'the series resonance is the resistance Rm')
Y = 1./Z;  wide = (find(Y > max(Y)/sqrt(2)));
assert(abs((f(wide(end)) - f(wide(1)))/(fs/Qx) - 1) < 0.15, 'half-power width fs/Q')
assert(abs(ppmRC*1e-6*86400 - 345.6) < 0.1, '(4)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Forcing a voltage on the CONTROL pin moves the thresholds, so the high time and the duty cycle follow it, and a low-pass filter returns the signal, attenuated as (2) says. A crystal is a resonance with $Q$ of tens of thousands: its frequency is set by the quartz and not by a time constant that drifts with the temperature, so it keeps a second in a day where the RC clock loses minutes. Divided by a counter, a 32 768 Hz crystal gives the one second of a watch.

## Limits

- The modulator output is a pulse train whose carrier frequency also changes with the control voltage: it is not a fixed-carrier PWM like the one of chapter 15.12, and the filter output is not distortion-free (the relation (1) is not linear).
- The crystal is a small-signal linear model. It ignores drive level, the temperature curve of cut and aging, and the load capacitance that pulls the frequency in a real oscillator.
- The ppm figures are assumed for the lesson, and the supply voltage and the humidity are ignored.
- The oscillator circuit that makes the crystal run (an inverter with feedback) is not designed here.

## Exercises

1. How many flip-flops divide 32 768 Hz to 1 Hz?
2. What is the half-power width of the series resonance, in hertz and in ppm of $f_s$?
3. How many seconds a day correspond to 20 ppm?

### Solutions

```matlab
printf('1.  %d\n', log2(32768))
printf('2.  %.0f Hz = %.0f ppm\n', fs/Qx, 1e6/Qx)
printf('3.  %.2f s\n', 20e-6*86400)
```

```text
1.  15
2.  101 Hz = 25 ppm
3.  1.73 s
```

## Summary

- A voltage on the CONTROL pin changes the high time of the astable: a pulse-width modulator, demodulated by a low-pass filter.
- A crystal has a series and a parallel resonance, a few tenths of a percent apart, with a quality factor of tens of thousands.
- Parts per million are seconds per day: a crystal clock keeps a second where an RC clock loses minutes.

**Next:** [chapter 13.1](../../13-automatic-control/01-open-loop-and-closed-loop/lesson.m.md).
