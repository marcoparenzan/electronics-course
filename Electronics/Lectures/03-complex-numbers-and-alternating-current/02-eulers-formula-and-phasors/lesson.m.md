# 3.2 Euler's formula and phasors

**Question.** Two voltages of the same frequency, $3\cos(\omega t)$ and $4\cos(\omega t + 90°)$, are added. What is the result?

**You need:** [chapter 3.1](../01-complex-numbers-as-rotations/lesson.m.md) and the derivative of [chapter 2.1](../../02-circuits-with-memory/01-the-capacitor/lesson.m.md). **You get:** Euler's formula and the phasor, which replaces a sine wave by one complex number.

## The circuit

Two sources in series. All frequencies are equal.

| Symbol | Meaning |
|---|---|
| $\omega = 2\pi f$ | angular frequency, rad/s |
| $V$ | amplitude |
| $\varphi$ | phase |
| $\tilde V = V e^{j\varphi}$ | phasor: amplitude and phase in one number |

```matlab
schematic({
  'acsource 0,2 0,0 @left v_1'
  'acsource 0,4 0,2 @left v_2'
  'resistor 3,4 3,0 R'
  'wire 0,4 3,4'
  'wire 3,0 0,0'
}, 'Two sources in series')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Euler's formula

Consider $z(\theta) = \cos\theta + j\sin\theta$, a point on the unit circle. Its derivative is

$$\frac{dz}{d\theta} = -\sin\theta + j\cos\theta = j\,(\cos\theta + j\sin\theta) = j z \tag{1}$$

The exponential is the function whose derivative is itself times a constant: $e^{j\theta}$ satisfies (1) and both are 1 at $\theta = 0$. So they are the same:

$$e^{j\theta} = \cos\theta + j\sin\theta \tag{2}$$

The velocity $jz$ is at a right angle to the position: that is uniform motion on a circle. At $\theta = \pi$ we get $e^{j\pi} = -1$.

### A cosine as a shadow

Take $\theta = \omega t$: a point turning with constant speed. Its real part is $\cos\omega t$. For any amplitude and phase:

$$v(t) = V\cos(\omega t + \varphi) = \mathrm{Re}\left\{ V e^{j\varphi}\, e^{j\omega t} \right\} = \mathrm{Re}\{\tilde V e^{j\omega t}\} \tag{3}$$

The factor $\tilde V = Ve^{j\varphi}$ is the **phasor**. The factor $e^{j\omega t}$ is common to all signals of that frequency, so we leave it out.

### Adding

Real parts add, so

$$v_1 + v_2 = \mathrm{Re}\{(\tilde V_1 + \tilde V_2)e^{j\omega t}\} \tag{4}$$

Adding sine waves of one frequency is adding arrows.

### The derivative

$$\frac{d}{dt}\,\mathrm{Re}\{\tilde V e^{j\omega t}\} = \mathrm{Re}\{j\omega\tilde V e^{j\omega t}\} \tag{5}$$

**Differentiating is multiplying by $j\omega$.** This is why the next chapters have no differential equations left.

## Compute

```matlab
V1 = 3*exp(1j*0);  V2 = 4*exp(1j*pi/2);
V = V1 + V2
printf('amplitude %.3f V, phase %.2f degrees\n', abs(V), angle(V)*180/pi)
```

```text
V = 3.0000 + 4.0000i
amplitude 5.000 V, phase 53.13 degrees
```

```matlab
f = 50;  w = 2*pi*f;
t = linspace(0, 40e-3, 801);
v1 = 3*cos(w*t);  v2 = 4*cos(w*t + pi/2);

blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure('Position', [0 0 620 620])
subplot(2,1,1); hold on
for k = 1:3
  z = [V1 V2 V](k);
  c = {blue, orange, [0 0 0]}{k};
  plot([0 real(z)], [0 imag(z)], 'o-', 'Color', c, 'LineWidth', 2)
end
plot([real(V1) real(V)], [imag(V1) imag(V)], 'k:')
axis equal; xlim([-1 8]); ylim([-0.5 5]); title('Phasors: arrows that add')
subplot(2,1,2); hold on
plot(1000*t, v1, 'Color', blue, 'LineWidth', 1.5)
plot(1000*t, v2, 'Color', orange, 'LineWidth', 1.5)
plot(1000*t, v1 + v2, 'k', 'LineWidth', 2)
legend('v1', 'v2', 'sum'); xlabel('time (ms)'); ylabel('voltage (V)')
```

![Figure 2](lesson.m_images/cell-006-1.png)

## Check

**First:** Euler's formula from its series: $e^{j\theta} = \sum (j\theta)^n / n!$. **Second:** the sum of the waves against the phasor sum at every instant. **Third:** rule (5) against a numerical derivative.

```matlab
theta = 1.2;  s = 0;  term = 1;
for n = 0:30
  s = s + term;
  term = term*1j*theta/(n+1);
end
assert(abs(s - (cos(theta) + 1j*sin(theta))) < 1e-14, 'Euler')
assert(max(abs(v1 + v2 - abs(V)*cos(w*t + angle(V)))) < 1e-12, 'phasor sum')
h = 1e-7;
x = @(t) real(V*exp(1j*w*t));
num = (x(t + h) - x(t - h))/(2*h);
assert(max(abs(num - real(1j*w*V*exp(1j*w*t)))) < 1e-3, 'derivative')
assert(abs(abs(V) - 5) < 1e-12 && abs(angle(V) - atan2(4,3)) < 1e-12)
disp('all checks passed')
```

```text
all checks passed
```

### Answer

$5\cos(\omega t + 53.13°)$ volts: the 3-4-5 triangle.

## Limits

- **One frequency only.** Waves of different frequencies do not combine into one phasor (chapter 3.10).
- **Steady state only.** The first moments after switching on are not described (chapter 2.5 shows them).
- **Linear circuits only.** A diode makes new frequencies (chapter 5.4).

## Exercises

1. Write $10\cos(\omega t - 30°)$ as a phasor in rectangular form.
2. Add $5\cos\omega t$ and $5\cos(\omega t + 180°)$.
3. What is the phasor of the derivative of $2\cos(1000t)$?

### Solutions

```matlab
q = 10*exp(-1j*pi/6);
printf('1.  %.3f %+.3fj\n', real(q), imag(q))
printf('2.  amplitude %.1e: they cancel\n', abs(5 + 5*exp(1j*pi)))
d = 1j*1000*2;
printf('3.  %g%+gj, that is 2000 V/s leading by 90 degrees\n', real(d), imag(d))
```

```text
1.  8.660 -5.000j
2.  amplitude 6.1e-16: they cancel
3.  0+2000j, that is 2000 V/s leading by 90 degrees
```

## Summary

- $e^{j\theta} = \cos\theta + j\sin\theta$.
- A sine wave of known frequency is one complex number, its phasor.
- Sums become sums of arrows, derivatives become a factor $j\omega$.

**Next:** [chapter 3.3](../03-impedance/lesson.m.md) puts capacitors and inductors under one law.

**Further reading** (not consulted while writing this lesson). Standard mathematics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the use in circuits.
