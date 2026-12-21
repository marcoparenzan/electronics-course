# 15.5 Discontinuous conduction

**Question.** Why does the output of a buck rise when the load is light?

**You need:** [chapter 15.3](../03-the-buck-converter/lesson.m.md). **You get:** the boundary between the two modes and the ratio beyond it.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 24 V |
| $D$ | | 0.4 |
| $L, f$ | | 20 µH, 100 kHz |
| $R$ | load | 2 to 200 Ω |

## Equations

The diode cannot carry negative current. If the ripple exceeds twice the average, the current **stops at zero** for part of the period. With

$$K = \frac{2L}{RT} \tag{1}$$

the buck is in continuous conduction when $K > 1 - D$, and then $M = V_o/V_{in} = D$. Below that, balancing volt-seconds and charge with a triangular current gives

$$M = \frac{2}{1 + \sqrt{1 + 4K/D^2}} \tag{2}$$

which depends on the load and tends to 1 for no load.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Vin = 24;  D = 0.4;  L = 20e-6;  T = 10e-6;
function [t, i, v] = buck(R, Vin, D, L, C, T, periods)
  n = 100;  h = T/n;
  on  = expm([0 -1/L Vin/L; 1/C -1/(R*C) 0; 0 0 0]*h);
  off = expm([0 -1/L 0;     1/C -1/(R*C) 0; 0 0 0]*h);
  x = [0; D*Vin; 1];
  t = (1:periods*n)*h;  i = zeros(1, periods*n);  v = i;
  for k = 1:periods*n
    j = mod(k-1, n);
    if j < round(D*n)
      x = on*x;
    else
      if x(1) == 0
        x(2) = x(2)*exp(-h/(R*C));          % diode off: the capacitor alone feeds the load
      else
        x = off*x;
        if x(1) < 0, x(1) = 0; end
      end
    end
    i(k) = x(1);  v(k) = x(2);
  end
end
```

```matlab
R = [2 5 10 20 50 100 200];  C = 20e-6;
for m = 1:numel(R)
  C = min(20e-6, 5e-4/R(m));  periods = 100 + round(12*R(m)*C/T);
  [t, i, v] = buck(R(m), Vin, D, L, C, T, periods);
  M(m) = mean(v(end-99:end))/Vin;
end
K = 2*L./(R*T);
model = D*ones(size(R));
for m = 1:numel(R)
  if K(m) < 1 - D, model(m) = 2/(1 + sqrt(1 + 4*K(m)/D^2)); end
end
table = [R; K; M; model]
```

```text
table =

    2.0000    5.0000   10.0000   20.0000   50.0000  100.0000  200.0000
    2.0000    0.8000    0.4000    0.2000    0.0800    0.0400    0.0200
    0.4000    0.4000    0.4642    0.5808    0.7337    0.8306    0.9018
    0.4000    0.4000    0.4633    0.5798    0.7321    0.8284    0.8990
```

```matlab
figure; semilogx(R, M, 'o', 'Color', orange); hold on; semilogx(R, model, 'Color', blue, 'LineWidth', 2)
xlabel('load resistance (ohm)'); ylabel('Vo / Vin'); title('The ratio rises in discontinuous mode'); legend('simulated', 'formula', 'Location', 'northwest')
boundary = 2*L/((1-D)*T)
[t, i] = buck(50, Vin, D, L, C, T, 500);
figure; plot(1e6*(t(end-299:end) - t(end-299)), i(end-299:end), 'Color', blue, 'LineWidth', 2); xlabel('time (us)'); ylabel('inductor current (A)'); title('50 ohm: the current rests at zero')
```

```text
boundary = 6.6667
```

![Figure 1](lesson.m_images/cell-007-1.png)

![Figure 2](lesson.m_images/cell-007-2.png)

## Check

The simulation agrees with $D$ above the boundary and with (2) below it.

```matlab
assert(max(abs(M - model)./model) < 0.02, '(2)')
assert(min(i(end-299:end)) == 0, 'the current stops')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Because the current cannot go negative, the diode disconnects the inductor: the output is no longer the average of a two-level wave.

## Limits

- **The control law changes** between the modes; a loop must cope with both.
- A synchronous rectifier can let the current reverse and stay continuous.

## Exercises

1. Boundary load with $L = 100$ µH?
2. $M$ at no load?
3. Why is the ripple independent of the load in continuous mode?

### Solutions

```matlab
printf('1.  %.0f ohm\n', 2*100e-6/((1-D)*T))
printf('2.  1\n')
printf('3.  it is set by voltages, L and the on-time only\n')
```

```text
1.  33 ohm
2.  1
3.  it is set by voltages, L and the on-time only
```

## Summary

- $K = 2L/RT$ against $1-D$.

**Next:** [chapter 15.6](../06-ripple-and-component-sizing/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
