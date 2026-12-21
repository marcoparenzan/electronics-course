# 2.3 RC: the time constant

**Question.** A timer charges 100 µF through 100 kΩ from 5 V, and acts when the capacitor reaches 3.3 V. After how long?

**You need:** [chapter 2.1](../01-the-capacitor/lesson.m.md) (the capacitor) and [chapter 1.3](../../01-circuits-constant-in-time/03-kirchhoffs-two-laws/lesson.m.md) (Kirchhoff). **You get:** our first differential equation, solved, and the number that says how fast a circuit is.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply, switched on at $t=0$ | 5 V |
| $R$ | resistor | 100 kΩ |
| $C$ | capacitor, empty at the start | 100 µF |
| $v$ | voltage on the capacitor | unknown |
| $\tau$ | time constant | $RC$ |

```matlab
schematic({
  'vsource 0,3 0,0 @left V'
  'switch 0,3 2,3'
  'resistor 2,3 4.5,3 R'
  'capacitor 4.5,3 4.5,0 C'
  'wire 4.5,0 0,0'
  'voltage 6,2.6 6,0.4 v'
}, 'Charging a capacitor')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### The equation

After the switch closes, the same current crosses $R$ and $C$. Kirchhoff's voltage law says $V = R i + v$, and the capacitor says $i = C\,dv/dt$:

$$RC\,\frac{dv}{dt} + v = V \tag{1}$$

The unknown is a whole function $v(t)$, and the equation links it to its own derivative: a **differential equation**.

### The solution

Set $u = v - V$, the distance from the final value. Then (1) is

$$\frac{du}{dt} = -\frac{u}{\tau}, \qquad \tau = RC \tag{2}$$

A quantity that shrinks in proportion to itself. The function whose derivative is itself is the exponential $e^x$, so $e^{-t/\tau}$ has the derivative $-e^{-t/\tau}/\tau$ and satisfies (2). With the start value $u(0) = v_0 - V$:

$$v(t) = V + (v_0 - V)\,e^{-t/\tau} \tag{3}$$

Read it as: **final value, plus the initial distance, fading**. This form solves every circuit with one capacitor.

### The time constant

$\tau = RC$ has the unit of time: $\Omega \cdot F = \frac{V}{A}\cdot\frac{C}{V} = s$. After one $\tau$ the distance has fallen to $1/e \approx 37\%$; after $3\tau$ to 5%; after $5\tau$ to below 1%.

The slope at the start, $(V - v_0)/\tau$, would reach the final value in exactly one $\tau$ if it stayed constant.

### Time to reach a level

Solve (3) for $t$:

$$t = \tau \ln\frac{V - v_0}{V - v} \tag{4}$$

### Discharge

With $V = 0$ and $v_0$ on the capacitor, (3) is $v = v_0\,e^{-t/\tau}$.

## Compute

```matlab
V = 5;  R = 100e3;  C = 100e-6;
tau = R*C                              % second
t33 = tau * log(V/(V - 3.3))           % (4) with v0 = 0
```

```text
tau = 10
t33 = 10.7881
```

```matlab
t = linspace(0, 50, 501);
charge    = V*(1 - exp(-t/tau));       % (3), from 0
discharge = V*exp(-t/tau);

blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure; hold on
plot(t, charge, 'Color', blue, 'LineWidth', 2)
plot(t, discharge, 'Color', orange, 'LineWidth', 2)
plot([0 tau], [0 V], 'k:')
plot(t33, 3.3, 'ko', 'MarkerSize', 6)
text(t33 + 1, 3.1, 'the timer acts')
for k = 1:4, plot([k*tau k*tau], [0 V], 'Color', [0.8 0.8 0.8]), end
legend('charge', 'discharge', 'initial slope', 'Location', 'east')
xlabel('time (s); grey lines every time constant'); ylabel('voltage (V)')
title('RC with a time constant of 10 s')
```

![Figure 2](lesson.m_images/cell-006-1.png)

```matlab
for k = [1 3 5]
  printf('after %d tau the capacitor has %.1f%% of the step\n', k, 100*(1 - exp(-k)))
