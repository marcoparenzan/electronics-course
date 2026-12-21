# 3.4 AC analysis

**Question.** A loudspeaker box has a woofer for low notes and a tweeter for high ones. A network of a coil and a capacitor sends each to the right place. At which frequency do they share equally?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) (impedance) and [chapter 1.7](../../01-circuits-constant-in-time/07-nodal-analysis/lesson.m.md) (nodal analysis). **You get:** simulator v3, which computes a circuit at every frequency.

## The circuit

A first-order crossover. The loudspeakers are taken as 8 Ω resistors, which they are only roughly.

| Symbol | Meaning | Value |
|---|---|---|
| $L$ | coil in series with the woofer | 1 mH |
| $C$ | capacitor in series with the tweeter | 15.6 µF |
| $R$ | each loudspeaker | 8 Ω |

```matlab
schematic({
  'acsource 0,3 0,0 @left V'
  'wire 0,3 3,3'
  'inductor 3,3 6,3 L'
  'resistor 6,3 6,0 woofer'
  'capacitor 3,3 3,1.5 @left C'
  'resistor 3,1.5 3,0 @left tweeter'
  'wire 6,0 0,0'
}, 'A two-way crossover')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### The complex system

For each frequency the nodal equations of chapter 1.7 are written with admittances:

$$Y_R = \frac1R, \qquad Y_C = j\omega C, \qquad Y_L = \frac{1}{j\omega L}$$

A branch of admittance $Y$ stamps the four numbers $\pm Y$. A voltage source adds its current as an unknown, as in chapter 1.8. The result is $\mathbf{M}(\omega)\,\mathbf{u} = \mathbf{z}$, a complex linear system to be solved once per frequency.

### The inductor as an unknown current

$Y_L$ is infinite at $\omega = 0$. As in the transient, keep the inductor's current as an unknown: the row reads $v_a - v_b - j\omega L\,i = 0$. It works also at DC.

### The crossover by hand

Each path is a divider. For the woofer and tweeter:

$$H_w = \frac{R}{R + j\omega L} = \frac{1}{1 + j\omega L/R}, \qquad H_t = \frac{R}{R + 1/(j\omega C)} = \frac{j\omega RC}{1 + j\omega RC} \tag{1}$$

The two powers are equal when $\lvert H_w\rvert = \lvert H_t\rvert$. With $\omega_L = R/L$ and $\omega_C = 1/(RC)$, choose $\omega_L = \omega_C = \omega_x$. Then

$$\lvert H_w\rvert^2 = \lvert H_t\rvert^2 = \tfrac12 \quad\text{at}\quad \omega = \omega_x = \frac{R}{L} = \frac{1}{RC} \tag{2}$$

and $C = L/R^2$.

## Compute

### The simulator

The same parts as in chapter 1.8, with `C` and `L`; the output is a matrix of node voltages, one column per frequency.

```matlab
function r = ac_solve(lines, f)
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
  nn = numel(nodes);  sz = nn + numel(kept);
  names = [nodes, {'0'}];  rows = [1:nn, sz + 1];
  at = @(n) rows(strcmp(n, names));
  r.nodes = nodes;  r.f = f;  r.v = zeros(nn, numel(f));
  for q = 1:numel(f)
    w = 2*pi*f(q);
    M = zeros(sz + 1);  z = zeros(sz + 1, 1);
    for k = 1:numel(parts)
      p = parts{k};  ab = [at(p.a), at(p.b)];  x = p.value;
      switch p.kind
        case 'R', M(ab, ab) = M(ab, ab) + [1 -1; -1 1]/x;
        case 'C', M(ab, ab) = M(ab, ab) + [1 -1; -1 1]*(1j*w*x);
        case {'V', 'L'}
          j = nn + find(strcmp(p.name, kept));
          M(ab, j) = M(ab, j) + [1; -1];
          M(j, ab) = M(j, ab) + [1 -1];
          if p.kind == 'L', M(j, j) = -1j*w*x; else, z(j) = x; end
      end
    end
    u = M(1:sz, 1:sz) \ z(1:sz);
    r.v(:, q) = u(1:nn);
  end
