# 5.2 The diode equation and the load line

**Question.** A diode and a 1 kΩ resistor hang on 5 V. What current flows?

**You need:** [chapter 5.1](../01-semiconductors-and-the-pn-junction/lesson.m.md) and [chapter 1.5](../../01-circuits-constant-in-time/05-thevenin-norton-maximum-power/lesson.m.md). **You get:** the exponential law, the load line, and three ways to solve one circuit.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V, R$ | supply and resistor | 5 V, 1 kΩ |
| $I_S$ | saturation current | $10^{-14}$ A |
| $n$ | ideality factor | 1 |
| $V_t$ | thermal voltage | 25.85 mV |

```matlab
schematic({
  'vsource 0,3 0,0 @left V'
  'resistor 0,3 3,3 R'
  'diode 3,3 3,0 D'
  'wire 3,0 0,0'
  'voltage 4.5,2.6 4.5,0.4 v'
}, 'Source, resistor, diode')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### The diode

$$i = I_S\left(e^{v/(nV_t)} - 1\right) \tag{1}$$

Reverse: $i \approx -I_S$, practically nothing. Forward: every increase of $v$ by

$$\Delta v = nV_t \ln 10 \approx 60\ \text{mV (for } n = 1) \tag{2}$$

multiplies the current by ten.

### The resistor's side

$$i = \frac{V - v}{R} \tag{3}$$

This is a straight line in the $(v, i)$ plane, the **load line**: all that the rest of the circuit allows. The operating point is where it crosses (1). Because of Thevenin (chapter 1.5) any linear circuit reduces to such a line.

### Three solutions

1. **Constant drop**: $v = 0.7$ V, so $i = (V - 0.7)/R$.
2. **Iteration**: from (1), $v = nV_t \ln(i/I_S + 1)$; from (3), $i = (V-v)/R$. Alternate.
3. **Root finding**: solve $f(v) = I_S(e^{v/nV_t}-1) - (V-v)/R = 0$.

## Compute

```matlab
V = 5;  R = 1e3;  Is = 1e-14;  Vt = 8.617333262e-5*300;
diode = @(v) Is*(exp(v/Vt) - 1);

i1 = (V - 0.7)/R                              % constant drop

v = 0.7;
for k = 1:5
  i = (V - v)/R;
  v = Vt*log(i/Is + 1);
  printf('iteration %d: v = %.6f V\n', k, v)
end

vq = fzero(@(v) diode(v) - (V - v)/R, [0 1]);
iq = (V - vq)/R;
printf('operating point: %.4f V, %.4f mA\n', vq, 1000*iq)
```

```text
i1 = 0.0043
iteration 1: v = 0.692499 V
iteration 2: v = 0.692544 V
iteration 3: v = 0.692544 V
iteration 4: v = 0.692544 V
iteration 5: v = 0.692544 V
operating point: 0.6925 V, 4.3075 mA
```

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
u = linspace(0, 0.76, 500);
figure; hold on
plot(u, 1000*diode(u), 'Color', blue, 'LineWidth', 2)
plot([0 0.76], 1000*(V - [0 0.76])/R, 'Color', orange, 'LineWidth', 2)
plot(vq, 1000*iq, 'ko')
ylim([0 8]); xlabel('diode voltage (V)'); ylabel('current (mA)'); title('The load line meets the diode')
legend('diode', 'load line', 'Location', 'northwest')
```

![Figure 2](lesson.m_images/cell-006-1.png)

```matlab
u = linspace(0.4, 0.75, 200);
figure; semilogy(u, diode(u), 'Color', blue, 'LineWidth', 2)
xlabel('diode voltage (V)'); ylabel('current (A)'); title('On a logarithmic axis the exponential is a straight line')
```

![Figure 3](lesson.m_images/cell-007-1.png)

## Check

The circuit solver, which knows the diode, must find the same point.

```matlab
r = circuit_dc({'V1 a 0 5', 'R1 a d 1k', 'D1 d 0'});
printf('solver: %.4f V\n', r.v(strcmp('d', r.nodes)))
assert(abs(r.v(strcmp('d', r.nodes)) - vq) < 1e-6, 'solver')
assert(abs(v - vq) < 1e-6, 'iteration')
assert(abs(diode(vq + Vt*log(10))/diode(vq) - 10) < 1e-6, '(2)')
disp('all checks passed')
```

```text
solver: 0.6925 V
all checks passed
```

### Answer

4.31 mA, with 0.69 V on the diode. The crude guess of 0.7 V is within a quarter of a percent.

## Limits

- **$I_S$ grows fast with temperature**: at constant current the voltage falls about 2 mV per kelvin.
- **At large currents** the resistance of the silicon adds to the voltage.
- **The constant-drop model fails** at small supply voltages.

## Exercises

1. Current with $V = 1$ V, by root finding, against the constant-drop guess.
2. How much does $v$ change if the current doubles?
3. Two such diodes in series on 5 V and 1 kΩ: current?

### Solutions

```matlab
v1 = fzero(@(v) diode(v) - (1 - v)/R, [0 1]);
printf('1.  %.3f mA against %.3f mA\n', 1000*(1 - v1)/R, 0.3)
printf('2.  %.1f mV\n', 1000*Vt*log(2))
v2 = fzero(@(v) diode(v) - (V - 2*v)/R, [0 1]);
printf('3.  %.3f mA\n', 1000*(V - 2*v2)/R)
```

```text
1.  0.371 mA against 0.300 mA
2.  17.9 mV
3.  3.624 mA
```

## Summary

- $i = I_S(e^{v/nV_t}-1)$: 60 mV per decade.
- The load line is the rest of the circuit.
- Alternating between the two equations converges here.

**Next:** [chapter 5.3](../03-newtons-method/lesson.m.md) solves any circuit with diodes.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on diodes.
