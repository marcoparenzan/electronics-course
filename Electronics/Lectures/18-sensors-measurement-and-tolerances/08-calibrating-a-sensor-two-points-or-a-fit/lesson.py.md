# 18.8 Calibrating a sensor: two points or a fit

**Question.** A temperature sensor gives raw ADC counts. It is placed in six reference baths from 0 °C to 100 °C and its readings are written down. Should the conversion from counts to degrees be the straight line through the two end points, the straight line that best fits all six, or a curve? How large is the error of each choice between the reference points?

**You need:** [lesson 18.1](../01-reading-a-thermistor/lesson.m.md) (reading a sensor) and [lesson 18.4](../04-tolerances-the-worst-case/lesson.m.md) (errors). **You get:** the two-point line, the least-squares line and the least-squares parabola from the same six readings, their errors at each reference point, the worst error of each, and the error curves between the points.

## The circuit

No new circuit: a sensor and its conditioning give an ADC reading $r$ that grows with the temperature but not quite in proportion. The readings at the six reference temperatures are:

| $T$ (°C) | 0 | 20 | 40 | 60 | 80 | 100 |
|---|---|---|---|---|---|---|
| $r$ (counts) | 401 | 1197 | 1974 | 2721 | 3449 | 4150 |

The readings are **chosen for the lesson**: they follow $r = 400 + 40.5\,T - 0.03\,T^2$ with a count or two of noise.

## Equations

**Two points.** Through $(r_1, T_1)$ and $(r_2, T_2)$:

$$T = T_1 + \frac{T_2 - T_1}{r_2 - r_1}(r - r_1) \tag{1}$$

It is exact at the two points and says nothing about the others.

**Least-squares line.** $T = m r + c$ with

$$m = \frac{\sum (r_i - \bar r)(T_i - \bar T)}{\sum (r_i - \bar r)^2}, \qquad c = \bar T - m \bar r \tag{2}$$

which minimises the sum of the squared errors over all the points.

**Least-squares parabola.** $T = p_2 r^2 + p_1 r + p_0$ solves the normal equations $(A^T A)\,p = A^T T$, with $A$ the matrix of rows $[r_i^2, r_i, 1]$.

The **residual** of each model is the model's temperature minus the reference temperature.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

T = np.array([0, 20, 40, 60, 80, 100.0]); r = np.array([401, 1197, 1974, 2721, 3449, 4150.0])
m2 = (T[5] - T[0])/(r[5] - r[0]); c2 = T[0] - m2*r[0]
mr = r.mean(); mT = T.mean()
m = np.sum((r - mr)*(T - mT))/np.sum((r - mr)**2); c = mT - m*mr
A = np.column_stack([r**2, r, np.ones(6)])
p = np.linalg.solve(A.T @ A, A.T @ T)
print(f'two points:   T = {m2:.6f} r {c2:+.3f}')
print(f'line fit:     T = {m:.6f} r {c:+.3f}')
print(f'parabola fit: T = {p[0]:.4e} r^2 {p[1]:+.6f} r {p[2]:+.3f}')
e2 = m2*r + c2 - T; el = m*r + c - T; eq = p[0]*r**2 + p[1]*r + p[2] - T
print('T (C)  two points (K)  line fit (K)  parabola (K)')
for i in range(6):
    print(f'{T[i]:<5g}  {e2[i]:<14.3f}  {el[i]:<12.3f}  {eq[i]:.3f}')
