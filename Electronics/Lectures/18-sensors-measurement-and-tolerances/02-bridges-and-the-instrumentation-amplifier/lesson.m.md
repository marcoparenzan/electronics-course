# 18.2 Bridges and the instrumentation amplifier

**Question.** A strain gauge changes its resistance by one part in a thousand, and it sits in a circuit whose two output wires carry 2.5 V of common voltage and a volt of mains hum. How do I turn the gauge into a signal a converter can read, and how much of the common voltage reaches the output?

**You need:** [chapter 10.2](../../10-operational-amplifiers/02-sum-difference-instrumentation/lesson.m.md) and [chapter 1.4](../../01-circuits-constant-in-time/04-series-parallel-voltage-divider/lesson.m.md). **You get:** the output of the Wheatstone bridge for one, two and four active elements, its nonlinearity, the common-mode gain of a difference stage built with resistors of finite tolerance, and why the first stage of an instrumentation amplifier improves the rejection by its gain.

## The circuit

Four resistors form two dividers fed by the same excitation voltage; the signal is the difference between the two midpoints, and **both midpoints sit near half the excitation**: that is the common voltage. In the *quarter bridge* one arm is the sensor, $R(1+x)$.

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | nominal arm | 350 Ω |
| $x$ | relative change of the sensor, $\Delta R/R$ | $10^{-3}$ (a gauge factor of 2 at 500 µstrain) |
| $V_{ex}$ | excitation | 5 V |
| $G$ | gain of the first stage of the amplifier | to be chosen |
| $\varepsilon$ | tolerance of the resistors of the difference stage | 0.1 % |

```matlab
schematic({
  'terminal 0,7 @left V_{ex}'
  'wire 0,7 2,7'
  'wire 2,7 6,7'
  'resistor 2,7 2,5 R'
  'resistor 6,7 6,5 R'
  'dot 2,5'
  'dot 6,5'
  'resistor 2,5 2,2.5 R'
  'resistor 6,5 6,2.5 R(1+x)'
  'wire 2,2.5 2,1.5'
  'wire 6,2.5 6,1.5'
  'wire 2,1.5 6,1.5'
  'ground 4,1.5'
  'wire 2,5 0.5,5'
  'terminal 0.5,5 @left V_A'
  'wire 6,5 7.5,5'
  'terminal 7.5,5 @right V_B'
}, 'The quarter bridge')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The left midpoint is $V_A = V_{ex}/2$. With the sensor on the **lower** arm of the right divider, $V_B = V_{ex}\,\dfrac{R(1+x)}{R + R(1+x)} = V_{ex}\,\dfrac{1+x}{2+x}$. The signal is

$$V_d = V_B - V_A = V_{ex}\,\frac{x}{2\,(2 + x)} \;\approx\; \frac{V_{ex}\,x}{4} \tag{1}$$

The approximation is the exact result multiplied by $1 + x/2$: for small $x$ the bridge is linear, for large $x$ (a platinum resistance sensor over a wide range) it is not. With **two active arms of opposite sign** in the same divider, or four in a full bridge, the output is linear, and larger:

$$V_d^{half} = \frac{V_{ex}\,x}{2}, \qquad V_d^{full} = V_{ex}\,x \tag{2}$$

The amplifier takes $V_A$ and $V_B$. Its output is $V_o = A_d V_d + A_c V_c$, with the difference $V_d = V_B - V_A$ and the common voltage $V_c = (V_A + V_B)/2$, which is 2.5 V here. A difference stage with resistors $R_1$ (input) and $R_2$ (feedback) on one side, $R_3$ and $R_4$ on the other, has

$$K_+ = \frac{R_4}{R_3 + R_4}\,\frac{R_1 + R_2}{R_1}, \quad K_- = \frac{R_2}{R_1}, \quad A_d = \frac{K_+ + K_-}{2}, \quad A_c = K_+ - K_- \tag{3}$$

With perfectly matched resistors $A_c = 0$. With a tolerance $\varepsilon$ the worst case of $A_c$ has $|A_c| \approx 2\varepsilon$ for unity gain, and the rejection is

$$\mathrm{CMRR} = 20\log_{10}\left|\frac{A_d}{A_c}\right| \tag{4}$$

In an instrumentation amplifier a first stage of gain $G$ for the difference and **1 for the common voltage** precedes the difference stage. The first stage multiplies $A_d$ by $G$ and leaves $A_c$ alone, so the total rejection is $G$ times larger: $+20\log_{10}G$ dB.

## Compute

The gains (3) and, for a given tolerance, the worst of the sixteen combinations of $\pm\varepsilon$ on the four resistors.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vex = 5;
function [Ad, Ac] = dgain(R1, R2, R3, R4)
  Kp = R4*(R1 + R2)/((R3 + R4)*R1);
  Km = R2/R1;
  Ad = (Kp + Km)/2;
  Ac = Kp - Km;
end
function [Ad, Ac] = worst(tol)
  R = 10e3;  best = -1;
  for a = [-1 1]
    for b = [-1 1]
      for c = [-1 1]
        for d = [-1 1]
          [ad, ac] = dgain(R*(1 + tol*a), R*(1 + tol*b), R*(1 + tol*c), R*(1 + tol*d));
          if abs(ac) > best
            best = abs(ac);  Ad = ad;  Ac = ac;
          end
        end
      end
    end
  end
end
```

