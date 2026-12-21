# 16.1 The sun as a source

**Question.** How much should a panel be tilted?

**You need:** [chapter 1.1](../../01-circuits-constant-in-time/01-charge-current-voltage-power/lesson.m.md) for power and energy. **You get:** the position of the sun and the irradiance on a tilted plane.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\varphi$ | latitude | 45° |
| $\beta$ | tilt of the panel | to be chosen |
| $n$ | day of the year | 1 to 365 |
| $\omega$ | hour angle | 15° per hour from noon |

## Equations

The axis of the Earth is inclined, so the **declination** of the sun swings during the year:

$$\delta = 23.45^\circ \sin\frac{360(284+n)}{365} \tag{1}$$

The angle $\theta$ between the sun and the normal to a plane facing south, tilted by $\beta$, satisfies

$$\cos\theta = \sin(\varphi-\beta)\sin\delta + \cos(\varphi-\beta)\cos\delta\cos\omega \tag{2}$$

and with $\beta = 0$ it gives the zenith angle $\theta_z$. The longer the path through the atmosphere, the weaker the beam. A common clear-sky approximation, with air mass $AM = 1/\cos\theta_z$:

$$G_{beam} = 1361\cdot 0.7^{AM^{0.678}} \tag{3}$$

plus a diffuse part, here taken as 10% of the beam.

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
lat = 45;  hour = 4:0.25:20;
figure; hold on
days = [355 80 172];  colours = {gray, blue, orange};
for k = 1:3
  plot(hour, clearsky(lat, 35, days(k), hour), 'Color', colours{k}, 'LineWidth', 2);
end
xlabel('solar time (h)'); ylabel('W/m^2'); title('Clear days on a plane tilted 35 degrees'); legend('21 December', '21 March', '21 June')
```

![Figure 1](lesson.m_images/cell-006-1.png)

### A whole year for every tilt

```matlab
tilts = 0:5:90;
[hh, dd] = meshgrid(0.5:1:23.5, 1:365);
for k = 1:numel(tilts)
  g = clearsky(lat, tilts(k), dd, hh);
  year(k) = sum(g(:))/1000;              % kWh/m2
end
[best, kb] = max(year);
bestTilt = tilts(kb)
gain = best/year(1) - 1
figure; plot(tilts, year, 'Color', orange, 'LineWidth', 2); xlabel('tilt (degrees)'); ylabel('kWh/m^2 per year'); title('Clear-sky energy against tilt')
```

```text
bestTilt = 35
gain = 0.2093
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The declination is $\pm23.45^\circ$ at the solstices, and the best tilt is a little below the latitude.

```matlab
d = @(n) 23.45*sind(360*(284 + n)/365);
assert(abs(d(172) - 23.45) < 0.01 && abs(d(355) + 23.45) < 0.01, '(1)')
assert(bestTilt >= 25 && bestTilt <= 45, 'tilt')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A tilt somewhat below the latitude, and the maximum is flat: a roof a few degrees off loses very little.

## Limits

- **Clear sky only.** Clouds add diffuse light and lower the best tilt.
- Solar time differs from clock time by longitude and by the equation of time.

## Exercises

1. Height of the sun at noon on 21 June at 45°?
2. Why is winter weaker, besides the short day?
3. Loss with the panel flat?

### Solutions

```matlab
printf('1.  %.2f degrees\n', 90 - 45 + 23.45)
printf('2.  low sun: longer air path and large angle on the ground\n')
printf('3.  %.1f %% less than the best tilt\n', 100*(1 - year(1)/best))
```

```text
1.  68.45 degrees
2.  low sun: longer air path and large angle on the ground
3.  17.3 % less than the best tilt
```

## Summary

- Geometry gives the angle, the atmosphere the strength.

**Next:** [chapter 16.2](../02-the-solar-cell/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
