# 5.7 Workshop: a linear power supply

**Question.** From a 12 V transformer we want a steady 9 V at 100 mA. What must each part stand, and where does the power go?

**You need:** [chapter 5.4](../04-rectifiers/lesson.m.md) and [chapter 5.5](../05-zener-clippers-clamps-leds/lesson.m.md). **You get:** a complete supply, its ripple and its power budget.

## The circuit

Transformer (a sine of 17 V amplitude with 1 Ω), bridge, capacitor, Zener reference, and a transistor that follows the reference. The transistor is the subject of part 6; here we only need two facts: its emitter sits about 0.7 V below its base (a little more at large current), and the base takes about one hundredth of the load current.

| Symbol | Meaning | Value |
|---|---|---|
| $C$ | reservoir | 2200 µF |
| $R_Z$ | feeds the Zener | 470 Ω |
| $V_Z$ | Zener voltage | 9.8 V |
| $R_L$ | load | 91 Ω |

```matlab
schematic({
  'vsource 0,4 0,-0.5 @left v_{raw}'
  'wire 0,4 6,4'
  'resistor 3,4 3,2 @left R_Z'
  'zener 3,-0.5 3,2 D_Z'
  'wire 3,2 5,2'
  'npn 6,2'
  'wire 6,3 6,4'
  'wire 6,1 8,1'
  'resistor 8,1 8,-0.5 R_L'
  'wire 0,-0.5 8,-0.5'
}, 'Regulator: reference and follower')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Design, stage by stage

The raw voltage has peaks near $\hat V - 2V_D$ and a ripple

$$\Delta V \approx \frac{I}{2fC} \tag{1}$$

The output is

$$V_{out} \approx V_Z - V_{BE} \tag{2}$$

and it holds only while the raw voltage stays above $V_{out}$ by a margin, at its **lowest** point.

### Power

$$P_{out} = V_{out} I_L, \qquad P_T \approx (\overline V_{raw} - V_{out})\,I_L, \qquad \eta = \frac{P_{out}}{P_{in}} \tag{3}$$

A linear regulator burns the voltage it does not deliver.

## Compute

The whole circuit in time, 0.2 s.

```matlab
net = {'V1 s b sin(0,17,50)', 'R9 s a 1', 'D1 a p', 'D2 b p', 'D3 0 a', 'D4 0 b', 'C1 p 0 2200u', ...
       'R1 p z 470', 'D5 0 z bv=9.8 ibv=10m', 'Q1 p z o npn bf=100', 'R2 o 0 91'};
r = circuit_tran(net, 5e-5, 0.2);
raw = r.v(strcmp('p', r.nodes), :);  vz = r.v(strcmp('z', r.nodes), :);  out = r.v(strcmp('o', r.nodes), :);
late = r.t > 0.18;                              % one period, steady state
printf('raw %.2f to %.2f V;  zener %.2f V;  output %.3f V with %.1f mV of ripple\n', ...
  min(raw(late)), max(raw(late)), mean(vz(late)), mean(out(late)), 1000*(max(out(late)) - min(out(late))))
```

```text
raw 14.34 to 14.73 V;  zener 9.80 V;  output 9.024 V with 2.3 mV of ripple
```

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure; hold on
plot(1000*r.t, raw, 'Color', orange, 'LineWidth', 1.5)
plot(1000*r.t, vz, 'Color', [0.55 0.55 0.55], 'LineWidth', 1.5)
plot(1000*r.t, out, 'Color', blue, 'LineWidth', 2)
legend('raw', 'reference', 'output', 'Location', 'southeast'); xlabel('time (ms)'); ylabel('V'); title('Three stages of the supply')
```

![Figure 2](lesson.m_images/cell-006-1.png)

### The power budget

For each two-terminal part the power is the mean of $v\,i$. For the transistor it is $v_{CE} i_C + v_{BE} i_B$.

```matlab
part = @(n) strcmp(n, r.names);
iz = r.current(part('D5'), :);                      % anode to cathode: negative in breakdown
ic = r.current(part('Q1'), :);
ib = r.current(part('R1'), :) + iz;                 % what the resistor gives minus what the zener takes
names = {'R2', 'R1', 'D5', 'D1', 'D2', 'D3', 'D4', 'R9', 'C1'};
P = zeros(size(names));
for k = 1:numel(names)
  w = r.voltage(part(names{k}), :).*r.current(part(names{k}), :);
  P(k) = mean(w(late));
end
wt = (raw - out).*ic + (vz - out).*ib;
Ptr = mean(wt(late));
ws = r.voltage(part('V1'), :).*r.current(part('V1'), :);
Pin = -mean(ws(late));
printf('load             %.3f W\ntransistor       %.3f W\nzener resistor   %.3f W\nzener            %.3f W\n', P(1), Ptr, P(2), P(3))
printf('bridge           %.3f W\nwinding          %.3f W\n', sum(P(4:7)), P(8))
total = sum(P) + Ptr;
printf('sum              %.3f W;  source %.3f W;  efficiency %.0f%%\n', total, Pin, 100*P(1)/Pin)
```

```text
load             0.895 W
transistor       0.542 W
zener resistor   0.048 W
zener            0.089 W
bridge           0.177 W
winding          0.067 W
sum              1.814 W;  source 1.814 W;  efficiency 49%
```

## Check

**Energy:** the source gives what the parts take (the capacitor gives back what it receives in a period). **Ripple:** against (1). **Output:** against (2).

```matlab
assert(abs(total/Pin - 1) < 0.02, 'energy')
load = mean(out(late))/91;
estimate = load/(2*50*2200e-6);
assert(max(raw(late)) - min(raw(late)) < 1.2*estimate, 'ripple')
vbe = mean(vz(late)) - mean(out(late));
assert(vbe > 0.6 && vbe < 0.85, '(2)')
assert(min(raw(late)) - mean(out(late)) > 2, 'headroom')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

About 9 V with millivolts of ripple from a raw voltage that moves by about half a volt. The transistor burns several hundred milliwatts and needs a package that can shed them; the diodes carry pulses of many times the load current; the capacitor must be rated above 17 V: take 25 V.

## Limits

- **No current limit**: a short circuit destroys the transistor.
- **The output drops a little with load**, because of $V_{BE}$ and the Zener slope. Feedback fixes it (chapter 9.2).
- **Mains tolerance**: at −10% the headroom shrinks; check the lowest case.
- **Mains wiring** is dangerous: use a certified adapter or transformer.

## Exercises

1. Raw voltage headroom at the lowest point?
2. Transistor power if the load draws 200 mA, roughly?
3. Why not take the output directly from the Zener?

### Solutions

```matlab
printf('1.  %.1f V\n', min(raw(late)) - mean(out(late)))
printf('2.  about %.1f W\n', 2*Ptr)
printf('3.  the Zener would have to stand the whole load current when the load is removed, and R_Z would need to carry it\n')
```

```text
1.  5.3 V
2.  about 1.1 W
3.  the Zener would have to stand the whole load current when the load is removed, and R_Z would need to carry it
```

## Summary

- Transformer, bridge, capacitor, reference, follower.
- Design for the lowest raw voltage and the hottest part.
- A linear supply is quiet and inefficient; part 15 does the opposite trade.

**End of part 5.** Part 6 is about transistors.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on power supplies.
