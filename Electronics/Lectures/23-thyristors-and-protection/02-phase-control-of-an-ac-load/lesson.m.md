# 23.2 Phase control of an AC load

**Question.** A 2.3 kW heater on the 230 V mains is to be dimmed by turning on a triac late in each half cycle. What delay gives half the power? What does the control do to the current waveform and to the power factor? How does the delay come out of an RC network and a diac? And if the load is a motor (a resistance and an inductance), where does the control stop working?

**You need:** [chapter 23.1](../01-the-scr-and-the-latch/lesson.m.md), [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) and [chapter 15.14](../../15-power-electronics/14-three-phase-systems/lesson.m.md). **You get:** the power, the RMS voltage and the power factor as functions of the firing angle $\alpha$, the harmonics of the chopped current, the firing angle from an RC phase-shift network and a diac, and the extinction angle of an inductive load.

## The circuit

The mains, a triac (two SCRs back to back, or one SCR on a bridge) in series with the load, and the trigger network RC with a diac.

| Symbol | Meaning | Value |
|---|---|---|
| $V$, $f$ | mains (RMS), frequency | 230 V, 50 Hz |
| $R$ | resistive load (2.3 kW at full power) | 23 Ω |
| $R_t$, $C$ | trigger network | 20 kΩ to 330 kΩ, 0.1 µF |
| $V_B$ | diac breakover | 32 V |
| $L$ | inductive load | 127 mH (a phase of 60° at 50 Hz) |

The load, the trigger network and the breakover voltage are **chosen for the lesson**.

