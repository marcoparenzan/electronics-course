# 25.4 Strain gauges, accelerometers and piezoelectric sensors

**Question.** A metal foil stretched by one part in a thousand changes its resistance by two parts in a thousand: how is that turned into a few millivolts, how does the temperature get into the result and how is it cancelled? How does a mass on a spring give an acceleration and an angle of tilt, and why does a piezoelectric crystal that gives a lot of charge when it is hit give nothing when it is pressed steadily, unless a charge amplifier reads it?

**You need:** [chapter 18.2](../../18-sensors-measurement-and-tolerances/02-bridges-and-the-instrumentation-amplifier/lesson.m.md) (bridges, instrumentation amplifier) and [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md) (a pole as a corner frequency). **You get:** the strain-gauge bridge with one, two and four gauges and its non-linearity, the apparent strain of the temperature, the resolution of an accelerometer used as an inclinometer, and the step response of a piezoelectric sensor with a voltage input and with a charge amplifier.

## The circuit

A half bridge: two gauges of 350 Ω in series across the supply, one stretched and one compressed (a beam in bending); the output is taken between them and the middle of the other, fixed, half.

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | resistance of a gauge | 350 Ω |
| GF | gauge factor | 2.0 |
| $V_s$ | bridge supply | 5 V |
| $\varepsilon_T$ | apparent strain of the temperature | 30 µε/K (**chosen**) |
| $f_0$ | resonance of the accelerometer | 1 kHz |
| $\sigma_a$ | noise of the accelerometer | 1 mg |
| $d$ | piezoelectric charge constant | 2.3 pC/N |
| $C_p$, $C_{cable}$ | crystal and cable | 1 nF, 1 nF |
| $R_{in}$ | input resistance of the voltage mode | 10 MΩ |
| $C_f$, $R_f$ | charge amplifier | 1 nF, 1 GΩ |

The gauge factor of a metal foil is 2; the other values are **chosen for the lesson**.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 5 V',
    'wire 0,8 4,8',
    'resistor 4,8 4,5 R+dR 350',
    'resistor 4,5 4,3 R-dR 350',
    'wire 0,3 4,3',
    'ground 0,3',
], 'A half bridge of two gauges: one stretched, one compressed')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Gauge.** $\Delta R/R = \mathrm{GF}\,\varepsilon$. With $x = \mathrm{GF}\,\varepsilon$ the output of a bridge of supply $V_s$ is

$$V_{1/4} = V_s\,\frac{x}{4 + 2x}, \qquad V_{1/2} = V_s\,\frac{x}{2}, \qquad V_{full} = V_s\,x \tag{1}$$

for one gauge, two gauges in opposite arms (one in tension and one in compression), and four. Only the half and the full bridges are linear.

**Temperature.** The resistance of a gauge and the expansion of the part add an *apparent* strain $\varepsilon_T\,\Delta T$: it is the same in every gauge of the same bridge, so it cancels in a half or full bridge and remains in the quarter bridge.

**Accelerometer.** A mass on a spring moves by $x = a/\omega_0^2$. At rest on the earth it measures the component of gravity, $a = g\sin\theta$, and the tilt $\theta$ has a resolution

$$\delta\theta = \frac{\delta a}{g\cos\theta} \tag{2}$$

best for a horizontal axis, poor near the vertical.

**Piezoelectric sensor.** Charge $q = dF$. With a voltage input $R_{in}$ over the capacitance $C = C_p + C_{cable}$ the signal is a high-pass of corner $1/(2\pi R_{in}C)$; the charge amplifier gives $V = -q/C_f$ with a corner $1/(2\pi R_fC_f)$ that does not depend on the cable.

## Compute

The outputs of the bridges, the temperature, the tilt, and the step response of the piezoelectric sensor.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
R, GF, Vs = 350, 2, 5
for ue in (100, 500, 1000, 2000):
    x = GF*ue*1e-6
    v4 = Vs*x/(4 + 2*x); v4l = Vs*x/4; v2 = Vs*x/2; v1 = Vs*x
    print(f'strain {ue:4d} ue: dR = {R*x:.3f} ohm; quarter bridge {v4*1e3:.4f} mV (non-linearity {100*(v4l - v4)/v4:.3f} %), half {v2*1e3:.3f} mV, full {v1*1e3:.3f} mV')
