# 13.9 State space

**Question.** Can we put the poles of an unstable system wherever we like?

**You need:** [chapter 4.10](../../04-poles-zeros-and-frequency-response/10-poles-of-a-circuit-from-its-matrix/lesson.m.md). **You get:** poles as eigenvalues, controllability, state feedback on an inverted pendulum.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $a = g/l$ | gravity over length | 9.81 s⁻² |
| $b$ | friction | 0.5 s⁻¹ |
| poles | wanted | $-4 \pm 4j$ |

```matlab
schematic({
  'terminal 0,2 @left r'
  'box 0,2 2,2 r-Kx'
  'box 2,2 4,2 plant'
  'terminal 5,2 @right x'
  'wire 4,2 5,2'
  'wire 4.5,2 4.5,0.5'
  'box 4.5,0.5 2.5,0.5 K'
  'wire 2.5,0.5 1,0.5'
  'wire 1,0.5 1,1.62'
}, 'State feedback: the whole state is fed back')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

$$\dot x = Ax + Bu, \qquad x = \begin{bmatrix}\theta\\ \dot\theta\end{bmatrix}, \quad A = \begin{bmatrix}0 & 1\\ a & -b\end{bmatrix}, \quad B = \begin{bmatrix}0\\1\end{bmatrix} \tag{1}$$

The poles are the eigenvalues of $A$. With $u = -Kx$ they become the eigenvalues of $A - BK$. If the **controllability matrix** $[B\ \ AB]$ has full rank they can be placed anywhere, for instance with Ackermann's formula

$$K = \begin{bmatrix}0 & 1\end{bmatrix} [B\ \ AB]^{-1} \phi(A) \tag{2}$$

where $\phi$ is the wanted characteristic polynomial.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
a = 9.81;  b = 0.5;  A = [0 1; a -b];  B = [0; 1];
openPoles = eig(A).'
Co = [B A*B];  r = rank(Co)
phi = real(poly([-4+4j, -4-4j]))
K = [0 1]*inv(Co)*(phi(1)*A^2 + phi(2)*A + phi(3)*eye(2))
closedPoles = eig(A - B*K).'
```

```text
openPoles =

   -3.3921    2.8921

r = 2
phi =

     1     8    32

K =

   41.8100    7.5000

closedPoles =

   -4.0000 + 4.0000i   -4.0000 - 4.0000i
```

### On the nonlinear pendulum

```matlab
f = @(t, x) [x(2); a*sin(x(1)) - b*x(2) - K*x];
free = @(t, x) [x(2); a*sin(x(1)) - b*x(2)];
o = odeset('RelTol', 1e-8, 'MaxStep', 0.01);
[t1, x1] = ode45(f, [0 3], [0.8; 0], o);
[t2, x2] = ode45(free, [0 3], [0.01; 0], o);
figure; plot(t1, x1(:,1), 'Color', blue, 'LineWidth', 2); hold on; plot(t2, x2(:,1), 'Color', orange, 'LineWidth', 2)
legend('with feedback', 'without', 'Location', 'northwest'); xlabel('time (s)'); ylabel('angle from upright (rad)'); title('Holding the pendulum up')
torque = max(abs(x1*K'))
```

```text
torque = 33.4480
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The eigenvalues of $A - BK$ are the wanted ones, and the nonlinear pendulum is held upright.

```matlab
assert(max(real(openPoles)) > 0, 'unstable')
assert(r == 2, 'controllable')
assert(max(abs(sort(imag(closedPoles)) - [-4 4])) < 1e-9 && max(abs(real(closedPoles) + 4)) < 1e-9, 'placed')
assert(abs(x1(end,1)) < 1e-3 && max(abs(x2(:,1))) > 1, 'holds')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, if the system is controllable. The price is actuator effort: faster poles need larger gains.

## Limits

- **All states must be measured**, or estimated by an observer (not treated here).
- Designed on the linear model, it works only near the upright position.

## Exercises

1. Gains by hand?
2. Effect of doubling the pole speed on $k_1$?
3. When is a system not controllable?

### Solutions

```matlab
printf('1.  k2 = 8 - b = %.1f, k1 = 32 + a = %.2f\n', 8 - b, 32 + a)
printf('2.  k1 = %.2f\n', 128 + a)
printf('3.  when some mode is not reached by the input\n')
```

```text
1.  k2 = 8 - b = 7.5, k1 = 32 + a = 41.81
2.  k1 = 137.81
3.  when some mode is not reached by the input
```

## Summary

- Poles are eigenvalues; feedback moves them.

**Next:** [chapter 13.10](../10-sampling/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
