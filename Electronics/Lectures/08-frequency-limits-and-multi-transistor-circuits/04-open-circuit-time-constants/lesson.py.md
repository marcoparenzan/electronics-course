# 8.4 Open-circuit time constants

**Question.** Can we estimate the bandwidth of a circuit with several capacitors without computing its poles?

**You need:** [chapter 8.3](../03-the-miller-effect/lesson.m.md) and [chapter 4.10](../../04-poles-zeros-and-frequency-response/10-poles-of-a-circuit-from-its-matrix/lesson.m.md). **You get:** a method that also tells which capacitor to attack.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_\pi, C_\mu, C_L$ | capacitors | 60, 4, 20 pF |
| $R_{k}^{0}$ | resistance seen by $C_k$, others open | |

```python
from circuits import schematic

schematic([
    'resistor 0,3 0,0 @left R_s',
    'capacitor 2,3 2,0 C_{pi}',
    'capacitor 2,3 5,3 C_{mu}',
    'icontrolled 5,3 5,0 g_m v',
    'capacitor 7,3 7,0 C_L',
    'resistor 9,3 9,0 R_L',
    'wire 0,3 2,3',
    'wire 5,3 9,3',
    'wire 0,0 9,0',
], 'Input off: what resistance does each capacitor see?')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Turn the input off. For each capacitor, open all the others and find the resistance $R_k^0$ across it. Then

$$f_H \approx \frac{1}{2\pi \sum_k R_k^0 C_k} \tag{1}$$

The sum is **exactly** the coefficient of $s$ in the denominator, $a_1 = \sum 1/(-p_k)$. So (1) is pessimistic but never far when one pole dominates, and the largest term points to the culprit. For $C_\mu$:

$$R_\mu^0 = R_s' + R_L + g_m R_s' R_L \tag{2}$$

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc, circuit_ac

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
gm, rpi, Rs, RL = 40e-3, 3750, 600, 4.7e3
C = np.array([60e-12, 4e-12, 20e-12])
Rp = 1 / (1/Rs + 1/rpi)
names = ['C_pi', 'C_mu', 'C_L']
base = [f'R1 b 0 {Rp:.9g}', 'G1 c 0 b 0 40m', 'R3 c 0 4.7k']
ports = [('b', '0'), ('b', 'c'), ('c', '0')]
R0 = np.zeros(3)
for k, (p, n) in enumerate(ports):
    d = circuit_dc(base + [f'I1 {n} {p} 1'])
    def v(node):
        return 0.0 if node == '0' else d.v[node]          # ground is 0
    R0[k] = v(p) - v(n)
    print(f'{names[k]:<5} sees {abs(R0[k]):8.0f} ohm;  time constant {1e9*abs(R0[k])*C[k]:6.1f} ns')
R0 = np.abs(R0)
fH = 1 / (2*np.pi*np.sum(R0*C))
print(f'fH = {fH:.4e}')
```

```text
C_pi  sees      517 ohm;  time constant   31.0 ns
C_mu  sees   102459 ohm;  time constant  409.8 ns
C_L   sees     4700 ohm;  time constant   94.0 ns
fH = 2.9756e+05
```

### Against the exact poles

The method of chapter 4.10 with the matrices of this circuit.

```python
G = np.array([[1/Rp, 0], [gm, 1/RL]])
Cm = np.array([[C[0] + C[1], -C[1]], [-C[1], C[1] + C[2]]])
p = np.sort(np.real(np.linalg.eigvals(np.linalg.solve(Cm, G))))      # minus the poles, rad/s
print(f'poles at -{p[0]/(2*np.pi*1e3):.0f} kHz and -{p[1]/(2*np.pi*1e6):.0f} MHz')
a1 = np.sum(1/p)
f = np.logspace(3, 8, 3000)
ac = circuit_ac(['V1 s 0 ac(1,0)', 'R1 s b 600', 'R2 b 0 3750', 'C1 b 0 60p', 'C2 b c 4p', 'G1 c 0 b 0 40m', 'R3 c 0 4.7k', 'C3 c 0 20p'], f)
M = np.abs(ac.v['c'])
true_fH = f[M < M[0]/np.sqrt(2)][0]
print(f'true_fH = {true_fH:.4e}')
```

```text
poles at -302 kHz and -23 MHz
true_fH = 3.0257e+05
```

```python
plt.figure()
plt.bar([1, 2, 3], 1e9*R0*C)
plt.ylabel('time constant (ns)'); plt.title('1: C_pi, 2: C_mu, 3: C_L')
plt.show()
```

![Figure 2](lesson.py_images/cell-009-1.png)

## Check

The sum of time constants equals $a_1$ from the poles; (2); and the estimate is close to the true corner.

```python
assert abs(a1/np.sum(R0*C) - 1) < 1e-9, 'a1'
assert abs(R0[1] - (Rp + RL + gm*Rp*RL)) < 1e-6*R0[1], '(2)'
assert fH <= true_fH and fH > 0.85*true_fH, '(1)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, within a few per cent here, and the bars show that $C_\mu$ is responsible for most of the limit.

## Limits

- **It fails with complex poles** or when zeros are near.
- **Coupling capacitors** are treated as shorts here (they belong to the low end).

## Exercises

1. $f_H$ if $C_L = 0$?
2. Effect of halving $R_L$ on the $C_\mu$ term?
3. Gain times bandwidth here?

### Solutions

```python
print(f'1.  {1/(2*np.pi*np.sum(R0[:2]*C[:2]))/1e3:.0f} kHz')
print(f'2.  from {1e9*R0[1]*C[1]:.0f} to {1e9*C[1]*(Rp + RL/2 + gm*Rp*RL/2):.0f} ns')
print(f'3.  {M[0]*true_fH/1e6:.0f} MHz')
```

```text
1.  361 kHz
2.  from 410 to 206 ns
3.  49 MHz
```

## Summary

- $1/2\pi\sum R^0C$ estimates the bandwidth.
- The biggest term is the one to reduce.

**Next:** [chapter 8.5](../05-multistage-amplifiers/lesson.m.md) puts stages in series.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