eT, dT = 30e-6, 10; xt = GF*eT*dT
print(f'temperature +{dT} K: apparent strain {eT*dT*1e6:.0f} ue; quarter bridge error {Vs*xt/(4 + 2*xt)*1e3:.2f} mV; half or full bridge (same change in every gauge) {0:.2f} mV')
Vfs = 0.002*Vs; G = 4/Vfs; lsb = 5/2**16
print(f'load cell 2 mV/V at {Vs:.0f} V: full scale {Vfs*1e3:.1f} mV; gain {G:.0f} for 4 V; one 16-bit step is {1e6/2**16:.2f} ppm of the range = {lsb/G*1e6:.3f} uV at the input')
w0 = 2*np.pi*1000; g = 9.80665
print(f'accelerometer: 1 g moves the mass by {g/w0**2*1e6:.3f} um')
da = 1e-3
for th in (0, 30, 60, 80, 89):
    print(f'tilt {th:2d} deg: resolution {da/np.cos(np.radians(th))*180/np.pi:.3f} deg')
q1 = 2.3e-12*100; Cp, Cc, Rin, Cf, Rf = 1e-9, 1e-9, 10e6, 1e-9, 1e9
tv = Rin*(Cp + Cc); tc = Rf*Cf
print(f'100 N: charge {q1*1e12:.0f} pC; voltage mode {q1/(Cp + Cc)*1e3:.0f} mV (corner {1/(2*np.pi*tv):.1f} Hz, tau {tv*1e3:.0f} ms), with a cable of 10 nF {q1/(Cp + 10e-9)*1e3:.0f} mV; charge amplifier {q1/Cf*1e3:.0f} mV (corner {1/(2*np.pi*tc):.2f} Hz, tau {tc:.0f} s)')
print(f'after a steady force for 0.1 s: voltage mode {100*np.exp(-0.1/tv):.2f}% of the step, charge amplifier {100*np.exp(-0.1/tc):.1f} %')
tt = np.arange(0, 0.5001, 0.002)
plt.figure()
plt.plot(tt, np.exp(-tt/tv), color=ORANGE, linewidth=2)
plt.plot(tt, np.exp(-tt/tc), color=BLUE, linewidth=2)
plt.xlabel('time (s)'); plt.ylabel('relative output'); plt.title('A steady force on a piezoelectric sensor: voltage input and charge amplifier'); plt.legend(['voltage mode, 10 Mohm', 'charge amplifier, 1 Gohm'])
plt.show()
th = np.arange(0, 90)
plt.figure()
plt.semilogy(th, da/np.cos(np.radians(th))*180/np.pi, color=BLUE, linewidth=2)
plt.xlabel('tilt (deg)'); plt.ylabel('resolution (deg)'); plt.title('Accelerometer as an inclinometer: resolution against tilt')
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

![Figure 3](lesson.py_images/cell-004-2.png)

```text
strain  100 ue: dR = 0.070 ohm; quarter bridge 0.2500 mV (non-linearity 0.010 %), half 0.500 mV, full 1.000 mV
strain  500 ue: dR = 0.350 ohm; quarter bridge 1.2494 mV (non-linearity 0.050 %), half 2.500 mV, full 5.000 mV
strain 1000 ue: dR = 0.700 ohm; quarter bridge 2.4975 mV (non-linearity 0.100 %), half 5.000 mV, full 10.000 mV
strain 2000 ue: dR = 1.400 ohm; quarter bridge 4.9900 mV (non-linearity 0.200 %), half 10.000 mV, full 20.000 mV
temperature +10 K: apparent strain 300 ue; quarter bridge error 0.75 mV; half or full bridge (same change in every gauge) 0.00 mV
load cell 2 mV/V at 5 V: full scale 10.0 mV; gain 400 for 4 V; one 16-bit step is 15.26 ppm of the range = 0.191 uV at the input
accelerometer: 1 g moves the mass by 0.248 um
tilt  0 deg: resolution 0.057 deg
tilt 30 deg: resolution 0.066 deg
tilt 60 deg: resolution 0.115 deg
tilt 80 deg: resolution 0.330 deg
tilt 89 deg: resolution 3.283 deg
100 N: charge 230 pC; voltage mode 115 mV (corner 8.0 Hz, tau 20 ms), with a cable of 10 nF 21 mV; charge amplifier 230 mV (corner 0.16 Hz, tau 1 s)
after a steady force for 0.1 s: voltage mode 0.67% of the step, charge amplifier 90.5 %
```

