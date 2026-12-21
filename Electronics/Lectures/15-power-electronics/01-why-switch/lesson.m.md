# 15.1 Why switch

**Question.** How can 24 V become 12 V without losing half the power as heat?

**You need:** [chapter 5.7](../../05-diodes/07-workshop-a-linear-power-supply/lesson.m.md). **You get:** the efficiency of a linear regulator against that of an ideal switch.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | input | 24 V |
| $V_o$ | wanted output | 12 V |
| $I$ | load current | 2 A |
| $R_{on}$ | switch resistance | 50 mΩ |

```matlab
schematic({
  'vsource 0,2 0,0 @left V_{in}'
  'switch 0,2 2,2 S'
  'box 2,2 4,2 filter'
  'wire 4,2 6,2'
  'resistor 6,2 6,0 R'
  'wire 0,0 6,0'
}, 'A switch, a filter that keeps the average, a load')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

A **linear regulator** drops the difference across a transistor that carries the whole current:

$$P_{loss} = (V_{in} - V_o)I, \qquad \eta = \frac{V_o}{V_{in}} \tag{1}$$

A **switch** is either open (no current) or closed (no voltage): ideally it loses nothing. Closed for a fraction $D$ of each period, its average output is

$$\bar v = D\,V_{in} \tag{2}$$

With an on-resistance the only loss left is $D R_{on}I^2$. A filter passes the average to the load.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Vin = 24;  Vo = 12;  I = 2;  Ron = 0.05;
linearLoss = (Vin - Vo)*I
linearEff = Vo/Vin
D = (Vo + Ron*I)/Vin
switchLoss = D*Ron*I^2
switchEff = Vo*I/(Vo*I + switchLoss)
```

```text
linearLoss = 24
linearEff = 0.5000
D = 0.5042
switchLoss = 0.1008
switchEff = 0.9958
```

```matlab
T = 10e-6;  t = linspace(0, 3*T, 3000);
v = Vin*(mod(t, T) < D*T);
figure; plot(1e6*t, v, 'Color', orange, 'LineWidth', 2); hold on; plot(1e6*t, mean(v)*ones(size(t)), '--', 'Color', blue, 'LineWidth', 2)
ylim([-2 26]); xlabel('time (us)'); ylabel('V'); title('The switch node and its average'); legend('switch node', 'average')
Vout = Vo:1:Vin-2;
figure; plot(Vout, 100*Vout/Vin, 'Color', orange, 'LineWidth', 2); hold on; plot(Vout, 100*Vout./(Vout + (Vout + Ron*I)/Vin*Ron*I), 'Color', blue, 'LineWidth', 2)
xlabel('output voltage (V)'); ylabel('efficiency (%)'); legend('linear', 'switching', 'Location', 'southeast')
```

![Figure 2](lesson.m_images/cell-007-1.png)

![Figure 3](lesson.m_images/cell-007-2.png)

## Check

The average of the switched wave is $DV_{in}$, and the switching solution loses a small fraction of the linear one.

```matlab
assert(abs(mean(v) - D*Vin) < 0.05, '(2)')
assert(switchLoss < linearLoss/100, 'losses')
assert(linearEff == 0.5 && switchEff > 0.99, 'efficiency')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

By switching: the transistor is never at high voltage and high current at once. The price is a filter and the noise of switching.

## Limits

- **Ideal switching** here: real transitions cost energy (chapter 15.2).
- A linear regulator remains the quiet choice for small drops.

## Exercises

1. Heat sink power for a linear 24 V to 5 V at 1 A?
2. Duty cycle for 5 V?
3. Why not a resistive divider?

### Solutions

```matlab
printf('1.  %d W\n', (24 - 5)*1)
printf('2.  %.3f\n', 5/24)
printf('3.  it loses even more, and the output moves with the load\n')
```

```text
1.  19 W
2.  0.208
3.  it loses even more, and the output moves with the load
```

## Summary

- Switch plus filter: voltage conversion without inherent loss.

**Next:** [chapter 15.2](../02-real-switches/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