```matlab
schematic({
  'vsource 0,3 0,8 230 V'
  'resistor 0,8 4,8 R_t'
  'capacitor 4,8 4,3 C'
  'diode 4,8 8,8 diac'
  'resistor 8,8 8,3 load'
  'wire 0,3 8,3'
  'ground 0,3'
}, 'Phase control: the delay is set by the RC network that triggers the triac')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

**Resistive load.** With the triac fired at the angle $\alpha$ in every half cycle, the load voltage is $v = \sqrt2V\sin\theta$ for $\alpha \le \theta < \pi$ (and the same in the next half cycle), zero before:

$$V_{rms}^2 = V^2\left[1 - \frac{\alpha}{\pi} + \frac{\sin 2\alpha}{2\pi}\right],\qquad \frac{P}{P_{max}} = 1 - \frac{\alpha}{\pi} + \frac{\sin2\alpha}{2\pi} \tag{1}$$

and the power factor seen by the mains is $\mathrm{PF} = P/(V\,I_{rms}) = \sqrt{P/P_{max}}$.

**Harmonics.** The current is chopped: its Fourier components $a_k, b_k$ (odd $k$ only) give the distortion $\mathrm{THD} = \sqrt{\sum_{k\ge3}(a_k^2 + b_k^2)}\,/\sqrt{a_1^2 + b_1^2}$.

**RC trigger.** The capacitor voltage is the mains through $R_t$ and $C$: with $x = \omega R_tC$,

$$v_C = \frac{\sqrt2 V}{\sqrt{1 + x^2}}\sin(\theta - \varphi),\quad \varphi = \arctan x,\qquad \alpha = \varphi + \arcsin\frac{V_B}{V_{C,pk}} \tag{2}$$

(the first angle at which $v_C$ reaches the breakover of the diac); if $V_{C,pk} < V_B$ the triac never fires.

**RL load.** The current from the firing angle with $\varphi = \arctan(\omega L/R)$ and $Z = \sqrt{R^2 + \omega^2L^2}$:

$$i(\theta) = \frac{\sqrt2V}{Z}\left[\sin(\theta - \varphi) - \sin(\alpha - \varphi)\,e^{-(\theta - \alpha)/\tan\varphi}\right] \tag{3}$$

It ends at the **extinction angle** $\beta > \pi$ where $i = 0$. If $\alpha \le \varphi$ the current never stops before the next trigger: the load has full voltage whatever the setting, and control is lost.

## Compute

The power against the angle, the harmonics, the trigger network and the inductive load.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
V = 230;  f = 50;  R = 23;  N = 3600;
th = (0:N-1)*2*pi/N;
pr = @(a) 1 - a/pi + sin(2*a)/(2*pi);
cond = @(a) (th >= a & th < pi) | (th >= pi + a);
vl = @(a) sqrt(2)*V*sin(th).*cond(a);
printf('alpha (deg)   P/Pmax formula   numeric   Vrms (V)   power (W)   PF\n')
for ad = [0 45 90 135 170]
  a = ad*pi/180;  v = vl(a);  Vr = sqrt(mean(v.^2));
  printf('%8d   %12.4f   %9.4f   %8.1f   %9.0f   %.3f\n', ad, pr(a), mean(v.^2)/V^2, Vr, Vr^2/R, sqrt(pr(a)))
end
lo = 0;  hi = pi;
for j = 1:60
  mid = (lo + hi)/2;
  if pr(mid) > 0.5, lo = mid; else hi = mid; end
end
ahalf = hi;
printf('half power at alpha = %.2f deg (%.2f ms after the zero crossing)\n', ahalf*180/pi, 1e3*ahalf/(2*pi*f))
function r = thd(i, th)
  N = length(i);  ss = 0;  f1 = 0;
  for k = 1:2:15
    ak = 2/N*sum(i.*cos(k*th));  bk = 2/N*sum(i.*sin(k*th));
    if k == 1, f1 = sqrt(ak^2 + bk^2); else ss = ss + ak^2 + bk^2; end
  end
  r = sqrt(ss)/f1;
end
ic = vl(pi/2)/R;
printf('current THD at alpha = 90 deg: %.1f %%; at 45 deg: %.1f %%; at 0: %.2f %%\n', 100*thd(ic, th), 100*thd(vl(pi/4)/R, th), 100*thd(vl(0)/R, th))
C = 0.1e-6;  VB = 32;  w = 2*pi*f;
alpha_rc = @(Rt) atan(w*Rt*C) + asin(min(1, VB*sqrt(1 + (w*Rt*C)^2)/(sqrt(2)*V)));
for Rt = [20e3 100e3 200e3 300e3]
  x = w*Rt*C;  Vc = sqrt(2)*V/sqrt(1 + x^2);
  printf('Rt = %3.0f kohm: x = %.2f, Vc pk %.1f V, alpha = %.1f deg\n', Rt/1e3, x, Vc, alpha_rc(Rt)*180/pi)
end
printf('the triac never fires above Rt = %.0f kohm (Vc pk < %d V)\n', 1e-3*sqrt((sqrt(2)*V/VB)^2 - 1)/(w*C), VB)
phi = pi/3;  L = R*tan(phi)/w;  Z = sqrt(R^2 + (w*L)^2);
ii = @(t, a) sqrt(2)*V/Z*(sin(t - phi) - sin(a - phi)*exp(-(t - a)/tan(phi)));
function b = extinct(ii, a, phi)
  lo = pi;  hi = 2*pi + a;
  if a <= phi + 1e-9, b = a + pi; return; end
  t = pi;  step = 1e-4;
  while ii(t, a) > 0 && t < 2*pi + a, t = t + step; end
  b = t;
end
for ad = [150 120 90 70 60 45]
  a = ad*pi/180;  b = extinct(ii, a, phi);
  note = '';
  if a <= phi + 1e-9, note = '  (continuous: control lost)'; end
  printf('RL load (phi = 60): alpha = %3d deg -> extinction %.1f deg, conduction %.1f deg%s\n', ad, b*180/pi, (b - a)*180/pi, note)
end
ang = linspace(0, pi, 200);
figure
plot(ang*180/pi, pr(ang), 'Color', blue, 'LineWidth', 2); hold on
plot(ang*180/pi, sqrt(max(pr(ang), 0)), 'Color', orange, 'LineWidth', 2)
plot([ahalf ahalf]*180/pi, [0 1], '--', 'Color', gray)
xlabel('firing angle (deg)'); ylabel('P / Pmax, power factor'); title('Power and power factor of a phase-controlled resistance'); legend('P / Pmax', 'power factor', 'half power')
```

```text
alpha (deg)   P/Pmax formula   numeric   Vrms (V)   power (W)   PF
       0         1.0000      1.0000      230.0        2300   1.000
      45         0.9092      0.9094      219.3        2092   0.953
      90         0.5000      0.5006      162.7        1151   0.707
     135         0.0908      0.0911       69.4         210   0.301
     170         0.0011      0.0011        7.6           3   0.033
half power at alpha = 90.00 deg (5.00 ms after the zero crossing)
current THD at alpha = 90 deg: 62.2 %; at 45 deg: 24.4 %; at 0: 0.00 %
Rt =  20 kohm: x = 0.63, Vc pk 275.4 V, alpha = 38.8 deg
Rt = 100 kohm: x = 3.14, Vc pk 98.7 V, alpha = 91.3 deg
Rt = 200 kohm: x = 6.28, Vc pk 51.1 V, alpha = 119.7 deg
Rt = 300 kohm: x = 9.42, Vc pk 34.3 V, alpha = 152.8 deg
the triac never fires above Rt = 322 kohm (Vc pk < 32 V)
RL load (phi = 60): alpha = 150 deg -> extinction 204.9 deg, conduction 54.9 deg
RL load (phi = 60): alpha = 120 deg -> extinction 221.9 deg, conduction 101.9 deg
RL load (phi = 60): alpha =  90 deg -> extinction 233.2 deg, conduction 143.2 deg
RL load (phi = 60): alpha =  70 deg -> extinction 238.2 deg, conduction 168.2 deg
RL load (phi = 60): alpha =  60 deg -> extinction 240.0 deg, conduction 180.0 deg  (continuous: control lost)
RL load (phi = 60): alpha =  45 deg -> extinction 225.0 deg, conduction 180.0 deg  (continuous: control lost)
```

