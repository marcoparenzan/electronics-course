# 17.5 Photovoltaic plant, part 2

**Question.** Does a model built from the course explain the data of a plant?

**You need:** [chapter 17.4](../04-photovoltaic-plant-part-1/lesson.m.md), [chapter 16.8](../../16-photovoltaic-systems/08-the-grid-connected-inverter/lesson.m.md) and [chapter 16.11](../../16-photovoltaic-systems/11-storage-and-self-consumption/lesson.m.md). **You get:** 56 days of hourly data, the energy model fitted to them, a day with storage, and the three time scales compared.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| plant | | 1 MWp, inverter 600 kW AC |
| data | `plant-hourly.csv` in this folder | **synthetic**, 56 days from 27 July |
| $\gamma$ | power coefficient | −0.4%/K |
| battery | on the DC side | 600 kWh, 95% per passage |
| grid | three phase | 325 V peak per phase |

```matlab
schematic({
  'box 0,2 1.6,2 array'
  'wire 1.6,2 3,2'
  'box 1.4,0 3,0 battery'
  'wire 2.2,2 2.2,0.35'
  'box 3,2 5,2 inverter'
  'wire 5,2 6,2'
  'box 6,2 7.6,2 grid'
}, 'The plant')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The data come from the suite (MathemaSharp, scenario D) and were **made by a program**, whose true soiling rate, cleaning day and fault are known. They test the method, not a real plant.

The **energy model** of chapter 16.10, with one unknown efficiency $\eta$:

$$P = \min\left(\eta\,P_{STC}\frac{G}{1000}\big(1 + \gamma(T_m - 25)\big),\; 600\,\text{kW}\right) \tag{1}$$

$\eta$ is found by least squares, leaving out night, clipping and faults. Computed day by day, it shows **soiling** as a slow fall and a rain as a jump.

The grid current of a three-phase inverter at unit power factor is

$$\hat I = \frac{2P}{3\hat V} \tag{2}$$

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
M = readmatrix('plant-hourly.csv');          % time, G, forecast G, air T, module T, AC kW, inverter state
G = M(:,2);  Tm = M(:,5);  P = M(:,6);  ok = M(:,7);
days = numel(G)/24
x = 1000*G/1000.*(1 - 0.004*(Tm - 25));     % kW with eta = 1
use = G > 100 & P < 599 & ok == 1;
eta = sum(P(use).*x(use))/sum(x(use).^2)
model = min(eta*x, 600);
rmse_kW = sqrt(mean((model(ok == 1) - P(ok == 1)).^2))
```

```text
days = 56
eta = 0.8426
rmse_kW = 3.1906
```

### Soiling, cleaning, fault

```matlab
for d = 1:days
  k = 24*(d - 1) + (1:24);  k = k(use(k));
  daily(d) = sum(P(k).*x(k))/sum(x(k).^2);
end
c = polyfit(1:30, daily(1:30), 1);
soiling_per_day = -c(1)/c(2)
[jump, at] = max(diff(daily));
cleaning_day = at                              % counted from 0
bad = find(G > 100 & P < 0.5*model);
fault_day = floor((bad(1) - 1)/24)
fault_hours = numel(bad)
figure; plot(0:days-1, daily, 'o-', 'Color', blue); xlabel('day'); ylabel('efficiency'); title('Slow soiling, then rain')
```

```text
soiling_per_day = 9.1525e-04
cleaning_day = 30
fault_day = 38
fault_hours = 5
```

![Figure 2](lesson.m_images/cell-009-1.png)

### The best day, with storage

```matlab
for d = 1:days
  k = 24*(d - 1) + (1:24);
  clip(d) = sum(max(eta*x(k) - 600, 0));
end
[most, best] = max(clip);
k = 24*(best - 1) + (1:24);
free = eta*x(k)';                              % kW the array could deliver
soc = 0;  B = 600;
for h = 1:24
  direct = min(free(h), 600);
  charge = min((free(h) - direct)/0.97, (B - soc)/0.95);
  soc = soc + 0.95*charge;
  discharge = 0;
  if h >= 19, discharge = min([150, soc*0.95, 600 - direct]); end
  soc = soc - discharge/0.95;
  out(h) = direct + 0.97*discharge;  store(h) = soc;  charged(h) = charge;  drawn(h) = discharge;
end
clipped_kWh = sum(max(free - 600, 0))
recovered_kWh = 0.97*sum(drawn)
peakCurrent_A = 2*max(out)*1e3/(3*325)
```

```text
clipped_kWh = 127.0962
recovered_kWh = 114.7043
peakCurrent_A = 1.2308e+03
```

```matlab
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(0:23, free, '--', 'Color', gray, 'LineWidth', 2); hold on; plot(0:23, out, 'Color', orange, 'LineWidth', 2); plot(0:23, P(k), 'o', 'Color', blue); ylabel('kW'); title('One day'); legend('array', 'to the grid, with battery', 'data, without')
subplot(2,1,2); plot(0:23, store, 'Color', blue, 'LineWidth', 2); ylabel('kWh stored'); xlabel('hour')
```

![Figure 3](lesson.m_images/cell-012-1.png)

### Three time scales

```matlab
% the hour around the cloud of chapter 17.4: second by second against one value for the hour
ns = 20*60;  levels = 100:50:1000;
for n = 1:numel(levels)
  [v, i] = pvcurve(levels(n), 45, ns);  Pm(n) = max(v.*i);
end
t = 0:3599;
Gs = interp1([0 1220 1224 1249 1255 3599], [900 900 250 250 900 900], t);
second_by_second = mean(interp1(levels, Pm, Gs))
one_value = interp1(levels, Pm, mean(Gs))
difference = abs(one_value/second_by_second - 1)
```

```text
second_by_second = 4.5456e+03
one_value = 4.5459e+03
difference = 6.3801e-05
```

## Check

The model fitted to the data finds the soiling rate, the cleaning day and the fault that the generator put in.

```matlab
assert(abs(soiling_per_day - 0.0009) < 0.0003, 'soiling')
assert(cleaning_day == 30 || cleaning_day == 29, 'cleaning')
assert(fault_day == 38 && fault_hours == 5, 'fault')
assert(rmse_kW < 10, 'model')
assert(all(out <= 600 + 1e-9) && abs(0.95*sum(charged) - sum(drawn)/0.95 - soc) < 1e-6, 'storage')
assert(difference < 0.005, 'time scales')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, for these data: one efficiency and the temperature coefficient explain them to a few kilowatts, and what is left over is the soiling and the fault. An hourly value is enough for energy.

## Limits

- **Synthetic data**: the generator uses almost the same equation as the model, so the agreement says nothing about real plants. Measured data would be the real test.
- The battery rule is fixed; a market would choose the hours by price, and forecasts would matter.

## Exercises

1. Why fit $\eta$ instead of taking it from datasheets?
2. Three-phase peak current at 600 kW?
3. Where did the course models come from?

### Solutions

```matlab
printf('1.  it includes wiring, mismatch and dirt, known only from the plant\n')
printf('2.  %.0f A\n', 2*600e3/(3*325))
printf('3.  diode, converter, loop and Fourier: the threads of the whole course\n')
```

```text
1.  it includes wiring, mismatch and dirt, known only from the plant
2.  1231 A
3.  diode, converter, loop and Fourier: the threads of the whole course
```

## Summary

- Each model is checked against a finer one, and the coarsest against data.

**End of the course.** Back to the [plan of the course](../../../PLAN.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
