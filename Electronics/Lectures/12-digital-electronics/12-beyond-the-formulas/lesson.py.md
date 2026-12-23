# 12.12 Beyond the formulas

**Question.** The formulas of the last two chapters give exact numbers for ideal parts. How far from them is a real oscillator: with resistors and capacitors that have tolerances, a supply that moves, an input that draws current, thresholds that carry noise, and comparators that take time?

**You need:** [chapter 12.11](../11-the-astable/lesson.m.md), [chapter 11.5](../../11-active-filters/05-sensitivity/lesson.m.md) and [chapter 7.8](../../07-one-transistor-amplifiers/08-noise/lesson.m.md). **You get:** five departures from the ideal astable, each as a formula and a simulation: tolerances, the supply, an input current, jitter and delay.

All the non-ideal numbers in this lesson (tolerances, the input current, the noise, the delay) are **chosen for this lesson** to show the size of each effect. They are not taken from any part: a real design reads the datasheet.

## The circuit

The astable of chapter 12.11 with $R_1 = R_2 = R$, so that $t_H = 2\ln 2\,RC$, $t_L = \ln 2\,RC$ and $f = 1/(3\ln 2\,RC)$; for the first test $R_1 = 1$ kΩ, $R_2 = 10$ kΩ, $C = 10$ µF.

| Symbol | Meaning | Value |
|---|---|---|
| $\varepsilon_R,\ \varepsilon_C$ | tolerances of the resistors and of the capacitor | 1 %, and 5 % or 20 % |
| $I_b$ | current drawn out of the capacitor node by the threshold input | 250 nA |
| $\sigma_v$ | rms noise on each threshold | 5 mV |
| $t_d$ | delay from a threshold crossing to the discharge transistor changing state | 100 ns |

## Equations

**Tolerances.** The frequency is $f = 1/(\ln 2\,(R_1+2R_2)\,C)$. For small independent errors uniform in $\pm\varepsilon$, with standard deviation $\varepsilon/\sqrt3$, the relative variances add (chapter 11.5):

$$\left(\frac{\sigma_f}{f}\right)^2 = \frac{w_1^2\varepsilon_R^2 + w_2^2\varepsilon_R^2 + \varepsilon_C^2}{3}, \qquad w_1 = \frac{R_1}{R_1+2R_2},\ w_2 = \frac{2R_2}{R_1+2R_2} \tag{1}$$

**The supply.** Because both thresholds are fractions of $V_{CC}$, the period (1 of chapter 12.11) does not contain it. A circuit whose comparators used **fixed** thresholds $v_1 < v_2$ would have

$$t_H = \tau_H \ln\frac{V_{CC} - v_1}{V_{CC} - v_2} \tag{2}$$

which does depend on it.

**Input current.** A current $I_b$ taken from the capacitor node moves the targets of the exponentials: $V_{CC} - I_b(R_1+R_2)$ while charging and $-I_b R_2$ while discharging. With $\tau_H = (R_1+R_2)C$ and $\tau_L = R_2 C$:

$$t_H = \tau_H\ln\frac{V_1 - \tfrac13V_{CC}}{V_1 - \tfrac23V_{CC}},\quad t_L = \tau_L\ln\frac{\tfrac23V_{CC} - V_2}{\tfrac13V_{CC} - V_2},\quad V_1 = V_{CC} - I_b(R_1+R_2),\ V_2 = -I_bR_2 \tag{3}$$

**Jitter.** With independent noise $\sigma_v$ on the lower threshold $a$ and the upper threshold $b$ at each crossing, the period $T = \tau_H\ln\frac{V_{CC}-a}{V_{CC}-b} + \tau_L\ln\frac{b}{a'}$ ($a'$ is the next lower crossing) varies by

$$\sigma_T = \sigma_v\sqrt{\left(\frac{\tau_H}{V_{CC}-a}\right)^2 + \left(\frac{\tau_H}{V_{CC}-b} + \frac{\tau_L}{b}\right)^2 + \left(\frac{\tau_L}{a}\right)^2} \tag{4}$$

with $a = \tfrac13 V_{CC}$ and $b = \tfrac23 V_{CC}$. The upper threshold $b$ occurs in both half cycles, so its two contributions add before squaring.

**Delay.** After each crossing the capacitor keeps moving for $t_d$ before the output reacts. Each half cycle lasts $t_d$ longer, and the overshoot, of $\tfrac13V_{CC}\,t_d/\tau$, must be recovered by the next half cycle, which adds $\tau_{next}/(2\tau)\,t_d$. For $R_1 = R_2$, $\tau_H = 2\tau_L$:

$$T \approx T_0 + t_d\left(2 + \frac{\tau_H}{2\tau_L} + \frac{\tau_L}{2\tau_H}\right) = T_0 + 3.25\,t_d \quad\Rightarrow\quad \frac{f - f_0}{f_0} \approx -3.25\,t_d\,f_0 \tag{5}$$

so the error grows in proportion to the frequency.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vcc = 9

