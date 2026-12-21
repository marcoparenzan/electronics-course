# 2.5 RLC: oscillation and damping

**Question.** A 5 V supply is switched onto a board. The wire has 1 µH and the board 10 µF of capacitance, with 0.05 Ω in all. The chips stand 7 V. Are they safe?

**You need:** [chapter 2.3](../03-rc-time-constant/lesson.m.md) and [chapter 2.4](../04-rl-and-the-voltage-kick/lesson.m.md) (RC and RL). **You get:** the second-order circuit, its three behaviours, and the number that decides among them.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply step | 5 V |
| $R,\ L$ | resistance and inductance of the wire | 0.05 Ω, 1 µH |
| $C$ | capacitance on the board | 10 µF |
| $v$ | voltage on the board | unknown |
| $\omega_0$ | natural frequency | rad/s |
| $\zeta$ | damping ratio | none |

```matlab
schematic({
  'vsource 0,3 0,0 @left V'
  'switch 0,3 1.5,3'
  'resistor 1.5,3 3.5,3 R'
  'inductor 3.5,3 5.5,3 L'
  'capacitor 5.5,3 5.5,0 C'
  'wire 5.5,0 0,0'
  'voltage 7,2.6 7,0.4 v'
}, 'A supply line: series RLC')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### The equation

Kirchhoff: $V = R i + L\,di/dt + v$, with $i = C\,dv/dt$:

$$LC\,\frac{d^2v}{dt^2} + RC\,\frac{dv}{dt} + v = V \tag{1}$$

Divide by $LC$ and give names:

$$\frac{d^2v}{dt^2} + 2\zeta\omega_0\,\frac{dv}{dt} + \omega_0^2\,v = \omega_0^2\,V, \qquad \omega_0 = \frac{1}{\sqrt{LC}},\quad \zeta = \frac{R}{2}\sqrt{\frac{C}{L}} \tag{2}$$

### Trying an exponential

The distance from the final value, $u = v - V$, obeys (2) with zero on the right. Try $u = e^{st}$: each derivative multiplies by $s$, and the exponential cancels out:

$$s^2 + 2\zeta\omega_0\,s + \omega_0^2 = 0 \tag{3}$$

A differential equation has become an ordinary one. Its roots are

$$s = -\zeta\omega_0 \pm \omega_0\sqrt{\zeta^2 - 1} \tag{4}$$

### Three behaviours

- $\zeta > 1$, **overdamped**: two real negative roots. Two exponentials; the voltage creeps to its value.
- $\zeta = 1$, **critically damped**: the fastest approach without crossing.
- $\zeta < 1$, **underdamped**: the roots are complex, $s = -\zeta\omega_0 \pm j\omega_d$, with $\omega_d = \omega_0\sqrt{1-\zeta^2}$ and $j^2 = -1$. Part 3 explains that a complex exponent means an oscillation. The result is

$$v(t) = V\left[1 - e^{-\zeta\omega_0 t}\left(\cos\omega_d t + \frac{\zeta}{\sqrt{1-\zeta^2}}\,\sin\omega_d t\right)\right] \tag{5}$$

which starts from $v=0$ with zero current, as it must.

### The overshoot

The peak comes where the slope is zero, at $\omega_d t = \pi$. There the sine vanishes and the cosine is $-1$:

$$v_{peak} = V\left(1 + e^{-\pi\zeta/\sqrt{1-\zeta^2}}\right) \tag{6}$$

With no damping, **twice the supply**.

The energy view: the capacitor reaches $V$ while the coil still carries current, and that current cannot stop (chapter 2.2). It goes on charging.

## Compute

```matlab
V = 5;  R = 0.05;  L = 1e-6;  C = 10e-6;
w0 = 1/sqrt(L*C)                          % rad/s
zeta = R/2*sqrt(C/L)
peak = V*(1 + exp(-pi*zeta/sqrt(1 - zeta^2)))       % (6)
f_ring = w0*sqrt(1 - zeta^2)/(2*pi)                  % Hz
```

```text
w0 = 3.1623e+05
zeta = 0.0791
peak = 8.8973
f_ring = 5.0172e+04
```

8.9 V: the chips are not safe. How much resistance would they need? Three cases:

```matlab
function v = step_rlc(t, V, w0, z)
  if z < 1
    wd = w0*sqrt(1 - z^2);
    v = V*(1 - exp(-z*w0*t) .* (cos(wd*t) + z/sqrt(1 - z^2)*sin(wd*t)));      % (5)
  elseif z == 1
    v = V*(1 - exp(-w0*t) .* (1 + w0*t));
  else
    s1 = -w0*(z - sqrt(z^2 - 1));  s2 = -w0*(z + sqrt(z^2 - 1));              % (4)
    v = V*(1 + (s2*exp(s1*t) - s1*exp(s2*t))/(s1 - s2));
  end
