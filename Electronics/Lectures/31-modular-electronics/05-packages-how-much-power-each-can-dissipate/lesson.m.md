# 31.5 Packages: how much power each one can dissipate

**Question.** The same regulator or transistor is sold in several packages, from a SOT-23 the size of a grain of rice to a TO-220 on a heatsink. A part's electrical limits are the same in each; what changes is how much heat it can get rid of. How much power can each package take at 50 °C ambient, which ones survive a linear regulator dropping 5 V to 3.3 V at 300 mA, and how much does copper on the board help?

**You need:** [lesson 15.16](../../15-power-electronics/16-heat/lesson.m.md) (the thermal circuit) and [lesson 31.1](../01-reading-a-datasheet-limits-derating-and-spread/lesson.m.md) (limits and derating). **You get:** the maximum power of six packages from their junction-to-ambient resistance, the junction temperature of the regulator in each, the copper area a DPAK needs, and the derating line of each package against the ambient.

## The circuit

A linear regulator takes 5 V and gives 3.3 V at 300 mA; it dissipates the difference. Its junction may reach 125 °C; the air around the board is at 50 °C at most. Each package is described by its junction-to-ambient thermal resistance $\theta_{JA}$ on a typical board, or by its pieces when a heatsink is used.

| Package | $\theta_{JA}$ (K/W) |
|---|---|
| SOT-23 (minimum pads) | 250 |
| SOIC-8 | 120 |
| SOT-223 (on 1 cm² of copper) | 70 |
| DPAK (on 2.5 cm² of copper) | 60 |
| TO-220, free air | 62 |
| TO-220 on a heatsink: $\theta_{JC}$ + $\theta_{CS}$ + $\theta_{SA}$ | 2 + 0.5 + 8 |
| DPAK against copper area: 1, 2.5, 6.5 cm² | 80, 60, 45 |

The values are **chosen for the lesson**, in the range found in datasheets; the real ones depend on the board.

## Equations

Heat flows from the junction to the air through a thermal resistance, like current through a resistor (lesson 15.16):

$$T_J = T_A + P\,\theta_{JA} \tag{1}$$

so the most a package can dissipate is

$$P_{max} = \frac{T_{J,max} - T_A}{\theta_{JA}} \tag{2}$$

which falls in a straight line to zero at $T_A = T_{J,max}$: the derating curve. With a heatsink the resistances add in series, $\theta_{JA} = \theta_{JC} + \theta_{CS} + \theta_{SA}$.

The regulator dissipates $P = (V_{in} - V_{out})I$.

## Compute

```matlab
TJ = 125; TA = 50; P = (5 - 3.3)*0.3;
names = {'SOT-23', 'SOIC-8', 'SOT-223', 'DPAK', 'TO-220 free air', 'TO-220 + heatsink'};
th = [250 120 70 60 62 2 + 0.5 + 8];
printf('regulator loss: %.2f W\n', P)
disp('package            theta (K/W)  P max at 50 C (W)  junction at 0.51 W (C)  verdict')
for i = 1:6
  Tj = TA + P*th(i);
  if Tj <= TJ, s = 'fits'; else, s = 'too hot'; end
  printf('%-17s  %-11.1f  %-17.2f  %-22.1f  %s\n', names{i}, th(i), (TJ - TA)/th(i), Tj, s)
end
disp('DPAK against copper area')
Acu = [1 2.5 6.5]; thd = [80 60 45];
for i = 1:3
  printf('%.1f cm2: P max %.2f W, junction at 0.51 W %.1f C\n', Acu(i), (TJ - TA)/thd(i), TA + P*thd(i))
end
printf('current a SOT-23 regulator can give from 5 V to 3.3 V at 50 C: %.0f mA\n', (TJ - TA)/250/(5 - 3.3)*1e3)
Ta = linspace(0, 125, 100);
figure
plot(Ta, (TJ - Ta)/250, 'Color', [0.55 0.55 0.55], 'LineWidth', 2)
hold on
plot(Ta, (TJ - Ta)/70, 'Color', [0.922 0.408 0.204], 'LineWidth', 2)
plot(Ta, (TJ - Ta)/10.5, 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
plot([0 125], [P P], '--', 'Color', [0.55 0.55 0.55], 'LineWidth', 1)
xlabel('ambient temperature (C)'), ylabel('maximum power (W)')
title('Derating: SOT-23 (gray), SOT-223 (orange), TO-220 on heatsink (blue); regulator loss dashed')
```

