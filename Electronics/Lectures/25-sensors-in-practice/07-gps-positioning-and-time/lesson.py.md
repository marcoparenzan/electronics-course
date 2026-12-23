# 25.7 GPS: position and time from four ranges

**Question.** A receiver hears signals from satellites 20 000 km away, hears each at a level below the noise, and must tell where it is to a few metres and what time it is to some tens of nanoseconds, with a clock that costs a few cents. How does the receiver find its position from distances that are all wrong by the same unknown error of its own clock? Why are four satellites needed, and why does their arrangement in the sky matter more than their number?

**You need:** [chapter 18.3](../../18-sensors-measurement-and-tolerances/03-averaging-and-the-noise-floor/lesson.m.md) (noise) and [chapter 21.5](../../21-radio-frequency-and-phase-locked-loops/05-the-phase-locked-loop/lesson.m.md) (the phase-locked loop that tracks a signal). **You get:** the pseudorange with the clock bias, the Gauss–Newton solution of the four unknowns, the dilution of precision of a good and of a bad arrangement, the effect of the elevation, and the link budget of the signal under the noise with the gain of the spreading code.

## The circuit

There is no circuit to draw here: the unknown is a point and a clock bias, and the measurements are four times of flight. The receiver is the origin of a local frame (east, north, up), the satellites are points at a distance of 22 000 km at a chosen azimuth and elevation.

| Symbol | Meaning | Value |
|---|---|---|
| $\rho_i$ | pseudorange to the satellite $i$ | $\lVert\mathbf{s}_i - \mathbf{x}\rVert + b + e_i$ |
| $b$ | clock bias of the receiver, as a distance | 0.3 ms × $c$ = 89.9 km |
| $e_i$ | error of each range (atmosphere, orbit, noise) | 3, −4, 5, −2 m, i.e. 4 m rms (**chosen**) |
| $r$ | distance of the satellites (flat local frame) | 22 000 km |
| set A | well spread (azimuth, elevation) | (0°, 15°), (120°, 15°), (240°, 15°), (0°, 90°) |
| set B | clustered | (30°, 50°), (40°, 55°), (50°, 45°), (60°, 60°) |
| signal | received power | −130 dBm |
| code | chip rate, data rate | 1.023 Mchip/s, 50 bit/s |

The geometry is a flat local approximation (no curved Earth, no rotation) and the errors are chosen for the lesson.

## Equations

**Pseudorange.** The receiver's clock is wrong by $b/c$ for *all* the satellites, so each measured distance has the same extra term:

$$\rho_i = \lVert\mathbf{s}_i - \mathbf{x}\rVert + b + e_i \tag{1}$$

Four unknowns $(x, y, z, b)$ need four ranges.

**Gauss–Newton.** Linearise around an estimate: with $\mathbf{u}_i = (\mathbf{s}_i - \mathbf{x})/\lVert\mathbf{s}_i - \mathbf{x}\rVert$ the row of the matrix is $\mathbf{h}_i = (-\mathbf{u}_i,\ 1)$ and the update is the solution of $H^TH\,\delta = H^T(\rho - \hat\rho)$.

**Dilution of precision.** If the ranges have an error of standard deviation $\sigma$, the error of the solution is $\sigma\sqrt{\mathrm{tr}\,(H^TH)^{-1}}$: the matrix depends only on the directions of the satellites. $\mathrm{GDOP}$ is the root of the trace of the whole matrix, $\mathrm{PDOP}$ of the first three terms, $\mathrm{HDOP}$ of the horizontal ones, $\mathrm{VDOP}$ of the vertical one, $\mathrm{TDOP}$ of the time one.

**Signal.** The thermal noise in a bandwidth $B$ at 290 K is $-174 + 10\log_{10}B$ dBm; the despreading of a code of 1.023 Mchip/s on a data of 50 bit/s gives a gain of $10\log_{10}(1.023\cdot10^6/50)$.

## Compute

