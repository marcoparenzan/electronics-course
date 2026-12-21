# 15.15 Clarke, Park and space vectors

**Question.** Can three sinusoids be controlled as two constants?

**You need:** [chapter 15.14](../14-three-phase-systems/lesson.m.md) and [chapter 3.1](../../03-complex-numbers-and-alternating-current/01-complex-numbers-as-rotations/lesson.m.md). **You get:** the two transforms and the eight states of the inverter as vectors.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $I$ | current amplitude | 10 A |
| $\varphi$ | lag | 30° |
| $V_{dc}$ | | 650 V |

## Equations

Three quantities summing to zero have only two degrees of freedom. **Clarke** projects them on two orthogonal axes, here keeping amplitudes:

$$\begin{bmatrix}\alpha\\\beta\end{bmatrix} = \frac23\begin{bmatrix}1 & -\tfrac12 & -\tfrac12\\ 0 & \tfrac{\sqrt3}{2} & -\tfrac{\sqrt3}{2}\end{bmatrix}\begin{bmatrix}a\\b\\c\end{bmatrix} \tag{1}$$

As a complex number, $\alpha + j\beta$ is a **space vector** that rotates at $\omega$. **Park** looks at it from axes rotating with it:

$$d + jq = (\alpha + j\beta)\,e^{-j\theta} \tag{2}$$

A balanced sinusoidal set becomes two constants, which a PI controller can hold without steady error. The inverter's $2^3$ states are six vectors of length $\frac23V_{dc}$ and two null ones.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
I = 10;  phi = pi/6;  N = 1000;  t = (0:N-1)/N*0.02;  th = 2*pi*50*t;
abc = I*[cos(th - phi); cos(th - 2*pi/3 - phi); cos(th + 2*pi/3 - phi)];
T = 2/3*[1 -1/2 -1/2; 0 sqrt(3)/2 -sqrt(3)/2];
ab = T*abc;  s = ab(1,:) + 1j*ab(2,:);
dq = s.*exp(-1j*th);
```

```matlab
figure('Position', [0 0 620 560])
subplot(2,1,1); plot(1e3*t, abc(1,:), 'Color', blue); hold on; plot(1e3*t, abc(2,:), 'Color', orange); plot(1e3*t, abc(3,:), 'Color', gray); ylabel('a b c'); title('Three sinusoids, two constants')
subplot(2,1,2); plot(1e3*t, real(dq), 'Color', blue, 'LineWidth', 2); hold on; plot(1e3*t, imag(dq), 'Color', orange, 'LineWidth', 2); ylabel('d q'); ylim([-12 12]); xlabel('time (ms)')
values = [mean(real(dq)) mean(imag(dq))]
```

```text
values =

    8.6603   -5.0000
```

![Figure 1](lesson.m_images/cell-006-1.png)

### The eight states

```matlab
Vdc = 650;  a = exp(2j*pi/3);
for k = 0:7
  S = [floor(k/4), mod(floor(k/2), 2), mod(k, 2)];
  vec(k+1) = 2/3*Vdc*(S(1) + a*S(2) + a^2*S(3));
end
figure; plot(real(vec), imag(vec), 'o', 'Color', blue); hold on
corners = Vdc*2/3*exp(1j*pi/3*(0:6));  plot(real(corners), imag(corners), 'Color', gray)
circle = Vdc/sqrt(3)*exp(1j*linspace(0, 2*pi, 200));  plot(real(circle), imag(circle), 'Color', orange, 'LineWidth', 2)
axis equal; grid on; xlabel('alpha (V)'); ylabel('beta (V)'); title('Hexagon of the inverter and the largest circle inside it')
radius = Vdc/sqrt(3)
lengths = abs(vec)
```

```text
radius = 375.2777
lengths =

    0.0000  433.3333  433.3333  433.3333  433.3333  433.3333  433.3333    0.0000
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The $dq$ components are constant and equal to $I\cos\varphi$ and $-I\sin\varphi$.

```matlab
assert(max(abs(dq - I*exp(-1j*phi))) < 1e-9, '(2)')
assert(sum(lengths < 1e-9) == 2 && max(abs(lengths(2:7) - 2*Vdc/3)) < 1e-9, 'states')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, with a rotation that follows the grid or the rotor. Control is then the control of two DC quantities.

## Limits

- **The angle must be known**: a sensor, or a phase-locked loop (chapter 16.7).
- Space-vector modulation gives the same voltage limit as third-harmonic injection, $V_{dc}/\sqrt3$.

## Exercises

1. $d, q$ for current in phase with voltage?
2. Active power in $dq$ with this scaling?
3. Speed of the space vector at 50 Hz?

### Solutions

```matlab
printf('1.  d = %d, q = 0\n', I)
printf('2.  P = 3/2 (vd id + vq iq)\n')
printf('3.  50 turns per second\n')
```

```text
1.  d = 10, q = 0
2.  P = 3/2 (vd id + vq iq)
3.  50 turns per second
```

## Summary

- Clarke: two axes. Park: rotating axes.

**Next:** [chapter 15.16](../16-heat/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
