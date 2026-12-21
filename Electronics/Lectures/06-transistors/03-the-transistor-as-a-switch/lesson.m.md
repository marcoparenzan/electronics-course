# 6.3 The transistor as a switch

**Question.** A 5 V logic output, able to give a few milliamperes, must drive a 12 V relay. What resistor, and why the diode across the coil?

**You need:** [chapter 6.2](../02-characteristic-curves/lesson.m.md) and [chapter 2.4](../../02-circuits-with-memory/04-rl-and-the-voltage-kick/lesson.m.md). **You get:** the design of a saturated switch and protection from the inductive kick.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_c, L_c$ | coil | 240 Ω, 100 mH |
| $I_C$ | coil current | 50 mA |
| $R_B$ | base resistor | to choose |
| $\beta_{forced}$ | $I_C/I_B$ chosen for saturation | 10 |

```matlab
schematic({
  'vsource 0,4 0,-1.5 @left 12V'
  'wire 0,4 6,4'
  'inductor 4,4 4,2 @left L_c'
  'diode 6,2 6,4 D'
  'wire 4,2 6,2'
  'wire 4,2 4,1.5'
  'npn 4,0.5'
  'resistor 1.5,0.5 3,0.5 R_B'
  'wire 4,-0.5 4,-1.5'
  'vsource 1.5,0.5 1.5,-1.5 @right v_{in}'
  'wire 0,-1.5 4,-1.5'
}, 'Relay driver with flyback diode')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Do not rely on $\beta$: give ten times less gain than the transistor has.

$$I_B = \frac{I_C}{10}, \qquad R_B = \frac{V_{in} - 0.75}{I_B} \tag{1}$$

### Turning off

An inductor keeps its current (chapter 2.4). When the transistor opens, the current must go somewhere: without a path, the collector voltage rises until something breaks. With the diode the current circulates through it and decays with $L/R_c$, and the collector stops at $12 + 0.7$ V.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
IC = 12/240;  IB = IC/10;
RB = (5 - 0.75)/IB
base = {'V1 s 0 12', 'V2 in 0 pulse(0,5,0,5m,20m)', 'R1 in b 850', 'R2 s x 240', 'L1 x c 100m', 'C1 c 0 1n', 'Q1 c b 0 npn bf=150'};
with = circuit_tran([base, {'D1 c s'}], 1e-6, 8e-3);
without = circuit_tran(base, 1e-6, 8e-3);
vw = with.v(strcmp('c', with.nodes), :);  vo = without.v(strcmp('c', without.nodes), :);
printf('saturation voltage %.3f V;  peak with diode %.2f V;  without %.0f V\n', vw(find(with.t >= 4e-3, 1)), max(vw), max(vo))
```

```text
RB = 850
saturation voltage 0.066 V;  peak with diode 12.77 V;  without 499 V
```

```matlab
figure('Position', [0 0 620 600])
subplot(2,1,1); plot(1e3*with.t, vw, 'Color', blue, 'LineWidth', 2); ylabel('with diode (V)'); title('Collector voltage')
subplot(2,1,2); plot(1e3*without.t, vo, 'Color', orange, 'LineWidth', 1.5); ylabel('without (V)'); xlabel('time (ms)')
```

![Figure 2](lesson.m_images/cell-007-1.png)

## Check

**Spike without the diode:** all the coil energy goes into the 1 nF, so $\tfrac12 L I^2 \approx \tfrac12 C V^2$, an upper bound because the coil resistance takes a little. **On state:** saturated.

```matlab
I0 = max(with.current(strcmp('L1', with.names), :));
bound = I0*sqrt(0.1/1e-9)
assert(max(vo) < bound + 12 && max(vo) > 0.7*bound, 'energy')
assert(max(vw) < 13.2, 'clamped')
assert(vw(find(with.t >= 4e-3, 1)) < 0.2, 'saturated')
disp('all checks passed')
```

```text
bound = 497.2491
all checks passed
```

### Answer

About 850 Ω. The diode turns a spike of hundreds of volts into 0.7 V above the supply; without it the transistor would break down at its first switch-off.

## Limits

- **The diode slows the release** of the relay; a Zener in series speeds it up at the price of a higher voltage.
- **Saturation stores charge** and delays switching off; our model has no such delay.
- The real transistor breaks down before reaching the computed peak.

## Exercises

1. Power in the transistor when on?
2. Time for the coil current to fall with the diode, about?
3. $R_B$ from a 3.3 V output?

### Solutions

```matlab
printf('1.  %.1f mW\n', 1e3*vw(find(with.t >= 4e-3, 1))*IC)
printf('2.  about %.1f ms (three time constants)\n', 1e3*3*0.1/240)
printf('3.  %.0f ohm\n', (3.3 - 0.75)/IB)
```

```text
1.  3.3 mW
2.  about 1.2 ms (three time constants)
3.  510 ohm
```

## Summary

- A switch is saturated on purpose with forced beta.
- An inductive load needs a path for its current.

**Next:** [chapter 6.4](../04-biasing/lesson.m.md) holds a transistor in the middle.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on transistor switches and relays.
