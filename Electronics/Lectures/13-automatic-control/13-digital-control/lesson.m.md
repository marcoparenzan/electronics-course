# 13.13 Digital control

**Question.** How slow may a microcontroller run its PID before it differs from the analogue one?

**You need:** [chapter 13.8](../08-a-controller-made-of-op-amps/lesson.m.md) and [chapter 13.12](../12-frequency-response-of-discrete-systems/lesson.m.md). **You get:** the PID as a difference equation, against the continuous one.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $G(s)$ | plant | $1/(s+1)^3$ |
| $K_p, K_i, K_d, N$ | gains | 3, 1.5, 2, 20 |
| $T$ | sampling period | 0.05 to 0.5 s |

```matlab
schematic({
  'terminal 0,2 @left r'
  'box 0,2 2,2 r-y'
  'box 2,2 4,2 PID(z)'
  'box 4,2 6,2 G(s)'
  'wire 6,2 8,2'
  'terminal 8,2 @right y'
  'wire 7,2 7,0.5'
  'wire 7,0.5 1,0.5'
  'wire 1,0.5 1,1.62'
}, 'The controller is a program, run every T')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The integral by Tustin, the filtered derivative by backward Euler:

$$I_k = I_{k-1} + K_i T\,\frac{e_k + e_{k-1}}{2} \tag{1}$$

$$D_k = \frac{D_{k-1} + K_dN\,(e_k - e_{k-1})}{1 + NT} \tag{2}$$

$$u_k = K_pe_k + I_k + D_k$$

The plant, driven through a zero-order hold, is discretised exactly with $e^{AT}$.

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
Kp = 3;  Ki = 1.5;  Kd = 2;  N = 20;
A = [-1 0 0; 1 -1 0; 0 1 -1];  B = [1; 0; 0];
function [t, y, u] = digital(T, A, B, Kp, Ki, Kd, N)
  M = expm([A B; zeros(1, 4)]*T);  Ad = M(1:3, 1:3);  Bd = M(1:3, 4);
  t = 0:T:15;  x = zeros(3, 1);  I = 0;  D = 0;  e1 = 0;
  for k = 1:numel(t)
    y(k) = x(3);  e = 1 - y(k);
    I = I + Ki*T*(e + e1)/2;
    D = (D + Kd*N*(e - e1))/(1 + N*T);
    u(k) = Kp*e + I + D;
    e1 = e;
    x = Ad*x + Bd*u(k);
  end
end
```

```matlab
cn = [Kp/N + Kd, Kp + Ki/N, Ki];  cd = [1/N 1 0];
tc = 0:0.01:15;  yc = tfstep(cn, padd(conv(cd, [1 3 3 1]), cn), tc);
Ts = [0.05 0.2 0.5];  col = {blue, orange, 'k'};
figure; plot(tc, yc, 'Color', gray, 'LineWidth', 4); hold on
for m = 1:3
  [t, y] = digital(Ts(m), A, B, Kp, Ki, Kd, N);
  plot(t, y, 'Color', col{m}, 'LineWidth', 1.5)
  difference(m) = max(abs(y - interp1(tc, yc, t)));
  final(m) = y(end);
end
legend('analogue', '50 ms', '200 ms', '500 ms'); xlabel('time (s)'); ylabel('output'); title('The same PID, three sampling periods')
difference
```

```text
difference =

    0.0304    0.1332    0.3786
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The difference from the analogue loop grows with $T$; the integral action still removes the error.

```matlab
assert(difference(1) < 0.07, 'fast sampling')
assert(difference(1) < difference(2) && difference(2) < difference(3), 'grows with T')
assert(max(abs(final(1:2) - 1)) < 0.02, 'no error')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

At 50 ms, a twentieth of the plant's time constant, it is nearly indistinguishable; at 500 ms it is a different loop.

## Limits

- **Not included**: quantisation of the converters, computation delay, jitter.
- Anti-windup (chapter 13.6) is needed here too.

## Exercises

1. Operations per sample?
2. Sampling rate for a bandwidth of 100 Hz?
3. Why keep the filter on D?

### Solutions

```matlab
printf('1.  about a dozen: any microcontroller can do it\n')
printf('2.  1 to 2 kHz\n')
printf('3.  without it the gain Kd/T multiplies the noise of the converter\n')
```

```text
1.  about a dozen: any microcontroller can do it
2.  1 to 2 kHz
3.  without it the gain Kd/T multiplies the noise of the converter
```

## Summary

- Three lines of code; the sampling period is a design choice.

**Next:** part 14, sound, spectrum and equalisation.

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
