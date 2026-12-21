# 5.4 Rectifiers

**Question.** 12 V of alternating voltage must feed a 100 Ω load with direct current. How big must the capacitor be?

**You need:** [chapter 5.3](../03-newtons-method/lesson.m.md) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md). **You get:** half wave, bridge, ripple and the diode current peaks.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $v_s$ | 50 Hz sine, amplitude $\hat V$ | 17 V (12 V rms) |
| $C$ | reservoir capacitor | 2200 µF |
| $R_L$ | load | 100 Ω |
| $\Delta V$ | ripple, peak to peak | |

```matlab
schematic({
  'acsource 0,3 0,0 @left v_s'
  'diode 0,3 3,3 D'
  'capacitor 3,3 3,0 @left C'
  'resistor 5,3 5,0 R_L'
  'wire 3,3 5,3'
  'wire 0,0 5,0'
}, 'Half-wave rectifier')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

```matlab
schematic({
  'acsource 0,3.8 0,2.6 @left v_s'
  'wire 0,3.8 3,3.8'
  'wire 0,2.6 5,2.6'
  'diode 3,3.8 3,6 @left D_1'
  'diode 5,2.6 5,6 D_2'
  'diode 3,0 3,3.8 @left D_3'
  'diode 5,0 5,2.6 D_4'
  'wire 3,6 9,6'
  'wire 3,0 9,0'
  'capacitor 7,6 7,0 @left C'
  'resistor 9,6 9,0 R_L'
}, 'Bridge rectifier: two diodes conduct at a time')
```

![Figure 2](lesson.m_images/cell-003-1.svg)

## Equations

### Half wave

The diode conducts only when the source is above the capacitor. The output peak is $\hat V - V_D$ (one diode drop). Between peaks the capacitor alone feeds the load:

$$v(t) = V_p\,e^{-(t - t_p)/(R_L C)} \tag{1}$$

With a small ripple, one peak per period $T = 1/f$:

$$\Delta V \approx \frac{I_L}{f C}, \qquad I_L \approx \frac{V_p}{R_L} \tag{2}$$

### Bridge

Both half waves are used: **two** diode drops, but two peaks per period,

$$\Delta V \approx \frac{I_L}{2 f C} \tag{3}$$

### Where the recharge starts

The capacitor meets the source again when

$$V_p\,e^{-(t-t_p)/(R_LC)} = \lvert v_s(t)\rvert - V_D \tag{4}$$

which we solve numerically. All the charge lost in a half period comes back in the short time between that instant and the next peak: the diode current is a narrow, tall pulse.

## Compute

```matlab
Vhat = 17;  f = 50;  C = 2200e-6;  RL = 100;
half   = circuit_tran({'V1 a 0 sin(0,17,50)', 'D1 a p', 'C1 p 0 2200u', 'R1 p 0 100'}, 2e-5, 0.1);
bridge = circuit_tran({'V1 a b sin(0,17,50)', 'D1 a p', 'D2 b p', 'D3 0 a', 'D4 0 b', 'C1 p 0 2200u', 'R1 p 0 100'}, 2e-5, 0.1);
vh = half.v(strcmp('p', half.nodes), :);
vb = bridge.v(strcmp('p', bridge.nodes), :);
late = half.t > 0.06;
rippleH = max(vh(late)) - min(vh(late));
rippleB = max(vb(late)) - min(vb(late));
printf('half wave: peak %.2f V, ripple %.2f V\n', max(vh(late)), rippleH)
printf('bridge:    peak %.2f V, ripple %.2f V\n', max(vb(late)), rippleB)
```

```text
half wave: peak 16.20 V, ripple 1.31 V
bridge:    peak 15.38 V, ripple 0.60 V
```

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure; hold on
plot(1000*half.t, Vhat*abs(sin(2*pi*f*half.t)), 'Color', [0.7 0.7 0.7])
plot(1000*half.t, vh, 'Color', orange, 'LineWidth', 2)
plot(1000*bridge.t, vb, 'Color', blue, 'LineWidth', 2)
legend('|source|', 'half wave', 'bridge', 'Location', 'south'); xlabel('time (ms)'); ylabel('V'); title('Output voltage')
```