def fmc(tR, tC, N, R1, R2, C):
    r1 = R1*(1 + tR*(2*np.random.rand(N) - 1))
    r2 = R2*(1 + tR*(2*np.random.rand(N) - 1))
    c = C*(1 + tC*(2*np.random.rand(N) - 1))
    return 1/(np.log(2)*(r1 + 2*r2)*c)
```

### Tolerances

5000 oscillators with 1 % resistors and a 5 % capacitor, then with a 20 % electrolytic: the sorted frequencies are the cumulative distribution.

```python
np.random.seed(1)
N = 5000
R1, R2, C = 1e3, 10e3, 10e-6
f0 = 1/(np.log(2)*(R1 + 2*R2)*C)
fa = fmc(0.01, 0.05, N, R1, R2, C)
fb = fmc(0.01, 0.20, N, R1, R2, C)
w1, w2 = R1/(R1 + 2*R2), 2*R2/(R1 + 2*R2)
predA = np.sqrt((w1**2*0.01**2 + w2**2*0.01**2 + 0.05**2)/3)
predB = np.sqrt((w1**2*0.01**2 + w2**2*0.01**2 + 0.20**2)/3)
print(f'5% capacitor:  sigma/f = {fa.std()/fa.mean()*100:.2f} % (formula {predA*100:.2f} %)')
print(f'20% capacitor: sigma/f = {fb.std()/fb.mean()*100:.2f} % (formula {predB*100:.2f} %)')
sa, sb, p = np.sort(fa), np.sort(fb), np.arange(1, N + 1)/N*100
plt.figure()
plt.plot(sa/f0, p, color=BLUE, linewidth=2)
plt.plot(sb/f0, p, color=ORANGE, linewidth=2)
plt.xlabel('f / nominal'); plt.ylabel('oscillators below (%)'); plt.title('Spread of the frequency'); plt.legend(['5 % capacitor', '20 % capacitor'])
plt.show()
```

![Figure 1](lesson.py_images/cell-006-1.png)

```text
5% capacitor:  sigma/f = 2.93 % (formula 2.94 %)
20% capacitor: sigma/f = 11.68 % (formula 11.56 %)
```

### The supply

The same $R_1 = R_2$ oscillator with the 555 thresholds and with fixed thresholds of 2 V and 4 V (an invented comparison), for $V_{CC}$ between 6 V and 15 V, as the frequency relative to its value at 9 V.

```python
V = np.linspace(6, 15, 91)
tauH, tauL = 2, 1
T555 = (tauH*np.log(2) + tauL*np.log(2))*np.ones_like(V)
Tfix = tauH*np.log((V - 2)/(V - 4)) + tauL*np.log(4/2)
Tfix9 = tauH*np.log((9 - 2)/(9 - 4)) + tauL*np.log(4/2)
f555 = (1/T555)/(1/(tauH*np.log(2) + tauL*np.log(2)))
ffix = (1/Tfix)*Tfix9
plt.figure()
plt.plot(V, f555, color=BLUE, linewidth=2)
plt.plot(V, ffix, color=ORANGE, linewidth=2)
plt.xlabel('V_CC (V)'); plt.ylabel('f relative to 9 V'); plt.title('Thresholds that follow the supply keep the frequency'); plt.legend(['555 thresholds', 'fixed thresholds'])
plt.show()
```

![Figure 2](lesson.py_images/cell-008-1.png)

### The input current

$R_1 = R_2 = R$ from 1 kΩ to 3 MΩ with $I_b = 250$ nA, by (3), against the ideal frequency.

```python
Ib, C = 250e-9, 1e-9
Rr = np.logspace(3, np.log10(3e6), 40)
errb = np.zeros(40)
for j, Rj in enumerate(Rr):
    tH, tL = 2*Rj*C, Rj*C
    V1, V2 = Vcc - Ib*2*Rj, -Ib*Rj
    tHj = tH*np.log((V1 - Vcc/3)/(V1 - 2*Vcc/3))
    tLj = tL*np.log((2*Vcc/3 - V2)/(Vcc/3 - V2))
    errb[j] = (1/(tHj + tLj))/(1/(3*np.log(2)*Rj*C)) - 1
plt.figure()
plt.semilogx(Rr, errb*100, color=BLUE, linewidth=2)
plt.xlabel('R (ohm)'); plt.ylabel('frequency error (%)'); plt.title('A bias current matters only with large resistors')
plt.show()
```

![Figure 3](lesson.py_images/cell-010-1.png)

### Jitter

100 000 periods with independent noise of 5 mV on each threshold crossing, against (4), for $R_1 = R_2$.

```python
sig, M, RC = 5e-3, 100000, 1e-4
tauH, tauL = 2*RC, RC
a = Vcc/3 + sig*np.random.randn(M + 1)
b = 2*Vcc/3 + sig*np.random.randn(M)
T = tauH*np.log((Vcc - a[:M])/(Vcc - b)) + tauL*np.log(b/a[1:])
a0, b0 = Vcc/3, 2*Vcc/3
sigT = sig*np.sqrt((tauH/(Vcc - a0))**2 + (tauH/(Vcc - b0) + tauL/b0)**2 + (tauL/a0)**2)
print(f'T = {T.mean()*1e3:.4f} ms, jitter {T.std()*1e6:.3f} us rms (formula {sigT*1e6:.3f} us), {T.std()/T.mean()*100:.3f} % of the period')
```

```text
T = 0.2079 ms, jitter 0.478 us rms (formula 0.479 us), 0.230 % of the period
```

### Delay

$t_d = 100$ ns after each crossing. The function iterates the half cycles until the period is steady, with the exact exponentials (the overshoot changes the starting point of the next half cycle), for $R = 10$ kΩ and $C$ from 100 pF to 1 µF.

```python
td, R = 100e-9, 10e3