end
```

```text
after 1 tau the capacitor has 63.2% of the step
after 3 tau the capacitor has 95.0% of the step
after 5 tau the capacitor has 99.3% of the step
```

## Check

**First check:** solve (1) numerically with `ode45`, which knows nothing about exponentials. **Second:** the circuit simulator of MathemaSharp, which works on the parts, not on our equation. **Third: energy.** The source gives $V q = C V^2$; half stays in the capacitor, so the resistor takes the other half, **whatever its value**.

```matlab
opts = odeset('RelTol', 1e-9, 'AbsTol', 1e-12);
[tn, vn] = ode45(@(t, v) (V - v)/tau, [0 50], 0, opts);
assert(max(abs(vn - V*(1 - exp(-tn/tau)))) < 1e-6, 'ode45 and the formula disagree')

sim = circuit_tran({'V1 in 0 step(0,5,0)', 'R1 in out 100k', 'C1 out 0 100u'}, 0.01, 50);
out = sim.v(strcmp('out', sim.nodes), :);
assert(max(abs(out - V*(1 - exp(-sim.t/tau)))) < 1e-5, 'simulator and formula disagree')

for r = [1 1e3 1e6]
  tk = linspace(0, 20*r*C, 20001);
  i = V/r * exp(-tk/(r*C));
  heat = trapz(tk, r*i.^2);
  printf('R = %7g ohm: heat %.4f mJ, C V^2/2 = %.4f mJ\n', r, 1000*heat, 1000*C*V^2/2)
  assert(abs(heat - C*V^2/2) < 1e-4*C*V^2, 'energy')
end
```

```text
R =       1 ohm: heat 1.2500 mJ, C V^2/2 = 1.2500 mJ
R =    1000 ohm: heat 1.2500 mJ, C V^2/2 = 1.2500 mJ
R =   1e+06 ohm: heat 1.2500 mJ, C V^2/2 = 1.2500 mJ
```

This is the answer to the puzzle of chapter 2.1: charging a capacitor from a voltage step always wastes half the energy.

### Answer

10.8 s. But look at the slope there: it is small, so a little error in the threshold moves the time a lot.

## Limits

- **Tolerances multiply.** 5% on $R$ and 20% on an electrolytic $C$ give 25% on the time.
- **Leakage competes with $R$.** A leaky capacitor with 100 kΩ may never reach the threshold.
- **The threshold input draws current** and shifts the result (chapter 1.4).
- For accurate times one counts the cycles of a crystal instead (chapter 12.5).

## Exercises

1. A 10 µF capacitor at 12 V discharges through 1 kΩ. When is it below 1 V?
2. Which resistor gives 3.3 V after 1 s, with 100 µF and 5 V?
3. A capacitor at 2 V is connected through 1 kΩ to 10 V, with $C = 1$ µF. Write $v(t)$ and find $v$ after 1 ms.

### Solutions

```matlab
printf('1.  %.1f ms\n', 1000*1e3*10e-6*log(12))
printf('2.  %.2f kohm\n', 1/(100e-6*log(5/1.7))/1000)
printf('3.  v = 10 - 8 exp(-t/1ms), after 1 ms %.2f V\n', 10 - 8*exp(-1))
```

```text
1.  24.8 ms
2.  9.27 kohm
3.  v = 10 - 8 exp(-t/1ms), after 1 ms 7.06 V
```

## Summary

- $RC\,dv/dt + v = V$, solved by $v = V + (v_0 - V)e^{-t/RC}$.
- One time constant: 63% of the way. Five: done.
- The time to a level is a logarithm.

**Next:** [chapter 2.4](../04-rl-and-the-voltage-kick/lesson.m.md) does the same with a coil, and protects the switch.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The timer is made up for this lesson.