![Figure 3](lesson.m_images/cell-007-1.png)

```matlab
i = bridge.current(strcmp('D1', bridge.names), :);
il = bridge.voltage(strcmp('R1', bridge.names), :)/RL;
figure; hold on
plot(1000*bridge.t(late), i(late), 'Color', blue, 'LineWidth', 2)
plot(1000*bridge.t(late), il(late), 'Color', orange, 'LineWidth', 2)
legend('one diode', 'load'); xlabel('time (ms)'); ylabel('current (A)'); title('The diode works in short pulses')
printf('peak diode current %.2f A, load current %.3f A\n', max(i(late)), mean(il(late)))
```

```text
peak diode current 2.58 A, load current 0.151 A
```

![Figure 4](lesson.m_images/cell-008-1.png)

## Check

**A second model**, by hand: constant drop, (1) and (4). **And** conservation of charge: over one period the capacitor gets back what it gives, so the two conducting paths together deliver the average load current.

```matlab
tau = RL*C;
function r = model(Vp, Vd, Vhat, f, tau, halves)
  tp = 1/(4*f);
  g = @(t) Vp*exp(-(t - tp)/tau) - (Vhat*abs(sin(2*pi*f*t)) - Vd);
  next = tp + 1/(halves*f);
  t1 = fzero(g, [next - 1/(4*f), next]);
  r = Vp - Vp*exp(-(t1 - tp)/tau);
end
mh = model(max(vh(late)), Vhat - max(vh(late)), Vhat, f, tau, 1);
mb = model(max(vb(late)), Vhat - max(vb(late)), Vhat, f, tau, 2);
printf('hand model: %.2f V and %.2f V\n', mh, mb)
assert(abs(mh/rippleH - 1) < 0.15, 'half wave model')
assert(abs(mb/rippleB - 1) < 0.15, 'bridge model')

period = bridge.t > 0.08 & bridge.t <= 0.1;
i2 = bridge.current(strcmp('D2', bridge.names), :);
assert(abs(mean(i(period) + i2(period))/mean(il(period)) - 1) < 0.01, 'charge')
disp('all checks passed')
```

```text
hand model: 1.32 V and 0.63 V
all checks passed
```

### Answer

With 2200 µF and a bridge the ripple is well under a volt on about 15 V; a half-wave circuit needs about twice the capacitance for the same ripple.

## Limits

- **A real transformer has resistance** that lowers the peaks and lengthens the pulses.
- **The first charge** draws a much larger current than the steady pulses.
- **Capacitors have series resistance** that heats with the ripple current.

## Exercises

1. Estimate (3) for our bridge.
2. Capacitance for 0.2 V ripple?
3. Reverse voltage that a diode of the half-wave circuit must stand?

### Solutions

```matlab
I = max(vb(late))/RL;
printf('1.  %.2f V (an upper estimate)\n', I/(2*f*C))
printf('2.  about %.0f uF\n', 1e6*I/(2*f*0.2))
printf('3.  %.1f V, about twice the amplitude\n', max(vh(late) - Vhat*sin(2*pi*f*half.t(late))))
```

```text
1.  0.70 V (an upper estimate)
2.  about 7690 uF
3.  32.5 V, about twice the amplitude
```

## Summary

- Capacitor holds the peak, discharges exponentially between peaks.
- $\Delta V \approx I/(fC)$, or $I/(2fC)$ for a bridge.
- Diode currents are pulses many times the load current.

**Next:** [chapter 5.5](../05-zener-clippers-clamps-leds/lesson.m.md) uses diodes to shape and protect.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on power supplies.
