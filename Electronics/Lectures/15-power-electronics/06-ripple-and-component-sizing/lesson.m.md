# 15.6 Ripple and component sizing

**Question.** Which inductor and capacitor give 1% output ripple?

**You need:** [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** the design equations and the effect of the capacitor's series resistance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}, V_o, I_o$ | | 24 V, 12 V, 2 A |
| $f$ | | 100 kHz |
| $\Delta i_L$ | wanted | 30% of $I_o$ |
| $\Delta v$ | wanted | at most 120 mV |
| ESR | series resistance of $C$ | 50 mΩ |

## Equations

The current ripple fixes $L$:

$$L = \frac{(V_{in}-V_o)D}{f\,\Delta i_L} \tag{1}$$

The capacitor absorbs the alternating part of the current. Its charge ripple is the area of a triangle, and its series resistance adds a voltage in phase with the current:

$$\Delta v_C = \frac{\Delta i_L}{8fC}, \qquad \Delta v_{ESR} = \Delta i_L\,ESR \tag{2}$$

The total is at most their sum. With electrolytic capacitors the second often dominates: choose by ESR, not by capacitance.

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
Vin = 24;  Vo = 12;  Io = 2;  f = 1e5;  T = 1/f;  D = Vo/Vin;  esr = 0.05;
di = 0.3*Io;
L = (Vin - Vo)*D/(f*di)
budget = 0.12;
Cmin = di/(8*f*(budget - di*esr))
```

```text
L = 1.0000e-04
Cmin = 8.3333e-06
```

```matlab
C = 47e-6;  R = Vo/Io;
function [vr, t, v] = ripple(esr, L, C, R, Vin, D, T)
  % output voltage = vC + ESR times the capacitor current
  k = R/(R + esr);
  A = [-k*esr/L  -k/L; k/C  -k/(R*C)];  b = [Vin/L; 0];
  M1 = expm([A b; 0 0 0]*D*T);  M2 = expm([A [0;0]; 0 0 0]*(1-D)*T);  M = M2*M1;
  x0 = (eye(2) - M(1:2,1:2)) \ M(1:2,3);
  [t, x] = switched(A, b, A, [0; 0], D, T, 1, 400, x0);
  v = k*(x(2,:) + esr*x(1,:));
  vr = max(v) - min(v);
end
[ideal, t, v0] = ripple(0, L, C, R, Vin, D, T);
[real_, t, v1] = ripple(esr, L, C, R, Vin, D, T);
ripples_mV = 1e3*[ideal, di/(8*f*C), real_, di*esr]
```

```text
ripples_mV =

   15.9658   15.9574   29.9111   30.0000
```

```matlab
figure; plot(1e6*t, 1e3*(v0 - mean(v0)), 'Color', blue, 'LineWidth', 2); hold on; plot(1e6*t, 1e3*(v1 - mean(v1)), 'Color', orange, 'LineWidth', 2)
xlabel('time (us)'); ylabel('ripple (mV)'); title('One period'); legend('ideal capacitor', 'with ESR')
```

![Figure 1](lesson.m_images/cell-008-1.png)

## Check

The simulation confirms (2) and the total stays inside the budget.

```matlab
assert(abs(ideal/(di/(8*f*C)) - 1) < 0.02, '(2)')
assert(real_ <= di/(8*f*C) + di*esr && real_ >= di*esr*0.95, 'ESR')
assert(C > Cmin && real_ < budget, 'design')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

100 µH for 0.6 A of current ripple and 47 µF with 50 mΩ: about 30 mV, well inside the budget.

## Limits

- **The inductor must not saturate** at $I_o + \Delta i/2$.
- Capacitance of ceramic parts drops with DC bias.

## Exercises

1. Peak inductor current?
2. $L$ at 500 kHz?
3. ESR allowed for 30 mV from ESR alone?

### Solutions

```matlab
printf('1.  %.1f A\n', Io + di/2)
printf('2.  %.0f uH\n', 1e6*L/5)
printf('3.  %.0f mohm\n', 1e3*0.03/di)
```

```text
1.  2.3 A
2.  20 uH
3.  50 mohm
```

## Summary

- $L$ from current ripple, $C$ and ESR from voltage ripple.

**Next:** [chapter 15.7](../07-simulating-switched-circuits/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
