# 4.8 Second-order systems

**Question.** An RLC filter overshoots by 30% on a step. How high is its resonance peak, and where are its poles?

**You need:** [chapter 4.7](../07-bode-plots-putting-the-pieces-together/lesson.m.md) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md). **You get:** one number, $\zeta$, seen three ways: poles, step response, frequency response.

## The circuit

| Symbol | Meaning |
|---|---|
| $\omega_0$ | natural frequency |
| $\zeta$ | damping ratio, $1/(2Q)$ |

```matlab
schematic({
  'acsource 0,3 0,0 @left V_{in}'
  'resistor 0,3 2,3 R'
  'inductor 2,3 4,3 L'
  'capacitor 4,3 4,0 C'
  'wire 4,0 0,0'
  'voltage 5.5,2.6 5.5,0.4 v_{out}'
}, 'The standard second-order low-pass')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

$$H(s) = \frac{\omega_0^2}{s^2 + 2\zeta\omega_0 s + \omega_0^2} \tag{1}$$

### Poles

$$p = \omega_0\left(-\zeta \pm j\sqrt{1 - \zeta^2}\right) \tag{2}$$

They lie on a circle of radius $\omega_0$; $\cos\theta = \zeta$, with $\theta$ the angle from the negative real axis.

### Step

$$M_p = e^{-\pi\zeta/\sqrt{1-\zeta^2}} \tag{3}$$

(the overshoot, chapter 2.5), reached at $t_p = \pi/(\omega_0\sqrt{1-\zeta^2})$.

### Frequency

With $u = \omega/\omega_0$, $\lvert H\rvert^2 = 1/[(1-u^2)^2 + 4\zeta^2u^2]$. The bottom is smallest at $u^2 = 1 - 2\zeta^2$, which exists for $\zeta < 0.707$:

$$\lvert H\rvert_{peak} = \frac{1}{2\zeta\sqrt{1-\zeta^2}}, \qquad \omega_{peak} = \omega_0\sqrt{1 - 2\zeta^2} \tag{4}$$

At $\omega_0$ itself $\lvert H\rvert = 1/(2\zeta) = Q$. For $\zeta \ge 0.707$ there is no peak: $0.707$ is the **flattest** response.

## Compute

Invert (3) from $M_p = 0.3$.

```matlab
Mp = 0.3;
zeta = -log(Mp)/sqrt(pi^2 + log(Mp)^2)
peak = 1/(2*zeta*sqrt(1 - zeta^2))
peak_dB = 20*log10(peak)
w0 = 1;
p = roots([1 2*zeta*w0 w0^2])
```

```text
zeta = 0.3579
peak = 1.4963
peak_dB = 3.5003
p =

   -0.3579 + 0.9338i
   -0.3579 - 0.9338i
```

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
zs = [0.1 0.358 0.707 1.5];
colors = {orange, blue, [0 0 0], [0.55 0.55 0.55]};
t = linspace(0, 25, 1001);  u = logspace(-1, 1, 401);
figure('Position', [0 0 620 700])
subplot(2,1,1); hold on
for k = 1:4
  z = zs(k);
  if z < 1
    wd = sqrt(1 - z^2);
    y = 1 - exp(-z*t).*(cos(wd*t) + z/wd*sin(wd*t));
  else
    r = roots([1 2*z 1]);
    y = 1 + (r(2)*exp(r(1)*t) - r(1)*exp(r(2)*t))/(r(1) - r(2));
  end
  plot(t, real(y), 'Color', colors{k}, 'LineWidth', 2)
end
legend('z = 0.1', '0.36 (ours)', '0.71', '1.5', 'Location', 'southeast'); title('Step response, time in units of 1/w0')
subplot(2,1,2); hold on
for k = 1:4
  z = zs(k);
  semilogx(u, 20*log10(1./abs(1 - u.^2 + 2j*z*u)), 'Color', colors{k}, 'LineWidth', 2)
end
xlabel('frequency / w0'); ylabel('gain (dB)'); title('Frequency')
```

![Figure 2](lesson.m_images/cell-006-1.png)

## Check

**Three measurements of one $\zeta$:** the overshoot from a simulation, the peak from a sweep, the pole angle. They must give the same number.

```matlab
R = 2*zeta;                                        % with L = 1 and C = 1, w0 = 1
sim = circuit_tran({'V1 a 0 step(0,1,0)', sprintf('R1 a b %.12g', R), 'L1 b c 1', 'C1 c 0 1'}, 1e-3, 30);
over = max(sim.v(strcmp('c', sim.nodes), :)) - 1
ac = circuit_ac({'V1 a 0 1', sprintf('R1 a b %.12g', R), 'L1 b c 1', 'C1 c 0 1'}, linspace(0.05, 0.3, 5001));
found = max(abs(ac.v(strcmp('c', ac.nodes), :)))
assert(abs(over - Mp) < 1e-4, 'overshoot')
assert(abs(found - peak) < 1e-5, 'peak')
assert(abs(-real(p(1))/abs(p(1)) - zeta) < 1e-12, 'pole angle')
disp('all checks passed')
```

```text
over = 0.3000
found = 1.4963
all checks passed
```

### Answer

$\zeta = 0.358$, peak 1.50 (3.5 dB) and poles at $-0.358\,\omega_0 \pm 0.934\,j\,\omega_0$.

## Limits

- **Formulas (3) and (4) are for this standard form**, with no zeros. A zero changes the overshoot.
- **Higher-order systems** behave like this only when one pair dominates (chapter 4.5).
- **Saturation** clips real overshoots.

## Exercises

1. Overshoot for $\zeta = 0.5$?
2. Which $\zeta$ gives a peak of 2 (6 dB)?
3. Time of the first peak with $\omega_0 = 1000$ rad/s and $\zeta = 0.5$?

### Solutions

```matlab
printf('1.  %.1f%%\n', 100*exp(-pi*0.5/sqrt(0.75)))
z2 = fzero(@(z) 1/(2*z*sqrt(1-z^2)) - 2, [0.05 0.6]);
printf('2.  %.3f\n', z2)
printf('3.  %.2f ms\n', 1000*pi/(1000*sqrt(0.75)))
```

```text
1.  16.3%
2.  0.259
3.  3.63 ms
```

## Summary

- Poles on a circle of radius $\omega_0$ at $\cos\theta = \zeta$.
- Less damping: more overshoot, higher peak.
- $\zeta = 0.707$ is the flattest response.

**Next:** [chapter 4.9](../09-phase-delay-and-right-half-plane-zeros/lesson.m.md) looks at what magnitude does not show.

**Further reading** (not consulted while writing this lesson). Any introduction to control.
