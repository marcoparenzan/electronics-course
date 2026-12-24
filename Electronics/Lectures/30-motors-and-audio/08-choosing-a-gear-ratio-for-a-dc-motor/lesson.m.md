# 30.8 Choosing a gear ratio for a DC motor

**Question.** A small 12 V DC motor spins at thousands of rpm with little torque; a winch must lift 2 kg slowly. A gearbox trades speed for torque, but which ratio? With too little reduction the motor nearly stalls and overheats; with too much the load crawls. Which ratio lifts fastest, which uses the battery best, and what current does the motor draw at each?

**You need:** [lesson 30.6](../06-the-dc-motor-and-the-h-bridge/lesson.m.md) (the DC motor) and [lesson 13.2](../../13-automatic-control/02-modelling-a-dc-motor/lesson.m.md) (the motor's constants). **You get:** the load torque and the power needed, the operating point for gear ratios from 5 to 200, the ratio for the fastest lift and for the best efficiency, and the speed, current and efficiency at each.

## The circuit

A permanent-magnet DC motor on 12 V drives a drum of 1 cm radius through a gearbox of ratio $N$ and efficiency 80 %; a cord on the drum lifts a 2 kg mass. The motor has a winding resistance $R$, a constant $k$ (volts per rad/s, or newton-metres per ampere) and a no-load current $I_0$ that pays for its own friction.

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply | 12 V |
| $R$ | winding resistance | 4 Ω |
| $k$ | motor constant | 0.0191 V·s/rad (N·m/A) |
| $I_0$ | no-load current | 0.1 A |
| $\eta_g$ | gearbox efficiency | 80 % |
| $m$, $r$ | mass, drum radius | 2 kg, 1 cm |

The values are **chosen for the lesson**: no-load speed about 6000 rpm, stall current 3 A.

## Equations

The load needs a torque at the drum and a power at the speed $v$:

$$T_L = m g r, \qquad P = m g v \tag{1}$$

Through the gearbox the motor must give $T_m = T_L/(N\eta_g)$ and turn $N$ times faster than the drum. Its current and speed follow from $T_m = k(I - I_0)$ and $V = IR + k\omega_m$:

$$I = \frac{T_L}{k N \eta_g} + I_0, \qquad \omega_m = \frac{V - IR}{k}, \qquad v = \frac{r\,\omega_m}{N} \tag{2}$$

The overall efficiency is the lifting power over the electrical power, $\eta = m g v/(V I)$. The lift is fastest when the motor works at half its stall torque, where it gives its maximum mechanical power; the efficiency is best at a lighter load, nearer the no-load speed.

## Compute

```matlab
V = 12; R = 4; k = 0.0191; I0 = 0.1; eg = 0.8; m = 2; g = 9.81; r = 0.01;
TL = m*g*r;
printf('load torque at the drum %.3f N m; no-load motor speed %.0f rpm, stall torque %.4f N m\n', TL, V/k*60/(2*pi), k*(V/R - I0))
Ns = 5:0.5:200; v = zeros(size(Ns)); I = v; eta = v;
for j = 1:numel(Ns)
  I(j) = TL/(k*Ns(j)*eg) + I0;
  wm = (V - I(j)*R)/k;
  v(j) = max(r*wm/Ns(j), 0); eta(j) = m*g*v(j)/(V*I(j));
end
[vmax, jv] = max(v); [emax, je] = max(eta);
printf('fastest lift: ratio %.1f, %.3f m/s, %.2f A, efficiency %.1f %%\n', Ns(jv), vmax, I(jv), 100*eta(jv))
printf('best efficiency: ratio %.1f, %.3f m/s, %.2f A, efficiency %.1f %%\n', Ns(je), v(je), I(je), 100*emax)
disp('ratio  speed (m/s)  current (A)  efficiency (%)')
for N = [5 10 20 50 100 200]
  j = find(Ns == N);
  printf('%-5d  %-11.3f  %-11.2f  %.1f\n', N, v(j), I(j), 100*eta(j))
end
figure
semilogx(Ns, 100*v/vmax, 'Color', [0.922 0.408 0.204], 'LineWidth', 2)
hold on
semilogx(Ns, 100*eta, 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
xlabel('gear ratio N'), ylabel('percent')
title('Winch: lift speed as % of its maximum (orange), overall efficiency % (blue)')
```

```text
load torque at the drum 0.196 N m; no-load motor speed 6000 rpm, stall torque 0.0554 N m
fastest lift: ratio 9.0, 0.343 m/s, 1.53 A, efficiency 36.7 %
best efficiency: ratio 28.5, 0.180 m/s, 0.55 A, efficiency 53.5 %
ratio  speed (m/s)  current (A)  efficiency (%)
5      0.139        2.67         8.5
10     0.338        1.38         40.0
20     0.236        0.74         52.1
50     0.111        0.36         50.7
100    0.058        0.23         41.6
200    0.030        0.16         29.6
```

![Figure 1](lesson.m_images/cell-002-1.png)

The mass needs 0.196 N·m at the drum. The motor turns at 6000 rpm with no load and stalls at 0.055 N·m, so it cannot lift the weight directly. The lift is **fastest with a ratio of about 9**: 0.343 m/s with 1.53 A and an overall efficiency of 36.7 %. The **best efficiency, 53.5 %**, comes at a ratio of 28.5, with 0.18 m/s and 0.55 A. Below the fastest ratio the motor is near stall: at 5:1 it draws 2.67 A to lift at 0.14 m/s with 8.5 % efficiency. Above the best-efficiency ratio it spins freely while the load crawls, and the friction of the motor and the gearbox takes a growing share: at 200:1, 0.03 m/s and 29.6 %.

## Check

```matlab
k = 0.0191; TL = 2*9.81*0.01; I = (12/4 + 0.1)/2;
N = TL/(k*0.8*(I - 0.1));
assert(abs(N - 8.86) < 0.01, 'fastest ratio from the maximum-power point')
v = 0.01*(12 - I*4)/k/N;
assert(abs(v - 0.343) < 0.001, 'fastest lift speed')
I28 = TL/(k*28.5*0.8) + 0.1; v28 = 0.01*(12 - I28*4)/k/28.5;
assert(abs(2*9.81*v28/(12*I28) - 0.535) < 0.001, 'best efficiency')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A gearbox makes a fast, weak motor fit a slow, heavy load, and the ratio decides where on its curve the motor works. The fastest lift comes when the motor runs at half its stall torque, its maximum-power point: here a ratio near 9. That point is also where half the electrical power is lost in the winding, so it is good for a short, hard job and bad for battery life or temperature. A higher ratio lets the motor run faster with less current, nearer its no-load speed, where its efficiency peaks; the best ratio for the battery is about three times the fastest one. Beyond that, the motor's own friction and the gearbox losses take over and both the speed and the efficiency fall. A designer picks the ratio from what matters (speed, current limit of the driver, temperature, battery), and a gearbox ratio a little above the fastest point is usually a safe compromise, since stall is where motors burn out.

## Limits

- The motor is linear (constant $k$, $R$ and friction current); its winding resistance rises as it warms, moving every point.
- The gearbox efficiency is a constant 80 %; real gearboxes lose more at light load and at high ratios with many stages, and a worm gear may not even run backwards.
- The load is a constant weight at a steady speed; starting, accelerating the mass and the stall torque needed to start are not considered.
- The supply is ideal; a battery's internal resistance adds to $R$.
- The ratio is a continuous number; real gearboxes come in a few ratios.

## Exercises

1. What torque does a 5 kg mass need at the same drum?
2. Show that the fastest ratio for 2 kg is about 8.9.
3. What are the fastest ratio and speed for 5 kg?

### Solutions

1. $5\cdot9.81\cdot0.01 = 0.49$ N·m.
2. Maximum power at $I = (V/R + I_0)/2 = 1.55$ A; $N = T_L/(k\eta_g(I - I_0)) = 0.196/(0.0191\cdot0.8\cdot1.45) = 8.86$.
3. $N$ = 22.1, at 0.137 m/s; the efficiency at that point is the same 36 %, because the motor works at the same point.
