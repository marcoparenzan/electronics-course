# 22.11 Preferred values: why a resistor is 4.7 kΩ and never 4.5 kΩ

**Question.** Shops sell 1.0, 1.2, 1.5, 1.8, 2.2, 2.7, 3.3, 3.9, 4.7, 5.6, 6.8 and 8.2 and then ×10: why these numbers, how many values per decade does a tolerance of 10 %, 5 % or 1 % need, and how far from the value you computed is the nearest one you can buy?

**You need:** [chapter 22.9](../09-real-resistors/lesson.m.md) (real resistors and their tolerance). **You get:** the rule that builds the E-series (a constant ratio between neighbours), the comparison of the steps with the tolerance, a table of the nearest preferred value for five targets in E12, E24 and E96, and the largest error to expect.

## The circuit

There is no circuit: a design target (a resistance computed from a formula) and a shelf of standard values. The targets below are results of calculations in earlier chapters.

| Target | Where it could come from |
|---|---|
| 1 234 Ω | a divider |
| 3 140 Ω | a bias resistor |
| 7 200 Ω | an RC time constant |
| 15 500 Ω | a gain setting |
| 41 000 Ω | a pull-down |

The targets are **chosen for the lesson**.

## Equations

Each series divides a decade into $N$ steps of equal *ratio*, so that the relative step is the same everywhere:

$$v_k = 10^{k/N}, \quad k = 0,\dots,N-1, \qquad \frac{v_{k+1}}{v_k} = 10^{1/N} \tag{1}$$

rounded to two digits (E6, E12, E24) or three (E48, E96). The steps are 46.8 % (E6), 21.2 % (E12), 10.1 % (E24) and 2.43 % (E96).

A series *covers* the decade without gaps if the tolerance bands of neighbours touch: with the tolerance $t$ the band of a value is $[v(1-t),\ v(1+t)]$, so the condition is

$$10^{1/N} \le \frac{1 + t}{1 - t} \tag{2}$$

**Error of the nearest value.** Because the values are equally spaced in the logarithm, the worst case is half a step in ratio: $10^{1/(2N)} - 1$, that is 21 % for E6, 10 % for E12, 4.9 % for E24 and 1.2 % for E96.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

e12 = np.array([1.0, 1.2, 1.5, 1.8, 2.2, 2.7, 3.3, 3.9, 4.7, 5.6, 6.8, 8.2])
e24 = np.array([1.0, 1.1, 1.2, 1.3, 1.5, 1.6, 1.8, 2.0, 2.2, 2.4, 2.7, 3.0, 3.3, 3.6, 3.9, 4.3, 4.7, 5.1, 5.6, 6.2, 6.8, 7.5, 8.2, 9.1])
e96 = np.round(100*10.0**(np.arange(96)/96))/100

def nearest_e(x, ser):
    d = 10**np.floor(np.log10(x))
    m = x/d
    cand = np.append(ser, 10)
    i = np.argmin(np.abs(np.log(cand/m)))
    v = cand[i]*d
    return v, 100*(v/x - 1)

print('series  N    step (%)   tolerance   bands touch?   worst error (%)')
for name, N, t in (('E6', 6, 0.2), ('E12', 12, 0.1), ('E24', 24, 0.05), ('E96', 96, 0.01)):
    st = 10**(1/N)
    ok = st <= (1 + t)/(1 - t)
    print(f'{name:<6s}  {N:<3d}  {100*(st - 1):<9.1f}  {100*t:<10g}  {"yes" if ok else "no":<12s}   {100*(10**(1/(2*N)) - 1):.1f}')
print()
print('computed E12 (unrounded to the table): ')
c12 = np.round(10*10.0**(np.arange(12)/12))/10
print(c12)
print('the table values 2.7, 3.3, 3.9, 4.7 differ from the formula (2.6, 3.2, 3.8, 4.6): the table was fixed by history')
print()
print('target (ohm)   E12 value (err %)        E24 value (err %)        E96 value (err %)')
for x in (1234, 3140, 7200, 15500, 41000):
    v1, e1 = nearest_e(x, e12); v2, e2 = nearest_e(x, e24); v3, e3 = nearest_e(x, e96)
    print(f'{x:<12g}  {v1:<8g} ({e1:+.1f})         {v2:<8g} ({e2:+.1f})         {v3:<8g} ({e3:+.1f})')
xx = np.logspace(2, 3, 200)
er = np.array([nearest_e(x, e12)[1] for x in xx])
plt.figure()
plt.semilogx(xx, er, color=(0.165, 0.471, 0.839), lw=1)
plt.semilogx(xx, 10.1*np.ones_like(xx), color=(0.55, 0.55, 0.55))
plt.semilogx(xx, -10.1*np.ones_like(xx), color=(0.55, 0.55, 0.55))
plt.xlabel('target (ohm)'); plt.ylabel('error of the nearest E12 value (%)')
plt.title('The error stays near half a step')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
series  N    step (%)   tolerance   bands touch?   worst error (%)
E6      6    46.8       20          yes            21.2
E12     12   21.2       10          yes            10.1
E24     24   10.1       5           yes            4.9
E96     96   2.4        1           no             1.2

