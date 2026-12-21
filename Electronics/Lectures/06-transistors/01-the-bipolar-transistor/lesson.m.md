# 6.1 The bipolar transistor

**Question.** Two junctions back to back should block in both directions. Why does a small current into the middle layer make a large one flow?

**You need:** [chapter 5.2](../../05-diodes/02-the-diode-equation-and-the-load-line/lesson.m.md). **You get:** the mechanism, the Ebers-Moll equations and the meaning of $\beta$.

## The device

| Symbol | Meaning | Value |
|---|---|---|
| $v_{BE}, v_{BC}$ | the two junction voltages | |
| $I_S$ | saturation current | $10^{-14}$ A |
| $\beta_F, \beta_R$ | current gain, forward and reverse | 100, 1 |
| $i_C, i_B, i_E$ | collector, base, emitter currents | |

```matlab
schematic({
  'vsource 0,3.5 0,0 @left V_{CC}'
  'wire 0,3.5 5,3.5'
  'resistor 5,3.5 5,2 R_C'
  'npn 5,1'
  'wire 3,1 4,1'
  'vsource 3,1 3,0 @left V_{BE}'
  'wire 0,0 5,0'
}, 'An npn transistor with its two sources')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### The mechanism

The base is **very thin**. The forward-biased base-emitter junction injects electrons into it. Before they can recombine, most reach the collector junction, whose field sweeps them away. So the collector current is set by $v_{BE}$ and hardly by the collector voltage; the base only has to supply the few that recombine.

### Ebers-Moll, transport form

With $f = I_S(e^{v_{BE}/V_t}-1)$ and $r = I_S(e^{v_{BC}/V_t}-1)$:

$$i_C = f - r - \frac{r}{\beta_R}, \qquad i_B = \frac{f}{\beta_F} + \frac{r}{\beta_R}, \qquad i_E = -(i_C + i_B) \tag{1}$$

### The active region

With the collector junction reversed, $r \approx 0$:

$$i_C \approx I_S e^{v_{BE}/V_t}, \qquad i_B = \frac{i_C}{\beta_F} \tag{2}$$

The exponential is the diode's; the gain $\beta = i_C/i_B$ depends on manufacture and temperature and is **poorly controlled**: 100 to 400 for the same part number.

The symmetric emitter and collector are not equivalent: doping makes $\beta_R$ tiny.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Is = 1e-14;  bf = 100;  br = 1;
F = @(v) Is*(exp(v/Vt) - 1);
ic = @(vbe, vbc) F(vbe) - F(vbc) - F(vbc)/br;
ib = @(vbe, vbc) F(vbe)/bf + F(vbc)/br;
for vbe = [0.55 0.60 0.65 0.70]
  printf('vbe = %.2f V:  ic = %9.4f mA,  ib = %8.3f uA\n', vbe, 1e3*ic(vbe, -4), 1e6*ib(vbe, -4))
end
```

```text
vbe = 0.55 V:  ic =    0.0174 mA,  ib =    0.174 uA
vbe = 0.60 V:  ic =    0.1201 mA,  ib =    1.201 uA
vbe = 0.65 V:  ic =    0.8308 mA,  ib =    8.308 uA
vbe = 0.70 V:  ic =    5.7475 mA,  ib =   57.475 uA
```

```matlab
v = linspace(0.45, 0.75, 200);
figure; semilogy(v, ic(v, -4), 'Color', blue, 'LineWidth', 2); hold on
semilogy(v, ib(v, -4), 'Color', orange, 'LineWidth', 2)
legend('collector', 'base', 'Location', 'northwest'); xlabel('base-emitter voltage (V)'); ylabel('A'); title('Two parallel exponentials, a factor beta apart')
```

![Figure 2](lesson.m_images/cell-007-1.png)

## Check

**First:** the circuit solver at a fixed bias against (1). **Second:** the three currents add to zero. **Third:** 60 mV per decade.

```matlab
r = circuit_dc({'V1 b 0 0.65', 'V2 c 0 5', 'Q1 c b 0 npn bf=100 br=1'});
assert(abs(cur(r,'Q1') - ic(0.65, 0.65 - 5)) < 1e-9, 'collector')
assert(abs(-cur(r,'V1') - ib(0.65, 0.65 - 5)) < 1e-9, 'base')
assert(abs(ic(0.65 + Vt*log(10), -4)/ic(0.65, -4) - 10) < 1e-6, 'decade')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Because the two junctions share a thin base: what one injects, the other collects. The base current is only the small loss on the way.

## Limits

- **$\beta$ falls at very small and very large currents**; (1) keeps it constant.
- **Junction capacitances and transit time** are missing (chapter 8.2).
- **Breakdown** of the collector junction is not modelled.

## Exercises

1. $i_B$ for $i_C = 2$ mA and $\beta = 250$?
2. How much must $v_{BE}$ rise to double $i_C$?
3. Collector current if collector and emitter are swapped, $v_{BC} = 0.65$ V, $v_{BE} = -4$ V?

### Solutions

```matlab
printf('1.  %.0f uA\n', 1e6*2e-3/250)
printf('2.  %.1f mV\n', 1e3*Vt*log(2))
printf('3.  %.4f mA\n', 1e3*ic(-4, 0.65))
```

```text
1.  8 uA
2.  17.9 mV
3.  -1.6617 mA
```

## Summary

- Thin base: injected carriers reach the collector.
- Active region: $i_C = I_S e^{v_{BE}/V_t}$, $i_B = i_C/\beta$.
- $\beta$ is large and unreliable.

**Next:** [chapter 6.2](../02-characteristic-curves/lesson.m.md) draws the whole behaviour.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on bipolar transistors.
