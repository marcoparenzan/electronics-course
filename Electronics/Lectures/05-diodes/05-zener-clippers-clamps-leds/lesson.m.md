# 5.5 Zener, clippers, clamps, LEDs

**Question.** How do we hold a voltage still, cut it off, shift it, or make light with a diode?

**You need:** [chapter 5.4](../04-rectifiers/lesson.m.md). **You get:** four small circuits and the estimate behind each.

## The circuits

| Symbol | Meaning | Value |
|---|---|---|
| $V_Z$ | breakdown (Zener) voltage | 5.1 V |
| $R_S$ | series resistor of the regulator | 220 Ω |
| $R_L$ | load | 1 kΩ |
| $V_F$ | forward voltage of the LED | about 1.9 V |

```matlab
schematic({
  'vsource 0,3 0,0 @left V'
  'resistor 0,3 3,3 R_S'
  'zener 3,0 3,3 D_Z'
  'resistor 5,3 5,0 R_L'
  'wire 3,3 5,3'
  'wire 0,0 5,0'
}, 'Zener regulator')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

```matlab
schematic({
  'vsource 0,3 0,0 @left V'
  'resistor 0,3 3,3 R'
  'led 3,3 3,0 D'
  'wire 3,0 0,0'
}, 'An LED and its resistor')
```

![Figure 2](lesson.m_images/cell-003-1.svg)

## Equations

### Zener

In breakdown the voltage stays near $V_Z$ whatever the current. The resistor sets the total current and the load takes its share:

$$I_Z = \frac{V - V_Z}{R_S} - \frac{V_Z}{R_L} \tag{1}$$

Regulation is lost when $I_Z$ would be negative, that is below

$$V_{min} = V_Z\left(1 + \frac{R_S}{R_L}\right) \tag{2}$$

### LED

$$R = \frac{V - V_F}{I} \tag{3}$$

### Clipper

Two diodes back to back across the output conduct beyond about $\pm 0.6$ V: the output cannot exceed it.

### Clamp

A capacitor in series and a diode to ground: the capacitor charges once to the negative peak, and from then on the whole signal rides above $-V_D$:

$$v_{out} \approx v_{in} + \hat V - V_D \tag{4}$$

## Compute

### The regulator, over a range of supplies

```matlab
VZ = 5.1;  RS = 220;  RL = 1e3;
V = linspace(3, 12, 91);
out = zeros(size(V));  iz = zeros(size(V));
for k = 1:numel(V)
  r = circuit_dc({sprintf('V1 a 0 %g', V(k)), 'R1 a z 220', 'D1 0 z bv=5.1 ibv=5m', 'R2 z 0 1k'});
  out(k) = r.v(strcmp('z', r.nodes));
  iz(k) = -r.current(strcmp('D1', r.names));
end
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure; hold on
plot(V, out, 'Color', blue, 'LineWidth', 2)
plot(V, V*RL/(RS + RL), ':', 'Color', orange, 'LineWidth', 1.5)
xlabel('supply (V)'); ylabel('output (V)'); title('Zener regulator'); legend('output', 'divider alone', 'Location', 'southeast')
at8 = out(find(V >= 8, 1));
printf('from 8 V to 12 V the output moves by %.0f mV\n', 1000*(out(end) - at8))
```

```text
from 8 V to 12 V the output moves by 30 mV
```

![Figure 3](lesson.m_images/cell-006-1.png)

### LED, clipper, clamp

```matlab
Vt = 8.617333262e-5*300;
r = circuit_dc({'V1 a 0 5', 'R1 a d 330', 'D1 d 0 is=1e-18 n=2'});
vf = r.v(strcmp('d', r.nodes));  il = r.current(strcmp('D1', r.names));
printf('LED: %.2f V, %.1f mA with 330 ohm\n', vf, 1000*il)

clip = circuit_tran({'V1 a 0 sin(0,5,1k)', 'R1 a o 1k', 'D1 o 0', 'D2 0 o'}, 2e-6, 2e-3);
clamp = circuit_tran({'V1 a 0 sin(0,5,1k)', 'C1 a o 1u', 'D1 0 o', 'R1 o 0 100k'}, 2e-6, 5e-3);
vc = clip.v(strcmp('o', clip.nodes), :);  vk = clamp.v(strcmp('o', clamp.nodes), :);
```

```text
LED: 1.90 V, 9.4 mA with 330 ohm
```

```matlab
figure('Position', [0 0 620 620])
subplot(2,1,1); hold on
plot(1000*clip.t, 5*sin(2*pi*1000*clip.t), 'Color', orange)
plot(1000*clip.t, vc, 'Color', blue, 'LineWidth', 2); ylabel('clipper (V)'); title('Clipper above, clamp below')
subplot(2,1,2); hold on
plot(1000*clamp.t, 5*sin(2*pi*1000*clamp.t), 'Color', orange)
plot(1000*clamp.t, vk, 'Color', blue, 'LineWidth', 2); ylabel('clamp (V)'); xlabel('time (ms)')
```

![Figure 4](lesson.m_images/cell-009-1.png)

## Check

Each simulated result against its estimate.

```matlab
k = find(V >= 9, 1);
assert(abs(iz(k) - ((V(k) - out(k))/RS - out(k)/RL)) < 1e-9, '(1)')
assert(abs(out(end) - VZ) < 0.1, 'zener voltage')
assert(abs(out(1) - V(1)*RL/(RS + RL)) < 1e-3, 'below (2) it is a divider')
assert(abs(il - (5 - vf)/330) < 1e-9, '(3)')
assert(abs(il - 1e-18*(exp(vf/(2*Vt)) - 1)) < 1e-7, 'LED law')
assert(max(abs(vc)) < 0.8, 'clip')
late = clamp.t > 3e-3;
assert(min(vk(late)) > -0.8 && min(vk(late)) < -0.3 && abs(max(vk(late)) - min(vk(late)) - 10) < 0.2, 'clamp')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A Zener in breakdown holds 5.1 V; diodes back to back limit a signal to about ±0.65 V; a capacitor and one diode move a signal upwards; an LED needs only a resistor chosen from (3).

## Limits

- **A Zener regulator wastes current** also with no load; see chapter 5.7.
- **The Zener voltage depends on temperature and current.**
- **LEDs of different colours** have different $V_F$; never connect one straight to a supply.

## Exercises

1. Lowest supply for regulation with our values?
2. Resistor for 5 mA in the LED from 12 V?
3. Power in the Zener at 12 V with no load?

### Solutions

```matlab
printf('1.  %.2f V\n', VZ*(1 + RS/RL))
printf('2.  about %.0f ohm\n', (12 - vf)/5e-3)
printf('3.  %.0f mW\n', 1000*VZ*(12 - VZ)/RS)
```

```text
1.  6.22 V
2.  about 2020 ohm
3.  160 mW
```

## Summary

- Breakdown gives a reference voltage.
- Forward conduction limits and clamps.
- An LED is set by its series resistor.

**Next:** [chapter 5.6](../06-small-signals/lesson.m.md) treats a diode as a resistor, for small changes.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on diode circuits.
