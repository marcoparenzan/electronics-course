# 9.5 The Nyquist criterion

**Question.** Can we tell whether the closed loop is stable from the frequency response of the loop alone, without finding any pole?

**You need:** [chapter 9.4](../04-loop-gain-when-feedback-oscillates/lesson.m.md) and [chapter 3.1](../../03-complex-numbers-and-alternating-current/01-complex-numbers-as-rotations/lesson.m.md). **You get:** the Nyquist plot and counting encirclements of $-1$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L(j\omega)$ | loop gain | $K/(1+j\omega)^3$ |
| $N$ | encirclements of $-1$ | |
| $Z, P$ | closed-loop and open-loop poles on the right | |

## Equations

Draw $L(j\omega)$ in the complex plane for $\omega$ from $-\infty$ to $\infty$. Count how many times the curve turns **clockwise** around the point $-1$: that is $N$. Then

$$Z = N + P \tag{1}$$

For a loop that is stable by itself ($P = 0$): **stable if and only if the curve does not encircle $-1$**.

Why: $1 + L(s) = \prod(s - z_k)/\prod(s - p_k)$. As $s$ goes around the whole right half plane, every factor whose root is inside turns once; the net turns of $1+L$ around 0, that is of $L$ around $-1$, count zeros minus poles inside.

The count can be computed: add the small changes of angle of $1 + L$ along the path.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
w = tan(linspace(-pi/2 + 1e-4, pi/2 - 1e-4, 4001));      % the whole axis
L = @(K) K./(1 + 1j*w).^3;
function N = turns(L)
  F = 1 + [L L(1)];
  N = -round(sum(angle(F(2:end)./F(1:end-1)))/(2*pi));     % clockwise turns
end
```

```matlab
figure; hold on
Ks = [4 8 16];  col = {blue, gray, orange};
for k = 1:3
  z = L(Ks(k));  plot(real(z), imag(z), 'Color', col{k}, 'LineWidth', 2)
end
plot(-1, 0, 'kx', 'MarkerSize', 12); axis equal
legend('K = 4', 'K = 8', 'K = 16'); xlabel('real part'); ylabel('imaginary part'); title('At K = 8 the curve goes through -1')
```

![Figure 1](lesson.m_images/cell-006-1.png)

```matlab
for K = [2 4 16 40]
  N = turns(L(K));
  Z = sum(real(roots([1 3 3 1+K])) > 0);
  printf('K = %2d:  encirclements %d,  poles on the right %d\n', K, N, Z)
end
```

```text
K =  2:  encirclements 0,  poles on the right 0
K =  4:  encirclements 0,  poles on the right 0
K = 16:  encirclements 2,  poles on the right 2
K = 40:  encirclements 2,  poles on the right 2
```

## Check

(1) for many gains, and the crossing of the negative real axis at $-K/8$.

```matlab
for K = [0.5 2 6 7.9 8.1 12 30 100]
  assert(turns(L(K)) == sum(real(roots([1 3 3 1+K])) > 0), '(1)')
end
z = 8./(1 + 1j*sqrt(3)).^3;
assert(abs(z + 1) < 1e-12, 'crossing')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Yes: the loop is stable as long as the curve of $L(j\omega)$ leaves $-1$ outside. Here it passes through $-1$ at $K = 8$ and above that circles it twice.

## Limits

- **It needs $P$**: an unstable open loop must be encircled the right number of times.
- **Poles on the axis** (integrators) need a small detour in the path.
- It is its great strength that a **measured** response is enough, delays included.

## Exercises

1. Where does $L(0)$ lie?
2. Where does the curve cross the negative real axis for $K = 4$?
3. With a delay $e^{-s}$ and one pole, is the loop with $K = 0.5$ stable?

### Solutions

```matlab
printf('1.  at K on the positive real axis\n2.  at %.2f\n', -4/8)
printf('3.  yes: |L| <= 0.5, the curve can never reach -1\n')
```

```text
1.  at K on the positive real axis
2.  at -0.50
3.  yes: |L| <= 0.5, the curve can never reach -1
```

## Summary

- $Z = N + P$.
- Stability margin is the distance from $-1$.

**Next:** [chapter 9.6](../06-gain-margin-and-phase-margin/lesson.m.md) measures that distance.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
