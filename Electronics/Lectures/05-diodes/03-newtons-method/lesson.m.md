# 5.3 Newton's method

**Question.** The nodal equations of chapter 1.8 were linear. With diodes they are not. How does a simulator solve them, and why does it sometimes fail?

**You need:** [chapter 5.2](../02-the-diode-equation-and-the-load-line/lesson.m.md) and [chapter 1.8](../../01-circuits-constant-in-time/08-modified-nodal-analysis/lesson.m.md). **You get:** Newton's method, the companion model of a diode, voltage limiting, and **simulator v4**.

## The circuit

| Symbol | Meaning |
|---|---|
| $v_k$ | voltage guess at iteration $k$ |
| $g_k, I_k$ | companion conductance and source |

```matlab
schematic({
  'vsource 0,3 0,0 @left V'
  'resistor 0,3 3,3 R_1'
  'diode 3,3 3,0 D_1'
  'resistor 3,3 6,3 R_2'
  'diode 6,3 6,0 D_2'
  'wire 0,0 6,0'
}, 'Two diodes, two resistors')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Newton

To solve $f(v) = 0$, replace $f$ near the guess $v_k$ by its tangent and solve that:

$$v_{k+1} = v_k - \frac{f(v_k)}{f'(v_k)} \tag{1}$$

Close to the solution the number of correct digits **doubles** at each step.

### For a circuit: the companion model

The tangent of the diode law at $v_k$ is a straight line

$$i \approx g_k v + I_k, \qquad g_k = \frac{I_S}{V_t}e^{v_k/V_t}, \qquad I_k = i(v_k) - g_k v_k \tag{2}$$

that is, a **conductance with a current source**. Stamp them into the matrix, solve the linear circuit, take the new voltages, repeat. Newton's method on a circuit is a sequence of ordinary nodal analyses.

### Why it fails

The exponential is very asymmetric. From $v = 0$ the tangent is nearly flat, so the first step jumps to almost the whole supply voltage, where the current is astronomically large. Coming back takes about $V_t$ per step.

### Limiting

Simulators do not trust a large step upwards: above the knee they move along the logarithm instead,

$$v_{new} = v_k + V_t\ln\!\left(1 + \frac{v_{wanted}-v_k}{V_t}\right) \tag{3}$$

## Compute

First one diode, with and without (3).

```matlab
V = 5;  R = 1e3;  Is = 1e-14;  Vt = 8.617333262e-5*300;
f  = @(v) Is*(exp(v/Vt) - 1) - (V - v)/R;
df = @(v) Is/Vt*exp(v/Vt) + 1/R;
critical = Vt*log(Vt/(sqrt(2)*Is));

function v = limit(wanted, old, Vt, critical)
  v = wanted;
  if wanted > critical && abs(wanted - old) > 2*Vt
    if old > 0
      v = old + Vt*log(max(1 + (wanted - old)/Vt, 1e-9));
    else
      v = Vt*log(wanted/Vt);
    end
  end
end

v = 0;  plain = [];
for k = 1:300
  step = f(v)/df(v);  v = v - step;  plain(k) = v;
  if abs(step) < 1e-9, break, end
end
v = 0;  limited = [];
for k = 1:300
  new = limit(v - f(v)/df(v), v, Vt, critical);
  step = new - v;  v = new;  limited(k) = v;
  if abs(step) < 1e-9, break, end
end
printf('plain Newton: %d iterations;  with limiting: %d\n', numel(plain), numel(limited))
```

```text
plain Newton: 173 iterations;  with limiting: 12
```

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure; hold on
plot(1:numel(plain), plain, 'Color', orange, 'LineWidth', 2)
plot(1:numel(limited), limited, 'o-', 'Color', blue, 'LineWidth', 2)
legend('plain', 'limited', 'Location', 'northeast'); xlabel('iteration'); ylabel('diode voltage (V)'); title('The same equation, two behaviours')
```

![Figure 2](lesson.m_images/cell-006-1.png)

### Simulator v4

Unknowns: node voltages and source currents. `G` and `b` hold the linear parts; each row of `D` is a diode, anode and cathode node (0 is ground).

