# 11.5 Sensitivity

**Question.** With real tolerances and a real op-amp, how far is the built filter from the designed one?

**You need:** [chapter 11.3](../03-sallen-key/lesson.m.md) and [chapter 10.7](../../10-operational-amplifiers/07-speed-limits/lesson.m.md). **You get:** sensitivity functions, Monte Carlo and the effect of the op-amp.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R$ tolerance | uniform | ±1% |
| $C$ tolerance | uniform | ±5% |
| $GBW, r_o$ | op-amp | 1 MHz, 100 Ω |

## Equations

The **sensitivity** of a quantity $y$ to a component $x$ is the relative change per relative change:

$$S^y_x = \frac{\partial y}{\partial x}\frac{x}{y} \tag{1}$$

For the unity-gain Sallen-Key with equal resistors,

$$S^{\omega_0}_{R,C} = -\tfrac12, \qquad S^Q_{C_1} = \tfrac12, \quad S^Q_{C_2} = -\tfrac12, \quad S^Q_R = 0 \tag{2}$$

All small. Another popular design uses equal $R$ and $C$ and an amplifier of gain $K$; then $Q = 1/(3-K)$ and

$$S^Q_K = \frac{K}{3-K} = 3Q - 1 \tag{3}$$

which grows with $Q$: the same topology can be robust or fragile.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
wp, ws, Ap, As = 2*np.pi*1e3, 2*np.pi*5e3, 1, 40
e2 = 10**(Ap/10) - 1
n = 4
wc = wp * e2**(-1/(2*n))
p = wc * np.exp(1j*np.pi*(2*np.arange(1, n + 1) + n - 1)/(2*n))
R = 1e4
Q = np.abs(p[:2]) / (-2*np.real(p[:2]))
C1 = 2*Q/(wc*R)
C2 = 1/(2*Q*wc*R)
# sensitivities by finite differences
def q(r1, r2, c1, c2):
    return np.sqrt(r1*r2*c1*c2)/(c2*(r1 + r2))

h = 1e-6
x = [R, R, C1[1], C2[1]]
S = np.zeros(4)
for k in range(4):
    y = list(x)
    y[k] = y[k]*(1 + h)
    S[k] = (q(*y)/q(*x) - 1)/h
print('S = [' + ' '.join(f'{v:.4f}' for v in S) + ']')
```

```text
S = [-0.0000 -0.0000 0.5000 -0.5000]
```

### Monte Carlo

```python
np.random.seed(1)
f = np.logspace(2, 4.3, 200)
s = 1j*2*np.pi*f
N = 300

def tol(v, t):
    return v*(1 + t*(2*np.random.rand() - 1))

runs = np.zeros((N, len(f)))
for m in range(N):
    H = np.ones(len(s))
    for k in range(2):
        r1, r2 = tol(R, 0.01), tol(R, 0.01)
        c1, c2 = tol(C1[k], 0.05), tol(C2[k], 0.05)
        H = H / (1 + s*c2*(r1 + r2) + s**2*r1*r2*c1*c2)
    runs[m, :] = 20*np.log10(np.abs(H))
nom = -10*np.log10(1 + (2*np.pi*f/wc)**(2*n))
upper, lower = np.max(runs, axis=0), np.min(runs, axis=0)
plt.figure(figsize=(6.2, 5.6))
plt.subplot(2, 1, 1); plt.semilogx(f, nom, color=BLUE, linewidth=2)
plt.semilogx(f, upper, '--', color=ORANGE); plt.semilogx(f, lower, '--', color=ORANGE); plt.ylabel('gain (dB)'); plt.title('300 circuits: envelope and deviation')
plt.subplot(2, 1, 2); plt.semilogx(f, upper - nom, color=ORANGE); plt.semilogx(f, lower - nom, color=ORANGE); plt.ylabel('dB'); plt.xlabel('frequency (Hz)')
plt.show()
low = f <= 1000
dev = np.max(np.abs(runs[:, low] - nom[low]))
print(f'dev = {dev:.4f}')
```

![Figure 1](lesson.py_images/cell-007-1.png)

```text
dev = 0.6106
```

### A real op-amp

```python
# one-pole amplifier with output resistance
def amp(inp, out, k):
    return [f'G{k} 0 z{k} {inp} {out} 0.1', f'R{k}8 z{k} 0 1meg',
            f'C{k}8 z{k} 0 {0.1/(2*np.pi*1e6):.9g}', f'E{k} y{k} 0 z{k} 0 1', f'R{k}9 y{k} {out} 100']

g = np.logspace(2, 6.5, 400)
net = (['V1 i 0 ac(1,0)', 'R1 i a 10k', 'R2 a b 10k', f'C1 a m {C1[0]:.9g}', f'C2 b 0 {C2[0]:.9g}',
        'R3 m c 10k', 'R4 c d 10k', f'C3 c o {C1[1]:.9g}', f'C4 d 0 {C2[1]:.9g}'] + amp('b', 'm', 1) + amp('d', 'o', 2))
a = circuit_ac(net, g)
H = a.v['o']
ideal = -10*np.log10(1 + (2*np.pi*g/wc)**(2*n))
plt.figure()
plt.semilogx(g, ideal, '--', color=GRAY, label='ideal')
plt.semilogx(g, 20*np.log10(np.abs(H)), color=BLUE, linewidth=2, label='real op-amps')
plt.ylim(-160, 10); plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)'); plt.title('The stopband stops improving'); plt.legend(loc='lower left')
plt.show()
floor_dB = 20*np.log10(abs(H[-1]))
print(f'floor_dB = {floor_dB:.4f}')
```

![Figure 2](lesson.py_images/cell-009-1.png)

```text
floor_dB = -81.2212
```

## Check

The sensitivities are those of (2), and at high frequency the real circuit is far above the ideal one.

```python
assert np.max(np.abs(S - np.array([0, 0, 0.5, -0.5]))) < 1e-4, '(2)'
assert dev < 1.5, 'passband'
assert 20*np.log10(abs(H[-1])) > ideal[-1] + 40, 'feedthrough'
assert np.max(np.abs(20*np.log10(np.abs(H[g <= 1000])) - ideal[g <= 1000])) < 0.3, 'passband with real op-amp'
print('all checks passed')
```

```text
all checks passed
```

### Answer

In the passband, within about a decibel, mostly because of the capacitors. Far in the stopband the op-amp sets the limit, not the design.

## Limits

- **Uniform tolerances** are an assumption; real parts have other distributions and drift with temperature.
- Add an $RC$ section at the output if the high-frequency floor matters.

## Exercises

1. $S^Q_K$ for $Q = 5$ in the gain-$K$ design?
2. Change of $Q$ for a 1% gain error there?
3. Which parts would you buy at 1%?

### Solutions

```python
print(f'1.  {3*5 - 1:d}')
print(f'2.  about {3*5 - 1:d}%')
print('3.  the capacitors: they dominate the spread')
```

```text
1.  14
2.  about 14%
3.  the capacitors: they dominate the spread
```

## Summary

- Check sensitivity before choosing a topology.
- Monte Carlo shows the spread; a simulation with a real amplifier shows the limits.

**Next:** part 12, digital electronics.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
