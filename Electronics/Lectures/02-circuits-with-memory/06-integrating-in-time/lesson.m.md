# 2.6 Integrating in time

**Question.** We know the voltage now and the rule for its slope. How do we step forward in time, and can the steps be too large?

**You need:** [chapter 2.3](../03-rc-time-constant/lesson.m.md) (RC) and [chapter 2.5](../05-rlc-oscillation-and-damping/lesson.m.md) (RLC). **You get:** three integration methods, how accurate and how stable each one is, and why a circuit simulator uses the third.

## The circuit

The test circuit is the discharge of an RC: one state $v$, with $v' = -v/\tau$. The answer is known, $v_0 e^{-t/\tau}$, so every error can be measured.

| Symbol | Meaning |
|---|---|
| $h$ | time step |
| $v_n$ | approximation of $v(nh)$ |
| $\tau$ | time constant, 1 ms |

```matlab
schematic({
  'capacitor 0,3 0,0 @left C'
  'wire 0,3 3,3'
  'resistor 3,3 3,0 R'
  'wire 3,0 0,0'
}, 'RC discharge')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

For $v' = f(v)$, the exact step is $v_{n+1} = v_n + \int_{t_n}^{t_{n+1}} f\,dt$. The methods differ in how they estimate the integral.

### Forward Euler

Use the slope at the **start** of the step:

$$v_{n+1} = v_n + h\,f(v_n) = \left(1 - \frac{h}{\tau}\right) v_n \tag{1}$$

Simple: each new value comes directly from the old one. The method is **explicit**.

### Backward Euler

Use the slope at the **end**:

$$v_{n+1} = v_n + h\,f(v_{n+1}) \quad\Rightarrow\quad v_{n+1} = \frac{v_n}{1 + h/\tau} \tag{2}$$

The unknown appears on both sides: an equation must be solved at every step. The method is **implicit**.

### Trapezoidal

Average the two slopes:

$$v_{n+1} = v_n + \frac h2\,\big(f(v_n) + f(v_{n+1})\big) \quad\Rightarrow\quad v_{n+1} = \frac{1 - h/2\tau}{1 + h/2\tau}\,v_n \tag{3}$$

### Stability

Each method multiplies by a fixed factor $g$. The true solution multiplies by $e^{-h/\tau} < 1$, so we need $|g| < 1$.

- (1): $|1 - h/\tau| < 1$ only if $h < 2\tau$. Above that, the computed voltage **grows**, although the circuit discharges.
- (2) and (3): $|g| < 1$ for **every** $h > 0$.

### Accuracy

Expand in $x = h/\tau$. The exact factor is $1 - x + x^2/2 - x^3/6 + \dots$. Euler's factors match the first two terms: the error of one step is of order $h^2$, and after $T/h$ steps it is of order $h$. The trapezoidal factor $1 - x + x^2/2 - x^3/4$ matches three: global error of order $h^2$.

## Compute

A step of 0.5 ms, half of $\tau$.

```matlab
tau = 1e-3;  v0 = 5;
g_fe = @(x) 1 - x;                          % (1)
g_be = @(x) 1 ./ (1 + x);                   % (2)
g_tr = @(x) (1 - x/2) ./ (1 + x/2);         % (3)

h = 0.5e-3;  n = 0:10;  t = n*h;
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure; hold on
tt = linspace(0, 5e-3, 300);
plot(1000*tt, v0*exp(-tt/tau), 'k', 'LineWidth', 2)
plot(1000*t, v0*g_fe(h/tau).^n, 'o-', 'Color', orange)
plot(1000*t, v0*g_be(h/tau).^n, 's-', 'Color', blue)
plot(1000*t, v0*g_tr(h/tau).^n, 'x-', 'Color', [0.2 0.6 0.3])
legend('exact', 'forward Euler', 'backward Euler', 'trapezoidal')
xlabel('time (ms)'); ylabel('voltage (V)'); title('Three methods, step of half a time constant')
```

![Figure 2](lesson.m_images/cell-005-1.png)

```matlab
for x = [0.5 1.9 2.1]
  printf('h = %.1f tau:  factors  forward %6.3f   backward %6.3f   trapezoidal %6.3f\n', x, g_fe(x), g_be(x), g_tr(x))
end
```

```text
h = 0.5 tau:  factors  forward  0.500   backward  0.667   trapezoidal  0.600
h = 1.9 tau:  factors  forward -0.900   backward  0.345   trapezoidal  0.026
h = 2.1 tau:  factors  forward -1.100   backward  0.323   trapezoidal -0.024
```

At $h = 2.1\tau$ forward Euler has a factor below $-1$: the values alternate and grow. The others stay bounded, although they are not accurate. **Stable does not mean right.**

### How the error falls

```matlab
hs = tau * [0.1 0.05 0.025 0.0125];
T = 2e-3;
err = zeros(3, numel(hs));
for k = 1:numel(hs)
  N = round(T/hs(k));
  exact = v0*exp(-T/tau);
  err(:,k) = abs(v0*[g_fe(hs(k)/tau); g_be(hs(k)/tau); g_tr(hs(k)/tau)].^N - exact);
end
figure
loglog(hs/tau, err(1,:), 'o-', hs/tau, err(2,:), 's-', hs/tau, err(3,:), 'x-')
legend('forward', 'backward', 'trapezoidal', 'Location', 'southeast')
xlabel('step / time constant'); ylabel('error at 2 ms (V)'); title('Error against step size')
ratio = err(:,1:end-1) ./ err(:,2:end)
```

```text
ratio =

    2.0165    2.0083    2.0042
    1.9832    1.9916    1.9958
    4.0020    4.0005    4.0001