A gauge of 350 Ω with GF = 2 changes by 0.70 Ω at 1000 µε. The quarter bridge gives **2.4975 mV** (0.100 % below the straight line), the half bridge 5.000 mV and the full bridge 10.000 mV; at 2000 µε the quarter-bridge non-linearity is 0.200 %. A temperature rise of 10 K gives an apparent strain of 300 µε, an error of **0.75 mV** in the quarter bridge (as large as 300 µε of load) and zero in the half or full bridge. A load cell of 2 mV/V gives 10.0 mV at full scale: a gain of 400 brings it to 4 V, and one step of a 16-bit converter is 0.191 µV at the input. For the accelerometer, 1 g moves the mass by 0.248 µm; with a noise of 1 mg the tilt resolution is **0.057° at the horizontal, 0.115° at 60°, 0.330° at 80° and 3.3° at 89°**. The piezoelectric crystal gives 230 pC for 100 N: 115 mV with a voltage input (corner 8.0 Hz, time constant 20 ms) and only 21 mV with a cable of 10 nF; the charge amplifier gives 230 mV with a corner of 0.16 Hz. After 0.1 s of a steady force the voltage mode keeps **0.67 %** of the step and the charge amplifier **90.5 %**.

## Check

```python
assert abs(Vs*GF*1000e-6/(4 + 2*GF*1000e-6)*1e3 - 2.4975) < 1e-4 and abs(Vs*GF*1000e-6/2*1e3 - 5) < 1e-9 and abs(Vs*GF*1000e-6*1e3 - 10) < 1e-9, 'bridges'
assert abs(Vs*xt/(4 + 2*xt)*1e3 - 0.75) < 0.01 and abs(G - 400) < 1e-9 and abs(lsb/G*1e6 - 0.191) < 0.001, 'temperature and load cell'
assert abs(g/w0**2*1e6 - 0.248) < 0.001 and abs(da/np.cos(np.radians(80))*180/np.pi - 0.330) < 0.001 and abs(da/np.cos(np.radians(89))*180/np.pi - 3.283) < 0.01, 'accelerometer'
assert abs(q1/(Cp + Cc)*1e3 - 115) < 1e-9 and abs(1/(2*np.pi*tv) - 7.96) < 0.01 and abs(100*np.exp(-0.1/tv) - 0.67) < 0.01 and abs(100*np.exp(-0.1/tc) - 90.5) < 0.1, 'piezoelectric sensor'
assert tc > 40*tv and abs(q1/Cf - 0.23) < 1e-9, 'charge amplifier is far slower to decay'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A strain gauge turns 1000 µε into 0.7 Ω, and a bridge turns that into millivolts: 2.5 mV with one gauge, 5 with two, 10 with four, per 5 V of supply; the quarter bridge is the cheapest and also the only one that is non-linear and sensitive to the temperature (300 µε of error for 10 K), which the half and full bridges cancel by design, because the same change meets in every arm. An accelerometer measures the component of gravity along its axis and resolves the angle well near the horizontal and badly near the vertical: 0.06° against 3.3°. A piezoelectric sensor gives a charge, not a voltage, for a force that *changes*: a voltage input with a megohm loses a steady force in 20 ms and depends on the cable, while the charge amplifier keeps it for seconds and is independent of the cable.

## Limits

- The gauge factor depends on the alloy and on the temperature, the bridge has an offset at zero load that must be trimmed, and the lead wires add in series with the gauge (chapter 25.2 for the same problem).
- A real gauge self-heats with the supply (a gauge of 350 Ω at 5 V dissipates a few milliwatts) and creeps under a long load; the apparent strain of the temperature is not a straight line.
- A MEMS accelerometer has a bias that drifts with the temperature, a cross-axis sensitivity, and a resonance above which it reads nothing; used as an inclinometer it is wrong during a movement (it reads the movement as well as the gravity).
- A piezoelectric element is not a dc sensor: its leakage resistance sets the lowest frequency, and the sensor is also pyroelectric (it responds to a change of temperature).
- The charge amplifier needs an input with a leakage far lower than 1 GΩ and a clean, guarded board.

## Exercises

1. What output does a half bridge of GF = 2.1 at 5 V give for 750 µε?
2. How much strain does the 0.75 mV error of the quarter bridge correspond to, at 5 V?
3. What angle resolution has an accelerometer of 4 mg noise at 45°?

### Solutions

1. $5\cdot2.1\cdot750\cdot10^{-6}/2 = 3.94$ mV.
2. $x \approx 4\cdot0.75\,\mathrm{mV}/5\,\mathrm{V} = 6\cdot10^{-4}$, so $\varepsilon = 300$ µε (GF = 2).
3. $0.004/\cos45^\circ = 5.66$ mg, so $0.324^\circ$.