![Figure 2](lesson.m_images/cell-004-1.png)

Half power is reached at exactly $\alpha$ = 90°, 5 ms after the zero crossing: 1151 W of the 2300 W, 163 V RMS on the load. At 45° the load still has 91 % of the power, at 135° 9 %. The power factor seen by the mains falls as $\sqrt{P/P_{max}}$: 0.71 at half power. The current is cut: at 90° its distortion is 62 % (the harmonics 3, 5, 7 ... of the 50 Hz), at 45° 24 %. The trigger network sets $\alpha$ through the phase of $v_C$: 100 kΩ gives 91° (about half power), 200 kΩ 120°, 300 kΩ 153°; above 322 kΩ the capacitor never reaches 32 V and the triac does not fire. With an inductive load of 60° the current goes on after the voltage has turned negative, until the extinction angle (233° for $\alpha$ = 90°), and when the firing angle is below 60° the current is continuous: the triac conducts all the time and the control has no effect.

## Check

```matlab
assert(abs(pr(pi/2) - 0.5) < 1e-12 && abs(ahalf - pi/2) < 1e-9 && abs(pr(0) - 1) < 1e-12, 'power law')
vv = vl(pi/4);  assert(abs(mean(vv.^2)/V^2 - pr(pi/4)) < 2e-3, 'numeric power matches (1)')
assert(abs(100*thd(vl(pi/2)/R, th) - 62.2) < 0.3 && thd(vl(0)/R, th) < 1e-9, 'distortion')
assert(abs(alpha_rc(100e3)*180/pi - 91.3) < 0.2 && alpha_rc(300e3) > alpha_rc(200e3) && alpha_rc(200e3) > alpha_rc(100e3), 'RC trigger')
assert(abs(extinct(ii, 90*pi/180, phi)*180/pi - 233.2) < 0.2 && abs(extinct(ii, 60*pi/180, phi) - 60*pi/180 - pi) < 1e-9, 'extinction angle')
assert(abs(ii(extinct(ii, 120*pi/180, phi), 120*pi/180)) < 5e-3*sqrt(2)*V/Z, 'current is zero at the extinction angle')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Delaying the firing in each half cycle cuts a slice off the sine: the power is $1 - \alpha/\pi + \sin2\alpha/2\pi$ of the full one, exactly half at $\alpha$ = 90°, and the price is paid on the mains side: the current is non-sinusoidal (62 % of distortion at half power) and the power factor is $\sqrt{P/P_{max}}$. The delay comes from the phase of an RC network charged from the mains until the diac fires, from about 40° to 150° with the values of the lesson. With a resistive load the current stops when the voltage does; with an inductive load it goes on past the zero up to the extinction angle, the conduction becomes longer and below $\alpha = \varphi$ the control is lost.

## Limits

- The equations use an ideal switch: the trigger takes microseconds, the on-state drop (1 to 2 V) is neglected, and the holding current must be exceeded at the end of every half cycle (chapter 23.1).
- A real RC trigger has a hysteresis: the diac discharges the capacitor on firing, so the next half cycle starts from a different charge (the "flyback" of dimmers); it is cured with a second RC section.
- The harmonics of the chopped current are limited by standards, and the sudden steps in the current radiate noise at radio frequency: a dimmer needs a choke and a capacitor as a filter.
- Phase control suits resistive loads (lamps, heaters) and universal motors; it is not suitable for loads with a capacitor input (a switching supply) or for fluorescent lamps with a magnetic ballast.
- A zero-crossing (burst) control avoids the distortion for slow loads such as a heater: whole half cycles are passed or skipped.

## Exercises

1. At what angle is the power 25 % of the maximum?
2. At $\alpha$ = 135° what is the load voltage (RMS) and the power factor?
3. With a load angle $\varphi$ = 30° what is the smallest $\alpha$ that still gives control?

### Solutions

1. Solve $1 - \alpha/\pi + \sin2\alpha/2\pi = 0.25$: $\alpha \approx 113.8°$.
2. $P/P_{max} = 0.0908$: $V_{rms} = 230\sqrt{0.0908} = 69.3$ V, power factor $= \sqrt{0.0908} = 0.30$.
3. The control exists for $\alpha > \varphi$: 30°. Below it the current is continuous and the triac conducts all the time.
