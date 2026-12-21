# 1.2 Resistance and real resistors

**Question.** A sensor needs 2 mA, within 5%, from a 5 V supply. Which resistor do we buy, and how many boards out of a thousand will work?

**You need:** [chapter 1.1](../01-charge-current-voltage-power/lesson.m.md) (current, voltage, power, signs). **You get:** Ohm's law, the values that exist in shops, and a way to compute with parts that are never exact.

## The circuit

| Symbol | Meaning | Unit |
|---|---|---|
| $V$ | supply voltage | volt, V |
| $R$ | resistance | ohm, Ω = V/A |
| $G$ | conductance, $1/R$ | siemens, S = A/V |
| $\rho$ | resistivity of a material | Ω m |
| $\ell,\ A$ | length and section of a wire | m, m² |
| $a,\ b$ | relative tolerance of the supply and of the resistor | none |

The current enters the resistor at its $+$ mark: the passive sign convention of chapter 1.1.

```matlab
schematic({
  'vsource 0,3 0,0 @left V'
  'current 0,3 4,3 i'
  'resistor 4,3 4,0 @left R'
  'wire 4,0 0,0'
  'voltage 5,2.6 5,0.4 v'
}, 'One supply, one resistor')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Why current follows voltage

Chapter 1.1 found the current carried by $N$ free electrons per cubic metre that drift at the speed $u$ in a wire of section $A$:

$$i = N e A\,u \tag{1}$$

What sets $u$? The voltage pushes the electrons, and the atoms of the metal keep stopping them. In most materials the average speed is proportional to the voltage per metre. The constant $\mu$ is called mobility:

$$u = \mu\,\frac{v}{\ell} \tag{2}$$

Put (2) in (1):

$$i = \frac{N e \mu A}{\ell}\,v$$

Everything in front of $v$ is fixed by the material and the shape. Its inverse is the **resistance**:

$$v = R\,i, \qquad R = \rho\,\frac{\ell}{A}, \qquad \rho = \frac{1}{N e \mu} \tag{3}$$

This is **Ohm's law**. A longer wire resists more, a thicker one less.

### A resistor always absorbs

From chapter 1.1, $p = v\,i$. Replace $v$, or $i$, with (3):

$$p = R\,i^2 = \frac{v^2}{R} \tag{4}$$

A square is never negative. With the passive convention this means that a resistor always absorbs power, whichever way the current flows. The energy becomes heat.

## Compute

### The wires of chapter 1.1

There we called the wires ideal. With (3) we can check: copper, section 1.5 mm², 5 m to the lamp and 5 m back, carrying 1.75 A.

```matlab
rho = 1.68e-8;              % resistivity of copper at 20 C, ohm m
A   = 1.5e-6;               % m^2
len = 2 * 5;                % there and back, m
i   = 1.75;                 % A

Rw = rho * len / A;         % (3)
printf('wire: %.3f ohm, loses %.2f V and %.2f W\n', Rw, Rw*i, Rw*i^2)
```

```text
wire: 0.112 ohm, loses 0.20 V and 0.34 W
```

About 0.2 V out of 12: "ideal" was a fair approximation, not the truth.

### The resistor we would like

From (3), $R = V/i$.

```matlab
V = 5;  target = 2e-3;
R = V / target              % ohm
p = V^2 / R                 % (4), watt
```

```text
R = 2500
p = 0.0100
```

A 2500 Ω resistor that can stand 10 mW. Power is no problem: even the small ones stand 100 mW or more. But nobody sells 2500 Ω.

### The values that exist

A factory cannot make every value. It makes a few per decade, spaced by a constant **ratio**, because what matters is the relative error. With $n$ values per decade:

$$R_k = 10^{\,k/n}, \qquad k = 0, 1, \dots, n-1 \tag{5}$$

How many are needed? A part marked $R$ with tolerance $b$ lies between $R(1-b)$ and $R(1+b)$. There are no gaps if the top of each interval touches the bottom of the next. With $r = 10^{1/n}$ as the ratio between neighbours:

$$R(1+b) = r\,R(1-b) \quad\Rightarrow\quad b = \frac{r-1}{r+1} \tag{6}$$

```matlab
for n = [12 24 96]
  r = 10^(1/n);
  printf('E%-3d ratio %.4f   tolerance without gaps %.1f%%\n', n, r, 100*(r-1)/(r+1))
end
```

```text
E12  ratio 1.2115   tolerance without gaps 9.6%
E24  ratio 1.1007   tolerance without gaps 4.8%
E96  ratio 1.0243   tolerance without gaps 1.2%
```

So the series E12, E24 and E96 were born with 10%, 5% and 1% parts. The E96 values are (5) rounded to three digits. The E12 and E24 values are older and follow (5) only roughly, so we list them.

The closest value is the one with the smallest **ratio** to the target, that is the smallest distance between logarithms.

```matlab
E12 = [10 12 15 18 22 27 33 39 47 56 68 82] / 10;
E24 = [10 11 12 13 15 16 18 20 22 24 27 30 33 36 39 43 47 51 56 62 68 75 82 91] / 10;
E96 = round(100 * 10.^((0:95)/96)) / 100;      % (5)