### One, two or four active arms

The output (1)-(2) for three sizes of $x$, with the excess of the linear approximation $V_{ex}x/4$ over the exact quarter-bridge output, and the two curves.

```matlab
xs = [1e-3 1e-2 1e-1];
for j = 1:3
  x = xs(j);
  printf('x = %5.3f: quarter %8.3f mV (linear %8.3f mV, excess %.2f %%), half %8.3f mV, full %8.3f mV\n', x, 1000*Vex*x/(2*(2 + x)), 1000*Vex*x/4, 100*(x/2), 1000*Vex*x/2, 1000*Vex*x)
end
x = linspace(0, 0.5, 100);
figure
plot(x, 1000*Vex*x./(2*(2 + x)), 'Color', blue, 'LineWidth', 2); hold on
plot(x, 1000*Vex*x/4, 'Color', gray, 'LineWidth', 1.5)
xlabel('x = \Delta R / R'); ylabel('bridge output (mV)'); title('A quarter bridge is linear only for small changes'); legend('exact (1)', 'linear Vex x / 4')
```

```text
x = 0.001: quarter    1.249 mV (linear    1.250 mV, excess 0.05 %), half    2.500 mV, full    5.000 mV
x = 0.010: quarter   12.438 mV (linear   12.500 mV, excess 0.50 %), half   25.000 mV, full   50.000 mV
x = 0.100: quarter  119.048 mV (linear  125.000 mV, excess 5.00 %), half  250.000 mV, full  500.000 mV
```

![Figure 2](lesson.m_images/cell-007-1.png)

### Rejection against tolerance and gain

The common-mode rejection (4) for three resistor tolerances and for a first stage of gain 1, 10, 100 and 1000.

```matlab
tols = [1e-2 1e-3 1e-4];  Gs = [1 10 100 1000];
cmrr = zeros(3, 4);
for i = 1:3
  [Ad, Ac] = worst(tols(i));
  cmrr(i, :) = 20*log10(Gs*Ad/abs(Ac));
  printf('tolerance %5.2f %%: |Ac| = %.5f, CMRR (dB) for G = 1, 10, 100, 1000: %6.1f %6.1f %6.1f %6.1f\n', 100*tols(i), abs(Ac), cmrr(i, :))
end
```

```text
tolerance  1.00 %: |Ac| = 0.02020, CMRR (dB) for G = 1, 10, 100, 1000:   34.0   54.0   74.0   94.0
tolerance  0.10 %: |Ac| = 0.00200, CMRR (dB) for G = 1, 10, 100, 1000:   54.0   74.0   94.0  114.0
tolerance  0.01 %: |Ac| = 0.00020, CMRR (dB) for G = 1, 10, 100, 1000:   74.0   94.0  114.0  134.0
```

### A strain gauge in the mains

The gauge of the table, $x = 10^{-3}\sin(2\pi t)$, a quarter bridge and an amplifier with first-stage gain $G = 500$. The common voltage is 2.5 V plus 0.5 V of hum at 50 Hz. The output is $V_o = G\,A_d V_d + A_c V_c$ for two tolerances of the difference stage; the plot shows what the output differs by from the ideal $G V_d$.

