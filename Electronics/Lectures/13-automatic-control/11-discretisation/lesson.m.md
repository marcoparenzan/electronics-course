# 13.11 Discretisation

**Question.** How does a differential equation become a difference equation, and can the method make a stable system unstable?

**You need:** [chapter 13.10](../10-sampling/lesson.m.md). **You get:** forward and backward Euler, Tustin, zero-order hold, in the z plane.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $H(s)$ | $\omega_n^2/(s^2+2\zeta\omega_ns+\omega_n^2)$ | $\omega_n = 10$, $\zeta = 0.1$ |
| $T$ | step | 50 ms |

## Equations

$z = e^{sT}$ is the exact relation between a continuous pole $s$ and the pole $z$ of its samples. The other methods approximate it:

$$\text{forward: } z = 1 + sT, \quad \text{backward: } z = \frac{1}{1-sT}, \quad \text{Tustin: } z = \frac{1+sT/2}{1-sT/2} \tag{1}$$

A discrete system is stable when **all poles are inside the unit circle**. Backward and Tustin map the whole left half plane inside it; forward Euler does not: a pole $p$ needs $|1+pT| < 1$.

**Zero-order hold**: exact for an input constant over each step,

$$x_{k+1} = e^{AT}x_k + \left(\int_0^T e^{A\tau}d\tau\right)B\,u_k \tag{2}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
wn = 10;  z = 0.1;  T = 0.05;  W = wn^2*T^2;  D = 2*z*wn*T;
s = roots([1 2*z*wn wn^2]).'
af = [1, D - 2, 1 - D + W];                 bf = [0 0 W];
ab = [1 + D + W, -2 - D, 1];                bb = [W 0 0];
at_ = [4 + 2*D + W, -8 + 2*W, 4 - 2*D + W]; bt = W*[1 2 1];
M = expm([0 1 0; -wn^2 -2*z*wn wn^2; 0 0 0]*T);
Ad = M(1:2, 1:2);  Bd = M(1:2, 3);
radius = [max(abs(roots(af))), max(abs(roots(ab))), max(abs(roots(at_))), max(abs(eig(Ad)))]
```

```text
s =

   -1.0000 + 9.9499i   -1.0000 - 9.9499i

radius =

    1.0724    0.8607    0.9540    0.9512
```

```matlab
th = linspace(0, 2*pi, 200);
figure; plot(cos(th), sin(th), 'Color', gray); hold on; axis equal; grid on
p = [roots(af) roots(ab) roots(at_) eig(Ad)];
plot(real(p(:,1)), imag(p(:,1)), 'x', 'Color', orange); plot(real(p(:,2)), imag(p(:,2)), 's', 'Color', gray)
plot(real(p(:,3)), imag(p(:,3)), '+', 'Color', 'k'); plot(real(p(:,4)), imag(p(:,4)), 'o', 'Color', blue)
legend('unit circle', 'forward', 'backward', 'Tustin', 'ZOH'); title('The same two poles, four ways')
```

![Figure 1](lesson.m_images/cell-006-1.png)

### Step responses

```matlab
N = 61;  k = 0:N-1;  u = ones(1, N);
yt = filter(bt, at_, u);  yb = filter(bb, ab, u);
x = [0; 0];  for m = 1:N, yz(m) = x(1); x = Ad*x + Bd; end
tt = k*T;
exact = 1 - exp(-z*wn*tt).*(cos(wn*sqrt(1-z^2)*tt) + z/sqrt(1-z^2)*sin(wn*sqrt(1-z^2)*tt));
figure; plot(tt, exact, 'Color', gray, 'LineWidth', 4); hold on; plot(tt, yz, 'o', 'Color', blue)
plot(tt, yt, 'Color', 'k'); plot(tt, yb, 'Color', orange, 'LineWidth', 2)
legend('exact', 'ZOH', 'Tustin', 'backward', 'Location', 'southeast'); xlabel('time (s)'); ylabel('output')
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

Forward Euler is unstable at this step; the zero-order hold gives the exact samples.

```matlab
assert(radius(1) > 1 && all(radius(2:4) < 1), 'stability')
assert(max(abs(yz - exact)) < 1e-9, '(2)')
assert(max(abs(sort(imag(eig(Ad))) - sort(imag(exp(s.'*T))))) < 1e-9, 'z = exp(sT)')
assert(max(abs(yt - exact)) < max(abs(yb - exact)), 'Tustin better than backward')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

By replacing the derivative; and yes: forward Euler turns this damped system into a growing one. Backward Euler over-damps, Tustin stays close, zero-order hold is exact for held inputs.

## Limits

- **Tustin warps frequency**: $\omega_d = \frac2T\tan(\omega T/2)$; prewarp if one frequency matters.
- A step of a tenth of the fastest time constant makes all methods similar.

## Exercises

1. Largest forward-Euler step for this system?
2. Where does Tustin send $s = j\infty$?
3. Forward Euler for a pole at $-100$?

### Solutions

```matlab
printf('1.  %.0f ms\n', 1e3*2*z/wn)
printf('2.  to z = -1\n')
printf('3.  T below %.0f ms\n', 1e3*2/100)
```

```text
1.  20 ms
2.  to z = -1
3.  T below 20 ms
```

## Summary

- $z = e^{sT}$; methods are approximations of it.
- Check the radius of the poles.

**Next:** [chapter 13.12](../12-frequency-response-of-discrete-systems/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