```

![Figure 3](lesson.m_images/cell-008-1.png)

Halve the step and Euler's error halves; the trapezoidal error drops to a quarter. That is order 1 and order 2.

### An oscillator: where stability is subtle

For an LC circuit without resistance the energy $\tfrac12 C v^2 + \tfrac12 L i^2$ is constant forever. What do the methods do with it? With $C = L = 1$, the equations are $v' = i$, $i' = -v$.

```matlab
A = [0 1; -1 0];  h = 0.1;  I = eye(2);
G = {I + h*A, inv(I - h*A), (I - h*A/2) \ (I + h*A/2)};      % matrices of (1), (2), (3)
names = {'forward', 'backward', 'trapezoidal'};
for k = 1:3
  y = G{k}^628 * [1; 0];                                   % about ten periods
  printf('%-12s energy after ten periods: %.4f of the start\n', names{k}, y'*y)
end
```

```text
forward      energy after ten periods: 517.3956 of the start
backward     energy after ten periods: 0.0019 of the start
trapezoidal  energy after ten periods: 1.0000 of the start
```

Forward Euler invents energy, backward Euler destroys it, the trapezoidal rule keeps it exactly. This is why circuit simulators use the trapezoidal rule.

## Check

**First check:** the methods written as loops must give the powers of the factors. **Second:** `ode45`, a higher-order explicit method with adaptive steps, on a **stiff** problem: two time constants, 1 µs and 1 s. **Third:** our simulator with both methods.

```matlab
h = 0.5e-3;
v = v0*[1 1 1];
for k = 1:10
  v(1) = v(1) + h*(-v(1)/tau);                                  % (1)
  v(2) = v(2) / (1 + h/tau);                                    % (2)
  v(3) = (v(3) + h/2*(-v(3)/tau)) / (1 + h/(2*tau));            % (3)
end
assert(max(abs(v - v0*[g_fe(h/tau) g_be(h/tau) g_tr(h/tau)].^10)) < 1e-12, 'loops and factors')
assert(all(abs(ratio(1:2,end) - 2) < 0.1) && abs(ratio(3,end) - 4) < 0.1, 'orders')
disp('all checks passed')
```

```text
all checks passed
```

A stiff problem is one with very different time constants. The fast one dies at once, but an explicit method must still use steps smaller than it, for the whole duration.

```matlab
fast = 1e-6;  slow = 1;
[tn, yn] = ode45(@(t, y) [-y(1)/fast; -y(2)/slow], [0 0.01], [1; 1]);
printf('ode45 needed %d points for 10 ms\n', numel(tn))
sim = circuit_tran({'R1 a 0 1k', 'C1 a 0 1n ic=1', 'R2 b 0 1meg', 'C2 b 0 1u ic=1'}, 1e-3, 1);
slow_node = sim.v(strcmp('b', sim.nodes), :);
printf('trapezoidal: %d points for 1 s, error at the end %.1e V\n', numel(sim.t), abs(slow_node(end) - exp(-1)))
fast_node = sim.v(strcmp('a', sim.nodes), 1:5)

eu = circuit_tran({'R1 a 0 1k', 'C1 a 0 1n ic=1'}, 1e-3, 5e-3, 'euler');
euler_node = eu.v(1, :)
```

```text
ode45 needed 12129 points for 10 ms
trapezoidal: 1001 points for 1 s, error at the end 3.1e-08 V
fast_node =

    1.0000   -0.9960    0.9920   -0.9881    0.9841

euler_node =

    1.0000    0.0010    0.0000    0.0000    0.0000    0.0000
```

The simulator takes steps a thousand times longer than the fast time constant and gets the slow part right. But look at the fast node: with the trapezoidal rule it does not die, it **alternates**, because the factor in (3) is close to $-1$. It is bounded but wrong. Backward Euler, with a factor close to 0, gives the honest answer. Simulators often use backward Euler for the first step after a jump.

### Answer

Each value follows from the previous one by (1), (2) or (3). Forward Euler has a maximum step, $2\tau$; the implicit methods have none, but accuracy still sets one: for 1% error use steps of about a tenth of the fastest time that matters.

## Limits

- **Stability for one test equation is not the whole story** for nonlinear circuits.
- **A fixed step wastes time** when the circuit is calm. Real simulators and `ode45` adapt it from an estimate of the error.
- **Jumps need care**: a step that straddles a switching instant loses accuracy (chapter 15.7).

## Exercises

1. What is the largest step for which forward Euler on $\tau$ = 3 ms stays stable?
2. Compute $v$ after 4 steps of backward Euler with $h = \tau$, starting from 8 V.
3. With forward Euler and $h = \tau$, what happens? Why is that not acceptable although it is stable?

### Solutions

```matlab
printf('1.  %g ms\n', 2*3)
printf('2.  %g V\n', 8/2^4)
printf('3.  factor %g: the voltage reaches zero in one step, the true one is %.0f%%\n', g_fe(1), 100*exp(-1))
```

```text
1.  6 ms
2.  0.5 V
3.  factor 0: the voltage reaches zero in one step, the true one is 37%
```

## Summary

- Forward Euler: explicit, first order, stable only for $h < 2\tau$.
- Backward Euler: implicit, first order, always stable, damps.
- Trapezoidal: implicit, second order, always stable, keeps energy, can ring on jumps.

**Next:** [chapter 2.7](../07-companion-models/lesson.m.md) turns a capacitor into a resistor and a source, and the simulator of part 1 learns time.

**Further reading** (not consulted while writing this lesson). The three methods are standard numerical analysis; their use in circuit simulation follows the SPICE family of programs. The code is written for this lesson.
