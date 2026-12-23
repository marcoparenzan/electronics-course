# 22.7 Batteries as components

**Question.** A lithium-ion cell of 2.5 Ah is discharged at 0.25 A, 2.5 A and 5 A. How much charge and energy does it deliver in each case, and what does the terminal voltage do? What does a pulse of 4 A do to it? Two cells in parallel with different internal resistances, how do they share the current? And a lead-acid battery of 7 Ah: why does it deliver only half of that when it is emptied in half an hour?

**You need:** [chapter 1.2](../../01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.m.md), [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) and [chapter 16.6](../../16-photovoltaic-systems/06-batteries/lesson.m.md). **You get:** a battery as an open-circuit voltage that depends on the charge, a series resistance and an RC branch (the Thévenin model), the C-rate, the capacity and the energy that are delivered at a given current, the sharing of the current between cells in parallel, the series string limited by its weakest cell, and Peukert's law for a lead-acid battery.

## The circuit

A source $E(s)$ (the open-circuit voltage, a function of the state of charge $s$ between 0 and 1), a resistance $R_0$, a parallel $R_1C_1$, and the load current $I$.

| Symbol | Meaning | Value |
|---|---|---|
| $Q$ | capacity | 2.5 Ah |
| $E(s)$ | open-circuit voltage | $3.6 + 0.6s - 0.5e^{-s/0.04}$ V |
| $R_0$, $R_1$, $C_1$ | series resistance, polarisation branch | 60 mΩ, 40 mΩ, 2 F ($\tau$ = 80 ms) |
| $V_{cut}$ | cut-off of the terminal voltage | 3.0 V |
| lead-acid | $Q_{20}$, Peukert exponent | 7 Ah at 20 h, $k = 1.2$ |

The curve $E(s)$ (with its knee near the empty), the resistances and the exponent are **chosen for the lesson**: they have the shape and the order of magnitude of real cells, not the values of a datasheet, and they change with temperature and age.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 E(s)',
    'resistor 0,8 3,8 R0',
    'resistor 3,8 6,8 R1',
    'capacitor 3,6 6,6 C1',
    'wire 3,8 3,6',
    'wire 6,8 6,6',
    'wire 6,8 9,8',
    'resistor 9,8 9,3 load',
    'wire 0,3 9,3',
    'ground 0,3',
], 'The Thevenin model of a cell: a source that depends on the charge, a resistance and an RC branch')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**The cell.** With the discharge current $I$ (positive out of the cell):

$$\frac{ds}{dt} = -\frac{I}{3600\,Q},\qquad \frac{dv_1}{dt} = \frac{I}{C_1} - \frac{v_1}{R_1C_1},\qquad V = E(s) - R_0I - v_1 \tag{1}$$

with $Q$ in ampere-hours. The step at the beginning of a pulse is $R_0I$, the slow creep that follows is $v_1 \to R_1I$ with the time constant $R_1C_1$. The **C-rate** is $I/Q$: 1C empties the cell in an hour.

The branch is advanced with its exact exponential step, since the step of 2 s is much longer than $R_1C_1$.

**Delivered charge and energy.** The discharge ends when $V$ falls to $V_{cut}$: $Q_{del} = Q(1 - s_{end})$ and $E_{del} = \int V\,I\,dt$. The larger the current, the earlier $V_{cut}$ is reached (the drop $I(R_0+R_1)$ is subtracted from $E$) and the larger the loss $I^2R$ in the cell.

**Parallel.** Cells in parallel have the same voltage: $I_k \propto 1/R_k$, and the one with the smaller resistance carries more current and ages faster.

**Series.** The same current flows through all the cells: the string stops when the *first* cell reaches its cut-off, so its capacity is that of the weakest one, and the rest of the other cells stay charged.

**Peukert** (lead-acid): the time of discharge at the current $I$ is

$$t = H\left(\frac{Q_H}{I\,H}\right)^{k} \tag{2}$$

with $Q_H$ the capacity at the rating time $H$ (20 h): at a larger current less capacity comes out, $Q_{del} = I\,t$.

## Compute

