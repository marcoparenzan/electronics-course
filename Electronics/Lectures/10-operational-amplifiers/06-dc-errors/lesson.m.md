# 10.6 DC errors

**Question.** An amplifier of gain 100 for a sensor shows an output with no input. Where does it come from and how large can it be?

**You need:** [chapter 10.1](../01-the-ideal-op-amp/lesson.m.md). **You get:** offset voltage, bias and offset currents, finite gain, and an error budget.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{OS}$ | input offset voltage | 2 mV max |
| $I_B, I_{OS}$ | bias, offset current | 500 nA, 50 nA |
| $R_1, R_2$ | | 1 kΩ, 99 kΩ |
| $R_3$ | on the plus input | 0 or $R_1\parallel R_2$ |

```matlab
schematic({
  'vsource 0,2.5 0,0 @left v_{in}'
  'resistor 0,2.5 1.8,2.5 R_1'
  'wire 1.8,2.5 2.5,2.5'
  'wire 1.8,2.5 1.8,4'
  'resistor 1.8,4 5.5,4 R_2'
  'wire 5.5,4 5.5,2'
  'opamp 4,2'
  'wire 2.5,1.5 2.5,0'
  'wire 5.5,2 6.5,2'
  'wire 0,0 6.5,0'
}, 'The non-ideal sources are added at the inputs')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Model the real op-amp as an ideal one with three sources. By superposition, with $G = 1 + R_2/R_1$:

$$v_o = G\,V_{OS} + R_2 I_{B-} - G\,R_3 I_{B+} \tag{1}$$

With $R_3 = R_1\parallel R_2$ we have $G R_3 = R_2$, so only the **difference** $I_{OS} = I_{B-} - I_{B+}$ remains:

$$v_o = G\,V_{OS} + R_2\,I_{OS} \tag{2}$$

Finite gain adds a relative error $1/(A\beta)$. Independent worst cases add; typical values add in squares.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Vos = 2e-3;  Ib = 500e-9;  Ios = 50e-9;  R1 = 1e3;  R2 = 99e3;  G = 1 + R2/R1;
Rp = R1*R2/(R1 + R2);
run = @(r3, vos, ibm, ibp) circuit_dc({sprintf('V1 p q %.9g', vos), sprintf('R3 q 0 %.9g', r3), ...
      'R1 m 0 1k', 'R2 o m 99k', 'E1 o 0 p m 1e7', sprintf('I1 m 0 %.9g', ibm), sprintf('I2 q 0 %.9g', ibp)});
a = run(1e-3, Vos, Ib + Ios/2, Ib - Ios/2);
b = run(Rp, Vos, Ib + Ios/2, Ib - Ios/2);
printf('without R3: %.0f mV;  with R3: %.0f mV\n', 1e3*at(a,'o'), 1e3*at(b,'o'))
```

```text
without R3: 252 mV;  with R3: 205 mV
```

```matlab
parts = 1e3*[G*Vos, R2*Ib, R2*Ios];
names = {'offset voltage', 'bias current (no R3)', 'offset current'};
for k = 1:3, printf('%-22s %6.1f mV\n', names{k}, parts(k)), end
rand('seed', 5);  N = 3000;  e = zeros(1,N);
for j = 1:N, e(j) = G*Vos*(2*rand - 1) + R2*Ios*(2*rand - 1); end
figure; plot(1:N, 1e3*sort(e), 'Color', blue, 'LineWidth', 2); hold on
plot([1 N], 1e3*(G*Vos + R2*Ios)*[1 1], '--', 'Color', orange); plot([1 N], -1e3*(G*Vos + R2*Ios)*[1 1], '--', 'Color', orange)
xlabel('circuit, sorted'); ylabel('output error (mV)'); title('The worst case is rarely reached')
```

```text
offset voltage          200.0 mV
bias current (no R3)     49.5 mV
offset current            4.9 mV
```

![Figure 2](lesson.m_images/cell-007-1.png)

## Check

Formulas (1) and (2) against the solver.

```matlab
assert(abs(at(a,'o') - (G*Vos + R2*(Ib + Ios/2) - G*1e-3*(Ib - Ios/2))) < 1e-4, '(1)')
assert(abs(at(b,'o') - (G*Vos + R2*Ios)) < 1e-4, '(2)')
assert(max(abs(e)) <= G*Vos + R2*Ios, 'bound')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

From the offset voltage multiplied by the gain, and the input currents in the resistors: up to about a quarter of a volt, mostly from $V_{OS}$.

## Limits

- **Offsets drift with temperature**: trimming at one temperature is not enough.
- For better, use chopper or auto-zero amplifiers, or block DC with a capacitor.

## Exercises

1. $V_{OS}$ needed for under 10 mV of output error?
2. Bias error with FET inputs, $I_B = 10$ pA?
3. Gain error with $A = 10^5$ and $G = 100$?

### Solutions

```matlab
printf('1.  %.0f uV\n', 1e6*10e-3/G)
printf('2.  %.1f uV\n', 1e6*R2*10e-12)
printf('3.  %.1f%%\n', 100*G/1e5)
```

```text
1.  100 uV
2.  1.0 uV
3.  0.1%
```

## Summary

- $G V_{OS} + R_2 I_{OS}$ with a matched $R_3$.
- Make a budget before choosing the part.

**Next:** [chapter 10.7](../07-speed-limits/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
