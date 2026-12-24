# 20.7 The induction motor: slip and torque

**Question.** The three-phase induction motor drives pumps, fans and machine tools all over the world, with no brushes and no magnets. Its rotor turns a little slower than the rotating field, and that difference, the slip, is what makes the torque. At what speed does a 4-pole motor on 50 Hz run, what torque and current does it give at start, at its maximum and at its rated point, and where does the power go?

**You need:** [lesson 15.14](../../15-power-electronics/14-three-phase-systems/lesson.m.md) (three-phase systems) and [lesson 20.4](../04-the-brushless-dc-motor/lesson.m.md) (the brushless motor and its rotating field). **You get:** the synchronous speed, the torque-speed curve from the equivalent circuit, the starting, maximum and rated torques, the currents and power factor, and the split of the power between the rotor copper and the shaft.

## The circuit

Three stator windings fed from a 400 V three-phase supply (230 V per phase, star) make a field that turns at the synchronous speed. The rotor bars, shorted at their ends (a "squirrel cage"), see that field slip past them at a fraction $s$ of its speed, carry induced currents and are pulled along. Per phase the motor is a stator resistance $R_1$, a leakage reactance $X$ (stator plus rotor), and a rotor resistance that appears as $R_2/s$; a magnetising reactance $X_m$ across the terminals carries the current that makes the field.

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | phase voltage | 230 V, 50 Hz |
| $p$ | poles | 4 |
| $R_1$, $R_2$ | stator and rotor resistance per phase | 1.5 Ω, 1.2 Ω |
| $X$ | leakage reactance per phase | 5 Ω |
| $X_m$ | magnetising reactance | 100 Ω |
| $s$ | rated slip | 4 % |

The values are **chosen for the lesson**, in the range of a motor of a few kilowatts.

## Equations

The field turns at

$$n_s = \frac{120 f}{p}\ \text{rpm}, \qquad \omega_s = \frac{2\pi f}{p/2} \tag{1}$$

and the rotor at $n = n_s(1-s)$. The power crossing the air gap is $P_{ag} = 3 I_2^2 R_2/s$; of this, $sP_{ag}$ heats the rotor bars and $(1-s)P_{ag}$ becomes mechanical power. The torque is $P_{ag}/\omega_s$:

$$T(s) = \frac{3V^2\,R_2/s}{\omega_s\left[(R_1 + R_2/s)^2 + X^2\right]} \tag{2}$$

It is largest at

$$s_{max} = \frac{R_2}{\sqrt{R_1^2 + X^2}}, \qquad T_{max} = \frac{3V^2}{2\omega_s\left(R_1 + \sqrt{R_1^2 + X^2}\right)} \tag{3}$$

The line current is the rotor branch plus the magnetising current, $I = V/(R_1 + R_2/s + jX) + V/(jX_m)$, and the power factor is the cosine of its angle.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

V = 230; f = 50; p = 4; R1 = 1.5; R2 = 1.2; X = 5; Xm = 100
ns = 120*f/p; ws = 2*np.pi*f/(p/2)
print(f'synchronous speed {ns:.0f} rpm, {ws:.2f} rad/s')
T = lambda s: 3*V**2*(R2/s)/(ws*((R1 + R2/s)**2 + X**2))
smax = R2/np.sqrt(R1**2 + X**2); Tmax = 3*V**2/(2*ws*(R1 + np.sqrt(R1**2 + X**2)))
print('point     slip    speed (rpm)  torque (Nm)  current (A)  power factor  shaft (kW)')
for name, s in (('start', 1), ('maximum', smax), ('rated', 0.04)):
    I = V/(R1 + R2/s + 1j*X) + V/(1j*Xm)
    Pm = T(s)*ws*(1 - s)
    print(f'{name:<8s}  {s:<6.3f}  {ns*(1 - s):<11.0f}  {T(s):<11.1f}  {abs(I):<11.2f}  {np.cos(np.angle(I)):<12.3f}  {Pm/1e3:.2f}')
