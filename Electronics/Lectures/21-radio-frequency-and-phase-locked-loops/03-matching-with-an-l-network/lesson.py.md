# 21.3 Matching with an L network

**Question.** A 200 Ω load must be fed from a 50 Ω source at 100 MHz with the most power and no line to cut. What two components do it, in which order, and why does a bigger ratio of resistances give a narrower match and a larger loss in the inductor?

**You need:** [chapter 21.1](../01-the-smith-chart/lesson.m.md) and [chapter 3.6](../../03-complex-numbers-and-alternating-current/06-resonance-and-q/lesson.m.md). **You get:** the series–shunt L network that transforms a resistance into another, its design from the quality factor $Q = \sqrt{R_H/R_L - 1}$, the bandwidth of the match as a function of $Q$, and the loss that comes from the quality factor of the inductor.

## The circuit

From the source (50 Ω, the low resistance) a series inductor, then a shunt capacitor across the load (the high resistance).

| Symbol | Meaning | Value |
|---|---|---|
| $R_L$ | resistance of the source side (the low one) | 50 Ω |
| $R_H$ | load (the high one) | 200 Ω; also 800 Ω and 3200 Ω for the bandwidth |
| $f_0$ | frequency of the match | 100 MHz |
| $Q_L$ | quality factor of the inductor | 50 |

The quality factor of the inductor is **chosen for the lesson**, of the size of an air-core coil at this frequency; it is not that of a particular part.

```python
from circuits import schematic

schematic([
    'terminal 0,6 @left 50 ohm side',
    'inductor 0,6 4,6 L',
    'dot 4,6',
    'capacitor 4,6 4,3 C',
    'ground 4,3',
    'wire 4,6 7,6',
    'resistor 7,6 7,3 R_H',
    'ground 7,3',
], 'The L network: series L, shunt C across the high resistance')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

A resistor $R_H$ in parallel with a capacitor of reactance $X_p$ is equivalent, at one frequency, to a resistor $R_L$ in series with a reactance $X_s$, when

$$Q = \frac{R_H}{X_p} = \frac{X_s}{R_L}, \qquad R_L = \frac{R_H}{1 + Q^2} \tag{1}$$

so the series inductor, of reactance $X_s = Q R_L$, cancels the series reactance of the capacitor and leaves the resistance $R_L$. The design is

$$Q = \sqrt{\frac{R_H}{R_L} - 1}, \qquad L = \frac{Q R_L}{\omega_0}, \qquad C = \frac{Q}{\omega_0 R_H} \tag{2}$$

This is exact at $\omega_0$ only. Away from it the impedance seen from the source is $Z_{in} = j\omega L + 1/(j\omega C + 1/R_H)$ and the reflection coefficient is $\Gamma = (Z_{in} - R_L)/(Z_{in} + R_L)$. Near $\omega_0$ it grows with a slope proportional to $Q$: the fractional bandwidth for $|\Gamma| < \Gamma_{max}$ is

$$\frac{\Delta f}{f_0} \approx \frac{2\,\Gamma_{max}}{Q} \tag{3}$$

**Loss.** If the inductor has a quality factor $Q_L$ it has a series resistance $X_s/Q_L$. The input resistance is then $R_L + X_s/Q_L$ and only the fraction $R_L/(R_L + X_s/Q_L)$ of the power reaches the load: the loss is approximately

$$1 - \eta \approx \frac{X_s}{Q_L R_L} = \frac{Q}{Q_L} \tag{4}$$

A larger transformation ratio means a larger $Q$: a narrower band and more loss.

## Compute

The design for 200 Ω and the sweep of $|\Gamma|$ from $0.2f_0$ to $3f_0$, for the three ratios; then the loss with the inductor of $Q_L = 50$.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
RL, f0, QL = 50.0, 100e6, 50.0
w0 = 2*np.pi*f0
f = np.linspace(0.2, 3, 28001)*f0
w = 2*np.pi*f
RHs, cols = (200.0, 800.0, 3200.0), (BLUE, ORANGE, GRAY)
Qs, bws, Ls, Cs = [], [], [], []
plt.figure()
for RH, col in zip(RHs, cols):
    Q = np.sqrt(RH/RL - 1)
    L, C = Q*RL/w0, Q/(w0*RH)
    Zin = 1j*w*L + 1/(1j*w*C + 1/RH)
    g = abs((Zin - RL)/(Zin + RL))
    ok = f[g < 0.1]/f0
    bw = ok.max() - ok.min()
    print(f'RH = {RH:4.0f}: Q = {Q:.3f}, L = {L*1e9:.1f} nH, C = {C*1e12:.2f} pF, min |Gamma| = {g.min():.1e}, |Gamma| < 0.1 from {ok.min():.4f} to {ok.max():.4f} f0 (bandwidth {bw:.4f}, bandwidth*Q = {bw*Q:.3f})')
    Qs.append(Q); bws.append(bw); Ls.append(L); Cs.append(C)
    plt.semilogx(f/f0, 20*np.log10(g + 1e-6), color=col, linewidth=2)
plt.axis([0.2, 3, -40, 0])
plt.xlabel('frequency / f0'); plt.ylabel('|Gamma| (dB)'); plt.title('A larger ratio gives a narrower match'); plt.legend(['200 ohm (Q = 1.7)', '800 ohm (Q = 3.9)', '3200 ohm (Q = 7.9)'])
plt.show()
Xs = Qs[0]*RL
r = Xs/QL
Zp = 1/(1j*w0*Cs[0] + 1/200)
Zi = r + 1j*w0*Ls[0] + Zp
eta = (abs(Zp)**2/200)/Zi.real
print(f'inductor Q = {QL:.0f}: series resistance {r:.2f} ohm, efficiency {eta:.4f} ({10*np.log10(eta):.3f} dB), loss {1 - eta:.4f} against Q/QL = {Qs[0]/QL:.4f}')
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
RH =  200: Q = 1.732, L = 137.8 nH, C = 13.78 pF, min |Gamma| = 2.0e-16, |Gamma| < 0.1 from 0.9306 to 1.0648 f0 (bandwidth 0.1342, bandwidth*Q = 0.232)
RH =  800: Q = 3.873, L = 308.2 nH, C = 7.71 pF, min |Gamma| = 7.1e-17, |Gamma| < 0.1 from 0.9729 to 1.0264 f0 (bandwidth 0.0535, bandwidth*Q = 0.207)
RH = 3200: Q = 7.937, L = 631.6 nH, C = 3.95 pF, min |Gamma| = 7.1e-17, |Gamma| < 0.1 from 0.9872 to 1.0126 f0 (bandwidth 0.0254, bandwidth*Q = 0.202)
inductor Q = 50: series resistance 1.73 ohm, efficiency 0.9665 (-0.148 dB), loss 0.0335 against Q/QL = 0.0346
```

