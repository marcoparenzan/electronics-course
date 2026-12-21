# 15.2 Real switches: MOSFET, IGBT, diode

**Question.** How fast should a converter switch, and with which transistor?

**You need:** [chapter 6.6](../../06-transistors/06-the-mosfet/lesson.m.md) and [chapter 15.1](../01-why-switch/lesson.m.md). **You get:** conduction and switching losses, the MOSFET against the IGBT, a choice of frequency.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | blocked voltage | 400 V |
| MOSFET | $R_{on}$, transition times | 100 mΩ, 20 ns |
| IGBT | $V_{CE}$, transition times | 1.6 V, 100 ns |
| $D$ | duty cycle | 0.5 |

## Equations

**Conduction**: a MOSFET is a resistance, an IGBT or a diode mostly a voltage drop:

$$P_{MOS} = D\,R_{on}I^2, \qquad P_{IGBT} = D\,V_{CE}I \tag{1}$$

**Switching**: during a transition of duration $t_r$ with an inductive load the device sees voltage and current together:

$$P_{sw} = \tfrac12 V I (t_r + t_f) f \tag{2}$$

Raising $f$ shrinks the inductor, as $1/f$, but raises (2). A simple size-and-loss cost has a minimum.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
V = 400;  D = 0.5;  Ron = 0.1;  tM = 20e-9;  Vce = 1.6;  tI = 100e-9;
I = linspace(0.5, 30, 200);  f = 20e3;
Pm = D*Ron*I.^2 + 0.5*V*I*2*tM*f;
Pi = D*Vce*I + 0.5*V*I*2*tI*f;
figure; plot(I, Pm, 'Color', blue, 'LineWidth', 2); hold on; plot(I, Pi, 'Color', orange, 'LineWidth', 2)
legend('MOSFET', 'IGBT', 'Location', 'northwest'); xlabel('current (A)'); ylabel('loss (W)'); title('At 20 kHz')
Icross = fzero(@(i) D*Ron*i^2 + V*i*tM*f - D*Vce*i - V*i*tI*f, [1 100])
```

```text
Icross = 28.8000
```

![Figure 1](lesson.m_images/cell-005-1.png)

### One transition, resolved in time

```matlab
tr = 20e-9;  t = linspace(0, tr, 401);  I0 = 10;
v = V*(1 - t/tr);  i = I0*ones(size(t));
% inductive load: current stays while the voltage falls, after it has risen
ta = linspace(0, tr, 401);  ia = I0*ta/tr;  va = V*ones(size(ta));
Eon = trapz(ta, va.*ia) + trapz(t, v.*i)
```

```text
Eon = 8.0000e-05
```

### Choosing the frequency

```matlab
fs = logspace(3, 6, 300);  I0 = 10;
loss = D*Ron*I0^2 + V*I0*tM*fs;
size_ = 2e5./fs;                % cost of the inductor, falling with frequency, in the same arbitrary units
total = loss + size_;
[~, k] = min(total);  best = fs(k)
formula = sqrt(2e5/(V*I0*tM))
figure; loglog(fs, loss, 'Color', orange, 'LineWidth', 2); hold on; loglog(fs, size_, 'Color', gray, 'LineWidth', 2); loglog(fs, total, 'Color', blue, 'LineWidth', 2)
legend('losses', 'inductor', 'sum'); xlabel('frequency (Hz)'); title('A compromise')
```

```text
best = 4.9619e+04
formula = 50000
```

![Figure 2](lesson.m_images/cell-009-1.png)

## Check

The switching energy of the resolved transition is $VI(t_{rise})$, as in (2); the optimum is where the two costs are equal.

```matlab
assert(abs(Eon - V*I0*tr)/(V*I0*tr) < 1e-6, '(2)')
assert(abs(best/formula - 1) < 0.03, 'optimum')
assert(D*Ron*5^2 + V*5*tM*f < D*Vce*5 + V*5*tI*f, 'MOSFET better at low current')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Below the crossover current the MOSFET loses less, above it the IGBT; the frequency is a compromise between filter size and switching loss.

## Limits

- **Device figures are invented but typical**; datasheets give them at specific temperature and gate drive.
- Diode reverse recovery and gate charge add to the losses.
- The inductor cost law is an illustration.

## Exercises

1. MOSFET loss at 10 A, 100 kHz?
2. Effect of doubling $R_{on}$ with temperature?
3. Why are IGBTs used in traction inverters?

### Solutions

```matlab
printf('1.  %.0f W\n', D*Ron*100 + V*10*tM*100e3)
printf('2.  conduction loss doubles: %.0f W at 10 A\n', D*2*Ron*100)
printf('3.  high voltage, high current, moderate frequency\n')
```

```text
1.  13 W
2.  conduction loss doubles: 10 W at 10 A
3.  high voltage, high current, moderate frequency
```

## Summary

- Conduction grows with current, switching with frequency.

**Next:** [chapter 15.3](../03-the-buck-converter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
