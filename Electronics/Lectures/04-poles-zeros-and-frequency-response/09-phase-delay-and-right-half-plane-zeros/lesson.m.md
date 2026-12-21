# 4.9 Phase, delay and right-half-plane zeros

**Question.** Two systems have exactly the same gain at every frequency. One of them, asked to go up, first goes **down**. How is that possible?

**You need:** [chapter 4.6](../06-bode-plots-one-pole-one-zero/lesson.m.md) and [chapter 4.5](../05-from-poles-to-time-response/lesson.m.md). **You get:** minimum phase, group delay, the all-pass, and the meaning of a zero in the right half plane.

## The circuit

A bridge with a resistor and a capacitor, taken between its two midpoints, is an all-pass.

| Symbol | Meaning |
|---|---|
| $z$ | zero frequency |
| $p$ | pole frequency |
| $\tau_g = -d\varphi/d\omega$ | group delay |

```matlab
schematic({
  'acsource 0,3 0,0 @left V_{in}'
  'wire 0,3 6,3'
  'resistor 3,3 3,1.5 @left R'
  'capacitor 3,1.5 3,0 @left C'
  'resistor 6,3 6,1.5 R_1'
  'resistor 6,1.5 6,0 R_1'
  'wire 0,0 6,0'
  'voltage 3.6,1.5 5.4,1.5 v'
}, 'The first-order all-pass bridge')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Mirror zeros

$$H_1(s) = \frac{1 + s/z}{(1+s/p)^2}, \qquad H_2(s) = \frac{1 - s/z}{(1+s/p)^2} \tag{1}$$

On the frequency axis $\lvert 1 - j\omega/z\rvert = \lvert 1 + j\omega/z\rvert$: **same magnitude**. The phases are opposite: $\pm\arctan(\omega/z)$. A zero with positive real part gives less phase than it could, so it is called **non-minimum phase**.

### In time

$H_2 = H_1 - \dfrac{2s/z}{(1+s/p)^2}$: the step response of $H_2$ is that of $H_1$ minus twice the slope of the response of $1/(1+s/p)^2$, divided by $z$. At the start the slope is positive and the output is pulled **down** before it goes up.

### The all-pass

With the output between the midpoints,

$$H(s) = \frac{1}{1 + sRC} - \frac12 = \frac12\,\frac{1 - sRC}{1 + sRC} \tag{2}$$

Gain 1/2 everywhere; phase from 0 to −180°.

### Delay

A sine of frequency $\omega$ is delayed by $-\varphi/\omega$; a narrow group of frequencies by $\tau_g = -d\varphi/d\omega$. For (2), $\tau_g = 2RC/(1 + \omega^2R^2C^2)$.

## Compute

```matlab
p = 1000;  z = 1000;
t = linspace(0, 8e-3, 801);
y0 = 1 - exp(-p*t).*(1 + p*t);                  % step of 1/(1+s/p)^2
slope = p^2*t.*exp(-p*t);                       % its derivative
y1 = y0 + slope/z;                              % H1
y2 = y0 - slope/z;                              % H2

blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure; hold on
plot(1000*t, y1, 'Color', blue, 'LineWidth', 2)
plot(1000*t, y2, 'Color', orange, 'LineWidth', 2)
plot([0 8], [0 0], 'k:')
legend('zero on the left', 'zero on the right', 'Location', 'southeast')
xlabel('time (ms)'); ylabel('step response'); title('Same gain at all frequencies, different behaviour')
printf('lowest value of the right-half-plane one: %.3f\n', min(y2))
```

```text
lowest value of the right-half-plane one: -0.213
```

![Figure 2](lesson.m_images/cell-005-1.png)

```matlab
R = 1e3;  C = 1e-6;
w = logspace(1, 5, 301);
H = 0.5*(1 - 1j*w*R*C)./(1 + 1j*w*R*C);                         % (2)
tg = 2*R*C./(1 + (w*R*C).^2);

figure('Position', [0 0 620 600])
subplot(2,1,1)
semilogx(w, angle(H)*180/pi, 'Color', blue, 'LineWidth', 2)
ylabel('phase (degrees)'); title('All-pass: gain 1/2 everywhere')
subplot(2,1,2)
semilogx(w, 1000*tg, 'Color', orange, 'LineWidth', 2)
ylabel('group delay (ms)'); xlabel('angular frequency (rad/s)')
```

![Figure 3](lesson.m_images/cell-006-1.png)

## Check

**First:** equal magnitudes of $H_1$ and $H_2$. **Second:** the bridge through the circuit solver against (2). **Third:** the group delay formula against the numerical derivative of the phase. **Fourth:** the step of $H_2$ against a simulation by `ode45`.

```matlab
s = 1j*w;
assert(max(abs(abs((1 + s/z)./(1 + s/p).^2) - abs((1 - s/z)./(1 + s/p).^2))) < 1e-12, 'magnitudes')
lib = circuit_ac({'V1 a 0 1', 'R1 a b 1k', 'C1 b 0 1u', 'R2 a c 10k', 'R3 c 0 10k'}, w/(2*pi));
assert(max(abs(lib.v(strcmp('b', lib.nodes), :) - lib.v(strcmp('c', lib.nodes), :) - H)) < 1e-12, 'bridge')
phi = angle(H);
num = -diff(phi)./diff(w);
mid = (tg(1:end-1) + tg(2:end))/2;
assert(max(abs(num - mid)) < 0.01*max(tg), 'delay')
[tn, x] = ode45(@(t, x) [x(2); p^2*(1 - x(1)) - 2*p*x(2)], [0 8e-3], [0; 0], odeset('RelTol', 1e-9, 'AbsTol', 1e-9));
model = 1 - exp(-p*tn).*(1 + p*tn) - p^2*tn.*exp(-p*tn)/z;
assert(max(abs(x(:,1) - x(:,2)/z - model)) < 1e-5, 'step')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The two differ only in phase. The one with the zero on the right first goes to −0.21 before it climbs to 1. In a feedback loop such a system is hard to control: correcting an error first makes it worse. The boost converter has exactly this (chapter 15.8).

## Limits

- **Real delays** (transport, computation) are not ratios of polynomials; an all-pass only approximates them.
- **Group delay is not the delay of a sharp edge**, only of narrow groups of frequencies.

## Exercises

1. Phase of (2) at $\omega = 1/RC$?
2. Low-frequency delay of the bridge with 1 kΩ and 1 µF?
3. Is $H = (s+5)/(s+10)$ minimum phase?

### Solutions

```matlab
printf('1.  %.0f degrees\n', angle(0.5*(1 - 1j)/(1 + 1j))*180/pi)
printf('2.  %.1f ms\n', 2*1e3*1e-6*1000)
printf('3.  yes: zero at -5 and pole at -10 are both on the left\n')
```

```text
1.  -90 degrees
2.  2.0 ms
3.  yes: zero at -5 and pole at -10 are both on the left
```

## Summary

- The magnitude does not determine the phase, unless the system is minimum phase.
- A right-half-plane zero gives an initial response in the wrong direction.
- Group delay is the slope of the phase.

**Next:** [chapter 4.10](../10-poles-of-a-circuit-from-its-matrix/lesson.m.md) gets the poles straight from the circuit matrix.

**Further reading** (not consulted while writing this lesson). Any introduction to control or to signals and systems.
