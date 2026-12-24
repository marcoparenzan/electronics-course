# 24.6 Many LEDs: series strings, parallel strings and current sharing

**Question.** A lamp has twelve white LEDs on a 12 V supply. How many go in series, which resistor sets the current, how much does the current move when the supply goes from 11 V to 14 V, and why must parallel strings never share one resistor?

**You need:** [lesson 24.2](../02-driving-leds/lesson.m.md) (driving one LED) and [lesson 5.8](../../05-diodes/08-diode-models-compared/lesson.m.md) (the piecewise model of a diode). **You get:** the resistor and the efficiency of strings of 1 to 3 LEDs, the current against the supply voltage, the sharing of two LEDs with different forward voltages connected in parallel with and without their own resistors, and the comparison with a constant-current driver.

## The circuit

A 12 V supply (11 V to 14 V in a car or with a cheap adapter) feeds strings of white LEDs, each modelled as a drop $V_0$ in series with a small resistance $r$.

| Symbol | Meaning | Value |
|---|---|---|
| $V_0$ | LED threshold | 2.8 V (spread ±0.05 V between parts) |
| $r$ | LED dynamic resistance | 10 Ω |
| $I$ | design current | 20 mA (so $V_F = 3.0$ V) |
| supply | | 12 V nominal, 11 V to 14 V |
| driver | linear constant current | 20 mA, needs 0.5 V of headroom |

The values are **chosen for the lesson**.

## Equations

A string of $n$ LEDs and a resistor $R$ on the supply $V$ carries

$$I = \frac{V - nV_0}{R + nr} \tag{1}$$

and $R = (V - nV_F)/I$ sets the design current. The efficiency (power in the LEDs over power from the supply) is about $nV_F/V$; the sensitivity to the supply is

$$\frac{dI}{dV} = \frac{1}{R + nr} \tag{2}$$

so a string with more LEDs and a smaller resistor is efficient but sensitive.

**Two LEDs in parallel** with thresholds $V_{0a}$ and $V_{0b}$ and no resistor of their own share the current in proportion to the difference: $I_a - I_b = (V_{0b} - V_{0a})/r$. With a resistor $R_s$ in each, the difference shrinks to $(V_{0b} - V_{0a})/(r + R_s)$.

## Compute

```matlab
V0 = 2.8;  r = 10;  I = 0.02;  VF = V0 + r*I;
disp('n   R (ohm)   efficiency (%)   I at 11 V (mA)   I at 14 V (mA)   change (%)')
for n = 1:3
  R = (12 - n*VF)/I;
  i11 = (11 - n*V0)/(R + n*r);  i14 = (14 - n*V0)/(R + n*r);
  printf('%-2d  %-8.0f  %-15.1f  %-15.2f  %-15.2f  %.0f\n', n, R, 100*n*VF/12, i11*1e3, i14*1e3, 100*(i14 - i11)/I)
end
disp(' ')
Va = 2.75;  Vb = 2.85;  Itot = 0.04;
Ia = (Itot + (Vb - Va)/r)/2;  Ib = Itot - Ia;
printf('two LEDs in parallel, no resistors, 40 mA total: %.1f mA and %.1f mA\n', Ia*1e3, Ib*1e3)
Rs = 47;
Ia = (Itot + (Vb - Va)/(r + Rs))/2;  Ib = Itot - Ia;
printf('with 47 ohm each: %.1f mA and %.1f mA\n', Ia*1e3, Ib*1e3)
disp(' ')
disp('constant-current driver for 3 LEDs at 20 mA:')
for Vs = [11 12 14]
  printf('supply %2d V: current 20 mA, efficiency %.1f %%, driver dissipates %.0f mW\n', Vs, 100*3*VF/Vs, (Vs - 3*VF)*I*1e3)
end
printf('the driver regulates down to %.1f V\n', 3*VF + 0.5)
Vv = linspace(10, 15, 100);
figure
for n = 1:3
  R = (12 - n*VF)/I;
  ii = max(0, (Vv - n*V0)/(R + n*r));
  c = {[0.55 0.55 0.55], [0.922 0.408 0.204], [0.165 0.471 0.839]};
  plot(Vv, ii*1e3, 'Color', c{n}, 'LineWidth', 2)
  hold on
end
xlabel('supply (V)'), ylabel('LED current (mA)')
title('Strings of 1 (gray), 2 (orange), 3 (blue) LEDs set to 20 mA at 12 V')
```

