# 7.4 The emitter follower

**Question.** What use is an amplifier with a gain of one?

**You need:** [chapter 7.1](../01-what-an-amplifier-is/lesson.m.md) and [chapter 7.3](../03-emitter-degeneration/lesson.m.md). **You get:** a buffer: high input resistance, low output resistance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_E$ | emitter resistor | 2.2 kΩ |
| $R_s$ | source | 10 kΩ |
| $\beta$ | | 150 |

```matlab
schematic({
  'wire 0,4 3,4'
  'resistor 0,2 2,2 R_s'
  'npn 3,2'
  'wire 3,3 3,4'
  'resistor 3,1 3,-0.5 R_E'
}, 'Common collector: in at the base, out at the emitter')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The emitter follows the base one $v_{BE}$ below. With $g_m R_E \gg 1$:

$$A_v = \frac{g_m R_E}{1 + g_m R_E} \approx 1 \tag{1}$$

Seen from the source, the emitter resistance is multiplied by $\beta+1$; seen from the output, the source resistance is **divided** by it:

$$R_{ib} = r_\pi + (\beta+1)R_E, \qquad R_{out} = R_E \parallel \frac{r_\pi + R_s'}{\beta+1} \tag{2}$$

where $R_s'$ is the source in parallel with the bias resistors.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
stage = @(extra) [{'V1 v 0 12', 'R1 v b 100k', 'R2 b 0 100k', 'R3 e 0 2.2k', 'Q1 v b e npn bf=150'}, extra];
bias = circuit_dc(stage({}));
ie = at(bias,'e')/2.2e3;  gm = ie*150/151/Vt;  rpi = 150/gm;
Rsp = 1/(1/10e3 + 1/100e3 + 1/100e3);
Ri = 1/(2/100e3 + 1/(rpi + 151*2.2e3));
Ro = 1/(1/2.2e3 + 151/(rpi + Rsp));
printf('IE = %.2f mA;  Rin = %.1f kohm;  Rout = %.0f ohm\n', 1e3*ie, Ri/1e3, Ro)
```

```text
IE = 2.10 mA;  Rin = 43.5 kohm;  Rout = 65 ohm
```

### Measured with test sources

Gain from a source with no resistance, input current for $R_{in}$, and 1 A of test current into the output for $R_{out}$.

```matlab
a = circuit_ac(stage({'V2 s 0 ac(1,0)', 'C1 s b 100u'}), 1e3);
Av = real(at(a,'e'));  Rin = 1/abs(cur(a,'V2'));
o = circuit_ac(stage({'V2 s 0 0', 'R5 s x 10k', 'C1 x b 100u', 'I1 0 e ac(1,0)'}), 1e3);
Rout = abs(at(o,'e'));
printf('gain %.4f,  Rin %.1f kohm,  Rout %.1f ohm\n', Av, Rin/1e3, Rout)
```

```text
gain 0.9944,  Rin 43.5 kohm,  Rout 65.5 ohm
```

```matlab
RL = logspace(1, 5, 200);
figure; semilogx(RL, Av*RL./(RL + Rout), 'Color', blue, 'LineWidth', 2); hold on
semilogx(RL, RL./(RL + 10e3), 'Color', orange, 'LineWidth', 2)
legend('through the follower', 'source alone', 'Location', 'northwest'); xlabel('load (ohm)'); ylabel('fraction of the signal'); title('What a buffer buys')
```

![Figure 2](lesson.m_images/cell-009-1.png)

## Check

Measured values against (1) and (2).

```matlab
assert(abs(Av - gm*2.2e3/(1 + gm*2.2e3)) < 2e-3, '(1)')
assert(abs(Rin/Ri - 1) < 0.03, 'Rin')
assert(abs(Rout/Ro - 1) < 0.03, 'Rout')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

It draws little from the source and gives much to the load: here a 10 kΩ source drives a load as if it were about 65 Ω.

## Limits

- **It cannot pull down hard**: only $R_E$ discharges a capacitive load (chapter 8.8).
- **Offset of 0.65 V** between input and output.
- With capacitive loads a follower can oscillate.

## Exercises

1. $R_{out}$ from a source of 0 Ω?
2. Signal left at a 100 Ω load, with and without follower?
3. Why do the bias resistors limit $R_{in}$?

### Solutions

```matlab
printf('1.  %.1f ohm\n', 1/(1/2.2e3 + 151/rpi))
printf('2.  %.2f against %.3f\n', Av*100/(100 + Rout), 100/10100)
printf('3.  they are in parallel with the large resistance of the base: %.0f kohm at most\n', 50)
```

```text
1.  12.2 ohm
2.  0.60 against 0.010
3.  they are in parallel with the large resistance of the base: 50 kohm at most
```

## Summary

- Gain 1, current gain about $\beta$.
- $R_{out}$ is the source resistance divided by $\beta+1$, plus $1/g_m$.

**Next:** [chapter 7.5](../05-common-base-and-cascode/lesson.m.md) grounds the base instead.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
