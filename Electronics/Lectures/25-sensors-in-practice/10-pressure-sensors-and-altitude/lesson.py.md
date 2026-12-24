# 25.10 Pressure sensors and altitude

**Question.** A barometric sensor in a phone or a drone measures the air pressure with a tiny bridge of piezoresistors on a silicon membrane, and from it the altitude. How does the pressure fall with height, how many pascals is one metre or one floor of a building, what resolution must the sensor have, and why does the weather make the absolute altitude wrong by hundreds of metres?

**You need:** [lesson 18.2](../../18-sensors-measurement-and-tolerances/02-bridges-and-the-instrumentation-amplifier/lesson.m.md) (bridges) and [lesson 25.4](../04-strain-gauges-accelerometers-and-piezo/lesson.m.md) (strain gauges). **You get:** the pressure against altitude from the standard atmosphere, the altitude from a reading, the pressure change per metre at sea level and at 2000 m, the bridge output per metre, the bits needed for 0.1 m, and the altitude error of a 1 kPa weather change.

## The circuit

A silicon membrane, thinned to a few micrometres, bends under the difference between the outside air and a sealed vacuum below it; four piezoresistors on its edges form a full bridge. The bridge is excited from 3.3 V and its output is amplified and digitised.

| Symbol | Meaning | Value |
|---|---|---|
| $p_0$ | sea-level pressure | 101 325 Pa |
| $T_0$ | sea-level temperature | 288.15 K |
| $L$ | temperature lapse rate | 6.5 K/km |
| bridge | excitation, span | 3.3 V, 30 mV for 110 kPa |
| ADC | range covered | 30 kPa to 110 kPa |
| weather | a change in sea-level pressure | 1 kPa |
| floor | height | 3 m |

The values are **chosen for the lesson**.

## Equations

In the standard atmosphere the temperature falls linearly with height, and hydrostatic balance gives

$$p(h) = p_0\left(1 - \frac{L h}{T_0}\right)^{gM/(RL)}, \qquad \frac{gM}{RL} = 5.2559 \tag{1}$$

which inverts to the altitude from a reading:

$$h = \frac{T_0}{L}\left[1 - \left(\frac{p}{p_0}\right)^{1/5.2559}\right] \tag{2}$$

Near any height the pressure changes by $\mathrm{d}p/\mathrm{d}h = -\rho g$, about −12 Pa per metre at sea level. A resolution $\Delta h$ needs $\Delta p = |\mathrm{d}p/\mathrm{d}h|\,\Delta h$ and, over the range covered, $\log_2(\text{range}/\Delta p)$ bits.

**Weather.** The altitude formula assumes $p_0$ = 101 325 Pa; if the real sea-level pressure is $p_0'$, the reading is wrong by the altitude that corresponds to the difference.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

p0 = 101325; T0 = 288.15; L = 0.0065; ex = 5.2559
p = lambda h: p0*(1 - L*np.asarray(h, dtype=float)/T0)**ex
hp = lambda pp: T0/L*(1 - (pp/p0)**(1/ex))
print('altitude (m)  pressure (Pa)  per metre (Pa/m)')
for h in (0, 500, 1000, 2000, 5000, 8848):
    print(f'{h:<12g}  {p(h):<13.0f}  {p(h + 0.5) - p(h - 0.5):.2f}')