Three discharges, the pulse, the parallel and the lead-acid battery.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Q, R0, R1, C1, Vcut = 2.5, 0.06, 0.04, 2.0, 3.0
E = lambda s: 3.6 + 0.6*s - 0.5*np.exp(-s/0.04)
def discharge(I):
    dt, s, v1, en = 2.0, 1.0, 0.0, 0.0
    q, v = [], []
    while True:
        V = E(s) - R0*I - v1
        if V <= Vcut or s <= 0: break
        q.append(Q*(1 - s)); v.append(V); en += V*I*dt/3600
        s -= I*dt/(3600*Q); e1 = np.exp(-dt/(R1*C1)); v1 = v1*e1 + I*R1*(1 - e1)
    return np.array(q), np.array(v), en
Is = [0.25, 2.5, 5.0]; res = []
for I in Is:
    q, v, en = discharge(I); res.append((q[-1], en))
    loss = I**2*(R0 + R1)*(q[-1]/I)
    print(f'{I/Q:4.2f} C ({I:4.2f} A): delivered {q[-1]:.3f} Ah ({100*q[-1]/Q:.1f} %), {en:.2f} Wh, mean voltage {en/q[-1]:.3f} V, loss in the cell about {100*loss/(en + loss):.0f} %')
s0, Iq, Ip = 0.5, 0.2, 4.0; vq = Iq*R1
V0 = E(s0) - R0*Iq - vq; Vstep = E(s0) - R0*Ip - vq; Vend = E(s0) - R0*Ip - Ip*R1*(1 - np.exp(-1/(R1*C1))) - vq*np.exp(-1/(R1*C1))
print(f'pulse of 4 A on 0.2 A at s = 0.5: V {V0:.3f} -> {Vstep:.3f} V at the step (-{1e3*R0*(Ip - Iq):.0f} mV = R0 x dI) -> {Vend:.3f} V after 1 s')
Ra, Rb, It = 0.06, 0.12, 3.0; Ia = It*Rb/(Ra + Rb); Ib = It - Ia
print(f'parallel 60 mohm and 120 mohm at 3 A: {Ia:.2f} A and {Ib:.2f} A (ratio {Ia/Ib:.1f}), heat {Ia**2*Ra:.2f} W and {Ib**2*Rb:.2f} W')
Qs = [2.5, 2.3, 2.5, 2.5]
print(f'series string of 4: capacity {min(Qs):.1f} Ah (weakest), the others keep {Qs[0] - min(Qs):.2f}, {Qs[2] - min(Qs):.2f}, {Qs[3] - min(Qs):.2f} Ah unused')
H, QH, k = 20.0, 7.0, 1.2
tpk = lambda I: H*(QH/(I*H))**k
for I in (0.35, 1.4, 3.5, 7, 14):
    print(f'lead-acid at {I:5.2f} A: {tpk(I):.2f} h, {I*tpk(I):.2f} Ah delivered ({100*I*tpk(I)/QH:.0f} % of 7 Ah)')
plt.figure()
for I, clr in zip(Is, (BLUE, ORANGE, GRAY)):
    q, v, en = discharge(I)
    plt.plot(q, v, color=clr, linewidth=2)
