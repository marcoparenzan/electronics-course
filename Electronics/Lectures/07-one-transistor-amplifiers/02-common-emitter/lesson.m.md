# 7.2 Common emitter

**Question.** How much does the four-resistor stage of chapter 6.4 amplify, and how large a signal can it deliver?

**You need:** [chapter 6.4](../../06-transistors/04-biasing/lesson.m.md) and [chapter 6.8](../../06-transistors/08-small-signal-models/lesson.m.md). **You get:** gain, input and output resistance and output swing of the basic voltage amplifier.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{CC}$ | supply | 12 V |
| $R_1, R_2, R_C, R_E$ | bias | 47 k, 10 k, 4.7 k, 1 kΩ |
| $R_s, R_L$ | source, load | 600 Ω, 47 kΩ |
| $\beta$ | | 150 |

```matlab
schematic({
  'vsource 0,5 0,0 @left V_{CC}'
  'wire 0,5 6,5'
  'resistor 4,5 4,2.5 @left R_1'
  'resistor 4,2.5 4,0 @left R_2'
  'capacitor 2,2.5 4,2.5 C_1'
  'acsource 2,2.5 2,0 @left v_s'
  'wire 4,2.5 5,2.5'
  'npn 6,2.5'
  'resistor 6,5 6,3.5 R_C'
  'resistor 6,1.5 6,0 @left R_E'
  'wire 6,1.5 7.5,1.5'
  'capacitor 7.5,1.5 7.5,0 C_E'
  'capacitor 6,3.5 8.5,3.5 C_2'
  'resistor 8.5,3.5 8.5,0 R_L'
  'wire 0,0 8.5,0'
}, 'Common-emitter stage with bypassed emitter resistor')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The capacitors are open for the bias and short for the signal. $C_E$ grounds the emitter for the signal while $R_E$ still stabilises the bias.

$$A_v = -g_m\,(R_C \parallel R_L), \qquad R_{in} = R_1\parallel R_2 \parallel r_\pi, \qquad R_{out} = R_C \tag{1}$$

Minus: the output falls when the input rises. From the source, multiply by $R_{in}/(R_{in}+R_s)$.

The collector can move up until the transistor cuts off, about $I_C (R_C\parallel R_L)$ above the operating point, and down until it saturates, about $V_{CE} - 0.2$ V.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
ce = @(extra) [{'V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', 'Q1 c b e npn bf=150'}, extra];
bias = circuit_dc(ce({'R4 e 0 1k'}));
ic = cur(bias,'Q1');  vc = at(bias,'c');  ve = at(bias,'e');  vb = at(bias,'b');
gm = ic/Vt;  rpi = 150/gm;
Rin = 1/(1/47e3 + 1/10e3 + 1/rpi);
Av = -gm/(1/4.7e3 + 1/47e3);
printf('IC = %.2f mA, VCE = %.2f V, gm = %.1f mA/V\n', 1e3*ic, vc - ve, 1e3*gm)
printf('Av = %.0f, from the source %.0f, Rin = %.2f kohm\n', Av, Av*Rin/(Rin + 600), Rin/1e3)
printf('swing: up %.1f V, down %.1f V\n', ic/(1/4.7e3 + 1/47e3), vc - ve - 0.2)
```

```text
IC = 1.36 mA, VCE = 4.25 V, gm = 52.6 mA/V
Av = -225, from the source -175, Rin = 2.12 kohm
swing: up 5.8 V, down 4.0 V
```

### A real signal, in time

The capacitors start at their bias voltages. 5 mV at 1 kHz.

```matlab
net = ce({'R4 e 0 1k', sprintf('C3 e 0 1000u ic=%.9g', ve), 'V2 s 0 sin(0,5m,1k)', 'R5 s x 600', ...
          sprintf('C1 x b 100u ic=%.9g', -vb), sprintf('C2 c o 100u ic=%.9g', vc), 'R6 o 0 47k'});
t = circuit_tran(net, 2e-6, 3e-3);
o = t.v(strcmp('o', t.nodes), :);  s = t.v(strcmp('s', t.nodes), :);
figure('Position', [0 0 620 560])
subplot(2,1,1); plot(1e3*t.t, 1e3*s, 'Color', orange, 'LineWidth', 2); ylabel('input (mV)'); title('Inverted and much larger')
subplot(2,1,2); plot(1e3*t.t, o, 'Color', blue, 'LineWidth', 2); ylabel('output (V)'); xlabel('time (ms)')
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

Small-signal analysis of the whole circuit against (1); the simulated amplitude against the gain.

```matlab
ac = circuit_ac(ce({'R4 e 0 1k', 'C3 e 0 10000u', 'V2 s 0 ac(1,0)', 'R5 s x 600', 'C1 x b 100u', 'C2 c o 100u', 'R6 o 0 47k'}), 1e3);
G = real(at(ac,'o'));
printf('solver gain %.1f\n', G)
assert(abs(G/(Av*Rin/(Rin + 600)) - 1) < 0.02, '(1)')
late = t.t > 2e-3;
assert(abs((max(o(late)) - min(o(late)))/10e-3/abs(G) - 1) < 0.05, 'time domain')
disp('all checks passed')
```

```text
solver gain -175.0
all checks passed
```

### Answer

A gain of about 175 from the source and a swing of a few volts, for only a few tens of millivolts at the input.

## Limits

- **The gain follows $I_C$ and temperature**, and the wave is already a little unsymmetrical (chapter 7.7).
- **Early effect** puts $r_o$ in parallel with $R_C$.
- **At high and low frequencies** the gain falls (part 8).

## Exercises

1. $A_v$ without load?
2. Largest input amplitude before the output clips?
3. $R_{in}$ if $\beta$ were 400?

### Solutions

```matlab
printf('1.  %.0f\n', -gm*4.7e3)
printf('2.  about %.0f mV (and very distorted)\n', 1e3*min(ic/(1/4.7e3 + 1/47e3), vc - ve - 0.2)/abs(G))
printf('3.  %.2f kohm\n', 1/(1/47e3 + 1/10e3 + gm/400)/1e3)
```

```text
1.  -247
2.  about 23 mV (and very distorted)
3.  3.96 kohm
```

## Summary

- Gain $-g_m(R_C\parallel R_L)$, set by the bias current.
- Input resistance is modest.

**Next:** [chapter 7.3](../03-emitter-degeneration/lesson.m.md) trades gain for predictability.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
