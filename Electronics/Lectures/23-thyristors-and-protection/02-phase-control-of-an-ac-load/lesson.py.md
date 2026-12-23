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

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 230 V',
    'resistor 0,8 4,8 R_t',
    'capacitor 4,8 4,3 C',
    'diode 4,8 8,8 diac',
    'resistor 8,8 8,3 load',
    'wire 0,3 8,3',
    'ground 0,3',
], 'Phase control: the delay is set by the RC network that triggers the triac')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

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

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
V, f, R, N = 230.0, 50.0, 23.0, 3600
th = np.arange(N)*2*np.pi/N
pr = lambda a: 1 - a/np.pi + np.sin(2*a)/(2*np.pi)
cond = lambda a: ((th >= a) & (th < np.pi)) | (th >= np.pi + a)
vl = lambda a: np.sqrt(2)*V*np.sin(th)*cond(a)
print('alpha (deg)   P/Pmax formula   numeric   Vrms (V)   power (W)   PF')
for ad in (0, 45, 90, 135, 170):
    a = ad*np.pi/180; v = vl(a); Vr = np.sqrt(np.mean(v**2))
    print(f'{ad:8d}   {pr(a):12.4f}   {np.mean(v**2)/V**2:9.4f}   {Vr:8.1f}   {Vr**2/R:9.0f}   {np.sqrt(pr(a)):.3f}')
lo, hi = 0.0, np.pi
for j in range(60):
    mid = (lo + hi)/2
    if pr(mid) > 0.5: lo = mid
    else: hi = mid
ahalf = hi
print(f'half power at alpha = {ahalf*180/np.pi:.2f} deg ({1e3*ahalf/(2*np.pi*f):.2f} ms after the zero crossing)')
def thd(i):
    ss, f1 = 0.0, 0.0
    for k in range(1, 16, 2):
        ak = 2/N*np.sum(i*np.cos(k*th)); bk = 2/N*np.sum(i*np.sin(k*th))
        if k == 1: f1 = np.hypot(ak, bk)
        else: ss += ak**2 + bk**2
    return np.sqrt(ss)/f1
ic = vl(np.pi/2)/R
print(f'current THD at alpha = 90 deg: {100*thd(ic):.1f} %; at 45 deg: {100*thd(vl(np.pi/4)/R):.1f} %; at 0: {100*thd(vl(0)/R):.2f} %')
C, VB, w = 0.1e-6, 32.0, 2*np.pi*f
alpha_rc = lambda Rt: np.arctan(w*Rt*C) + np.arcsin(min(1.0, VB*np.sqrt(1 + (w*Rt*C)**2)/(np.sqrt(2)*V)))
for Rt in (20e3, 100e3, 200e3, 300e3):
    x = w*Rt*C; Vc = np.sqrt(2)*V/np.sqrt(1 + x**2)
    print(f'Rt = {Rt/1e3:3.0f} kohm: x = {x:.2f}, Vc pk {Vc:.1f} V, alpha = {alpha_rc(Rt)*180/np.pi:.1f} deg')
print(f'the triac never fires above Rt = {1e-3*np.sqrt((np.sqrt(2)*V/VB)**2 - 1)/(w*C):.0f} kohm (Vc pk < {VB:.0f} V)')
phi = np.pi/3; L = R*np.tan(phi)/w; Z = np.sqrt(R**2 + (w*L)**2)
ii = lambda t, a: np.sqrt(2)*V/Z*(np.sin(t - phi) - np.sin(a - phi)*np.exp(-(t - a)/np.tan(phi)))
def extinct(a):
    if a <= phi + 1e-9: return a + np.pi
    t, step = np.pi, 1e-4
    while ii(t, a) > 0 and t < 2*np.pi + a: t += step
    return t
for ad in (150, 120, 90, 70, 60, 45):
    a = ad*np.pi/180; b = extinct(a)
    print(f'RL load (phi = 60): alpha = {ad:3d} deg -> extinction {b*180/np.pi:.1f} deg, conduction {(b - a)*180/np.pi:.1f} deg' + ('  (continuous: control lost)' if a <= phi + 1e-9 else ''))
ang = np.linspace(0, np.pi, 200)
plt.figure()
plt.plot(ang*180/np.pi, pr(ang), color=BLUE, linewidth=2)
plt.plot(ang*180/np.pi, np.sqrt(np.maximum(pr(ang), 0)), color=ORANGE, linewidth=2)
plt.plot([ahalf*180/np.pi]*2, [0, 1], '--', color=GRAY)
plt.xlabel('firing angle (deg)'); plt.ylabel('P / Pmax, power factor'); plt.title('Power and power factor of a phase-controlled resistance'); plt.legend(['P / Pmax', 'power factor', 'half power'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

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

Half power is reached at exactly $\alpha$ = 90°, 5 ms after the zero crossing: 1151 W of the 2300 W, 163 V RMS on the load. At 45° the load still has 91 % of the power, at 135° 9 %. The power factor seen by the mains falls as $\sqrt{P/P_{max}}$: 0.71 at half power. The current is cut: at 90° its distortion is 62 % (the harmonics 3, 5, 7 ... of the 50 Hz), at 45° 24 %. The trigger network sets $\alpha$ through the phase of $v_C$: 100 kΩ gives 91° (about half power), 200 kΩ 120°, 300 kΩ 153°; above 322 kΩ the capacitor never reaches 32 V and the triac does not fire. With an inductive load of 60° the current goes on after the voltage has turned negative, until the extinction angle (233° for $\alpha$ = 90°), and when the firing angle is below 60° the current is continuous: the triac conducts all the time and the control has no effect.

## Check

```python
assert abs(pr(np.pi/2) - 0.5) < 1e-12 and abs(ahalf - np.pi/2) < 1e-9 and abs(pr(0) - 1) < 1e-12, 'power law'
vv = vl(np.pi/4); assert abs(np.mean(vv**2)/V**2 - pr(np.pi/4)) < 2e-3, 'numeric power matches (1)'
assert abs(100*thd(vl(np.pi/2)/R) - 62.2) < 0.3 and thd(vl(0)/R) < 1e-9, 'distortion'
assert abs(alpha_rc(100e3)*180/np.pi - 91.3) < 0.2 and alpha_rc(300e3) > alpha_rc(200e3) > alpha_rc(100e3), 'RC trigger'
assert abs(extinct(90*np.pi/180)*180/np.pi - 233.2) < 0.2 and abs(extinct(60*np.pi/180) - 60*np.pi/180 - np.pi) < 1e-9, 'extinction angle'
assert abs(ii(extinct(120*np.pi/180), 120*np.pi/180)) < 5e-3*np.sqrt(2)*V/Z, 'current is zero at the extinction angle'
print('all checks passed')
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
