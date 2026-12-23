# 18.4 Tolerances: the worst case

**Question.** I build a 1 kHz low-pass filter from a 1 % resistor and a 10 % capacitor, and a gain of 11 from two 1 % resistors. Between which limits can the cutoff and the gain be, and how much of that range comes from the standard values I must choose?

**You need:** [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) and [chapter 10.1](../../10-operational-amplifiers/01-the-ideal-op-amp/lesson.m.md). **You get:** the standard E12 and E24 values and the error of rounding to them, the worst case found by trying every corner, the first-order (sensitivity) estimate of it, and the root-sum-square shortcut that anticipates chapter 18.5.

## The setting

Three small circuits, each a formula of a few component values.

| Circuit | Formula | Components and tolerance |
|---|---|---|
| RC low-pass | $f_c = 1/(2\pi RC)$ | $R$ 1 %, $C = 100$ nF 10 % |
| Divider | $V_{out}/V_{ref} = R_2/(R_1 + R_2)$ | $R_1 \approx 6.8$ kΩ, $R_2 \approx 3.3$ kΩ, both 1 % |
| Amplifier | $G = 1 + R_2/R_1$ | $R_1 = 1$ kΩ, $R_2 = 10$ kΩ, both 1 % |

The tolerances are **limits**: a 1 % resistor is guaranteed to lie within ±1 % of its marked value; nothing is said about where.

## Equations

Resistors are made only in standard values. The **E24** series has 24 values per decade (5 % parts), the **E12** every second one (10 % parts); the values are listed in the code. The nearest standard value to a wanted one is off by up to half the spacing of the series: a **systematic** error, there before any tolerance.

For a quantity $f(x_1, \dots, x_n)$ the *relative sensitivity* to a component is

$$S_i = \frac{x_i}{f}\frac{\partial f}{\partial x_i} \tag{1}$$

and for small deviations $\delta x_i/x_i = t_i$ (the tolerances)

$$\frac{\delta f}{f} \approx \sum_i S_i \, t_i \tag{2}$$

The **worst case** is found by evaluating $f$ at every corner, each component at one of its two limits: $2^n$ evaluations, exact (for a function that is monotonic in each component). Its first-order estimate, the best a hand calculation gives, is

$$\left|\frac{\delta f}{f}\right|_{max} \approx \sum_i |S_i|\, t_i \tag{3}$$

For $f_c$ both sensitivities are $-1$; for the divider $S_{R_1} = -R_1/(R_1+R_2)$ and $S_{R_2} = +R_1/(R_1 + R_2)$ (opposite signs, so the worst case needs the two resistors off in opposite directions). A shortcut for independent errors adds the contributions in quadrature,

$$\left|\frac{\delta f}{f}\right|_{rss} = \sqrt{\sum_i (S_i\,t_i)^2} \tag{4}$$

It is not a limit: it is a typical size, and chapter 18.5 measures how often a real set of parts exceeds it.

## Compute

The E24 values, the nearest standard value, the corners (a loop over the $2^n$ combinations of limits), the sensitivities (1) by a small step, and the three circuits as functions of a vector of component values.

```python
import itertools
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
E24 = np.array([1.0, 1.1, 1.2, 1.3, 1.5, 1.6, 1.8, 2.0, 2.2, 2.4, 2.7, 3.0, 3.3, 3.6, 3.9, 4.3, 4.7, 5.1, 5.6, 6.2, 6.8, 7.5, 8.2, 9.1])
E12 = E24[::2]

def nearest(v, ser):
    d = 10**np.floor(np.log10(v))
    c = np.concatenate([ser*d/10, ser*d, ser*d*10])
    return c[np.argmin(np.abs(np.log(c/v)))]

def corners(f, nom, tol):
    nom, tol = np.array(nom), np.array(tol)
    vals = [f(nom*(1 + tol*np.array(sg))) for sg in itertools.product([-1, 1], repeat=len(nom))]
    return min(vals), max(vals)

def sens(f, nom):
    nom = np.array(nom, dtype=float)
    f0 = f(nom)
    S = []
    for i in range(len(nom)):
        p = nom.copy()
        p[i] *= 1 + 1e-6
        S.append((f(p)/f0 - 1)/1e-6)
    return np.array(S)

fcut = lambda x: 1/(2*np.pi*x[0]*x[1])
ratio = lambda x: x[1]/(x[0] + x[1])
gain = lambda x: 1 + x[1]/x[0]
```

