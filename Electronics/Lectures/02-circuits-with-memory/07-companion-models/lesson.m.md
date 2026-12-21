# 2.7 Capacitors and inductors as companion models

**Question.** The simulator of chapter 1.8 solves circuits of resistors and sources. How do we teach it capacitors and inductors with almost no new code?

**You need:** [chapter 1.8](../../01-circuits-constant-in-time/08-modified-nodal-analysis/lesson.m.md) (modified nodal analysis) and [chapter 2.6](../06-integrating-in-time/lesson.m.md) (the trapezoidal rule). **You get:** simulator v2, which computes transients.

## The circuit

The test circuit is a series RLC with the step of chapter 2.5.

| Symbol | Meaning |
|---|---|
| $h$ | time step |
| $v_n,\ i_n$ | voltage and current of a part at step $n$ |
| $G_c,\ I_c$ | conductance and source that replace a capacitor |
| $R_c,\ E_c$ | resistance and source that replace an inductor |

```matlab
schematic({
  'vsource 0,3 0,0 @left V'
  'resistor 0,3 2,3 R'
  'inductor 2,3 4,3 L'
  'capacitor 4,3 4,0 C'
  'wire 4,0 0,0'
}, 'The test circuit')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

```matlab
schematic({
  'resistor 0,3 0,0 @left G_c'
  'wire 0,3 2,3'
  'isource 2,0 2,3 I_c'
  'wire 2,0 0,0'
  'current 0,4 0,3 i'
}, 'The companion of a capacitor')
```

![Figure 2](lesson.m_images/cell-003-1.svg)

## Equations

### The capacitor at one step

Apply the trapezoidal rule to $i = C\,dv/dt$ between steps $n$ and $n+1$:

$$v_{n+1} - v_n = \frac{h}{2C}\,(i_n + i_{n+1})$$

Solve for the new current:

$$i_{n+1} = \underbrace{\frac{2C}{h}}_{G_c}\,v_{n+1} - \underbrace{\left(\frac{2C}{h}\,v_n + i_n\right)}_{I_c} \tag{1}$$

At step $n+1$ this is a **resistor in parallel with a current source**, and the source holds only old values: the memory of the capacitor. This is its **companion model**.

### The inductor

The same on $v = L\,di/dt$:

$$v_{n+1} = \underbrace{\frac{2L}{h}}_{R_c}\,i_{n+1} - \underbrace{\left(\frac{2L}{h}\,i_n + v_n\right)}_{E_c} \tag{2}$$

A resistor in series with a voltage source. We keep the current as an unknown, as for a voltage source, so the row reads $v_a - v_b - R_c\,i = -E_c$.

### The algorithm

1. Build the matrix **once**: the conductances of the resistors and of the capacitors, $-R_c$ in the rows of the inductors.
2. At each step fill the right side from the sources and from $I_c$, $E_c$.
3. Solve; compute the currents of the capacitors from (1); go on.

Nothing else is needed. The part of chapter 1.8 that stamps is unchanged.

### The start

Formulas (1) and (2) need $v_n$ **and** $i_n$, so before the first step we need both for every part, just after the sources have jumped. A capacitor still has its voltage (here zero) and an inductor its current (zero); the rest is not zero. In our test circuit the inductor carries no current, so it has all the 5 V across it at $0^+$. Forget this, and the whole simulation is slightly wrong.

A simple way to find the state at $0^+$: take **one backward Euler step a million times shorter** than the others, $h_0$. In so short a time capacitors and inductors have no time to change, and everything else takes its value. Backward Euler replaces a capacitor by $G = C/h_0$ with the source $G\,v_{old}$, and an inductor by $R = L/h_0$ with $E = R\,i_{old}$; here the old values are zero.

## Compute

### The simulator

The netlist is as in chapter 1.8, with two new letters. A source value written `step` jumps from 0 to that value at time 0.

```matlab
function r = transient(lines, h, tend)
  parts = {};  nodes = {};  kept = {};
  for k = 1:numel(lines)
    w = strsplit(lines{k}, ' ');
    p.name = w{1};  p.kind = upper(w{1}(1));  p.a = w{2};  p.b = w{3};  p.value = str2double(w{4});
    parts{k} = p;
    for n = {p.a, p.b}
      if ~strcmp(n{1}, '0') && ~any(strcmp(n{1}, nodes)), nodes{end+1} = n{1}; end
    end
    if any(p.kind == 'VL'), kept{end+1} = p.name; end
  end
  nn = numel(nodes);  size_ = nn + numel(kept);  ground = size_ + 1;
  names = [nodes, {'0'}];  rows = [1:nn, ground];
  at = @(n) rows(strcmp(n, names));

  M = zeros(ground);                                % the matrix, built once
  for k = 1:numel(parts)
    p = parts{k};  ab = [at(p.a), at(p.b)];  x = p.value;
    switch p.kind
      case 'R', M(ab, ab) = M(ab, ab) + [1 -1; -1 1]/x;
      case 'C', M(ab, ab) = M(ab, ab) + [1 -1; -1 1]*(2*x/h);                      % (1)
      case {'V', 'L'}
        j = nn + find(strcmp(p.name, kept));
        M(ab, j) = M(ab, j) + [1; -1];
        M(j, ab) = M(j, ab) + [1 -1];
        if p.kind == 'L', M(j, j) = -2*x/h; end                                    % (2)
    end
  end
  K = inv(M(1:size_, 1:size_));

  h0 = h*1e-6;  M0 = M;                             % one tiny backward Euler step
  for k = 1:numel(parts)
    p = parts{k};  ab = [at(p.a), at(p.b)];  x = p.value;
    if p.kind == 'C', M0(ab, ab) = M0(ab, ab) + [1 -1; -1 1]*(x/h0 - 2*x/h); end
    if p.kind == 'L', j = nn + find(strcmp(p.name, kept));  M0(j, j) = -x/h0; end
  end
  z = zeros(ground, 1);
  for k = 1:numel(parts)
    if parts{k}.kind == 'V', z(nn + find(strcmp(parts{k}.name, kept))) = parts{k}.value; end
  end
  u0 = [M0(1:size_, 1:size_) \ z(1:size_); 0];

  N = round(tend/h);
  r.t = (0:N)*h;  r.nodes = nodes;
  v = zeros(numel(parts), 1);  i = v;               % state of every part at 0+
  for k = 1:numel(parts)
    p = parts{k};  x = p.value;
    v(k) = u0(at(p.a)) - u0(at(p.b));
    switch p.kind
      case 'R', i(k) = v(k)/x;
      case 'C', i(k) = x/h0*v(k);
      case {'V', 'L'}, i(k) = u0(nn + find(strcmp(p.name, kept)));
    end
  end
  r.v = zeros(nn, N+1);  r.v(:, 1) = u0(1:nn);
  for step = 1:N
    z = zeros(ground, 1);
    for k = 1:numel(parts)
      p = parts{k};  ab = [at(p.a), at(p.b)];  x = p.value;
      switch p.kind
        case 'V', z(nn + find(strcmp(p.name, kept))) = x;
        case 'C', z(ab) = z(ab) + [1; -1]*(2*x/h*v(k) + i(k));                     % (1)
        case 'L', z(nn + find(strcmp(p.name, kept))) = -(2*x/h*i(k) + v(k));       % (2)
      end
    end
    u = [K * z(1:size_); 0];
    for k = 1:numel(parts)
      p = parts{k};  x = p.value;
      vnew = u(at(p.a)) - u(at(p.b));
      switch p.kind
        case 'R', i(k) = vnew/x;
        case 'C', i(k) = 2*x/h*(vnew - v(k)) - i(k);                               % (1)
        case {'V', 'L'}, i(k) = u(nn + find(strcmp(p.name, kept)));
      end
      v(k) = vnew;
    end
    r.v(:, step+1) = u(1:nn);
  end