The solution for the two sets of satellites, the DOP, the effect of the elevation, and the budget of the signal.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
c, r = 299792458.0, 22000e3
bias = 0.3e-3*c
e = np.array([3.0, -4.0, 5.0, -2.0])
sat = lambda az, el: r*np.array([np.cos(np.radians(el))*np.sin(np.radians(az)), np.cos(np.radians(el))*np.cos(np.radians(az)), np.sin(np.radians(el))])
sets = [[(0, 15), (120, 15), (240, 15), (0, 90)], [(30, 50), (40, 55), (50, 45), (60, 60)]]
names = ['A (spread)', 'B (clustered)']
hists = []; pdops = []
for s in range(2):
    P = np.array([sat(*a) for a in sets[s]])
    rho = np.linalg.norm(P, axis=1) + bias + e
    x = np.zeros(4); hist = []
    for it in range(8):
        d = P - x[:3]; ri = np.linalg.norm(d, axis=1)
        H = np.hstack([-d/ri[:, None], np.ones((4, 1))]); res = rho - (ri + x[3])
        x = x + np.linalg.solve(H.T@H, H.T@res)
        hist.append(np.linalg.norm(x[:3]))
    Q = np.linalg.inv(H.T@H)
    print(f'set {names[s]}: position error {np.linalg.norm(x[:3]):.2f} m, clock bias {x[3]*1e-3:.1f} km (true {bias*1e-3:.1f} km), time error {(x[3] - bias)/c*1e9:.1f} ns')
    print(f'   GDOP {np.sqrt(np.trace(Q)):.2f}, PDOP {np.sqrt(Q[0,0] + Q[1,1] + Q[2,2]):.2f}, HDOP {np.sqrt(Q[0,0] + Q[1,1]):.2f}, VDOP {np.sqrt(Q[2,2]):.2f}, TDOP {np.sqrt(Q[3,3]):.2f}; sigma 4 m -> expected position error {4*np.sqrt(Q[0,0] + Q[1,1] + Q[2,2]):.1f} m')
    hists.append(hist); pdops.append(np.sqrt(Q[0,0] + Q[1,1] + Q[2,2]))
hA, hB = np.array(hists[0]), np.array(hists[1]); pdopA, pdopB = pdops
els = [5, 10, 15, 20, 30, 45, 60, 80]; pd = []
for el in els:
    P = np.array([sat(0, el), sat(120, el), sat(240, el), sat(0, 90)])
    H = np.hstack([-P/np.linalg.norm(P, axis=1)[:, None], np.ones((4, 1))])
    Q = np.linalg.inv(H.T@H); pd.append(np.sqrt(Q[0,0] + Q[1,1] + Q[2,2]))
    print(f'three satellites at {el:2d} deg and one at the zenith: PDOP {pd[-1]:.2f}')
B = 2.046e6; Pn = -174 + 10*np.log10(B); Gp = 10*np.log10(1.023e6/50)
print(f'noise in {B*1e-6:.3f} MHz: {Pn:.1f} dBm; signal -130 dBm is {Pn + 130:.1f} dB below it; after the despreading gain of {Gp:.1f} dB: {Gp - (Pn + 130):.1f} dB; one chip is {c/1.023e6:.0f} m; Doppler at 800 m/s: {1575.42e6*800/c*1e-3:.2f} kHz')
plt.figure()
plt.semilogy(np.arange(1, 9), hA + 1e-3, color=BLUE, linewidth=2)
plt.semilogy(np.arange(1, 9), hB + 1e-3, color=ORANGE, linewidth=2)
plt.xlabel('iteration'); plt.ylabel('distance of the estimate from the true position (m)'); plt.title('Gauss-Newton: the position converges in a few steps'); plt.legend(['set A', 'set B'])
plt.show()
plt.figure()
plt.plot(els, pd, color=BLUE, linewidth=2)
plt.xlabel('elevation of the three satellites (deg)'); plt.ylabel('PDOP'); plt.title('Dilution of precision against the elevation of three of the satellites')
plt.show()
```

![Figure 1](lesson.py_images/cell-003-1.png)

![Figure 2](lesson.py_images/cell-003-2.png)

```text
set A (spread): position error 7.22 m, clock bias 89.9 km (true 89.9 km), time error 8.3 ns
   GDOP 2.14, PDOP 1.96, HDOP 1.20, VDOP 1.56, TDOP 0.85; sigma 4 m -> expected position error 7.9 m
set B (clustered): position error 353.61 m, clock bias 90.3 km (true 89.9 km), time error 1162.4 ns
   GDOP 125.04, PDOP 89.07, HDOP 53.41, VDOP 71.28, TDOP 87.77; sigma 4 m -> expected position error 356.3 m
