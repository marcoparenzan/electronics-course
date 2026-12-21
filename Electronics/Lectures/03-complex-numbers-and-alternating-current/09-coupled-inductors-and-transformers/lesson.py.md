# 3.9 Coupled inductors and transformers

**Question.** An amplifier with 100 Ω output must drive a loudspeaker of 8 Ω. Can a transformer give the loudspeaker all the power the amplifier can give?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) and [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md) (maximum power). **You get:** mutual inductance, turns ratio, reflected impedance and leakage.

## The circuit

| Symbol | Meaning |
|---|---|
| $L_1, L_2$ | primary and secondary inductance |
| $M$ | mutual inductance |
| $k = M/\sqrt{L_1 L_2}$ | coupling, from 0 to 1 |
| $n = N_1/N_2$ | turns ratio |

```python
from circuits import schematic

schematic([
    'acsource 0,3 0,0 @left V',
    'resistor 0,3 2,3 R_s',
    'inductor 2,3 2,0 @left L_1',
    'inductor 3.5,3 3.5,0 L_2',
    'resistor 6,3 6,0 R_L',
    'wire 3.5,3 6,3',
    'wire 0,0 2,0',
    'wire 3.5,0 6,0',
], 'A transformer between source and load')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

### Two coils that share flux

The flux of each coil passes in part through the other. Each voltage depends on **both** currents:

$$\begin{aligned} V_1 &= j\omega L_1 I_1 + j\omega M I_2 \\ V_2 &= j\omega M I_1 + j\omega L_2 I_2 \end{aligned} \tag{1}$$

with $M = k\sqrt{L_1 L_2}$. Currents enter both coils at the dotted ends.

### The ideal transformer

With $k = 1$ all flux is shared: the voltage per turn is the same, $V_1/V_2 = N_1/N_2 = n$, and $L_1/L_2 = n^2$. If also $L_1$ is very large, the currents are in the ratio $1/n$.

### Reflected impedance

With load $Z_L$ on the secondary, $V_2 = -I_2 Z_L$. Eliminate $I_2$ from (1):

$$Z_{in} = \frac{V_1}{I_1} = j\omega L_1 + \frac{\omega^2 M^2}{j\omega L_2 + Z_L} \tag{2}$$

For an ideal transformer this becomes $Z_{in} \approx n^2 Z_L$: **a transformer multiplies impedances by the square of the turns ratio**.

### Matching

Maximum power (chapter 1.5) needs $n^2 R_L = R_s$:

$$n = \sqrt{R_s/R_L} \tag{3}$$

The part of the flux that is not shared, the **leakage**, acts as a series inductance $(1-k^2)L_1$ and cuts high frequencies. The finite $L_1$ cuts low ones.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

Rs, RL = 100, 8
n = np.sqrt(Rs / RL)                    # (3)
L1, k = 0.2, 0.999                      # an audio transformer
L2 = L1 / n**2
M = k * np.sqrt(L1 * L2)
leak = (1 - k**2) * L1                  # H, leakage seen from the primary
print(f'n = {n:.5g}, leakage = {leak:.5g} H')
```

```text
n = 3.5355, leakage = 0.0003998 H
```

```python
def mutual_matrix(w, L1, L2, M, Rs, RL):                                # (1) with source and load
    return np.array([[Rs + 1j * w * L1, 1j * w * M], [1j * w * M, RL + 1j * w * L2]])

def transfer(f, L1, L2, M, Rs, RL, V):
    w = 2 * np.pi * np.atleast_1d(f)
    p = np.zeros(len(w))
    Zin = np.zeros(len(w), dtype=complex)
    for q in range(len(w)):
        i = np.linalg.solve(mutual_matrix(float(w[q]), L1, L2, M, Rs, RL), np.array([V, 0]))
        p[q] = RL * abs(i[1])**2 / 2                                    # peak phasors
        Zin[q] = V / i[0] - Rs
    return p, Zin

V = 1
f = np.logspace(1, 6, 301)
p, Zin = transfer(f, L1, L2, M, Rs, RL, V)
pmax = V**2 / (8 * Rs)
```

```python
direct = RL / (Rs + RL)**2 * V**2 / 2
at_1k = transfer(1000, L1, L2, M, Rs, RL, V)[0][0]
print(f'available {1000*pmax:.2f} mW, without transformer {1000*direct:.2f} mW, with it at 1 kHz {1000*at_1k:.2f} mW')

plt.figure()
plt.semilogx(f, p / pmax, color=(0.165, 0.471, 0.839), linewidth=2, label='through the transformer')
plt.semilogx([10, 1e6], [direct / pmax, direct / pmax], color=(0.922, 0.408, 0.204), linewidth=2, label='direct connection')
plt.legend(loc='lower center')
plt.xlabel('frequency (Hz)'); plt.ylabel('power, relative to the maximum'); plt.title('Matching 100 ohm to 8 ohm')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

```text
available 1.25 mW, without transformer 0.34 mW, with it at 1 kHz 1.25 mW
```

The transformer is good over a band: at low frequency $j\omega L_1$ shorts the source, at high frequency the leakage blocks it.

## Check

**First:** formula (2) against the matrix. **Second:** the reflected impedance near $n^2 R_L$ in the middle band. **Third:** conservation: the source power splits between the resistors.

```python
w = 2 * np.pi * f
formula = 1j * w * L1 + (w * M)**2 / (1j * w * L2 + RL)
assert np.max(np.abs(Zin - formula) / np.abs(formula)) < 1e-10, '(2)'
at = int(np.argmin(np.abs(f - 3000)))
assert abs(Zin[at].real - n**2 * RL) / (n**2 * RL) < 0.01, 'reflected impedance'
i = np.linalg.solve(mutual_matrix(float(w[at]), L1, L2, M, Rs, RL), np.array([V, 0]))
given = (V * np.conj(i[0])).real / 2
used = (Rs * abs(i[0])**2 + RL * abs(i[1])**2) / 2
assert abs(given - used) < 1e-12, 'energy'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, over a band: with $n$ = 3.54, the loudspeaker sees the maximum, 1.25 mW for 1 V, against 0.34 mW when connected directly. A real transformer also loses some power in its wire and core.

## Limits

- **The core saturates** if the flux is too large: a low note or a DC current distorts.
- **Winding resistance and core losses** are left out here.
- **Capacitance between windings** adds a resonance at high frequency.
- **A transformer does not pass DC**, and isolates input from output, which a resistor cannot.

## Exercises

1. 230 V to 12 V: what turns ratio?
2. A 4 Ω load behind $n$ = 10 looks like what?
3. With $k$ = 0.99 and $L_1$ = 1 H, how large is the leakage?

### Solutions

```python
print(f'1.  n = {230/12:.2f}')
print(f'2.  {100*4:g} ohm')
print(f'3.  {1000*(1 - 0.99**2):.1f} mH')
```

```text
1.  n = 19.17
2.  400 ohm
3.  19.9 mH
```

## Summary

- Coupled coils: $V = j\omega [L]\,I$ with mutual term $M$.
- Ideal: voltages scale by $n$, impedances by $n^2$.
- Leakage and finite inductance limit the band.

**Next:** [chapter 3.10](../10-fourier/lesson.m.md) takes any periodic signal apart into sines.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 3, for the subject. The transformer values are made up for this lesson.
