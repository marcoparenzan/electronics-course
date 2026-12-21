# 16.8 The grid-connected inverter

**Question.** How is the current into the grid controlled?

**You need:** [chapter 16.7](../07-synchronising-with-the-grid/lesson.m.md), [chapter 15.15](../../15-power-electronics/15-clarke-park-and-space-vectors/lesson.m.md) and [chapter 13.5](../../13-automatic-control/05-the-pid-controller/lesson.m.md). **You get:** the LCL filter with its resonance, and current control in the rotating frame.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L_1, L_2$ | inverter and grid side | 3 mH, 1 mH |
| $C, R_d$ | filter capacitor, damping | 5 µF, 4 Ω |
| $R$ | total winding resistance | 0.1 Ω |
| $E$ | grid amplitude | 325 V |
| $f_{bw}$ | current loop | 500 Hz |

```matlab
schematic({
  'box 0,2 1.6,2 bridge'
  'inductor 1.6,2 3.6,2 L1'
  'capacitor 3.6,2 3.6,1 C'
  'resistor 3.6,1 3.6,-0.5 R_d'
  'inductor 3.6,2 5.6,2 L2'
  'wire 5.6,2 6.6,2'
  'vsource 6.6,2 6.6,-0.5 e'
  'wire 0,-0.5 6.6,-0.5'
}, 'LCL filter between inverter and grid')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Seen from the inverter voltage, with the grid as a short circuit,

$$\frac{I_2}{V} = \frac{1 + sR_dC}{s^3L_1L_2C + s^2(L_1+L_2)R_dC + s(L_1+L_2)} \tag{1}$$

It attenuates switching ripple much more than one inductor, but resonates at

$$\omega_r = \sqrt{\frac{L_1+L_2}{L_1L_2C}} \tag{2}$$

Well below resonance it is just $L = L_1+L_2$, and in the $dq$ frame, with $i = i_d + ji_q$,

$$L\dot i = v - e - (R + j\omega L)\,i \tag{3}$$

Choose $v = PI(i^* - i) + e + j\omega Li$: the grid voltage and the coupling between axes cancel, and with $k_p = L\omega_{bw}$, $k_i = R\omega_{bw}$ the loop is first order.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
L1 = 3e-3;  L2 = 1e-3;  C = 5e-6;  Rd = 4;  R = 0.1;  L = L1 + L2;
fres = sqrt(L/(L1*L2*C))/(2*pi)
f = logspace(1, 5, 2000);  s = 2j*pi*f;
H = @(r) (1 + s*r*C)./(s.^3*L1*L2*C + s.^2*L*r*C + s*L);
Hl = 1./(s*L);
```

```text
fres = 2.5990e+03
```

```matlab
figure; semilogx(f, 20*log10(abs(H(0.001))), 'Color', gray); hold on; semilogx(f, 20*log10(abs(H(Rd))), 'Color', blue, 'LineWidth', 2); semilogx(f, 20*log10(abs(Hl)), '--', 'Color', orange)
xlabel('Hz'); ylabel('dB (A per V)'); title('Inverter voltage to grid current'); legend('LCL, undamped', 'LCL, damped', 'one inductor')
extra_dB = 20*log10(abs(interp1(f, Hl, 20e3))/abs(interp1(f, H(Rd), 20e3)))
```

```text
extra_dB = 26.6660
```

![Figure 2](lesson.m_images/cell-007-1.png)

### The current loop

```matlab
w = 2*pi*50;  E = 325;  wbw = 2*pi*500;  kp = L*wbw;  ki = R*wbw;
dt = 1e-5;  N = 4000;  t = (0:N-1)*dt;
ref = 10*(t >= 0.005) - 5j*(t >= 0.025);
i = 0;  z = 0;
for k = 1:N
  e = ref(k) - i;
  v = kp*e + z + E + 1j*w*L*i;
  z = z + ki*e*dt;
  out(k) = i;
  i = i + dt*(v - E - (R + 1j*w*L)*i)/L;
end
figure; plot(1e3*t, real(ref), '--', 'Color', gray); hold on; plot(1e3*t, real(out), 'Color', blue, 'LineWidth', 2); plot(1e3*t, imag(out), 'Color', orange, 'LineWidth', 2); xlabel('time (ms)'); ylabel('A'); title('Steps of id and iq'); legend('id reference', 'id', 'iq')
P_W = 1.5*E*real(out(end))
Q_var = -1.5*E*imag(out(end))
```

```text
P_W = 4.8750e+03
Q_var = 2.4375e+03
```

![Figure 3](lesson.m_images/cell-009-1.png)

### Does the resonance make it unstable?

```matlab
% states i1, vc, i2 with proportional feedback of the inverter current
A = [-(Rd + kp)/L1, -1/L1, Rd/L1;  1/C, 0, -1/C;  Rd/L2, 1/L2, -Rd/L2];
p = eig(A)
```

```text
p =

       -3182.4120 + 0.0000i
   -3169.8558 - 15912.2050i
   -3169.8558 + 15912.2050i
```

## Check

The step response is that of a first-order system, the two axes do not disturb each other, and all poles of the filter with feedback are in the left half plane.

```matlab
tau = 1/wbw;  k0 = find(t >= 0.005, 1);
assert(abs(real(out(k0 + round(tau/dt)))/10 - 0.63) < 0.03, 'first order')
assert(abs(out(end) - ref(end)) < 0.01, 'reference reached')
assert(max(abs(imag(out(k0:k0+2000)))) < 0.01, 'decoupled')
assert(all(real(p) < 0) && extra_dB > 20, 'filter')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

By controlling $i_d$ for the active and $i_q$ for the reactive power, with the grid voltage fed forward.

## Limits

- The loop uses the averaged model and ignores computing and PWM delay, which limit the bandwidth and can destabilise the resonance.
- The grid has its own inductance, which moves (2).

## Exercises

1. Resonance without $L_2$ resistance, in Hz?
2. Current $i_d$ to inject 3 kW?
3. Why keep resonance between 500 Hz and the switching frequency?

### Solutions

```matlab
printf('1.  %.0f Hz\n', fres)
printf('2.  %.2f A\n', 3000/(1.5*E))
printf('3.  above the control band and below the ripple to be removed\n')
```

```text
1.  2599 Hz
2.  6.15 A
3.  above the control band and below the ripple to be removed
```

## Summary

- LCL filter; $dq$ current control with feed-forward.

**Next:** [chapter 16.9](../09-power-quality-and-protection/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
