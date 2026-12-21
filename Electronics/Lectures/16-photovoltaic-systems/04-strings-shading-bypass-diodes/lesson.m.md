# 16.4 Strings, shading, bypass diodes

**Question.** Why can one shaded group of cells cost so much?

**You need:** [chapter 16.3](../03-from-cell-to-module/lesson.m.md) and [chapter 5.5](../../05-diodes/05-zener-clippers-clamps-leds/lesson.m.md). **You get:** mismatch in series and power curves with two peaks.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| module | three groups of 20 cells | |
| $G$ | two groups | 1000 W/m² |
| $G_{sh}$ | shaded group | 300 W/m² |
| $V_D$ | bypass diode drop | 0.6 V |

```matlab
schematic({
  'box 0,0 0,2 G1'
  'box 0,2 0,4 G2'
  'box 0,4 0,6 G3'
  'wire 0,0 2,0'
  'wire 0,2 2,2'
  'wire 0,4 2,4'
  'wire 0,6 2,6'
  'diode 2,0 2,2 D1'
  'diode 2,2 2,4 D2'
  'diode 2,4 2,6 D3'
  'terminal 0,6 +'
  'terminal 0,0 -'
}, 'Three groups, three bypass diodes')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

In series every group carries the **same current**, and voltages add. A shaded group cannot supply more than its own short-circuit current. Without protection it limits the whole string, or it is driven backwards and heats up. A **bypass diode** lets the excess current go around it:

$$V = \sum_k \max\big(V_k(I),\,-V_D\big) \tag{1}$$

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
[v1, i1] = pvcurve(1000, 25, 20);  [vs, is_] = pvcurve(300, 25, 20);
i = linspace(0, 9.45, 2000);
Vsun = interp1(fliplr(i1), fliplr(v1), i);
Vsh = interp1(fliplr(is_), fliplr(vs), i);
Vsh(isnan(Vsh)) = -100;                         % more current than the shaded group can make
withD = 2*Vsun + max(Vsh, -0.6);
without = 2*Vsun + Vsh;
pD = withD.*i;  pD(withD < 0) = 0;
pN = without.*i;  pN(without < 0) = 0;
```

```matlab
figure('Position', [0 0 620 520])
ok = withD >= 0;  okn = without >= 0;
subplot(2,1,1); plot(withD(ok), i(ok), 'Color', blue, 'LineWidth', 2); hold on; plot(without(okn), i(okn), '--', 'Color', gray); ylabel('A'); title('One group at 300 W/m^2'); legend('with bypass diodes', 'without')
subplot(2,1,2); plot(withD(ok), pD(ok), 'Color', orange, 'LineWidth', 2); hold on; plot(without(okn), pN(okn), '--', 'Color', gray); ylabel('W'); xlabel('module voltage (V)')
```

![Figure 2](lesson.m_images/cell-008-1.png)

```matlab
[fullv, fulli] = pvcurve(1000, 25, 60);  unshaded = max(fullv.*fulli)
bypass = max(pD)
bare = max(pN)
peaks = i(find(diff(sign(diff(pD))) < 0 & pD(2:end-1) > 50) + 1);
peakPowers = interp1(i, pD, peaks)
```

```text
unshaded = 276.9413
bypass = 179.3309
bare = 93.0175
peakPowers =

   93.0175  179.3309
```

## Check

With bypass diodes the curve has two maxima and the best is larger than without them.

```matlab
assert(numel(peakPowers) == 2, 'two peaks')
assert(bypass > bare && bypass < unshaded, 'order')
assert(abs(1 - bypass/unshaded - 1/3) < 0.08, 'about one group lost')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Because current is common. With bypass diodes the loss is about the shaded group; without them it is much larger.

## Limits

- Shade on single cells and reverse breakdown are not modelled.
- Two peaks can trap the tracker of chapter 16.5 on the lower one.

## Exercises

1. Power lost in a conducting bypass diode at 9 A?
2. Voltage of the module with one group bypassed, at open circuit?
3. Why blocking diodes on parallel strings?

### Solutions

```matlab
printf('1.  %.1f W\n', 0.6*9)
printf('2.  all three groups conduct at zero current: the diodes do nothing\n')
printf('3.  to stop current flowing back into a weak string\n')
```

```text
1.  5.4 W
2.  all three groups conduct at zero current: the diodes do nothing
3.  to stop current flowing back into a weak string
```

## Summary

- Series: same current. The weakest decides, unless bypassed.

**Next:** [chapter 16.5](../05-maximum-power-point-tracking/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
