# 19.1 When a wire is a line

**Question.** Chapter 1 treats a wire as a point: the same voltage everywhere. A trace of 30 cm on a board carries an edge of 1 ns. Is it still a point, and what does it do if it is not?

**You need:** [chapter 2.2](../../02-circuits-with-memory/02-the-inductor/lesson.m.md), [chapter 2.1](../../02-circuits-with-memory/01-the-capacitor/lesson.m.md) and [chapter 2.7](../../02-circuits-with-memory/07-companion-models/lesson.m.md). **You get:** the line as a ladder of small inductors and capacitors, its characteristic impedance $Z_0 = \sqrt{L'/C'}$ and delay, what a matched line does to an edge, and the rule that says when the delay can be ignored: $T \ll t_r$.

## The circuit

A pair of conductors of length $\ell$ has an inductance $L'$ and a capacitance $C'$ **per metre**. Cut into $N$ equal pieces it is a ladder: a series inductor $L'\ell/N$ and a shunt capacitor $C'\ell/N$ per piece. The source has a resistance $R_s$ and the load is a resistor $R_L$.

| Symbol | Meaning | Value |
|---|---|---|
| $L'$, $C'$ | inductance and capacitance per metre | 250 nH/m, 100 pF/m |
| $\ell$ | length | 0.3 m |
| $N$ | pieces in the model | 60 |
| $R_s,\ R_L$ | source and load | to be chosen |
| $t_r$ | rise time of the source step | to be varied |

The per-metre values are of the size of a trace on a circuit board; they are **chosen for the lesson**, not measured on a board.

```python
from circuits import schematic

schematic([
    'terminal 0,6 @left V_s',
    'resistor 0,6 2,6 R_s',
    'inductor 2,6 4,6 L',
    'inductor 4,6 6,6 L',
    'dot 3,6',
    'capacitor 3,6 3,3 C',
    'ground 3,3',
    'capacitor 5,6 5,3 C',
    'dot 5,6',
    'ground 5,3',
    'wire 6,6 8,6',
    'resistor 8,6 8,3 R_L',
    'ground 8,3',
], 'Two pieces of the ladder, and the load')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

For a piece of length $dx$ the voltage and current obey the **telegrapher's equations**

$$\frac{\partial v}{\partial x} = -L'\,\frac{\partial i}{\partial t}, \qquad \frac{\partial i}{\partial x} = -C'\,\frac{\partial v}{\partial t} \tag{1}$$

Eliminating the current gives a wave equation. Its solutions are shapes that travel without changing, forwards or backwards, with the speed and the ratio of voltage to current

$$u = \frac{1}{\sqrt{L'C'}}, \qquad Z_0 = \sqrt{\frac{L'}{C'}} \tag{2}$$

$Z_0$ is a **resistance**: it is what a line looks like to the source before the signal has had time to reach the end. The delay of the whole line is

$$T = \frac{\ell}{u} = \ell\sqrt{L'C'} \tag{3}$$

If the line is closed on $R_L = Z_0$ the wave finds a resistor that behaves exactly like more line: nothing is reflected, the load voltage is the source voltage divided by $R_s + Z_0$ times $Z_0$, delayed by $T$. With $R_s = R_L = Z_0$ and a source step of height 1,

$$v_{out}(t) = \tfrac12\,v_s(t - T) \tag{4}$$

If the line were a point, $v_{out}$ would be $\tfrac12 v_s(t)$ with no delay. The difference between the two is the **error of treating the wire as a point**. For a ramp of rise time $t_r$ it is largest on the ramp, and its size is

$$\max\left|v_{out} - \tfrac12 v_s(t)\right| \approx \frac12\min\left(1,\ \frac{T}{t_r}\right) \tag{5}$$

so the wire is a point to within 5 % when $t_r \ge 10\,T$.

## Compute

The ladder is advanced with the explicit scheme of the companion models: the capacitor voltages from the currents, then the inductor currents from the new voltages. The step $\Delta t$ is half the time constant $\sqrt{LC}$ of one piece, which keeps the scheme stable. The two ends are the source (with $R_s$) and the load (with $R_L$).

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Lp, Cp, length, N = 250e-9, 100e-12, 0.3, 60
Z0 = np.sqrt(Lp/Cp)
u = 1/np.sqrt(Lp*Cp)
T = length/u

def ladder(tr, Rs, RL, tend):
    L, C = Lp*length/N, Cp*length/N
    dt = 0.5*np.sqrt(L*C)
    n = int(tend/dt)
    t = np.arange(n)*dt
    v, i = np.zeros(N), np.zeros(N + 1)
    vin, vout = np.zeros(n), np.zeros(n)
    for k in range(n):
        vs = min(1.0, t[k]/tr) if tr > 0 else 1.0
        i[0] = (vs - v[0])/Rs
        i[N] = v[N - 1]/RL
        v = v + dt/C*(i[:N] - i[1:])
        i[1:N] = i[1:N] + dt/L*(v[:-1] - v[1:])
        vin[k], vout[k] = v[0], v[-1]
    return t, vin, vout

print(f'Z0 = {Z0:.1f} ohm, speed {u:.2e} m/s, delay of {length} m: {T*1e9:.2f} ns')
```

```text
Z0 = 50.0 ohm, speed 2.00e+08 m/s, delay of 0.3 m: 1.50 ns
```

### A matched line

An almost instantaneous step (50 ps) into the matched line. The voltage at the sending end of the line jumps to one half at once, the voltage at the load follows after the delay $T$.