def tdelay(R, C, td, Vcc):
    tauH, tauL, vl = 2*R*C, R*C, Vcc/3
    for it in range(20):
        tH = tauH*np.log((Vcc - vl)/(Vcc/3))
        vh = Vcc - (Vcc/3)*np.exp(-td/tauH)
        tL = tauL*np.log(vh/(Vcc/3))
        vl = (Vcc/3)*np.exp(-td/tauL)
    return tH + td + tL + td

Cd = np.logspace(-10, -6, 25)
f0d = 1/(3*np.log(2)*R*Cd)
errd = np.array([(1/tdelay(R, c, td, Vcc))/f for c, f in zip(Cd, f0d)]) - 1
plt.figure()
plt.semilogx(f0d, errd*100, color=BLUE, linewidth=2)
plt.semilogx(f0d, -3.25*td*f0d*100, color=GRAY, linewidth=1)
plt.xlabel('ideal frequency (Hz)'); plt.ylabel('frequency error (%)'); plt.title('The delay costs a fixed time every cycle'); plt.legend(['simulation', '-3.25 t_d f (5)'])
plt.show()
```

![Figure 4](lesson.py_images/cell-014-1.png)

## Check

```python
assert abs(fa.std()/fa.mean()/predA - 1) < 0.06, 'tolerance (1), 5 %'
assert abs(fb.std()/fb.mean()/predB - 1) < 0.06, 'tolerance (1), 20 %'
assert np.max(np.abs(f555 - 1)) < 1e-12, 'the 555 does not feel the supply'
assert ffix.max() - ffix.min() > 0.2, 'fixed thresholds do'
assert abs(errb[0]) < 1e-3 and errb[-1] < -0.2, 'bias current (3)'
assert abs(T.std()/sigT - 1) < 0.03, 'jitter (4)'
assert abs(errd[-1]) < 1e-4 and -0.16 < errd[0] < -0.1, 'delay'
k = f0d < 5e4
assert np.max(np.abs(errd[k]/(-3.25*td*f0d[k]) - 1)) < 0.05, '(5)'
print('all checks passed')
```

```text
all checks passed
```

### Answer

With 1 % resistors and a 5 % capacitor the frequency is good to about 3 %; a 20 % electrolytic makes it about 12 %. The supply does not matter, as the thresholds follow it. A threshold input current matters only above some hundreds of kilohms. Threshold noise gives a jitter of a fraction of a percent. A delay of 100 ns costs about $3.25\,t_d f$ of the frequency: 13 % near 500 kHz.

## Limits

- Every non-ideal number here is invented for the lesson. The datasheet of the actual part gives the real ones, with their temperature and supply dependence.
- The effects are applied one at a time and are small enough to add; at the extremes of the plots they interact.
- Temperature coefficients, capacitor leakage and dielectric absorption are not modelled, and they dominate long timing in practice.
- Bipolar and CMOS versions of the timer typically differ by a lot in input current, supply current and top frequency: that is a choice made from the datasheet, not from these formulas.

## Exercises

1. Which tolerance dominates (1) for $R_1 = 1$ kΩ, $R_2 = 10$ kΩ with a 1 % resistor and a 5 % capacitor, and what is the worst-case (not statistical) frequency error?
2. For what $R$ is the frequency error from $I_b = 250$ nA already 5 % (use the plot's table)?
3. With $t_d = 100$ ns, what frequency has a 1 % error?

### Solutions

```python
print(f'1.  the capacitor; worst case +-{(w1*0.01 + w2*0.01 + 0.05)*100:.1f} %')
k = np.where(errb < -0.05)[0]
print(f'2.  about {Rr[k[0]]/1e3:.0f} kOhm')
print(f'3.  f = {0.01/(3.25*td)/1e3:.0f} kHz')
```

```text
1.  the capacitor; worst case +-6.0 %
2.  about 875 kOhm
3.  f = 31 kHz
```

## Summary

- Tolerances add in quadrature: $\sigma_f/f$ is set by the capacitor, the weakest part.
- Thresholds that are fractions of the supply make the frequency independent of it.
- An input current, noise and delay each set a limit: large resistors, jitter and the top frequency.

**Next:** [chapter 12.13](../13-a-clock-at-work/lesson.m.md).
