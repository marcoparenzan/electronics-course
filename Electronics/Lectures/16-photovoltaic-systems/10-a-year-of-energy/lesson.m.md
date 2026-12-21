# 16.10 A year of energy

**Question.** How many kilowatt-hours does a 3 kWp roof give?

**You need:** [chapter 16.1](../01-the-sun-as-a-source/lesson.m.md) and [chapter 16.3](../03-from-cell-to-module/lesson.m.md). **You get:** hourly yield, losses and performance ratio.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $P_{STC}$ | installed | 3 kWp, tilt 35°, latitude 45° |
| sky | monthly factor on clear sky | 0.40 to 0.72, invented |
| $\gamma$ | power coefficient | −0.4%/K |
| losses | wiring and mismatch, inverter | 4%, 3% |
| inverter | AC limit | 2.5 kW |

## Equations

This is the **energy** time scale: one value per hour, converters reduced to efficiencies.

$$P = P_{STC}\frac{G}{1000}\big(1 + \gamma(T_c - 25)\big)\,\eta_{wires}\,\eta_{inv}, \qquad P \le P_{max} \tag{1}$$

The **performance ratio** compares the energy with that of a system with no losses receiving the same sun:

$$PR = \frac{E}{P_{STC}\,H/1000} \tag{2}$$

where $H$ is the yearly irradiation on the plane (Wh/m²).

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
% clear sky on a plane facing south, hour by hour: latitude, tilt (degrees), day of the year, solar hour
function g = clearsky(lat, tilt, day, hour)
  d = 23.45*sind(360*(284 + day)/365);
  w = 15*(hour - 12);
  cz = sind(lat)*sind(d) + cosd(lat)*cosd(d).*cosd(w);
  ct = sind(lat - tilt)*sind(d) + cosd(lat - tilt)*cosd(d).*cosd(w);
  up = cz > 0.02;
  am = 1./max(cz, 0.02);
  dni = 1361*0.7.^(am.^0.678).*up;
  dhi = 0.1*dni;
  g = dni.*max(ct, 0) + dhi*(1 + cosd(tilt))/2;
end
```

```matlab
% hourly AC power (W) of a 3 kWp roof for one year; k = sky factor of each day (1 = clear)
function [p, g, Ta, Tc] = roofyear(k)
  [hh, dd] = meshgrid(0.5:1:23.5, 1:365);
  g = clearsky(45, 35, dd, hh).*(k(:)*ones(1, 24));
  Ta = 13 - 11*cos(2*pi*(dd - 20)/365) + 5*cos(2*pi*(hh - 15)/24);
  Tc = Ta + (45 - 20)/800*g;
  pdc = 3000*g/1000.*(1 - 0.004*(Tc - 25))*0.96;
  p = min(pdc*0.97, 2500);
end
```

```matlab
len = [31 28 31 30 31 30 31 31 30 31 30 31];
sky = [0.45 0.50 0.55 0.58 0.62 0.68 0.72 0.70 0.63 0.52 0.43 0.40];
kday = [];
for m = 1:12, kday = [kday, sky(m)*ones(1, len(m))]; end
```

```matlab
[p, g, Ta, Tc] = roofyear(kday);
E = sum(p(:))/1000
H = sum(g(:))/1000
PR = E/(3*H)
```

```text
E = 3.5623e+03
H = 1.3146e+03
PR = 0.9033
```

```matlab
first = 1;
for m = 1:12
  days = first:first+len(m)-1;  first = first + len(m);
  x = p(days, :);  monthly(m) = sum(x(:))/1000;
end
figure; bar(1:12, monthly); xlabel('month'); ylabel('kWh'); title('Energy by month')
figure; plot(0.5:1:23.5, p(172,:), 'Color', orange, 'LineWidth', 2); hold on; plot(0.5:1:23.5, p(355,:), 'Color', blue, 'LineWidth', 2); xlabel('hour'); ylabel('W'); legend('21 June', '21 December'); title('Two days')
```

![Figure 1](lesson.m_images/cell-009-1.png)

![Figure 2](lesson.m_images/cell-009-2.png)

### Where the energy goes

```matlab
ideal = 3000*g/1000;
afterT = ideal.*(1 - 0.004*(Tc - 25));
afterW = afterT*0.96;  afterI = afterW*0.97;
lossT = (sum(ideal(:)) - sum(afterT(:)))/1000
lossW = (sum(afterT(:)) - sum(afterW(:)))/1000
lossI = (sum(afterW(:)) - sum(afterI(:)))/1000
lossClip = (sum(afterI(:)) - sum(p(:)))/1000
```

```text
lossT = 118.3208
lossW = 153.0205
lossI = 110.1748
lossClip = 0
```

## Check

The losses add up to the difference between the ideal and the delivered energy, and $PR$ is in the usual range.

```matlab
assert(abs(3*H - E - (lossT + lossW + lossI + lossClip)) < 1e-6, 'balance')
assert(PR > 0.75 && PR < 0.95, 'PR')
assert(monthly(7) > 2*monthly(12), 'season')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

About 3560 kWh with these assumptions, roughly 1190 per installed kWp, and more than twice as much in July as in December.

## Limits

- The weather is a fixed factor per month: a real study uses measured years.
- Soiling, shading, ageing and downtime are not included and lower $PR$.

## Exercises

1. Specific yield in kWh per kWp?
2. Capacity factor?
3. Why is $PR$ higher in winter?

### Solutions

```matlab
printf('1.  %.0f\n', E/3)
printf('2.  %.1f %%\n', 100*E/(3*8760))
printf('3.  colder cells\n')
```

```text
1.  1187
2.  13.6 %
3.  colder cells
```

## Summary

- Sum hours, account for every loss.

**Next:** [chapter 16.11](../11-storage-and-self-consumption/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
