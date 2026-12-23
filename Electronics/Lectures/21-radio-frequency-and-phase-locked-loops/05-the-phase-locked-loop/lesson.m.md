# 21.5 The phase-locked loop

**Question.** A receiver or a clock generator needs an oscillator that follows a reference in phase, by itself. How do a phase detector, a filter and a voltage-controlled oscillator, closed in a loop, do it? How fast does the loop answer, and what happens when the reference moves too far or too fast for it?

**You need:** [chapter 13.5](../../13-automatic-control/05-the-pid-controller/lesson.m.md) and [chapter 4.8](../../04-poles-zeros-and-frequency-response/08-second-order-systems/lesson.m.md). **You get:** the loop as a control system whose plant is an integrator (the oscillator turns frequency into phase), the second-order model with $\omega_n$ and $\zeta$ for a PI filter, the step response of the small loop, and the nonlinear effects of the sinusoidal phase detector: the **cycle slip** and the limit of lock.

## The circuit

Reference phase $\theta_i$; phase detector with gain $K_d$; PI loop filter ($R_1$, $C$ and $R_2$ in series with $C$ in the feedback of an amplifier); oscillator whose frequency is proportional to the control voltage, $K_v$.

| Symbol | Meaning | Value |
|---|---|---|
| $K_d$ | phase detector, $v = K_d\sin(\theta_i - \theta_o)$ | 0.5 V/rad |
| $K_v$ | oscillator, $d\theta_o/dt = K_v u$ | $2\pi\cdot10^6$ rad/s per V (1 MHz/V) |
| $\omega_n$, $\zeta$ | wanted natural frequency and damping | $2\pi\cdot10$ kHz, 0.707 |
| $u_{max}$ | range of the control voltage | ±5 V |
| $C$ | capacitor of the filter | 10 nF |

All the values are **chosen for the lesson**; $\tau_1$ and $\tau_2$ and the resistors follow from them.

