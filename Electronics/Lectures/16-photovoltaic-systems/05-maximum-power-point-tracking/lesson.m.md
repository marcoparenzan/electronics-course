# 16.5 Maximum power point tracking

**Question.** How does a converter find the maximum without knowing the curve?

**You need:** [chapter 15.4](../../15-power-electronics/04-boost-and-buck-boost/lesson.m.md) and [chapter 16.3](../03-from-cell-to-module/lesson.m.md). **You get:** perturb and observe, and incremental conductance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_b$ | output of the boost | 60 V |
| $D$ | duty cycle | the control variable |
| $\Delta D$ | step | 0.005 |
| $G$ | irradiance | 1000, then 500, then 800 W/m² |

```matlab
schematic({
  'box 0,0 0,2 PV'
  'wire 0,2 1,2'
  'inductor 1,2 3,2 L'
  'diode 4,2 5.5,2 D'
  'wire 3,2 4,2'
  'switch 3,2 3,0 S'
  'capacitor 5.5,2 5.5,0 C'
  'wire 5.5,2 7,2'
  'vsource 7,2 7,0 V_b'
  'wire 0,0 7,0'
}, 'Module, boost converter, fixed output voltage')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

An ideal boost with fixed output imposes on its input, on average,

$$v_{pv} = (1 - D)V_b \tag{1}$$

so moving $D$ moves the point on the curve. At the maximum $dP/dV = 0$, that is

$$\frac{dI}{dV} = -\frac{I}{V} \tag{2}$$

**Perturb and observe**: change $D$; if power rose keep going, otherwise turn back. **Incremental conductance**: compare the two sides of (2) and stand still when they agree.

The converter settles far faster than the tracker steps, so each step uses (1) directly: the *averaged* time scale of chapter 15.8.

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
Vb = 60;  N = 300;  dD = 0.005;
G = [1000*ones(1,100), 500*ones(1,100), 800*ones(1,100)];
[va, ia] = pvcurve(1000, 25, 60);  [vb_, ib_] = pvcurve(500, 25, 60);  [vc, ic] = pvcurve(800, 25, 60);
V = {va, vb_, vc};  I = {ia, ib_, ic};
for s = 1:3, best(s) = max(V{s}.*I{s}); end
```

### Perturb and observe

```matlab
D = 0.4;  dir = 1;  Pold = 0;
for k = 1:N
  s = ceil(k/100);
  v = (1 - D)*Vb;  i = interp1(V{s}, I{s}, v);
  P = v*i;  po(k) = P;  vpo(k) = v;
  if P < Pold, dir = -dir; end
  Pold = P;  D = D + dir*dD;
end
```

### Incremental conductance

```matlab
D = 0.4;  vold = 0;  iold = 0;
for k = 1:N
  s = ceil(k/100);
  v = (1 - D)*Vb;  i = interp1(V{s}, I{s}, v);
  ic_(k) = v*i;  vic(k) = v;
  dv = v - vold;  di = i - iold;  up = 0;          % up: raise the voltage
  if abs(dv) < 1e-9
    if abs(di) > 0.02, up = sign(di); end
  else
    e = di/dv + i/v;
    if abs(e) > 0.02, up = sign(e); end
  end
  vold = v;  iold = i;  D = D - up*dD;
end
```

```matlab
figure('Position', [0 0 620 520])
ideal = [best(1)*ones(1,100), best(2)*ones(1,100), best(3)*ones(1,100)];
subplot(2,1,1); plot(1:N, ideal, '--', 'Color', gray); hold on; plot(1:N, po, 'Color', orange, 'LineWidth', 2); plot(1:N, ic_, 'Color', blue); ylabel('W'); title('Power found by the two trackers'); legend('available', 'P and O', 'inc. conductance')
subplot(2,1,2); plot(1:N, vpo, 'Color', orange); hold on; plot(1:N, vic, 'Color', blue); ylabel('V'); xlabel('step')
steady = [40:100, 140:200, 240:300];
efficiency = [sum(po(steady)) sum(ic_(steady))]./sum(ideal(steady))
```

```text
efficiency =

    0.9995    0.9998
```

![Figure 2](lesson.m_images/cell-012-1.png)

## Check

Once settled, both collect more than 99% of the available power.

```matlab
assert(all(efficiency > 0.99), 'tracking')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

By trying: it moves, measures and compares. The price is a small oscillation around the maximum and a delay after changes.

## Limits

- **Partial shade** (chapter 16.4) gives two peaks: these methods find only the nearest; a periodic sweep is needed.
- Noise in the measurements is ignored.

## Exercises

1. Duty cycle for 31.5 V?
2. Effect of a larger step?
3. Why can P and O go the wrong way under changing light?

### Solutions

```matlab
printf('1.  %.3f\n', 1 - 31.5/60)
printf('2.  faster, with a larger oscillation\n')
printf('3.  it credits to its step a change due to the sun\n')
```

```text
1.  0.475
2.  faster, with a larger oscillation
3.  it credits to its step a change due to the sun
```

## Summary

- MPPT: hill climbing on the power curve.

**Next:** [chapter 16.6](../06-batteries/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
