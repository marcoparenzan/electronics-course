# 14.6 Tone controls

**Question.** How can one potentiometer boost or cut the bass and leave the rest alone?

**You need:** [chapter 10.3](../../10-operational-amplifiers/03-integrator-and-differentiator/lesson.m.md) and [chapter 4.7](../../04-poles-zeros-and-frequency-response/07-bode-plots-putting-the-pieces-together/lesson.m.md). **You get:** the Baxandall circuit solved for every knob position.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| bass | pot, end resistors, capacitors | 100 kΩ, 10 kΩ, 47 nF |
| treble | pot, capacitors, wiper resistor | 100 kΩ, 3.3 nF, 3.3 kΩ |
| $x$ | knob position | 0.02 to 0.98 |

```matlab
schematic({
  'terminal 0,3 @left in'
  'box 0,3 3,3 Z_1'
  'wire 3,3 4,3'
  'wire 4,3 4,4.5'
  'box 4,4.5 7,4.5 Z_2'
  'wire 7,4.5 7,2.5'
  'opamp 5.5,2.5'
  'wire 4,2 4,1'
  'ground 4,1'
  'wire 7,2.5 9,2.5'
  'terminal 9,2.5 @right out'
}, 'Inverting amplifier whose two impedances move with the knob')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The network is placed between input and output, with the wipers to the virtual ground. The potentiometer divides itself between $Z_1$ and $Z_2$, so that

$$H(j\omega) = -\frac{Z_2(x)}{Z_1(x)}, \qquad Z_1(x) = Z_2(1-x) \tag{1}$$

Two consequences: with the knob in the middle $|H| = 1$, and turning by the same amount on the other side gives the exact inverse,

$$H(x)\,H(1-x) = 1 \tag{2}$$

For the **bass**, capacitors across the two halves of the pot short it at high frequency, so it acts only at low ones. For the **treble**, series capacitors open the branch at low frequency. (With both networks on the same amplifier (2) holds when both knobs are mirrored together.)

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
net = @(x, y) {'V1 i 0 ac(1,0)', ...
  'R1 i a 10k', sprintf('R2 a w %.9g', 100e3*x), sprintf('R3 w b %.9g', 100e3*(1-x)), 'R4 b o 10k', 'C1 a w 47n', 'C2 w b 47n', 'R5 w m 10k', ...
  'C3 i c 3.3n', sprintf('R6 c v %.9g', 100e3*y), sprintf('R7 v d %.9g', 100e3*(1-y)), 'C4 d o 3.3n', 'R8 v m 3.3k', ...
  'E1 o 0 0 m 1e7'};
f = logspace(1, log10(20000), 300);
function H = resp(net, x, y, f)
  c = circuit_ac(net(x, y), f);
  H = c.v(strcmp('o', c.nodes), :);
end
```

```matlab
knob = [0.02 0.25 0.5 0.75 0.98];
figure('Position', [0 0 620 560])
subplot(2,1,1); semilogx(f, 20*log10(abs(resp(net, knob(1), 0.5, f))), 'Color', blue, 'LineWidth', 1.5); hold on
for k = 2:5, semilogx(f, 20*log10(abs(resp(net, knob(k), 0.5, f))), 'Color', blue, 'LineWidth', 1.5); end
ylabel('bass (dB)'); title('Five positions of each knob')
subplot(2,1,2); semilogx(f, 20*log10(abs(resp(net, 0.5, knob(1), f))), 'Color', orange, 'LineWidth', 1.5); hold on
for k = 2:5, semilogx(f, 20*log10(abs(resp(net, 0.5, knob(k), f))), 'Color', orange, 'LineWidth', 1.5); end
ylabel('treble (dB)'); xlabel('frequency (Hz)')
bassRange = 20*log10(abs(resp(net, 0.02, 0.5, 20)))
trebleRange = 20*log10(abs(resp(net, 0.5, 0.02, 18000)))
```

```text
bassRange = 17.5360
trebleRange = 14.1220
```

![Figure 2](lesson.m_images/cell-007-1.png)

## Check

The middle position is flat, mirrored positions are inverses, and each control leaves the other end of the band almost alone.

```matlab
assert(max(abs(abs(resp(net, 0.5, 0.5, f)) - 1)) < 1e-3, 'flat')
assert(max(abs(resp(net, 0.2, 0.7, f).*resp(net, 0.8, 0.3, f) - 1)) < 1e-3, '(2)')
assert(abs(bassRange) > 12 && abs(trebleRange) > 10, 'range')
assert(abs(20*log10(abs(resp(net, 0.02, 0.5, 18000)))) < 3 && abs(20*log10(abs(resp(net, 0.5, 0.02, 20)))) < 3, 'independent')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The capacitors make the pot matter only in one part of the band, and the symmetry of the circuit makes boost and cut mirror images.

## Limits

- **The two controls interact** a little around 1 kHz.
- Pots with logarithmic or linear tracks change the feel, not the curves.

## Exercises

1. Gain at mid-knob?
2. Response at $x = 0.3$ knowing that at 0.7?
3. Why is it called active?

### Solutions

```matlab
printf('1.  -1: unity, inverted\n')
printf('2.  its reciprocal\n')
printf('3.  the network is in the feedback of an amplifier: it can boost, not only cut\n')
```

```text
1.  -1: unity, inverted
2.  its reciprocal
3.  the network is in the feedback of an amplifier: it can boost, not only cut
```

## Summary

- Symmetric network in feedback: symmetric boost and cut.

**Next:** [chapter 14.7](../07-digital-filters/lesson.m.md).

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