end

t = linspace(0, 100e-6, 2001);
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure; hold on
plot(1e6*t, step_rlc(t, V, w0, zeta), 'Color', orange, 'LineWidth', 2)
plot(1e6*t, step_rlc(t, V, w0, 1), 'k', 'LineWidth', 2)
plot(1e6*t, step_rlc(t, V, w0, 3), 'Color', blue, 'LineWidth', 2)
plot([0 100], [7 7], 'k:')
legend('as built', 'critical, z = 1', 'overdamped, z = 3', 'limit of the chips', 'Location', 'northeast')
xlabel('time (us)'); ylabel('voltage on the board (V)'); title('Three dampings, one circuit')
```

![Figure 2](lesson.m_images/cell-007-1.png)

```matlab
x = log((7 - V)/V);                        % invert (6) for the largest overshoot allowed
z7 = -x/sqrt(pi^2 + x^2)
R7 = 2*z7*sqrt(L/C)                        % ohm
```

```text
z7 = 0.2800
R7 = 0.1771
```

About 0.18 Ω keeps the peak at 7 V, at the price of losing some voltage when the board draws current. In practice one adds a resistor with its own capacitor, which damps without a DC loss (exercise 3 shows the idea).

## Check

**First check:** the roots (4) against the polynomial solver. **Second:** `ode45` on equation (1) written as two first-order equations, with the state $v$ and $i$:

$$\frac{dv}{dt} = \frac iC, \qquad \frac{di}{dt} = \frac{V - Ri - v}{L} \tag{7}$$

**Third:** the circuit simulator.

```matlab
s = roots([L*C, R*C, 1]);
expected = -zeta*w0 + 1i*w0*sqrt(1 - zeta^2);
assert(min(abs(s - expected)) < 1e-6*w0, 'roots')

opts = odeset('RelTol', 1e-9, 'AbsTol', 1e-9);
[tn, y] = ode45(@(t, y) [y(2)/C; (V - R*y(2) - y(1))/L], [0 50e-6], [0; 0], opts);
assert(max(abs(y(:,1) - step_rlc(tn, V, w0, zeta))) < 1e-5, 'ode45')

sim = circuit_tran({'V1 a 0 step(0,5,0)', 'R1 a b 50m', 'L1 b c 1u', 'C1 c 0 10u'}, 1e-8, 50e-6);
out = sim.v(strcmp('c', sim.nodes), :);
assert(max(abs(out - step_rlc(sim.t, V, w0, zeta))) < 1e-3, 'simulator')
assert(abs(max(out) - peak) < 1e-3, 'peak')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

No: the board rings up to 8.9 V. Damping, not less supply voltage, is the cure.

## Limits

- **Resistance, inductance and capacitance are spread along the wire**, not lumped. For short wires at these speeds the model is good.
- **The capacitor has its own resistance**, which helps here (chapter 3.8).
- **A real switch does not close in no time**; a slow rise excites less ringing.
- Ringing is a general matter of any second-order system: speaker, car suspension, control loop (chapter 4.8).

## Exercises

1. Find the critical resistance for $L$ = 10 mH and $C$ = 1 µF.
2. A circuit has $\zeta = 0.2$. What is its overshoot in percent?
3. Damp our board with $C_d$ = 100 µF in series with $R_d$ = 0.32 Ω across it. Simulate and read the peak.

### Solutions

```matlab
printf('1.  %.0f ohm\n', 2*sqrt(10e-3/1e-6))
printf('2.  %.0f%%\n', 100*exp(-pi*0.2/sqrt(1 - 0.04)))
sim = circuit_tran({'V1 a 0 step(0,5,0)', 'R1 a b 50m', 'L1 b c 1u', 'C1 c 0 10u', 'Rd c d 320m', 'Cd d 0 100u'}, 2e-8, 200e-6);
printf('3.  peak %.2f V\n', max(sim.v(strcmp('c', sim.nodes), :)))
```

```text
1.  200 ohm
2.  53%
3.  peak 5.32 V
```

## Summary

- Two memories give a second-order equation: $s^2 + 2\zeta\omega_0 s + \omega_0^2 = 0$.
- $\zeta < 1$ rings, $\zeta \ge 1$ does not.
- An undamped step overshoots to twice its value.

**Next:** [chapter 2.6](../06-integrating-in-time/lesson.m.md) opens the black box of `ode45` and of the simulator.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The line values are typical orders of size, chosen for this lesson.