```text
regulator loss: 0.51 W
package            theta (K/W)  P max at 50 C (W)  junction at 0.51 W (C)  verdict
SOT-23             250.0        0.30               177.5                   too hot
SOIC-8             120.0        0.62               111.2                   fits
SOT-223            70.0         1.07               85.7                    fits
DPAK               60.0         1.25               80.6                    fits
TO-220 free air    62.0         1.21               81.6                    fits
TO-220 + heatsink  10.5         7.14               55.4                    fits
DPAK against copper area
1.0 cm2: P max 0.94 W, junction at 0.51 W 90.8 C
2.5 cm2: P max 1.25 W, junction at 0.51 W 80.6 C
6.5 cm2: P max 1.67 W, junction at 0.51 W 73.0 C
current a SOT-23 regulator can give from 5 V to 3.3 V at 50 C: 176 mA
```

![Figure 1](lesson.m_images/cell-002-1.png)

Dropping 5 V to 3.3 V at 300 mA costs **0.51 W**. At 50 °C a SOT-23 can dissipate only 0.30 W: with the regulator its junction would reach **177 °C**, so it fails. A SOIC-8 would run at 111 °C (0.62 W allowed), a SOT-223 on 1 cm² of copper at **86 °C**, a DPAK or a TO-220 in free air near 81 °C, a TO-220 on an 8 K/W heatsink at 55 °C (7.1 W allowed). Copper matters as much as the package: a DPAK goes from 0.94 W on 1 cm² to 1.67 W on 6.5 cm². A SOT-23 regulator from 5 V to 3.3 V at 50 °C is limited to **176 mA**.

## Check

```matlab
P = 1.7*0.3;
assert(abs(P - 0.51) < 1e-12 && abs(50 + P*250 - 177.5) < 1e-9, 'SOT-23 too hot')
assert(abs(75/70 - 1.071) < 0.001 && abs(50 + P*70 - 85.7) < 1e-9, 'SOT-223')
assert(abs(75/10.5 - 7.14) < 0.01 && abs(75/250/1.7 - 0.176) < 0.001, 'heatsink and SOT-23 current')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The current a part can carry is often limited not by its silicon but by its package: the heat must leave through a thermal resistance, and the junction rises $P\theta_{JA}$ above the air. A SOT-23 is good for a few hundred milliwatts, a SOIC for half a watt or so, a SOT-223 or a DPAK for one to two watts if the board gives them copper to spread into, a TO-220 for more only with a heatsink. So the choice of package comes from the power budget: compute the loss, the worst ambient and the allowed junction temperature, then pick the package and the copper. The datasheet's $\theta_{JA}$ is measured on a specified test board; on a small, crowded board the real figure is often worse, so a margin of 20–30 °C is prudent. When no package fits, the answer is to dissipate less: a switching regulator instead of a linear one (lesson 28.9).

## Limits

- $\theta_{JA}$ is a single number for a steady state; short pulses see the much smaller transient thermal impedance (lesson 15.16).
- Parts close together heat each other; the ambient of a part is the air inside the box near it, not the room.
- The copper area figures are typical; the number of layers, vias under the tab and the airflow change them a lot.
- The derating line assumes the same allowed junction temperature at all ambients; reliability is better with a lower one (every 10 °C roughly halves the life of many parts).
- The regulator's own quiescent current and the input voltage tolerance (5 V ± 5 %) add to the loss.

## Exercises

1. What current can a SOT-223 regulator give from 5 V to 3.3 V at 50 °C?
2. A regulator drops 12 V to 5 V at 1 A in a TO-220 at 50 °C: what heatsink is needed?
3. What can a SOIC-8 dissipate at 85 °C?

### Solutions

1. $1.07/1.7 = 0.63$ A.
2. 7 W needs $\theta_{JA} \le 75/7 = 10.7$ K/W, so $\theta_{SA} \le 10.7 - 2.5 = 8.2$ K/W.
3. $40/120 = 0.33$ W.