For 200 Ω the network is a series inductor of 137.8 nH and a shunt capacitor of 13.8 pF ($Q = 1.73$): at $f_0$ the reflection is zero, and it stays under 0.1 (20 dB of return loss) over 13 % of $f_0$. For 800 Ω ($Q = 3.9$) the band is 5.4 %, for 3200 Ω ($Q = 7.9$) 2.6 %: the product of band and $Q$ is about 0.2, as (3) says. With an inductor of $Q_L = 50$ the loss at $f_0$ is 3.3 % (0.15 dB) for 200 Ω; it would be four times as much at $Q = 7.9$.

## Check

```python
assert abs(Qs[0] - np.sqrt(3)) < 1e-12 and abs(Ls[0]*1e9 - 137.83) < 0.01 and abs(Cs[0]*1e12 - 13.78) < 0.01, '(2)'
assert all(0.19 < b*q < 0.25 for b, q in zip(bws, Qs)), '(3): bandwidth * Q is about 2 * 0.1'
assert bws[0] > bws[1] > bws[2], 'a larger ratio is narrower'
assert abs((1 - eta)/(Qs[0]/QL) - 1) < 0.05, '(4)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

To match 200 Ω to 50 Ω at 100 MHz: a series inductor of 137.8 nH on the 50 Ω side and a shunt capacitor of 13.8 pF on the 200 Ω side, from $Q = \sqrt{R_H/R_L - 1}$. The match is perfect at $f_0$ only, wide about $0.2/Q$ of $f_0$ for a return loss of 20 dB, and loses about $Q/Q_L$ of the power in the inductor.

## Limits

- The network is a *narrow-band* match by construction: the larger the ratio, the narrower. A wider band needs more sections, as with the chain of quarter-wave sections of chapter 19.3.
- Only the inductor has loss; the capacitor has a quality factor of hundreds and is neglected, and so are the parasitic capacitance of the coil and the inductance of the leads, which at 100 MHz move the values by a few per cent.
- The design is for real resistances; a load with a reactance is first brought to a resistance by absorbing its reactance in $L$ or $C$.
- The same transformation can be done with a series capacitor and a shunt inductor (a high-pass); the two differ in what they pass outside the band (a DC path for the second).

## Exercises

1. Design the network for 50 Ω to 100 Ω at 50 MHz.
2. How much does the loss become for $R_H = 3200$ Ω and $Q_L = 50$?
3. What is the bandwidth for $|\Gamma| < 0.2$ of the 800 Ω match?

### Solutions

1. $Q = 1$; $L = QR_L/\omega_0 = 50/(2\pi\,50\cdot10^6) = 159$ nH; $C = Q/(\omega_0 R_H) = 1/(2\pi\,50\cdot10^6\cdot100) = 31.8$ pF.
2. $Q/Q_L = 7.94/50 = 16$ % (to first order), about 0.75 dB; the approximation (4) is less accurate when the loss is not small.
3. From (3), $2\cdot0.2/3.87 \approx 10$ % of $f_0$.
