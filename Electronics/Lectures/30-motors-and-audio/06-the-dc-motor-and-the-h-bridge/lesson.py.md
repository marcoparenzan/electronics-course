# 30.6 The brushed DC motor and the H-bridge

**Question.** A small DC motor is rated 12 V: how fast does it turn with a load, how much current does it draw when it starts or stalls, where is it most efficient, and how does an H-bridge with PWM set its speed and its direction, brake it and waste power in its switches?

**You need:** [lesson 20.4](../../20-machines-and-magnetics/04-the-brushless-dc-motor/lesson.m.md) (torque and back-EMF) and [lesson 15.3](../../15-power-electronics/03-the-buck-converter/lesson.m.md) (PWM and the average voltage). **You get:** the speed–torque line of a motor, the stall current, the point of maximum power and the point of maximum efficiency, the speed for each PWM duty, the braking current and the loss of the bridge.

## The circuit

A brushed DC motor modelled as a resistance $R$ in series with a back-EMF $k\omega$, driven by four MOSFETs in an H: closing the top-left and bottom-right switches turns it forward, the other diagonal reverses it, and the two bottom switches together short the winding (brake).

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | supply | 12 V |
| $R$ | winding resistance | 2 Ω |
| $k$ | torque and back-EMF constant | 0.02 N·m/A = V·s/rad |
| $I_0$ | no-load current (friction) | 0.2 A |
| $R_{on}$ | resistance of one MOSFET | 50 mΩ |
| $D$ | PWM duty | 0 … 1 |

The values are **chosen for the lesson**, typical of a small motor of a toy or a robot.

## Equations

The winding obeys $V = RI + k\omega$ and the shaft gives $T = k(I - I_0)$ to the load. Eliminating the current:

$$\omega = \frac{V - R\,(I_0 + T/k)}{k} \tag{1}$$

a straight line from the no-load speed $\omega_0 \approx V/k$ to the stall torque $T_s = k(V/R - I_0)$, with the **stall current** $V/R$ (the current at start).

The mechanical power $P = T\omega$ is largest at half the stall torque; the efficiency $\eta = T\omega/(VI)$ is largest at a much lighter load:

$$I_{\eta,max} = \sqrt{I_0\,V/R} \tag{2}$$

**PWM.** With the bridge switching faster than the electrical time constant $L/R$, the motor sees the average $DV$, so $\omega \approx (DV - RI)/k$.

**Brake.** Shorting the winding makes $I = -k\omega/R$, a torque that opposes the motion and is proportional to the speed.

**Bridge loss.** Two switches carry the current: $P = 2R_{on}I^2$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

V = 12; R = 2; k = 0.02; I0 = 0.2; Ron = 0.05
w0 = (V - R*I0)/k; Ts = k*(V/R - I0)
print(f'no-load speed {w0:.0f} rad/s = {w0*60/(2*np.pi):.0f} rpm, stall torque {Ts:.3f} N m, stall current {V/R:.1f} A')
print()
print('torque (mN m)  current (A)  speed (rpm)  power out (W)  efficiency (%)')
for T in (0, 0.01, 0.02, 0.04, 0.058, 0.08, 0.10):
    I = I0 + T/k; w = (V - R*I)/k
    print(f'{T*1e3:<13.0f}  {I:<11.2f}  {w*60/(2*np.pi):<11.0f}  {T*w:<13.2f}  {100*T*w/(V*I):.1f}')
Ie = np.sqrt(I0*V/R); Te = k*(Ie - I0); we = (V - R*Ie)/k
print(f'maximum efficiency at I = {Ie:.2f} A, T = {Te*1e3:.1f} mN m: {100*Te*we/(V*Ie):.1f} %')
print(f'maximum power at T = Ts/2 = {Ts/2*1e3:.1f} mN m: {Ts/2*(V - R*(I0 + Ts/2/k))/k:.2f} W')
print()
print('duty   speed at 20 mN m (rpm)')
for D in (0.25, 0.5, 0.75, 1):
    I = I0 + 0.02/k
    print(f'{D:<5.2f}  {max(0, (D*V - R*I)/k)*60/(2*np.pi):.0f}')
