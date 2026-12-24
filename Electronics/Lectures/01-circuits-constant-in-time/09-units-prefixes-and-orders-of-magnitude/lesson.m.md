# 1.9 Units, prefixes and orders of magnitude

**Question.** A capacitor says "4n7", a resistor "2k2", a datasheet says "3.3 µs" and "150 mA": how do the prefixes work, how do you write a result so that nobody has to count zeros, and how do you check in two seconds that an answer has the right *size* and the right *unit* before trusting it?

**You need:** [lesson 1.1](../01-charge-current-voltage-power/lesson.m.md) (charge, current, voltage, power). **You get:** the table of prefixes from pico to giga, an engineering-notation function that prints any value with the right prefix, three rules of unit arithmetic (kΩ·µF = ms), and an estimate of how many electrons pass in a second at 1 mA.

## The circuit

There is no circuit in this lesson: it is the *language* of the others. The quantities below are small examples of a resistor, a capacitor, an inductor and a current.

| Quantity | Value | Written with a prefix |
|---|---|---|
| resistor | 2 200 Ω | 2.2 kΩ ("2k2") |
| capacitor | 0.0000000047 F | 4.7 nF ("4n7") |
| time | 0.0000033 s | 3.3 µs |
| current | 0.15 A | 150 mA |

The values are **chosen for the lesson**.

## Equations

A prefix is a power of ten, always a multiple of three in engineering notation:

$$\text{pico } 10^{-12},\ \text{nano } 10^{-9},\ \text{micro } 10^{-6},\ \text{milli } 10^{-3},\ \text{kilo } 10^{3},\ \text{mega } 10^{6},\ \text{giga } 10^{9} \tag{1}$$

To print a value $x$, take the exponent $e = 3\lfloor \log_{10}|x|/3 \rfloor$ and write $x/10^{e}$ with the prefix of $e$; the number in front is then between 1 and 999.

**Unit arithmetic.** Units multiply like numbers, so a product of resistance and capacitance is a time:

$$\Omega\cdot\mathrm{F} = \mathrm{s}, \qquad \frac{\mathrm{H}}{\Omega} = \mathrm{s}, \qquad \mathrm{V}\cdot\mathrm{A} = \mathrm{W} \tag{2}$$

and the prefixes add as exponents: $\mathrm{k}\Omega\cdot\mu\mathrm{F} = 10^{3}\cdot10^{-6} = 10^{-3} = \mathrm{ms}$.

**Order of magnitude.** The number of charge carriers in a current is $N = I/q$ per second, with $q = 1.602\times10^{-19}$ C.

## Compute

```matlab
function s = eng(x, unit)
  pf = {'p', 'n', 'u', 'm', '', 'k', 'M', 'G'};
  i = floor(log10(abs(x))/3);
  i = min(max(i, -4), 3);
  s = sprintf('%.3g %s%s', x/10^(3*i), pf{i + 5}, unit);
end
disp('value                 engineering notation')
vals = [2200 4.7e-9 3.3e-6 0.15 47e-12 1.5e6 0.00022 68000];
uns = {'ohm', 'F', 's', 'A', 'F', 'Hz', 'H', 'ohm'};
for i = 1:length(vals)
  printf('%-20g  %s\n', vals(i), eng(vals(i), uns{i}))
end
disp(' ')
disp('R           C           R*C          expressed')
pairs = [1e3 1e-6; 1e6 1e-12; 1e3 1e-9; 10e3 100e-9; 100e3 10e-6];
for i = 1:5
  t = pairs(i, 1)*pairs(i, 2);
  printf('%-10s  %-10s  %-11g  %s\n', eng(pairs(i, 1), 'ohm'), eng(pairs(i, 2), 'F'), t, eng(t, 's'))
end
disp(' ')
q = 1.602e-19;
for I = [1e-3 1e-6 1e-9]
  printf('current %-8s: %.3g electrons per second\n', eng(I, 'A'), I/q)
end
disp(' ')
printf('the current of a 5 V, 2.2 kohm resistor: %s; the power: %s\n', eng(5/2200, 'A'), eng(5^2/2200, 'W'))
k = -12:3:9;
figure
semilogy(k, 10.^k, 'o-', 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
xlabel('exponent of the prefix'), ylabel('multiplier')
title('The prefixes are the steps of a ladder of powers of ten')
```

