# 6.7 MOSFET switch and the CMOS inverter

**Question.** Why does a chip with billions of transistors consume almost nothing when idle, and more the faster it runs?

**You need:** [chapter 6.6](../06-the-mosfet/lesson.m.md). **You get:** the CMOS inverter, its transfer curve and the switching power $CV^2f$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{DD}$ | supply | 5 V |
| $k, V_T$ | both transistors | 2 mA/V², 1 V |
| $C_L$ | load: the next gates | 1 nF |
| $f$ | switching frequency | 100 kHz |

```matlab
schematic({
  'vsource 0,4 0,0 @left V_{DD}'
  'wire 0,4 5,4'
  'pmos 5,3'
  'nmos 5,1'
  'wire 4,1 4,3'
  'wire 3,2 4,2'
  'wire 5,2 6,2'
  'capacitor 6,2 6,0 C_L'
  'wire 0,0 6,0'
}, 'CMOS inverter')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The p transistor pulls up when the input is low, the n transistor pulls down when it is high. In either steady state one of them is off: **no current flows from supply to ground**.

The threshold of the inverter, where input equals output, is $V_{DD}/2$ for matched transistors.

### Energy of one cycle

Charging $C_L$ takes charge $C V$ from the supply, energy $CV^2$; half stays in the capacitor and half is lost in the transistor. Discharging loses the stored half.

$$P = C_L V_{DD}^2 f \tag{1}$$

independent of the transistor resistance.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
vin = linspace(0, 5, 201);  vout = zeros(size(vin));  i = zeros(size(vin));
for j = 1:numel(vin)
  r = circuit_dc({'V1 v 0 5', sprintf('V2 i 0 %.12g', vin(j)), 'M1 o i v pmos k=2m vt=1 lambda=0.02', 'M2 o i 0 nmos k=2m vt=1 lambda=0.02'});
  vout(j) = at(r,'o');  i(j) = cur(r,'M2');
end
figure('Position', [0 0 620 600])
subplot(2,1,1); plot(vin, vout, 'Color', blue, 'LineWidth', 2); ylabel('output (V)'); title('Transfer curve and supply current')
subplot(2,1,2); plot(vin, 1e3*i, 'Color', orange, 'LineWidth', 2); ylabel('current (mA)'); xlabel('input (V)')
```

![Figure 2](lesson.m_images/cell-006-1.png)

### In time

```matlab
f = 100e3;  CL = 1e-9;
r = circuit_tran({'V1 v 0 5', 'V2 i 0 pulse(0,5,0,5u,10u)', 'M1 o i v pmos k=2m vt=1', 'M2 o i 0 nmos k=2m vt=1', 'C1 o 0 1n'}, 5e-9, 30e-6);
o = r.v(strcmp('o', r.nodes), :);
period = r.t > 10e-6 & r.t <= 20e-6;
is = -r.current(strcmp('V1', r.names), :);
P = 5*mean(is(period));
printf('power from the supply %.3f mW;  C V^2 f = %.3f mW\n', 1e3*P, 1e3*CL*25*f)
figure; plot(1e6*r.t, o, 'Color', blue, 'LineWidth', 2); xlabel('time (us)'); ylabel('output (V)'); title('Driving 1 nF')
```

```text
power from the supply 2.500 mW;  C V^2 f = 2.500 mW
```

![Figure 3](lesson.m_images/cell-008-1.png)

## Check

Symmetry of the curve, no static current, and (1).

```matlab
assert(abs(vout(101) - 2.5) < 0.01, 'midpoint')
assert(abs(i(1)) < 1e-9 && abs(i(end)) < 1e-9, 'static current')
assert(max(abs(vout + fliplr(vout) - 5)) < 1e-3, 'symmetry')
assert(abs(P/(CL*25*f) - 1) < 0.03, '(1)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

At rest one transistor of each pair is off. Every change of state costs $CV^2$, so power grows with frequency, capacitance and the square of the supply: this is why logic voltages have fallen.

## Limits

- **Leakage** makes modern chips consume power even at rest.
- **Shoot-through** during the edge adds power with slow inputs.
- **Gate charge** of power MOSFETs must be supplied by the driver (chapter 15.4).

## Exercises

1. Power at 3.3 V instead of 5 V, all else equal?
2. Peak current in the middle of the curve from the square law?
3. $10^6$ gates of 2 fF at 1 V and 1 GHz, each switching one cycle in ten?

### Solutions

```matlab
printf('1.  %.2f of the power\n', (3.3/5)^2)
printf('2.  %.2f mA\n', 1e3*2e-3/2*(2.5 - 1)^2*(1 + 0.02*2.5))
printf('3.  %.1f W\n', 1e6*2e-15*1^2*1e9*0.1)
```

```text
1.  0.44 of the power
2.  2.36 mA
3.  0.2 W
```

## Summary

- Complementary pair: no static path.
- Dynamic power $CV^2f$.

**Next:** [chapter 6.8](../08-small-signal-models/lesson.m.md) linearises all three transistors.

**Further reading** (not consulted while writing this lesson). Any text on digital integrated circuits.
