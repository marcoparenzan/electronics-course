# 15.9 Controlling a converter

**Question.** How do we keep the output at 12 V when the load doubles?

**You need:** [chapter 13.6](../../13-automatic-control/06-tuning-a-pid/lesson.m.md) and [chapter 15.8](../08-the-averaged-model/lesson.m.md). **You get:** a current loop inside a voltage loop, designed pole by pole, under load steps.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}, V_r$ | | 24 V, 12 V |
| $L, C$ | | 100 µH, 220 µF |
| load | | 6 Ω, then 3 Ω |
| bandwidths | current, voltage | 15 kHz, 3 kHz |

```matlab
schematic({
  'terminal 0,2 @left V_r'
  'box 0,2 2,2 PI_v'
  'box 2,2 4,2 P_i'
  'box 4,2 6,2 buck'
  'terminal 7,2 @right v_o'
  'wire 6,2 7,2'
}, 'Cascade: the voltage loop sets the current reference')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Averaged buck: $L\dot i = dV_{in} - v$, $C\dot v = i - v/R$.

**Inner loop** (current), proportional, with the output voltage fed forward:

$$d = \frac{v + L\omega_i(i_r - i)}{V_{in}} \;\Rightarrow\; \dot i = \omega_i(i_r - i) \tag{1}$$

The inductor has become a current source. **Outer loop** (voltage), PI, sees only the capacitor:

$$i_r = C\omega_v (V_r - v) + C\omega_v\frac{\omega_v}{4}\int (V_r - v)\,dt \tag{2}$$

Keep $\omega_i$ ten times $\omega_v$, and $\omega_i$ well below the switching frequency. Limiting $i_r$ protects the switch for free.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Vin = 24;  Vr = 12;  L = 100e-6;  C = 220e-6;
wi = 2*pi*15e3;  wv = 2*pi*3e3;  imax = 6;
```

```matlab
function [t, v, i, d] = run(Vin, Vr, L, C, wi, wv, imax, closed)
  h = 1e-6;  n = 10000;  i = zeros(1, n);  v = i;  d = i;  t = (0:n-1)*h;
  x = 2;  y = 12;  I = 2;
  for k = 1:n
    R = 6;  if t(k) > 3e-3 && t(k) < 7e-3, R = 3; end
    if closed
      e = Vr - y;
      ir = C*wv*e + I;
      if abs(ir) < imax, I = I + C*wv*wv/4*e*h; end
      ir = max(-imax, min(imax, ir));
      u = max(0, min(1, (y + L*wi*(ir - x))/Vin));
    else
      u = 0.5;
    end
    i(k) = x;  v(k) = y;  d(k) = u;
    x = x + h*(u*Vin - y)/L;
    y = y + h*(x - y/R)/C;
  end
end
[t, v, i, d] = run(Vin, Vr, L, C, wi, wv, imax, true);
[t, vo] = run(Vin, Vr, L, C, wi, wv, imax, false);
```

```matlab
figure('Position', [0 0 620 560])
subplot(3,1,1); plot(1e3*t, vo, 'Color', gray); hold on; plot(1e3*t, v, 'Color', blue, 'LineWidth', 2); ylabel('output (V)'); title('Load doubles at 3 ms, returns at 7 ms'); legend('fixed duty', 'controlled')
subplot(3,1,2); plot(1e3*t, i, 'Color', orange, 'LineWidth', 2); ylabel('current (A)')
subplot(3,1,3); plot(1e3*t, d, 'Color', gray); ylabel('duty'); xlabel('time (ms)')
deviation = [max(abs(vo - 12)), max(abs(v - 12))]
peakCurrent = max(i)
```

```text
deviation =

    1.2394    0.3746

peakCurrent = 4.1963
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The controlled output stays close to 12 V, returns to it exactly, and the current respects its limit.

```matlab
assert(deviation(2) < deviation(1)/2, 'better than open loop')
assert(abs(v(6900) - 12) < 0.01 && abs(v(end) - 12) < 0.01, 'no error')
assert(peakCurrent < imax*1.05, 'current limit')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

With two nested loops: a fast one that makes the inductor obey, a slower one that asks it for the current the load needs.

## Limits

- **Averaged plant**: sampling and PWM delay reduce the usable bandwidth.
- For a boost, $\omega_v$ must also stay well below the right-half-plane zero.

## Exercises

1. Proportional gain of the voltage loop in A/V?
2. Gain of the current loop in duty per ampere?
3. What happens with a short circuit?

### Solutions

```matlab
printf('1.  %.2f\n', C*wv)
printf('2.  %.3f\n', L*wi/Vin)
printf('3.  the current stops at %d A, the voltage collapses, nothing burns\n', imax)
```

```text
1.  4.15
2.  0.393
3.  the current stops at 6 A, the voltage collapses, nothing burns
```

## Summary

- Cascade control: inside fast, outside slow.

**Next:** [chapter 15.10](../10-isolated-converters/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
