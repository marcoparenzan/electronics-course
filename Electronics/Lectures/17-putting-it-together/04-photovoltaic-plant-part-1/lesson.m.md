# 17.4 Photovoltaic plant, part 1

**Question.** What does the string do when a cloud passes?

**You need:** [chapter 16.4](../../16-photovoltaic-systems/04-strings-shading-bypass-diodes/lesson.m.md), [chapter 16.5](../../16-photovoltaic-systems/05-maximum-power-point-tracking/lesson.m.md) and [chapter 15.7](../../15-power-electronics/07-simulating-switched-circuits/lesson.m.md). **You get:** a module string, its tracker and boost converter, second by second, checked against the switched circuit.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| string | 20 modules of 60 cells in series | about 5.7 kW |
| $V_b$ | DC bus | 800 V |
| $L, C_{in}$ | boost inductor, input capacitor | 3 mH, 100 µF |
| $f_s$ | switching | 20 kHz |
| tracker | perturb and observe, 10 steps a second | |

```matlab
schematic({
  'box 0,0 0,2 PV'
  'wire 0,2 2,2'
  'capacitor 1,2 1,0 C_in'
  'inductor 2,2 4,2 L'
  'switch 4,2 4,0 S'
  'wire 4,2 5,2'
  'diode 5,2 6.5,2 D'
  'wire 6.5,2 7.5,2'
  'vsource 7.5,2 7.5,0 V_b'
  'wire 0,0 7.5,0'
}, 'String, input capacitor and boost on a fixed bus')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Two time scales are used.

**Averaged, second by second.** The converter settles in milliseconds, far faster than the clouds, so the string voltage is

$$v_{pv} = (1 - D)V_b \tag{1}$$

**Switched, microsecond by microsecond.** Near the operating point the string is a source $V_{th}$ with resistance $r = -dV/dI$; then

$$C_{in}\dot v = \frac{V_{th} - v}{r} - i_L, \qquad L\dot i_L = \begin{cases} v & \text{switch on}\\ v - V_b & \text{switch off}\end{cases} \tag{2}$$

Its average must confirm (1).

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
% single-diode model written in the diode voltage vd, so that nothing has to be solved: ns cells, irradiance G (W/m2), cell temperature Tc (C)
function [v, i] = pvcurve(G, Tc, ns)
  Isc = 9.5 + 0.0047*(Tc - 25);  Voc = ns*(0.645 - 0.0021*(Tc - 25));
  Rs = ns*0.004;  Rsh = ns*5;  a = 1.2*ns*1.380649e-23*(Tc + 273.15)/1.602176634e-19;
  I0 = (Isc - Voc/Rsh)/(exp(Voc/a) - 1);
  Iph = Isc*G/1000;
  vd = linspace(-1, Voc + 1, 4000);
  i = Iph - I0*(exp(vd/a) - 1) - vd/Rsh;
  v = vd - i*Rs;
end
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
Vb = 800;  ns = 20*60;
% power available against irradiance, at 45 C
levels = 100:50:1000;
for k = 1:numel(levels)
  [v, i] = pvcurve(levels(k), 45, ns);
  [Pm(k), j] = max(v.*i);  Vm(k) = v(j);
  curves{k} = {v, i};
end
```

```matlab
% a cloud: 900 W/m2, down to 250 in 4 s, stays 25 s, clears in 6 s
T = 90;  dt = 0.1;  t = (0:T/dt - 1)*dt;
G = interp1([0 20 24 49 55 90], [900 900 250 250 900 900], t);
D = 1 - 640/Vb;  dir = 1;  Pold = 0;  step_ = 0.004;
for k = 1:numel(t)
  [~, n] = min(abs(levels - G(k)));
  c = curves{n};
  v = (1 - D)*Vb;  i = interp1(c{1}, c{2}, v);
  P(k) = v*i;  vs(k) = v;  avail(k) = Pm(n);
  if P(k) < Pold, dir = -dir; end
  Pold = P(k);  D = D + dir*step_;
end
efficiency = sum(P)/sum(avail)
energy_Wh = sum(P)*dt/3600
```