dp1 = p0 - p(1)
print(f'one floor (3 m) at sea level: {p0 - p(3):.1f} Pa')
s = 30e-3/110e3
print(f'bridge: {s*1e6:.3f} uV per Pa, {s*dp1*1e6:.2f} uV per metre at sea level')
bits = np.log2(80e3/(dp1*0.1))
print(f'0.1 m needs {dp1*0.1:.2f} Pa over 80 kPa: {bits:.1f} bits')
print(f'reading 79500 Pa: {hp(79500):.0f} m')
print(f'weather: sea level at 100325 Pa reads {hp(100325):.1f} m at the sea; at 2000 m the error is {hp(p(2000)*100325/p0) - 2000:.1f} m')
h = np.linspace(0, 9000, 300)
plt.figure()
plt.plot(h, p(h)/1e3, color=(0.165, 0.471, 0.839), lw=2)
plt.xlabel('altitude (m)'); plt.ylabel('pressure (kPa)')
plt.title('Standard atmosphere: pressure against altitude (blue)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
altitude (m)  pressure (Pa)  per metre (Pa/m)
0             101325         -12.01
500           95461          -11.45
1000          89875          -10.90
2000          79495          -9.87
5000          54020          -7.22
8848          31444          -4.66
one floor (3 m) at sea level: 36.0 Pa
bridge: 0.273 uV per Pa, 3.28 uV per metre at sea level
0.1 m needs 1.20 Pa over 80 kPa: 16.0 bits
reading 79500 Pa: 2000 m
weather: sea level at 100325 Pa reads 83.6 m at the sea; at 2000 m the error is 79.8 m
```

At sea level the pressure falls by **12.0 Pa per metre**: one 3 m floor is 36 Pa. At 2000 m it falls by 9.9 Pa/m and at the top of Everest by 4.7 Pa/m. The bridge gives only 0.273 µV per pascal, **3.3 µV per metre**, so the signal must be amplified a lot and digitised finely: 0.1 m needs 1.2 Pa, which over an 80 kPa range is **16 bits**. A reading of 79 500 Pa means 2000 m. But the formula assumes a sea-level pressure of 101 325 Pa: if the weather lowers it by 1 kPa, the sensor reads **84 m** at the beach and is 80 m off at 2000 m, and a weather swing of 3 kPa puts it 250 m off.

## Check

```python
import numpy as np
p = lambda h: 101325*(1 - 0.0065*h/288.15)**5.2559
assert abs(101325 - p(1) - 12.01) < 0.01 and abs(101325 - p(3) - 36.0) < 0.05, 'pressure per metre and per floor'
assert abs(288.15/0.0065*(1 - (79500/101325)**(1/5.2559)) - 2000) < 1, 'altitude from pressure'
assert abs(np.log2(80e3/1.201) - 16.0) < 0.05, 'bits for 0.1 m'
print('all checks passed')
```

```text
all checks passed
```

### Answer

The air gets thinner with height in a known way, so a pressure sensor is an altimeter: about 12 Pa per metre near sea level, a little less higher up. Measuring that requires a sensor that resolves about one part in 100 000 of the atmospheric pressure, microvolts from a piezoresistive bridge, hence the 20- and 24-bit converters inside barometric sensors and their careful temperature compensation. Relative altitude, over minutes, is excellent: a phone can tell which floor it is on, a drone can hold its height. Absolute altitude is not, because the sea-level pressure changes with the weather by a few kilopascals, hundreds of metres of apparent altitude. Aircraft altimeters are therefore set to the local sea-level pressure reported by the nearest airport, and phones combine the barometer with GPS.

## Limits

- The standard atmosphere has a fixed temperature profile; on a hot or cold day the real pressure gradient differs by several percent.
- The bridge is ideal; real sensors have offset, temperature drift and hysteresis, compensated by calibration coefficients stored in the chip.
- Wind, air conditioning and a closing door change the local pressure by several pascals, metres of apparent altitude.
- The ADC resolution is not the noise; averaging over time is needed to reach 0.1 m.
- Above 11 km the lapse rate changes and the formula does not apply.

## Exercises

1. What is the standard pressure at 1500 m?
2. How many bits does floor-by-floor resolution (3 m) need over 80 kPa?
3. What altitude does the sensor show at sea level when the sea-level pressure is 98 325 Pa?

### Solutions

1. 84 556 Pa.
2. $\log_2(80\,000/36) = 11.1$ bits, so 12.
3. 253 m.
