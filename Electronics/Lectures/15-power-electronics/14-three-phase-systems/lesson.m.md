# 15.14 Three-phase systems and the three-phase inverter

**Question.** Why is industrial power delivered on three wires 120 degrees apart?

**You need:** [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) and [chapter 15.12](../12-pulse-width-modulation/lesson.m.md). **You get:** balanced phases, constant power, line voltages and the three-leg inverter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | phase amplitude | 325 V |
| $I, \varphi$ | current and its lag | 10 A, 30° |
| $V_{dc}$ | inverter supply | 650 V |
| $f_c$ | carrier | 5 kHz |

## Equations

$$v_k = V\cos\!\left(\omega t - k\tfrac{2\pi}{3}\right), \quad k = 0,1,2 \tag{1}$$

For a balanced system the three voltages sum to zero, so no return wire is needed, and the instantaneous power is **constant**:

$$p(t) = \sum_k v_ki_k = \tfrac32 VI\cos\varphi \tag{2}$$

The **line** voltage between two phases is $\sqrt3$ times larger than the phase voltage.

A three-leg inverter with sinusoidal PWM gives a line fundamental of $\frac{\sqrt3}{2}mV_{dc}$. Adding to all references the same third harmonic, or $-\tfrac12(\max+\min)$, cancels between lines and allows $m$ up to $2/\sqrt3$: 15% more.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
V = 325;  I = 10;  phi = pi/6;  f = 50;  N = 2^15;  t = (0:N-1)/N*0.02;  w = 2*pi*f;
for k = 0:2
  v(k+1, :) = V*cos(w*t - k*2*pi/3);
  i(k+1, :) = I*cos(w*t - k*2*pi/3 - phi);
end
p = sum(v.*i);  total = sum(v);
```

```matlab
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(1e3*t, v(1,:), 'Color', blue, 'LineWidth', 2); hold on; plot(1e3*t, v(2,:), 'Color', orange, 'LineWidth', 2); plot(1e3*t, v(3,:), 'Color', gray, 'LineWidth', 2); ylabel('V'); title('Three phases and their power')
subplot(2,1,2); plot(1e3*t, v(1,:).*i(1,:), 'Color', blue); hold on; plot(1e3*t, p, 'Color', 'k', 'LineWidth', 2); ylabel('W'); xlabel('time (ms)'); legend('one phase', 'sum')
line_ = v(1,:) - v(2,:);
ratio = max(line_)/V
```

```text
ratio = 1.7321
```

![Figure 1](lesson.m_images/cell-006-1.png)

### The inverter

```matlab
Vdc = 650;  tri = 4*abs(mod(t*5000, 1) - 0.5) - 1;
function [a1, sat] = lineFund(m, inject, t, tri, Vdc)
  for k = 0:2, r(k+1, :) = m*cos(2*pi*50*t - k*2*pi/3); end
  if inject
    z = -0.5*(max(r) + min(r));  r = r + [z; z; z];
  end
  sat = max(abs(r(:)));
  leg = Vdc/2*(2*(r > [tri; tri; tri]) - 1);
  X = abs(fft(leg(1,:) - leg(2,:)))*2/numel(t);  a1 = X(2);
end
[plain, s1] = lineFund(1, false, t, tri, Vdc);
[boosted, s2] = lineFund(2/sqrt(3), true, t, tri, Vdc);
result = [plain, sqrt(3)/2*Vdc; boosted, Vdc]
peakReference = [s1 s2]
```

```text
result =

  563.1393  562.9165
  650.4849  650.0000

peakReference =

     1     1
```

## Check

Power is constant, the line voltage is $\sqrt3$ times the phase one, and injection gives 15% more without saturating.

```matlab
assert(max(abs(total)) < 1e-9, 'sum')
assert(max(abs(p - 1.5*V*I*cos(phi))) < 1e-6, '(2)')
assert(abs(ratio - sqrt(3)) < 1e-4, 'line')
assert(abs(plain/(sqrt(3)/2*Vdc) - 1) < 0.01 && abs(boosted/Vdc - 1) < 0.01 && s2 < 1 + 1e-9, 'inverter')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Constant power means constant torque in motors and no pulsation to store; three wires carry what would need six.

## Limits

- **Balanced** was assumed; unbalance brings back a ripple at 100 Hz and a neutral current.

## Exercises

1. Line rms for 230 V phase rms?
2. Total power in our load?
3. DC voltage needed for 400 V rms line, with injection?

### Solutions

```matlab
printf('1.  %.0f V\n', 230*sqrt(3))
printf('2.  %.2f kW\n', 1.5*V*I*cos(phi)/1e3)
printf('3.  %.0f V\n', 400*sqrt(2))
```

```text
1.  398 V
2.  4.22 kW
3.  566 V
```

## Summary

- Three phases: constant power, $\sqrt3$ between lines.

**Next:** [chapter 15.15](../15-clarke-park-and-space-vectors/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