function R = nearest(series, wanted)
  decade = 10^floor(log10(wanted));
  values = [series 10] * decade;               % 10 is the first of the next decade
  [~, k] = min(abs(log(values / wanted)));
  R = values(k);
end

chosen    = [nearest(E12, R) nearest(E24, R) nearest(E96, R)];
tolerance = [0.10 0.05 0.01];
names     = {'E12', 'E24', 'E96'};
for k = 1:3
  printf('%s  %4g ohm  %3g%%   nominal current %.3f mA\n', names{k}, chosen(k), 100*tolerance(k), 1000*V/chosen(k))
end
```

```text
E12  2700 ohm   10%   nominal current 1.852 mA
E24  2400 ohm    5%   nominal current 2.083 mA
E96  2490 ohm    1%   nominal current 2.008 mA
```

The limits are 1.9 mA and 2.1 mA. The E12 part misses them even when it is perfect. The E24 part looks fine. Is it?

### The worst case

The supply is not exact either: suppose $a = 2\%$. The current is largest when the voltage is highest and the resistance lowest:

$$i_{max} = \frac{V(1+a)}{R(1-b)}, \qquad i_{min} = \frac{V(1-a)}{R(1+b)} \tag{7}$$

For small tolerances, $\frac{1+a}{1-b} \approx 1 + a + b$. In words: when quantities are multiplied or divided, their relative errors add up.

```matlab
a = 0.02;  low = 1.9e-3;  high = 2.1e-3;
imax = V*(1+a) ./ (chosen .* (1-tolerance));   % (7)
imin = V*(1-a) ./ (chosen .* (1+tolerance));
for k = 1:3
  if imin(k) >= low && imax(k) <= high, verdict = 'always good'; else, verdict = 'some boards fail'; end
  printf('%s  from %.3f to %.3f mA   %s\n', names{k}, 1000*imin(k), 1000*imax(k), verdict)
end
```

```text
E12  from 1.650 to 2.099 mA   some boards fail
E24  from 1.944 to 2.237 mA   some boards fail
E96  from 1.948 to 2.069 mA   always good
```

The E96 part is safe. The E24 part can fail, but the worst case does not say how **often**.

### Building a hundred thousand boards

We let chance choose each part inside its tolerance, compute the current, and count. This is the **Monte Carlo** method. We assume that every value inside the tolerance is equally likely.

$$i = \frac{V(1+x)}{R(1+y)}, \qquad x \in [-a, a], \quad y \in [-b, b] \tag{8}$$

```matlab
rng(1)                                         % same random numbers at every run
boards = 100000;
x = a * (2*rand(1, boards) - 1);               % the same supplies for the three series
y = 2*rand(1, boards) - 1;
current = zeros(3, boards);
for k = 1:3
  current(k,:) = V*(1+x) ./ (chosen(k) * (1 + tolerance(k)*y));      % (8)
end
good = mean(current >= low & current <= high, 2);
for k = 1:3, printf('%s  %5.1f%% of the boards are good\n', names{k}, 100*good(k)), end
```

```text
E12   37.3% of the boards are good
E24   58.1% of the boards are good
E96  100.0% of the boards are good
```

```matlab
blue = [0.165 0.471 0.839];
figure('Position', [0 0 620 620])
for k = 1:3
  subplot(3,1,k); hold on
  counts = hist(1000*current(k,:), 1.6:0.01:2.4);
  top = 1.15 * max(counts);
  fill([1.9 2.1 2.1 1.9], [0 0 top top], [0.93 0.93 0.91])
  stairs_x = [1.6:0.01:2.4; 1.6:0.01:2.4];
  stairs_y = [0 counts; counts 0];
  fill(stairs_x(:)', stairs_y(:)', blue)
  xlim([1.6 2.6]); ylim([0 top])
  ylabel('boards')
  text(2.27, 0.80*top, sprintf('%s: %g ohm, %g%%', names{k}, chosen(k), 100*tolerance(k)))
  text(2.27, 0.60*top, sprintf('%.1f%% good', 100*good(k)))
  if k == 1, title('Current of 100000 boards'), end
end
xlabel('current (mA); the grey band is the accepted range')
```

![Figure 2](lesson.m_images/cell-016-1.png)

## Check

### The same number by geometry

The Monte Carlo result for E24 can be found without chance. Every board is a point $(y, x)$ inside a rectangle of sides $2b$ and $2a$, and all points are equally likely. From (8), the current is below $i_{high}$ when

$$x \le c\,(1+y) - 1, \qquad c = \frac{i_{high}\,R}{V} \tag{9}$$

That is a straight line. The good fraction is the part of the rectangle below the line. The lower limit plays no role here, because (7) gave a smallest current above 1.9 mA.

The line enters the rectangle at the bottom, $x=-a$, and leaves it at the top, $x=a$. Call the two points $y_1$ and $y_2$:

$$y_1 = \frac{1-a}{c} - 1, \qquad y_2 = \frac{1+a}{c} - 1$$

Right of $y_2$ the whole height is good. Between $y_1$ and $y_2$ half of it is, on average. Left of $y_1$ nothing is:

$$P = \frac{(b - y_2) + \tfrac12 (y_2 - y_1)}{2b} \tag{10}$$

### How precise is a count?

With $n$ boards and a true fraction $P$, the count fluctuates around $P$ by about

$$\sigma = \sqrt{\frac{P(1-P)}{n}} \tag{11}$$

A difference of more than $4\sigma$ would almost surely be an error, not bad luck.

```matlab
b  = tolerance(2);  R24 = chosen(2);
c  = high * R24 / V;                           % (9)
y1 = (1-a)/c - 1;
y2 = (1+a)/c - 1;
assert(-b < y1 && y2 < b && imin(2) > low, 'the line must cross bottom and top')

