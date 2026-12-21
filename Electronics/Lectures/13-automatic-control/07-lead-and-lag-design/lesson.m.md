# 13.7 Lead and lag design on Bode

**Question.** How do we get 50 degrees of phase margin without giving up gain at low frequency?

**You need:** [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md). **You get:** a lead compensator and a lag compensator for the same loop.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s(s+1))$ |
| $K$ | gain required by the ramp error | 10 |
| $PM$ | wanted phase margin | at least 45° |

```matlab
schematic({
  'terminal 0,2 @left r'
  'box 0,2 2,2 r-y'
  'box 2,2 4,2 K C(s)'
  'box 4,2 6,2 G(s)'
  'wire 6,2 8,2'
  'terminal 8,2 @right y'
  'wire 7,2 7,0.5'
  'wire 7,0.5 1,0.5'
  'wire 1,0.5 1,1.62'
}, 'Compensator in series with the plant')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

With $C = 1$ the loop $K/(s(s+1))$ crosses 0 dB near 3 rad/s with little phase margin.

**Lead**: add phase at crossover.

$$C(s) = \frac{1 + s/z}{1 + s/p}, \quad \alpha = \frac pz = \frac{1+\sin\phi_m}{1-\sin\phi_m}, \quad \omega_m = \sqrt{zp} \tag{1}$$

Choose $\phi_m$ = missing margin plus a few degrees; place $\omega_m$ where $|KG| = 1/\sqrt\alpha$: that becomes the new crossover.

**Lag**: instead, lower the gain so that the loop crosses where the plant still has enough phase:

$$C(s) = \frac{1 + s/z}{1 + \beta s/z}, \qquad \beta = |KG(j\omega_c)|, \quad z = \omega_c/10 \tag{2}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
% exact response of b(s)/a(s) to a unit step on the time grid t
function y = tfstep(b, a, t)
  b = b(:).'/a(1);  a = a(:).'/a(1);
  n = numel(a) - 1;  b = [zeros(1, n+1-numel(b)) b];
  if n == 1
    A = -a(2);
  else
    A = [zeros(n-1, 1) eye(n-1); -fliplr(a(2:end))];
  end
  B = zeros(n, 1);  B(n) = 1;
  C = fliplr(b(2:end) - b(1)*a(2:end));
  M = expm([A B; zeros(1, n+1)]*(t(2) - t(1)));
  x = zeros(n, 1);  y = zeros(size(t));
  for k = 1:numel(t)
    y(k) = C*x + b(1);
    x = M(1:n, 1:n)*x + M(1:n, n+1);
  end
end
% sum of two polynomials of different length
function s = padd(p, q)
  m = max(numel(p), numel(q));
  s = [zeros(1, m-numel(p)) p] + [zeros(1, m-numel(q)) q];
end
```

```matlab
K = 10;
G = @(s) K./(s.*(s + 1));
pm = @(L) 180 + angle(L(1j*fzero(@(w) abs(L(1j*w)) - 1, [0.01 100])))*180/pi;
wco = @(L) fzero(@(w) abs(L(1j*w)) - 1, [0.01 100]);
before = [wco(G), pm(G)]
```

```text
before =

    3.0842   17.9642
```

```matlab
% lead
phi = (50 - pm(G) + 8)*pi/180;
alpha = (1 + sin(phi))/(1 - sin(phi))
wm = fzero(@(w) abs(G(1j*w)) - 1/sqrt(alpha), [0.1 100]);
z = wm/sqrt(alpha);  p = wm*sqrt(alpha);
Llead = @(s) G(s).*(1 + s/z)./(1 + s/p);
lead = [wco(Llead), pm(Llead)]
% lag: crossover where the plant phase is -125 degrees
wl = tan(35*pi/180);  beta = abs(G(1j*wl));  zl = wl/10;
Llag = @(s) G(s).*(1 + s/zl)./(1 + beta*s/zl);
lag = [wco(Llag), pm(Llag)]
```

```text
alpha = 4.6064
lead =

    4.5791   52.3547

lag =

    0.7028   49.6989
```

```matlab
w = logspace(-3, 2, 600);  s = 1j*w;
ph = @(h) cumsum([angle(h(1)), angle(h(2:end)./h(1:end-1))])*180/pi;
figure('Position', [0 0 620 560])
subplot(2,1,1); semilogx(w, 20*log10(abs(G(s))), 'Color', gray, 'LineWidth', 2); hold on
semilogx(w, 20*log10(abs(Llead(s))), 'Color', blue, 'LineWidth', 2); semilogx(w, 20*log10(abs(Llag(s))), 'Color', orange, 'LineWidth', 2)
ylabel('gain (dB)'); title('Loop gain'); legend('plain', 'lead', 'lag', 'Location', 'southwest')
subplot(2,1,2); semilogx(w, ph(G(s)), 'Color', gray, 'LineWidth', 2); hold on
semilogx(w, ph(Llead(s)), 'Color', blue, 'LineWidth', 2); semilogx(w, ph(Llag(s)), 'Color', orange, 'LineWidth', 2); ylabel('phase (deg)'); xlabel('rad/s')
```

![Figure 2](lesson.m_images/cell-009-1.png)

### Step responses

```matlab
t = 0:0.005:12;
y0 = tfstep(K, [1 1 K], t);
n1 = K*[1/z 1];  d1 = conv([1 1 0], [1/p 1]);  y1 = tfstep(n1, padd(d1, n1), t);
n2 = K*[1/zl 1];  d2 = conv([1 1 0], [beta/zl 1]);  y2 = tfstep(n2, padd(d2, n2), t);
figure; plot(t, y0, 'Color', gray); hold on; plot(t, y1, 'Color', blue, 'LineWidth', 2); plot(t, y2, 'Color', orange, 'LineWidth', 2)
legend('plain', 'lead', 'lag'); xlabel('time (s)'); ylabel('output')
overshoot = 100*([max(y0) max(y1) max(y2)] - 1)
```

```text
overshoot =

   60.4675   19.8049   22.3282
```

![Figure 3](lesson.m_images/cell-011-1.png)

## Check

Both designs exceed 45° with the same low-frequency gain; the lead is faster, the lag slower.

```matlab
assert(before(2) < 25, 'too little margin')
assert(lead(2) > 45 && lag(2) > 45, 'designs')
assert(lead(1) > before(1) && lag(1) < before(1), 'speed')
assert(overshoot(2) < overshoot(1) - 20 && overshoot(3) < overshoot(1) - 20, 'calmer')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Either add phase at the crossover (lead: faster, more high-frequency gain) or move the crossover down (lag: slower, quieter).

## Limits

- **Lead amplifies noise** by up to $\alpha$.
- The lag leaves a slow tail, from its pole-zero pair.

## Exercises

1. $\alpha$ for 45° of lead?
2. Largest lead from one section?
3. Which controller is a PI similar to?

### Solutions

```matlab
printf('1.  %.2f\n', (1 + sin(pi/4))/(1 - sin(pi/4)))
printf('2.  below 90 degrees\n')
printf('3.  to a lag with its pole at zero\n')
```

```text
1.  5.83
2.  below 90 degrees
3.  to a lag with its pole at zero
```

## Summary

- Lead raises phase, lag lowers gain.

**Next:** [chapter 13.8](../08-a-controller-made-of-op-amps/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
