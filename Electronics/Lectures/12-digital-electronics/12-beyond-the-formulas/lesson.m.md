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

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vcc = 9;
function f = fmc(tR, tC, N, R1, R2, C)
  r1 = R1*(1 + tR*(2*rand(1, N) - 1));
  r2 = R2*(1 + tR*(2*rand(1, N) - 1));
  c = C*(1 + tC*(2*rand(1, N) - 1));
  f = 1./(log(2)*(r1 + 2*r2).*c);
end
```

### Tolerances

5000 oscillators with 1 % resistors and a 5 % capacitor, then with a 20 % electrolytic: the sorted frequencies are the cumulative distribution.

```matlab
rand('seed', 1);
N = 5000;  R1 = 1e3;  R2 = 10e3;  C = 10e-6;
f0 = 1/(log(2)*(R1 + 2*R2)*C);
fa = fmc(0.01, 0.05, N, R1, R2, C);
fb = fmc(0.01, 0.20, N, R1, R2, C);
w1 = R1/(R1 + 2*R2);  w2 = 2*R2/(R1 + 2*R2);
predA = sqrt((w1^2*0.01^2 + w2^2*0.01^2 + 0.05^2)/3);
predB = sqrt((w1^2*0.01^2 + w2^2*0.01^2 + 0.20^2)/3);
printf('5%% capacitor:  sigma/f = %.2f %% (formula %.2f %%)\n', std(fa)/mean(fa)*100, predA*100)
printf('20%% capacitor: sigma/f = %.2f %% (formula %.2f %%)\n', std(fb)/mean(fb)*100, predB*100)
sa = sort(fa);  sb = sort(fb);  p = (1:N)/N*100;
figure
plot(sa/f0, p, 'Color', blue, 'LineWidth', 2); hold on
plot(sb/f0, p, 'Color', orange, 'LineWidth', 2)
xlabel('f / nominal'); ylabel('oscillators below (%)'); title('Spread of the frequency'); legend('5 % capacitor', '20 % capacitor')
```

```text
5% capacitor:  sigma/f = 2.98 % (formula 2.94 %)
20% capacitor: sigma/f = 11.76 % (formula 11.56 %)
```

![Figure 1](lesson.m_images/cell-006-1.png)

### The supply

The same $R_1 = R_2$ oscillator with the 555 thresholds and with fixed thresholds of 2 V and 4 V (an invented comparison), for $V_{CC}$ between 6 V and 15 V, as the frequency relative to its value at 9 V.

```matlab
V = linspace(6, 15, 91);
tauH = 2;  tauL = 1;
T555 = tauH*log(2) + tauL*log(2) + 0*V;
Tfix = tauH*log((V - 2)./(V - 4)) + tauL*log(4/2);
Tfix9 = tauH*log((9 - 2)/(9 - 4)) + tauL*log(4/2);
f555 = (1./T555)/(1/(tauH*log(2) + tauL*log(2)));
ffix = (1./Tfix)*Tfix9;
figure
plot(V, f555, 'Color', blue, 'LineWidth', 2); hold on
plot(V, ffix, 'Color', orange, 'LineWidth', 2)
xlabel('V_{CC} (V)'); ylabel('f relative to 9 V'); title('Thresholds that follow the supply keep the frequency'); legend('555 thresholds', 'fixed thresholds')
```

![Figure 2](lesson.m_images/cell-008-1.png)

### The input current

$R_1 = R_2 = R$ from 1 kΩ to 3 MΩ with $I_b = 250$ nA, by (3), against the ideal frequency.

```matlab
Ib = 250e-9;  C = 1e-9;
Rr = logspace(3, log10(3e6), 40);
for j = 1:40
  Rj = Rr(j);  tH = (2*Rj)*C;  tL = Rj*C;
  V1 = Vcc - Ib*2*Rj;  V2 = -Ib*Rj;
  tHj = tH*log((V1 - Vcc/3)/(V1 - 2*Vcc/3));
  tLj = tL*log((2*Vcc/3 - V2)/(Vcc/3 - V2));
  errb(j) = (1/(tHj + tLj))/(1/(3*log(2)*Rj*C)) - 1;