```matlab
function [u, history] = newton4(G, b, D, Is, Vt)
  critical = Vt*log(Vt/(sqrt(2)*Is));
  u = zeros(size(b));  vd = zeros(1, size(D,1));  history = [];
  for it = 1:100
    M = G;  r = b;
    for k = 1:size(D,1)                                   % stamp the companions (2)
      g = Is/Vt*exp(vd(k)/Vt);  I = Is*(exp(vd(k)/Vt) - 1) - g*vd(k);
      e = zeros(size(b));
      if D(k,1) > 0, e(D(k,1)) = 1; end
      if D(k,2) > 0, e(D(k,2)) = -1; end
      M = M + g*e*e';  r = r - I*e;
    end
    new = M\r;  before = vd;
    for k = 1:size(D,1)
      a = 0;  c = 0;
      if D(k,1) > 0, a = new(D(k,1)); end
      if D(k,2) > 0, c = new(D(k,2)); end
      vd(k) = limit(a - c, vd(k), Vt, critical);
    end
    history(it) = norm([new - u; (vd - before)']);  u = new;
    if history(it) < 1e-9, return, end
  end
  error('newton4 does not converge')
end

% nodes: 1 = supply, 2 = first diode, 3 = second diode; 4th unknown = source current
g1 = 1/1e3;  g2 = 1/470;
G = [ g1   -g1      0    1
     -g1  g1+g2   -g2    0
      0    -g2     g2    0
      1     0       0    0];
b = [0; 0; 0; 5];
[u, history] = newton4(G, b, [2 0; 3 0], Is, Vt);
printf('nodes: %.5f V, %.5f V after %d iterations\n', u(2), u(3), numel(history))
```

```text
nodes: 0.69148 V, 0.60961 V after 12 iterations
```

```matlab
figure; semilogy(history(history > 0), 'o-', 'Color', blue, 'LineWidth', 2)
xlabel('iteration'); ylabel('size of the step'); title('Quadratic convergence at the end')
```

![Figure 3](lesson.m_images/cell-009-1.png)

## Check

The library solver must agree; and Kirchhoff's current law must hold at the middle node with the exact diode law.

```matlab
r = circuit_dc({'V1 a 0 5', 'R1 a x 1k', 'D1 x 0', 'R2 x y 470', 'D2 y 0'});
assert(abs(r.v(strcmp('x', r.nodes)) - u(2)) < 1e-6, 'node x')
assert(abs(r.v(strcmp('y', r.nodes)) - u(3)) < 1e-6, 'node y')
kcl = (5 - u(2))*g1 - Is*(exp(u(2)/Vt) - 1) - (u(2) - u(3))*g2;
assert(abs(kcl) < 1e-9, 'KCL')
assert(abs(plain(end) - limited(end)) < 1e-9, 'same root')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

By a sequence of linear circuits. It fails, or crawls, when a tangent step lands far up the exponential; limiting the step, and if necessary raising the sources gradually, cures most cases.

## Limits

- **Newton needs a reasonable start**; some circuits have several solutions (chapter 12.4).
- **A circuit node held only by reverse-biased diodes** is badly determined; simulators add a tiny conductance.
- **Discontinuous models** (ideal switches) defeat the method and need other techniques (chapter 15.7).

## Exercises

1. Newton for $x^2 = 2$ from $x = 1$: the first three guesses.
2. The companion model of our diode at 0.6 V.
3. Solve a diode in series with a second diode and 1 kΩ on 5 V with `circuit_dc`.

### Solutions

```matlab
x = 1;
for k = 1:3, x = x - (x^2 - 2)/(2*x); printf('1.  %.8f\n', x), end
g = Is/Vt*exp(0.6/Vt);
printf('2.  g = %.4f mS, source %.4f mA\n', 1000*g, 1000*(Is*(exp(0.6/Vt)-1) - g*0.6))
r = circuit_dc({'V1 a 0 5', 'R1 a b 1k', 'D1 b c', 'D2 c 0'});
printf('3.  %.3f mA\n', 1000*r.current(strcmp('D1', r.names)))
```

```text
1.  1.50000000
1.  1.41666667
1.  1.41421569
2.  g = 4.6458 mS, source -2.6674 mA
3.  3.624 mA
```

## Summary

- Newton: solve the tangent, repeat.
- A diode becomes a conductance plus a source at each step.
- Limit the voltage steps.

**Next:** [chapter 5.4](../04-rectifiers/lesson.m.md) puts diodes to work on alternating current.

**Further reading** (not consulted while writing this lesson). Texts on the numerical methods of circuit simulation, for instance on SPICE.
