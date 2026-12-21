# 6.9 Transistors in the simulator

**Question.** What must we add to the Newton solver of chapter 5.3 for a transistor?

**You need:** [chapter 5.3](../../05-diodes/03-newtons-method/lesson.m.md) and [chapter 6.1](../01-the-bipolar-transistor/lesson.m.md). **You get:** **simulator v5**: a three-terminal stamp, and the curves of 6.2 and 6.6 reproduced.

## The circuit

| Symbol | Meaning |
|---|---|
| $\mathbf i(\mathbf v)$ | currents into the three terminals |
| $\mathbf J$ | 3×3 Jacobian $\partial \mathbf i/\partial \mathbf v$ |

```matlab
schematic({
  'vsource 0,4.5 0,0 @left V_{CC}'
  'wire 0,4.5 5,4.5'
  'resistor 3,4.5 3,2 @left R_B'
  'wire 3,2 4,2'
  'npn 5,2'
  'resistor 5,4.5 5,3 R_C'
  'wire 5,1 5,0'
  'wire 0,0 5,0'
}, 'The test circuit')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

A nonlinear device with terminals $c, b, e$ gives currents $\mathbf i(\mathbf v)$. Near the guess $\mathbf v_k$:

$$\mathbf i \approx \mathbf J\,\mathbf v + (\mathbf i(\mathbf v_k) - \mathbf J\,\mathbf v_k) \tag{1}$$

Add $\mathbf J$ to the matrix in the rows and columns of the three nodes, and subtract the constant part from the right side. A diode is the 2×2 case. Each column and each row of $\mathbf J$ adds to zero: currents add to zero, and only voltage differences matter.

The Jacobian can be obtained numerically, which needs no derivative by hand:

$$J_{mn} \approx \frac{i_m(\mathbf v + h\,\mathbf e_n) - i_m(\mathbf v - h\,\mathbf e_n)}{2h} \tag{2}$$

## Compute

The transistor and its limiting on the base-emitter voltage.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
function i = bjt(v, Vt)                 % v = [vc; vb; ve]
  f = 1e-14*(exp((v(2)-v(3))/Vt) - 1);
  r = 1e-14*(exp((v(2)-v(1))/Vt) - 1);
  ic = f - 2*r;  ib = f/100 + r;
  i = [ic; ib; -ic-ib];
end
function J = jac(fun, v)
  h = 1e-6;  J = zeros(3);
  for n = 1:3
    e = zeros(3,1);  e(n) = h;
    J(:,n) = (fun(v + e) - fun(v - e))/(2*h);
  end
end
function [u, it] = newton5(G, b, nodes, dev)
  u = zeros(size(b));
  for it = 1:500
    v = zeros(3,1);
    for m = 1:3, if nodes(m) > 0, v(m) = u(nodes(m)); end, end
    J = jac(dev, v);  I = dev(v) - J*v;                 % the constant part of (1)
    M = G;  r = b;
    for m = 1:3
      if nodes(m) == 0, continue, end
      r(nodes(m)) = r(nodes(m)) - I(m);
      for n = 1:3
        if nodes(n) > 0, M(nodes(m),nodes(n)) = M(nodes(m),nodes(n)) + J(m,n); end
      end
    end
    step = M\r - u;
    dvb = 0;  if nodes(2) > 0, dvb = abs(step(nodes(2))); end
    if nodes(1) > 0 && nodes(2) > 0
      wanted = u(nodes(2)) + step(nodes(2)) - u(nodes(1)) - step(nodes(1));       % base-collector voltage
      if wanted > 0.3, dvb = max(dvb, abs(step(nodes(2)) - step(nodes(1)))); end
    end
    u = u + step*min(1, 0.1/max(dvb, 1e-12));           % shorten the whole step: junctions move at most 0.1 V
    if max(abs(step)) < 1e-9, return, end
  end
  error('newton5 does not converge')
end

% nodes: 1 supply, 2 base, 3 collector; unknown 4 is the source current. Start the sources at full value.
RB = 1e6;  RC = 4.7e3;
G = [ 1/RB+1/RC  -1/RB   -1/RC   1
     -1/RB        1/RB    0      0
     -1/RC        0       1/RC   0
      1           0       0      0];
b = [0; 0; 0; 10];
```

```matlab
[u, it] = newton5(G, b, [3 2 0], @(v) bjt(v, Vt));
printf('base %.4f V, collector %.4f V after %d iterations\n', u(2), u(3), it)
```

```text
base 0.6530 V, collector 5.6069 V after 14 iterations
```

### The output curves of chapter 6.2 again

```matlab
vce = linspace(0, 8, 81);  figure; hold on
for ib = (10:10:50)*1e-6
  ic = zeros(size(vce));
  for j = 1:numel(vce)
    r = circuit_dc({sprintf('I1 0 b %.12g', ib), sprintf('V1 c 0 %.12g', vce(j)), 'Q1 c b 0 npn va=80'});
    ic(j) = cur(r, 'Q1');
  end
  plot(vce, 1e3*ic, 'Color', blue, 'LineWidth', 1.5)
end
xlabel('collector-emitter voltage (V)'); ylabel('collector current (mA)'); title('The library solver: curves with Early effect')
```

![Figure 2](lesson.m_images/cell-009-1.png)

## Check

The library solver on the same circuit; the Jacobian rows and columns add to zero.

```matlab
r = circuit_dc({'V1 s 0 10', 'R1 s b 1meg', 'R2 s c 4.7k', 'Q1 c b 0 npn bf=100 br=1'});
assert(abs(at(r,'b') - u(2)) < 1e-6 && abs(at(r,'c') - u(3)) < 1e-5, 'library')
J = jac(@(v) bjt(v, Vt), [5; 0.65; 0]);
assert(max(abs(sum(J,1))) < 1e-6 && max(abs(sum(J,2))) < 1e-6, 'sums')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A function for the three currents, their Jacobian, and the same loop. Limiting is what needs care; a MOSFET needs only another function.

## Limits

- **Numerical derivatives** cost more evaluations and lose a few digits.
- **Real simulators** have far richer device models (charges, temperature, breakdown).

## Exercises

1. $g_m$ read from the Jacobian at 0.65 V.
2. Replace the function with a MOSFET square law: what changes elsewhere?
3. How many iterations if the base resistor is 100 kΩ?

### Solutions

```matlab
printf('1.  %.2f mA/V\n', 1e3*J(1,2))
printf('2.  only the function: the gate current is zero\n')
G2 = G;  G2(1,1) = 1/1e5 + 1/RC;  G2(1,2) = -1/1e5;  G2(2,1) = -1/1e5;  G2(2,2) = 1/1e5;
[u2, n2] = newton5(G2, b, [3 2 0], @(v) bjt(v, Vt));
printf('3.  %d iterations, collector %.3f V (saturated)\n', n2, u2(3))
r = circuit_dc({'V1 s 0 10', 'R1 s b 100k', 'R2 s c 4.7k', 'Q1 c b 0 npn bf=100 br=1'});
assert(abs(at(r,'c') - u2(3)) < 1e-5, 'saturated solution')
```

```text
1.  32.14 mA/V
2.  only the function: the gate current is zero
3.  19 iterations, collector 0.089 V (saturated)
```

## Summary

- A device is a current function plus its Jacobian.
- The simulator of part 1, with a loop around it, now handles transistors.

**End of part 6.** Part 7 builds amplifiers.

**Further reading** (not consulted while writing this lesson). Texts on circuit simulation.
