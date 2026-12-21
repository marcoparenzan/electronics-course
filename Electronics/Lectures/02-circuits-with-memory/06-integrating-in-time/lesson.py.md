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

```python
from circuits import schematic

schematic([
    'capacitor 0,3 0,0 @left C',
    'wire 0,3 3,3',
    'resistor 3,3 3,0 R',
    'wire 3,0 0,0',
], 'RC discharge')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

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

```python
import numpy as np
import matplotlib.pyplot as plt

tau, v0 = 1e-3, 5

def g_fe(x):
    return 1 - x                        # (1)

def g_be(x):
    return 1 / (1 + x)                  # (2)

def g_tr(x):
    return (1 - x / 2) / (1 + x / 2)    # (3)

h = 0.5e-3
n = np.arange(11)
t = n * h
BLUE, ORANGE = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204)
plt.figure()
tt = np.linspace(0, 5e-3, 300)
plt.plot(1000 * tt, v0 * np.exp(-tt / tau), 'k', linewidth=2, label='exact')
plt.plot(1000 * t, v0 * g_fe(h / tau) ** n, 'o-', color=ORANGE, label='forward Euler')
plt.plot(1000 * t, v0 * g_be(h / tau) ** n, 's-', color=BLUE, label='backward Euler')
plt.plot(1000 * t, v0 * g_tr(h / tau) ** n, 'x-', color=(0.2, 0.6, 0.3), label='trapezoidal')
plt.legend()
plt.xlabel('time (ms)'); plt.ylabel('voltage (V)'); plt.title('Three methods, step of half a time constant')
plt.show()
```

![Figure 2](lesson.py_images/cell-005-1.png)

```python
for x in [0.5, 1.9, 2.1]:
    print(f'h = {x:.1f} tau:  factors  forward {g_fe(x):6.3f}   backward {g_be(x):6.3f}   trapezoidal {g_tr(x):6.3f}')
```

```text
h = 0.5 tau:  factors  forward  0.500   backward  0.667   trapezoidal  0.600
h = 1.9 tau:  factors  forward -0.900   backward  0.345   trapezoidal  0.026
h = 2.1 tau:  factors  forward -1.100   backward  0.323   trapezoidal -0.024
```

At $h = 2.1\tau$ forward Euler has a factor below $-1$: the values alternate and grow. The others stay bounded, although they are not accurate. **Stable does not mean right.**

### How the error falls

```python
hs = tau * np.array([0.1, 0.05, 0.025, 0.0125])
T = 2e-3
err = np.zeros((3, len(hs)))
for k in range(len(hs)):
    N = round(T / hs[k])
    exact = v0 * np.exp(-T / tau)
    factors = np.array([g_fe(hs[k] / tau), g_be(hs[k] / tau), g_tr(hs[k] / tau)])
    err[:, k] = np.abs(v0 * factors**N - exact)
plt.figure()
plt.loglog(hs / tau, err[0], 'o-', label='forward')
plt.loglog(hs / tau, err[1], 's-', label='backward')
plt.loglog(hs / tau, err[2], 'x-', label='trapezoidal')
plt.legend(loc='lower right')
plt.xlabel('step / time constant'); plt.ylabel('error at 2 ms (V)'); plt.title('Error against step size')
plt.show()
ratio = err[:, :-1] / err[:, 1:]
print(ratio)
```

![Figure 3](lesson.py_images/cell-008-1.png)

```text
[[2.01646977 2.00829173 2.00415715]
 [1.98324193 1.99163817 1.99582545]
 [4.00200208 4.00050013 4.00012501]]
```

Halve the step and Euler's error halves; the trapezoidal error drops to a quarter. That is order 1 and order 2.

### An oscillator: where stability is subtle

For an LC circuit without resistance the energy $\tfrac12 C v^2 + \tfrac12 L i^2$ is constant forever. What do the methods do with it? With $C = L = 1$, the equations are $v' = i$, $i' = -v$.

```python
A = np.array([[0, 1], [-1, 0]])
h = 0.1
I = np.eye(2)
G = [I + h * A, np.linalg.inv(I - h * A), np.linalg.solve(I - h * A / 2, I + h * A / 2)]     # matrices of (1), (2), (3)
for name, matrix in zip(['forward', 'backward', 'trapezoidal'], G):
    y = np.array([1.0, 0.0])
    for _ in range(628):                                        # about ten periods
        y = matrix @ y
    print(f'{name:<12} energy after ten periods: {y @ y:.4f} of the start')
