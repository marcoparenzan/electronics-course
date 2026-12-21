# 16.6 Batteries

**Question.** How much of what goes into a battery comes out?

**You need:** [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) and [chapter 15.3](../../15-power-electronics/03-the-buck-converter/lesson.m.md). **You get:** an equivalent circuit, the state of charge and the converter that goes both ways.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| pack | 16 LiFePO4 cells | 51.2 V, 100 Ah |
| $R_0$ | instant resistance | 20 mΩ |
| $R_1, C_1$ | slow part | 15 mΩ, 2000 F |
| $I$ | current, positive in discharge | ±50 A |
| $V_{bus}$ | DC bus | 400 V |

```matlab
schematic({
  'vsource 0,2 0,0 @left E(SoC)'
  'resistor 0,2 2,2 R_0'
  'resistor 2,2 4,2 R_1'
  'wire 2,2 2,3.2'
  'capacitor 2,3.2 4,3.2 C_1'
  'wire 4,3.2 4,2'
  'terminal 5,2 +'
  'wire 4,2 5,2'
  'wire 0,0 5,0'
  'terminal 5,0 -'
}, 'Battery model')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

$$SoC(t) = SoC_0 - \frac1{Q}\int i\,dt \tag{1}$$

$$v = E(SoC) - R_0i - v_1, \qquad C_1\dot v_1 = i - \frac{v_1}{R_1} \tag{2}$$

The open-circuit voltage $E$ of this chemistry is very flat in the middle: voltage is a poor gauge of charge, so (1) is counted instead. A half bridge between battery and bus works as a buck to charge and as a boost to discharge, with $D = v/V_{bus}$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
soc_t = [0 0.05 0.1 0.2 0.4 0.6 0.8 0.9 0.95 1];
ocv_t = 16*[2.80 3.05 3.18 3.23 3.28 3.30 3.33 3.35 3.38 3.45];
Q = 100*3600;  R0 = 0.02;  R1 = 0.015;  C1 = 2000;  dt = 1;
```

```matlab
i = [50*ones(1,3600), zeros(1,900), -50*ones(1,3600), zeros(1,900)];   % discharge, rest, charge, rest
N = numel(i);  soc = zeros(1,N);  v = zeros(1,N);
s = 0.8;  v1 = 0;  a = exp(-dt/(R1*C1));
for k = 1:N
  v(k) = interp1(soc_t, ocv_t, s) - R0*i(k) - v1;
  soc(k) = s;
  v1 = a*v1 + R1*(1 - a)*i(k);
  s = s - i(k)*dt/Q;
end
t = (0:N-1)*dt/3600;
```

```matlab
figure('Position', [0 0 620 520])
subplot(3,1,1); plot(t, i, 'Color', gray, 'LineWidth', 2); ylabel('A'); title('Half the capacity out and back in')
subplot(3,1,2); plot(t, v, 'Color', blue, 'LineWidth', 2); ylabel('V')
subplot(3,1,3); plot(t, 100*soc, 'Color', orange, 'LineWidth', 2); ylabel('SoC (%)'); xlabel('time (h)')
Eout = sum(v(i > 0).*i(i > 0))*dt/3.6e6
Ein = -sum(v(i < 0).*i(i < 0))*dt/3.6e6
roundTrip = Eout/Ein
lost = sum(R0*i.^2)*dt/3.6e6
duty = [min(v) max(v)]/400
```

```text
Eout = 2.5492
Ein = 2.7236
roundTrip = 0.9360
lost = 0.1000
duty =

    0.1258    0.1376
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The state of charge returns to its start, the step at current onset is $R_0I$, and the energy difference is the heat in the resistances.

```matlab
assert(abs(s - 0.8) < 1e-9, '(1)')
assert(abs((interp1(soc_t, ocv_t, 0.8) - v(1)) - R0*50) < 1e-9, '(2)')
heat = 2*3600*50^2*(R0 + R1)/3.6e6;
assert(abs((Ein - Eout) - heat)/heat < 0.05, 'losses')
assert(roundTrip > 0.9 && roundTrip < 1, 'efficiency')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

About 95% at this current, before the losses of the converter. Half the current would halve the loss fraction.

## Limits

- Ageing, temperature and hysteresis of the voltage are ignored.
- A real pack needs a management system that watches every cell.

## Exercises

1. Energy stored in the pack?
2. Time to charge from 20% to 80% at 50 A?
3. Why count charge instead of reading voltage?

### Solutions

```matlab
printf('1.  %.2f kWh\n', 51.2*100/1000)
printf('2.  %.1f h\n', 0.6*100/50)
printf('3.  the curve is flat: a few mV are many percent\n')
```

```text
1.  5.12 kWh
2.  1.2 h
3.  the curve is flat: a few mV are many percent
```

## Summary

- A battery is a source that depends on charge, with resistance and memory.

**Next:** [chapter 16.7](../07-synchronising-with-the-grid/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
