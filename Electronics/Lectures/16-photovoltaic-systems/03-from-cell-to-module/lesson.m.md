# 16.3 From cell to module

**Question.** What does a module give on a hot afternoon?

**You need:** [chapter 16.2](../02-the-solar-cell/lesson.m.md). **You get:** a 60-cell module, with irradiance and temperature.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N_s$ | cells in series | 60 |
| $G$ | irradiance | 200 to 1000 W/m² |
| $T_c$ | cell temperature | 25 to 65 °C |
| $k_I, k_V$ | coefficients per kelvin | +0.05%, −0.33% |

## Equations

$N_s$ cells in series multiply voltages and resistances. Irradiance sets the photocurrent, temperature mostly the voltage:

$$I_{ph} \approx I_{sc}\frac{G}{1000}, \qquad V_{oc}(T) = V_{oc} + N_sk_V(T - 25) \tag{1}$$

In sunlight the cells are hotter than the air. With the **NOCT** (cell temperature at 800 W/m² and 20 °C air, here 45 °C):

$$T_c = T_a + \frac{NOCT - 20}{800}G \tag{2}$$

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
figure; hold on
for G = [200 400 600 800 1000]
  [v, i] = pvcurve(G, 25, 60);  use = v >= 0 & i >= 0;
  plot(v(use), i(use), 'Color', blue, 'LineWidth', 1.5);
end
xlabel('voltage (V)'); ylabel('A'); title('Irradiance from 200 to 1000 W/m^2 at 25 C')
```

![Figure 1](lesson.m_images/cell-006-1.png)

```matlab
figure; hold on
temps = [25 45 65];  colours = {blue, gray, orange};
for k = 1:3
  [v, i] = pvcurve(1000, temps(k), 60);  use = v >= 0 & i >= 0;
  plot(v(use), v(use).*i(use), 'Color', colours{k}, 'LineWidth', 2);
  Pmp(k) = max(v(use).*i(use));
end
xlabel('voltage (V)'); ylabel('W'); title('Power at 25, 45 and 65 C'); legend('25 C', '45 C', '65 C')
Pmp
gamma = (Pmp(3) - Pmp(1))/Pmp(1)/40
```

```text
Pmp =

  276.9413  254.3511  231.6519

gamma = -0.0041
```

![Figure 2](lesson.m_images/cell-007-1.png)

### A hot afternoon

```matlab
Ta = 35;  G = 900;
Tc = Ta + (45 - 20)/800*G
[v, i] = pvcurve(G, Tc, 60);  Phot = max(v.*i)
share = Phot/Pmp(1)
```

```text
Tc = 63.1250
Phot = 210.1274
share = 0.7587
```

## Check

The rated power is about 290 W, it falls roughly 0.4% per kelvin, and current follows irradiance.

```matlab
[v, i] = pvcurve(1000, 25, 60);  [v2, i2] = pvcurve(500, 25, 60);
assert(Pmp(1) > 270 && Pmp(1) < 310, 'rating')
assert(gamma < -0.003 && gamma > -0.006, 'temperature coefficient')
assert(abs(interp1(v2, i2, 0)/interp1(v, i, 0) - 0.5) < 0.01, '(1)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Much less than the label: both the lower irradiance and the hot cells reduce it.

## Limits

- Parameters are invented but typical; a real design reads them from a datasheet.
- Wind cools the module and is not in (2).

## Exercises

1. $V_{oc}$ of the module at −10 °C?
2. Why does that matter for the inverter?
3. Cell temperature at 1000 W/m², 30 °C air?

### Solutions

```matlab
printf('1.  %.1f V\n', 60*(0.645 + 0.0021*35))
printf('2.  the cold open-circuit voltage of the string must stay below its input limit\n')
printf('3.  %.1f C\n', 30 + 25/800*1000)
```

```text
1.  43.1 V
2.  the cold open-circuit voltage of the string must stay below its input limit
3.  61.2 C
```

## Summary

- Current from light, voltage from temperature.

**Next:** [chapter 16.4](../04-strings-shading-bypass-diodes/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