```

```text
forward      energy after ten periods: 517.3956 of the start
backward     energy after ten periods: 0.0019 of the start
trapezoidal  energy after ten periods: 1.0000 of the start
```

Forward Euler invents energy, backward Euler destroys it, the trapezoidal rule keeps it exactly. This is why circuit simulators use the trapezoidal rule.

## Check

**First check:** the methods written as loops must give the powers of the factors. **Second:** `solve_ivp`, a higher-order explicit method with adaptive steps, on a **stiff** problem: two time constants, 1 µs and 1 s. **Third:** our simulator with both methods.

```python
h = 0.5e-3
v = [v0, v0, v0]
for k in range(10):
    v[0] = v[0] + h * (-v[0] / tau)                             # (1)
    v[1] = v[1] / (1 + h / tau)                                 # (2)
    v[2] = (v[2] + h / 2 * (-v[2] / tau)) / (1 + h / (2 * tau))  # (3)
factors = np.array([g_fe(h / tau), g_be(h / tau), g_tr(h / tau)])
assert np.max(np.abs(np.array(v) - v0 * factors**10)) < 1e-12, 'loops and factors'
assert np.all(np.abs(ratio[:2, -1] - 2) < 0.1) and abs(ratio[2, -1] - 4) < 0.1, 'orders'
print('all checks passed')
```

```text
all checks passed
```

A stiff problem is one with very different time constants. The fast one dies at once, but an explicit method must still use steps smaller than it, for the whole duration.

```python
from scipy.integrate import solve_ivp
from circuits import circuit_tran

fast, slow = 1e-6, 1
solution = solve_ivp(lambda t, y: [-y[0] / fast, -y[1] / slow], (0, 0.01), [1, 1])
print(f'solve_ivp needed {len(solution.t)} points for 10 ms')
sim = circuit_tran(['R1 a 0 1k', 'C1 a 0 1n ic=1', 'R2 b 0 1meg', 'C2 b 0 1u ic=1'], 1e-3, 1)
slow_node = sim.v['b']
print(f'trapezoidal: {len(sim.t)} points for 1 s, error at the end {abs(slow_node[-1] - np.exp(-1)):.1e} V')
print('fast_node =', sim.v['a'][:5])

eu = circuit_tran(['R1 a 0 1k', 'C1 a 0 1n ic=1'], 1e-3, 5e-3, 'euler')
print('euler_node =', eu.v['a'])
```

```text
solve_ivp needed 3033 points for 10 ms
trapezoidal: 1001 points for 1 s, error at the end 3.1e-08 V
fast_node = [ 0.9999995  -0.99600749  0.99203141 -0.9880712   0.98412681]
euler_node = [9.99999501e-01 9.99000999e-04 9.98002996e-07 9.97005990e-10
 9.96009980e-13 9.95014965e-16]
```

The simulator takes steps a thousand times longer than the fast time constant and gets the slow part right. But look at the fast node: with the trapezoidal rule it does not die, it **alternates**, because the factor in (3) is close to $-1$. It is bounded but wrong. Backward Euler, with a factor close to 0, gives the honest answer. Simulators often use backward Euler for the first step after a jump.

### Answer

Each value follows from the previous one by (1), (2) or (3). Forward Euler has a maximum step, $2\tau$; the implicit methods have none, but accuracy still sets one: for 1% error use steps of about a tenth of the fastest time that matters.

## Limits

- **Stability for one test equation is not the whole story** for nonlinear circuits.
- **A fixed step wastes time** when the circuit is calm. Real simulators and `solve_ivp` adapt it from an estimate of the error.
- **Jumps need care**: a step that straddles a switching instant loses accuracy (chapter 15.7).

## Exercises

1. What is the largest step for which forward Euler on $\tau$ = 3 ms stays stable?
2. Compute $v$ after 4 steps of backward Euler with $h = \tau$, starting from 8 V.
3. With forward Euler and $h = \tau$, what happens? Why is that not acceptable although it is stable?

### Solutions

```python
print(f'1.  {2*3:g} ms')
print(f'2.  {8/2**4:g} V')
print(f'3.  factor {g_fe(1):g}: the voltage reaches zero in one step, the true one is {100*np.exp(-1):.0f}%')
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
