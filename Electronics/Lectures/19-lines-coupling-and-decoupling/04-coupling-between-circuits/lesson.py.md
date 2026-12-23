# 19.4 Coupling between circuits

**Question.** Two traces run side by side. One carries a 1 V edge, the other is quiet and belongs to a different circuit. How much of the edge appears on the quiet one, through the capacitance and through the mutual inductance between them, and what do twisting and shielding change?

**You need:** [chapter 19.1](../01-when-a-wire-is-a-line/lesson.m.md) and [chapter 3.3](../../03-complex-numbers-and-alternating-current/03-impedance/lesson.m.md). **You get:** the two coupling mechanisms as transfer functions and as pulses in time, the resistance at which one overtakes the other, and the effect of twisting the pair and of a shield.

## The circuit

An *aggressor* net carries a 1 V edge into 50 Ω, so a current of 20 mA. The *victim* is a second net with a driver and a receiver of equal resistance $R_v$; the noise is read at the receiver. Both couplings are taken as lumped and placed at the receiver end. The mutual inductance $M$ links the two loops and is not drawn.

| Symbol | Meaning | Value |
|---|---|---|
| $V_a$, $Z_a$ | aggressor swing and its resistance | 1 V, 50 Ω |
| $t_r$ | rise time of the edge | 1 ns |
| $C_m$ | capacitance between the nets | 2 pF |
| $M$ | mutual inductance between the loops | 20 nH |
| $C_v$ | capacitance of the victim to ground | 10 pF |
| $R_v$ | resistance of the victim's driver and of its receiver | 50 Ω, or 1 kΩ |
| $R_n$ | resistance the noise current sees, $R_v/2$ | 25 Ω, or 500 Ω |

The coupling values are **chosen for the lesson**, of the size of two traces some millimetres apart; they are not measured on a board.

