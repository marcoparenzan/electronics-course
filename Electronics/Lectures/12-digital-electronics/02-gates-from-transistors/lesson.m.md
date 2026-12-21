# 12.2 Gates from transistors

**Question.** What limits how fast a CMOS gate switches, and what does switching cost?

**You need:** [chapter 6.6](../../06-transistors/06-the-mosfet/lesson.m.md) and [chapter 12.1](../01-boolean-algebra-and-gates/lesson.m.md). **You get:** the CMOS inverter and NAND in the simulator: noise margins, delay, power.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{DD}$ | supply | 3.3 V |
| $k, V_t$ | both transistor types | 1 mA/V², 0.7 V |
| $C_L$ | load | 1 pF |

```matlab
schematic({
  'wire 1,6 7,6'
  'text 0.5,6 V_{DD}'
  'pmos 2,5'
  'pmos 6,5 @mirror'
  'wire 2,4 6,4'
  'wire 4,4 4,3.5'
  'nmos 4,2.5'
  'nmos 4,0.5'
  'terminal 1,5 @left a'
  'terminal 7,5 @right b'
  'terminal 3,2.5 @left a'
  'terminal 3,0.5 @left b'
  'ground 4,-0.5'
  'wire 6,4 7.5,4'
  'terminal 7.5,4 @right y'
}, 'CMOS NAND: p-channel in parallel, n-channel in series')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

An n-channel MOSFET conducts when its gate is high, a p-channel one when its gate is low. In CMOS one network pulls the output up and the complementary one pulls it down; at rest one of the two is off, and **no current flows**.

Switching charges and discharges the load. Each cycle takes $C_LV_{DD}$ of charge from the supply, so

$$P = C_L V_{DD}^2 f \tag{1}$$

A transistor in saturation delivers $I \approx \frac k2 (V_{DD}-V_t)^2$, so the delay to half swing is about

$$t_d \approx \frac{C_L V_{DD}/2}{I} \tag{2}$$

The **noise margins** are read where the transfer curve has slope $-1$: $NM_L = V_{IL} - V_{OL}$, $NM_H = V_{OH} - V_{IH}$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
VDD = 3.3;  k = 1e-3;  Vth = 0.7;  CL = 1e-12;
inv = @(in) {'V1 dd 0 3.3', in, 'M1 o i 0 nmos k=1m vt=0.7 lambda=0.02', 'M2 o i dd pmos k=1m vt=0.7 lambda=0.02'};
vi = linspace(0, VDD, 331);
for m = 1:numel(vi)
  d = circuit_dc(inv(sprintf('V2 i 0 %.6g', vi(m))));
  vo(m) = at(d, 'o');
end
slope = diff(vo)./diff(vi);
steep = find(slope < -1);
VIL = vi(steep(1));  VIH = vi(steep(end) + 1);
NML = VIL - vo(end)
NMH = vo(1) - VIH
```

```text
NML = 1.4000
NMH = 1.4000
```

```matlab
figure; plot(vi, vo, 'Color', blue, 'LineWidth', 2); hold on
plot([VIL VIL], [0 VDD], '--', 'Color', orange); plot([VIH VIH], [0 VDD], '--', 'Color', orange)
xlabel('input (V)'); ylabel('output (V)'); title('Transfer curve of the inverter')
```

![Figure 2](lesson.m_images/cell-007-1.png)

### Delay and energy

```matlab
t = circuit_tran([inv('V2 i 0 pulse(0,3.3,5n,10n,20n)'), {'C1 o 0 1p'}, {'M9 0 0 0 nmos'}], 0.02e-9, 45e-9);
o = t.v(strcmp('o', t.nodes), :);  i = t.v(strcmp('i', t.nodes), :);
```

```matlab
figure; plot(1e9*t.t, i, 'Color', gray); hold on; plot(1e9*t.t, o, 'Color', blue, 'LineWidth', 2)
legend('input', 'output'); xlabel('time (ns)'); ylabel('V'); title('The output follows with a delay')
k1 = find(t.t > 25e-9 & i < VDD/2, 1);  k2 = find(t.t > t.t(k1) & o > VDD/2, 1);
tdRise = t.t(k2) - t.t(k1)
estimate = CL*VDD/2/(k/2*(VDD - Vth)^2)
sel = t.t >= 20e-9 & t.t < 40e-9;
iv = t.current(strcmp('V1', t.names), :);
energy = -VDD*trapz(t.t(sel), iv(sel))
cv2 = CL*VDD^2
```

```text
tdRise = 4.8000e-10
estimate = 4.8817e-10
energy = 1.0890e-11
cv2 = 1.0890e-11
```

![Figure 3](lesson.m_images/cell-010-1.png)

### The NAND

```matlab
for a = 0:1
  for b = 0:1
    d = circuit_dc({'V1 dd 0 3.3', sprintf('V2 a 0 %g', VDD*a), sprintf('V3 b 0 %g', VDD*b), ...
      'M1 y a x nmos k=1m vt=0.7', 'M2 x b 0 nmos k=1m vt=0.7', 'M3 y a dd pmos k=1m vt=0.7', 'M4 y b dd pmos k=1m vt=0.7'});
    y(a+1, b+1) = at(d, 'y');
  end
end
y
```

```text
y =

    3.3000    3.3000
    3.3000    0.0000
```

## Check

The truth table is that of NAND, the measured energy per cycle is $C_LV^2$, and the delay is of the order of (2).

```matlab
assert(all(all((y > VDD/2) == [true true; true false])), 'NAND')
assert(abs(energy/cv2 - 1) < 0.1, '(1)')
assert(tdRise/estimate > 0.6 && tdRise/estimate < 1.8, '(2)')
assert(NML > 0.8 && NMH > 0.8, 'margins')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The current of the transistors against the capacitance to be charged; and every cycle costs $C_LV_{DD}^2$ whatever the speed.

## Limits

- **Square-law model**, no transistor capacitances except the load: real short-channel devices differ.
- Leakage, ignored here, matters in modern processes.

## Exercises

1. Power of $10^6$ such nodes switching at 100 MHz?
2. Same at $V_{DD}$ = 1.8 V?
3. Why is a NAND preferred to a NOR in CMOS?

### Solutions

```matlab
printf('1.  %.2f W\n', 1e6*cv2*1e8)
printf('2.  %.2f W\n', 1e6*CL*1.8^2*1e8)
printf('3.  its series transistors are the n-channel ones, which have the higher mobility\n')
```

```text
1.  1089.00 W
2.  324.00 W
3.  its series transistors are the n-channel ones, which have the higher mobility
```

## Summary

- No static current; $P = CV^2f$.
- Speed is current over capacitance.

**Next:** [chapter 12.3](../03-combinational-circuits/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