P     = ((b - y2) + (y2 - y1)/2) / (2*b)       % (10)
sigma = sqrt(P*(1-P)/boards);                  % (11)
distance = (good(2) - P) / sigma               % in units of sigma

assert(abs(distance) < 4, 'Monte Carlo and geometry disagree')
assert(good(3) == 1, 'the worst case says that E96 never fails')
```

```text
P = 0.5794
distance = 0.9896
```

```matlab
figure; hold on
shown = 1:1500;
isgood = current(2,shown) <= high;
px = 100*b*y(shown);  py = 100*x(shown);
plot(px(isgood),  py(isgood),  'o', 'Color', [0.165 0.471 0.839], 'MarkerSize', 3)
plot(px(~isgood), py(~isgood), 'x', 'Color', [0.922 0.408 0.204], 'MarkerSize', 4)
plot(100*[y1 y2], 100*[-a a], 'k', 'LineWidth', 2)
legend('good', 'current too high', 'limit, equation (9)')
xlim([-5 5]); ylim([-2 3.6])
xlabel('error of the resistor (%)'); ylabel('error of the supply (%)')
title('1500 boards with the E24 resistor')
```

![Figure 3](lesson.m_images/cell-019-1.png)

### Answer

Buy the 2490 Ω, 1% resistor of the E96 series: all the boards work. With the 2400 Ω, 5% part about 420 boards out of a thousand would fail, although its nominal current is correct. **A design is not a value; it is a value with its tolerance.**

## Limits

- **Not everything obeys Ohm's law.** It needs a constant $\mu$ in (2). The lamp of chapter 1.1 does not have it: the filament heats up, and $v/i$ grows with the voltage. Diodes and transistors will be even further away.

```matlab
v_lamp = [3 6 12];
i_lamp = 1.75 * (v_lamp/12).^0.55;             % the law of chapter 1.1
printf('lamp at %4.1f V:  v/i = %.2f ohm\n', [v_lamp; v_lamp ./ i_lamp])
```

```text
lamp at  3.0 V:  v/i = 3.67 ohm
lamp at  6.0 V:  v/i = 5.02 ohm
lamp at 12.0 V:  v/i = 6.86 ohm
```

- **Temperature moves the value.** A common part changes by up to 100 millionths per degree: over 50 degrees that is 0.5%, half of the tolerance of a 1% part.
- **Power heats it.** Above its rated power a resistor drifts and then burns. Good practice stays below half of the rating.
- **Equal likelihood is an assumption.** Real batches cluster around some value, often not the marked one. The worst case (7) does not depend on this assumption; the percentages do.
- **At high frequency** a resistor is also a small capacitor and a small inductor (chapter 3.8).

## Exercises

1. An electric heater is marked 230 V, 2000 W. Find its current and its resistance.
2. A 12 V device draws 5 A through copper wires of 2.5 mm². How far can it be, if the wires may lose at most 3% of the voltage?
3. You need 1 mA from 3.3 V. Choose the E24 value. With 1% on both the supply and the resistor, between which limits does the current lie?

### Solutions

```matlab
% 1: current from p = v i, then Ohm's law
i1 = 2000/230;  R1 = 230/i1;
printf('1.  %.2f A, %.1f ohm\n', i1, R1)

% 2: largest resistance from Ohm's law, length from (3); half of it, for there and back
Rmax = 0.03*12 / 5;
printf('2.  %.1f m\n', Rmax * 2.5e-6 / rho / 2)

% 3
R3 = nearest(E24, 3.3/1e-3);
printf('3.  %g ohm, from %.3f to %.3f mA\n', R3, 3300*0.99/(R3*1.01), 3300*1.01/(R3*0.99))
```

```text
1.  8.70 A, 26.5 ohm
2.  5.4 m
3.  3300 ohm, from 0.980 to 1.020 mA
```

## Summary

- $v = R\,i$, with $R = \rho\,\ell/A$. A resistor always absorbs, $p = R\,i^2$.
- Commercial values are spaced by a constant ratio, matched to the tolerance.
- In products and quotients the relative errors add up. The worst case gives the limits, Monte Carlo gives the frequency.

**Next:** [chapter 1.3](../03-kirchhoffs-two-laws/lesson.m.md) connects more than two components, and needs two laws to keep track of them.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapters 2 and 3, for the subject. The E series are those of the standard IEC 60063. The resistivity of copper is the usual handbook value at 20 °C. The sensor, its limits and the tolerances of the supply are made up for this lesson.