### Choosing the standard values

For 1 kHz with $C = 100$ nF the resistor should be $1/(2\pi \cdot 10^3 \cdot 10^{-7}) = 1\,591.5$ Ω. The divider wants 6.8 kΩ and 3.3 kΩ, which are E24 values (and E12).

```python
Rwanted = 1/(2*np.pi*1e3*100e-9)
R24, R12 = nearest(Rwanted, E24), nearest(Rwanted, E12)
print(f'wanted {Rwanted:.1f} ohm; E24 gives {R24:.0f} ({100*(R24/Rwanted - 1):+.2f} %), E12 gives {R12:.0f} ({100*(R12/Rwanted - 1):+.2f} %)')
print(f'with the E24 value the cutoff is {fcut([R24, 100e-9]):.1f} Hz ({100*(fcut([R24, 100e-9])/1e3 - 1):+.2f} %)')
```

```text
wanted 1591.5 ohm; E24 gives 1600 (+0.53 %), E12 gives 1500 (-5.75 %)
with the E24 value the cutoff is 994.7 Hz (-0.53 %)
```

The E24 resistor puts the cutoff 0.5 % low before any tolerance; the E12 value would put it 6 % low.

### The three worst cases

For each circuit: the corners, the first-order estimate (3) and the root-sum-square (4), as percentages of the nominal value.

```python
names = ['RC cutoff', 'divider', 'amplifier gain']
fs3 = [fcut, ratio, gain]
noms = [[R24, 100e-9], [6800, 3300], [1e3, 10e3]]
tols = [[0.01, 0.10], [0.01, 0.01], [0.01, 0.01]]
lo, hi, fo, rss = np.zeros(3), np.zeros(3), np.zeros(3), np.zeros(3)
for j in range(3):
    f0 = fs3[j](np.array(noms[j]))
    l, h = corners(fs3[j], noms[j], tols[j])
    S = sens(fs3[j], noms[j])
    lo[j], hi[j] = 100*(l/f0 - 1), 100*(h/f0 - 1)
    fo[j] = 100*np.sum(np.abs(S)*tols[j])
    rss[j] = 100*np.sqrt(np.sum((S*np.array(tols[j]))**2))
    print(f'{names[j]:<15} nominal {f0:10.4g}   corners {lo[j]:+6.2f} % .. {hi[j]:+6.2f} %   first order +-{fo[j]:5.2f} %   rss {rss[j]:5.2f} %')
```

```text
RC cutoff       nominal      994.7   corners  -9.99 % .. +12.23 %   first order +-11.00 %   rss 10.05 %
divider         nominal     0.3267   corners  -1.34 % ..  +1.35 %   first order +- 1.35 %   rss  0.95 %
amplifier gain  nominal         11   corners  -1.80 % ..  +1.84 %   first order +- 1.82 %   rss  1.29 %
```

Three things to read in the table:

- The first-order estimate (3) is the corners **to a good approximation** (11.0 % against −10.0 and +12.2 % for the filter): the corners are asymmetric because $f_c \propto 1/(RC)$ is not linear in the tolerances.
- For the divider the sensitivities are $\mp0.67$: with 1 % resistors the ratio is within ±1.35 %, **more** than the 1 % of one resistor but less than the 2 % of two.
- The root-sum-square is smaller than the first-order sum: 10.05 % for the filter, where the capacitor dominates anyway, and 1.3 % for the amplifier gain against 1.8 %.

### The response between the corners

The magnitude of the filter at the nominal cutoff and at the two corners of the table: the cutoff alone hides what the stopband does.

