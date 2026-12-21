# 16.11 Storage and self-consumption

**Question.** How large a battery is worth having?

**You need:** [chapter 16.6](../06-batteries/lesson.m.md) and [chapter 16.10](../10-a-year-of-energy/lesson.m.md). **You get:** the energy balance of a house with roof and battery, hour by hour.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| roof | chapter 16.10, with cloudy and clear days | 3 kWp |
| load | daily profile, invented | 3500 kWh a year |
| $B$ | usable capacity | 0 to 15 kWh |
| $\eta_c, \eta_d$ | charge, discharge | 95% each |
| $P_b$ | battery power limit | 2.5 kW |

## Equations

Each hour the surplus $P_{pv} - P_{load}$ charges the battery, then goes to the grid; a deficit is taken from the battery, then from the grid. The stored energy obeys

$$E_{k+1} = E_k + \eta_c P_{ch}\Delta t - \frac{P_{dis}\Delta t}{\eta_d}, \qquad 0 \le E \le B \tag{1}$$

Two measures:

$$\text{self-consumption} = 1 - \frac{\text{export}}{\text{production}}, \qquad \text{self-sufficiency} = 1 - \frac{\text{import}}{\text{load}} \tag{2}$$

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
randn('seed', 7);
kd = min(max(kday.*(1 + 0.45*randn(1, 365)), 0.12), 1);      % days differ
p = roofyear(kd);
shape = [0.20 0.17 0.16 0.16 0.17 0.22 0.45 0.60 0.45 0.35 0.33 0.40 0.55 0.45 0.33 0.32 0.38 0.55 0.85 1.00 0.90 0.70 0.45 0.28];
load_ = ones(365,1)*shape;  load_ = load_*3500e3/sum(load_(:));
pv = reshape(p', 1, []);  ld = reshape(load_', 1, []);
```

```matlab
function [imp, ex, chg, dis, soc] = house(pv, ld, B)
  soc = zeros(1, numel(pv));  e = 0;  imp = 0;  ex = 0;  chg = 0;  dis = 0;
  for k = 1:numel(pv)
    d = pv(k) - ld(k);
    if d > 0
      c = min([d, 2500, (B - e)/0.95]);  e = e + 0.95*c;
      chg = chg + c;  ex = ex + d - c;
    else
      u = min([-d, 2500, e*0.95]);  e = e - u/0.95;
      dis = dis + u;  imp = imp - d - u;
    end
    soc(k) = e;
  end
end
sizes = [0 2500 5000 7500 10000 15000];
for k = 1:numel(sizes)
  [imp(k), ex(k), chg(k), dis(k), soc] = house(pv, ld, sizes(k));
  last(k) = soc(end);
end
selfUse = 1 - ex/sum(pv)
selfSuff = 1 - imp/sum(ld)
```

```text
selfUse =

    0.3749    0.5997    0.7610    0.8138    0.8343    0.8510

selfSuff =

    0.3815    0.5880    0.7362    0.7846    0.8034    0.8188
```

```matlab
figure; plot(sizes/1000, 100*selfUse, 'o-', 'Color', blue, 'LineWidth', 2); hold on; plot(sizes/1000, 100*selfSuff, 'o-', 'Color', orange, 'LineWidth', 2); xlabel('battery (kWh)'); ylabel('%'); legend('self-consumption', 'self-sufficiency', 'Location', 'southeast'); title('Each further kilowatt-hour adds less')
[i5, e5, c5, d5, s5] = house(pv, ld, 5000);
k = 24*150 + (1:96);
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(1:96, pv(k), 'Color', orange, 'LineWidth', 2); hold on; plot(1:96, ld(k), 'Color', gray, 'LineWidth', 2); ylabel('W'); legend('roof', 'house'); title('Four days with 5 kWh')
subplot(2,1,2); plot(1:96, s5(k)/1000, 'Color', blue, 'LineWidth', 2); ylabel('kWh stored'); xlabel('hour')
```

![Figure 1](lesson.m_images/cell-010-1.png)

![Figure 2](lesson.m_images/cell-010-2.png)

### Worth it?

```matlab
price = 0.25;  feed = 0.08;  cost = 500;            % EUR/kWh bought, sold, per kWh of battery: invented
saving = ((imp(1) - imp)*price - (ex(1) - ex)*feed)/1000;
payback = cost*sizes(2:end)/1000./saving(2:end)
```

```text
payback =

   10.7206   12.4818   16.4726   20.9848   30.3715
```

## Check

Energy is conserved, both measures rise with capacity, and each step adds less than the one before.

```matlab
assert(max(abs((sum(pv) + imp + dis) - (sum(ld) + ex + chg))) < 1, 'balance')
assert(max(abs(0.95*chg - dis/0.95 - last)) < 1, '(1)')
assert(all(diff(selfSuff) > 0) && selfSuff(2) - selfSuff(1) > selfSuff(end) - selfSuff(end-1), 'diminishing')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A few kWh take most of the daily surplus; beyond that the battery is rarely full or rarely empty. Compare the payback printed with the life of a battery.

## Limits

- Hourly averages hide short peaks and overstate self-consumption.
- Prices and load are invented; the conclusion depends on them.

## Exercises

1. Why cannot a battery cover December?
2. Effect of moving the washing machine to noon?
3. Equivalent full cycles per year at 5 kWh?

### Solutions

```matlab
printf('1.  there is no surplus to store\n')
printf('2.  more self-consumption without any battery\n')
printf('3.  %.0f\n', d5/0.95/5000)
```

```text
1.  there is no surplus to store
2.  more self-consumption without any battery
3.  261
```

## Summary

- Storage shifts energy within a day, not across seasons.

**Next:** part 17, putting it together.

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