plt.xlabel('charge delivered (Ah)'); plt.ylabel('terminal voltage (V)'); plt.title('The same cell discharged at 0.1C, 1C and 2C'); plt.legend(['0.25 A', '2.5 A', '5 A'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
0.10 C (0.25 A): delivered 2.500 Ah (100.0 %), 9.64 Wh, mean voltage 3.855 V, loss in the cell about 1 %
1.00 C (2.50 A): delivered 2.465 Ah (98.6 %), 8.98 Wh, mean voltage 3.642 V, loss in the cell about 6 %
2.00 C (5.00 A): delivered 2.367 Ah (94.7 %), 8.08 Wh, mean voltage 3.415 V, loss in the cell about 13 %
pulse of 4 A on 0.2 A at s = 0.5: V 3.880 -> 3.652 V at the step (-228 mV = R0 x dI) -> 3.500 V after 1 s
parallel 60 mohm and 120 mohm at 3 A: 2.00 A and 1.00 A (ratio 2.0), heat 0.24 W and 0.12 W
series string of 4: capacity 2.3 Ah (weakest), the others keep 0.20, 0.20, 0.20 Ah unused
lead-acid at  0.35 A: 20.00 h, 7.00 Ah delivered (100 % of 7 Ah)
lead-acid at  1.40 A: 3.79 h, 5.31 Ah delivered (76 % of 7 Ah)
lead-acid at  3.50 A: 1.26 h, 4.42 Ah delivered (63 % of 7 Ah)
lead-acid at  7.00 A: 0.55 h, 3.84 Ah delivered (55 % of 7 Ah)
lead-acid at 14.00 A: 0.24 h, 3.35 Ah delivered (48 % of 7 Ah)
```

The cell gives all of its 2.5 Ah at 0.25 A (0.1C), 98.6 % at 1C and 94.7 % at 2C: the rest stays in the cell because the voltage under load reaches 3.0 V earlier. The energy falls faster than the charge, 9.64, 8.98 and 8.08 Wh, since the mean voltage falls from 3.86 to 3.42 V, and the share of the energy turned into heat in the cell goes from 1 % to 6 % and 13 %. The pulse of 4 A at half charge drops the voltage by 228 mV at once ($R_0\,\Delta I$) and by 160 mV more in the second after it (the polarisation $R_1I$, with $\tau$ = 80 ms): from 3.88 V to 3.50 V. Two cells of 60 and 120 mΩ in parallel share 3 A as 2 A and 1 A, and the better cell dissipates twice the heat. In a string of four, the weaker cell of 2.3 Ah stops the string, 0.2 Ah of each of the others unused. The lead-acid battery gives 100 % of its 7 Ah in 20 h, 76 % in 3.8 h, 55 % at 7 A (the 1C rate, 33 minutes) and 48 % at 14 A.

## Check

```python
q1, v1_, e1_ = discharge(0.25); q2, v2_, e2_ = discharge(2.5); q3, v3_, e3_ = discharge(5.0)
assert q1[-1] > 2.49 and q2[-1] < q1[-1] and q3[-1] < q2[-1], 'less charge at larger current'
assert abs(q2[-1] - 2.465) < 0.01 and abs(q3[-1] - 2.367) < 0.01, 'values'
assert e3_/q3[-1] < e2_/q2[-1] < e1_/q1[-1], 'mean voltage falls'
assert abs(Vstep - V0 + R0*(Ip - Iq)) < 1e-12 and abs(Vend - 3.500) < 0.005, 'pulse'
assert abs(Ia/Ib - 2) < 1e-12 and abs(Ia + Ib - It) < 1e-12, 'parallel sharing'
assert abs(tpk(0.35) - 20) < 1e-9 and abs(tpk(7)*7 - 3.84) < 0.02 and 14*tpk(14) < 7*tpk(7), 'Peukert'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A battery is not a voltage: it is an open-circuit voltage that falls with the charge, in series with a resistance and a slower polarisation branch. The terminal voltage drops at once by $R_0\,\Delta I$ when the load steps, and creeps down for the next tenths of a second; the cell reaches the cut-off earlier, and delivers less charge and less energy, the larger the current, and wastes more of it as heat ($I^2R$). Cells in parallel share the current in inverse proportion to their resistance; cells in series stop at the weakest. A lead-acid battery loses capacity at a high current much more (Peukert): 55 % at the one-hour rate (7 A for 7 Ah).

## Limits

- The model is for a small signal around one state of charge, at one temperature. The resistances rise a lot when the cell is cold (several times at −20 °C) and with age; the capacity falls.
- The open-circuit voltage has a hysteresis and the relaxation after a discharge takes hours: one RC branch represents only the first second.
- A lithium-ion cell must never be taken beyond its voltage limits (4.2 V and about 3.0 V) nor beyond the current limits of its datasheet: it is a protection circuit, not a loss of capacity.
- The Peukert formula is an empirical fit valid between about 0.05C and 1C.
- Primary cells (alkaline) have a larger and rising resistance with the discharge; their voltage falls without a knee.

## Exercises

1. A 2 Ah cell with $R_0 + R_1$ = 0.15 Ω is discharged at 2 A with $E$ = 3.8 V. What is the terminal voltage in the steady state, and what power is lost in the cell?
2. Two cells of 80 mΩ and 120 mΩ are in parallel and deliver 5 A. What current in each?
3. A lead-acid battery of 7 Ah at 20 h ($k$ = 1.2) is discharged at 2 A. How long does it last, and how much charge does it deliver?

### Solutions

1. $V = 3.8 - 2\cdot0.15 = 3.5$ V; the loss is $I^2R = 4\cdot0.15 = 0.6$ W, of the 7.6 W of the source (8 %).
2. $I_1 = 5\cdot120/200 = 3$ A and $I_2 = 2$ A.
3. $t = 20(7/40)^{1.2} = 20\cdot0.1236 = 2.47$ h; $2\cdot2.47 = 4.94$ Ah, 71 % of the rating.
