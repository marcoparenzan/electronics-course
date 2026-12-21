# 15.7 Simulating switched circuits

**Question.** How can a simulation be exact when the circuit changes at unknown instants?

**You need:** [chapter 2.7](../../02-circuits-with-memory/07-companion-models/lesson.m.md) and [chapter 15.5](../05-discontinuous-conduction/lesson.m.md). **You get:** one linear circuit per switch state, exact solutions joined at exact instants.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| circuit | buck with diode | 24 V, D = 0.4 |
| $L, C, R$ | | 20 µH, 5 µF, 100 Ω |
| $f$ | | 100 kHz |

## Equations

With ideal switches the circuit is **linear between events**: $\dot x = A_qx + b_q$ in configuration $q$. Its solution is exact,

$$x(t_0 + h) = e^{A_qh}x(t_0) + \int_0^h e^{A_q\tau}b_q\,d\tau \tag{1}$$

Events are of two kinds: **commanded** ones (the clock turns the switch on and off), known in advance, and **state** ones (the diode current reaches zero), to be found: solve $i_L(t_0 + h) = 0$ for $h$.

The alternative, small fixed steps, misses the event by up to one step.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Vin = 24;  D = 0.4;  L = 20e-6;  C = 5e-6;  R = 100;  T = 10e-6;
A = [0 -1/L; 1/C -1/(R*C)];
% the three configurations, each as an augmented matrix
Mon = [A [Vin/L; 0]; 0 0 0];  Moff = [A [0; 0]; 0 0 0];  Midle = [0 0 0; 0 -1/(R*C) 0; 0 0 0];
adv = @(x, M, h) expm(M*h)*x;
```

```matlab
function [x, h0, th, ih] = period(x, Mon, Moff, Midle, D, T)
  x = expm(Mon*D*T)*x;                      % switch closed
  rest = (1 - D)*T;
  xe = expm(Moff*rest)*x;
  if xe(1) >= 0
    x = xe;  h0 = rest;
  else
    h0 = fzero(@(h) [1 0 0]*(expm(Moff*h)*x), [0 rest]);   % the diode stops conducting
    x = expm(Moff*h0)*x;  x(1) = 0;
    x = expm(Midle*(rest - h0))*x;
  end
end
x = [0; D*Vin; 1];
for k = 1:1200
  [x, h0] = period(x, Mon, Moff, Midle, D, T);
end
exact = x(2)
conductionTime = h0
```

```text
exact = 19.8563
conductionTime = 8.2015e-07
```

### Fixed steps for comparison

```matlab
Aon = expm(Mon*D*T);  steps = [10 30 100 300 1000];
for m = 1:numel(steps)
  n = steps(m);  h = (1-D)*T/n;  Ms = expm(Moff*h);  y = x;
  % one period from the exact steady state, clamping the current at each step
  y = Aon*y;
  for j = 1:n
    if y(1) == 0, y = expm(Midle*h)*y; else, y = Ms*y; if y(1) < 0, y(1) = 0; end, end
  end
  err(m) = abs(y(2) - x(2));
end
[xx] = period(x, Mon, Moff, Midle, D, T);  err = abs(err);
table = [steps; err]
```

```text
table =

   1.0e+03 *

    0.0100    0.0300    0.1000    0.3000    1.0000
    0.0000    0.0000    0.0000    0.0000    0.0000
```

```matlab
figure; loglog(steps, err + 1e-16, 'o-', 'Color', orange, 'LineWidth', 2); xlabel('steps in the off interval'); ylabel('error in one period (V)'); title('Fixed steps converge; events are exact at once')
```

![Figure 1](lesson.m_images/cell-009-1.png)

### The waveform

```matlab
y = [x(1); x(2); 1];  t = 0;  i = y(1);  n = 100;
for k = 1:3*n
  j = mod(k-1, n);  h = T/n;
  if j < D*n
    y = adv(y, Mon, h);
  elseif (j - D*n + 1)*h < h0
    y = adv(y, Moff, h);
  else
    y(1) = 0;  y = adv(y, Midle, h);
  end
  t(k+1) = k*h;  i(k+1) = y(1);
end
figure; plot(1e6*t, i, 'Color', blue, 'LineWidth', 2); xlabel('time (us)'); ylabel('inductor current (A)'); title('Three periods: charge, discharge, idle')
```

![Figure 2](lesson.m_images/cell-011-1.png)

## Check

The steady state agrees with the formula of chapter 15.5 and the fixed-step error shrinks towards the exact result.

```matlab
K = 2*L/(R*T);
assert(abs(exact/(2*Vin/(1 + sqrt(1 + 4*K/D^2))) - 1) < 0.01, 'formula')
assert(h0 > 0 && h0 < (1-D)*T, 'event found')
assert(err(end) < err(1)/10, 'convergence')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

By solving each configuration exactly and finding the switching instants by root finding: the only approximation left is rounding.

## Limits

- **Zero crossings must be bracketed**: two events in one interval need care.
- Real devices are not ideal: chapter 15.2 adds their losses afterwards.

## Exercises

1. How many matrix exponentials per period here?
2. Why can they be precomputed?
3. When is small-step integration preferable?

### Solutions

```matlab
printf('1.  two or three, plus those of the root search\n')
printf('2.  for fixed intervals the matrix does not change\n')
printf('3.  with nonlinear devices, where (1) does not hold\n')
```

```text
1.  two or three, plus those of the root search
2.  for fixed intervals the matrix does not change
3.  with nonlinear devices, where (1) does not hold
```

## Summary

- Linear between events: exact solution, root-found events.

**Next:** [chapter 15.8](../08-the-averaged-model/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
