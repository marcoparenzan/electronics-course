# 26.7 Reading the value of a part: colour bands and printed codes

**Question.** A resistor shows yellow, violet, red, gold; a tiny SMD resistor says "472", another "4701", a ceramic capacitor "104" and another "225". What are their values and tolerances, and how do you write a value back as bands or as a code without a table at hand?

**You need:** [lesson 1.9](../../01-circuits-constant-in-time/09-units-prefixes-and-orders-of-magnitude/lesson.m.md) (prefixes) and [lesson 22.11](../../22-components-and-wiring/11-preferred-values-and-the-e-series/lesson.m.md) (preferred values). **You get:** a decoder and an encoder for 4-band and 5-band colour codes, the decoding of 3-digit and 4-digit SMD codes and of the capacitor code in picofarads, and a check that each value read is a preferred value.

## The circuit

No circuit: a handful of parts on the bench, read with a magnifier.

| Part | Marking |
|---|---|
| through-hole resistor | yellow violet red gold |
| through-hole resistor | brown black black orange brown (5 bands) |
| through-hole resistor | red red orange gold |
| SMD resistors | 472, 4701, 1R0, 101 |
| ceramic capacitors | 104, 225, 471 |

The markings are **chosen for the lesson**.

## Equations

**Colour digits:** black 0, brown 1, red 2, orange 3, yellow 4, green 5, blue 6, violet 7, grey 8, white 9; as a multiplier gold is $10^{-1}$ and silver $10^{-2}$. Tolerance band: brown 1 %, red 2 %, gold 5 %, silver 10 %.

A 4-band code is two digits and a multiplier, a 5-band code three digits and a multiplier:

$$R = (10\,d_1 + d_2)\cdot10^{m} \quad\text{or}\quad R = (100\,d_1 + 10\,d_2 + d_3)\cdot10^{m} \tag{1}$$

**SMD codes** use the same rule with numbers: "472" is $47\cdot10^2$, "4701" is $470\cdot10^1$; an R marks the decimal point ("1R0" = 1.0 Ω).

**Capacitor code:** the same three digits give the value in **picofarads**: "104" = $10\cdot10^4$ pF = 100 nF.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

names = ['black', 'brown', 'red', 'orange', 'yellow', 'green', 'blue', 'violet', 'grey', 'white']

def colour_value(bands):
    nd = 2 if len(bands) == 4 else 3
    v = 0
    for b in bands[:nd]:
        v = 10*v + names.index(b)
    m = bands[nd]
    e = -1 if m == 'gold' else -2 if m == 'silver' else names.index(m)
    return v*10.0**e

def smd_value(code):
    if 'R' in code:
        return float(code.replace('R', '.'))
    return float(code[:-1])*10**int(code[-1])

def colour_bands(v):
    e = int(np.floor(np.log10(v))) - 1
    dd = int(round(v/10**e))
    return f'{names[dd//10]} {names[dd % 10]} {names[e]}'

r1 = colour_value(['yellow', 'violet', 'red', 'gold'])
r2 = colour_value(['brown', 'black', 'black', 'orange', 'brown'])
r3 = colour_value(['red', 'red', 'orange', 'gold'])
print(f'yellow violet red gold        = {r1:g} ohm (5 %: {r1*0.95:g} to {r1*1.05:g})')
print(f'brown black black orange brown = {r2:g} ohm (1 %)')
print(f'red red orange gold           = {r3:g} ohm')
print()
for c in ('472', '4701', '1R0', '101'):
    print(f'SMD {c:<5s} = {smd_value(c):g} ohm')
print()
for c in ('104', '225', '471'):
    pf = smd_value(c)
    print(f'capacitor {c} = {pf:g} pF = {pf/1e3:g} nF = {pf/1e6:g} uF')
print()
for v in (330, 1000, 4700, 56000, 2.2e6):
    print(f'{v:<8g} ohm -> {colour_bands(v)}')
e12 = np.array([1.0, 1.2, 1.5, 1.8, 2.2, 2.7, 3.3, 3.9, 4.7, 5.6, 6.8, 8.2])
for v in (r1, r3, smd_value('472')):
    m = v/10**np.floor(np.log10(v))
    print(f'{v:g} is in E12: {int(np.any(np.abs(e12 - m) < 1e-9))}')
