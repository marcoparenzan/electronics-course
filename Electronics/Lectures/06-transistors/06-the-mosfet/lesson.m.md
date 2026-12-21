# 6.6 The MOSFET

**Question.** With an insulated gate, what decides whether current flows, and how much?

**You need:** [chapter 6.5](../05-the-jfet/lesson.m.md). **You get:** threshold, the two conducting regions and where the square law fails.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_T$ | threshold voltage | 2 V |
| $k$ | transconductance parameter | 20 mA/V² |
| $\lambda$ | channel-length modulation | 0.02 V⁻¹ |

```matlab
schematic({
  'vsource 0,2 0,0 @left v_{GS}'
  'wire 0,2 2,2'
  'nmos 3,2'
  'wire 3,3 5,3'
  'vsource 5,3 5,0 v_{DS}'
  'wire 3,1 3,0'
  'wire 0,0 5,0'
}, 'Measuring an n-channel MOSFET')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The gate is separated from the silicon by oxide: a capacitor. When $v_{GS} > V_T$ it draws electrons to the surface and forms a channel between source and drain. With $v_{ov} = v_{GS} - V_T$:

| Region | Condition | Current |
|---|---|---|
| off | $v_{ov} \le 0$ | 0 |
| triode | $v_{DS} < v_{ov}$ | $k\left(v_{ov}v_{DS} - v_{DS}^2/2\right)(1+\lambda v_{DS})$ |
| saturation | $v_{DS} \ge v_{ov}$ | $\frac k2 v_{ov}^2 (1+\lambda v_{DS})$ |

Note the names: MOSFET **saturation** is the BJT's **active** region.

For small $v_{DS}$ the triode is a resistor $r_{DS} \approx 1/(k v_{ov})$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
k = 20e-3;  VT = 2;  lam = 0.02;
function i = mos(vgs, vds, k, VT, lam)
  ov = max(vgs - VT, 0);
  i = zeros(size(vds));
  t = vds < ov;
  i(t) = k*(ov*vds(t) - vds(t).^2/2);
  i(~t) = k/2*ov^2;
  i = i.*(1 + lam*vds);
end
v = linspace(0, 8, 401);
figure; hold on
for g = [2.5 3 3.5 4 4.5]
  plot(v, 1e3*mos(g, v, k, VT, lam), 'Color', blue, 'LineWidth', 1.5)
end
plot(v, 1e3*k/2*v.^2.*(1 + lam*v), '--', 'Color', orange); ylim([0 80])
xlabel('drain-source voltage (V)'); ylabel('drain current (mA)'); title('Gate voltage 2.5 to 4.5 V; dashed: edge of saturation')
printf('on resistance at 4.5 V: %.1f ohm\n', 1/(k*(4.5 - VT)))
```

```text
on resistance at 4.5 V: 20.0 ohm
```

![Figure 2](lesson.m_images/cell-006-1.png)

## Check

The solver at points in both regions, and in the triode near zero the resistor value.

```matlab
for p = [3 5; 4.5 0.5; 4 1.0; 1.5 5]'
  r = circuit_dc({sprintf('V1 g 0 %g', p(1)), sprintf('V2 d 0 %g', p(2)), 'M1 d g 0 nmos k=20m vt=2 lambda=0.02'});
  assert(abs(cur(r,'M1') - mos(p(1), p(2), k, VT, lam)) < 1e-8, 'point')
end
assert(abs(mos(4.5, 1e-3, k, VT, lam)/1e-3 - k*2.5) < 1e-3*k, 'resistor')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The gate voltage above the threshold: no gate current at DC, a square law in saturation, a controlled resistor in the triode.

## Limits

- **Short modern devices** saturate by velocity: current closer to linear in $v_{ov}$.
- **Below threshold** the current is not zero but exponential.
- **The body diode** of a power MOSFET conducts in reverse.
- **Thin gate oxide** is destroyed by static discharge.

## Exercises

1. Current at $v_{GS}=5$ V, $v_{DS}=10$ V?
2. $v_{GS}$ for 10 mA in saturation, $\lambda = 0$?
3. $g_m$ there?

### Solutions

```matlab
printf('1.  %.0f mA\n', 1e3*mos(5, 10, k, VT, lam))
printf('2.  %.2f V\n', VT + sqrt(2*10e-3/k))
printf('3.  %.0f mA/V\n', 1e3*sqrt(2*k*10e-3))
```

```text
1.  108 mA
2.  3.00 V
3.  20 mA/V
```

## Summary

- Threshold, triode, saturation.
- Insulated gate: no DC current, only charge.

**Next:** [chapter 6.7](../07-mosfet-switch-and-cmos-inverter/lesson.m.md): switching.

**Further reading** (not consulted while writing this lesson). Any text on semiconductor devices or digital circuits.