wb = 3000*2*np.pi/60
print(f'brake from 3000 rpm: current {-k*wb/R:.2f} A, torque {-k*k*wb/R*1e3:.1f} mN m')
print(f'bridge loss at 1.2 A: {2*Ron*1.2**2*1e3:.0f} mW; at stall (6 A): {2*Ron*36:.1f} W')
T = np.linspace(0, Ts, 200)
I = I0 + T/k; w = (V - R*I)/k
plt.figure()
plt.plot(T*1e3, w*60/(2*np.pi)/100, color=(0.165, 0.471, 0.839), lw=2)
plt.plot(T*1e3, 100*T*w/(V*I), color=(0.922, 0.408, 0.204), lw=2)
plt.plot(T*1e3, 10*T*w, color=(0.55, 0.55, 0.55), lw=2)
plt.xlabel('torque (mN m)'); plt.ylabel('speed (100 rpm), efficiency (%), power (0.1 W)')
plt.title('DC motor: speed (blue), efficiency (orange), power (gray)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
no-load speed 580 rad/s = 5539 rpm, stall torque 0.116 N m, stall current 6.0 A

torque (mN m)  current (A)  speed (rpm)  power out (W)  efficiency (%)
0              0.20         5539         0.00           0.0
10             0.70         5061         5.30           63.1
20             1.20         4584         9.60           66.7
40             2.20         3629         15.20          57.6
58             3.10         2769         16.82          45.2
80             4.20         1719         14.40          28.6
100            5.20         764          8.00           12.8
maximum efficiency at I = 1.10 A, T = 17.9 mN m: 66.8 %
maximum power at T = Ts/2 = 58.0 mN m: 16.82 W

duty   speed at 20 mN m (rpm)
0.25   286
0.50   1719
0.75   3151
1.00   4584
brake from 3000 rpm: current -3.14 A, torque -62.8 mN m
bridge loss at 1.2 A: 144 mW; at stall (6 A): 3.6 W
```

The motor turns at **5 539 rpm** with no load and stalls at 0.116 N·m, drawing **6.0 A** (also the current of every start). At 20 mN·m it turns at 4 584 rpm, draws 1.20 A and gives 9.60 W at 66.7 %; the efficiency peaks at **66.8 %** at 1.10 A (17.9 mN·m), while the mechanical power peaks at half the stall torque (58.0 mN·m, **16.82 W**) where the efficiency has fallen to 45.2 %. At 20 mN·m a PWM duty of 25 % gives 286 rpm, 50 % 1 719 rpm and 75 % 3 151 rpm. Shorting the winding at 3 000 rpm makes −3.14 A and a braking torque of 62.8 mN·m. The bridge wastes 144 mW at 1.2 A and 3.6 W at stall.

## Check

```python
assert abs(w0*60/(2*np.pi) - 5539) < 1 and abs(Ts - 0.116) < 1e-9 and V/R == 6, 'line ends'
assert abs(Ie - 1.0954) < 1e-3 and abs(100*Te*we/(V*Ie) - 66.8) < 0.05, 'maximum efficiency'
assert abs(Ts/2*(V - R*(I0 + Ts/2/k))/k - 16.82) < 0.005, 'maximum power'
assert abs((0.5*V - R*1.2)/k*60/(2*np.pi) - 1719) < 1, 'PWM'
assert abs(k*wb/R - 3.14) < 0.005, 'brake'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A brushed DC motor is a resistor and a generator in series: the faster it turns, the more back-EMF it makes and the less current it draws, so the speed falls on a straight line as the torque grows. The current at start is the stall current, five times the working current here, and the supply, the bridge and the fuse must survive it. Run it near the light-load end (around a fifth of the stall torque) for the best efficiency, not at half torque where it gives the most power but heats the most. The H-bridge makes direction (which diagonal), speed (PWM duty, the average voltage) and braking (short the winding, the motor becomes a generator into its own resistance) from four switches; it must never close the two switches of one side together (shoot-through), which is why drivers insert a dead time.

## Limits

- The inductance of the winding is ignored: it smooths the current at the PWM frequency and sets how fast the current rises; at low PWM frequency the current ripples and the motor hums.
- The friction is a constant current $I_0$; real friction grows with the speed (viscous) and the brushes add a voltage drop.
- Only steady states are computed: the acceleration depends on the inertia of the motor and the load.
- The PWM duty below about 20 % does not move the motor at this load (the voltage does not overcome $RI$); the speed regulation needs feedback (an encoder and a loop, part 13).
- The regenerative braking into the supply (the current returns through the diodes and pumps the supply voltage up) is not modelled.

## Exercises

1. What is the speed at 40 mN·m with a supply of 9 V?
2. What duty gives 2 000 rpm at 20 mN·m?
3. What resistance in series limits the starting current to 2 A, and what does it cost at 1.2 A?

### Solutions

1. $\omega = (9 - 2\cdot2.2)/0.02 = 230$ rad/s, 2 196 rpm.
2. $\omega = 209.4$ rad/s, so $DV = 0.02\cdot209.4 + 2\cdot1.2 = 6.59$ V, $D = 0.55$.
3. $12/2 - 2 = 4\ \Omega$; at 1.2 A it drops 4.8 V and dissipates 5.8 W: a soft start by PWM is much better.