```matlab
schematic({
  'terminal 0,6 @left reference'
  'resistor 0,6 3,6 R_1'
  'dot 3,6'
  'resistor 3,6 6,6 R_2'
  'capacitor 6,6 9,6 C'
  'dot 9,6'
  'wire 9,6 11,6'
  'resistor 11,6 11,3 VCO (Kv)'
  'ground 11,3'
}, 'The loop filter is a PI network between the phase detector and the oscillator')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

Call $\theta_e = \theta_i - \theta_o$ the phase error. The three blocks are

$$v = K_d\sin\theta_e, \qquad u = \frac{1}{\tau_1}\int v\,dt + \frac{\tau_2}{\tau_1}\,v, \qquad \frac{d\theta_o}{dt} = K_v\,u \tag{1}$$

The oscillator is an integrator from the control voltage to the phase, and the filter has another: the loop has **two integrators** (type 2). For small errors, $\sin\theta_e \approx \theta_e$, and the closed loop is

$$\frac{\theta_o}{\theta_i}(s) = \frac{2\zeta\omega_n s + \omega_n^2}{s^2 + 2\zeta\omega_n s + \omega_n^2}, \qquad \omega_n = \sqrt{\frac{K_dK_v}{\tau_1}}, \quad \zeta = \frac{\omega_n\tau_2}{2} \tag{2}$$

The step response in phase is $y(t) = 1 - e^{-\zeta\omega_n t}\left[\cos\omega_d t - \frac{\zeta\omega_n}{\omega_d}\sin\omega_d t\right]$ with $\omega_d = \omega_n\sqrt{1 - \zeta^2}$. The zero of (2) makes the overshoot larger than that of the second-order system of chapter 4.8: 21 % at $\zeta = 0.707$. With two integrators the error is zero for a phase step *and* for a frequency step (a ramp of phase): the oscillator ends at exactly the reference frequency.

Given $\omega_n$ and $\zeta$: $\tau_1 = K_dK_v/\omega_n^2$, $\tau_2 = 2\zeta/\omega_n$.

**Nonlinear.** The detector $\sin\theta_e$ has the stable points $\theta_e = 2\pi m$. A phase step of less than $\pi$ goes back to the same point; one of more than $\pi$ is pulled by the other, and the oscillator loses a whole cycle (*cycle slip*). A frequency step within the **lock-in range**, of the order of $2\zeta\omega_n$, locks at once; beyond it, the loop slips cycles until it has reached the right frequency (*pull-in*); beyond the range of the control voltage, $K_v u_{max}$, it never locks.

## Compute

The design and the small-signal step response (formula and simulation of (1) with $0.2$ µs steps), then the large steps: phase steps of $0.9\pi$ and $1.1\pi$, and frequency steps of 5, 20, 50, 100 kHz and 10 MHz (more than $K_vu_{max}$ = 5 MHz).

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Kd = 0.5;  Kv = 2*pi*1e6;  wn = 2*pi*1e4;  z = 1/sqrt(2);  umax = 5;  C = 10e-9;
t1 = Kd*Kv/wn^2;  t2 = 2*z/wn;
printf('tau1 = %.4f ms (R1 = %.1f kohm), tau2 = %.2f us (R2 = %.3f kohm)\n', t1*1e3, t1/C/1e3, t2*1e6, t2/C/1e3)
w = logspace(3, 6, 20000)*2*pi;  s = 1i*w;  H = (2*z*wn*s + wn^2)./(s.^2 + 2*z*wn*s + wn^2);
k3 = find(abs(H) < 2^-0.5, 1);
printf('closed loop: -3 dB at %.2f kHz (%.2f fn), peaking %.2f dB\n', w(k3)/2/pi/1e3, w(k3)/wn, 20*log10(max(abs(H))))
function e = pll(dphi, dw, n, Kd, Kv, t1, t2, umax)
  dt = 0.2e-6;  tho = 0;  vi = 0;  e = zeros(1, n);
  for k = 1:n
    thi = dphi + dw*(k - 1)*dt;
    e(k) = thi - tho;
    v = Kd*sin(e(k));  vi = vi + dt*v/t1;
    u = min(max(vi + t2/t1*v, -umax), umax);
    tho = tho + dt*Kv*u;
  end
end
n = 4000;  t = (0:n-1)*0.2e-6;  wd = wn*sqrt(1 - z^2);
yth = 1 - exp(-z*wn*t).*(cos(wd*t) - (z*wn/wd)*sin(wd*t));
ysm = 1 - pll(0.05, 0, n, Kd, Kv, t1, t2, umax)/0.05;
ovth = (max(yth) - 1)*100;  ovsm = (max(ysm) - 1)*100;
printf('overshoot of the phase step: formula %.2f %% at %.1f us, simulation %.2f %%\n', ovth, t(find(yth == max(yth), 1))*1e6, ovsm)
e1 = pll(0.9*pi, 0, 8000, Kd, Kv, t1, t2, umax);  e2 = pll(1.1*pi, 0, 8000, Kd, Kv, t1, t2, umax);
printf('phase step 0.9 pi: final error %.4f rad (%d cycles slipped); 1.1 pi: final error %.4f rad (%d cycles slipped)\n', e1(end), round(e1(end)/(2*pi)), e2(end), round(e2(end)/(2*pi)))
dfs = [5e3 20e3 50e3 100e3 10e6];  slips = zeros(1, 5);  ef = zeros(1, 5);  tail = zeros(1, 5);
for j = 1:5
  e = pll(0, 2*pi*dfs(j), 40000, Kd, Kv, t1, t2, umax);
  slips(j) = round(e(end)/(2*pi));  tail(j) = max(abs(e(end-3999:end) - e(end)));
  printf('frequency step %8.0f Hz: cycles slipped %d, peak error %.2f rad, error still moving in the last 0.8 ms: %s\n', dfs(j), slips(j), max(abs(e)), mat2str(tail(j) > 1e-3))
end
figure
plot(t*1e6, ysm, 'Color', blue, 'LineWidth', 2); hold on
plot(t*1e6, yth, 'Color', gray, 'LineWidth', 1.5, 'LineStyle', '--')
xlabel('time (us)'); ylabel('output phase / input step'); title('Small phase step: simulation and formula (2)'); legend('simulation', 'formula')
figure
plot((0:7999)*0.2e-6*1e6, e1/pi, 'Color', blue, 'LineWidth', 2); hold on
plot((0:7999)*0.2e-6*1e6, e2/pi, 'Color', orange, 'LineWidth', 2)
xlabel('time (us)'); ylabel('phase error / pi'); title('A step of 0.9 pi recovers, a step of 1.1 pi slips one cycle'); legend('0.9 pi', '1.1 pi')
```

```text
tau1 = 0.7958 ms (R1 = 79.6 kohm), tau2 = 22.51 us (R2 = 2.251 kohm)
closed loop: -3 dB at 20.59 kHz (2.06 fn), peaking 2.09 dB
overshoot of the phase step: formula 20.79 % at 35.4 us, simulation 20.87 %
phase step 0.9 pi: final error 0.0000 rad (0 cycles slipped); 1.1 pi: final error 6.2832 rad (1 cycles slipped)
frequency step     5000 Hz: cycles slipped 0, peak error 0.23 rad, error still moving in the last 0.8 ms: false
frequency step    20000 Hz: cycles slipped 0, peak error 1.01 rad, error still moving in the last 0.8 ms: false
frequency step    50000 Hz: cycles slipped 7, peak error 44.97 rad, error still moving in the last 0.8 ms: false
frequency step   100000 Hz: cycles slipped 69, peak error 435.74 rad, error still moving in the last 0.8 ms: false
frequency step 10000000 Hz: cycles slipped 79998, peak error 502642.26 rad, error still moving in the last 0.8 ms: true
```

