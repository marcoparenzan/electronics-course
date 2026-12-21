# 15.4 Boost and buck-boost

**Question.** Can a converter give any output voltage, however high?

**You need:** [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** the two other basic converters and what losses do at high duty cycle.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 12 V |
| $L, C, R$ | | 100 µH, 220 µF, 20 Ω |
| $r_L$ | inductor resistance | 0.2 Ω |
| $f$ | | 100 kHz |

```matlab
schematic({
  'vsource 0,2 0,0 @left V_{in}'
  'inductor 0,2 2,2 L'
  'switch 2,2 2,0 S'
  'diode 2,2 4,2 D'
  'capacitor 4,2 4,0 C'
  'wire 4,2 6,2'
  'resistor 6,2 6,0 R'
  'wire 0,0 6,0'
}, 'Boost converter')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The same two balances give, for the ideal **boost** and **buck-boost** (inverting):

$$\frac{V_o}{V_{in}} = \frac{1}{1-D}, \qquad \frac{V_o}{V_{in}} = -\frac{D}{1-D} \tag{1}$$

In the boost the inductor carries the input current, $I_L = I_o/(1-D)$. With its resistance $r_L$ the volt-second balance becomes

$$\frac{V_o}{V_{in}} = \frac{1}{1-D}\;\frac{1}{1 + \dfrac{r_L}{(1-D)^2R}} \tag{2}$$

which has a **maximum** and falls to zero as $D \to 1$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
% exact solution of a circuit that alternates between x' = A1 x + b1 (fraction D of the period) and x' = A2 x + b2
function [t, x] = switched(A1, b1, A2, b2, D, T, periods, steps, x0)
  n = numel(x0);  n1 = max(1, round(D*steps));  n2 = max(1, steps - n1);
  M1 = expm([A1 b1; zeros(1, n+1)]*(D*T/n1));
  M2 = expm([A2 b2; zeros(1, n+1)]*((1-D)*T/n2));
  x = zeros(n, periods*(n1+n2) + 1);  t = zeros(1, periods*(n1+n2) + 1);
  x(:, 1) = x0;  k = 1;
  for p = 1:periods
    for j = 1:n1+n2
      if j <= n1, M = M1; h = D*T/n1; else, M = M2; h = (1-D)*T/n2; end
      x(:, k+1) = M(1:n, 1:n)*x(:, k) + M(1:n, n+1);
      t(k+1) = t(k) + h;  k = k + 1;
    end
  end
end
```

```matlab
Vin = 12;  L = 100e-6;  C = 220e-6;  R = 20;  rL = 0.2;  T = 10e-6;
Aon = [-rL/L 0; 0 -1/(R*C)];  Aoff = [-rL/L -1/L; 1/C -1/(R*C)];  b = [Vin/L; 0];
function v = settle(A1, b1, A2, b2, D, T)
  % periodic steady state directly: x = Phi x + psi
  M1 = expm([A1 b1; 0 0 0]*D*T);  M2 = expm([A2 b2; 0 0 0]*(1-D)*T);
  M = M2*M1;
  x0 = (eye(2) - M(1:2,1:2)) \ M(1:2,3);
  [t, x] = switched(A1, b1, A2, b2, D, T, 1, 200, x0);
  v = trapz(t, x(2,:))/T;
end
D = [0.1:0.1:0.8 0.85 0.9 0.93 0.95];
for k = 1:numel(D)
  Vo(k) = settle(Aon, b, Aoff, b, D(k), T);
end
```

```matlab
d = linspace(0, 0.97, 300);
figure; plot(d, 1./(1-d), '--', 'Color', gray); hold on; plot(d, 1./(1-d)./(1 + rL./((1-d).^2*R)), 'Color', blue, 'LineWidth', 2)
plot(D, Vo/Vin, 'o', 'Color', orange); ylim([0 8]); xlabel('duty cycle'); ylabel('Vo / Vin'); legend('ideal', 'with r_L', 'simulated', 'Location', 'northwest')
model = 1./(1-D)./(1 + rL./((1-D).^2*R));
[gmax, k] = max(1./(1-d)./(1 + rL./((1-d).^2*R)));
best = [d(k) gmax]
```

```text
best =

    0.8986    4.9995
```

![Figure 2](lesson.m_images/cell-008-1.png)

### Buck-boost

```matlab
% switch closed: L across the source; open: L feeds the output with inverted polarity
Bon = [0 0; 0 -1/(R*C)];  Boff = [0 1/L; -1/C -1/(R*C)];
inverted = settle(Bon, [Vin/L; 0], Boff, [0; 0], 0.6, T)
```

```text
inverted = -17.9993
```

## Check

The simulated ratios follow (2); the maximum is near $D = 1 - \sqrt{r_L/R}$; the buck-boost gives $-DV_{in}/(1-D)$.

```matlab
assert(max(abs(Vo/Vin - model)./model) < 0.01, '(2)')
assert(abs(best(1) - (1 - sqrt(rL/R))) < 0.01, 'maximum')
assert(abs(inverted + 0.6/0.4*Vin)/18 < 0.01, '(1)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

No: with any resistance the gain has a maximum, here about 5, and beyond it more duty cycle gives less voltage.

## Limits

- **Never design near the maximum**: efficiency is $1/(1 + r_L/((1-D)^2R))$, 50% there.
- A control loop must limit the duty cycle, or it runs away past the peak.

## Exercises

1. Ideal $D$ for 48 V from 12 V?
2. Efficiency at that point with our $r_L$?
3. $D$ of a buck-boost for $-12$ V from 12 V?

### Solutions

```matlab
printf('1.  %.2f\n', 1 - 12/48)
printf('2.  %.0f%%\n', 100/(1 + rL/(0.25^2*R)))
printf('3.  0.5\n')
```

```text
1.  0.75
2.  86%
3.  0.5
```

## Summary

- Boost: $1/(1-D)$; buck-boost: $-D/(1-D)$; losses set the limit.

**Next:** [chapter 15.5](../05-discontinuous-conduction/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
