# 1.1 Charge, current, voltage, power

**Question.** A 12 V battery marked 45 Ah feeds a lamp marked 12 V, 21 W. How long does the lamp stay lit, and how much energy does the battery give?

**You need:** school algebra. **You get:** the four quantities used in every later lesson, and one rule for their signs.

## The circuit

A battery and a lamp, joined by two wires.

| Symbol | Meaning | Unit |
|---|---|---|
| $q$ | charge | coulomb, C |
| $i$ | current | ampere, A = C/s |
| $v$ | voltage | volt, V = J/C |
| $w$ | energy | joule, J |
| $p$ | power | watt, W = J/s |
| $t$ | time | second, s |

The arrow of $i$ and the marks $+$ and $-$ of $v$ are **references**: directions that we choose before computing. They do not claim anything about the physics.

```matlab
schematic({
  'battery 0,3 0,0 @left'
  'current 0,3 4,3 i'
  'lamp 4,3 4,0'
  'wire 4,0 0,0'
  'voltage -1.4,2.6 -1.4,0.4 v'
  'text 0,-0.6 battery'
  'voltage 5.2,2.6 5.2,0.4 v'
  'text 4,-0.6 lamp'
}, 'Battery and lamp')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Charge comes in grains

Every electron carries the same charge, of size $e$. Since 2019 its value is exact by definition. A charge of size $q$ is made of $n$ electrons:

$$q = n\,e, \qquad e = 1.602176634\times10^{-19}\ \text{C} \tag{1}$$

### Current is charge per second

If the charge $\Delta q$ crosses a section of the wire in the time $\Delta t$, the current is

$$i = \frac{\Delta q}{\Delta t} \tag{2}$$

When $i$ changes with time, we take $\Delta t$ so short that $i$ barely changes inside it. Solving (2) for the charge gives $\Delta q = i\,\Delta t$. With a constant current, $q = i\,t$.

Battery makers use the ampere-hour: 1 Ah is 1 A for 3600 s, so 1 Ah = 3600 C. It is a unit of charge, not of energy.

### Voltage is energy per coulomb

Moving the charge $\Delta q$ through a component exchanges the energy $\Delta w$. The voltage across the component is

$$v = \frac{\Delta w}{\Delta q} \tag{3}$$

A 12 V battery gives 12 J to each coulomb that crosses it. Voltage always refers to **two** points.

### Power is the product

Power is energy per second. Multiply and divide by $\Delta q$:

$$p = \frac{\Delta w}{\Delta t} = \frac{\Delta w}{\Delta q}\cdot\frac{\Delta q}{\Delta t}$$

The two fractions are (3) and (2), so

$$p = v\,i \tag{4}$$

The energy exchanged over a longer time is the sum over the short steps:

$$w = \sum_k p_k\,\Delta t = \sum_k v_k\,i_k\,\Delta t = \sum_k v_k\,\Delta q_k \tag{5}$$

The last form has no time in it. The energy depends on the charge moved and on the voltage at which it moved, not on how long it took.

## Compute

### The lamp at its nominal point

From (4), $i = p/v$. From (1) and (2), the electrons per second are $i/e$.

```matlab
e = 1.602176634e-19;      % C, exact
Vn = 12; Pn = 21;         % nominal values of the lamp
In = Pn / Vn              % (4) solved for the current, A
electrons_per_second = In / e
```

```text
In = 1.7500
electrons_per_second = 1.0923e+19
```

Ten billion billion electrons per second. Are they fast? In a wire of section $A$, the charge that crosses in $\Delta t$ sits in a length $u\,\Delta t$, where $u$ is the average speed of the electrons. With $N$ free electrons per cubic metre:

$$\Delta q = N e\,A\,u\,\Delta t \quad\Rightarrow\quad u = \frac{i}{N e A} \tag{6}$$

Copper has about one free electron per atom. Its density and molar mass then give $N$.

```matlab
NA  = 6.02214076e23;      % atoms per mole, exact
rho = 8.96e6;             % density of copper, g/m^3
M   = 63.546;             % molar mass of copper, g/mol
N   = NA * rho / M        % free electrons per m^3, one per atom
A   = 1.5e-6;             % wire section, 1.5 mm^2
u   = In / (N * e * A);   % (6)
printf('average speed: %.3f mm/s, that is %.1f hours for one metre\n', 1000*u, 1/u/3600)
```

```text
N = 8.4912e+28
average speed: 0.086 mm/s, that is 3.2 hours for one metre
```

The electrons crawl, yet the lamp lights at once. The wire is already full of electrons, and all of them start to move almost together. The signal is fast; the charge is slow.

### The first answer, with constant values

The charge is 45 Ah. From (2), $t = q/i$; from (5), $w = v\,q$.

```matlab
Q = 45 * 3600;            % C
t_simple = Q / In / 3600  % hours
w_simple = Vn * Q / 1e6   % MJ
```

```text
t_simple = 25.7143
w_simple = 1.9440
```

### A battery whose voltage falls

The voltage of a battery falls while it empties. We use a simple model: a straight line from $V_1 = 12.7$ V when full to $V_0 = 11.7$ V when empty. These are round numbers chosen for this lesson, not measurements.

$$v(q) = V_0 + (V_1 - V_0)\,\frac{q}{Q} \tag{7}$$

Here $q$ is the charge still in the battery. The current of a filament lamp grows less than its voltage. We use this empirical law:

$$i(v) = I_n\left(\frac{v}{V_n}\right)^{0.55} \tag{8}$$

Now $v$ and $i$ depend on each other through $q$, and no single multiplication gives the answer. We go step by step, with $\Delta t = 60$ s. At each step:

1. the charge left gives the voltage (7);
2. the voltage gives the current (8);
3. the current takes away $\Delta q = i\,\Delta t$, from (2).

The last step takes only the charge that is left.

```matlab
V1 = 12.7; V0 = 11.7;
volt = @(q) V0 + (V1 - V0) * q / Q;       % (7)
amp  = @(v) In * (v / Vn) .^ 0.55;        % (8)

