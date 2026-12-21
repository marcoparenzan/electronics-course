# 12.4 Latches and flip-flops

**Question.** How can gates remember, and why must data be stable around the clock edge?

**You need:** [chapter 10.8](../../10-operational-amplifiers/08-comparators-and-the-schmitt-trigger/lesson.m.md) and [chapter 12.1](../01-boolean-algebra-and-gates/lesson.m.md). **You get:** the SR latch, the D flip-flop, metastability and setup time.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $\bar S, \bar R$ | set and reset, active low | |
| $\tau$ | gate time constant | 100 ps |
| $G$ | small-signal gain of an inverter | 5 |

```matlab
schematic({
  'terminal 0,4.5 @left S'
  'wire 0,4.5 2.5,4.5'
  'nand 4,4'
  'terminal 0,0.5 @left R'
  'wire 0,0.5 2.5,0.5'
  'nand 4,1'
  'wire 5.5,4 7,4'
  'wire 5.5,1 7,1'
  'wire 6,4 6,3'
  'wire 6,3 2,2'
  'wire 2,2 2,1.5'
  'wire 2,1.5 2.5,1.5'
  'wire 6.5,1 6.5,2'
  'wire 6.5,2 2,3'
  'wire 2,3 2,3.5'
  'wire 2,3.5 2.5,3.5'
  'terminal 7,4 @right Q'
  'terminal 7,1 @right Q_n'
}, 'SR latch: two NAND gates feeding each other (inputs active low)')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Two cross-coupled gates have **two stable states**: positive feedback, as in the Schmitt trigger.

$$Q = \overline{\bar S\, Q_n}, \qquad Q_n = \overline{\bar R\, Q} \tag{1}$$

A **D flip-flop** copies its input at the rising edge of the clock and holds it for the rest of the period. It is made of two latches in series on opposite clock levels.

If the data changes too close to the edge, the loop starts near its balance point. Model the two inverters by one variable $v$:

$$\tau\,\dot v = -v + \tanh(G v) \tag{2}$$

Near $v=0$ it grows as $e^{(G-1)t/\tau}$, so the time to decide from a start $v_0$ is about

$$t_r \approx \frac{\tau}{G-1}\ln\frac{V}{v_0} \tag{3}$$

which has no upper bound as $v_0 \to 0$: **metastability**.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
% each gate takes one time step, as a real gate takes a delay
S = [1 0 1 1 1 1 1];  R = [1 1 1 0 1 1 1];
q = 0;  qn = 1;
for k = 1:numel(S)
  for step = 1:4
    qnew = ~(S(k) & qn);  qnnew = ~(R(k) & q);
    q = double(qnew);  qn = double(qnnew);
  end
  Q(k) = q;  Qn(k) = qn;
end
table = [S; R; Q; Qn]
```

```text
table =

     1     0     1     1     1     1     1
     1     1     1     0     1     1     1
     0     1     1     0     0     0     0
     1     0     0     1     1     1     1
```

### A D flip-flop against its clock

```matlab
t = linspace(0, 6, 1200);
clk = double(mod(t, 1) >= 0.5);
d = double((t > 0.2 & t < 1.8) | (t > 3.1 & t < 3.3) | t > 4.2);
q = 0;  out = zeros(size(t));
for k = 2:numel(t)
  if clk(k) == 1 && clk(k-1) == 0
    q = d(k);
  end
  out(k) = q;
end
figure('Position', [0 0 620 520])
subplot(3,1,1); plot(t, clk, 'Color', gray); ylabel('clock'); title('The output changes only at rising edges')
subplot(3,1,2); plot(t, d, 'Color', orange, 'LineWidth', 2); ylabel('D')
subplot(3,1,3); plot(t, out, 'Color', blue, 'LineWidth', 2); ylabel('Q'); xlabel('clock periods')
```

![Figure 2](lesson.m_images/cell-008-1.png)

### Metastability

```matlab
G = 5;  tau = 100e-12;  v0 = 10.^(-1:-1:-9);
figure; hold on
for m = 1:numel(v0)
  [tt, v] = ode45(@(t, v) (-v + tanh(G*v))/tau, [0 8e-10], v0(m), odeset('RelTol', 1e-9, 'AbsTol', 1e-12));
  plot(1e12*tt, v, 'Color', blue)
  tr(m) = interp1(v(v < 0.9), tt(v < 0.9), 0.5);
end
xlabel('time (ps)'); ylabel('loop voltage'); title('The closer to balance, the later the decision')
resolve = 1e12*tr
perDecade = 1e12*diff(tr(end-3:end))
predicted = 1e12*tau/(G-1)*log(10)
```

```text
resolve =

 Columns 1 through 8

   74.1312  132.9857  190.5652  248.1306  305.6945  363.2598  420.8241  478.3864

 Column 9

  535.9510

perDecade =

   57.5643   57.5623   57.5646

predicted = 57.5646
```

![Figure 3](lesson.m_images/cell-010-1.png)

## Check

The latch holds its state when both inputs are 1; the resolution time grows by the constant step predicted by (3).

```matlab
assert(isequal(Q, [0 1 1 0 0 0 0]), 'latch')
assert(all(Qn == 1 - Q), 'complement')
assert(out(find(t >= 1.6, 1)) == 1 && out(find(t >= 3.4, 1)) == 0, 'edges only')
assert(max(abs(perDecade/predicted - 1)) < 0.02, '(3)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Feedback gives two states; the edge picks one. A change too near the edge leaves the loop near balance, and the decision can take arbitrarily long: hence setup and hold times.

## Limits

- **First reading**: the latch table starts with $Q=0$; a real latch powers up in an unknown state.
- The pulse on D between 3.1 and 3.3 is **lost**: it falls between two edges.

## Exercises

1. What happens with $\bar S = \bar R = 0$?
2. Time to resolve from $v_0 = 10^{-18}$?
3. How are asynchronous inputs protected?

### Solutions

```matlab
printf('1.  both outputs are 1; releasing both together leaves the result undefined\n')
printf('2.  about %.0f ps\n', 1e12*(tr(end) + 9*tau/(G-1)*log(10)))
printf('3.  two flip-flops in series give the first one a whole period to decide\n')
```

```text
1.  both outputs are 1; releasing both together leaves the result undefined
2.  about 1054 ps
3.  two flip-flops in series give the first one a whole period to decide
```

## Summary

- Memory is positive feedback.
- Setup and hold keep the loop away from balance.

**Next:** [chapter 12.5](../05-counters-and-state-machines/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