three satellites at  5 deg and one at the zenith: PDOP 1.72
three satellites at 10 deg and one at the zenith: PDOP 1.82
three satellites at 15 deg and one at the zenith: PDOP 1.96
three satellites at 20 deg and one at the zenith: PDOP 2.14
three satellites at 30 deg and one at the zenith: PDOP 2.67
three satellites at 45 deg and one at the zenith: PDOP 4.27
three satellites at 60 deg and one at the zenith: PDOP 8.92
three satellites at 80 deg and one at the zenith: PDOP 76.30
noise in 2.046 MHz: -110.9 dBm; signal -130 dBm is 19.1 dB below it; after the despreading gain of 43.1 dB: 24.0 dB; one chip is 293 m; Doppler at 800 m/s: 4.20 kHz
```

The solution of set A, spread in the sky, is within **7.2 m** of the true position (the ranges are wrong by 4 m rms; the expected error is 7.9 m) and finds the clock bias, 89.9 km or 0.3 ms, to **8 ns**. Its dilution of precision is GDOP 2.14, PDOP 1.96, HDOP 1.20, VDOP 1.56, TDOP 0.85: the vertical is worse than the horizontal because every satellite is above the horizon. The same four ranges, with set B (four satellites in the same quarter of the sky), give **354 m** of error and 1.16 µs of time error: PDOP **89**. For three satellites at the elevation $\theta$ plus one at the zenith the PDOP is 1.72 at 5°, 1.96 at 15°, 2.67 at 30°, 4.27 at 45°, 8.92 at 60° and 76 at 80°: the better arrangement has *low* satellites around and one overhead. The signal at −130 dBm is 19.1 dB below the noise of −110.9 dBm in the 2.046 MHz of the code, and the despreading (43.1 dB) brings it 24.0 dB above the noise of the data; one chip is 293 m long, and a satellite at 800 m/s makes 4.2 kHz of Doppler.

## Check

```python
assert abs(bias*1e-3 - 89.9) < 0.05 and abs(hA[-1] - 7.22) < 0.05, 'set A position'
assert abs(pdopA - 1.96) < 0.01 and abs(pdopB - 89.07) < 0.1 and pdopB > 30*pdopA, 'dilution of precision'
assert all(np.diff(pd) > 0) and abs(pd[-1] - 76.3) < 0.2, 'PDOP grows when the satellites rise towards the zenith'
assert abs(Pn + 110.9) < 0.05 and abs(Gp - 43.1) < 0.05 and abs(c/1.023e6 - 293) < 0.5, 'budget of the signal'
assert hA[-1] < 0.1*hB[-1] and hA[1] > hA[-1], 'good geometry, small error'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Each pseudorange is a distance plus the **same** unknown error of the receiver's clock, so the clock becomes a fourth unknown and four satellites are the least that can give a position and the time; with more satellites the solution is a least-squares fit. The accuracy is the error of the ranges multiplied by the dilution of precision, and that depends only on how the directions of the satellites are spread: with three low satellites around and one overhead the position is wrong by a couple of times the error of the ranges (7 m for 4 m), and with four satellites clustered in a quarter of the sky by almost ninety times (354 m). The same solution gives the time to a few nanoseconds, which is why a satellite receiver is also a source of time. The signal is under the noise, and the spreading code lifts it by 43 dB.

## Limits

- The geometry is flat and local: a real solution is in earth-centred coordinates with the satellite positions from the broadcast orbit, the rotation of the Earth during the flight of 70 ms and the relativistic corrections of the satellite clock.
- The errors are given numbers; in reality they come from the ionosphere, the troposphere, the multipath, the orbit and the clock of the satellite, and they are not independent; a single-frequency receiver removes the ionosphere only with a model.
- The convergence from a start at the centre of the frame is easy here because the satellites are far; a real receiver starts from its last position and the almanac.
- The budget of the signal is about the thermal noise at 290 K without the noise figure of the receiver (1 to 2 dB), the loss of the antenna cable and the interference; tracking the code and the carrier with loops is the content of chapter 21.5 applied to a signal that is weaker than the noise.
- Differential and augmented systems (a reference station, several constellations, carrier phase) reach centimetres; not treated.

## Exercises

1. What is the horizontal error expected for HDOP = 1.2 and ranges of 4 m rms?
2. What error in the clock of the receiver makes a range wrong by 30 m?
3. By how much does the thermal noise increase if the bandwidth of the front end is 10 MHz instead of 2.046 MHz?

### Solutions

1. $1.2\cdot4 = 4.8$ m rms.
2. $\delta t = 30/299\,792\,458 = 100$ ns.
3. $10\log_{10}(10/2.046) = 6.9$ dB.