```python
from circuits import schematic

schematic([
    'terminal 0,11 @left V_a',
    'resistor 0,11 2,11 Z_a',
    'wire 2,11 8,11',
    'dot 5,11',
    'resistor 8,11 8,8 Z_a',
    'ground 8,8',
    'capacitor 5,11 5,5 C_m',
    'dot 5,5',
    'wire 2,5 8,5',
    'capacitor 3,5 3,2 C_v',
    'ground 3,2',
    'resistor 8,5 8,2 R_n',
    'ground 8,2',
], 'The aggressor (top), the victim (bottom) and the coupling capacitance')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Capacitive coupling.** The aggressor injects the current $C_m\,dV_a/dt$ into the victim node, which has the resistance $R_n$ and the capacitance $C_m + C_v$ to ground. The transfer function from $V_a$ to the noise is a high-pass:

$$H_C(j\omega) = \frac{j\omega C_m R_n}{1 + j\omega R_n (C_m + C_v)} \tag{1}$$

At low frequency $|H_C| = \omega C_m R_n$: it grows with frequency and with the victim's resistance. For a ramp of height $V_a$ and rise time $t_r$ the noise peaks at the end of the ramp, with $\tau = R_n(C_m + C_v)$:

$$V_{C,pk} = R_n C_m\,\frac{V_a}{t_r}\left(1 - e^{-t_r/\tau}\right) \tag{2}$$

**Inductive coupling.** The aggressor current $I_a = V_a/Z_a$ in a loop linked with the victim loop induces a voltage $M\,dI_a/dt$ in series with it. Half of it (the divider $R_v/2R_v$) reaches the receiver:

$$H_L(j\omega) = \frac{j\omega M}{2 Z_a}, \qquad V_{L,pk} = \frac{M}{2}\,\frac{V_a/Z_a}{t_r} \tag{3}$$

It does *not* depend on $R_v$. The ratio at low frequency is

$$\frac{|H_C|}{|H_L|} = \frac{C_m Z_a R_v}{M} \tag{4}$$

so the **capacitive** coupling dominates above $R_v = M/(C_m Z_a)$ and the **inductive** one below: high-impedance circuits pick up the field of the voltage, low-impedance circuits that of the current.

## Compute

The transfer functions from 1 MHz to 1 GHz for $R_v = 50$ Ω and 1 kΩ, then the two pulses in time for $R_v = 1$ kΩ: the capacitive one from a direct simulation of the victim node, the inductive one from (3). The simulation steps the node equation $(C_m + C_v)\,dv/dt = C_m\,dV_a/dt - v/R_n$ with 2 ps steps.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Va, Za, tr, Cm, M, Cv = 1.0, 50.0, 1e-9, 2e-12, 20e-9, 10e-12

def cappeak(Rv, Cm, Cv, Va, tr):
    Rn = Rv/2
    return Rn*Cm*(Va/tr)*(1 - np.exp(-tr/(Rn*(Cm + Cv))))

def capsim(Rv, Cm, Cv, Va, tr, tend):
    Rn, dt = Rv/2, 2e-12
    n = int(tend/dt)
    t = np.arange(n)*dt
    v = np.zeros(n)
    for k in range(n - 1):
        dva = Va/tr if t[k] < tr else 0.0
        v[k+1] = v[k] + dt*(Cm*dva - v[k]/Rn)/(Cm + Cv)
    return t, v

def HC(w, Rv, Cm=Cm):
    Rn = Rv/2
    return 1j*w*Cm*Rn/(1 + 1j*w*Rn*(Cm + Cv))

f = np.logspace(6, 9, 300)
w = 2*np.pi*f
HL = w*M/(2*Za)
HC50, HC1k = HC(w, 50), HC(w, 1000)
r200 = abs(HC(w[0], 200))/HL[0]
print(f'ratio |Hc|/|Hl| at 1 MHz: Rv = 50: {abs(HC50[0])/HL[0]:.3f}, Rv = 1 k: {abs(HC1k[0])/HL[0]:.3f}, Rv = 200: {r200:.3f} (formula (4): {Cm*Za*50/M:.3f}, {Cm*Za*1000/M:.3f}, {Cm*Za*200/M:.3f})')
plt.figure()
plt.loglog(f/1e6, abs(HC1k), color=BLUE, linewidth=2)
plt.loglog(f/1e6, abs(HC50), color=BLUE, linewidth=1.5, linestyle='--')
plt.loglog(f/1e6, HL, color=ORANGE, linewidth=2)
plt.xlabel('frequency (MHz)'); plt.ylabel('noise / aggressor'); plt.title('Capacitive pickup rises with the victim resistance, inductive does not'); plt.legend(['capacitive, Rv = 1 k', 'capacitive, Rv = 50', 'inductive (any Rv)'])
plt.show()
t1, v1 = capsim(1000, Cm, Cv, Va, tr, 30e-9)
t2, v2 = capsim(50, Cm, Cv, Va, tr, 30e-9)
print(f'capacitive peak: Rv = 1 k: simulated {v1.max():.4f}, formula (2) {cappeak(1000, Cm, Cv, Va, tr):.4f}; Rv = 50: simulated {v2.max():.4f}, formula {cappeak(50, Cm, Cv, Va, tr):.4f}; inductive (3): {M/2*(Va/Za)/tr:.4f}')
plt.figure()
plt.plot(t1*1e9, v1, color=BLUE, linewidth=2)
plt.plot(t1*1e9, (M/2*(Va/Za)/tr)*(t1 < tr), color=ORANGE, linewidth=2)
plt.xlabel('time (ns)'); plt.ylabel('noise at the receiver (V)'); plt.title('Rv = 1 k: a long capacitive tail, a short inductive pulse'); plt.legend(['capacitive', 'inductive'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

![Figure 3](lesson.py_images/cell-004-2.png)

```text
ratio |Hc|/|Hl| at 1 MHz: Rv = 50: 0.250, Rv = 1 k: 4.996, Rv = 200: 1.000 (formula (4): 0.250, 5.000, 1.000)
capacitive peak: Rv = 1 k: simulated 0.1535, formula (2) 0.1535; Rv = 50: simulated 0.0482, formula 0.0482; inductive (3): 0.2000
```

At low frequency the capacitive transfer is 5 times the inductive one for $R_v = 1$ kΩ, a quarter of it for 50 Ω, and equal at 200 Ω, as (4) says. Above the corner $1/(2\pi R_n (C_m + C_v))$ (26.5 MHz for 1 kΩ) the capacitive curve flattens at $C_m/(C_m + C_v) = 1/6$; the inductive one keeps rising with the frequency. In time, the 1 kΩ victim receives a capacitive pulse of 0.15 V that decays with $\tau = 6$ ns and an inductive one of 0.20 V that lasts as long as the edge.

### Twisting and shielding

Twisting the pair makes the loop areas alternate and the induced voltages cancel; a shield around the victim intercepts the electric field. How much each helps depends on the construction. The two factors below are **chosen for the lesson** and are not measured: $M$ divided by 20 by the twist, $C_m$ divided by 100 by the shield. The worst case adds the two peaks, taking them with the same sign.

```python
cases = ['bare', 'twisted', 'shielded', 'both']
fm, fc = [1, 1/20, 1, 1/20], [1, 1, 1/100, 1/100]
worst = {}
for Rv in (50, 1000):
    worst[Rv] = []
    for j in range(4):
        pk = cappeak(Rv, Cm*fc[j], Cv, Va, tr) + M*fm[j]/2*(Va/Za)/tr
        worst[Rv].append(pk)
        print(f'Rv = {Rv:4d}, {cases[j]:<8}: worst-case noise {pk:.4f} V')