function [t, q, v, i, dq] = discharge(volt, amp, Q, dt)
  t = 0; q = Q; k = 1;
  while q(k) > 0
    v(k)  = volt(q(k));
    i(k)  = amp(v(k));
    dq(k) = min(i(k)*dt, q(k));           % (2)
    q(k+1) = q(k) - dq(k);
    t(k+1) = t(k) + dq(k)/i(k);
    k = k + 1;
  end
end

dt = 60;
[t, q, v, i, dq] = discharge(volt, amp, Q, dt);
p = v .* i;                               % (4)
w = sum(v .* dq);                         % (5)
printf('the lamp stays lit for %.1f hours\n', t(end)/3600)
printf('the battery gives %.3f MJ = %.0f Wh\n', w/1e6, w/3600)
```

```text
the lamp stays lit for 25.5 hours
the battery gives 1.976 MJ = 549 Wh
```

```matlab
figure; hold on
drawn = (Q - q(1:end-1)) / 3600;                   % charge already given, Ah
fill([drawn fliplr(drawn)], [v zeros(size(v))], [0.80 0.88 0.97])
plot(drawn, v, 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
xlim([0 45]); ylim([0 14]); grid on
text(13, 6, 'area = energy given, w')
xlabel('charge given (Ah)'); ylabel('battery voltage (V)')
title('Energy is the area under the voltage-charge line')

figure
subplot(2,1,1)
hours = t(1:end-1) / 3600;
plot(hours, p, 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
ylim([0 25]); grid on; ylabel('power (W)'); title('Lamp power falls with the battery voltage')
subplot(2,1,2)
plot(hours, cumsum(v .* dq)/1e6, 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
ylim([0 2.2]); grid on; xlabel('time (hours)'); ylabel('energy given (MJ)')
```

![Figure 2](lesson.m_images/cell-012-1.png)

![Figure 3](lesson.m_images/cell-012-2.png)

## Check

### The energy by geometry

By (5), the energy is the area under the line $v(q)$. That area is a trapezoid, so we know it without any simulation, and without knowing the lamp:

$$w = \frac{V_1 + V_0}{2}\,Q \tag{9}$$

The steps use the voltage at the start of each step, which is slightly too high. The error should be small, and half as large when $\Delta t$ is halved.

```matlab
w_exact = (V1 + V0) / 2 * Q;              % (9)
err = (w - w_exact) / w_exact

[~, ~, v2, ~, dq2] = discharge(volt, amp, Q, dt/2);
err2 = (sum(v2 .* dq2) - w_exact) / w_exact
ratio = err / err2

assert(abs(err) < 1e-4, 'the two routes to the energy disagree')
assert(abs(ratio - 2) < 0.01, 'the error does not halve with the step')
```

```text
err = 2.6802e-05
err2 = 1.3401e-05
ratio = 1.9999
```

### The sign of power, and the balance

So far every number was positive, and that hides a question: who gives, and who takes? One convention answers it, the **passive sign convention**. For every component, whatever it is, the reference arrow of the current **enters at the $+$ mark** of the voltage. Then

$$p = v\,i\ \begin{cases} > 0 & \text{the component absorbs power}\\ < 0 & \text{the component delivers power}\end{cases} \tag{10}$$

Consider a car with the engine running. The alternator holds 14 V, the lamp is on, and the battery is charging with 5 A.

```matlab
schematic({
  'vsource 0,3 0,0 @left alternator'
  'current 0,4.5 0,3 @left i_A'
  'wire 0,4.5 8,4.5'
  'battery 4,3 4,0 @left battery'
  'current 4,4.5 4,3 i_B'
  'lamp 8,3 8,0 @left lamp'
  'current 8,4.5 8,3 i_L'
  'wire 0,0 8,0'
  'voltage 9.3,3.6 9.3,0.4 v'
}, 'Every current enters at the + side')
```

![Figure 4](lesson.m_images/cell-016-1.svg)

Charge does not pile up in the top wire. The three arrows all leave it, so the three currents must add up to zero:

$$i_A + i_B + i_L = 0 \quad\Rightarrow\quad i_A = -(i_B + i_L) \tag{11}$$

All three components share the same voltage $v$. Multiply (11) by $v$:

$$p_A + p_B + p_L = v\,(i_A + i_B + i_L) = 0 \tag{12}$$

Energy is conserved: at every instant, what some components deliver, the others absorb.

```matlab
v  = 14;
iB = 5;                   % chosen: the battery is charging
iL = amp(v);              % (8)
iA = -(iB + iL);          % (11)
names = {'alternator', 'battery', 'lamp'};
currents = [iA iB iL];
powers = v * currents;    % (4)
for k = 1:3
  if powers(k) > 0, role = 'absorbs'; else, role = 'delivers'; end
  printf('%-10s  i = %6.2f A   p = %7.1f W   %s\n', names{k}, currents(k), powers(k), role)
end
balance = sum(powers)
assert(abs(balance) < 1e-9, 'power is not conserved')
```

```text
alternator  i =  -6.90 A   p =   -96.7 W   delivers
battery     i =   5.00 A   p =    70.0 W   absorbs
lamp        i =   1.90 A   p =    26.7 W   absorbs
balance = 3.5527e-15
```

The battery now has positive power: it absorbs. A battery is not a source by nature; the sign decides. The minus sign of $i_A$ is not an error either. It says that the real current flows against the arrow we drew, out of the $+$ side of the alternator.

## Limits

- **The battery is simplified.** Its voltage is not a straight line in $q$, and it depends on the current too (chapter 1.5). The 45 Ah hold for a slow discharge at the stated rate; a fast one gives less. Emptying a car battery completely also damages it.
- **The lamp is simplified.** Law (8) holds near the nominal voltage, with a hot filament. At switch-on the filament is cold and takes several times the nominal current.
- **The wires are ideal.** They have no voltage of their own, so battery and lamp see the same $v$. Chapter 1.2 gives them a resistance.
- **Equation (11) assumes a small circuit.** Charge cannot pile up anywhere as long as the signals change slowly compared with the time they take to cross the circuit.

## Exercises

1. A charger gives 5 V and 2 A for an hour and a half. Find the charge in coulombs and ampere-hours, and the energy in joules and watt-hours.
2. With the passive convention, a component has $v = -3$ V and $i = 2$ A. Does it absorb or deliver? Now turn both references around: what are the new $v$, $i$ and $p$?
3. The battery of this lesson is refilled from the mains at 0.30 euro per kWh. Neglect all losses. What does it cost?

### Solutions

```matlab
% 1
q1 = 2 * 1.5*3600;  w1 = 5 * q1;
printf('1.  %g C = %g Ah,  %g J = %g Wh\n', q1, q1/3600, w1, w1/3600)

% 2: both signs change, the product does not. References are our choice, power is physics.
printf('2.  p = %g W: it delivers.  Reversed: v = %g V, i = %g A, p = %g W\n', -3*2, 3, -2, 3*(-2))

% 3
printf('3.  %.3f kWh, %.2f euro\n', w_exact/3.6e6, 0.30*w_exact/3.6e6)
```

```text
1.  10800 C = 3 Ah,  54000 J = 15 Wh
2.  p = -6 W: it delivers.  Reversed: v = 3 V, i = -2 A, p = -6 W
3.  0.549 kWh, 0.16 euro
```

## Summary

- $i = \Delta q/\Delta t$, $v = \Delta w/\Delta q$, and their product is the power, $p = v\,i$.
- Energy is the area under voltage against charge.
- With the current entering at $+$, positive power is absorbed and negative power is delivered. Over a whole circuit the powers add up to zero.

**Next:** [chapter 1.2](../02-resistance-and-real-resistors/lesson.m.md) asks what fixes the current when the voltage is given.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The values of $e$ and of the Avogadro constant are those of the International System of Units (2019). The discharge line (7), the car and all the numbers of the exercises are made up for this lesson.
