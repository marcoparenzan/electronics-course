# 15.10 Isolated converters

**Question.** How does a charger give 5 V from the mains with no electrical connection to it?

**You need:** [chapter 3.9](../../03-complex-numbers-and-alternating-current/09-coupled-inductors-and-transformers/lesson.m.md) and [chapter 15.4](../04-boost-and-buck-boost/lesson.m.md). **You get:** the flyback, which stores energy in the transformer, and the forward, which passes it through.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | rectified mains | 320 V |
| $n$ | turns ratio secondary/primary | 1/20 |
| $L_m$ | magnetising inductance | 1 mH |
| $C, R$ | output | 470 µF, 0.5 Ω |
| $f$ | | 100 kHz |

```matlab
schematic({
  'vsource 0,3 0,0 @left V_{in}'
  'wire 0,3 2,3'
  'inductor 2,3 2,1.5 L_m'
  'switch 2,1.5 2,0 S'
  'wire 0,0 2,0'
  'inductor 4,1.5 4,3 n'
  'diode 4,3 6,3 D'
  'capacitor 6,3 6,1.5 C'
  'resistor 8,3 8,1.5 R'
  'wire 6,3 8,3'
  'wire 4,1.5 8,1.5'
}, 'Flyback: the two windings do not conduct at the same time')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

**Flyback**: a buck-boost whose inductor has two windings. Switch closed, the primary charges; switch open, the energy leaves through the secondary. Volt-second balance on $L_m$:

$$\frac{V_o}{V_{in}} = n\,\frac{D}{1-D} \tag{1}$$

**Forward**: the transformer transfers energy while the switch is closed, and an $LC$ filter follows: a buck behind a transformer,

$$\frac{V_o}{V_{in}} = nD \tag{2}$$

In a flyback the transformer is the energy store, sized by $\tfrac12L_mI^2$; in a forward it only transforms.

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
Vin = 320;  n = 1/20;  Lm = 1e-3;  C = 470e-6;  R = 0.5;  T = 10e-6;
Vo = 5;  D = Vo/(Vo + n*Vin)
% states: magnetising current (primary side) and output voltage
Aon = [0 0; 0 -1/(R*C)];  Aoff = [0 -1/(n*Lm); 1/(n*C) -1/(R*C)];
M1 = expm([Aon [Vin/Lm; 0]; 0 0 0]*D*T);  M2 = expm([Aoff [0; 0]; 0 0 0]*(1-D)*T);  M = M2*M1;
x0 = (eye(2) - M(1:2,1:2)) \ M(1:2,3);
[t, x] = switched(Aon, [Vin/Lm; 0], Aoff, [0; 0], D, T, 3, 200, x0);
```

```text
D = 0.2381
```

```matlab
ip = x(1,:);  is = x(1,:)/n;  on = mod(t, T) < D*T;
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(1e6*t, ip.*on, 'Color', blue, 'LineWidth', 2); ylabel('primary (A)'); title('The current jumps from one winding to the other')
subplot(2,1,2); plot(1e6*t, is.*(~on), 'Color', orange, 'LineWidth', 2); ylabel('secondary (A)'); xlabel('time (us)')
output = trapz(t, x(2,:))/t(end)
power = Vo^2/R
storedPerPeriod = 0.5*Lm*(max(ip)^2 - min(ip)^2)/T
switchVoltage = Vin + Vo/n
```

```text
output = 4.9951
power = 50
storedPerPeriod = 49.9018
switchVoltage = 420
```

![Figure 2](lesson.m_images/cell-008-1.png)

### Forward

```matlab
Dfw = Vo/(n*Vin)
ripple = Vo*(1 - Dfw)*T/100e-6
```

```text
Dfw = 0.3125
ripple = 0.3438
```

## Check

The simulated output is (1), and the power passing through the core's stored energy is the output power.

```matlab
assert(abs(output - 5) < 0.03, '(1)')
assert(abs(storedPerPeriod/power - 1) < 0.02, 'energy')
assert(min(ip) > 0, 'continuous')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The two windings share only the magnetic field: energy crosses it, current does not. The flyback stores it each cycle, the forward transfers it directly.

## Limits

- **Leakage inductance** is neglected: in practice it needs a snubber.
- Real chargers add an isolated feedback path and protections. **Mains circuits are lethal**: these lessons stay in simulation.

## Exercises

1. $D$ for 12 V out, same transformer?
2. Voltage the switch must withstand at 5 V out?
3. Why does the forward need a reset winding?

### Solutions

```matlab
printf('1.  %.3f\n', 12/(12 + n*Vin))
printf('2.  %d V plus spikes\n', switchVoltage)
printf('3.  the magnetising current must return to zero, or the core saturates\n')
```

```text
1.  0.429
2.  420 V plus spikes
3.  the magnetising current must return to zero, or the core saturates
```

## Summary

- Flyback: $nD/(1-D)$. Forward: $nD$.

**Next:** [chapter 15.11](../11-half-bridge-and-h-bridge/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