end
```

```matlab
circuit = {'V1 a 0 5', 'R1 a b 0.3', 'L1 b c 1e-6', 'C1 c 0 10e-6'};
r = transient(circuit, 1e-7, 60e-6);
out = r.v(strcmp('c', r.nodes), :);

figure; hold on
plot(1e6*r.t, out, 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
plot([0 60], [5 5], 'k:')
xlabel('time (us)'); ylabel('voltage on the capacitor (V)'); title('Simulator v2: series RLC')
```

![Figure 3](lesson.m_images/cell-007-1.png)

## Check

A step of 0.1 µs against a period of about 20 µs. Three tests.

**1. The formula** of chapter 2.5. **2. The library** `circuit_tran`, written separately from the same method: the two must agree closely: they differ only in how they find the state at $0^+$. **3. Order:** halving the step must divide the error by four.

```matlab
w0 = 1/sqrt(1e-6*10e-6);  z = 0.3/2*sqrt(10e-6/1e-6);  wd = w0*sqrt(1 - z^2);
exact = @(t) 5*(1 - exp(-z*w0*t) .* (cos(wd*t) + z/sqrt(1 - z^2)*sin(wd*t)));

lib = circuit_tran({'V1 a 0 step(0,5,0)', 'R1 a b 0.3', 'L1 b c 1u', 'C1 c 0 10u'}, 1e-7, 60e-6);
other = lib.v(strcmp('c', lib.nodes), :);
printf('difference from the library: %.1e V\n', max(abs(out - other)))
assert(max(abs(out - other)) < 1e-5, 'our simulator and the library differ')

err = zeros(1, 3);
steps = [2e-7 1e-7 5e-8];
for k = 1:3
  s = transient(circuit, steps(k), 60e-6);
  err(k) = max(abs(s.v(strcmp('c', s.nodes), :) - exact(s.t)));
end
err
ratios = err(1:2) ./ err(2:3)
assert(all(abs(ratios - 4) < 0.3), 'order two')
disp('all checks passed')
```

```text
difference from the library: 8.9e-08 V
err =

    0.0011    0.0003    0.0001

ratios =

    4.0009    4.0013

all checks passed
```

### Answer

Replace each capacitor and inductor by a resistor and a source that depend on the step and on the past. The resistor goes in the matrix, the source on the right side. Fifty lines, and the simulator follows the ringing circuit to within a millivolt.

### A circuit we could not solve by hand

Three RC sections in a row, the start of a filter, excited by a step. The library takes `pulse` and `sin` sources as well.

```matlab
ladder = circuit_tran({'V1 in 0 pulse(0,5,0,5m,10m)', 'R1 in a 1k', 'C1 a 0 100n', 'R2 a b 10k', 'C2 b 0 100n', 'R3 b c 100k', 'C3 c 0 100n'}, 20e-6, 30e-3);
figure; hold on
names = {'in', 'a', 'b', 'c'};
colors = [0.6 0.6 0.6; 0.165 0.471 0.839; 0.922 0.408 0.204; 0 0 0];
for k = 1:4
  plot(1000*ladder.t, ladder.v(strcmp(names{k}, ladder.nodes), :), 'Color', colors(k,:), 'LineWidth', 1.5)
end
legend('input', 'after 1st', 'after 2nd', 'after 3rd')
xlabel('time (ms)'); ylabel('voltage (V)'); title('A square wave through three RC sections')
```

![Figure 4](lesson.m_images/cell-011-1.png)

Each section slows the signal down more. Which frequencies survive is the subject of part 4.

## Limits

- **The matrix depends on the step.** Changing it means factoring again.
- **Only linear parts.** Diodes need an iteration at every step (chapter 5.3).
- **The trapezoidal rule rings on jumps** (chapter 2.6). The library offers `'euler'` for comparison.
- **Sources jump between samples**: the edge of a pulse is placed on the grid of the step.

## Exercises

1. Compute $G_c$ for 1 µF with a step of 1 µs.
2. Simulate an RL circuit, 5 V, 100 Ω, 10 mH, and compare the current at 100 µs with the formula of chapter 2.4. Use the library.
3. Add a second capacitor in parallel with the first in the test circuit and check that the ringing slows down.

### Solutions

```matlab
printf('1.  %g S\n', 2*1e-6/1e-6)
s = circuit_tran({'V1 a 0 step(0,5,0)', 'R1 a b 100', 'L1 b 0 10m'}, 1e-6, 100e-6);
printf('2.  %.4f mA, formula %.4f mA\n', 1000*s.current(strcmp('L1', s.names), end), 1000*0.05*(1 - exp(-1)))
two = transient([circuit, {'C2 c 0 10e-6'}], 1e-7, 60e-6);
v2 = two.v(strcmp('c', two.nodes), :);
[~, a] = max(out);  [~, b] = max(v2);
printf('3.  first peak at %.1f us instead of %.1f us\n', 1e6*two.t(b), 1e6*r.t(a))
```

```text
1.  2 S
2.  31.6062 mA, formula 31.6060 mA
3.  first peak at 18.9 us instead of 11.3 us
```

## Summary

- One trapezoidal step turns C into a conductance with a current source, and L into a resistance with a voltage source.
- The matrix is built once; only the right side changes.
- The suite's `circuit_tran` does the same and gives the same numbers.

**End of part 2.** Part 3 treats sine waves, where all of this becomes algebra with complex numbers.

**Further reading** (not consulted while writing this lesson). Companion models are the method of the SPICE family of simulators; the derivation and code are written for this lesson.