```python
t, vin, vout = ladder(0.05e-9, Z0, Z0, 8e-9)
i50 = np.argmax(vout >= 0.25)
print(f'half of the final value reached at {t[i50]*1e9:.3f} ns; T = {T*1e9:.3f} ns; final value {vout[-1]:.4f}')
plt.figure()
plt.plot(t*1e9, vin, color=BLUE, linewidth=2)
plt.plot(t*1e9, vout, color=ORANGE, linewidth=2)
plt.plot([T*1e9, T*1e9], [0, 0.6], color=GRAY)
plt.xlabel('time (ns)'); plt.ylabel('V'); plt.title('The load sees the step one delay later'); plt.legend(['sending end', 'load', 'T'])
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
half of the final value reached at 1.525 ns; T = 1.500 ns; final value 0.4991
```

The load reaches half of its final value at 1.5 ns, the delay (3); the final value is $\tfrac12$, as the divider $Z_0/(R_s + Z_0)$ says.

### Slowing the edge

The same line with rise times from $T/2$ to $20\,T$. The error is the largest difference between the load voltage and $\tfrac12 v_s(t)$, the voltage of a point wire; the last column is the estimate (5).

```python
ratios = np.array([0.5, 1, 2, 5, 10, 20])
err = np.zeros(len(ratios))
for j, r in enumerate(ratios):
    tr = r*T
    t, vin, vout = ladder(tr, Z0, Z0, tr + 4*T)
    vs = np.minimum(1, t/tr)
    err[j] = np.max(np.abs(vout - 0.5*vs))
    print(f'tr/T = {r:4.1f}: error {err[j]:.4f}, estimate (5) {0.5*min(1, 1/r):.4f}')
plt.figure()
plt.loglog(ratios, err, 'o-', color=BLUE, linewidth=2)
plt.loglog(ratios, 0.5*np.minimum(1, 1/ratios), color=GRAY, linewidth=1.5)
plt.xlabel('rise time / delay'); plt.ylabel('error of the point model (V per V)'); plt.title('Slow edges see a wire'); plt.legend(['simulation', 'estimate (5)'])
plt.show()
```

![Figure 3](lesson.py_images/cell-009-1.png)

```text
tr/T =  0.5: error 0.5000, estimate (5) 0.5000
tr/T =  1.0: error 0.4924, estimate (5) 0.5000
tr/T =  2.0: error 0.2475, estimate (5) 0.2500
tr/T =  5.0: error 0.0990, estimate (5) 0.1000
tr/T = 10.0: error 0.0495, estimate (5) 0.0500
tr/T = 20.0: error 0.0248, estimate (5) 0.0250
```

The estimate (5) follows the simulation within 3 %. At $t_r = 10\,T$ the wire is a point to 5 %; at $t_r = T$ the point model is wrong by half of the signal. For a 0.3 m trace $T = 1.5$ ns: a logic edge of 1 ns is faster than the delay, an audio signal is a million times slower.

## Check

```python
assert abs(Z0 - 50) < 1e-9 and abs(T - 1.5e-9) < 1e-15, '(2) and (3)'
assert abs(t[i50] - T) < 0.1e-9, 'the half level is reached after T'
assert abs(vout[-1] - 0.5) < 0.01, 'final value'
assert np.max(np.abs(err/(0.5*np.minimum(1, 1/ratios)) - 1)) < 0.03, 'estimate (5)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A pair of conductors with 250 nH/m and 100 pF/m is a line of $Z_0 = 50$ Ω and a delay of 5 ns per metre. Closed on 50 Ω, it delivers the edge unchanged after the delay (1.5 ns for 0.3 m), and splits the source voltage in half with $R_s = Z_0$. Treating it as a point is an error of $\tfrac12 T/t_r$ of the step: acceptable when the edge is ten times slower than the delay, wrong when the edge is faster than the delay.

## Limits

- The line is **lossless** and its conductors have no resistance; real traces lose some amplitude and round the edge. Chapter 19.5 meets the resistance of capacitors; the loss of lines is not treated in this part.
- The ladder with 60 pieces has a bandwidth of about 12 GHz and a little dispersion: the corners of the edge are slightly rounded, which is why the 50 % point and not the foot of the edge is used for the delay.
- $L'$ and $C'$ are constants. For a real trace they depend on the width, the distance from the return plane and the board material, and on frequency.
- Only the resistive terminations $R_s$ and $R_L$ are used here; the reflections for $R_L \ne Z_0$ are chapter 19.2.
- The return conductor is not drawn: the line is a pair, and the current in the return is the same as in the signal conductor.

## Exercises

1. A signal travels at $2\times10^8$ m/s. How long is the line whose delay equals a 1 ns edge?
2. Which rise time makes a 0.3 m trace a point to within 2 %?
3. The inductance per metre is doubled by a poor return path, $C'$ unchanged. What happens to $Z_0$ and to the delay?

### Solutions

1. $\ell = uT = 2\times10^8 \cdot 10^{-9} = 0.2$ m: any trace longer than 20 cm is longer than an edge of 1 ns.
2. From (5), $\tfrac12 T/t_r \le 0.02$ gives $t_r \ge 25\,T = 37.5$ ns.
3. $Z_0 \propto \sqrt{L'}$ rises by $\sqrt2$ to 70.7 Ω and the delay $\propto\sqrt{L'}$ by the same factor, to 2.1 ns: a worse return path makes the line both slower and higher in impedance, and the 50 Ω source is then mismatched.