```text
efficiency = 0.9985
energy_Wh = 85.9690
```

```matlab
figure('Position', [0 0 620 560])
subplot(3,1,1); plot(t, G, 'Color', gray, 'LineWidth', 2); ylabel('W/m^2'); title('A cloud passes')
subplot(3,1,2); plot(t, avail/1000, '--', 'Color', gray); hold on; plot(t, P/1000, 'Color', orange, 'LineWidth', 2); ylabel('kW')
subplot(3,1,3); plot(t, vs, 'Color', blue, 'LineWidth', 2); ylabel('string V'); xlabel('time (s)')
```

![Figure 2](lesson.m_images/cell-010-1.png)

### The same operating point, switched

```matlab
c = curves{end - 2};                                % 900 W/m2
[pmax, j] = max(c{1}.*c{2});  Vop = c{1}(j);  Iop = c{2}(j);
r = -(c{1}(j+2) - c{1}(j-2))/(c{2}(j+2) - c{2}(j-2))
Vth = Vop + r*Iop;
L = 3e-3;  Cin = 100e-6;  Ts = 1/20e3;  D = 1 - Vop/Vb
A = [-1/(r*Cin), -1/Cin; 1/L, 0];
[ts, x] = switched(A, [Vth/(r*Cin); 0], A, [Vth/(r*Cin); -Vb/L], D, Ts, 600, 100, [Vop; Iop - Vop*D*Ts/(2*L)]);     % start at the bottom of the ripple
last = numel(ts)-2000:numel(ts)-1;
point = [Vop Iop]
switched_V = mean(x(1, last))
switched_I = mean(x(2, last))
one = last(end-99:end);                              % one period
rippleI = max(x(2, one)) - min(x(2, one))
figure; plot(1e6*(ts(last(1:400)) - ts(last(1))), x(2, last(1:400)), 'Color', orange, 'LineWidth', 2); xlabel('time (us)'); ylabel('inductor current (A)'); title('Switching ripple that the averaged model leaves out')
```

```text
r = 72.3289
D = 0.2812
point =

  575.0116    7.9544

switched_V = 575.0165
switched_I = 7.9547
rippleI = 2.6956
```

![Figure 3](lesson.m_images/cell-012-1.png)

## Check

The tracker loses little even with the cloud, and the switched circuit averages to the point the averaged model uses.

```matlab
assert(efficiency > 0.98, 'tracking')
assert(abs(switched_V/Vop - 1) < 0.005 && abs(switched_I/Iop - 1) < 0.01, '(1) against (2)')
assert(abs(rippleI/(Vop*D*Ts/L) - 1) < 0.02, 'ripple')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Power follows the light almost instantly, while the best voltage barely moves: that is why the tracker copes. The switched circuit confirms the averaged one.

## Limits

- The irradiance of the curves is rounded to 50 W/m², and the whole string sees the same cloud: a shadow edge would give several peaks (chapter 16.4).
- Temperature is held at 45 °C.

## Exercises

1. String voltage at open circuit at −10 °C?
2. Duty cycle at 620 V?
3. Why an input capacitor?

### Solutions

```matlab
printf('1.  %.0f V, above an 800 V bus: the design must allow for it\n', ns*(0.645 + 0.0021*35))
printf('2.  %.3f\n', 1 - 620/Vb)
printf('3.  to keep the string current steady while the inductor current ripples\n')
```

```text
1.  862 V, above an 800 V bus: the design must allow for it
2.  0.225
3.  to keep the string current steady while the inductor current ripples
```

## Summary

- Check the fast model, then trust the slow one.

**Next:** [chapter 17.5](../05-photovoltaic-plant-part-2/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
