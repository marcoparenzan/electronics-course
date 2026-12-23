# 12.10 The monostable

**Question.** I press a button once and want one clean pulse of a chosen length, whatever the button does afterwards. How do I get it from a 555, a resistor and a capacitor?

**You need:** [chapter 12.9](../09-inside-the-555/lesson.m.md) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md). **You get:** the pulse width $t = RC\ln 3$, derived and then checked on a simulation of the whole loop; what the trigger can and cannot do while the pulse runs; and the effect of the CONTROL pin.

## The circuit

One resistor $R$ from the supply to the capacitor node, the capacitor $C$ to ground, and that node tied to THRESHOLD and to the discharge pin. The trigger input is a separate pin, idle high.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{CC}$ | supply | 9 V |
| $R,\ C$ | timing resistor and capacitor | 10 kΩ, 10 µF |
| $v_C$ | capacitor voltage | |
| $t_p$ | pulse width | |

At rest the latch is reset, the discharge transistor conducts and holds $v_C$ at 0. A falling trigger below $\tfrac13 V_{CC}$ sets the latch: the output goes high, the transistor lets go, and $v_C$ rises through $R$ until it reaches $\tfrac23 V_{CC}$, where the latch is reset again.

```matlab
schematic({
  'terminal 0,7 @left V_{CC}'
  'wire 0,7 3,7'
  'wire 3,7 6,7'
  'wire 6,7 6,6'
  'resistor 3,7 3,4.6 R'
  'capacitor 3,4.6 3,2 C'
  'ground 3,2'
  'dot 3,4.6'
  'wire 3,4.6 5,4.6'
  'terminal 1.5,3.3 @left TRG'
  'wire 1.5,3.3 5,3.3'
  'wire 5,2 7,2'
  'wire 7,2 7,6'
  'wire 7,6 5,6'
  'wire 5,6 5,2'
  'text 6,4 555'
  'wire 6,2 6,1.5'
  'ground 6,1.5'
  'wire 7,4 8.5,4'
  'terminal 8.5,4 @right OUT'
}, 'The monostable')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

While the output is high the capacitor charges from 0 towards $V_{CC}$:

$$v_C(t) = V_{CC}\left(1 - e^{-t/RC}\right) \tag{1}$$

The pulse ends when $v_C$ reaches the upper threshold $\tfrac23 V_{CC}$:

$$1 - e^{-t_p/RC} = \tfrac23 \;\Rightarrow\; t_p = RC\ln 3 \approx 1.0986\,RC \tag{2}$$

$V_{CC}$ has disappeared: the capacitor charges towards the supply and the threshold is a fraction of the supply, so the **width does not depend on the supply**. With a voltage $v_{ctl}$ on the CONTROL pin the threshold is $v_{ctl}$, and

$$t_p = RC\ln\frac{V_{CC}}{V_{CC} - v_{ctl}} \tag{3}$$

which does depend on it. The latch is *set-dominant* in the model: while the trigger is held low the output stays high, so the width is the longer of (2) and the time the trigger stays low.

## Compute

One function simulates the whole loop of chapter 12.9 with a capacitor on the discharge pin. The trigger is described by the intervals during which it is held low. The capacitor update is the exact exponential step, so the step $\Delta t$ only limits the resolution of the edges.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vcc = 9;
function q = latch(q, thr, trg, vh, vl)
  if trg < vl
    q = 1;
  elseif thr > vh
    q = 0;
  end
end
function [t, vc, q, trg] = mono(R, C, tend, N, pulses, Vcc)
  dt = tend/N;  t = (1:N)*dt;
  vc = zeros(1, N);  q = zeros(1, N);  trg = zeros(1, N);
  v = 0;  s = 0;
  for n = 1:N
    x = Vcc;
    for k = 1:size(pulses, 1)
      if t(n) >= pulses(k, 1) && t(n) < pulses(k, 2)
        x = 0;
      end
    end
    s = latch(s, v, x, 2/3*Vcc, 1/3*Vcc);
    if s == 1
      v = v + (Vcc - v)*(1 - exp(-dt/(R*C)));
    else
      v = 0;
    end
    vc(n) = v;  q(n) = s;  trg(n) = x;
  end
end
```

### One pulse

$R = 10$ kΩ and $C = 10$ µF give $RC = 0.1$ s and, by (2), $t_p = 0.1099$ s. A trigger pulse of 10 ms starts it.

```matlab
R = 10e3;  C = 10e-6;  RC = R*C;
[t, vc, q, trg] = mono(R, C, 5*RC, 2500, [0.3*RC 0.4*RC], Vcc);
dt = t(2) - t(1);
tp = sum(q)*dt;
printf('measured %.4f s, formula %.4f s\n', tp, RC*log(3))
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(t, vc, 'Color', blue, 'LineWidth', 2); hold on
plot([0 5*RC], [6 6], 'Color', gray); plot([0 5*RC], [3 3], 'Color', gray)
ylabel('capacitor (V)'); title('The capacitor charges until it meets the upper threshold')
subplot(2,1,2); plot(t, trg, 'Color', gray); hold on; plot(t, q*Vcc, 'Color', orange, 'LineWidth', 2)
xlabel('time (s)'); ylabel('V'); legend('trigger', 'output')
```