d = np.arange(10)
plt.figure()
plt.semilogy(d, 10.0**d, 'o-', color=(0.165, 0.471, 0.839), lw=2)
plt.xlabel('colour digit of the multiplier band'); plt.ylabel('multiplier')
plt.title('The third band (fourth in 5-band codes) is a power of ten')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
yellow violet red gold        = 4700 ohm (5 %: 4465 to 4935)
brown black black orange brown = 100000 ohm (1 %)
red red orange gold           = 22000 ohm

SMD 472   = 4700 ohm
SMD 4701  = 4700 ohm
SMD 1R0   = 1 ohm
SMD 101   = 100 ohm

capacitor 104 = 100000 pF = 100 nF = 0.1 uF
capacitor 225 = 2.2e+06 pF = 2200 nF = 2.2 uF
capacitor 471 = 470 pF = 0.47 nF = 0.00047 uF

330      ohm -> orange orange brown
1000     ohm -> brown black red
4700     ohm -> yellow violet red
56000    ohm -> green blue orange
2.2e+06  ohm -> red red green
4700 is in E12: 1
22000 is in E12: 1
4700 is in E12: 1
```

Yellow, violet, red, gold is $47\cdot10^2$ = **4 700 Ω** within 5 % (4 465 to 4 935 Ω); brown, black, black, orange, brown is $100\cdot10^3$ = 100 kΩ within 1 %; red, red, orange, gold is 22 kΩ. The SMD codes 472 and 4701 are both 4.7 kΩ (three digits for 5 % parts, four for 1 %), 1R0 is 1 Ω and 101 is 100 Ω — not 101 Ω. The capacitor 104 is 100 000 pF = **100 nF**, 225 is 2.2 µF and 471 is 470 pF. Backwards, 330 Ω is orange-orange-brown, 4.7 kΩ yellow-violet-red and 2.2 MΩ red-red-green; all the values read belong to E12.

## Check

```python
assert r1 == 4700 and r2 == 100000 and r3 == 22000, 'colour bands'
assert smd_value('472') == 4700 and smd_value('4701') == 4700 and smd_value('1R0') == 1 and smd_value('101') == 100, 'SMD codes'
assert smd_value('104') == 1e5 and smd_value('225') == 2.2e6, 'capacitor codes'
assert colour_bands(4700) == 'yellow violet red' and colour_bands(330) == 'orange orange brown', 'encoder'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Every marking system is the same idea: significant digits followed by a power of ten. The colour code writes the digits as colours (black 0 to white 9, in the order of the rainbow between brown and violet) and then a multiplier band and a tolerance band; the printed codes write the same digits as numbers, the last digit being the exponent; capacitors use picofarads as the unit, so 104 is 100 nF, the commonest decoupling capacitor. Two habits avoid mistakes: read the bands from the end *away* from the tolerance band (gold or silver is always at the right), and check that the result is a preferred value — a resistor that reads as 4 300 Ω on a board full of E12 parts was probably read backwards or in bad light. When in doubt, measure it out of circuit (lesson 26.2).

## Limits

- Colours are hard to tell apart under yellow light or on a heated part (red, orange and brown; blue and violet), and some manufacturers use bodies of colours that confuse the bands.
- Six-band resistors add a temperature coefficient band; zero-ohm links have a single black band.
- 1 % SMD resistors in the smallest packages use the EIA-96 code (two digits for one of the 96 values and a letter for the multiplier), which needs a table.
- Capacitors carry also a voltage and a dielectric code (X7R, C0G), and electrolytics print the value in clear; the tolerance letters (J 5 %, K 10 %, M 20 %) follow the value.
- The decoder assumes valid input; a real program would check the colour names and the code lengths.

## Exercises

1. Which bands does 68 kΩ have (4 bands)?
2. What is the value of the SMD code 333, and of a capacitor 333?
3. A 5-band resistor reads red, violet, black, black, brown: what is it?

### Solutions

1. Blue, grey, orange (and the tolerance band).
2. 33 kΩ; 33 nF.
3. $270\cdot10^0 = 270\ \Omega$, 1 %.