![Figure 2](lesson.m_images/cell-004-1.png)

![Figure 3](lesson.m_images/cell-004-2.png)

With $\tau_1 = 0.796$ ms and $\tau_2 = 22.5$ µs (79.6 kΩ and 2.25 kΩ with 10 nF) the loop has a natural frequency of 10 kHz and a closed-loop bandwidth of 20.6 kHz, with 2.1 dB of peaking. A small phase step overshoots by 21 % at 35 µs; the simulation of the sine detector agrees with (2). A step of 0.9π returns to zero error; one of 1.1π ends at an error of exactly $2\pi$: the output has gained one full turn (one cycle slip). A frequency step of 5 kHz or 20 kHz locks with no slip; one of 50 kHz slips seven cycles, 100 kHz sixty-nine, before it pulls in; 10 MHz exceeds the 5 MHz that the control voltage can command, and the error never stops moving.

## Check

```matlab
assert(abs(t1 - 0.7958e-3) < 1e-7 && abs(t2 - 22.51e-6) < 1e-8, 'design')
assert(abs(w(k3)/wn - 2.06) < 0.02 && abs(20*log10(max(abs(H))) - 2.09) < 0.05, 'closed-loop bandwidth and peaking')
assert(abs(ovth - 20.79) < 0.05 && abs(ovsm/ovth - 1) < 0.03, 'overshoot (2) and simulation')
assert(round(e1(end)/(2*pi)) == 0 && abs(e1(end)) < 1e-6 && round(e2(end)/(2*pi)) == 1 && abs(e2(end) - 2*pi) < 1e-6, 'cycle slip')
assert(all(slips(1:2) == 0) && slips(3) >= 1 && slips(4) > slips(3) && tail(1) < 1e-6 && tail(4) < 1e-6 && tail(5) > 1, 'frequency steps')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A phase-locked loop is a control system whose plant is an integrator: with a PI filter the loop is of type 2 and follows a phase step or a frequency step with zero error. Its small-signal response is that of (2): natural frequency $\sqrt{K_dK_v/\tau_1}$, damping $\omega_n\tau_2/2$, an overshoot of 21 % and a bandwidth of 2.06 $f_n$ for $\zeta = 0.707$. The sine detector makes it nonlinear: more than $\pi$ of phase error slips a cycle, and frequency steps beyond $2\zeta\omega_n$ are acquired only after a number of slips that grows quickly with the step.

## Limits

- The phase detector is an ideal sine, with no ripple at twice the reference frequency; a real one (a multiplier or a charge pump with its dead zone) puts a ripple on the control voltage that modulates the oscillator, the *reference spur*, and a second pole in the filter must remove it.
- The oscillator is linear and noiseless. Its phase noise, shaped by the loop, is the main figure of merit of a synthesiser; this lesson does not treat noise.
- The simulation is Euler with a 0.2 µs step against 100 µs of period of $f_n$: accurate to a fraction of a per cent, enough for the numbers above.
- A dividing counter in the feedback (a frequency synthesiser) divides $K_v$ by the ratio $N$; $\omega_n$ and $\zeta$ follow from the same formulas with $K_dK_v/N$.

## Exercises

1. A divide-by-10 counter is put in the feedback. How do $\omega_n$ and $\zeta$ change, with the same filter?
2. What $\tau_2$ gives $\zeta = 1$ for the same $\omega_n$?
3. The VCO is changed to 2 MHz/V. What happens to $\omega_n$ with the same filter?

### Solutions

1. $K_dK_v \to K_dK_v/10$, so $\omega_n$ falls by $\sqrt{10}$ to $3.16$ kHz-equivalent ($2\pi\cdot3.16$ kHz) and $\zeta = \omega_n\tau_2/2$ falls by the same factor: 0.224, a loop that rings much more. $\tau_2$ must be increased by $\sqrt{10}$ to restore $\zeta$.
2. $\tau_2 = 2\zeta/\omega_n = 2/(2\pi\cdot10^4) = 31.8$ µs.
3. $\omega_n \propto \sqrt{K_v}$ rises by $\sqrt2$ to 14.1 kHz, and $\zeta$ too, to 1.0.
