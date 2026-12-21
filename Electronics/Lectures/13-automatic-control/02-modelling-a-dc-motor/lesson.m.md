# 13.2 Modelling a plant: the DC motor

**Question.** How fast does a motor answer a step of voltage?

**You need:** [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md). **You get:** the two coupled equations, the transfer function and an equivalent circuit.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R, L$ | armature | 1 Ω, 2 mH |
| $K$ | torque and back-EMF constant | 0.05 |
| $J$ | inertia | 2·10⁻⁴ kg m² |
| $b$ | friction | 1·10⁻⁵ Nms |

```matlab
schematic({
  'vsource 0,2 0,0 @left v'
  'resistor 0,2 2,2 R'
  'inductor 2,2 4,2 L'
  'vcontrolled 4,2 4,0 Kω'
  'wire 0,0 4,0'
  'isource 6,0 6,2 Ki'
  'capacitor 8,2 8,0 J'
  'resistor 10,2 10,0 1/b'
  'wire 6,2 10,2'
  'wire 6,0 10,0'
}, 'Electrical side (left) and mechanical side (right), as a circuit')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

$$L\frac{di}{dt} = v - Ri - K\omega, \qquad J\frac{d\omega}{dt} = Ki - b\,\omega - T_L \tag{1}$$

Transforming with $T_L = 0$ and eliminating the current:

$$\frac{\Omega(s)}{V(s)} = \frac{K}{(Ls+R)(Js+b) + K^2} \tag{2}$$

Usually the electrical pole is much faster than the mechanical one, and $\tau_m \approx RJ/(K^2 + Rb)$.

**Analogy**: angular speed plays the part of a voltage, torque of a current, inertia of a capacitance, friction of a conductance.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
% exact response of b(s)/a(s) to a unit step on the time grid t
function y = tfstep(b, a, t)
  b = b(:).'/a(1);  a = a(:).'/a(1);
  n = numel(a) - 1;  b = [zeros(1, n+1-numel(b)) b];
  if n == 1
    A = -a(2);
  else
    A = [zeros(n-1, 1) eye(n-1); -fliplr(a(2:end))];
  end
  B = zeros(n, 1);  B(n) = 1;
  C = fliplr(b(2:end) - b(1)*a(2:end));
  M = expm([A B; zeros(1, n+1)]*(t(2) - t(1)));
  x = zeros(n, 1);  y = zeros(size(t));
  for k = 1:numel(t)
    y(k) = C*x + b(1);
    x = M(1:n, 1:n)*x + M(1:n, n+1);
  end
end
% sum of two polynomials of different length
function s = padd(p, q)
  m = max(numel(p), numel(q));
  s = [zeros(1, m-numel(p)) p] + [zeros(1, m-numel(q)) q];
end
```

```matlab
R = 1;  L = 2e-3;  K = 0.05;  J = 2e-4;  b = 1e-5;
num = K;  den = [L*J, R*J + L*b, R*b + K^2];
poles = roots(den).'
taum = R*J/(K^2 + R*b)
t = 0:5e-4:0.5;
w = 12*tfstep(num, den, t);
```

```text
poles =

  -487.1695   -12.8805

taum = 0.0797
```

```matlab
% the same as a circuit: omega is the voltage of node w
c = circuit_tran({'V1 in 0 12', 'R1 in x 1', 'L1 x e 2m', 'E1 e 0 w 0 0.05', ...
                  'G1 0 w in x 0.05', 'C1 w 0 200u', 'R2 w 0 100k'}, 5e-4, 0.5);
wc = c.v(strcmp('w', c.nodes), :);
figure; plot(t, w, 'Color', blue, 'LineWidth', 2); hold on; plot(c.t, wc, '--', 'Color', orange)
legend('transfer function', 'circuit'); xlabel('time (s)'); ylabel('speed (rad/s)'); title('A 12 V step')
final = w(end)
t63 = t(find(w > 0.632*w(end), 1))
```

```text
final = 238.6520
t63 = 0.0795
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The circuit and the transfer function give the same curve; the speed reaches 63% after about the mechanical time constant.

```matlab
assert(max(abs(wc - w)) < 0.01*final, 'analogy')
assert(abs(final - 12*K/(R*b + K^2)) < 1, 'DC gain')
assert(abs(t63/taum - 1) < 0.1, 'time constant')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

In about 80 ms: the mechanical time constant $RJ/K^2$. The electrical one, $L/R$ = 2 ms, is hardly visible.

## Limits

- **Linear model**: no static friction, no saturation of the iron.
- The back-EMF is what limits the speed, not the friction.

## Exercises

1. Stall current at 12 V?
2. No-load speed in revolutions per minute?
3. What does doubling $J$ change?

### Solutions

```matlab
printf('1.  %.0f A\n', 12/R)
printf('2.  %.0f rpm\n', final*60/(2*pi))
printf('3.  the time constant doubles, the final speed does not change\n')
```

```text
1.  12 A
2.  2279 rpm
3.  the time constant doubles, the final speed does not change
```

## Summary

- Two energy stores, two poles.
- Every physical plant can be written as an equivalent circuit.

**Next:** [chapter 13.3](../03-step-response-and-steady-state-error/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