computed E12 (unrounded to the table): 
[1.  1.2 1.5 1.8 2.2 2.6 3.2 3.8 4.6 5.6 6.8 8.3]
the table values 2.7, 3.3, 3.9, 4.7 differ from the formula (2.6, 3.2, 3.8, 4.6): the table was fixed by history

target (ohm)   E12 value (err %)        E24 value (err %)        E96 value (err %)
1234          1200     (-2.8)         1200     (-2.8)         1240     (+0.5)
3140          3300     (+5.1)         3000     (-4.5)         3160     (+0.6)
7200          6800     (-5.6)         7500     (+4.2)         7150     (-0.7)
15500         15000    (-3.2)         16000    (+3.2)         15400    (-0.6)
41000         39000    (-4.9)         43000    (+4.9)         41200    (+0.5)
```

Each series has equal *ratios* between neighbours: 46.8 % for E6, 21.2 % for E12, 10.1 % for E24 and 2.4 % for E96, and the tolerance that goes with it (20, 10, 5, 1 %) is chosen so that the bands of two neighbours touch (E96 at 1 % leaves small gaps, because the step 2.4 % is just above $(1+t)/(1-t) - 1 = 2.0$ %). The pure formula gives 2.6, 3.2, 3.8, 4.6 where the table has **2.7, 3.3, 3.9, 4.7**: the tables were fixed by hand long ago and are not recomputed. For the five targets the nearest E12 value is wrong by up to **5.6 %** (7 200 Ω becomes 6 800 Ω), the nearest E24 by up to 4.9 % (and over the whole decade up to 11.7 % for E12) and the nearest E96 by **0.7 %** at most (7 200 Ω gives 7 150 Ω).

## Check

```python
assert abs(100*(10**(1/12) - 1) - 21.2) < 0.05 and abs(100*(10**(1/96) - 1) - 2.43) < 0.05, 'step'
assert list(c12[5:9]) == [2.6, 3.2, 3.8, 4.6], 'formula against the table'
v, e = nearest_e(7200, e12)
assert v == 6800 and abs(e + 5.56) < 0.01, 'E12'
v, e = nearest_e(7200, e96)
assert abs(v - 7150) < 1e-6 and abs(e + 0.69) < 0.01, 'E96'
assert np.max(np.abs(er)) < 11.8, 'half step'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A resistor of 4.5 kΩ is not made because it would be in the gap between two neighbours that already cover it: with a tolerance of 10 % the value 4.7 kΩ is between 4.23 and 5.17 kΩ, and 4.5 kΩ is *inside* it. Spacing the values equally in the logarithm makes the relative error the same in every decade, and the number of values per decade is the number that makes the tolerance bands just touch: 6, 12, 24, 96 for 20, 10, 5, 1 %. In design this has a consequence: **do not compute a resistor to four digits**, because you will pick the nearest preferred value and the error is up to half a step (about 10 %, and 11.7 % at worst for E12 where the table has a step of 25 %: 1.2 to 1.5). If the circuit needs a ratio more exact than that, use two resistors (a series or parallel pair) or a trimmer, or a higher series, and let the design absorb the rest (feedback, chapter 9).

## Limits

- The table of E6/E12/E24 is the standard one and not the formula; the values of E48/E96/E192 are computed to three digits and agree with the standard except at a few points, so for production use the published table.
- The error is that of the *value*; the tolerance of the part (up to 10 %, 5 %, 1 %) and the temperature drift add to it (chapter 18.4).
- Two resistors in parallel give a finer choice, but each carries its own tolerance and the result is a little worse than a single 1 % part.
- Capacitors follow E6 and E12 with a looser tolerance (20 % and 10 %); inductors and some voltage references have their own series.
- The nearest value in the *ratio* is not always the best for the circuit: a pull-up or a current-limiting resistor may need the next value *up* for safety.

## Exercises

1. What is the nearest E24 value to 5.4 kΩ and the error?
2. How many different E12 values lie between 100 Ω and 10 kΩ (both included)?
3. Two E12 resistors in series: find a pair that makes 7 200 Ω within 1 %.

### Solutions

1. 5.1 kΩ (−5.6 %) and 5.6 kΩ (+3.7 %): the nearest in ratio is 5.6 kΩ (+3.7 %).
2. Two decades of 12 values plus the final 10 kΩ: $2\cdot12 + 1 = 25$.
3. 6 800 Ω + 390 Ω = 7 190 Ω (−0.14 %), or 5 600 + 1 500 = 7 100 (−1.4 %, too far): the first pair works.