end
figure
semilogx(Rr, errb*100, 'Color', blue, 'LineWidth', 2)
xlabel('R (ohm)'); ylabel('frequency error (%)'); title('A bias current matters only with large resistors')
```

![Figure 3](lesson.m_images/cell-010-1.png)

### Jitter

100 000 periods with independent noise of 5 mV on each threshold crossing, against (4), for $R_1 = R_2$.

```matlab
sig = 5e-3;  M = 100000;  RC = 1e-4;
tauH = 2*RC;  tauL = RC;
a = Vcc/3 + sig*randn(1, M + 1);  b = 2*Vcc/3 + sig*randn(1, M);
T = tauH*log((Vcc - a(1:M))./(Vcc - b)) + tauL*log(b./a(2:M+1));
a0 = Vcc/3;  b0 = 2*Vcc/3;
sigT = sig*sqrt((tauH/(Vcc - a0))^2 + (tauH/(Vcc - b0) + tauL/b0)^2 + (tauL/a0)^2);
printf('T = %.4f ms, jitter %.3f us rms (formula %.3f us), %.3f %% of the period\n', mean(T)*1e3, std(T)*1e6, sigT*1e6, std(T)/mean(T)*100)
```

```text
T = 0.2079 ms, jitter 0.479 us rms (formula 0.479 us), 0.230 % of the period
```

### Delay

$t_d = 100$ ns after each crossing. The function iterates the half cycles until the period is steady, with the exact exponentials (the overshoot changes the starting point of the next half cycle), for $R = 10$ kΩ and $C$ from 100 pF to 1 µF.

```matlab
td = 100e-9;  R = 10e3;
function T = tdelay(R, C, td, Vcc)
  tauH = 2*R*C;  tauL = R*C;  vl = Vcc/3;
  for it = 1:20
    tH = tauH*log((Vcc - vl)/(Vcc/3));
    vh = Vcc - (Vcc/3)*exp(-td/tauH);
    tL = tauL*log(vh/(Vcc/3));
    vl = (Vcc/3)*exp(-td/tauL);
  end
  T = tH + td + tL + td;
end
Cd = logspace(-10, -6, 25);
for j = 1:25
  f0d(j) = 1/(3*log(2)*R*Cd(j));
  errd(j) = (1/tdelay(R, Cd(j), td, Vcc))/f0d(j) - 1;
end
figure
semilogx(f0d, errd*100, 'Color', blue, 'LineWidth', 2); hold on
semilogx(f0d, -3.25*td*f0d*100, 'Color', gray, 'LineWidth', 1)
xlabel('ideal frequency (Hz)'); ylabel('frequency error (%)'); title('The delay costs a fixed time every cycle'); legend('simulation', '-3.25 t_d f (5)')
```

![Figure 4](lesson.m_images/cell-014-1.png)

## Check

```matlab
assert(abs(std(fa)/mean(fa)/predA - 1) < 0.06, 'tolerance (1), 5 %')
assert(abs(std(fb)/mean(fb)/predB - 1) < 0.06, 'tolerance (1), 20 %')
assert(max(abs(f555 - 1)) < 1e-12, 'the 555 does not feel the supply')
assert(max(ffix) - min(ffix) > 0.2, 'fixed thresholds do')
assert(abs(errb(1)) < 1e-3 && errb(end) < -0.2, 'bias current (3)')
assert(abs(std(T)/sigT - 1) < 0.03, 'jitter (4)')
assert(abs(errd(end)) < 1e-4 && errd(1) < -0.1 && errd(1) > -0.16, 'delay')
k = f0d < 5e4;
assert(max(abs(errd(k)./(-3.25*td*f0d(k)) - 1)) < 0.05, '(5)')
disp('all checks passed')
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

```matlab
printf('1.  the capacitor; worst case +-%.1f %%\n', (w1*0.01 + w2*0.01 + 0.05)*100)
k = find(errb < -0.05);
printf('2.  about %.0f kOhm\n', Rr(k(1))/1e3)
printf('3.  f = %.0f kHz\n', 0.01/(3.25*td)/1e3)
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
