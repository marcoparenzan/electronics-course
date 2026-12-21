# 6.5 The JFET

**Question.** Can a voltage control a current while drawing no current at all?

**You need:** [chapter 5.1](../../05-diodes/01-semiconductors-and-the-pn-junction/lesson.m.md) and [chapter 6.2](../02-characteristic-curves/lesson.m.md). **You get:** pinch-off, the square law, self-bias and transconductance.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_{DSS}$ | current with $v_{GS}=0$ | 10 mA |
| $V_P$ | pinch-off voltage (n channel: negative) | −3 V |
| $R_D, R_S$ | drain, source resistors | 1.8 kΩ, 470 Ω |

```matlab
schematic({
  'vsource 0,5 0,0 @left V_{DD}'
  'wire 0,5 5,5'
  'njf 5,2.5'
  'resistor 5,5 5,3.5 R_D'
  'resistor 5,1.5 5,0 R_S'
  'resistor 3,2.5 3,0 @left R_G'
  'wire 3,2.5 4,2.5'
  'wire 0,0 5,0'
}, 'Self-biased JFET')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

A channel of n silicon between source and drain, with a p gate on its side. A negative $v_{GS}$ reverse-biases the junction, the depletion region (chapter 5.1) widens and the channel narrows. At $V_P$ it closes. No gate current flows except leakage.

Above pinch-off ($v_{DS} \ge v_{GS} - V_P$):

$$i_D = I_{DSS}\left(1 - \frac{v_{GS}}{V_P}\right)^2 \tag{1}$$

Below it the channel behaves like a voltage-controlled resistor.

### Self-bias

The gate is at 0 V through $R_G$, the source at $i_D R_S$, so $v_{GS} = -i_D R_S$. Put this in (1): a quadratic in $i_D$. Only the root with $v_{GS} > V_P$ is real.

### Transconductance

$$g_m = \frac{di_D}{dv_{GS}} = \frac{2 I_{DSS}}{-V_P}\left(1 - \frac{v_{GS}}{V_P}\right) = \frac{2}{\lvert V_P\rvert}\sqrt{I_{DSS}\,i_D} \tag{2}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Idss = 10e-3;  Vp = -3;  Rs = 470;  Rd = 1.8e3;
% i = Idss (1 + i Rs/Vp)^2
x = roots([Idss*(Rs/Vp)^2, 2*Idss*Rs/Vp - 1, Idss]);
id = min(x);  vgs = -id*Rs;
gm = 2/abs(Vp)*sqrt(Idss*id);
printf('id = %.3f mA, vgs = %.3f V, gm = %.2f mA/V, drain at %.2f V\n', 1e3*id, vgs, 1e3*gm, 15 - Rd*id)
```

```text
id = 2.929 mA, vgs = -1.376 V, gm = 3.61 mA/V, drain at 9.73 V
```

```matlab
u = linspace(-3, 0, 200);
figure; plot(u, 1e3*Idss*(1 - u/Vp).^2, 'Color', blue, 'LineWidth', 2); hold on
plot([0 -3], 1e3*[0 3/Rs], 'Color', orange, 'LineWidth', 1.5)
plot(vgs, 1e3*id, 'ko'); ylim([0 10]); xlabel('gate-source voltage (V)'); ylabel('drain current (mA)'); title('Transfer curve and self-bias line')
```

![Figure 2](lesson.m_images/cell-007-1.png)

## Check

The solver on the whole circuit, and (2) by finite difference.

```matlab
r = circuit_dc({'V1 v 0 15', 'R1 v d 1.8k', 'R2 s 0 470', 'R3 g 0 1meg', 'J1 d g s njf idss=10m vp=-3'});
assert(abs(cur(r,'J1') - id) < 1e-7, 'bias')
assert(abs(at(r,'d') - (15 - Rd*id)) < 1e-3, 'drain')
h = 1e-5;
dg = Idss*((1 - (vgs+h)/Vp)^2 - (1 - (vgs-h)/Vp)^2)/(2*h);
assert(abs(dg - gm) < 1e-6*gm, 'gm')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Yes: the gate is a reverse-biased junction, so only picoamperes flow, and its voltage sets the drain current by a square law.

## Limits

- **$I_{DSS}$ and $V_P$ spread widely** between parts, more than $\beta$ matters in a BJT bias.
- **The gate conducts** if driven positive; our model ignores this.
- **Low noise** at high source impedance is its strength; transconductance is smaller than a BJT's at the same current.

## Exercises

1. Current at $v_{GS} = -1.5$ V?
2. $g_m$ at $v_{GS}=0$?
3. $g_m$ of a BJT at the same current as our bias, for comparison.

### Solutions

```matlab
printf('1.  %.2f mA\n', 1e3*Idss*(1 - 1.5/3)^2)
printf('2.  %.2f mA/V\n', 1e3*2*Idss/3)
printf('3.  %.0f mA/V against %.2f\n', 1e3*id/Vt, 1e3*gm)
```

```text
1.  2.50 mA
2.  6.67 mA/V
3.  113 mA/V against 3.61
```

## Summary

- The gate voltage narrows the channel.
- $i_D = I_{DSS}(1 - v_{GS}/V_P)^2$ above pinch-off.
- A source resistor biases it from a grounded gate.

**Next:** [chapter 6.6](../06-the-mosfet/lesson.m.md): the gate behind glass.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on field-effect transistors.
