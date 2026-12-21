# 16.7 Synchronising with the grid

**Question.** How does an inverter know the angle of the grid?

**You need:** [chapter 15.15](../../15-power-electronics/15-clarke-park-and-space-vectors/lesson.m.md) and [chapter 13.5](../../13-automatic-control/05-the-pid-controller/lesson.m.md). **You get:** the phase-locked loop, designed as a control loop.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | phase amplitude | 325 V |
| $f$ | grid frequency | 50 Hz |
| $f_n, \zeta$ | wanted loop | 20 Hz, 0.707 |

```matlab
schematic({
  'terminal 0,0 v_{abc}'
  'wire 0,0 1,0'
  'box 1,0 2.6,0 Park'
  'wire 2.6,0 3.6,0'
  'box 3.6,0 5,0 PI'
  'wire 5,0 6,0'
  'box 6,0 7.6,0 1/s'
  'wire 7.6,0 8.6,0'
  'terminal 8.6,0 θ'
  'wire 8,0 8,-1.4'
  'wire 8,-1.4 1.8,-1.4'
  'wire 1.8,-1.4 1.8,-0.2'
}, 'Phase-locked loop in the rotating frame')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Apply Park (chapter 15.15) with the **estimated** angle $\hat\theta$ to the grid voltage. The second component is

$$v_q = V\sin(\theta - \hat\theta) \approx V(\theta - \hat\theta) \tag{1}$$

a measure of the angle error. A PI controller turns it into a frequency and an integrator into the angle:

$$\hat\omega = \omega_0 + k_pv_q + k_i\int v_q\,dt, \qquad \dot{\hat\theta} = \hat\omega$$

The linear loop is second order:

$$\frac{\hat\Theta}{\Theta} = \frac{k_pVs + k_iV}{s^2 + k_pVs + k_iV} \;\Rightarrow\; k_i = \frac{\omega_n^2}{V}, \quad k_p = \frac{2\zeta\omega_n}{V} \tag{2}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
V = 325;  wn = 2*pi*20;  zeta = 1/sqrt(2);
kp = 2*zeta*wn/V
ki = wn^2/V
dt = 5e-5;  N = 12000;  t = (0:N-1)*dt;
```

```text
kp = 0.5468
ki = 48.5888
```

```matlab
% 30 degree phase jump at 0.1 s, frequency step to 50.5 Hz at 0.3 s
f = 50*ones(1, N);  f(t >= 0.3) = 50.5;
theta = cumsum(2*pi*f*dt) + (t >= 0.1)*pi/6;
th = 0;  z = 0;
for k = 1:N
  s = V*exp(1j*theta(k));                 % space vector of the grid
  vq = imag(s*exp(-1j*th));
  z = z + ki*vq*dt;
  w = 2*pi*50 + kp*vq + z;
  err(k) = angle(exp(1j*(theta(k) - th)));
  fe(k) = w/(2*pi);
  th = th + w*dt;
end
```

```matlab
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(t, err*180/pi, 'Color', orange, 'LineWidth', 2); ylabel('angle error (deg)'); title('Phase jump, then frequency step')
subplot(2,1,2); plot(t, f, '--', 'Color', gray); hold on; plot(t, fe, 'Color', blue, 'LineWidth', 2); ylabel('Hz'); xlabel('time (s)'); legend('grid', 'estimate')
errorBeforeJump = abs(err(1999))
settle = t(find(abs(err) > pi/180 & t < 0.3, 1, 'last')) - 0.1
```

```text
errorBeforeJump = 2.9063e-06
settle = 0.0367
```

![Figure 2](lesson.m_images/cell-008-1.png)

### The poles

```matlab
poles = roots([1 kp*V ki*V]);
poles
checkWn = abs(poles(1))/(2*pi)
```

```text
poles =

   -88.8577 + 88.8577i
   -88.8577 - 88.8577i

checkWn = 20.0000
```

## Check

The error returns to zero after both disturbances (the loop has two integrators) and the frequency estimate follows.

```matlab
assert(abs(err(5999)) < 1e-3 && abs(err(end)) < 1e-3, 'locks')
assert(abs(fe(end) - 50.5) < 1e-3, 'frequency')
assert(max(abs(abs(poles) - wn)) < 1e-6 && all(real(poles) < 0), '(2)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

With a feedback loop that rotates its own reference until the quadrature voltage is zero.

## Limits

- **Unbalance and harmonics** of the grid appear in $v_q$; a lower bandwidth or a filter is then needed.
- The estimated frequency jumps during a phase jump: protection functions must allow for it.

## Exercises

1. Why a PI and not just a gain?
2. Effect of halving $f_n$?
3. What is $v_d$ when locked?

### Solutions

```matlab
printf('1.  a gain alone leaves a constant angle error for a frequency offset\n')
printf('2.  twice as slow, half the noise bandwidth\n')
printf('3.  the amplitude, %d V\n', V)
```

```text
1.  a gain alone leaves a constant angle error for a frequency offset
2.  twice as slow, half the noise bandwidth
3.  the amplitude, 325 V
```

## Summary

- PLL: a second-order loop whose error is $v_q$.

**Next:** [chapter 16.8](../08-the-grid-connected-inverter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