```text
n   R (ohm)   efficiency (%)   I at 11 V (mA)   I at 14 V (mA)   change (%)
1   450       25.0             17.83            24.35            33
2   300       50.0             16.88            26.25            47
3   150       75.0             14.44            31.11            83
 
two LEDs in parallel, no resistors, 40 mA total: 25.0 mA and 15.0 mA
with 47 ohm each: 20.9 mA and 19.1 mA
 
constant-current driver for 3 LEDs at 20 mA:
supply 11 V: current 20 mA, efficiency 81.8 %, driver dissipates 40 mW
supply 12 V: current 20 mA, efficiency 75.0 %, driver dissipates 60 mW
supply 14 V: current 20 mA, efficiency 64.3 %, driver dissipates 100 mW
the driver regulates down to 9.5 V
```

![Figure 1](lesson.m_images/cell-002-1.png)

One LED with 450 Ω uses 25 % of the power; two with 300 Ω 50 %; three with **150 Ω 75 %**. But the more efficient string is the more sensitive one: from 11 V to 14 V the current of one LED moves from 17.83 to 24.35 mA (33 % of the design current), of three LEDs from **14.44 to 31.11 mA** (83 %). Two LEDs connected straight in parallel, with thresholds 0.1 V apart, split 40 mA into **25.0 and 15.0 mA**; with 47 Ω in each branch the split is 20.9 and 19.1 mA. A linear constant-current driver keeps 20 mA for any supply above 9.5 V, with an efficiency of 81.8 % at 11 V, 75.0 % at 12 V and 64.3 % at 14 V (it dissipates 40 to 100 mW).

## Check

```matlab
assert(abs(VF - 3.0) < 1e-12 && abs((12 - 3*VF)/I - 150) < 1e-9, 'resistor')
assert(abs((14 - 3*V0)/(150 + 3*r)*1e3 - 31.11) < 0.005 && abs((11 - 3*V0)/(150 + 3*r)*1e3 - 14.44) < 0.005, 'supply')
assert(abs((Itot + (Vb - Va)/r)/2*1e3 - 25.0) < 1e-9, 'parallel without resistors')
assert(abs((Itot + (Vb - Va)/(r + 47))/2*1e3 - 20.88) < 0.005, 'parallel with resistors')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Put as many LEDs in series as the lowest supply allows with some headroom (three white LEDs on 12 V), because the same current passes through all of them and the resistor wastes less; but remember that the resistor is also the only thing that *regulates*, and a small resistor regulates badly: the current of a string of three changes by 83 % of its value over a supply of 11–14 V. Parallel strings must each have their own resistor (or their own current source): LEDs with slightly different thresholds in parallel do not share the current, and the one with the lowest threshold takes more, warms, lowers its threshold further and takes even more. A constant-current driver fixes the current and the brightness; a linear one does not save power, a switching one (part 15) does.

## Limits

- The LED model is linear; the real characteristic is exponential at low current and its threshold falls by about 2 mV/K, which makes the thermal runaway of parallel LEDs worse.
- The spread of the threshold (±0.05 V here) depends on the batch; manufacturers sort LEDs into bins of forward voltage and colour.
- Brightness is not proportional to the current at high current (efficiency droop), and the colour of white LEDs shifts with the current.
- The supply of a car has transients far beyond 14 V (load dump, lesson 23.4) that the resistor alone does not stop.
- Dimming by PWM keeps the colour constant and is the usual method; it is not computed here.

## Exercises

1. Which resistor sets 20 mA in a string of two LEDs on 9 V, and what current flows at 8 V?
2. Two strings of three LEDs on 12 V with their own 150 Ω: what is the total current and power from the supply?
3. What headroom does the constant-current driver have at 11 V with three LEDs?

### Solutions

1. $R = (9 - 6)/0.02 = 150\ \Omega$; at 8 V, $I = (8 - 5.6)/(150 + 20) = 14.1$ mA.
2. 40 mA and 0.48 W.
3. $11 - 9 = 2$ V, well above the 0.5 V it needs.