```text
measured 0.1100 s, formula 0.1099 s
```

![Figure 2](lesson.m_images/cell-007-1.png)

### Width against $R$

The same experiment for five resistors, $C$ unchanged: the width is proportional to $R$, with the slope $C\ln 3$.

```matlab
Rs = [4.7 10 22 47 100]*1e3;
for j = 1:5
  RCj = Rs(j)*C;
  [t, vc, q, trg] = mono(Rs(j), C, 4*RCj, 2000, [0.3*RCj 0.4*RCj], Vcc);
  widths(j) = sum(q)*(t(2) - t(1));
end
for j = 1:5
  printf('%6.1f kOhm  %8.3f ms  %8.3f ms\n', Rs(j)/1e3, widths(j)*1000, Rs(j)*C*log(3)*1000)
end
figure
plot(Rs/1e3, Rs*C*log(3)*1000, 'Color', gray, 'LineWidth', 2); hold on
plot(Rs/1e3, widths*1000, 'o', 'Color', blue)
xlabel('R (kOhm)'); ylabel('pulse width (ms)'); title('Width is proportional to R'); legend('formula (2)', 'simulation')
```

```text
   4.7 kOhm    51.700 ms    51.635 ms
  10.0 kOhm   110.000 ms   109.861 ms
  22.0 kOhm   242.000 ms   241.695 ms
  47.0 kOhm   517.000 ms   516.348 ms
 100.0 kOhm  1100.000 ms  1098.612 ms
```

![Figure 3](lesson.m_images/cell-009-1.png)

### What the trigger can and cannot do

Three triggers on the same circuit: one short pulse; two short pulses, the second **during** the output; and a trigger held low for $2RC$, much longer than $t_p$.

```matlab
[t, vc, q1, trg] = mono(R, C, 4*RC, 4000, [0.3*RC 0.4*RC], Vcc);
[t, vc, q2, trg] = mono(R, C, 4*RC, 4000, [0.3*RC 0.4*RC; 0.7*RC 0.8*RC], Vcc);
[t, vc, q3, trg] = mono(R, C, 4*RC, 4000, [0.3*RC 2.0*RC], Vcc);
dt = t(2) - t(1);
wide = [sum(q1) sum(q2) sum(q3)]*dt/RC
```

```text
wide =

    1.0990    1.0990    1.7000
```

## Check

The measured widths agree with (2) within 1 %; a second trigger during the pulse changes nothing (the circuit is *not retriggerable*); and a trigger held low longer than the pulse sets the width: $2RC - 0.3RC$.

```matlab
assert(max(abs(widths./(Rs*C*log(3)) - 1)) < 0.01, '(2)')
assert(abs(wide(1) - log(3)) < 0.01, 'one pulse')
assert(abs(wide(2) - wide(1)) < 0.005, 'a second trigger changes nothing')
assert(abs(wide(3) - 1.7) < 0.01, 'a long trigger sets the width')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A falling trigger sets the latch; the capacitor then charges through $R$ and, when it reaches two thirds of the supply, resets it: one pulse of $t_p = RC\ln 3$, independent of the supply, and insensitive to further triggers while it runs.

## Limits

- The trigger must return high **before** the pulse ends, or the output stays high with it (the set-dominant latch of the model). Real parts differ; a differentiating network on the trigger is the usual cure.
- The capacitor is ideal: no leakage. An electrolytic capacitor has a large tolerance and leakage, so long widths are only as good as the capacitor.
- The discharge transistor is assumed to hold $v_C$ at exactly 0 V and to act instantly.
- Resistor and capacitor tolerances are not applied here; chapter 12.12 does it.

## Exercises

1. Choose $R$ for a pulse of 2 s with $C = 100$ µF.
2. What does (3) give for $v_{ctl} = 4$ V with $R = 10$ kΩ, $C = 10$ µF at $V_{CC} = 9$ V?
3. The supply drops from 9 V to 5 V. By how much does the width change with the CONTROL pin open, and with the CONTROL pin fixed at 4 V?

### Solutions

```matlab
printf('1.  R = %.2f kOhm\n', 2/(100e-6*log(3))/1e3)
printf('2.  %.4f s\n', RC*log(9/(9 - 4)))
printf('3.  open: 0 %%;  fixed at 4 V: %.1f %%\n', (log(5/(5 - 4))/log(9/(9 - 4)) - 1)*100)
```

```text
1.  R = 18.20 kOhm
2.  0.0588 s
3.  open: 0 %;  fixed at 4 V: 173.8 %
```

## Summary

- The monostable gives one pulse of $t_p = RC\ln 3 \approx 1.1\,RC$ after a falling trigger.
- The width does not depend on the supply when the CONTROL pin is open, because the threshold follows it.
- It ignores triggers while it runs; a trigger held low makes the pulse as long as the trigger.

**Next:** [chapter 12.11](../11-the-astable/lesson.m.md).