w50, w1k = worst[50], worst[1000]
```

```text
Rv =   50, bare    : worst-case noise 0.2482 V
Rv =   50, twisted : worst-case noise 0.0582 V
Rv =   50, shielded: worst-case noise 0.2005 V
Rv =   50, both    : worst-case noise 0.0105 V
Rv = 1000, bare    : worst-case noise 0.3535 V
Rv = 1000, twisted : worst-case noise 0.1635 V
Rv = 1000, shielded: worst-case noise 0.2018 V
Rv = 1000, both    : worst-case noise 0.0118 V
```

The twist is worth the most where the inductive pulse dominates (50 Ω); the shield where the capacitive one does (1 kΩ). Only with **both** is the noise small in both cases. Fixing the wrong one does little: the twisted pair on the 1 kΩ victim improves it by 2 times, the shield on the 50 Ω one by 1.2 times.

## Check

```python
assert abs(abs(HC50[0])/HL[0]/(Cm*Za*50/M) - 1) < 0.01 and abs(abs(HC1k[0])/HL[0]/(Cm*Za*1000/M) - 1) < 0.01, '(4) at 1 MHz'
assert abs(r200 - 1) < 0.01, 'crossover at M/(Cm Za) = 200 ohm'
assert abs(v1.max()/cappeak(1000, Cm, Cv, Va, tr) - 1) < 0.015 and abs(v2.max()/cappeak(50, Cm, Cv, Va, tr) - 1) < 0.015, '(2)'
assert abs(M/2*(Va/Za)/tr - 0.2) < 1e-12, '(3)'
assert w50[0]/w50[3] > 5 and w1k[0]/w1k[3] > 25, 'both measures give the largest reduction'
assert w1k[0]/w1k[1] < 2.5 and w50[0]/w50[2] < 1.3, 'the wrong measure helps little'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A 1 V, 1 ns edge couples a pulse on a neighbouring net by two paths. The capacitive pulse, $R_n C_m V_a/t_r$ up to the divider $C_m/(C_m + C_v)$, grows with the resistance of the victim; the inductive pulse, $M\,dI_a/dt$ halved by the divider, does not depend on it. They are equal for $R_v = M/(C_m Z_a) = 200$ Ω: below it use twisting (cuts $M$), above it shielding (cuts $C_m$), and use both when in doubt.

## Limits

- Both couplings are lumped at the receiver end. On a real line the coupling is distributed and adds *near-end* and *far-end* crosstalk (a pulse at the source end of the victim that lasts $2T$, and one at the far end that lasts $t_r$); the lumped result is valid for $T \ll t_r$ (chapter 19.1).
- The victim loop inductance is neglected: this requires $L_{loop}/(2R_v) \ll t_r$, which fails for 50 Ω and a loop of 100 nH ($2$ ns).
- The signs of the two pulses depend on the geometry; adding the peaks is the worst case, not the expected one.
- The twist and shield factors are declared. A shield grounded at one end stops the electric field but not the magnetic one; the effect on $M$ of a shield grounded at both ends is not considered.

## Exercises

1. What is the inductive pulse for a 3.3 V edge into 50 Ω of 0.5 ns, with $M = 10$ nH, on a victim with $R_v = 50$ Ω?
2. Which resistance equalises the two couplings if $C_m$ is halved?
3. Why does doubling $C_v$ (the victim's capacitance to ground) reduce the capacitive pulse, and the inductive one not?

### Solutions

1. $I_a = 3.3/50 = 66$ mA; $V_{L,pk} = (M/2)(I_a/t_r) = 5\text{ nH}\cdot 66\text{ mA}/0.5\text{ ns} = 0.66$ V.
2. $R_v = M/(C_m Z_a)$ is inversely proportional to $C_m$: it doubles, to 400 Ω.
3. The capacitive current is divided between $C_m$ and $C_v$: the larger $C_v$, the smaller the voltage for the same charge ($C_m/(C_m + C_v)$ in (1)); the induced voltage in series with the loop does not involve any capacitor.
