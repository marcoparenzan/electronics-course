# 10.4 Inside the op-amp

**Question.** Where do a gain of 100 000, a high input resistance and a single pole come from?

**You need:** [chapter 8.6](../../08-frequency-limits-and-multi-transistor-circuits/06-current-mirrors-and-active-loads/lesson.m.md), [8.7](../../08-frequency-limits-and-multi-transistor-circuits/07-the-differential-pair/lesson.m.md), [8.8](../../08-frequency-limits-and-multi-transistor-circuits/08-output-stages/lesson.m.md) and [9.7](../../09-feedback-and-stability/07-compensation/lesson.m.md). **You get:** the three stages, their gains and what each specification comes from.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I_T$ | tail current | 200 µA |
| $I_2$ | second stage current | 1 mA |
| $C_c$ | compensation | 30 pF |
| $\beta, V_A$ | | 150, 80 V |

```matlab
schematic({
  'box 0,3 3,3 pair'
  'box 4,3 7,3 gain'
  'box 8,3 11,3 buffer'
  'capacitor 3.5,4.5 7.5,4.5 C_c'
  'wire 3.5,3 3.5,4.5'
  'wire 7.5,3 7.5,4.5'
  'wire 3,3 4,3'
  'wire 7,3 8,3'
}, 'Three stages')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

| Stage | Circuit | Gives |
|---|---|---|
| input | differential pair with mirror load | difference, $g_{m1} = I_T/2V_t$ |
| middle | common emitter with current-source load | most of the gain; the compensation |
| output | follower | low output resistance, current |

The first stage drives the input resistance of the second:

$$A_1 = g_{m1}\,(r_{o2}\parallel r_{o4}\parallel r_{\pi5}), \qquad A_2 = g_{m5}\,(r_{o5}\parallel R_{I}\parallel \beta R_L) \tag{1}$$

With Miller compensation,

$$GBW \approx \frac{g_{m1}}{2\pi C_c}, \qquad SR = \frac{I_T}{C_c} \tag{2}$$

The **slew rate** appears because the first stage can deliver at most its tail current into $C_c$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
IT = 200e-6;  I2 = 1e-3;  Cc = 30e-12;  VA = 80;  beta = 150;
gm1 = IT/2/Vt;  ro = @(I) (VA + 5)/I;
par = @(r) 1/sum(1./r);
A1 = gm1*par([ro(IT/2), ro(IT/2), beta*Vt/I2]);
A2 = I2/Vt*par([ro(I2), 150*10e3]);
printf('A1 = %.0f, A2 = %.0f, total %.0f (%.0f dB)\n', A1, A2, A1*A2, 20*log10(A1*A2))
printf('GBW = %.2f MHz, slew rate %.1f V/us\n', gm1/(2*pi*Cc)/1e6, IT/Cc/1e6)
```

```text
A1 = 15, A2 = 3112, total 46252 (93 dB)
GBW = 20.52 MHz, slew rate 6.7 V/us
```

```matlab
f = logspace(0, 7, 300);  A0 = A1*A2;  GBW = gm1/(2*pi*Cc);  fp = GBW/A0;
figure; semilogx(f, 20*log10(abs(A0./(1 + 1j*f/fp))), 'Color', blue, 'LineWidth', 2)
xlabel('frequency (Hz)'); ylabel('open-loop gain (dB)'); title('The expected response: one pole, then -20 dB per decade')
```

![Figure 2](lesson.m_images/cell-007-1.png)

## Check

The model's consistency: the single pole that gives this gain-bandwidth is the Miller pole of chapter 9.7.

```matlab
R1 = A1/gm1;  R2 = A2/(I2/Vt);
pMiller = 1/(2*pi*R1*Cc*(I2/Vt)*R2);
assert(abs(pMiller/fp - 1) < 1e-9, 'Miller pole')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Gain from two high-resistance nodes; input resistance from a pair running at small current; the single pole from one capacitor around the second stage.

## Limits

- These are estimates; chapter 10.5 builds the circuit and measures them.
- Real op-amps add bias circuits, protection and more refined stages.

## Exercises

1. Input bias current with $\beta = 150$?
2. GBW with $C_c = 10$ pF?
3. Why not more than three stages?

### Solutions

```matlab
printf('1.  %.0f nA\n', 1e9*IT/2/beta)
printf('2.  %.1f MHz\n', gm1/(2*pi*10e-12)/1e6)
printf('3.  each high-resistance node adds a pole, and compensation gets harder\n')
```

```text
1.  667 nA
2.  61.6 MHz
3.  each high-resistance node adds a pole, and compensation gets harder
```

## Summary

- Pair, gain stage, follower.
- $GBW = g_{m1}/2\pi C_c$, $SR = I_T/C_c$.

**Next:** [chapter 10.5](../05-build-an-op-amp-from-transistors/lesson.m.md) builds it.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