end
```

```matlab
R = 8;  L = 1e-3;  C = L/R^2
fx = R/(2*pi*L)                                   % (2), Hz
box = {'V1 in 0 1', 'L1 in w 1e-3', 'Rw w 0 8', sprintf('C1 in t %.10g', C), 'Rt t 0 8'};
f = logspace(log10(20), log10(20000), 301);
r = ac_solve(box, f);
woofer  = r.v(strcmp('w', r.nodes), :);
tweeter = r.v(strcmp('t', r.nodes), :);
```

```text
C = 1.5625e-05
fx = 1.2732e+03
```

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure('Position', [0 0 620 560])
subplot(2,1,1); hold on
semilogx(f, abs(woofer), 'Color', blue, 'LineWidth', 2)
semilogx(f, abs(tweeter), 'Color', orange, 'LineWidth', 2)
semilogx([fx fx], [0 1], 'k:')
legend('woofer', 'tweeter'); ylabel('amplitude (V)'); title('The crossover, 1 V in')
subplot(2,1,2)
semilogx(f, angle(woofer)*180/pi, 'Color', blue, 'LineWidth', 2)
hold on
semilogx(f, angle(tweeter)*180/pi, 'Color', orange, 'LineWidth', 2)
ylabel('phase (degrees)'); xlabel('frequency (Hz)')
```

![Figure 2](lesson.m_images/cell-007-1.png)

## Check

**First:** formulas (1). **Second:** the library `circuit_ac`. **Third:** the two halves split the power of the input evenly at $f_x$.

```matlab
w = 2*pi*f;
Hw = 1./(1 + 1j*w*L/R);  Ht = 1j*w*R*C./(1 + 1j*w*R*C);
assert(max(abs(woofer - Hw)) < 1e-12 && max(abs(tweeter - Ht)) < 1e-12, 'formulas')

lib = circuit_ac({'V1 in 0 1', 'L1 in w 1m', 'R1 w 0 8', sprintf('C1 in t %.10g', C), 'R2 t 0 8'}, f);
assert(max(abs(lib.v(strcmp('w', lib.nodes), :) - woofer)) < 1e-12, 'library')

atx = ac_solve(box, fx);
a = abs(atx.v(strcmp('w', atx.nodes)));  b = abs(atx.v(strcmp('t', atx.nodes)));
assert(abs(a - 1/sqrt(2)) < 1e-9 && abs(b - 1/sqrt(2)) < 1e-9, 'half power')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

At 1273 Hz, where each loudspeaker gets half of the power. Below it the woofer dominates, above it the tweeter.

Note a pleasant accident of this network: the two voltages add back to the input, $H_w + H_t = 1$, although 90 degrees apart at the crossover.

## Limits

- **A loudspeaker is not a resistor**: its impedance changes with frequency (chapter 14.5).
- **One coil and one capacitor give a gentle slope**; steeper ones use more parts (chapter 11.2).
- **A solver for one frequency at a time** is simple and exact; only linear circuits (chapter 5.3 does otherwise).

## Exercises

1. Which $L$ and $C$ put the crossover at 3 kHz with 8 Ω?
2. Verify that $H_w + H_t = 1$ at 500 Hz.
3. What is the input impedance of the box at the crossover?

### Solutions

```matlab
printf('1.  L = %.3f mH, C = %.2f uF\n', 1000*8/(2*pi*3000), 1e6/(2*pi*3000*8))
q = ac_solve(box, 500);
printf('2.  |Hw + Ht - 1| = %.1e\n', abs(q.v(strcmp('w', q.nodes)) + q.v(strcmp('t', q.nodes)) - 1))
s = 1j*2*pi*fx;
Zin = 1/(1/(8 + s*L) + 1/(8 + 1/(s*C)));
printf('3.  %.2f ohm at %.1f degrees: the same resistance at all frequencies\n', abs(Zin), angle(Zin)*180/pi)
```

```text
1.  L = 0.424 mH, C = 6.63 uF
2.  |Hw + Ht - 1| = 0.0e+00
3.  8.00 ohm at 0.0 degrees: the same resistance at all frequencies
```

## Summary

- AC analysis is nodal analysis with complex admittances, once per frequency.
- A crossover splits the spectrum between two dividers.
- The library's `circuit_ac` does the same.

**Next:** [chapter 3.5](../05-power-in-ac/lesson.m.md) counts the energy, when voltage and current are not in step.

**Further reading** (not consulted while writing this lesson). The method is that of the SPICE family of simulators. The loudspeaker values are round numbers chosen for this lesson.