s = 0.04; I2 = V/abs(R1 + R2/s + 1j*X); Pag = 3*I2**2*R2/s
Pin = 3*np.real(V*np.conj(V/(R1 + R2/s + 1j*X) + V/(1j*Xm)))
print(f'rated: input {Pin:.0f} W, stator copper {3*I2**2*R1:.0f} W, rotor copper {s*Pag:.0f} W, shaft {(1 - s)*Pag:.0f} W, efficiency {100*(1 - s)*Pag/Pin:.1f} %')
sv = np.linspace(0.002, 1, 500)
plt.figure()
plt.plot(ns*(1 - sv), T(sv), color=(0.165, 0.471, 0.839), lw=2)
plt.plot(ns*(1 - 0.04), T(0.04), 'o', color=(0.922, 0.408, 0.204), lw=2)
plt.xlabel('speed (rpm)'); plt.ylabel('torque (N m)')
plt.title('Induction motor: torque against speed (blue), rated point (orange)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
synchronous speed 1500 rpm, 157.08 rad/s
point     slip    speed (rpm)  torque (Nm)  current (A)  power factor  shaft (kW)
start     1.000   0            37.5         42.51        0.452         0.00
maximum   0.230   1155         75.2         28.89        0.763         9.09
rated     0.040   1440         29.8         7.91         0.901         4.49
rated: input 4914 W, stator copper 234 W, rotor copper 187 W, shaft 4493 W, efficiency 91.4 %
```

A 4-pole motor on 50 Hz has a synchronous speed of **1500 rpm**; at its rated slip of 4 % it runs at **1440 rpm** and gives **29.8 N·m**, 4.49 kW at the shaft, from 7.91 A with a power factor of 0.90. At start it gives 37.5 N·m but draws **42.5 A**, more than five times the rated current, at a power factor of 0.45. The torque is largest, **75.2 N·m**, at a slip of 0.23 (1155 rpm), two and a half times the rated torque. At the rated point the 4914 W taken from the line become 234 W in the stator copper, 187 W in the rotor bars (exactly $s$ times the air-gap power) and 4493 W at the shaft: an efficiency of 91.4 % before iron and friction losses.

## Check

```python
import numpy as np
V = 230; R1 = 1.5; R2 = 1.2; X = 5; ws = 2*np.pi*50/2
T = lambda s: 3*V**2*(R2/s)/(ws*((R1 + R2/s)**2 + X**2))
assert abs(120*50/4 - 1500) < 1e-12 and abs(T(0.04) - 29.8) < 0.05, 'speed and rated torque'
assert abs(R2/np.sqrt(R1**2 + X**2) - 0.230) < 0.001 and abs(T(R2/np.sqrt(R1**2 + X**2)) - 75.2) < 0.05, 'maximum torque'
I = V/(R1 + R2 + 1j*X) + V/(1j*100)
assert abs(abs(I) - 42.51) < 0.01, 'starting current'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The rotor of an induction motor must turn slower than the field, otherwise nothing would be induced in it: at no load the slip is tiny, and it grows with the load until the torque balances. Near synchronous speed the torque is almost proportional to the slip, so the speed falls only a few percent from no load to full load: an induction motor is nearly a constant-speed machine, set by the supply frequency and the number of poles. Starting is its weak point: at standstill the rotor is a shorted transformer secondary, the current is five to seven times the rated value and the torque is modest. Star-delta starters, soft starters and above all inverters (variable frequency, lesson 15.15) exist for that reason. The rotor resistance is a design choice: higher resistance gives more starting torque but more slip and more rotor loss at the rated point, since the rotor copper loss is exactly $s$ times the air-gap power.

## Limits

- The magnetising branch is moved to the terminals (the "approximate" circuit); it changes the current and the power factor slightly, not the torque.
- Iron losses, friction and windage are ignored; real efficiency for this size is 85–90 %.
- The rotor resistance and leakage are constant; in deep-bar and double-cage rotors they change with the slip on purpose to raise the starting torque.
- The supply is ideal; a starting current of 42 A drops the voltage of a weak line, and the torque with it (as the square of the voltage).
- Saturation and harmonics are ignored.

## Exercises

1. What is the synchronous speed of a 6-pole motor on 50 Hz, and of a 2-pole motor on 60 Hz?
2. A star-delta starter applies $1/\sqrt3$ of the voltage at start: what starting torque is left?
3. With the rotor resistance doubled, what are the slip at maximum torque, the maximum torque and the starting torque?

### Solutions

1. 1000 rpm and 3600 rpm.
2. The torque goes as $V^2$: 37.5/3 = 12.5 N·m (and the line current also falls to a third).
3. $s_{max}$ = 0.46, the maximum stays 75.2 N·m (it does not depend on $R_2$), the starting torque rises to 60.3 N·m.
