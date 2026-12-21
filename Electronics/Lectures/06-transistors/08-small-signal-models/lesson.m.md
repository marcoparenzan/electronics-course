# 6.8 Small-signal models

**Question.** For a small signal, what linear circuit is a biased transistor?

**You need:** [chapter 5.6](../../05-diodes/06-small-signals/lesson.m.md) and [chapter 6.6](../06-the-mosfet/lesson.m.md). **You get:** $g_m$, $r_\pi$, $r_o$ for BJT, JFET and MOSFET.

## The model

| Symbol | Meaning |
|---|---|
| $g_m$ | transconductance |
| $r_\pi$ | input resistance (BJT) |
| $r_o$ | output resistance |

```matlab
schematic({
  'resistor 0,3 0,0 @left r_{pi}'
  'voltage -1.5,2.6 -1.5,0.4 v'
  'icontrolled 3,3 3,0 @left g_m v'
  'resistor 5,3 5,0 r_o'
  'wire 3,3 5,3'
  'wire 0,0 5,0'
}, 'Hybrid-pi: base (top left), collector (top right), emitter (bottom)')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Linearise $i_C(v_{BE}, v_{CE})$ and $i_B$ at the operating point:

| | BJT | JFET, MOSFET |
|---|---|---|
| $g_m$ | $I_C/V_t$ | $2I_D/v_{ov}$ |
| input | $r_\pi = \beta/g_m$ | open |
| $r_o$ | $(V_A + V_{CE})/I_C$ | $(1/\lambda + V_{DS})/I_D$ |

($v_{ov} = v_{GS} - V_T$ or $v_{GS} - V_P$.) At equal current the BJT has several times the $g_m$. The **intrinsic gain** $g_m r_o$ is the most a single device can give.

## Compute

Each derivative by the model and by finite differences of the solver.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
function i = ids(vbe, vce, lines)
  r = circuit_dc([{sprintf('V1 b 0 %.12g', vbe), sprintf('V2 c 0 %.12g', vce)}, lines]);
  i = r.current(strcmp('X', r.names));
  if isempty(i), i = r.current(end); end
end
h = 1e-4;
names = {'BJT', 'JFET', 'MOSFET'};
devs  = {'Q1 c b 0 npn bf=150 va=80', 'J1 c b 0 njf idss=10m vp=-3 lambda=0.01', 'M1 c b 0 nmos k=20m vt=2 lambda=0.02'};
bias  = [0.66, -1.5, 2.5];
gm = zeros(1,3);  ro = zeros(1,3);  I0 = zeros(1,3);
for n = 1:3
  d = {devs{n}};
  I0(n) = ids(bias(n), 5, d);
  gm(n) = (ids(bias(n)+h, 5, d) - ids(bias(n)-h, 5, d))/(2*h);
  ro(n) = 2*h/(ids(bias(n), 5+h, d) - ids(bias(n), 5-h, d));
  printf('%-7s I = %6.3f mA  gm = %7.2f mA/V  ro = %6.1f kohm  gm*ro = %5.0f\n', names{n}, 1e3*I0(n), 1e3*gm(n), 1e-3*ro(n), gm(n)*ro(n))
end
```

```text
BJT     I =  1.290 mA  gm =   49.87 mA/V  ro =   65.4 kohm  gm*ro =  3261
JFET    I =  2.625 mA  gm =    3.50 mA/V  ro =   40.0 kohm  gm*ro =   140
MOSFET  I =  2.750 mA  gm =   11.00 mA/V  ro =   20.0 kohm  gm*ro =   220
```

## Check

Against the table, and an AC analysis of a common-source stage against $-g_m(R_D \parallel r_o)$.

```matlab
assert(abs(gm(1)/(I0(1)/Vt) - 1) < 0.01, 'BJT gm')
assert(abs(gm(2)/(2*I0(2)/1.5) - 1) < 0.01, 'JFET gm')
assert(abs(gm(3)/(2*I0(3)/0.5) - 1) < 0.01, 'MOS gm')
assert(abs(ro(1)/((80 + 5)/I0(1)) - 1) < 0.02, 'BJT ro')
assert(abs(ro(3)/((50 + 5)/I0(3)) - 1) < 0.02, 'MOS ro')
r = circuit_dc({'V1 v 0 12', 'V2 g 0 2.5', 'R1 v d 1k', 'M1 d g 0 nmos k=20m vt=2 lambda=0.02'});
vds = at(r,'d');  id = cur(r,'M1');
g = 2*id/0.5;  o = (50 + vds)/id;
ac = circuit_ac({'V1 v 0 12', 'V2 b 0 2.5', 'V3 g b ac(1,0)', 'R1 v d 1k', 'M1 d g 0 nmos k=20m vt=2 lambda=0.02'}, 1e3);
A = real(at(ac,'d'));
printf('gain: solver %.3f, formula %.3f\n', A, -g*(1e3*o/(1e3 + o)))
assert(abs(A/(-g*1e3*o/(1e3 + o)) - 1) < 1e-3, 'stage')
disp('all checks passed')
```

```text
gain: solver -11.247, formula -11.247
all checks passed
```

### Answer

A voltage-controlled current source $g_m v$, with $r_o$ across it, and for the BJT a resistor $r_\pi$ at the input. The bias sets the values.

## Limits

- **No capacitances**: valid at low frequency only (part 8).
- **Valid for small signals** (chapter 5.6).

## Exercises

1. $g_m$, $r_\pi$ of a BJT at 1 mA with $\beta = 150$?
2. Gain of a common emitter with 4.7 kΩ and $r_o$ ignored at 1 mA?
3. Why does raising $I_C$ not raise $g_m r_o$?

### Solutions

```matlab
printf('1.  %.1f mA/V, %.2f kohm\n', 1e3*1e-3/Vt, 150*Vt/1e-3/1e3)
printf('2.  %.0f\n', -1e-3/Vt*4.7e3)
printf('3.  gm grows and ro falls in the same proportion: the product is about VA/Vt = %.0f\n', 80/Vt)
```

```text
1.  38.7 mA/V, 3.88 kohm
2.  -182
3.  gm grows and ro falls in the same proportion: the product is about VA/Vt = 3095
```

## Summary

- $g_m$ from the bias current; $r_o$ from the Early or $\lambda$ slope.
- The linear model turns part 3 on transistor circuits.

**Next:** [chapter 6.9](../09-transistors-in-the-simulator/lesson.m.md) writes them into our simulator.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics.
