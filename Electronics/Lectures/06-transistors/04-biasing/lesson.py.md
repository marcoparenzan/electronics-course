# 6.4 Biasing

**Question.** Transistors of one type have $\beta$ from 100 to 400. How do we place the operating point so that it does not care?

**You need:** [chapter 6.2](../02-characteristic-curves/lesson.m.md) and [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md). **You get:** the four-resistor bias and a Monte Carlo test of it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{CC}$ | supply | 12 V |
| $R_1, R_2$ | base divider | 47 kΩ, 10 kΩ |
| $R_C, R_E$ | collector, emitter | 4.7 kΩ, 1 kΩ |
| $\beta$ | | 100 to 400 |
| $T$ | junction temperature | 0 to 70 °C |

```python
from circuits import schematic

schematic([
    'vsource 0,5 0,0 @left V_{CC}',
    'wire 0,5 5,5',
    'resistor 3,5 3,2.5 @left R_1',
    'resistor 3,2.5 3,0 @left R_2',
    'wire 3,2.5 4,2.5',
    'npn 5,2.5',
    'resistor 5,5 5,3.5 R_C',
    'resistor 5,1.5 5,0 R_E',
    'wire 0,0 5,0',
], 'Four-resistor bias')
```

![Figure 1](lesson.py_images/cell-002-1.svg)

## Equations

Thevenin of the divider: $V_{th} = V_{CC}\dfrac{R_2}{R_1+R_2}$, $R_{th} = R_1 \parallel R_2$. Around the base loop:

$$I_C = \beta\,\frac{V_{th} - V_{BE}}{R_{th} + (\beta+1)R_E} \tag{1}$$

If $(\beta+1)R_E \gg R_{th}$ then $I_C \approx (V_{th} - V_{BE})/R_E$: **no $\beta$**. The emitter resistor is feedback: more current raises the emitter, which reduces $v_{BE}$.

The simple alternative, one resistor to the base, gives $I_C = \beta (V_{CC}-V_{BE})/R_B$: everything depends on $\beta$.

### Temperature

$$I_S(T) = I_S(300)\left(\frac{T}{300}\right)^3 \exp\!\left[\frac{E_g}{k}\left(\frac1{300} - \frac1T\right)\right] \tag{2}$$

## Compute

200 random transistors: $\beta$ uniform in 100 to 400, temperature in 0 to 70 °C.

```python
import numpy as np
import matplotlib.pyplot as plt
from circuits import circuit_dc

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
np.random.seed(1)
N = 200
fixed, divider = np.zeros(N), np.zeros(N)
for k in range(N):
    b = 100 + 300 * float(np.random.rand())
    T = 273.15 + 70 * float(np.random.rand())
    saturation = 1e-14 * (T / 300)**3 * np.exp(1.12 / 8.617333262e-5 * (1 / 300 - 1 / T))
    q = f'npn bf={b:.6g} is={saturation:.6g} t={T:.6g}'
    r = circuit_dc(['V1 v 0 12', 'R1 v b 2.2meg', 'R2 v c 4.7k', 'Q1 c b 0 ' + q])
    fixed[k] = r.current['Q1']
    r = circuit_dc(['V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', 'R4 e 0 1k', 'Q1 c b e ' + q])
    divider[k] = r.current['Q1']

def spread(x):
    return (np.max(x) - np.min(x)) / np.mean(x)

print(f'one resistor: {1e3*np.min(fixed):.2f} to {1e3*np.max(fixed):.2f} mA (spread {100*spread(fixed):.0f}%)')
print(f'four resistors: {1e3*np.min(divider):.2f} to {1e3*np.max(divider):.2f} mA (spread {100*spread(divider):.0f}%)')
```

```text
one resistor: 0.52 to 2.07 mA (spread 120%)
four resistors: 1.29 to 1.48 mA (spread 14%)
```

```python
n = np.arange(1, N + 1)
plt.figure()
plt.plot(n, 1e3 * np.sort(fixed), color=ORANGE, linewidth=2, label='one resistor')
plt.plot(n, 1e3 * np.sort(divider), color=BLUE, linewidth=2, label='four resistors')
plt.legend(loc='upper left'); plt.xlabel('transistor, sorted'); plt.ylabel('collector current (mA)'); plt.title('The same 200 transistors in two circuits')
plt.show()
```

![Figure 2](lesson.py_images/cell-007-1.png)

## Check

Formula (1), with $V_{BE}$ taken from the solution, against the solver for one device.

```python
r = circuit_dc(['V1 v 0 12', 'R1 v b 47k', 'R2 b 0 10k', 'R3 v c 4.7k', 'R4 e 0 1k', 'Q1 c b e npn bf=200'])
vbe = r.v['b'] - r.v['e']
Vth, Rth = 12 * 10 / 57, 47e3 * 10e3 / 57e3
model = 200 * (Vth - vbe) / (Rth + 201 * 1e3)
assert abs(model / r.current['Q1'] - 1) < 1e-3, '(1)'
assert spread(divider) < 0.3 and spread(fixed) > 3 * spread(divider), 'stability'
print('all checks passed')
```

```text
all checks passed
```

### Answer

With a divider and an emitter resistor the current moves little; with one base resistor it follows $\beta$, and for the largest values the transistor comes close to saturation.

## Limits

- **$R_E$ costs signal gain** unless bypassed by a capacitor (chapter 7.3).
- **Resistor tolerances** add their own spread.

## Exercises

1. $I_C$ from the approximation, with $V_{BE} = 0.65$ V?
2. Collector voltage then?
3. Current taken by the divider, compared with the base current?

### Solutions

```python
I = (Vth - 0.65) / 1e3
print(f'1.  {1e3*I:.2f} mA')
print(f'2.  {12 - 4.7e3*I:.2f} V')
print(f'3.  {1e6*12/57e3:.0f} uA against {1e6*I/200:.0f} uA')
```

```text
1.  1.46 mA
2.  5.16 V
3.  211 uA against 7 uA
```

## Summary

- Design so that $\beta$ drops out.
- Test a design over the spread of parts, not for one.

**Next:** [chapter 6.5](../05-the-jfet/lesson.m.md): a transistor driven by voltage alone.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics.