```python
f0 = fcut([R24, 100e-9])
fcs = f0*np.array([1 + lo[0]/100, 1, 1 + hi[0]/100])
f = np.logspace(2, 4, 300)
plt.figure()
for fc, c in zip(fcs, (ORANGE, BLUE, GRAY)):
    plt.semilogx(f, 20*np.log10(1/np.sqrt(1 + (f/fc)**2)), color=c, linewidth=2)
plt.xlabel('frequency (Hz)'); plt.ylabel('gain (dB)'); plt.title('One filter, three cutoffs'); plt.legend(['slowest corner', 'nominal', 'fastest corner'])
plt.show()
at1k = 20*np.log10(1/np.sqrt(1 + (1000/fcs)**2))
print(f'gain at 1 kHz: {at1k[0]:.2f} dB at the corners, {at1k[1]:.2f} dB nominal')
```

![Figure 1](lesson.py_images/cell-010-1.png)

```text
gain at 1 kHz: -3.52 dB at the corners, -3.03 dB nominal
```

## Check

```python
assert R24 == 1600 and R12 == 1500, 'standard values'
assert abs(lo[0] + 9.99) < 0.02 and abs(hi[0] - 12.23) < 0.02, 'filter corners'
assert abs(fo[0] - 11.0) < 0.01, 'first order, filter'
assert abs(rss[0] - 10.05) < 0.01, 'rss, filter'
assert abs(hi[1] - 1.35) < 0.01 and abs(lo[1] + 1.34) < 0.01, 'divider corners'
assert abs(hi[2] - 1.84) < 0.01 and abs(lo[2] + 1.80) < 0.01, 'gain corners'
assert np.all(rss < fo), 'rss is smaller than the sum'
assert np.all(fo > 0.85*np.maximum(np.abs(lo), np.abs(hi))), 'first order is within 15 % of the worst corner'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The filter built with the E24 value 1.6 kΩ has a nominal cutoff of 994.7 Hz and, with a 1 % resistor and a 10 % capacitor, a worst case from 895 Hz to 1 116 Hz (−10.0 % to +12.2 %): the capacitor decides. The gain of 11 is within −1.8 % and +1.8 % with 1 % resistors, the divider ratio within ±1.35 %. Rounding to the E24 series cost 0.5 %, a share that a tighter capacitor would make visible and the E12 value (6 % off) would make dominant.

## Limits

- The worst case is a **limit of the parts**, not a prediction: all components at their limits in the worst direction is very unlikely. Chapter 18.5 counts how unlikely.
- The tolerances are the initial ones. Temperature, ageing and voltage dependence (a ceramic capacitor can lose half of its value under bias) are not in the numbers.
- The corners are exact only for functions monotonic in each component, which these three are.
- The E24 values are those of the standard; the E96 and E192 series (1 % and tighter parts) are not listed here.
- The op-amp of the gain circuit is ideal: its own gain error and offset are chapter 10.6.

## Exercises

1. A 5 % capacitor replaces the 10 % one. What do the corners of the filter become, and what share is then due to the rounding of the resistor?
2. For the gain $1 + R_2/R_1$, which sign of tolerance of $R_1$ and $R_2$ gives the largest gain, and why are the two corners not exactly symmetric?
3. For the divider, show that $S_{R_1} = -S_{R_2}$ and find the nominal ratio for which the worst case is smallest relative to the ratio itself.

### Solutions

1. With $t_R = 1$ % and $t_C = 5$ %, (3) gives 6 %, and the corners are about −5.7 % and +6.3 %; the rounding of the resistor (+0.5 %, a fixed shift) is then of the same order as the resistor's own tolerance.
2. The largest gain has $R_2$ high and $R_1$ low. The sensitivities are $\pm R_2/(R_1 + R_2)$ to first order, but the ratio $R_2/R_1$ is a quotient: $(1.01)/(0.99)$ is a little more than $1 + 2\cdot 0.01$ and $0.99/1.01$ a little less than $1 - 2\cdot 0.01$.
3. $V_{out}/V_{ref} = R_2/(R_1 + R_2)$ gives $S_{R_2} = R_1/(R_1+R_2)$ and $S_{R_1} = -R_1/(R_1+R_2)$ as printed above, so the bound is $2\,t\,R_1/(R_1 + R_2) = 2t\,(1 - \text{ratio})$ relative to the ratio: it falls as the ratio grows towards 1.