```matlab
t = 0:0.0005:2;  G = 500;
xt = 1e-3*sin(2*pi*t);
Vd = Vex*xt./(2*(2 + xt));
Vc = 2.5 + 0.5*sin(2*pi*50*t);
ideal = G*Vd;
[Ad1, Ac1] = worst(1e-2);  [Ad2, Ac2] = worst(1e-4);
e1 = G*(Ad1 - 1)*Vd + Ac1*Vc;
e2 = G*(Ad2 - 1)*Vd + Ac2*Vc;
printf('signal %.1f mV peak, error at 1%%: %.2f mV peak, at 0.01%%: %.3f mV peak (50 Hz part %.3f mV)\n', 1000*max(ideal), 1000*max(abs(e1)), 1000*max(abs(e2)), 500*abs(Ac2))
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(t, ideal, 'Color', blue, 'LineWidth', 2)
ylabel('output (V)'); title('The signal after the amplifier')
subplot(2,1,2); plot(t, 1000*e1, 'Color', orange, 'LineWidth', 1); hold on; plot(t, 1000*e2, 'Color', blue, 'LineWidth', 1)
xlabel('time (s)'); ylabel('error (mV)'); legend('tolerance 1 %', 'tolerance 0.01 %')
```

```text
signal 624.7 mV peak, error at 1%: 66.92 mV peak, at 0.01%: 0.663 mV peak (50 Hz part 0.100 mV)
```

![Figure 3](lesson.m_images/cell-011-1.png)

The error has two parts: a slow one, $G(A_d - 1)V_d$, a gain error of the order of the tolerance times the signal; and the one from the common voltage, $A_c V_c$, a constant offset from the 2.5 V and a 50 Hz ripple from the hum. At 1 % tolerance the offset alone is tens of millivolts; at 0.01 % it is under a millivolt, and the hum is 0.1 mV against a signal of 625 mV.

## Check

```matlab
assert(abs(Vex*1e-3/(2*(2 + 1e-3)) - 1.2494e-3) < 1e-7, '(1)')
assert(abs(cmrr(2, 1) - 53.98) < 0.05, 'unity gain, 0.1 %')
assert(abs(cmrr(2, 3) - cmrr(2, 1) - 40) < 0.01, 'the first stage adds 20 log G')
assert(cmrr(3, 1) - cmrr(1, 1) > 39.9, 'a hundred times better resistors: 40 dB')
assert(max(abs(e2)) < 0.01, 'error at 0.01 %')
assert(max(abs(e1)) > 10*max(abs(e2)), 'a hundred times better resistors, a hundred times less error')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A quarter bridge at $x = 10^{-3}$ and 5 V gives 1.25 mV, linear to 0.05 %. An instrumentation amplifier with first-stage gain 500 brings it to 625 mV and keeps the 2.5 V of common voltage down to a few millivolts: the rejection of its difference stage, 54 dB at 0.1 % resistors, is multiplied by the gain of the first stage, and is what the tolerance of those four resistors buys.

## Limits

- The excitation is ideal and the bridge is balanced: no initial imbalance, no offset or drift of the amplifier, and no noise (chapter 18.3 treats averaging).
- The **worst case** of the tolerance is used; real resistors are rarely all at their limits, which is what chapter 18.5 shows with random values.
- The amplifier is a set of ideal op-amps: the common-mode rejection of the op-amps themselves, which is finite and falls with frequency, is not included.
- The sensor is the only unbalanced part: a bridge with resistance of 350 Ω drives the amplifier through almost no source resistance. A difference stage alone, without the first stage, would load the bridge with its own input resistance.
- The 50 Hz hum is treated as pure common voltage.

## Exercises

1. By what percentage does the linear formula $V_{ex}x/4$ exceed the exact quarter-bridge output at $x = 0.05$?
2. Which tolerance gives 80 dB of rejection with unity gain? And with $G = 100$?
3. Two active arms of opposite sign in the same divider: what is $V_d$ for $x = 10^{-3}$, $V_{ex} = 5$ V, and by how much does the gain error of the amplifier matter then?

### Solutions

1. The ratio linear/exact is $(2 + x)/2 = 1 + x/2$: at $x = 0.05$ the linear formula is 2.5 % larger than the exact output.
2. The worst case $|A_c| \approx 2\varepsilon$ and $A_d = 1$ give CMRR $\approx 1/(2\varepsilon)$: 80 dB is a ratio of 10 000, so $\varepsilon = 0.005$ %. With $G = 100$ the ratio needed from the stage is 100 times smaller: $\varepsilon = 0.5$ %.
3. From (2), $V_d = V_{ex}x/2 = 2.5$ mV, twice the quarter bridge and exactly linear; a gain error of the amplifier (0.1 %) moves it by 2.5 µV.