rr = np.linspace(401, 4150, 500)
Tt = (40.5 - np.sqrt(40.5**2 - 4*0.03*(rr - 400)))/(2*0.03)
E2 = m2*rr + c2 - Tt; EL = m*rr + c - Tt; EQ = p[0]*rr**2 + p[1]*rr + p[2] - Tt
print(f'worst error over the range: two points {np.max(np.abs(E2)):.2f} K, line fit {np.max(np.abs(EL)):.2f} K, parabola {np.max(np.abs(EQ)):.2f} K')
plt.figure()
plt.plot(Tt, E2, color=(0.55, 0.55, 0.55), lw=2)
plt.plot(Tt, EL, color=(0.922, 0.408, 0.204), lw=2)
plt.plot(Tt, EQ, color=(0.165, 0.471, 0.839), lw=2)
plt.xlabel('true temperature (C)'); plt.ylabel('error (K)')
plt.title('Calibration error: two points (gray), line fit (orange), parabola (blue)')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
two points:   T = 0.026674 r -10.696
line fit:     T = 0.026654 r -11.713
parabola fit: T = 5.6767e-07 r^2 +0.024069 r -9.703
T (C)  two points (K)  line fit (K)  parabola (K)
0      0.000           -1.025        0.040
20     1.232           0.192         -0.079
40     1.958           0.902         0.022
60     1.883           0.813         -0.008
80     1.302           0.217         0.064
100    0.000           -1.098        -0.040
worst error over the range: two points 1.99 K, line fit 1.10 K, parabola 0.05 K
```

The line through the two end points is $T = 0.026674\,r - 10.696$; it is exact at 0 °C and 100 °C and wrong by up to **1.96 K** at the middle points (1.99 K worst over the range). The least-squares line $T = 0.026654\,r - 11.713$ spreads the error: −1.03 K at 0 °C, +0.90 K at 40 °C, −1.10 K at 100 °C, **1.10 K** worst. The least-squares parabola follows the curvature and leaves only the noise of the readings: residuals within ±0.08 K and **0.05 K** worst between the points.

## Check

```python
import numpy as np
T = np.array([0, 20, 40, 60, 80, 100.0]); r = np.array([401, 1197, 1974, 2721, 3449, 4150.0])
m2 = 100/(4150 - 401)
assert abs(m2 - 0.026674) < 1e-6 and abs(m2*1974 - m2*401 - 40 - 1.958) < 0.001, 'two-point line'
mr = r.mean(); mT = T.mean(); m = np.sum((r - mr)*(T - mT))/np.sum((r - mr)**2); c = mT - m*mr
assert abs(np.sum(m*r + c - T)) < 1e-9 and abs(m*4150 + c - 100 + 1.098) < 0.001, 'line fit'
A = np.column_stack([r**2, r, np.ones(6)]); p = np.linalg.solve(A.T @ A, A.T @ T)
assert np.max(np.abs(A @ p - T)) < 0.08, 'parabola fit'
print('all checks passed')
```

```text
all checks passed
```

### Answer

Two points are the quickest calibration and the only one possible when there are only two references (ice and boiling water); they are exact at the ends and carry all the curvature into the middle, here 2 K. A least-squares line over all the points halves the worst error by spreading it, but it is no longer exact anywhere. When the sensor is visibly curved, a model with the right shape (here a parabola, three coefficients) brings the error down to the noise of the readings, 0.05 K. The rule is to choose the model from the physics of the sensor, not to raise the degree until the residuals vanish: a polynomial of degree five passes through all six points, noise included, and wanders between them. Six points and three coefficients leave three degrees of freedom to see whether the model fits.

## Limits

- The readings are assumed to have no error in the reference temperature; a reference bath has its own uncertainty, which adds to the residuals.
- The noise is one or two counts; with more noise the parabola's advantage shrinks and more points are needed.
- The calibration holds only at the conditions in which it was made; drift and ageing need a new one.
- Fitting temperature as a function of counts (as here) and counts as a function of temperature give slightly different coefficients; the first is the one used in firmware.
- Extrapolating outside 0–100 °C is not covered by any of the three models.

## Exercises

1. With the two points taken at 20 °C and 80 °C instead, what is the error at 0 °C and at 100 °C?
2. What temperature does the parabola give for a reading of 2350 counts (50 °C by the model of the readings)?
3. Why not use a polynomial of degree five, which goes through all six points?

### Solutions

1. Slope $60/2252 = 0.026643$ K/count: at 401 counts it gives −1.21 °C and at 4150 counts 98.68 °C, errors of −1.21 K and −1.32 K.
2. $5.6767\cdot10^{-7}\cdot2350^2 + 0.024069\cdot2350 - 9.703 = 49.99$ °C.
3. It would fit the noise of each reading exactly and oscillate between them; with as many coefficients as points nothing is left to check the model.