```text
value                 engineering notation
2200                  2.2 kohm
4.7e-09               4.7 nF
3.3e-06               3.3 us
0.15                  150 mA
4.7e-11               47 pF
1.5e+06               1.5 MHz
0.00022               220 uH
68000                 68 kohm
 
R           C           R*C          expressed
1 kohm      1 uF        0.001        1 ms
1 Mohm      1 pF        1e-06        1 us
1 kohm      1 nF        1e-06        1 us
10 kohm     100 nF      0.001        1 ms
100 kohm    10 uF       1            1 s
 
current 1 mA    : 6.24e+15 electrons per second
current 1 uA    : 6.24e+12 electrons per second
current 1 nA    : 6.24e+09 electrons per second
 
the current of a 5 V, 2.2 kohm resistor: 2.27 mA; the power: 11.4 mW
```

![Figure 1](lesson.m_images/cell-002-1.png)

The function prints 2 200 Ω as **2.2 kΩ**, 4.7e-9 F as **4.7 nF**, 3.3e-6 s as 3.3 µs and 0.15 A as 150 mA (the micro sign is written "u" in the program output). The products of resistance and capacitance come out in time units with no calculation of zeros: 1 kΩ·1 µF = 1 ms, 1 MΩ·1 pF = 1 µs, 1 kΩ·1 nF = 1 µs, 10 kΩ·100 nF = 1 ms and 100 kΩ·10 µF = 1 s. One milliampere is **6.24×10¹⁵** electrons per second; a nanoampere is still 6.24×10⁹. A resistor of 2.2 kΩ at 5 V passes 2.27 mA and dissipates 11.4 mW.

## Check

```matlab
assert(strcmp(eng(2200, 'ohm'), '2.2 kohm') && strcmp(eng(4.7e-9, 'F'), '4.7 nF'), 'prefixes')
assert(strcmp(eng(0.15, 'A'), '150 mA') && strcmp(eng(1e3*1e-6, 's'), '1 ms'), 'milli')
assert(abs(1e-3/q - 6.24e15) < 0.01e15, 'electrons')
assert(abs(5/2200*1e3 - 2.273) < 0.001 && abs(5^2/2200*1e3 - 11.36) < 0.01, 'resistor')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The prefix is not decoration, it is a way to keep the *number* between 1 and 999 and the *exponent* in the unit, so that the exponent is carried by a letter and not counted in zeros. Three habits protect against the commonest errors: (1) convert everything to the base unit before multiplying, or keep the prefixes as exponents and add them; (2) check the **unit** of the result (a time from $RC$, a frequency from $1/RC$, a power from $VI$); (3) check the **size** with an estimate in the head (5 V over 2.2 kΩ is a bit over 2 mA, not 20 mA and not 0.2 mA). In the notation of components, the letter replaces the decimal point: 4n7 is 4.7 nF and 2k2 is 2.2 kΩ, so the point cannot be lost in print.

## Limits

- Capital and small letters matter: m is milli and M is mega (a "1 MΩ" and a "1 mΩ" differ by 10⁹), and the micro sign is often written u or µ.
- The prefixes are for engineering notation (multiples of three); *centi* (cm) and *deci* exist but are not used for electrical values.
- A value written with more digits than its tolerance justifies ("4.7231 kΩ" for a 5 % resistor) claims an accuracy it does not have; two digits are enough.
- The binary prefixes of memory (kibi, mebi: 1 024) are different from the decimal ones used here.
- The electrons per second count the carriers; in a metal they move at a fraction of a millimetre per second, while the signal travels near the speed of light (chapter 19).

## Exercises

1. Write 0.0000047 F, 47 000 Ω and 0.0033 A with a prefix.
2. What is 22 kΩ · 47 nF in engineering notation?
3. How many electrons per second pass in a current of 20 mA?

### Solutions

1. 4.7 µF, 47 kΩ, 3.3 mA.
2. $22\cdot10^{3}\cdot47\cdot10^{-9} = 1034\cdot10^{-6}$ s $= 1.03$ ms.
3. $0.02/1.602\times10^{-19} = 1.25\times10^{17}$ per second.
